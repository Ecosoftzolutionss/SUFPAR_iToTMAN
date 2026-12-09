using Microsoft.Reporting.WebForms;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace IERP
{
    public class RoyalEnfieldPackingHandler : IHttpHandler, IRequiresSessionState
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        public bool IsReusable { get { return false; } }

        private class BatchRow
        {
            public string RUNNING_NO { get; set; }
            public string INPART_NO { get; set; }
            public decimal SCANNED_QTY { get; set; }
            public string USAGE { get; set; }
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            object result;
            try
            {
                if (context.Session["id"] == null)
                {
                    result = new { status = "SESSION", message = "Session expired. Please login again." };
                }
                else
                {
                    string action = (context.Request["action"] ?? "").Trim().ToLowerInvariant();
                    switch (action)
                    {
                        case "init": result = Init(context); break;
                        case "scan": result = Scan(context); break;
                        case "save": result = Save(context); break;
                        case "list": result = GetList(); break;
                        case "print": result = Print(context); break;
                        case "print_packing": result = PrintPacking(context); break;
                        case "get_printer_setup": result = GetPrinterSetup(context); break;
                        case "save_printer_setup": result = SavePrinterSetup(context); break;
                        case "download_agent": DownloadAgent(context); return;
                        case "activate_service": result = ActivateService(context); break;
                        default: result = new { status = "ERROR", message = "Invalid action." }; break;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                result = new { status = "ERROR", message = "Error: " + ex.Message };
            }

            var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            context.Response.Write(js.Serialize(result));
        }

        // ---------------- ACTIONS ----------------

        private static string GetCookiePrinter(HttpContext c)
        {
            string printer = (c.Request["printer"] ?? "").Replace('+', ' ').Trim();
            if (string.IsNullOrEmpty(printer) && c.Request.Cookies["RoyalEnfieldPrinter"] != null)
                printer = HttpUtility.UrlDecode(c.Request.Cookies["RoyalEnfieldPrinter"].Value ?? "").Trim();
            if (string.IsNullOrEmpty(printer) && c.Request.Cookies["PackingPrinter"] != null)
                printer = HttpUtility.UrlDecode(c.Request.Cookies["PackingPrinter"].Value ?? "").Trim();
            return printer;
        }

        private object Init(HttpContext c)
        {
            string userId = c.Session["id"].ToString();
            DataTable dt = Exec("SP_RE_PACK_GET_PRIVILEGE", new SqlParameter("@UserId", (object)userId));
            bool has = dt.Rows.Count > 0 && Convert.ToBoolean(dt.Rows[0]["HAS_SAVE_PRIVILEGE"]);
            string printer = GetCookiePrinter(c);
            return new
            {
                status = "OK",
                userName = c.Session["disname"] == null ? "" : c.Session["disname"].ToString(),
                hasSavePrivilege = has,
                configuredPrinter = printer,
                isPrinterConfigured = !string.IsNullOrEmpty(printer)
            };
        }

        private object Scan(HttpContext c)
        {
            string fg = (c.Request["fgPartNo"] ?? "").Trim();
            DataTable dt = Exec("SP_RE_PACK_SCAN",
                new SqlParameter("@RunningNo", (object)(c.Request["runningNo"] ?? "")),
                new SqlParameter("@PartNo", (object)(c.Request["partNo"] ?? "")),
                new SqlParameter("@CurrentFgPartNo", fg.Length == 0 ? (object)DBNull.Value : fg),
                BatchParam(c.Request["batch"]));

            DataRow r = dt.Rows[0];
            return new
            {
                status = r["STATUS"].ToString(),
                message = r["MESSAGE"].ToString(),
                fgPartNo = r["FG_PART_NO"] == DBNull.Value ? "" : r["FG_PART_NO"].ToString(),
                usage = r["USAGE"] == DBNull.Value ? "" : r["USAGE"].ToString(),
                fullyScanned = Convert.ToBoolean(r["FULLY_SCANNED"])
            };
        }

        private object Save(HttpContext c)
        {
            string fg = (c.Request["fgPartNo"] ?? "").Trim();
            string user = c.Session["disname"] == null ? "" : c.Session["disname"].ToString();

            DataTable dt = Exec("SP_RE_PACK_SAVE",
                new SqlParameter("@FgPartNo", (object)fg),
                new SqlParameter("@User", (object)user),
                BatchParam(c.Request["batch"]));

            if (dt.Rows.Count == 0)
                return new { status = "ERROR", message = "No response from save procedure." };

            DataRow r = dt.Rows[0];
            string status = r[0].ToString();
            string message = r[1].ToString();

            if (status == "EXCEPTION")
            {
                Utilities.LogErrors(new Exception(message));
                status = "ERROR";
            }
            return new { status = status, message = message };
        }

        private object GetList()
        {
            DataTable dt = Exec("SP_RE_PACK_GET_MAIN_LIST");
            var rows = new List<Dictionary<string, object>>();
            foreach (DataRow dr in dt.Rows)
            {
                var d = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                    d[col.ColumnName] = dr[col] == DBNull.Value ? "" : dr[col].ToString();
                rows.Add(d);
            }
            return new { status = "OK", rows = rows };
        }

        private object Print(HttpContext c)
        {
            string recordId = (c.Request["id"] ?? "").Trim();
            if (string.IsNullOrEmpty(recordId))
                return new { status = "ERROR", message = "Invalid record ID." };

            string printer = GetCookiePrinter(c);
            if (string.IsNullOrEmpty(printer))
            {
                return new
                {
                    status = "NO_PRINTER_SETUP",
                    message = "There is no printer setup, please setup printer."
                };
            }

            DataTable src = Exec("SP_RE_PACK_GET_PRINT_DATA", new SqlParameter("@Id", (object)recordId));
            if (src.Rows.Count == 0)
                return new { status = "ERROR", message = "No record found for the specified ID." };

            DataRow s = src.Rows[0];
            string semiPackingNo = s["SEMI_PACKING_NO"] == DBNull.Value ? "" : s["SEMI_PACKING_NO"].ToString();
            string outPartNo = s["OUTPART_NO"] == DBNull.Value ? "" : s["OUTPART_NO"].ToString();
            string outPartName = s["PART_NAME"] == DBNull.Value ? "" : s["PART_NAME"].ToString();
            string qty = s["QTY"] == DBNull.Value ? "" : s["QTY"].ToString();
            string createdDate = s["F_TIME_STAMP"] == DBNull.Value ? "" : s["F_TIME_STAMP"].ToString();

            var dt = new DataTable("MUL_INV_HMI");
            dt.Columns.AddRange(new[]
            {
                new DataColumn("PART_NO", typeof(string)),
                new DataColumn("PART_NAME", typeof(string)),
                new DataColumn("QTY", typeof(string)),
                new DataColumn("vendor_code", typeof(string)),
                new DataColumn("INV_NO_1", typeof(string)),
                new DataColumn("INVOICE_DATE", typeof(string)),
                new DataColumn("COMP_NAME", typeof(string)),
                new DataColumn("TARIFF_HEAD", typeof(string)),
                new DataColumn("noc", typeof(string)),
                new DataColumn("noc1", typeof(string)),
                new DataColumn("bar_code_image1", typeof(byte[]))
            });

            var dr = dt.NewRow();
            dr["COMP_NAME"] = semiPackingNo;
            dr["INV_NO_1"] = outPartNo;
            dr["PART_NAME"] = outPartName;
            dr["vendor_code"] = string.Empty;
            dr["QTY"] = qty;

            DateTime invoiceDate;
            if (DateTime.TryParse(createdDate, out invoiceDate))
                dr["INVOICE_DATE"] = invoiceDate.ToString("dd-MMM-yyyy");
            else
                dr["INVOICE_DATE"] = DBNull.Value;

            dr["TARIFF_HEAD"] = string.Empty;
            dr["noc"] = string.Empty;
            dr["noc1"] = string.Empty;

            string qrText = (semiPackingNo + " " + outPartNo).Trim();
            using (var qrGenerator = new QRCoder.QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCoder.QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCoder.QRCode(qrCodeData))
                using (var qrBitmap = qrCode.GetGraphic(20))
                using (var ms = new MemoryStream())
                {
                    qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                    dr["bar_code_image1"] = ms.ToArray();
                }
            }
            dt.Rows.Add(dr);

            string rdlcPath = c.Server.MapPath("~/Account/BULLET.rdlc");
            if (!File.Exists(rdlcPath))
                return new { status = "ERROR", message = "RDLC file not found." };

            var report = new LocalReport();
            report.ReportPath = rdlcPath;
            report.DataSources.Add(new ReportDataSource("MUL_INV_HMI", dt));

            byte[] reportBytes = report.Render("PDF");
            string user = c.Session["disname"] == null ? "" : c.Session["disname"].ToString();
            Exec("SP_RE_PACK_UPDATE_PRINT",
                new SqlParameter("@Id", (object)recordId),
                new SqlParameter("@User", (object)user));

            string pdfBase64 = Convert.ToBase64String(reportBytes);
            return new { status = "OK", pdfBase64 = pdfBase64, printer = printer };
        }

        private object PrintPacking(HttpContext c)
        {
            string recordId = (c.Request["id"] ?? "").Trim();
            if (string.IsNullOrEmpty(recordId))
                return new { status = "ERROR", message = "Invalid record ID." };

            string printer = GetCookiePrinter(c);

            string packingNo = string.Empty;
            string partNo = string.Empty;
            string partName = string.Empty;
            string stuffingQty = string.Empty;
            string qty = string.Empty;
            string createdDate = string.Empty;

            using (var con = new SqlConnection(connectionString))
            {
                const string query = @"
                    SELECT
                        PACKING_NO,
                        PART_NO,
                        PART_NAME,
                        STUFF_QTY,
                        QTY,
                        F_TIME_STAMP
                    FROM PACKING_DETAILS
                    WHERE ID = @ID";

                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.NVarChar).Value = recordId;
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return new { status = "ERROR", message = "No record found for the specified ID." };

                        packingNo = reader["PACKING_NO"]?.ToString() ?? string.Empty;
                        partNo = reader["PART_NO"]?.ToString() ?? string.Empty;
                        partName = reader["PART_NAME"]?.ToString() ?? string.Empty;
                        stuffingQty = reader["STUFF_QTY"]?.ToString() ?? string.Empty;
                        qty = reader["QTY"]?.ToString() ?? string.Empty;
                        createdDate = reader["F_TIME_STAMP"]?.ToString() ?? string.Empty;
                    }
                }
            }

            var dt = new DataTable("MUL_INV_HMI");
            dt.Columns.AddRange(new[]
            {
                new DataColumn("PART_NO", typeof(string)),
                new DataColumn("PART_NAME", typeof(string)),
                new DataColumn("QTY", typeof(string)),
                new DataColumn("vendor_code", typeof(string)),
                new DataColumn("INV_NO_1", typeof(string)),
                new DataColumn("INVOICE_DATE", typeof(string)),
                new DataColumn("COMP_NAME", typeof(string)),
                new DataColumn("TARIFF_HEAD", typeof(string)),
                new DataColumn("noc", typeof(string)),
                new DataColumn("noc1", typeof(string)),
                new DataColumn("bar_code_image1", typeof(byte[]))
            });

            DataRow dr = dt.NewRow();
            dr["COMP_NAME"] = packingNo;
            dr["INV_NO_1"] = partNo;
            dr["PART_NAME"] = partName;
            dr["vendor_code"] = stuffingQty;
            dr["QTY"] = qty;

            DateTime invoiceDate;
            if (DateTime.TryParse(createdDate, out invoiceDate))
                dr["INVOICE_DATE"] = invoiceDate.ToString("dd-MMM-yyyy");
            else
                dr["INVOICE_DATE"] = DBNull.Value;

            dr["TARIFF_HEAD"] = string.Empty;
            dr["noc"] = string.Empty;
            dr["noc1"] = string.Empty;

            string qrText = $"{packingNo} {partNo}".Trim();
            using (var qrGenerator = new QRCoder.QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCoder.QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCoder.QRCode(qrCodeData))
                using (var qrBitmap = qrCode.GetGraphic(20))
                using (var ms = new MemoryStream())
                {
                    qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                    dr["bar_code_image1"] = ms.ToArray();
                }
            }
            dt.Rows.Add(dr);

            string rdlcPath = c.Server.MapPath("~/Account/PACKING.rdlc");
            if (!File.Exists(rdlcPath))
                return new { status = "ERROR", message = "RDLC file not found at " + rdlcPath };

            var report = new LocalReport();
            report.ReportPath = rdlcPath;
            report.DataSources.Add(new ReportDataSource("MUL_INV_HMI", dt));

            byte[] reportBytes = report.Render("PDF");

            string username = c.Session["Username"]?.ToString() ?? c.Session["id"]?.ToString() ?? "";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE PACKING_DETAILS
                    SET STATUS = 'PRINT',
                        F_USER_STAMP = @Username,
                        F_TIME_STAMP = GETDATE()
                    WHERE PACKING_NO = @PackingNo
                      AND PART_NO = @PartNo";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PackingNo", packingNo);
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@Username", username);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            string pdfBase64 = Convert.ToBase64String(reportBytes);
            return new { status = "OK", pdfBase64 = pdfBase64, printer = printer };
        }

        private object GetPrinterSetup(HttpContext c)
        {
            string printer = GetCookiePrinter(c);
            return new
            {
                status = "OK",
                printer = printer,
                isConfigured = !string.IsNullOrEmpty(printer)
            };
        }

        private object SavePrinterSetup(HttpContext c)
        {
            string printer = (c.Request["printer"] ?? "").Replace('+', ' ').Trim();
            if (string.IsNullOrEmpty(printer))
                return new { status = "ERROR", message = "Please select a valid printer." };

            try
            {
                // ONLY save in browser cookies - NO Web.config modification!
                HttpCookie cookieRe = new HttpCookie("RoyalEnfieldPrinter", HttpUtility.UrlEncode(printer));
                cookieRe.Expires = DateTime.Now.AddYears(1);
                cookieRe.Path = "/";
                c.Response.Cookies.Add(cookieRe);

                HttpCookie cookiePack = new HttpCookie("PackingPrinter", HttpUtility.UrlEncode(printer));
                cookiePack.Expires = DateTime.Now.AddYears(1);
                cookiePack.Path = "/";
                c.Response.Cookies.Add(cookiePack);

                return new { status = "OK", message = "Printer saved to cookies successfully.", printer = printer };
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                return new { status = "ERROR", message = "Failed to save printer to cookies: " + ex.Message };
            }
        }

        private void DownloadAgent(HttpContext c)
        {
            try
            {
                string targetFile = null;
                string[] candidates = new string[]
                {
                    c.Server.MapPath("~/EcosoftPrinterSetup.exe"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EcosoftPrinterSetup.exe"),
                    c.Server.MapPath("~/EcosoftDirectPrint/EcosoftPrinterSetup.exe"),
                    c.Server.MapPath("~/EcosoftDirectPrint.zip")
                };

                foreach (var p in candidates)
                {
                    if (File.Exists(p)) { targetFile = p; break; }
                }

                if (string.IsNullOrEmpty(targetFile))
                {
                    c.Response.StatusCode = 404;
                    c.Response.ContentType = "text/plain";
                    c.Response.Write("Printer setup package not found on server.");
                    c.ApplicationInstance.CompleteRequest();
                    return;
                }

                string fileName = Path.GetFileName(targetFile);
                c.Response.Clear();
                c.Response.Buffer = true;
                c.Response.ContentType = fileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) 
                    ? "application/octet-stream" 
                    : "application/zip";
                c.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                c.Response.AddHeader("Content-Length", new FileInfo(targetFile).Length.ToString());
                c.Response.TransmitFile(targetFile);
                c.Response.Flush();
                c.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        private object ActivateService(HttpContext c)
        {
            try
            {
                string targetDir = @"C:\EcosoftDirectPrint";
                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);

                string x64Dir = Path.Combine(targetDir, "x64");
                if (!Directory.Exists(x64Dir))
                    Directory.CreateDirectory(x64Dir);

                string sourceDir = c.Server.MapPath("~/EcosoftDirectPrint");
                string[] filesToCopy = new[]
                {
                    "EcosoftDirectPrint.exe",
                    "EcosoftDirectPrint.exe.config",
                    "PdfiumViewer.dll",
                    "pdfium.dll",
                    "Start.cmd",
                    "Install.cmd"
                };

                if (Directory.Exists(sourceDir))
                {
                    foreach (string file in filesToCopy)
                    {
                        string src = Path.Combine(sourceDir, file);
                        string dst = Path.Combine(targetDir, file);
                        if (File.Exists(src))
                            File.Copy(src, dst, true);
                    }
                    string srcX64 = Path.Combine(sourceDir, "x64", "pdfium.dll");
                    if (File.Exists(srcX64))
                        File.Copy(srcX64, Path.Combine(x64Dir, "pdfium.dll"), true);
                }

                try
                {
                    using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Classes\ecosoftprint"))
                    {
                        key.SetValue("", "URL:Ecosoft Direct Print Protocol");
                        key.SetValue("URL Protocol", "");
                        using (var cmdKey = key.CreateSubKey(@"shell\open\command"))
                        {
                            cmdKey.SetValue("", "\"" + Path.Combine(targetDir, "Start.cmd") + "\"");
                        }
                    }
                }
                catch { }

                string startCmd = Path.Combine(targetDir, "Start.cmd");
                if (File.Exists(startCmd))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = startCmd;
                    psi.WorkingDirectory = targetDir;
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }

                return new { status = "OK", message = "Direct print service activated successfully." };
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                return new { status = "ERROR", message = "Failed to activate service: " + ex.Message };
            }
        }

        // ---------------- HELPERS ----------------

        private static DataTable Exec(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private static SqlParameter BatchParam(string json)
        {
            var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            var rows = js.Deserialize<List<BatchRow>>(string.IsNullOrEmpty(json) ? "[]" : json) ?? new List<BatchRow>();

            var t = new DataTable();
            t.Columns.Add("RUNNING_NO", typeof(string));
            t.Columns.Add("INPART_NO", typeof(string));
            t.Columns.Add("SCANNED_QTY", typeof(decimal));
            t.Columns.Add("USAGE", typeof(string));
            foreach (var r in rows)
                t.Rows.Add(r.RUNNING_NO, r.INPART_NO, r.SCANNED_QTY, r.USAGE);

            return new SqlParameter("@Batch", SqlDbType.Structured) { TypeName = "dbo.RE_PACK_BATCH_TYPE", Value = t };
        }

        private static string Sanitize(string fileName)
        {
            return string.Join("_", fileName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
