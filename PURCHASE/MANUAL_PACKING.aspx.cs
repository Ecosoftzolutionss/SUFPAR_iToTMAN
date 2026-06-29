using Microsoft.Reporting.WebForms;
using OnBarcode.Barcode;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class MANUAL_PACKING : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                lbalert.Text = "";
                lbusername.Text = Session["Username"]?.ToString() ?? "User";

                DataTable dt = CreateScannedDataTable();
                ViewState["ScannedData"] = dt;

                LoadMainGrid();

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
            txtScan.Focus();
        }

        private string[] GetPrivileges(string userId)
        {
            const string sql = "SELECT [WEBPRIVILEGE] FROM [USER_MASTER] WHERE [USER_ID] = @uid";
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        string csv = rdr["WEBPRIVILEGE"].ToString();
                        return csv.Split(',');
                    }
                }
            }
            return Array.Empty<string>();
        }

        private void SetVisibility(string[] arr)
        {
            if (arr.Length < 80)
            {
                return;
            }
            string permission = arr[65];
            btnSave.Visible = (permission == "2");
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            LinkButton lnkPrint = e.Row.FindControl("lnkPrint") as LinkButton;
            if (lnkPrint == null) return;

            string userId = Session["id"]?.ToString();
            if (string.IsNullOrEmpty(userId))
            {
                lnkPrint.Visible = false;
                return;
            }

            string[] privileges = GetPrivileges(userId);
            if (privileges != null && privileges.Length > 65)
            {
                lnkPrint.Visible = (privileges[65] == "2");
            }
            else
            {
                lnkPrint.Visible = false;
            }
        }

        private int GetAvailableStockForPart(string partNo)
        {
            int currentStock = 0;
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    string stockQuery = @"SELECT ISNULL(SUM(TRY_CAST(QTY AS INT)), 0)
                                         FROM STOCK
                                         WHERE PART_ID = @partNo";

                    using (SqlCommand cmd = new SqlCommand(stockQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@partNo", partNo);
                        var result = cmd.ExecuteScalar();
                        currentStock = result == DBNull.Value ? 0 : Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error calculating available stock for Part No: {partNo}", ex);
                }
            }

            return currentStock;
        }
        private bool HasUnprintedPackingLabels()
        {
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
            SELECT COUNT(*)
            FROM PACKING_DETAILS
            WHERE ISNULL(LTRIM(RTRIM(STATUS)), '') <> 'PRINT'";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }
        private bool HasUnsavedCompletedScan()
        {
            DataTable scannedData = ViewState["ScannedData"] as DataTable;

            if (scannedData == null || scannedData.Rows.Count == 0)
                return false;

            foreach (DataRow row in scannedData.Rows)
            {
                int stuffingQty = Convert.ToInt32(row["STUFFING_QTY"]);
                int scannedQty = Convert.ToInt32(row["SCANNED_QTY"]);

                if (scannedQty >= stuffingQty)
                {
                    return true;
                }
            }

            return false;
        }
        // ✅ MAIN SCANNING METHOD - Handles barcode scanning only
        protected void txtScan_TextChanged(object sender, EventArgs e)
        {
            string barcode = txtScan.Text.Trim();
            if (HasUnprintedPackingLabels())
            {
                lbalert.Text = "Please print all the labels first next.";
                txtScan.Text = string.Empty;
                LoadMainGrid();
                txtScan.Focus();
                return;
            }
            if (HasUnsavedCompletedScan())
            {
                lbalert.Text = "Please save first.";
                txtScan.Text = string.Empty;
                LoadMainGrid();
                txtScan.Focus();
                return;
            }
            if (string.IsNullOrEmpty(barcode))
            {
                lbalert.Text = "❌ Please scan a valid barcode.";
                txtScan.Text = string.Empty;
                LoadMainGrid();
                txtScan.Focus();
                return;
            }

            try
            {
                if (barcode.Length < 8)
                {
                    lbalert.Text = "❌ Invalid barcode format. Minimum length is 8 characters.";
                    txtScan.Text = string.Empty;
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }

                // Parse barcode: MPQ(4) + UNIQ_NO(7) + PART_NO(remaining)
                string mpq = barcode.Substring(0, 4);
                string uniqNo = barcode.Substring(4, 7);
                string partNo = barcode.Substring(11);

                if (!int.TryParse(mpq, out int parsedMpq))
                {
                    lbalert.Text = "❌ Invalid MPQ format in barcode.";
                    txtScan.Text = string.Empty;
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }

                // Validate part exists
                DataTable partData = IsValidPartNo(partNo);
                if (partData.Rows.Count == 0)
                {
                    lbalert.Text = "❌ Invalid Part No. Does not exist in PART_MASTER.";
                    txtScan.Text = string.Empty;
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }

                // Get ViewState data
                DataTable scannedData = ViewState["ScannedData"] as DataTable;
                if (scannedData == null)
                {
                    scannedData = CreateScannedDataTable();
                    ViewState["ScannedData"] = scannedData;
                }

                int stuffingQty = Convert.ToInt32(partData.Rows[0]["STUFF_QTY"]);
                int availableStock = GetAvailableStockForPart(partNo);

                // Validate stock limit
                if (stuffingQty > availableStock)
                {
                    lbalert.Text = $"⚠️ Stock insufficient! Need: {stuffingQty}, Available: {availableStock}";
                    txtScan.Text = "";
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }

                // Check database for duplicates
                if (IsDuplicateInDatabase(uniqNo, partNo))
                {
                    lbalert.Text = "⚠️ This barcode already scanned in database.";
                    txtScan.Text = "";
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }

                // Check session for duplicates (UNIQ_NO)
                if (scannedData.Rows.Cast<DataRow>().Any(row =>
                    row["UNIQ_NO"].ToString() == uniqNo))
                {
                    lbalert.Text = "⚠️ This barcode already scanned in current session.";
                    txtScan.Text = "";
                    txtScan.Focus();
                    return;
                }

                // ✅ DIRECT ADD ROW with SCANNED_QTY = STUFFING_QTY
                DataRow newRow = scannedData.NewRow();
                newRow["ID"] = Guid.NewGuid().ToString();
                newRow["UNIQ_NO"] = uniqNo;
                newRow["PART_NO"] = partNo;
                newRow["PART_NAME"] = partData.Rows[0]["PART_NAME"];
                newRow["STUFFING_QTY"] = stuffingQty;
                newRow["SCANNED_QTY"] = stuffingQty; // ✅ SET TO FULL STUFFING_QTY
                scannedData.Rows.Add(newRow);

                ViewState["ScannedData"] = scannedData;
                GridDetail.DataSource = scannedData;
                GridDetail.DataBind();
                LoadMainGrid();

                lbalert.Text = $"✅ Scan successful! Qty: {stuffingQty}/{stuffingQty}";
                txtScan.Text = "";
                txtScan.Focus();
            }
            catch (Exception ex)
            {
                lbalert.Text = "❌ Error: " + ex.Message;
            }
        }

        private string GenerateNextSufPkgSerial7()
        {
            string prefix = "SAT";
            string cs = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string sql = @"SELECT TOP 1 SERIAL_NO 
                            FROM PACKING 
                            WHERE SERIAL_NO LIKE @prefix + '%' 
                            ORDER BY SERIAL_NO DESC";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@prefix", prefix);
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string lastSerial = result.ToString();
                        string numberPart = lastSerial.Substring(prefix.Length);
                        long nextNumber = long.Parse(numberPart) + 1;
                        return prefix + nextNumber.ToString("D9");
                    }
                }
            }

            return prefix + "000000001";
        }

        private bool IsDuplicateInDatabase(string uniqNo, string partNo)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM PACKING WHERE SERIAL_NO = @uniqNo AND PART_NO = @partNo";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@uniqNo", uniqNo);
                    cmd.Parameters.AddWithValue("@partNo", partNo);
                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private DataTable CreateScannedDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("UNIQ_NO", typeof(string));
            dt.Columns.Add("PART_NO", typeof(string));
            dt.Columns.Add("PART_NAME", typeof(string));
            dt.Columns.Add("STUFFING_QTY", typeof(int));
            dt.Columns.Add("SCANNED_QTY", typeof(int));
            return dt;
        }

        private DataTable IsValidPartNo(string partNo)
        {
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"SELECT TOP 1 PART_NO, PART_NAME, STUFF_QTY
                             FROM PART_MASTER
                             WHERE PART_NO = @PartNo";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataTable scannedData = (DataTable)ViewState["ScannedData"];
            if (scannedData == null || scannedData.Rows.Count == 0)
            {
                lbalert.Text = "❌ No data to save.";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    // Generate new PACKING_NO
                    string packingNo = GenerateNextPackingNo(con, transaction);

                    // Process each row for PACKING table
                    foreach (DataRow row in scannedData.Rows)
                    {
                        string uniqNo = row["UNIQ_NO"].ToString();
                        string partNo = row["PART_NO"].ToString();
                        string partName = row["PART_NAME"].ToString();
                        int stuffingQty = Convert.ToInt32(row["STUFFING_QTY"]);
                        int qty = Convert.ToInt32(row["SCANNED_QTY"]);

                        // Validation - SCANNED_QTY must equal STUFFING_QTY
                        int totalScannedForPart = scannedData.AsEnumerable()
                            .Where(r => r["PART_NO"].ToString() == partNo)
                            .Sum(r => Convert.ToInt32(r["SCANNED_QTY"]));

                        if (totalScannedForPart < stuffingQty)
                        {
                            transaction.Rollback();
                            lbalert.Text = "❌ Scanned Qty cannot be less than STUFFING QTY.";
                            return;
                        }

                        if (totalScannedForPart > stuffingQty)
                        {
                            transaction.Rollback();
                            lbalert.Text = "❌ Scanned Qty exceeds STUFFING QTY.";
                            return;
                        }

                        // Insert into PACKING
                        string insertPackingQuery = @"INSERT INTO PACKING
                            (SERIAL_NO, PACKING_NO, PART_NO, PART_NAME, STUFF_QTY, QTY, F_TIME_STAMP, F_USER_STAMP, F_STATUS)
                            VALUES (@UniqNo, @PackingNo, @PartNo, @PartName, @StuffingQty, @Qty, GETDATE(), @Username, 'Open')";

                        using (SqlCommand cmd = new SqlCommand(insertPackingQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UniqNo", uniqNo);
                            cmd.Parameters.AddWithValue("@PackingNo", packingNo);
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            cmd.Parameters.AddWithValue("@PartName", partName);
                            cmd.Parameters.AddWithValue("@StuffingQty", stuffingQty);
                            cmd.Parameters.AddWithValue("@Qty", qty);
                            cmd.Parameters.AddWithValue("@Username", lbusername.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Insert into PACKING_DETAILS (grouped by part)
                    var groupedData = scannedData.AsEnumerable()
                        .GroupBy(r => new { PartNo = r["PART_NO"].ToString(), PartName = r["PART_NAME"].ToString() })
                        .Select(g => new
                        {
                            PartNo = g.Key.PartNo,
                            PartName = g.Key.PartName,
                            TotalQty = g.Sum(r => Convert.ToInt32(r["SCANNED_QTY"])),
                        });

                    string selectQuery = @"SELECT TOP 1 STUFF_QTY FROM PART_MASTER WHERE PART_NO = @PartNo";
                    string insertDetailsQuery = @"INSERT INTO PACKING_DETAILS
                        (PACKING_NO, PART_NO, PART_NAME, QTY, F_TIME_STAMP, F_USER_STAMP, F_STATUS, STUFF_QTY)
                        VALUES (@PackingNo, @PartNo, @PartName, @Qty, GETDATE(), @Username, 'Open', @StuffQty)";

                    foreach (var group in groupedData)
                    {
                        int stuffQty = 0;
                        using (SqlCommand selectCmd = new SqlCommand(selectQuery, con, transaction))
                        {
                            selectCmd.Parameters.AddWithValue("@PartNo", group.PartNo);
                            object result = selectCmd.ExecuteScalar();
                            if (result != null)
                            {
                                stuffQty = Convert.ToInt32(result);
                            }
                            else
                            {
                                transaction.Rollback();
                                lbalert.Text = $"❌ No STUFF_QTY found for PART_NO: {group.PartNo}";
                                return;
                            }
                        }

                        if (group.TotalQty != stuffQty)
                        {
                            transaction.Rollback();
                            lbalert.Text = $"❌ Scanned Qty ({group.TotalQty}) != STUFFING QTY ({stuffQty})";
                            return;
                        }

                        using (SqlCommand insertCmd = new SqlCommand(insertDetailsQuery, con, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@PackingNo", packingNo);
                            insertCmd.Parameters.AddWithValue("@PartNo", group.PartNo);
                            insertCmd.Parameters.AddWithValue("@PartName", group.PartName);
                            insertCmd.Parameters.AddWithValue("@Qty", group.TotalQty);
                            insertCmd.Parameters.AddWithValue("@Username", lbusername.Text);
                            insertCmd.Parameters.AddWithValue("@StuffQty", stuffQty);
                            insertCmd.ExecuteNonQuery();
                        }

                        // Update stock
                        string updateStock = @"UPDATE STOCK SET QTY = QTY - @Qty, 
                                             F_USER_STAMP = @User, F_TIME_STAMP = @Time 
                                             WHERE PART_ID = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(updateStock, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Qty", group.TotalQty);
                            cmd.Parameters.AddWithValue("@PartNo", group.PartNo);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Time", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        string updateStock7 = @"UPDATE STOCK 
                            SET PACKING_QTY = ISNULL(PACKING_QTY, 0) + @Qty, 
                                F_USER_STAMP = @User, 
                                F_TIME_STAMP = @Time 
                            WHERE PART_ID = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(updateStock7, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Qty", group.TotalQty);
                            cmd.Parameters.AddWithValue("@PartNo", group.PartNo);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Time", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    lbalert.Text = "✅ Data saved successfully! Packing No: " + packingNo;
                    ViewState["ScannedData"] = CreateScannedDataTable();
                    GridDetail.DataSource = null;
                    GridDetail.DataBind();
                    LoadMainGrid();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Utilities.LogErrors(ex);
                    lbalert.Text = "❌ Error: " + ex.Message;
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private string GenerateNextPackingNo(SqlConnection con, SqlTransaction transaction)
        {
            string financialYear = GetCurrentFinancialYear();
            string prefix = "SUFPKG" + financialYear;
            string lastPackingNo = null;

            string query = "SELECT TOP 1 PACKING_NO FROM PACKING WHERE PACKING_NO LIKE @fy + '%' ORDER BY PACKING_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.AddWithValue("@fy", prefix);
                object result = cmd.ExecuteScalar();
                lastPackingNo = result != null ? result.ToString() : null;
            }

            if (!string.IsNullOrEmpty(lastPackingNo))
            {
                string numberPart = lastPackingNo.Substring(prefix.Length);
                if (long.TryParse(numberPart, out long lastNumber))
                {
                    long nextNumber = lastNumber + 1;
                    return $"{prefix}{nextNumber.ToString("D8")}";
                }
            }

            return $"{prefix}00000001";
        }

        private string GetCurrentFinancialYear()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            int endYear = startYear + 1;
            string fy = (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
            return fy;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ViewState["ScannedData"] = CreateScannedDataTable();
            GridDetail.DataSource = null;
            GridDetail.DataBind();
            txtScan.Text = "";
            lbalert.Text = "🔄 Grid cleared.";
        }

        private void LoadMainGrid()
        {
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"SELECT ID, PACKING_NO, PART_NO, PART_NAME, STUFF_QTY, QTY
                         FROM PACKING_DETAILS
                         ORDER BY F_TIME_STAMP DESC";
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        GridMain.DataSource = dt;
                        GridMain.DataBind();
                        GridMain.Visible = true;
                    }
                    else
                    {
                        dt.Rows.Add(dt.NewRow());
                        GridMain.DataSource = dt;
                        GridMain.DataBind();
                        int columnCount = GridMain.Rows[0].Cells.Count;
                        GridMain.Rows[0].Cells.Clear();
                        GridMain.Rows[0].Cells.Add(new TableCell());
                        GridMain.Rows[0].Cells[0].ColumnSpan = columnCount;
                        GridMain.Rows[0].Cells[0].Text = "No Records Found";
                        GridMain.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                    }

                    if (GridMain.Rows.Count > 0)
                    {
                        GridMain.UseAccessibleHeader = true;
                        GridMain.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
        }
        private void UpdatePackingStatusToPrint(string packingNo, string partNo)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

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
                    cmd.Parameters.AddWithValue("@Username", lbusername.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        protected void Print_Command(object sender, CommandEventArgs e)
        {
            try
            {
                if (e.CommandName != "Print")
                    return;

                string recordId = e.CommandArgument?.ToString();
                if (string.IsNullOrEmpty(recordId))
                {
                    ShowError("Invalid record ID.");
                    return;
                }

                string connectionString = ConfigurationManager.ConnectionStrings["strcon"]?.ConnectionString;
                if (string.IsNullOrEmpty(connectionString))
                {
                    ShowError("Database connection string is missing.");
                    return;
                }

                string packingNo = string.Empty;
                string partNo = string.Empty;
                string partName = string.Empty;
                string stuffingQty = string.Empty;
                string qty = string.Empty;
                string createdDate = string.Empty;

                using (var con = new SqlConnection(connectionString))
                {
                    const string query = @"
                SELECT PACKING_NO, PART_NO, PART_NAME, STUFF_QTY, QTY, F_TIME_STAMP
                FROM PACKING_DETAILS
                WHERE ID = @ID";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@ID", SqlDbType.NVarChar).Value = recordId;
                        con.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                packingNo = reader["PACKING_NO"]?.ToString() ?? string.Empty;
                                partNo = reader["PART_NO"]?.ToString() ?? string.Empty;
                                partName = reader["PART_NAME"]?.ToString() ?? string.Empty;
                                stuffingQty = reader["STUFF_QTY"]?.ToString() ?? string.Empty;
                                qty = reader["QTY"]?.ToString() ?? string.Empty;
                                createdDate = reader["F_TIME_STAMP"]?.ToString() ?? string.Empty;
                            }
                            else
                            {
                                ShowError("No record found for the specified ID.");
                                return;
                            }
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

                var dr = dt.NewRow();
                dr["COMP_NAME"] = packingNo;
                dr["INV_NO_1"] = partNo;
                dr["PART_NAME"] = partName;
                dr["vendor_code"] = stuffingQty;
                dr["QTY"] = qty;

                DateTime invoiceDate;
                if (DateTime.TryParse(createdDate, out invoiceDate))
                {
                    dr["INVOICE_DATE"] = invoiceDate.ToString("dd-MMM-yyyy");
                }
                else
                {
                    dr["INVOICE_DATE"] = DBNull.Value;
                }

                dr["TARIFF_HEAD"] = string.Empty;
                dr["noc"] = string.Empty;
                dr["noc1"] = string.Empty;

                string qrText = $"{packingNo} {partNo}".Trim();
                using (var qrGenerator = new QRCoder.QRCodeGenerator())
                {
                    var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCoder.QRCodeGenerator.ECCLevel.Q);
                    using (var qrCode = new QRCoder.QRCode(qrCodeData))
                    {
                        using (var qrBitmap = qrCode.GetGraphic(20))
                        {
                            using (var ms = new MemoryStream())
                            {
                                qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                                dr["bar_code_image1"] = ms.ToArray();
                            }
                        }
                    }
                }

                dt.Rows.Add(dr);

                var report = new LocalReport();
                string rdlcPath = Server.MapPath("~/Account/PACKING.rdlc");
                if (!File.Exists(rdlcPath))
                {
                    ShowError("RDLC file not found.");
                    return;
                }

                report.ReportPath = rdlcPath;
                report.DataSources.Add(new ReportDataSource("MUL_INV_HMI", dt));

                byte[] reportBytes = report.Render("PDF");
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                string fileName = $"Packing_{SanitizeFileName(packingNo)}_{SanitizeFileName(partNo)}_{timestamp}.pdf";
                string tempFolder = Server.MapPath("~/TempDownloads");
                if (!Directory.Exists(tempFolder))
                {
                    Directory.CreateDirectory(tempFolder);
                }

                string filePath = Path.Combine(tempFolder, fileName);
                File.WriteAllBytes(filePath, reportBytes);

                string fileUrl = ResolveUrl($"~/TempDownloads/{fileName}");
                string script = $@"$('#pdfModal iframe').attr('src', '{fileUrl}');
                          $('#downloadBtn').attr('href', '{fileUrl}');
                          $('#pdfModal').modal('show');";
                UpdatePackingStatusToPrint(packingNo, partNo);
                ScriptManager.RegisterStartupScript(this, GetType(), "previewFile", script, true);
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                ShowError("An error occurred while generating the report. Please try again later.");
            }
        }

        private void ShowError(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('{HttpUtility.JavaScriptStringEncode(message)}');", true);
        }

        private string SanitizeFileName(string fileName)
        {
            return string.Join("_", fileName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        }
    }
}