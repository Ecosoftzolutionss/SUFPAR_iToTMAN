using OfficeOpenXml;
using OfficeOpenXml.DataValidation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class Physical_Stock_Update : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                BindPart();
                BindPhysicalStockGrid();
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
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
            if (arr.Length < 100)
            {
                return;
            }
            string permission = arr[77];
            if (permission == "2")
            {
                btnSave.Visible = true;
                btnUploadExcel.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
                btnUploadExcel.Visible = false;
            }
        }

        private void BindPart()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT PART_NO, PART_NAME FROM PART_MASTER ORDER BY PART_NO";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                ddlPart.DataSource = dt;
                ddlPart.DataTextField = "DisplayText";
                ddlPart.DataValueField = "PART_NO";
                ddlPart.DataBind();
                ddlPart.Items.Insert(0, new ListItem("Select Part", ""));
            }
        }

        // ======================== MANUAL SAVE ========================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlPart.SelectedValue == "")
            {
                ShowMsg("Please select a Part", true);
                return;
            }
            if (!decimal.TryParse(txtQty.Text.Trim(), out decimal qty) || qty <= 0)
            {
                ShowMsg("Enter valid Quantity", true);
                return;
            }
            decimal signedQty = qty; // Always increase
            string partNo = ddlPart.SelectedValue;
            string partName = ddlPart.SelectedItem.Text.Split('|')[1].Trim();
            var items = new List<PhysicalItem>
            {
                new PhysicalItem { PartNumber = partNo, PartName = partName, Quantity = signedQty }
            };
            SaveAdjustment(items);
            BindPhysicalStockGrid();
            ClearForm();
            ShowMsg("Physical stock updated successfully", false);
        }

        // ======================== EXCEL TEMPLATE DOWNLOAD ========================
        protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage pck = new ExcelPackage())
            {
                var ws = pck.Workbook.Worksheets.Add("PhysicalStock");
                ws.Cells[1, 1].Value = "PART_ID";
                ws.Cells[1, 2].Value = "Physical_stock_qty";
                ws.Cells[1, 3].Value = "Adjustment Type";
                ws.Cells[1, 1, 1, 3].Style.Font.Bold = true;
                ws.Cells[1, 1, 1, 3].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[1, 1, 1, 3].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                var validation = ws.DataValidations.AddListValidation("C2:C10000");
                validation.ShowErrorMessage = true;
                validation.ErrorStyle = ExcelDataValidationWarningStyle.stop;
                validation.ErrorTitle = "Invalid Selection";
                validation.Error = "Please select either 'Increase' or 'Decrease'";
                validation.Formula.Values.Add("Increase");
                validation.Formula.Values.Add("Decrease");
                ws.Column(1).Width = 18;
                ws.Column(2).Width = 20;
                ws.Column(3).Width = 18;
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=Physical_Stock_Update_Template.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }
        }

        // ======================== EXCEL UPLOAD ========================
        protected void btnUploadExcel_Click(object sender, EventArgs e)
        {
            if (!fuExcel.HasFile)
            {
                ShowMsg("Please select an Excel file", true);
                return;
            }
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var partSummary = new Dictionary<string, (string PartName, decimal TotalQuantity, int OccurrenceCount)>();
            int invalidCount = 0;
            try
            {
                using (ExcelPackage package = new ExcelPackage(fuExcel.FileContent))
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets[0];
                    int rowCount = ws.Dimension?.Rows ?? 0;
                    for (int row = 2; row <= rowCount; row++)
                    {
                        string partNo = ws.Cells[row, 1].Text?.Trim();
                        string qtyText = ws.Cells[row, 2].Text?.Trim();
                        string adjType = ws.Cells[row, 3].Text?.Trim();
                        if (string.IsNullOrEmpty(partNo) || !decimal.TryParse(qtyText, out decimal qty) || qty <= 0 ||
                            string.IsNullOrEmpty(adjType) || !new[] { "Increase", "Decrease" }.Contains(adjType))
                        {
                            invalidCount++;
                            continue;
                        }
                        string partName = GetPartName(partNo);
                        if (string.IsNullOrEmpty(partName))
                        {
                            invalidCount++;
                            continue;
                        }
                        decimal signedQty = adjType == "Increase" ? qty : -qty;
                        if (partSummary.ContainsKey(partNo))
                        {
                            var existing = partSummary[partNo];
                            partSummary[partNo] = (
                                existing.PartName,
                                existing.TotalQuantity + signedQty,
                                existing.OccurrenceCount + 1
                            );
                        }
                        else
                        {
                            partSummary[partNo] = (partName, signedQty, 1);
                        }
                    }
                }
                if (partSummary.Count == 0)
                {
                    ShowMsg("No valid data found in Excel file", true);
                    return;
                }
                var finalItems = new List<PhysicalItem>();
                var duplicateInfo = new List<string>();
                foreach (var entry in partSummary)
                {
                    if (entry.Value.TotalQuantity == 0) continue;
                    finalItems.Add(new PhysicalItem
                    {
                        PartNumber = entry.Key,
                        PartName = entry.Value.PartName,
                        Quantity = entry.Value.TotalQuantity
                    });
                    if (entry.Value.OccurrenceCount > 1)
                    {
                        duplicateInfo.Add(
                            $"Part {entry.Key} - {entry.Value.OccurrenceCount} times in Excel → Net Qty {entry.Value.TotalQuantity}"
                        );
                    }
                }
                if (finalItems.Count == 0)
                {
                    ShowMsg("All adjustments net to zero. No changes made.", false);
                    return;
                }
                SaveAdjustment(finalItems);
                string msg = $"Adjustment successful! {finalItems.Count} unique items processed.<br/>";
                if (invalidCount > 0)
                {
                    msg += $"Ignored/Invalid rows: {invalidCount}<br/>";
                }
                if (duplicateInfo.Count > 0)
                {
                    msg += "<br/><b>Duplicates handled (netted):</b><br/>" +
                           string.Join("<br/>", duplicateInfo);
                }
                ShowMsg(msg, invalidCount > 0 || duplicateInfo.Count > 0);
                BindPhysicalStockGrid();
            }
            catch (Exception ex)
            {
                ShowMsg("Error: " + ex.Message, true);
            }
        }

        // ======================== MAIN SAVE METHOD ========================
        private void SaveAdjustment(List<PhysicalItem> items)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string user = Session["disname"]?.ToString() ?? "System";
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        List<PhysicalItem> increaseItems = items.Where(i => i.Quantity > 0).ToList();
                        List<PhysicalItem> decreaseItems = items.Where(i => i.Quantity < 0).ToList();

                        // Handle Increases
                        if (increaseItems.Any())
                        {
                            string grNumber = null;
                            string geNumber = null;
                            bool hasNonFinishedGoods = false;
                            foreach (var item in increaseItems)
                            {
                                decimal qty = item.Quantity;
                                string partType = GetPartType(conn, tran, item.PartNumber);
                                //bool isNonFinishedGoods = !new[] { "FINISHED GOODS", "SUB-FG" }.Contains(partType);
                                //if (isNonFinishedGoods) hasNonFinishedGoods = true;
                                //if (isNonFinishedGoods)
                                //{
                                    if (grNumber == null)
                                    {
                                        grNumber = GenerateNextGRNumber(conn, tran);
                                        geNumber = "PHY" + DateTime.Now.ToString("yyyyMMddHHmmss");
                                    }
                                    InsertGRDetails(conn, tran, geNumber, grNumber, item.PartNumber, item.PartName, qty, user);
                                    InsertStoreTransaction(conn, tran, grNumber, "PHYSICAL", "A", item.PartNumber, item.PartName, qty, user);
                                //}
                                UpdatePhysicalStock(conn, tran, item.PartNumber, qty, user);
                                UpdateStockLedgerForIncrease(conn, tran, item.PartNumber, qty, user);
                            }
                            if (hasNonFinishedGoods)
                            {
                                InsertGRHeader(conn, tran, geNumber, grNumber, user);
                            }
                        }

                        // Handle Decreases
                        if (decreaseItems.Any())
                        {
                            string msNo = GenerateNextMSNumber(conn, tran);
                            string matReqNo = "PHYSICAL-ADJUSTMENT";
                            string woNo = "PHYSICAL";
                            foreach (var item in decreaseItems)
                            {
                                decimal issuedQty = -item.Quantity;
                                string partType = GetPartType(conn, tran, item.PartNumber);
                                bool isProducedItem = new[] { "FINISHED GOODS", "SUB-FG" }.Contains(partType);
                                decimal currentStock = GetStockQty(conn, tran, item.PartNumber);
                                if (currentStock < issuedQty)
                                {
                                    throw new Exception($"Insufficient stock for Part No: {item.PartNumber}. Available: {currentStock}");
                                }
                                if (isProducedItem)
                                {
                                    UpdateStockSubtract(conn, tran, item.PartNumber, issuedQty, user);
                                    InsertMaterialIssue(conn, tran, matReqNo, item.PartNumber, item.PartName, issuedQty, user, msNo, woNo, null);
                                }
                                else
                                {
                                    DataTable dt = GetStoreTransactionsForFIFO(conn, tran, item.PartNumber);
                                    if (dt.Rows.Count == 0)
                                    {
                                        throw new Exception($"No available stock details for Part No: {item.PartNumber}");
                                    }
                                    decimal remaining = issuedQty;
                                    List<string> grNos = new List<string>();
                                    List<decimal> deductedQuantities = new List<decimal>();
                                    foreach (DataRow dr in dt.Rows)
                                    {
                                        if (remaining <= 0) break;
                                        decimal thisQty = Convert.ToDecimal(dr["QTY"]);
                                        decimal deductThis = Math.Min(thisQty, remaining);
                                        UpdateStoreTransactionSubtract(conn, tran, Convert.ToInt32(dr["ID"]), deductThis, user);
                                        grNos.Add(dr["GR_NO"].ToString());
                                        deductedQuantities.Add(deductThis);
                                        remaining -= deductThis;
                                    }
                                    if (remaining > 0)
                                    {
                                        throw new Exception($"Insufficient detailed stock for Part No: {item.PartNumber}");
                                    }
                                    UpdateStockSubtract(conn, tran, item.PartNumber, issuedQty, user);
                                    for (int i = 0; i < grNos.Count; i++)
                                    {
                                        InsertMaterialIssue(conn, tran, matReqNo, item.PartNumber, item.PartName, deductedQuantities[i], user, msNo, woNo, grNos[i]);
                                    }
                                }
                                UpdateStockLedgerForDecrease(conn, tran, item.PartNumber, issuedQty, user);
                            }
                        }

                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        throw new Exception("Transaction failed: " + ex.Message, ex);
                    }
                }
            }
        }

        // ======================== HELPER METHODS ========================

        private string GetPartType(SqlConnection conn, SqlTransaction tran, string partNo)
        {
            string sql = "SELECT [type] FROM [PART_MASTER] WHERE PART_NO = @PartNo";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                return (string)cmd.ExecuteScalar() ?? "";
            }
        }

        private decimal GetStockQty(SqlConnection conn, SqlTransaction tran, string partNo)
        {
            string sql = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private DataTable GetStoreTransactionsForFIFO(SqlConnection conn, SqlTransaction tran, string partNo)
        {
            string sql = @"
                SELECT GRN.GR_NO, GRN.GR_DATE, GRN.PART_NO, ST.QTY, ST.ID
                FROM GOODS_RECEIPT_DETAILS GRN
                JOIN STORE_TRANSACTION ST ON GRN.GR_NO = ST.GR_NO AND GRN.PART_NO = ST.PART_NO
                WHERE GRN.PART_NO = @PartNo AND ST.QTY > 0
                ORDER BY GRN.GR_DATE ASC";
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        private void InsertGRDetails(SqlConnection conn, SqlTransaction tran, string geNumber, string grNumber, string partNo, string partName, decimal qty, string user)
        {
            string sql = @"
                INSERT INTO GOODS_RECEIPT_DETAILS
                (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, PART_NO, PART_NAME, INV_DCQTY, ACTUAL_QTY,
                 RATE, TOTAL_AMT, SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE,
                 MC_NO, MILL_CODE, USERSTAMP, TIMESTAMP, COMP_NAME, Duty)
                VALUES
                (@GE, GETDATE(), @GR, GETDATE(), '', @PartNo, @PartName, @InvQty, @ActQty,
                 0, 0, 0, 0, 0, 0, 0, 0,
                 '0', '0', @User, GETDATE(), 'Physical Stock Update', 0)";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@GE", geNumber);
                cmd.Parameters.AddWithValue("@GR", grNumber);
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@PartName", partName);
                cmd.Parameters.AddWithValue("@InvQty", qty);
                cmd.Parameters.AddWithValue("@ActQty", qty);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertStoreTransaction(SqlConnection conn, SqlTransaction tran, string grNumber, string storeName, string rackNo, string partNo, string partName, decimal qty, string user)
        {
            string sql = @"
                INSERT INTO STORE_TRANSACTION
                (GR_NO, STORE_NAME, RACK_NO, PART_NO, PART_NAME, QTY, QTYKGS, TIMESTAMP, USERSTAMP, STATUS)
                VALUES
                (@GR, @StoreName, @RackNo, @PartNo, @PartName, @Qty, @Qty, GETDATE(), @User, 'OPEN')";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@GR", grNumber);
                cmd.Parameters.AddWithValue("@StoreName", storeName);
                cmd.Parameters.AddWithValue("@RackNo", rackNo);
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@PartName", partName);
                cmd.Parameters.AddWithValue("@Qty", qty);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertGRHeader(SqlConnection conn, SqlTransaction tran, string geNumber, string grNumber, string user)
        {
            string sql = @"
                INSERT INTO GOODS_RECEIPT
                (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, INV_DC_NO, INV_DC_DATE,
                 COMPANY_ID, COMPANY_NAME, VEHICLE_NO, TOTAL_AMT, TAX_AMT, NET_AMT,
                 CGST_AMT, SGST_AMT, IGST_AMT, USERSTAMP, TIMESTAMP, TYPE)
                VALUES
                (@GE, GETDATE(), @GR, GETDATE(), '', 'Physical Update', GETDATE(),
                 '', 'Internal Physical Adjustment', '',
                 0, 0, 0, 0, 0, 0,
                 @User, GETDATE(), 'PHYSICAL')";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@GE", geNumber);
                cmd.Parameters.AddWithValue("@GR", grNumber);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdatePhysicalStock(SqlConnection conn, SqlTransaction tran, string partNo, decimal qty, string user)
        {
            string sql = @"
                IF EXISTS (SELECT 1 FROM STOCK WHERE PART_ID = @PART)
                BEGIN
                    UPDATE STOCK SET
                        QTY = ISNULL(QTY,0) + @QTY,
                        Physical_stock_qty = ISNULL(Physical_stock_qty,0) + @QTY,
                        Physical_stock_status = 1,
                        F_USER_STAMP = @USER,
                        PHY_TIME_STAMP = GETDATE(),F_TIME_STAMP = GETDATE()
                    WHERE PART_ID = @PART
                END
                ELSE
                BEGIN
                    INSERT INTO STOCK
                    (PART_ID, QTY, Physical_stock_qty, Physical_stock_status, F_STATUS, F_USER_STAMP, PHY_TIME_STAMP, QTY_KG,F_TIME_STAMP)
                    VALUES
                    (@PART, @QTY, @QTY, 1, 'NEW', @USER, GETDATE(), @QTY,GETDATE())
                END";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@PART", partNo);
                cmd.Parameters.AddWithValue("@QTY", qty);
                cmd.Parameters.AddWithValue("@USER", user);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateStockLedgerForIncrease(
            SqlConnection conn,
            SqlTransaction tran,
            string partNo,
            decimal receiptQty,
            string user)
        {
            DateTime currentDate = DateTime.Today;
            // Check if today's record exists
            string checkSql = @"
                SELECT COUNT(*) 
                FROM STOCK_LEDGER 
                WHERE PART_NO = @PartNo 
                  AND CAST([TIMESTAMP] AS DATE) = @Today";
            bool exists = false;
            using (SqlCommand cmd = new SqlCommand(checkSql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@Today", currentDate);
                exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            if (exists)
            {
                // UPDATE existing today's record
                string updateSql = @"
                    UPDATE STOCK_LEDGER 
                    SET 
                        RECEIPT_QTY = ISNULL(RECEIPT_QTY, 0) + @ReceiptQty,
                        [TIMESTAMP] = @Now,
                        USER_STAMP = @User
                    WHERE PART_NO = @PartNo 
                      AND CAST([TIMESTAMP] AS DATE) = @Today";
                using (SqlCommand cmd = new SqlCommand(updateSql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@ReceiptQty", receiptQty);
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@Today", currentDate);
                    cmd.Parameters.AddWithValue("@User", user);
                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                // INSERT new record for today
                decimal openingQty = 0m;
                decimal openingValue = 0m;
                string openingSql = @"
                    SELECT TOP 1 
                        ISNULL(CLOSING_QTY, 0), 
                        ISNULL(CLOSING_VALUE, 0)
                    FROM STOCK_LEDGER 
                    WHERE PART_NO = @PartNo 
                      AND CAST([TIMESTAMP] AS DATE) < @Today
                    ORDER BY [TIMESTAMP] DESC";
                using (SqlCommand cmd = new SqlCommand(openingSql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@Today", currentDate);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            openingQty = rdr.GetDecimal(0);
                            openingValue = rdr.GetDecimal(1);
                        }
                    }
                }
                string insertSql = @"
                    INSERT INTO STOCK_LEDGER
                    (
                        PART_NO, 
                        OPENING_STOCK_QTY, 
                        OPENING_STOCK_VALUE, 
                        RECEIPT_QTY, 
                        RECEIPT_VALUE,
                        ISSUED_QTY, 
                        RETURN_QTY, 
                        RETURN_VALUE, 
                        [TIMESTAMP], 
                        USER_STAMP
                    )
                    VALUES
                    (
                        @PartNo, @OpenQty, @OpenVal, @ReceiptQty, 0, 
                        0, 0, 0, @Now, @User
                    )";
                using (SqlCommand cmd = new SqlCommand(insertSql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@OpenQty", openingQty);
                    cmd.Parameters.AddWithValue("@OpenVal", openingValue);
                    cmd.Parameters.AddWithValue("@ReceiptQty", receiptQty);
                    cmd.Parameters.AddWithValue("@User", user);
                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void UpdateStockLedgerForDecrease(
            SqlConnection conn,
            SqlTransaction tran,
            string partNo,
            decimal issuedQty,
            string user)
        {
            DateTime currentDate = DateTime.Today;
            // Check if today's record exists
            string checkSql = @"
                SELECT COUNT(*) 
                FROM STOCK_LEDGER 
                WHERE PART_NO = @PartNo 
                  AND CAST([TIMESTAMP] AS DATE) = @Today";
            bool exists = false;
            using (SqlCommand cmd = new SqlCommand(checkSql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@Today", currentDate);
                exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            if (exists)
            {
                // UPDATE existing today's record
                string updateSql = @"
                    UPDATE STOCK_LEDGER 
                    SET 
                        ISSUED_QTY = ISNULL(ISSUED_QTY, 0) + @IssuedQty,
                        [TIMESTAMP] = @Now,
                        USER_STAMP = @User
                    WHERE PART_NO = @PartNo 
                      AND CAST([TIMESTAMP] AS DATE) = @Today";
                using (SqlCommand cmd = new SqlCommand(updateSql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@Today", currentDate);
                    cmd.Parameters.AddWithValue("@User", user);
                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                // INSERT new record for today
                decimal openingQty = 0m;
                decimal openingValue = 0m;
                string openingSql = @"
                    SELECT TOP 1 
                        ISNULL(CLOSING_QTY, 0), 
                        ISNULL(CLOSING_VALUE, 0)
                    FROM STOCK_LEDGER 
                    WHERE PART_NO = @PartNo 
                      AND CAST([TIMESTAMP] AS DATE) < @Today
                    ORDER BY [TIMESTAMP] DESC";
                using (SqlCommand cmd = new SqlCommand(openingSql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@Today", currentDate);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            openingQty = rdr.GetDecimal(0);
                            openingValue = rdr.GetDecimal(1);
                        }
                    }
                }
                string insertSql = @"
                    INSERT INTO STOCK_LEDGER
                    (
                        PART_NO, 
                        OPENING_STOCK_QTY, 
                        OPENING_STOCK_VALUE, 
                        RECEIPT_QTY, 
                        RECEIPT_VALUE,
                        ISSUED_QTY, 
                        RETURN_QTY, 
                        RETURN_VALUE, 
                        [TIMESTAMP], 
                        USER_STAMP
                    )
                    VALUES
                    (
                        @PartNo, @OpenQty, @OpenVal, 0, 0, 
                        @IssuedQty, 0, 0, @Now, @User
                    )";
                using (SqlCommand cmd = new SqlCommand(insertSql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@OpenQty", openingQty);
                    cmd.Parameters.AddWithValue("@OpenVal", openingValue);
                    cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
                    cmd.Parameters.AddWithValue("@User", user);
                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void UpdateStockSubtract(SqlConnection conn, SqlTransaction tran, string partNo, decimal qty, string user)
        {
            string sql = @"UPDATE STOCK SET QTY = QTY - @Qty,
                           F_USER_STAMP = @User, PHY_TIME_STAMP = GETDATE(),F_TIME_STAMP = GETDATE()
                           WHERE PART_ID = @PartNo";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@Qty", qty);
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateStoreTransactionSubtract(SqlConnection conn, SqlTransaction tran, int id, decimal qty, string user)
        {
            string sql = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Deduct, USERSTAMP = @User, TIMESTAMP = GETDATE() WHERE ID = @ID";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@Deduct", qty);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertMaterialIssue(SqlConnection conn, SqlTransaction tran, string matReqNo, string partNo, string partName, decimal issuedQty, string user, string msNo, string woNo, string grNo)
        {
            string sql = @"
                INSERT INTO MATERIAL_ISSUE
                (MATREQ_NO, PART_NO, PART_NAME, ISSUED_QTY, STATUS, USER_STAMP, TIME_STAMP, MS_NO, WO_NO, GR_NO)
                VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, 'ISSUED', @USER_STAMP, GETDATE(), @MS_NO, @WO_NO, @GR_NO)";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                cmd.Parameters.AddWithValue("@PART_NAME", partName);
                cmd.Parameters.AddWithValue("@ISSUED_QTY", issuedQty);
                cmd.Parameters.AddWithValue("@USER_STAMP", user);
                cmd.Parameters.AddWithValue("@MS_NO", msNo);
                cmd.Parameters.AddWithValue("@WO_NO", woNo);
                cmd.Parameters.AddWithValue("@GR_NO", (object)grNo ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        private string GenerateNextGRNumber(SqlConnection conn, SqlTransaction tran)
        {
            string financialYear = GetCurrentFinancialYear();
            string prefix = "PHYGRN" + financialYear;
            string query = @"
                SELECT TOP 1 GR_NO
                FROM GOODS_RECEIPT_DETAILS
                WHERE GR_NO LIKE @Prefix + '%'
                ORDER BY GR_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, conn, tran))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string lastGRNo = result.ToString();
                    string numericPart = lastGRNo.Substring(prefix.Length);
                    if (long.TryParse(numericPart, out long lastNumber))
                    {
                        return prefix + (lastNumber + 1).ToString("D8");
                    }
                }
            }
            return prefix + "00000001";
        }

        private string GenerateNextMSNumber(SqlConnection conn, SqlTransaction tran)
        {
            string financialYear = GetCurrentFinancialYear();
            string prefix = "PHY" + financialYear;
            string query = @"
                SELECT TOP 1 MS_NO
                FROM MATERIAL_ISSUE
                WHERE MS_NO LIKE @Prefix + '%'
                ORDER BY MS_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, conn, tran))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string lastMSNo = result.ToString();
                    string numericPart = lastMSNo.Substring(prefix.Length);
                    if (long.TryParse(numericPart, out long lastNumber))
                    {
                        return prefix + (lastNumber + 1).ToString("D8");
                    }
                }
            }
            return prefix + "00000001";
        }

        private string GetCurrentFinancialYear()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            int endYear = startYear + 1;
            return (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
        }

        private string GetPartName(string partNo)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT PART_NAME FROM PART_MASTER WHERE PART_NO = @Part";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Part", partNo);
                    con.Open();
                    object res = cmd.ExecuteScalar();
                    return res?.ToString() ?? "";
                }
            }
        }

        // ======================== Grid & Helpers ========================
        private void BindPhysicalStockGrid()
        {
            string sql = @"
                SELECT
                    S.PART_ID,
                    PM.PART_NAME AS PARTNAME,
                    ISNULL(S.QTY,0) AS QTY,
                    ISNULL(S.Physical_stock_qty,0) AS Physical_stock_qty,
                    ISNULL(S.QTY,0) - ISNULL(S.Physical_stock_qty,0) AS Stock_Origin_Qty,
                    S.F_USER_STAMP,
                    S.PHY_TIME_STAMP
                FROM STOCK S
                INNER JOIN PART_MASTER PM ON PM.PART_NO = S.PART_ID
                WHERE S.Physical_stock_status = 1
                ORDER BY S.PHY_TIME_STAMP DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvPhysicalStock.DataSource = dt;
                gvPhysicalStock.DataBind();
            }
        }

        protected void gvPhysicalStock_PreRender(object sender, EventArgs e)
        {
            if (gvPhysicalStock.Rows.Count > 0)
            {
                gvPhysicalStock.UseAccessibleHeader = true;
                gvPhysicalStock.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        private void ClearForm()
        {
            ddlPart.SelectedIndex = 0;
            txtQty.Text = "";
        }

        private void ShowMsg(string msg, bool isError)
        {
            lbalert.Text = msg;
            lbalert.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            lbalert.Font.Bold = true;
            lbalert.Visible = true;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ShowMsg("", false);
        }
    }

    internal class PhysicalItem
    {
        public string PartNumber { get; set; }
        public string PartName { get; set; }
        public decimal Quantity { get; set; }
    }
}