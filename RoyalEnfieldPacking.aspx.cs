using System;

namespace IERP
{
    public partial class RoyalEnfieldPacking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}



//using Microsoft.Reporting.WebForms;
//using System;
//using System.Configuration;
//using System.Data;
//using System.Data.SqlClient;
//using System.IO;
//using System.Linq;
//using System.Web.UI;
//using System.Web.UI.WebControls;

//namespace IERP
//{
//    public partial class RoyalEnfieldPacking : System.Web.UI.Page
//    {
//        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
//        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (Session["id"] == null)
//            {
//                Response.Redirect("~/Login.aspx");
//            }
//            lbusername.Text = Session["disname"].ToString();

//            if (!IsPostBack)
//            {
//                // CHANGED: no more FG Part dropdown to populate / wait on.
//                // Scan panel is open immediately; FG Part gets auto-detected on the first scan.
//                string _userId = Session["id"]?.ToString();
//                if (!string.IsNullOrEmpty(_userId))
//                {
//                    string[] privileges = GetPrivileges(_userId);
//                    SetVisibility(privileges);
//                }

//                pnlScan.Visible = true;
//                ResetPackingState();
//                LoadMainPackingGrid();
//                SetFocus(txtScan);
//            }
//        }

//        private string[] GetPrivileges(string userId)
//        {
//            const string sql = "SELECT [WEBPRIVILEGE] FROM [USER_MASTER] WHERE [USER_ID] = @uid";
//            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
//            using (var con = new SqlConnection(connStr))
//            using (var cmd = new SqlCommand(sql, con))
//            {
//                cmd.Parameters.AddWithValue("@uid", userId);
//                con.Open();
//                using (SqlDataReader rdr = cmd.ExecuteReader())
//                {
//                    if (rdr.Read())
//                    {
//                        string csv = rdr["WEBPRIVILEGE"].ToString();
//                        return csv.Split(',');
//                    }
//                }
//            }
//            return Array.Empty<string>();
//        }

//        private void SetVisibility(string[] arr)
//        {
//            bool hasSavePrivilege = arr.Length >= 80 && arr[65] == "2";
//            ViewState["HasSavePrivilege"] = hasSavePrivilege; // CHANGED: store privilege separately

//            // CHANGED: button now stays hidden until the whole FG family (BOM) is fully scanned,
//            // privilege alone no longer shows it immediately
//            btnSavePacking.Visible = false;
//        }

//        private bool HasSavePrivilege()
//        {
//            return ViewState["HasSavePrivilege"] is bool b && b;
//        }
//        // CHANGED: NEW - checks whether every BOM line (INPART_NO + USAGE) for the locked FG Part
//        // has been fully scanned in the current batch grid.
//        private bool IsFgFamilyFullyScanned(string fgPartNo, DataTable dt)
//        {
//            var bomRequirements = new System.Collections.Generic.Dictionary<string, decimal>();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = "SELECT INPART_NO, USAGE FROM BOM WHERE FGINPART_NO = @FgPartNo";
//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@FgPartNo", fgPartNo);
//                    conn.Open();
//                    using (SqlDataReader rdr = cmd.ExecuteReader())
//                    {
//                        while (rdr.Read())
//                        {
//                            string inPart = rdr["INPART_NO"].ToString();
//                            if (decimal.TryParse(rdr["USAGE"].ToString(), out decimal usageQty))
//                            {
//                                bomRequirements[inPart] = usageQty;
//                            }
//                        }
//                    }
//                }
//            }

//            if (bomRequirements.Count == 0)
//            {
//                return false;
//            }

//            foreach (var kvp in bomRequirements)
//            {
//                decimal scannedQty = dt.AsEnumerable().Count(r => r["INPART_NO"].ToString() == kvp.Key);
//                if (scannedQty < kvp.Value)
//                {
//                    return false; // still pending parts
//                }
//            }

//            return true; // all BOM parts for this FG fully scanned
//        }

//        // CHANGED: NEW - recomputes Save button visibility (privilege AND fully-scanned family)
//        private void UpdateSaveButtonVisibility()
//        {
//            string fgPartNo = ViewState["CurrentFgPartNo"] as string;
//            DataTable dt = ViewState["PackingData"] as DataTable;

//            if (string.IsNullOrEmpty(fgPartNo) || dt == null || !HasSavePrivilege())
//            {
//                btnSavePacking.Visible = false;
//                return;
//            }

//            btnSavePacking.Visible = IsFgFamilyFullyScanned(fgPartNo, dt);
//        }

//        private void ResetPackingState()
//        {
//            ViewState["PackingData"] = CreatePackingTable();
//            ViewState["ScannedKeys"] = new System.Collections.Generic.List<string>();
//            ViewState["CurrentFgPartNo"] = null;
//            BindPackingGrid();
//            lblScanAlert.Visible = false;
//            lblFgLockAlert.Visible = false;
//            lblDetectedFgPart.Visible = false;
//            lblDetectedFgPart.Text = string.Empty;
//            btnSavePacking.Visible = false; // CHANGED: hide save button until new batch is fully scanned again
//        }

//        private DataTable CreatePackingTable()
//        {
//            DataTable dt = new DataTable();
//            dt.Columns.Add("RUNNING_NO", typeof(string));
//            dt.Columns.Add("INPART_NO", typeof(string));
//            dt.Columns.Add("SCANNED_QTY", typeof(decimal));
//            dt.Columns.Add("USAGE", typeof(string));
//            return dt;
//        }

//        private void BindPackingGrid()
//        {
//            GridPacking.DataSource = ViewState["PackingData"] as DataTable;
//            GridPacking.DataBind();
//        }

//        // helper to build the combined duplicate-check key consistently everywhere
//        private string BuildScanKey(string runningNo, string partNo)
//        {
//            return runningNo.Trim().ToUpperInvariant() + "|" + partNo.Trim().ToUpperInvariant();
//        }

//        // CHANGED: NEW - looks up which FG Part this scanned INPART_NO belongs to (TOP 1 FGINPART_NO from BOM).
//        // This replaces the manual FG Part dropdown selection entirely.
//        private string GetFgPartNoFromBom(string inPartNo)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = "SELECT TOP 1 FGINPART_NO FROM BOM WHERE INPART_NO = @InPartNo";
//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@InPartNo", inPartNo);
//                    conn.Open();
//                    object result = cmd.ExecuteScalar();
//                    return result == null || result == DBNull.Value ? null : result.ToString();
//                }
//            }
//        }

//        protected void txtScan_TextChanged(object sender, EventArgs e)
//        {
//            lblScanAlert.Visible = false;

//            string scanned = txtScan.Text.Trim();
//            txtScan.Text = "";

//            if (string.IsNullOrWhiteSpace(scanned))
//            {
//                SetFocus(txtScan);
//                return;
//            }

//            int spaceIdx = scanned.IndexOf(' ');
//            if (spaceIdx < 1 || spaceIdx == scanned.Length - 1)
//            {
//                ShowScanAlert("Invalid scan format. Expected: <RunningNo> <PartNo>");
//                return;
//            }

//            string runningNo = scanned.Substring(0, spaceIdx).Trim();
//            string partNo = scanned.Substring(spaceIdx + 1).Trim();

//            // duplicate check on RUNNING_NO + PART_NO combination
//            string combinedKey = BuildScanKey(runningNo, partNo);

//            var scannedKeys = ViewState["ScannedKeys"] as System.Collections.Generic.List<string>;
//            if (scannedKeys == null)
//            {
//                scannedKeys = new System.Collections.Generic.List<string>();
//            }

//            if (scannedKeys.Contains(combinedKey))
//            {
//                ShowScanAlert("Already scanned: " + runningNo + " / " + partNo);
//                return;
//            }

//            if (IsRunningNoAlreadySaved(runningNo, partNo))
//            {
//                ShowScanAlert("Already scanned and saved previously: " + runningNo + " / " + partNo);
//                return;
//            }

//            // CHANGED: FG Part No is no longer chosen manually via dropdown.
//            // On the FIRST scan of a batch, auto-detect it from BOM (TOP 1 FGINPART_NO WHERE INPART_NO = scanned part)
//            // and lock it in for the rest of the batch. All later scans must belong to this same FG Part's BOM family.
//            string fgPartNo = ViewState["CurrentFgPartNo"] as string;

//            if (string.IsNullOrEmpty(fgPartNo))
//            {
//                fgPartNo = GetFgPartNoFromBom(partNo);
//                if (fgPartNo == null)
//                {
//                    ShowScanAlert("Part '" + partNo + "' is not linked to any FG Part in the BOM.");
//                    return;
//                }

//                if (IsFgPartLockedForUnprintedPacking(fgPartNo))
//                {
//                    lblFgLockAlert.Visible = true;
//                    lblFgLockAlert.Text = "FG Part No (" + fgPartNo + ") has an unprinted packing pending. Please print it first before starting a new one.";
//                    SetFocus(txtScan);
//                    return; // don't lock this FG part in - user can scan a part belonging to a different FG part
//                }

//                // Lock in the detected FG part for the rest of this batch
//                ViewState["CurrentFgPartNo"] = fgPartNo;
//                lblDetectedFgPart.Visible = true;
//                lblDetectedFgPart.Text = "FG Part No (auto-detected): " + fgPartNo;
//                lblFgLockAlert.Visible = false;
//            }

//            string usage = GetUsageFromBom(fgPartNo, partNo);
//            if (usage == null)
//            {
//                ShowScanAlert("Wrong part of the BOM for FG Part: " + fgPartNo);
//                return;
//            }

//            if (!IsPartFinishedGoods(partNo))
//            {
//                ShowScanAlert("Part '" + partNo + "' is not a FINISHED GOODS type part.");
//                return;
//            }

//            if (!decimal.TryParse(usage, out decimal usageLimit))
//            {
//                ShowScanAlert("Invalid USAGE value in BOM for part: " + partNo);
//                return;
//            }

//            DataTable dt = ViewState["PackingData"] as DataTable;
//            if (dt == null)
//            {
//                dt = CreatePackingTable();
//            }

//            decimal currentQty = dt.AsEnumerable().Count(r => r["INPART_NO"].ToString() == partNo);

//            if (currentQty >= usageLimit)
//            {
//                ShowScanAlert("Usage limit reached for part '" + partNo + "'. Max allowed: " + usageLimit);
//                return;
//            }

//            scannedKeys.Add(combinedKey);
//            ViewState["ScannedKeys"] = scannedKeys;

//            DataRow dr = dt.NewRow();
//            dr["RUNNING_NO"] = runningNo;
//            dr["INPART_NO"] = partNo;
//            dr["SCANNED_QTY"] = 1;
//            dr["USAGE"] = usage;
//            dt.Rows.Add(dr);

//            ViewState["PackingData"] = dt;
//            BindPackingGrid();
//            UpdateSaveButtonVisibility();
//            SetFocus(txtScan);
//        }

//        private bool IsPartFinishedGoods(string partNo)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PartNo AND [type] = 'FINISHED GOODS'";
//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@PartNo", partNo);
//                    conn.Open();
//                    int count = (int)cmd.ExecuteScalar();
//                    return count > 0;
//                }
//            }
//        }

//        // checks RUNNING_NO + INPART_NO combination
//        private bool IsRunningNoAlreadySaved(string runningNo, string partNo)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = "SELECT COUNT(*) FROM ROYAL_ENFIELD_PACKING_DETAILS WHERE RUNNING_NO = @RunningNo AND INPART_NO = @PartNo";
//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@RunningNo", runningNo);
//                    cmd.Parameters.AddWithValue("@PartNo", partNo);
//                    conn.Open();
//                    int count = (int)cmd.ExecuteScalar();
//                    return count > 0;
//                }
//            }
//        }

//        // checks if this OUTPART_NO already has an unprinted (STATUS <> 'PRINT') Royal Enfield packing record.
//        // If yes, that FG part is LOCKED until the existing one is printed.
//        private bool IsFgPartLockedForUnprintedPacking(string outPartNo)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = "SELECT COUNT(*) FROM ROYAL_ENFIELD_PACKING WHERE OUTPART_NO = @OutPartNo AND ISNULL(LTRIM(RTRIM(STATUS)), '') <> 'PRINT'";
//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@OutPartNo", outPartNo);
//                    conn.Open();
//                    int count = (int)cmd.ExecuteScalar();
//                    return count > 0;
//                }
//            }
//        }

//        // selects STATUS so the grid/DataKeyNames has what it needs; ID already selected for the Print button
//        private void LoadMainPackingGrid()
//        {
//            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
//            using (SqlConnection con = new SqlConnection(connStr))
//            {
//                string query = @"SELECT ID, OUTPART_NO, SEMI_PACKING_NO, QTY, STATUS
//                          FROM ROYAL_ENFIELD_PACKING
//                          ORDER BY F_TIME_STAMP DESC";
//                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
//                {
//                    DataTable dt = new DataTable();
//                    da.Fill(dt);

//                    if (dt.Rows.Count > 0)
//                    {
//                        GridMainPacking.DataSource = dt;
//                        GridMainPacking.DataBind();
//                        GridMainPacking.Visible = true;
//                    }
//                    else
//                    {
//                        dt.Rows.Add(dt.NewRow());
//                        GridMainPacking.DataSource = dt;
//                        GridMainPacking.DataBind();
//                        int columnCount = GridMainPacking.Rows[0].Cells.Count;
//                        GridMainPacking.Rows[0].Cells.Clear();
//                        GridMainPacking.Rows[0].Cells.Add(new TableCell());
//                        GridMainPacking.Rows[0].Cells[0].ColumnSpan = columnCount;
//                        GridMainPacking.Rows[0].Cells[0].Text = "No Records Found";
//                        GridMainPacking.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
//                    }

//                    // Optional: Ensure table header accessibility
//                    if (GridMainPacking.Rows.Count > 0)
//                    {
//                        GridMainPacking.UseAccessibleHeader = true;
//                        GridMainPacking.HeaderRow.TableSection = TableRowSection.TableHeader;
//                    }
//                }
//            }
//        }

//        private void ShowScanAlert(string message)
//        {
//            lblScanAlert.Visible = true;
//            lblScanAlert.Style["color"] = "red";
//            lblScanAlert.Text = message;
//            SetFocus(txtScan);
//        }

//        private string GetUsageFromBom(string fgPartNo, string inPartNo)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = "SELECT TOP 1 USAGE FROM BOM WHERE FGINPART_NO = @FgPartNo AND INPART_NO = @InPartNo";
//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@FgPartNo", fgPartNo);
//                    cmd.Parameters.AddWithValue("@InPartNo", inPartNo);
//                    conn.Open();
//                    object result = cmd.ExecuteScalar();
//                    return result == null || result == DBNull.Value ? null : result.ToString();
//                }
//            }
//        }

//        // SEMI_PACKING_NO format = FinancialYear(4) + Month(2) + Date(2) + running seq(3)
//        // e.g. FY 2025-26, on 18-Jul-2026 -> "25260718001", next scan same day -> "25260718002",
//        // next day resets back to 001 automatically since the prefix (FY+Month+Date) changes daily.
//        private string GenerateNextSemiPackingNo(SqlConnection conn)
//        {
//            string financialYear = GetCurrentFinancialYear(); // e.g. "2526"
//            string monthPart = DateTime.Today.ToString("MM");
//            string datePart = DateTime.Today.ToString("dd");

//            string prefix = financialYear + monthPart + datePart;

//            string lastNo = null;

//            string query = @"
//        SELECT TOP 1 SEMI_PACKING_NO
//        FROM ROYAL_ENFIELD_PACKING_DETAILS
//        WHERE SEMI_PACKING_NO LIKE @Prefix + '%'
//        ORDER BY SEMI_PACKING_NO DESC";

//            using (SqlCommand cmd = new SqlCommand(query, conn))
//            {
//                cmd.Parameters.AddWithValue("@Prefix", prefix);

//                object result = cmd.ExecuteScalar();
//                lastNo = result != null ? result.ToString() : null;
//            }

//            if (!string.IsNullOrEmpty(lastNo) && lastNo.StartsWith(prefix))
//            {
//                string numberPart = lastNo.Substring(prefix.Length);

//                if (int.TryParse(numberPart, out int lastNumber))
//                {
//                    // Last running number = 4 digits
//                    return prefix + (lastNumber + 1).ToString("D4");
//                }
//            }

//            // First running number = 000001
//            return prefix + "0001";
//        }

//        // same financial-year logic used in PACKING.aspx.cs (Apr-Mar cycle)
//        private string GetCurrentFinancialYear()
//        {
//            DateTime today = DateTime.Today;
//            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
//            int endYear = startYear + 1;
//            string fy = (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
//            return fy;
//        }

//        protected void btnSavePacking_Click(object sender, EventArgs e)
//        {
//            DataTable dt = ViewState["PackingData"] as DataTable;

//            if (dt == null || dt.Rows.Count == 0)
//            {
//                ShowScanAlert("Please scan at least one part before saving.");
//                return;
//            }

//            // CHANGED: FG Part now comes from the auto-detected ViewState value, not a dropdown selection
//            string fgPartNo = ViewState["CurrentFgPartNo"] as string;
//            if (string.IsNullOrEmpty(fgPartNo))
//            {
//                ShowScanAlert("No FG Part detected yet. Please scan a part first.");
//                return;
//            }

//            // defense-in-depth: re-validate no RUNNING_NO+INPART_NO duplicates exist within the batch itself
//            var duplicateWithinBatch = dt.AsEnumerable()
//                .GroupBy(r => new { RunningNo = r["RUNNING_NO"].ToString(), PartNo = r["INPART_NO"].ToString() })
//                .FirstOrDefault(g => g.Count() > 1);

//            if (duplicateWithinBatch != null)
//            {
//                ShowScanAlert("Duplicate Running No + Part No detected in current batch: " +
//                    duplicateWithinBatch.Key.RunningNo + " / " + duplicateWithinBatch.Key.PartNo);
//                return;
//            }

//            var partGroups = dt.AsEnumerable()
//                .GroupBy(r => r["INPART_NO"].ToString())
//                .Select(g => new { PartNo = g.Key, RequiredQty = g.Count() })
//                .ToList();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                string nextSemiPackingNo = GenerateNextSemiPackingNo(conn);

//                using (SqlTransaction transaction = conn.BeginTransaction())
//                {
//                    try
//                    {
//                        // re-check RUNNING_NO+INPART_NO against DB inside the transaction to guard against
//                        // another session saving the same combo between scan-time and save-time
//                        foreach (DataRow checkRow in dt.Rows)
//                        {
//                            string checkRunningNo = checkRow["RUNNING_NO"].ToString();
//                            string checkPartNo = checkRow["INPART_NO"].ToString();

//                            string dupCheckQuery = "SELECT COUNT(*) FROM ROYAL_ENFIELD_PACKING_DETAILS WHERE RUNNING_NO = @RunningNo AND INPART_NO = @PartNo";
//                            using (SqlCommand dupCmd = new SqlCommand(dupCheckQuery, conn, transaction))
//                            {
//                                dupCmd.Parameters.AddWithValue("@RunningNo", checkRunningNo);
//                                dupCmd.Parameters.AddWithValue("@PartNo", checkPartNo);
//                                int dupCount = (int)dupCmd.ExecuteScalar();
//                                if (dupCount > 0)
//                                {
//                                    transaction.Rollback();
//                                    ShowScanAlert("This Running No + Part No combination was already saved by another session: " + checkRunningNo + " / " + checkPartNo);
//                                    return;
//                                }
//                            }
//                        }

//                        foreach (var pg in partGroups)
//                        {
//                            decimal currentStock = 0;
//                            string stockQuery = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
//                            using (SqlCommand stockCmd = new SqlCommand(stockQuery, conn, transaction))
//                            {
//                                stockCmd.Parameters.AddWithValue("@PartNo", pg.PartNo);
//                                object stockResult = stockCmd.ExecuteScalar();
//                                currentStock = stockResult != null && stockResult != DBNull.Value ? Convert.ToDecimal(stockResult) : 0;
//                            }

//                            if (currentStock < pg.RequiredQty)
//                            {
//                                transaction.Rollback();
//                                ShowScanAlert("Insufficient stock for Part No: " + pg.PartNo + ". Required: " + pg.RequiredQty + ", Available: " + currentStock);
//                                return;
//                            }

//                            decimal issuedQty = pg.RequiredQty;
//                            string partNo = pg.PartNo;
//                            DateTime currentDate = DateTime.Today;

//                            string checkLedger = "SELECT COUNT(*) FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
//                            bool ledgerExists = false;
//                            using (SqlCommand cmd = new SqlCommand(checkLedger, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@PartNo", partNo);
//                                cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
//                                ledgerExists = (int)cmd.ExecuteScalar() > 0;
//                            }

//                            if (ledgerExists)
//                            {
//                                string updateLedger = @"UPDATE STOCK_LEDGER SET ISSUED_QTY = ISNULL(ISSUED_QTY,0) + @IssuedQty,
//                                                        [TIMESTAMP] = @Now, USER_STAMP = @User
//                                                        WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
//                                using (SqlCommand cmd = new SqlCommand(updateLedger, conn, transaction))
//                                {
//                                    cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
//                                    cmd.Parameters.AddWithValue("@PartNo", partNo);
//                                    cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
//                                    cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
//                                    cmd.ExecuteNonQuery();
//                                }
//                            }
//                            else
//                            {
//                                decimal openingQty = 0, openingVal = 0;
//                                string prevDay = @"SELECT TOP 1 ISNULL(SUM(CLOSING_QTY),0), ISNULL(SUM(CLOSING_VALUE),0)
//                                   FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
//                                   GROUP BY CAST([TIMESTAMP] AS DATE) ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
//                                using (SqlCommand cmd = new SqlCommand(prevDay, conn, transaction))
//                                {
//                                    cmd.Parameters.AddWithValue("@PartNo", partNo);
//                                    cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
//                                    using (SqlDataReader r = cmd.ExecuteReader())
//                                    {
//                                        if (r.Read())
//                                        {
//                                            openingQty = r.GetDecimal(0);
//                                            openingVal = r.GetDecimal(1);
//                                        }
//                                    }
//                                }

//                                string insertLedger = @"INSERT INTO STOCK_LEDGER
//                                    (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
//                                     ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
//                                    VALUES (@PartNo, @OQty, @OVal, 0, 0, @IssuedQty, 0, 0, @Now, @User)";
//                                using (SqlCommand cmd = new SqlCommand(insertLedger, conn, transaction))
//                                {
//                                    cmd.Parameters.AddWithValue("@PartNo", partNo);
//                                    cmd.Parameters.AddWithValue("@OQty", openingQty);
//                                    cmd.Parameters.AddWithValue("@OVal", openingVal);
//                                    cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
//                                    cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
//                                    cmd.ExecuteNonQuery();
//                                }
//                            }

//                            string updateStock = @"UPDATE STOCK SET QTY = QTY - @Qty,
//                                       F_USER_STAMP = @User, F_TIME_STAMP = @Time
//                                       WHERE PART_ID = @PartNo";
//                            using (SqlCommand updateCmd = new SqlCommand(updateStock, conn, transaction))
//                            {
//                                updateCmd.Parameters.AddWithValue("@Qty", pg.RequiredQty);
//                                updateCmd.Parameters.AddWithValue("@PartNo", pg.PartNo);
//                                updateCmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                updateCmd.Parameters.AddWithValue("@Time", DateTime.Now);
//                                updateCmd.ExecuteNonQuery();
//                            }
//                        }

//                        foreach (DataRow row in dt.Rows)
//                        {
//                            string query = @"
//INSERT INTO ROYAL_ENFIELD_PACKING_DETAILS
//(SEMI_PACKING_NO, INPART_NO, USAGE, SCANNED_QTY, OUTPART_NO, F_USER_STAMP, F_TIME_STAMP, STATUS, RUNNING_NO)
//VALUES
//(@SemiPackingNo, @InPartNo, @Usage, @ScannedQty, @OutPartNo, @UserStamp, @TimeStamp, @Status, @RunningNo)";

//                            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@SemiPackingNo", nextSemiPackingNo);
//                                cmd.Parameters.AddWithValue("@InPartNo", row["INPART_NO"].ToString());
//                                cmd.Parameters.AddWithValue("@Usage", row["USAGE"].ToString());
//                                cmd.Parameters.AddWithValue("@ScannedQty", Convert.ToDecimal(row["SCANNED_QTY"]));
//                                cmd.Parameters.AddWithValue("@OutPartNo", fgPartNo);
//                                cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text);
//                                cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now);
//                                cmd.Parameters.AddWithValue("@Status", "ACTIVE");
//                                cmd.Parameters.AddWithValue("@RunningNo", row["RUNNING_NO"].ToString());
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        decimal outputQty = 1;
//                        DateTime outCurrentDate = DateTime.Today;

//                        string checkOutLedger = "SELECT COUNT(*) FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
//                        bool outLedgerExists = false;
//                        using (SqlCommand cmd = new SqlCommand(checkOutLedger, conn, transaction))
//                        {
//                            cmd.Parameters.AddWithValue("@PartNo", fgPartNo);
//                            cmd.Parameters.AddWithValue("@CurrentDate", outCurrentDate);
//                            outLedgerExists = (int)cmd.ExecuteScalar() > 0;
//                        }

//                        if (outLedgerExists)
//                        {
//                            string updateOutLedger = @"UPDATE STOCK_LEDGER SET RECEIPT_QTY = ISNULL(RECEIPT_QTY,0) + @ReceiptQty,
//                                                        [TIMESTAMP] = @Now, USER_STAMP = @User
//                                                        WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
//                            using (SqlCommand cmd = new SqlCommand(updateOutLedger, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@ReceiptQty", outputQty);
//                                cmd.Parameters.AddWithValue("@PartNo", fgPartNo);
//                                cmd.Parameters.AddWithValue("@CurrentDate", outCurrentDate);
//                                cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                cmd.Parameters.AddWithValue("@Now", DateTime.Now);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            decimal outOpeningQty = 0, outOpeningVal = 0;
//                            string outPrevDay = @"SELECT TOP 1 ISNULL(SUM(CLOSING_QTY),0), ISNULL(SUM(CLOSING_VALUE),0)
//                               FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
//                               GROUP BY CAST([TIMESTAMP] AS DATE) ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
//                            using (SqlCommand cmd = new SqlCommand(outPrevDay, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@PartNo", fgPartNo);
//                                cmd.Parameters.AddWithValue("@CurrentDate", outCurrentDate);
//                                using (SqlDataReader r = cmd.ExecuteReader())
//                                {
//                                    if (r.Read())
//                                    {
//                                        outOpeningQty = r.GetDecimal(0);
//                                        outOpeningVal = r.GetDecimal(1);
//                                    }
//                                }
//                            }

//                            string insertOutLedger = @"INSERT INTO STOCK_LEDGER
//                                (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
//                                 ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
//                                VALUES (@PartNo, @OQty, @OVal, @ReceiptQty, 0, 0, 0, 0, @Now, @User)";
//                            using (SqlCommand cmd = new SqlCommand(insertOutLedger, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@PartNo", fgPartNo);
//                                cmd.Parameters.AddWithValue("@OQty", outOpeningQty);
//                                cmd.Parameters.AddWithValue("@OVal", outOpeningVal);
//                                cmd.Parameters.AddWithValue("@ReceiptQty", outputQty);
//                                cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                cmd.Parameters.AddWithValue("@Now", DateTime.Now);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        string checkOutStock = "SELECT COUNT(*) FROM STOCK WHERE PART_ID = @PartNo";
//                        bool outStockExists = false;
//                        using (SqlCommand cmd = new SqlCommand(checkOutStock, conn, transaction))
//                        {
//                            cmd.Parameters.AddWithValue("@PartNo", fgPartNo);
//                            outStockExists = (int)cmd.ExecuteScalar() > 0;
//                        }

//                        if (outStockExists)
//                        {
//                            string updateOutStock = @"UPDATE STOCK SET QTY = ISNULL(QTY,0) + @Qty,
//                                       F_USER_STAMP = @User, F_TIME_STAMP = @Time
//                                       WHERE PART_ID = @PartNo";
//                            using (SqlCommand cmd = new SqlCommand(updateOutStock, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@Qty", outputQty);
//                                cmd.Parameters.AddWithValue("@PartNo", fgPartNo);
//                                cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                cmd.Parameters.AddWithValue("@Time", DateTime.Now);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            string insertOutStock = @"INSERT INTO STOCK (PART_ID, QTY, F_USER_STAMP, F_TIME_STAMP)
//                                       VALUES (@PartNo, @Qty, @User, @Time)";
//                            using (SqlCommand cmd = new SqlCommand(insertOutStock, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@PartNo", fgPartNo);
//                                cmd.Parameters.AddWithValue("@Qty", outputQty);
//                                cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                cmd.Parameters.AddWithValue("@Time", DateTime.Now);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        string insertHeader = @"INSERT INTO ROYAL_ENFIELD_PACKING
//                            (OUTPART_NO, SEMI_PACKING_NO, QTY, F_USER_STAMP, F_TIME_STAMP, STATUS)
//                            VALUES (@OutPartNo, @SemiPackingNo, @Qty, @User, @Time, @Status)";
//                        using (SqlCommand cmd = new SqlCommand(insertHeader, conn, transaction))
//                        {
//                            cmd.Parameters.AddWithValue("@OutPartNo", fgPartNo);
//                            cmd.Parameters.AddWithValue("@SemiPackingNo", nextSemiPackingNo);
//                            cmd.Parameters.AddWithValue("@Qty", outputQty);
//                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                            cmd.Parameters.AddWithValue("@Time", DateTime.Now);
//                            cmd.Parameters.AddWithValue("@Status", "OPEN");
//                            cmd.ExecuteNonQuery();
//                        }

//                        transaction.Commit();

//                        // CHANGED: reset fully (clears CurrentFgPartNo, scan grid, labels) so the next batch
//                        // starts fresh and auto-detects a new FG Part from the next first scan
//                        pnlScan.Visible = true;
//                        ResetPackingState();
//                        LoadMainPackingGrid();

//                        lblScanAlert.Visible = true;
//                        lblScanAlert.Style["color"] = "green";
//                        lblScanAlert.Text = "Saved successfully. Semi Packing No: " + nextSemiPackingNo;
//                    }
//                    catch (Exception ex)
//                    {
//                        transaction.Rollback();
//                        ShowScanAlert("Error saving data: " + ex.Message);
//                        Utilities.LogErrors(ex);
//                    }
//                }
//            }
//        }

//        protected void btnClearPacking_Click(object sender, EventArgs e)
//        {
//            ResetPackingState();
//            txtScan.Text = "";
//            SetFocus(txtScan);
//            Response.Redirect(Request.RawUrl, false);
//        }

//        // Print icon click -> generates the semi-packing label PDF (same layout/pattern as PACKING page's Print_Command)
//        // and shows it in the pdfModal preview, then flips STATUS on ROYAL_ENFIELD_PACKING to 'PRINT'.
//        protected void PrintRoyalPacking_Command(object sender, CommandEventArgs e)
//        {
//            try
//            {
//                if (e.CommandName != "Print")
//                    return;

//                string recordId = e.CommandArgument?.ToString();
//                if (string.IsNullOrEmpty(recordId))
//                {
//                    ShowRoyalError("Invalid record ID.");
//                    return;
//                }

//                string semiPackingNo = string.Empty;
//                string outPartNo = string.Empty;
//                string outPartName = string.Empty;
//                string qty = string.Empty;
//                string createdDate = string.Empty;

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    const string query = @"
//                        SELECT rp.SEMI_PACKING_NO, rp.OUTPART_NO, pm.PART_NAME, rp.QTY, rp.F_TIME_STAMP
//                        FROM ROYAL_ENFIELD_PACKING rp
//                        LEFT JOIN PART_MASTER pm ON pm.PART_NO = rp.OUTPART_NO
//                        WHERE rp.ID = @ID";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.Add("@ID", SqlDbType.NVarChar).Value = recordId;
//                        conn.Open();
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                semiPackingNo = reader["SEMI_PACKING_NO"]?.ToString() ?? string.Empty;
//                                outPartNo = reader["OUTPART_NO"]?.ToString() ?? string.Empty;
//                                outPartName = reader["PART_NAME"]?.ToString() ?? string.Empty;
//                                qty = reader["QTY"]?.ToString() ?? string.Empty;
//                                createdDate = reader["F_TIME_STAMP"]?.ToString() ?? string.Empty;
//                            }
//                            else
//                            {
//                                ShowRoyalError("No record found for the specified ID.");
//                                return;
//                            }
//                        }
//                    }
//                }

//                var dt = new DataTable("MUL_INV_HMI");
//                dt.Columns.AddRange(new[]
//                {
//                    new DataColumn("PART_NO", typeof(string)),
//                    new DataColumn("PART_NAME", typeof(string)),
//                    new DataColumn("QTY", typeof(string)),
//                    new DataColumn("vendor_code", typeof(string)),
//                    new DataColumn("INV_NO_1", typeof(string)),
//                    new DataColumn("INVOICE_DATE", typeof(string)),
//                    new DataColumn("COMP_NAME", typeof(string)),
//                    new DataColumn("TARIFF_HEAD", typeof(string)),
//                    new DataColumn("noc", typeof(string)),
//                    new DataColumn("noc1", typeof(string)),
//                    new DataColumn("bar_code_image1", typeof(byte[]))
//                });

//                var dr = dt.NewRow();
//                dr["COMP_NAME"] = semiPackingNo;
//                dr["INV_NO_1"] = outPartNo;
//                dr["PART_NAME"] = outPartName;
//                dr["vendor_code"] = string.Empty;
//                dr["QTY"] = qty;

//                DateTime invoiceDate;
//                if (DateTime.TryParse(createdDate, out invoiceDate))
//                {
//                    dr["INVOICE_DATE"] = invoiceDate.ToString("dd-MMM-yyyy");
//                }
//                else
//                {
//                    dr["INVOICE_DATE"] = DBNull.Value;
//                }

//                dr["TARIFF_HEAD"] = string.Empty;
//                dr["noc"] = string.Empty;
//                dr["noc1"] = string.Empty;

//                string qrText = $"{semiPackingNo} {outPartNo}".Trim();
//                using (var qrGenerator = new QRCoder.QRCodeGenerator())
//                {
//                    var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCoder.QRCodeGenerator.ECCLevel.Q);
//                    using (var qrCode = new QRCoder.QRCode(qrCodeData))
//                    {
//                        using (var qrBitmap = qrCode.GetGraphic(20))
//                        {
//                            using (var ms = new MemoryStream())
//                            {
//                                qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
//                                dr["bar_code_image1"] = ms.ToArray();
//                            }
//                        }
//                    }
//                }

//                dt.Rows.Add(dr);

//                var report = new LocalReport();
//                // reuses the same label layout as the PACKING page. If Royal Enfield needs its own .rdlc,
//                // point this to that file instead (e.g. "~/Account/RoyalEnfieldPacking.rdlc").
//                string rdlcPath = Server.MapPath("~/Account/BULLET.rdlc");
//                if (!File.Exists(rdlcPath))
//                {
//                    ShowRoyalError("RDLC file not found.");
//                    return;
//                }
//                report.ReportPath = rdlcPath;
//                report.DataSources.Add(new ReportDataSource("MUL_INV_HMI", dt));

//                byte[] reportBytes = report.Render("PDF");
//                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
//                string fileName = $"RoyalPacking_{SanitizeRoyalFileName(semiPackingNo)}_{SanitizeRoyalFileName(outPartNo)}_{timestamp}.pdf";
//                string tempFolder = Server.MapPath("~/TempDownloads");
//                if (!Directory.Exists(tempFolder))
//                {
//                    Directory.CreateDirectory(tempFolder);
//                }
//                string filePath = Path.Combine(tempFolder, fileName);
//                File.WriteAllBytes(filePath, reportBytes);

//                string fileUrl = ResolveUrl($"~/TempDownloads/{fileName}");
//                string script = $@"$('#pdfModal iframe').attr('src', '{fileUrl}');
//                          $('#downloadBtn').attr('href', '{fileUrl}');
//                          $('#pdfModal').modal('show');";

//                UpdateRoyalPackingStatusToPrint(recordId);
//                LoadMainPackingGrid();

//                ScriptManager.RegisterStartupScript(this, GetType(), "previewRoyalFile", script, true);
//            }
//            catch (Exception ex)
//            {
//                Utilities.LogErrors(ex);
//                ShowRoyalError("An error occurred while generating the label. Please try again later.");
//            }
//        }

//        // flips ROYAL_ENFIELD_PACKING.STATUS to 'PRINT' after label is generated
//        private void UpdateRoyalPackingStatusToPrint(string id)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = @"UPDATE ROYAL_ENFIELD_PACKING
//                                  SET STATUS = 'PRINT', F_USER_STAMP = @User, F_TIME_STAMP = @Time
//                                  WHERE ID = @ID";
//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@ID", id);
//                    cmd.Parameters.AddWithValue("@User", lbusername.Text);
//                    cmd.Parameters.AddWithValue("@Time", DateTime.Now);
//                    conn.Open();
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }

//        private void ShowRoyalError(string message)
//        {
//            ScriptManager.RegisterStartupScript(this, GetType(), "royalAlert", $"alert('{System.Web.HttpUtility.JavaScriptStringEncode(message)}');", true);
//        }

//        private string SanitizeRoyalFileName(string fileName)
//        {
//            return string.Join("_", fileName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
//        }
//    }
//}