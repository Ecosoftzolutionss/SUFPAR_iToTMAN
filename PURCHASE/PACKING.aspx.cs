using Microsoft.Reporting.WebForms;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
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
using System.Windows.Media.TextFormatting;
namespace IERP
{
    public partial class PACKING : System.Web.UI.Page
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
                lbusername.Text = Session["Username"]?.ToString() ?? "User"; // Set username from session
                DataTable dt = CreateScannedDataTable();
                ViewState["ScannedData"] = dt;
                LoadMainGrid(); // Load saved packing records on initial load
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
                txtManualPartNo.Visible = false;
               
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
            if (permission == "2")
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }
        //protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType != DataControlRowType.DataRow) return;
        //    // -----------------------------------------------------------------
        //    // 1. Find the LinkButton inside the ACTION column
        //    // -----------------------------------------------------------------
        //    LinkButton lnkPrint = e.Row.FindControl("lnkPrint") as LinkButton;
        //    if (lnkPrint == null) return; // safety
        //    // -----------------------------------------------------------------
        //    // 2. Get the permission string that you build in your page
        //    // -----------------------------------------------------------------
        //    // Assuming you already have the array/string `arr` in the row's DataItem
        //    // (or you can pull it from a hidden field / ViewState / Session)
        //    string userId = Session["id"]?.ToString();
        //    // -----------------------------------------------------------------
        //    string[] privileges = GetPrivileges(userId);
        //    // -----------------------------------------------------------------
        //    // 3. Hide the button unless arr.Length >= 80 && arr[69] == "2"
        //    // -----------------------------------------------------------------
        //    string permission = privileges[69]; // 0-based index
        //    lnkPrint.Visible = (permission == "2"); // show only for "2"
        //}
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

            // ✅ SAFE CHECK
            if (privileges != null && privileges.Length > 65)
            {
                lnkPrint.Visible = (privileges[65] == "2");
            }
            else
            {
                lnkPrint.Visible = false; // no permission / missing data
            }
        }

        private int GetAvailableStockForPart(string partNo)
        {
            int totalProduced = 0;
            int totalPacked = 0;
            int currentStock = 0;

            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    // 1. Net Produced from Work Order (PRODUCED_QTY - REJECT_QTY)
                //    string woQuery = @"
                //SELECT ISNULL(SUM(TRY_CAST(wd.PRODUCED_QTY AS INT)), 0) 
                //       - ISNULL(SUM(TRY_CAST(wd.REJECT_QTY AS INT)), 0) AS NetQty
                //FROM tbl_WorkOrder tw
                //JOIN WORKORDER_DETAILS wd ON tw.Item_No = wd.PART_NO
                //WHERE tw.Item_No = @partNo";

                //    using (SqlCommand cmd = new SqlCommand(woQuery, con))
                //    {
                //        cmd.Parameters.AddWithValue("@partNo", partNo);
                //        var result = cmd.ExecuteScalar();
                //        totalProduced = result == DBNull.Value ? 0 : Convert.ToInt32(result);
                //    }

                    // 2. Total Packed from PACKING_DETAILS


                    // 3. Current Physical Stock from STOCK table
                    string stockQuery = @"
                SELECT ISNULL(SUM(TRY_CAST(QTY AS INT)), 0)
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

            // Final available = MIN( WO Net, STOCK ) - Already Packed
            int availableFromWO = currentStock;
            int finalAvailable = availableFromWO;

            return finalAvailable;
        }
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
            if (string.IsNullOrEmpty(barcode))
            {
                lbalert.Text = "Please scan a valid barcode.";
                txtScan.Text = string.Empty;
                LoadMainGrid();
                txtScan.Focus();
                return;
            }
            try
            {
                if (barcode.Length < 8)
                {
                    lbalert.Text = "Invalid barcode format. Minimum length is 8 characters.";
                    txtScan.Text = string.Empty;
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }
                //string mpq = barcode.Substring(0, 4);
                //string uniqNo = barcode.Substring(4, 4);
                //string partNo = barcode.Substring(8);
                string mpq = barcode.Substring(0, 4);      // MPQ
                string uniqNo = barcode.Substring(4, 7);   // 0000028 (7 digits)
                string partNo = barcode.Substring(11);     // Remaining

                if (!int.TryParse(mpq, out int parsedMpq))
                {
                    lbalert.Text = "Invalid MPQ format in barcode. MPQ must be numeric.";
                    txtScan.Text = string.Empty;
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }
                DataTable partData = IsValidPartNo(partNo);
                if (partData.Rows.Count == 0)
                {
                    lbalert.Text = "Invalid Part No. Part does not exist in PART_MASTER.";
                    txtScan.Text = string.Empty;
                    txtScan.Text = "";
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }
                string allowedPartNo = ViewState["AllowedPartNo"]?.ToString();
                if (allowedPartNo == null)
                {
                    ViewState["AllowedPartNo"] = partNo;
                }
                else if (allowedPartNo != partNo)
                {
                    lbalert.Text = "Cannot scan a different PART_NO. Only the first scanned PART_NO is allowed.";
                    txtScan.Text = "";
                    txtScan.Focus();
                    return;
                }
                DataTable scannedData = ViewState["ScannedData"] as DataTable;
                if (scannedData == null)
                {
                    scannedData = CreateScannedDataTable();
                    ViewState["ScannedData"] = scannedData;
                }
                // 🚨 Check current total SCANNED_QTY for this PART_NO
                int alreadyScanned = scannedData.AsEnumerable()
                    .Where(r => r["PART_NO"].ToString() == partNo)
                    .Sum(r => Convert.ToInt32(r["SCANNED_QTY"]));
                int stuffingQty = Convert.ToInt32(partData.Rows[0]["STUFF_QTY"]);
                int availableStock = GetAvailableStockForPart(partNo);
                if (alreadyScanned + 1 > availableStock)
                {
                    lbalert.Text = $"Scan limit exceeded! Available WO Stock: {availableStock}, Already Scanned: {alreadyScanned}.";
                    txtScan.Text = "";
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }
                if (alreadyScanned + 1 > stuffingQty)
                {
                    lbalert.Text = "Scanned Qty exceeds the Stuffing Qty.";
                    txtScan.Text = "";
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }
                if (IsDuplicateInDatabase(uniqNo, partNo))
                {
                    lbalert.Text = "This barcode (UNIQ_NO + PART_NO) already exists in database.";
                    txtScan.Text = "";
                    LoadMainGrid();
                    txtScan.Focus();
                    return;
                }
                // Prevent duplicate UNIQ_NO for same PART_NO
                if (scannedData.Rows.Cast<DataRow>().Any(row =>
                    row["UNIQ_NO"].ToString() == uniqNo && row["PART_NO"].ToString() == partNo))
                {
                    lbalert.Text = "Duplicate scan detected for UNIQ_NO and PART_NO.";
                    txtScan.Text = "";
                    txtScan.Focus();
                    return;
                }
                // ✅ Add new row
                DataRow newRow = scannedData.NewRow();
                newRow["ID"] = Guid.NewGuid().ToString();
                newRow["UNIQ_NO"] = uniqNo;
                newRow["PART_NO"] = partNo;
                newRow["PART_NAME"] = partData.Rows[0]["PART_NAME"];
                newRow["STUFFING_QTY"] = stuffingQty;
                newRow["SCANNED_QTY"] = 1;
                scannedData.Rows.Add(newRow);
                ViewState["ScannedData"] = scannedData;
                GridDetail.DataSource = scannedData;
                GridDetail.DataBind();
                LoadMainGrid();
                lbalert.Text = "Data loaded successfully.";
                txtScan.Text = "";
                txtScan.Focus();
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error processing barcode: " + ex.Message;
            }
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
        protected void txtManualPartNo_TextChanged(object sender, EventArgs e)
        {
            string input = txtManualPartNo.Text.Trim();
            if (HasUnprintedPackingLabels())
            {
                lbalert.Text = "Please print all the labels first next.";
                txtScan.Text = string.Empty;
                LoadMainGrid();
                txtScan.Focus();
                return;
            }
            if (string.IsNullOrEmpty(input))
            {
                lbalert.Text = "Please enter a valid Part No and Qty.";
                txtManualPartNo.Text = "";
                LoadMainGrid();
                return;
            }
            //string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            //if (parts.Length != 2)
            //{
            //    lbalert.Text = "Invalid format. Enter PART_NO followed by space and QTY.";
            //    txtManualPartNo.Text = "";
            //    LoadMainGrid();
            //    return;
            //}
            //string partNo = parts[0].Trim();
            //if (!int.TryParse(parts[1].Trim(), out int enteredQty) || enteredQty <= 0)
            //{
            //    lbalert.Text = "Invalid QTY. Must be a positive integer.";
            //    txtManualPartNo.Text = "";
            //    LoadMainGrid();
            //    return;
            //}
            string normalized = input.Replace("\r\n", " ").Replace("\n", " ").Trim();

            int lastSpaceIndex = normalized.LastIndexOf(' ');
            if (lastSpaceIndex <= 0)
            {
                lbalert.Text = "Invalid format. Enter PART_NO followed by QTY.";
                txtManualPartNo.Text = "";
                LoadMainGrid();
                return;
            }

            string partNo = normalized.Substring(0, lastSpaceIndex).Trim();
            string qtyText = normalized.Substring(lastSpaceIndex + 1).Trim();

            if (!int.TryParse(qtyText, out int enteredQty) || enteredQty <= 0)
            {
                lbalert.Text = "Invalid QTY. Must be a positive integer.";
                txtManualPartNo.Text = "";
                LoadMainGrid();
                return;
            }

            try
            {
                DataTable partData = IsValidPartNo(partNo);
                if (partData.Rows.Count == 0)
                {
                    lbalert.Text = "Invalid Part No. Part does not exist in PART_MASTER.";
                    txtManualPartNo.Text = "";
                    LoadMainGrid();
                    return;
                }
                string allowedPartNo = ViewState["AllowedPartNo"]?.ToString();
                if (allowedPartNo == null)
                {
                    ViewState["AllowedPartNo"] = partNo;
                }
                else if (allowedPartNo != partNo)
                {
                    lbalert.Text = "Cannot enter a different PART_NO. Only the first entered PART_NO is allowed.";
                    txtManualPartNo.Text = "";
                    return;
                }
                string uniqNo = GenerateNextSufPkgSerial7();
                DataTable scannedData = ViewState["ScannedData"] as DataTable;
                if (scannedData == null)
                {
                    scannedData = CreateScannedDataTable();
                    ViewState["ScannedData"] = scannedData;
                }
                int alreadyScanned = scannedData.AsEnumerable()
                    .Where(r => r["PART_NO"].ToString() == partNo)
                    .Sum(r => Convert.ToInt32(r["SCANNED_QTY"]));
                int stuffingQty = Convert.ToInt32(partData.Rows[0]["STUFF_QTY"]);
                int availableStock = GetAvailableStockForPart(partNo);
                if (alreadyScanned + enteredQty > availableStock)
                {
                    lbalert.Text = $"Entry limit exceeded! Available WO Stock: {availableStock}, Already Entered: {alreadyScanned}.";
                    txtManualPartNo.Text = "";
                    LoadMainGrid();
                    return;
                }
                if (alreadyScanned + enteredQty > stuffingQty)
                {
                    lbalert.Text = "Entered Qty exceeds the Stuffing Qty.";
                    txtManualPartNo.Text = "";
                    LoadMainGrid();
                    return;
                }
                if (IsDuplicateInDatabase(uniqNo, partNo))
                {
                    lbalert.Text = "Generated UNIQ_NO already exists in database.";
                    txtManualPartNo.Text = "";
                    LoadMainGrid();
                    return;
                }
                if (scannedData.Rows.Cast<DataRow>().Any(row =>
                    row["UNIQ_NO"].ToString() == uniqNo && row["PART_NO"].ToString() == partNo))
                {
                    lbalert.Text = "Duplicate entry detected for UNIQ_NO and PART_NO.";
                    txtManualPartNo.Text = "";
                    return;
                }
                DataRow newRow = scannedData.NewRow();
                newRow["ID"] = Guid.NewGuid().ToString();
                newRow["UNIQ_NO"] = uniqNo;
                newRow["PART_NO"] = partNo;
                newRow["PART_NAME"] = partData.Rows[0]["PART_NAME"];
                newRow["STUFFING_QTY"] = stuffingQty;
                newRow["SCANNED_QTY"] = enteredQty;
                scannedData.Rows.Add(newRow);
                ViewState["ScannedData"] = scannedData;
                GridDetail.DataSource = scannedData;
                GridDetail.DataBind();
                LoadMainGrid();
                lbalert.Text = "Data entered successfully.";
                txtManualPartNo.Text = "";
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error processing entry: " + ex.Message;
            }
        }
        protected void chkManual_CheckedChanged(object sender, EventArgs e)
        {
            txtScan.Visible = !chkManual.Checked;
            txtManualPartNo.Visible = chkManual.Checked;
            txtScan.Text = "";
            txtManualPartNo.Text = "";
        }
        private string GenerateNextSufPkgSerial()
        {
            string fy = GetFinancialYear(); // 2526
            string prefix = "SUFPKG" + fy;
            string cs = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string sql = "SELECT TOP 1 SERIAL_NO FROM PACKING WHERE SERIAL_NO LIKE @p + '%' ORDER BY SERIAL_NO DESC";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@p", prefix);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        string last = result.ToString();
                        string num = last.Substring(prefix.Length);
                        long next = long.Parse(num) + 1;
                        return prefix + next.ToString("D8");
                    }
                }
            }
            return prefix + "00000001";
        }
        public string GenerateNextSufPkgSerial7()
        {
            string prefix = "SAT";   // Fixed prefix
            string cs = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string sql = @"
            SELECT TOP 1 SERIAL_NO 
            FROM PACKING 
            WHERE SERIAL_NO LIKE @prefix + '%' 
            ORDER BY SERIAL_NO DESC";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@prefix", prefix);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string lastSerial = result.ToString();   // SAT000000028
                        string numberPart = lastSerial.Substring(prefix.Length); // 000000028

                        long nextNumber = long.Parse(numberPart) + 1;

                        return prefix + nextNumber.ToString("D9"); // SAT000000029
                    }
                }
            }

            // DB lo em lekapothe
            return prefix + "000000001";
        }

        private string GetFinancialYear()
        {
            int month = DateTime.Today.Month;
            int year = month >= 4 ? DateTime.Today.Year : DateTime.Today.Year - 1;
            return (year % 100).ToString("D2") + ((year + 1) % 100).ToString("D2");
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
                        return dt; // Returns top 1 row if PART_NO exists, empty otherwise
                    }
                }
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataTable scannedData = (DataTable)ViewState["ScannedData"];
            if (scannedData == null || scannedData.Rows.Count == 0)
            {
                lbalert.Text = "No data to save.";
                return;
            }
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    // 🔑 Step 1: Generate new PACKING_NO
                    string packingNo = GenerateNextPackingNo(con, transaction);
                    // Process each row for PACKING table
                    foreach (DataRow row in scannedData.Rows)
                    {
                        string uniqNo = row["UNIQ_NO"].ToString();
                        string partNo = row["PART_NO"].ToString();
                        string partName = row["PART_NAME"].ToString();
                        int stuffingQty = Convert.ToInt32(row["STUFFING_QTY"]);
                        int qty = Convert.ToInt32(row["SCANNED_QTY"]);
                        // 🚨 Step 2: Validation - SCANNED_QTY must equal STUFF_QTY
                        int totalScannedForPart = scannedData.AsEnumerable()
                            .Where(r => r["PART_NO"].ToString() == partNo)
                            .Sum(r => Convert.ToInt32(r["SCANNED_QTY"]));
                        if (totalScannedForPart < stuffingQty)
                        {
                            transaction.Rollback();
                            lbalert.Text = "Scanned Qty cannot be less than the Stuffing Qty.";
                            return;
                        }
                        if (totalScannedForPart > stuffingQty)
                        {
                            transaction.Rollback();
                            lbalert.Text = "Scanned Qty exceeds the Stuffing Qty.";
                            return;
                        }
                        // ✅ Step 3: Insert into PACKING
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
                    // ✅ Step 4: Insert cumulative quantities into PACKING_DETAILS
                    var groupedData = scannedData.AsEnumerable()
                        .GroupBy(r => new { PartNo = r["PART_NO"].ToString(), PartName = r["PART_NAME"].ToString() })
                        .Select(g => new
                        {
                            PartNo = g.Key.PartNo,
                            PartName = g.Key.PartName,
                            TotalQty = g.Sum(r => Convert.ToInt32(r["SCANNED_QTY"])),
                        });
                    string selectQuery = @"SELECT TOP 1 STUFF_QTY
                                 FROM PART_MASTER
                                 WHERE PART_NO = @PartNo";
                    string insertDetailsQuery = @"INSERT INTO PACKING_DETAILS
                (PACKING_NO, PART_NO, PART_NAME, QTY, F_TIME_STAMP, F_USER_STAMP, F_STATUS, STUFF_QTY)
                VALUES (@PackingNo, @PartNo, @PartName, @Qty, GETDATE(), @Username, 'Open', @StuffQty)";
                    foreach (var group in groupedData)
                    {
                        // Fetch STUFF_QTY from PART_MASTER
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
                                lbalert.Text = $"No STUFF_QTY found for PART_NO: {group.PartNo}";
                                return;
                            }
                        }
                        // Validate cumulative quantity against STUFF_QTY
                        if (group.TotalQty != stuffQty)
                        {
                            transaction.Rollback();
                            lbalert.Text = $"Cumulative Scanned Qty ({group.TotalQty}) for PART_NO: {group.PartNo} does not match STUFF_QTY ({stuffQty})";
                            return;
                        }
                        // Insert into PACKING_DETAILS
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
                    // Commit the transaction
                    transaction.Commit();
                    lbalert.Text = "Data saved successfully. Packing No: " + packingNo;
                    // Clear ViewState and Grid
                    ViewState["ScannedData"] = CreateScannedDataTable();
                    ViewState["AllowedPartNo"] = null;
                    GridDetail.DataSource = null;
                    GridDetail.DataBind();
                    LoadMainGrid(); // Refresh main grid
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Utilities.LogErrors(ex);
                    lbalert.Text = "Error saving data: " + ex.Message;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private string GenerateNextPackingNo(SqlConnection con, SqlTransaction transaction)
        {
            // Get current financial year code like "2526", "2627"
            string financialYear = GetCurrentFinancialYear();
            string prefix = "SUFPKG" + financialYear; // Updated prefix
            string lastPackingNo = null;
            // Fetch the last PACKING_NO that starts with the current financial year
            string query = "SELECT TOP 1 PACKING_NO FROM PACKING WHERE PACKING_NO LIKE @fy + '%' ORDER BY PACKING_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.AddWithValue("@fy", prefix);
                object result = cmd.ExecuteScalar();
                lastPackingNo = result != null ? result.ToString() : null;
            }
            if (!string.IsNullOrEmpty(lastPackingNo))
            {
                // Extract the numeric part after prefix
                string numberPart = lastPackingNo.Substring(prefix.Length);
                if (long.TryParse(numberPart, out long lastNumber))
                {
                    long nextNumber = lastNumber + 1;
                    return $"{prefix}{nextNumber.ToString("D8")}";
                }
            }
            // If no record found, start from 00000001
            return $"{prefix}00000001";
        }
        private string GetCurrentFinancialYear()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            int endYear = startYear + 1;
            // Get last two digits of each year
            string fy = (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
            return fy;
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ViewState["ScannedData"] = CreateScannedDataTable(); // Clear ViewState
            ViewState["AllowedPartNo"] = null; // Reset allowed PART_NO
            GridDetail.DataSource = null;
            GridDetail.DataBind();
            txtScan.Text = "";
            lbalert.Text = "Grid cleared.";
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
                    // Optional: Ensure table header accessibility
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
                // 1️⃣ Validate and get the record ID
                string recordId = e.CommandArgument?.ToString();
                if (string.IsNullOrEmpty(recordId))
                {
                    ShowError("Invalid record ID.");
                    return;
                }
                // 2️⃣ Fetch data from the database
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
                // 3️⃣ Prepare DataTable for RDLC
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
                //dr["INVOICE_DATE"] = createdDate;
                DateTime invoiceDate;

                if (DateTime.TryParse(createdDate, out invoiceDate))
                {
                    dr["INVOICE_DATE"] = invoiceDate.ToString("dd-MMM-yyyy");
                }
                else
                {
                    dr["INVOICE_DATE"] = DBNull.Value; // or leave empty
                }
                // Placeholder for missing fields
                dr["TARIFF_HEAD"] = string.Empty;
                dr["noc"] = string.Empty;
                dr["noc1"] = string.Empty;
                // 4️⃣ Generate QR Code using QRCoder (recommended library)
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
                // 5️⃣ Load RDLC report
                var report = new LocalReport();
                string rdlcPath = Server.MapPath("~/Account/PACKING.rdlc");
                if (!File.Exists(rdlcPath))
                {
                    ShowError("RDLC file not found.");
                    return;
                }
                report.ReportPath = rdlcPath;
                report.DataSources.Add(new ReportDataSource("MUL_INV_HMI", dt));
                // 6️⃣ Render PDF to temp folder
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
                // 7️⃣ Show modal preview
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
        // Helper method to show error messages
        private void ShowError(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('{HttpUtility.JavaScriptStringEncode(message)}');", true);
        }
        // Helper method to sanitize file names
        private string SanitizeFileName(string fileName)
        {
            return string.Join("_", fileName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        }
    }
}