using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Web;

namespace IERP.PRODUCTION
{
    public partial class FG_QC : System.Web.UI.Page
    {
        private string[] privileges;
        string cs = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            lbusername.Text = Session["disname"].ToString();

            if (!IsPostBack)
            {
                BindGrid();
                LoadQCHistory();

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);
                    SetVisibility(privileges);
                }
            }
        }

        private string[] GetPrivileges7(string userId)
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
            if (arr.Length < 100) return;

            string permission = arr[101];
            btnSaveQC.Visible = (permission == "2");
        }

        private string GenerateNextFGQCNo(SqlConnection con, SqlTransaction transaction)
        {
            string nextNo = "FGQC00001";
            string query = "SELECT ISNULL(MAX(FG_QC_NO), '') FROM FG_QUALITY_INSPECTION WHERE FG_QC_NO LIKE 'FGQC%'";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                object result = cmd.ExecuteScalar();
                if (result != null && result.ToString() != "")
                {
                    string last = result.ToString();
                    int num = Convert.ToInt32(last.Substring(4)) + 1;
                    nextNo = "FGQC" + num.ToString("00000");
                }
            }
            return nextNo;
        }

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                // REMAINING_QTY = PRODUCED_QTY - (REJE_QTY so far + OK_QTY so far)
                string query = @"
SELECT
    tw.ID,
    tw.WO_NO,
    tw.Item_No,
    tw.item_name,
    tw.QuantitytoProduce,
    ISNULL(log.PRODUCED_QTY, 0)   AS PRODUCED_QTY,
    log.LOG_TYPE,
    log.USERSTAMP,
    log.TIMESTAMP,
    ISNULL(log.REJE_QTY, 0)       AS REJECT_QTY,
    ISNULL(log.OK_QTY, 0)         AS OK_QTY,
    ISNULL(wo.REJECT_REMARKS, '') AS REJECT_REMARKS,
    (ISNULL(log.PRODUCED_QTY, 0) - (ISNULL(log.REJE_QTY, 0) + ISNULL(log.OK_QTY, 0))) AS REMAINING_QTY,
    log.LOG_ID
FROM tbl_WorkOrder tw
LEFT JOIN WORKORDER_PRODUCTION_LOG log
    ON tw.WO_NO   = log.WO_NO
   AND tw.Item_No = log.PART_NO
LEFT JOIN WORKORDER_DETAILS wo
    ON tw.WO_NO   = wo.WO_NO
   AND tw.Item_No = wo.PART_NO
WHERE tw.FG_QC = 1
  AND log.STATUS != 'Closed'
  AND (tw.STATUS = 'PRO Completed' OR tw.STATUS = 'Closed')";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    GridFGQC.DataSource = dt;
                    GridFGQC.DataBind();
                }
                else
                {
                    dt.Rows.Add(dt.NewRow());
                    GridFGQC.DataSource = dt;
                    GridFGQC.DataBind();

                    int columncount = GridFGQC.Rows[0].Cells.Count;
                    GridFGQC.Rows[0].Cells.Clear();
                    GridFGQC.Rows[0].Cells.Add(new TableCell());
                    GridFGQC.Rows[0].Cells[0].ColumnSpan = columncount;
                    GridFGQC.Rows[0].Cells[0].Text = "No Records Found";
                    GridFGQC.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                }

                GridFGQC.UseAccessibleHeader = true;
                GridFGQC.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        protected void btnSaveQC_Click(object sender, EventArgs e)
        {
            SqlConnection con = null;
            SqlTransaction transaction = null;
            try
            {
                con = new SqlConnection(cs);
                con.Open();
                transaction = con.BeginTransaction();

                string fgQcNo = GenerateNextFGQCNo(con, transaction);
                bool anySelected = false;

                foreach (GridViewRow row in GridFGQC.Rows)
                {
                    if (row.RowType != DataControlRowType.DataRow) continue;

                    CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                    if (chkSelect == null || !chkSelect.Checked) continue;

                    anySelected = true;

                    // ── Controls ──────────────────────────────────────────────
                    TextBox txtRejectedQty = (TextBox)row.FindControl("txtRejectedQty");
                    TextBox txtOkQty = (TextBox)row.FindControl("txtOkQty");
                    TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
                    HiddenField hfID = (HiddenField)row.FindControl("hfID");
                    HiddenField hfLogID = (HiddenField)row.FindControl("hfLogID");
                    Label lblPartNo = (Label)row.FindControl("lblPartNo");

                    int workOrderId = Convert.ToInt32(hfID.Value);

                    int logId = 0;
                    int.TryParse(hfLogID?.Value, out logId);

                    string woNo = row.Cells[2].Text.Trim();
                    string partNo = lblPartNo.Text.Trim();

                    decimal enteredRejectQty = 0;
                    decimal.TryParse(txtRejectedQty.Text.Trim(), out enteredRejectQty);

                    decimal enteredOkQty = 0;
                    decimal.TryParse(txtOkQty.Text.Trim(), out enteredOkQty);

                    string qcRemarks = txtRemarks.Text.Trim();

                    if (enteredRejectQty < 0 || enteredOkQty < 0)
                        throw new Exception($"Qty cannot be negative for WO: {woNo}");

                    if (enteredRejectQty == 0 && enteredOkQty == 0)
                        continue; // nothing entered for this row, skip

                    // ── Fresh read of PRODUCED_QTY / REJE_QTY / OK_QTY so far (authoritative) ──
                    decimal existingProduced = 0, existingReject = 0, existingOk = 0;
                    if (logId > 0)
                    {
                        string selQuery = @"
SELECT ISNULL(PRODUCED_QTY,0), ISNULL(REJE_QTY,0), ISNULL(OK_QTY,0)
FROM WORKORDER_PRODUCTION_LOG WHERE LOG_ID = @LogID";
                        using (SqlCommand cmd = new SqlCommand(selQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@LogID", logId);
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    existingProduced = rdr.GetDecimal(0);
                                    existingReject = rdr.GetDecimal(1);
                                    existingOk = rdr.GetDecimal(2);
                                }
                            }
                        }
                    }

                    decimal remainingQty = existingProduced - (existingReject + existingOk);

                    if ((enteredRejectQty + enteredOkQty) > remainingQty)
                        throw new Exception($"Rejected+OK Qty ({enteredRejectQty + enteredOkQty}) exceeds Remaining Qty ({remainingQty}) for WO: {woNo}");

                    decimal newRejectTotal = existingReject + enteredRejectQty;
                    decimal newOkTotal = existingOk + enteredOkQty;
                    decimal newRemaining = existingProduced - (newRejectTotal + newOkTotal);
                    string newStatus = (newRemaining <= 0) ? "Closed" : "Partial";

                    // ── File Upload ───────────────────────────────────────────
                    FileUpload fu = (FileUpload)row.FindControl("fuImage");
                    byte[] imageBytes = null;
                    if (fu != null && fu.HasFile)
                    {
                        string extension = Path.GetExtension(fu.FileName).ToLower();
                        string contentType = fu.PostedFile.ContentType;
                        if (extension != ".pdf" || contentType != "application/pdf")
                            throw new Exception("Only PDF files are allowed for QC upload.");

                        using (BinaryReader br = new BinaryReader(fu.PostedFile.InputStream))
                            imageBytes = br.ReadBytes(fu.PostedFile.ContentLength);
                    }

                    // ── 1. Update WORKORDER_DETAILS (scrap this session only) ─
                    string updateDetails = @"
UPDATE WORKORDER_DETAILS
SET SCRAP_QTY = 
    CAST(
        ISNULL(TRY_CAST(SCRAP_QTY AS DECIMAL(18,2)), 0) 
        + @RejectQty 
    AS VARCHAR(50)),
    SCRAP_REASON = @RejectRemarks,
    [TIMESTAMP]  = GETDATE(),
    USERSTAMP    = @User,
    STATUS       = @Status
WHERE WO_NO = @WONo AND PART_NO = @PartNo";

                    using (SqlCommand cmd = new SqlCommand(updateDetails, con, transaction))
                    {
                        cmd.Parameters.Add("@RejectQty", SqlDbType.Decimal).Value = enteredRejectQty;
                        cmd.Parameters.AddWithValue("@RejectRemarks", string.IsNullOrEmpty(qcRemarks) ? (object)DBNull.Value : qcRemarks);
                        cmd.Parameters.AddWithValue("@User", lbusername.Text ?? "QC_USER");
                        cmd.Parameters.AddWithValue("@Status", newStatus == "Closed" ? "QC Completed" : "Pending");
                        cmd.Parameters.AddWithValue("@WONo", woNo);
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                        cmd.ExecuteNonQuery();
                    }

                    // ── 2. Update WORKORDER_PRODUCTION_LOG (cumulative REJE_QTY/OK_QTY + Partial/Closed) ─
                    if (logId > 0)
                    {
                        string updateLog = @"
UPDATE WORKORDER_PRODUCTION_LOG
SET REJE_QTY    = @RejeQty,
    OK_QTY      = @OkQty,
    [TIMESTAMP] = GETDATE(),
    USERSTAMP   = @User,
    STATUS      = @Status
WHERE LOG_ID = @LogID AND WO_NO = @WONo AND PART_NO = @PartNo";

                        using (SqlCommand cmd = new SqlCommand(updateLog, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RejeQty", newRejectTotal);
                            cmd.Parameters.AddWithValue("@OkQty", newOkTotal);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text ?? "QC_USER");
                            cmd.Parameters.AddWithValue("@Status", newStatus);
                            cmd.Parameters.AddWithValue("@LogID", logId);
                            cmd.Parameters.AddWithValue("@WONo", woNo);
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // ── 3. Insert FG_QUALITY_INSPECTION for this session's rejection ──
                    if (enteredRejectQty > 0)
                    {
                        string insertQuery = @"
                            INSERT INTO FG_QUALITY_INSPECTION
                            (PART_ID, QTY, F_USER_STAMP, F_TIME_STAMP, F_REMARK, IMAGE_PATH, FG_QC_NO)
                            VALUES
                            (@ITEM_NO, @REJECTED_QTY, @USERSTAMP, GETDATE(), @REMARKS, @IMAGE_PATH, @FG_QC_NO)";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ITEM_NO", partNo);
                            cmd.Parameters.AddWithValue("@REJECTED_QTY", enteredRejectQty);
                            cmd.Parameters.AddWithValue("@USERSTAMP", Session["username"]?.ToString() ?? "SYSTEM");
                            cmd.Parameters.AddWithValue("@REMARKS", string.IsNullOrEmpty(qcRemarks) ? (object)DBNull.Value : qcRemarks);
                            cmd.Parameters.Add("@IMAGE_PATH", SqlDbType.VarBinary, -1).Value = imageBytes ?? (object)DBNull.Value;
                            cmd.Parameters.AddWithValue("@FG_QC_NO", fgQcNo);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // ── 4. Update Stock & Ledger for this session's OK Qty only ─
                    if (enteredOkQty > 0)
                    {
                        UpdateStockAndLedger(partNo, enteredOkQty, con, transaction);
                    }
                }

                if (!anySelected)
                    throw new Exception("Please select at least one part to process.");

                transaction.Commit();

                lbalert.Text = "QC Saved Successfully! Stock Updated.";
                lbalert.ForeColor = System.Drawing.Color.Green;
                lbalert.CssClass = "blinking-text";

                BindGrid();
                LoadQCHistory();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                lbalert.Text = "Error: " + ex.Message;
                lbalert.ForeColor = System.Drawing.Color.Red;
                lbalert.CssClass = "blinking-text";
            }
            finally
            {
                con?.Close();
                con?.Dispose();
            }
        }

        private void UpdateStockAndLedger(string partNo, decimal acceptedQty, SqlConnection con, SqlTransaction transaction)
        {
            if (acceptedQty <= 0) return;
            string user = lbusername.Text ?? "QC";

            // Update STOCK
            string stockQuery = @"
IF EXISTS (SELECT 1 FROM STOCK WHERE PART_ID = @PartNo)
    UPDATE STOCK
    SET QTY          = QTY + @Qty,
        F_USER_STAMP = @User,
        F_TIME_STAMP = GETDATE()
    WHERE PART_ID = @PartNo
ELSE
    INSERT INTO STOCK (PART_ID, QTY, F_STATUS, F_USER_STAMP, F_TIME_STAMP)
    VALUES (@PartNo, @Qty, 'ACTIVE', @User, GETDATE())";

            using (SqlCommand cmd = new SqlCommand(stockQuery, con, transaction))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@Qty", acceptedQty);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.ExecuteNonQuery();
            }

            DateTime currentDate = DateTime.Today;

            string checkLedgerQuery = @"
SELECT COUNT(*)
FROM STOCK_LEDGER
WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

            bool ledgerRecordExists = false;
            using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, con, transaction))
            {
                checkLedgerCmd.Parameters.AddWithValue("@PartNo", partNo);
                checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
            }

            decimal openingStockQty = 0;
            decimal openingStockValue = 0;

            string previousDayQuery = @"
SELECT TOP 1 ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
FROM STOCK_LEDGER
WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
GROUP BY CAST([TIMESTAMP] AS DATE)
ORDER BY CAST([TIMESTAMP] AS DATE) DESC";

            using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, con, transaction))
            {
                previousDayCmd.Parameters.AddWithValue("@PartNo", partNo);
                previousDayCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        openingStockQty = reader.GetDecimal(0);
                        openingStockValue = reader.GetDecimal(1);
                    }
                }
            }

            decimal receiptValue = 0;

            if (ledgerRecordExists)
            {
                string updateLedgerQuery = @"
UPDATE STOCK_LEDGER
SET RECEIPT_QTY   = ISNULL(RECEIPT_QTY, 0) + @ReceivedQty,
    RECEIPT_VALUE = ISNULL(RECEIPT_VALUE, 0) + @ReceiptValue,
    [TIMESTAMP]   = @Now,
    USER_STAMP    = @User
WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

                using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, con, transaction))
                {
                    updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", acceptedQty);
                    updateLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
                    updateLedgerCmd.Parameters.AddWithValue("@PartNo", partNo);
                    updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                    updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                    updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    updateLedgerCmd.ExecuteNonQuery();
                }
            }
            else
            {
                string insertLedgerQuery = @"
INSERT INTO STOCK_LEDGER
(PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE, [TIMESTAMP], USER_STAMP)
VALUES
(@PartNo, @OpeningStockQty, @OpeningStockValue, @ReceivedQty, @ReceiptValue, @Now, @User)";

                using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, con, transaction))
                {
                    insertLedgerCmd.Parameters.AddWithValue("@PartNo", partNo);
                    insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                    insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                    insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", acceptedQty);
                    insertLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
                    insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                    insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    insertLedgerCmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadQCHistory()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
SELECT FG_QC_NO, PART_ID, QTY, F_REMARK, IMAGE_PATH, F_USER_STAMP, F_TIME_STAMP
FROM FG_QUALITY_INSPECTION
--WHERE QTY > 0
ORDER BY F_TIME_STAMP DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    dt.Rows.Add(dt.NewRow());
                    gvQCHistory.DataSource = dt;
                    gvQCHistory.DataBind();
                    gvQCHistory.Rows[0].Cells.Clear();
                    gvQCHistory.Rows[0].Cells.Add(new TableCell
                    {
                        ColumnSpan = 7,
                        Text = "No Rejection Records Found",
                        HorizontalAlign = HorizontalAlign.Center
                    });
                }
                else
                {
                    gvQCHistory.DataSource = dt;
                    gvQCHistory.DataBind();
                }
            }
        }

        protected void gvQCHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DownloadPDF") return;

            string[] valueFromFrontEnd = e.CommandArgument.ToString().Split('|');
            string fgQcNo = valueFromFrontEnd[0];
            string partID = valueFromFrontEnd[1];
            byte[] pdfBytes = null;
            string fileName = $"FG_QC_{fgQcNo}_{partID}.pdf";

            string sql = @"
                SELECT IMAGE_PATH
                FROM FG_QUALITY_INSPECTION
                WHERE FG_QC_NO = @FG_QC_NO AND PART_ID = @PartID";

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@FG_QC_NO", fgQcNo);
                cmd.Parameters.AddWithValue("@PartID", partID);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    pdfBytes = (byte[])result;
            }

            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                Response.BinaryWrite(pdfBytes);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write("No PDF found for this QC record.");
                Response.End();
            }
        }

        protected void GridFGQC_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Style.Add("text-align", "center");
            }
        }
    }
}