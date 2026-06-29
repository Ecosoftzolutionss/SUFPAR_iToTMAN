
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class WORK_ISSUE : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
            if (!IsPostBack)
            {
                lbalert.Visible = false;
                if (Session["woNo"] != null && Session["itemNo"] != null)
                {
                    BindSubParts();
                    gvOutputParts.Visible = false;
                }
                txtwoid.Text = Session["woNo"]?.ToString();
                txtitemno.Text = Session["itemNo"]?.ToString();
            }
        }

        private DataTable OutputPartsData
        {
            get
            {
                if (ViewState["OutputPartsData"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("INPART_NO", typeof(string)); // Added INPART_NO column
                    dt.Columns.Add("OUTPART_NO", typeof(string));
                    dt.Columns.Add("OUTPART_NAME", typeof(string));
                    dt.Columns.Add("OUTPUT_USAGE", typeof(decimal));
                    ViewState["OutputPartsData"] = dt;
                }
                return (DataTable)ViewState["OutputPartsData"];
            }
            set { ViewState["OutputPartsData"] = value; }
        }
        private void BindSubParts()
        {
            string woNo = Session["woNo"]?.ToString();
            string partNo = Session["itemNo"]?.ToString();
            string matReqNo = Session["matReqNo"]?.ToString();
            if (string.IsNullOrEmpty(woNo) || string.IsNullOrEmpty(partNo))
                return;
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query = @"
SELECT
       W.WO_NO,
       MR.MATREQ_NO,
       B.INPART_NO AS PART_NO,
       B.INPART_NAME AS PART_NAME,
       ISNULL(S.QTY, 0) AS STOCK_QTY,
       MR.REQ_OTY,
       (
            SELECT STRING_AGG(x.RACK_NO, ',')
            FROM (
                SELECT DISTINCT ST2.RACK_NO
                FROM [STORE_TRANSACTION] ST2
                WHERE ST2.PART_NO = B.INPART_NO
            ) x
       ) AS RACK_NO
FROM BOM B
INNER JOIN tbl_WorkOrder W ON B.BOM_NO = W.BOM_NO
LEFT JOIN STOCK S ON S.PART_ID = B.INPART_NO
LEFT JOIN MATERIAL_REQUEST MR ON MR.WO_NO = W.WO_NO AND MR.PART_NO = B.INPART_NO
WHERE W.WO_NO = @WONO
    AND MR.STATUS = 'Open'
    AND B.FGINPART_NO = @FGPARTNO
    AND MR.MATREQ_NO = @MATREQ_NO
GROUP BY
       W.WO_NO,
       MR.MATREQ_NO,
       B.INPART_NO,
       B.INPART_NAME,
       S.QTY,
       MR.REQ_OTY;
";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@WONO", woNo);
                cmd.Parameters.AddWithValue("@FGPARTNO", partNo);
                cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                // IssuedQty column add cheyadam
                if (!dt.Columns.Contains("IssuedQty"))
                {
                    dt.Columns.Add("IssuedQty", typeof(decimal));
                }
                // REQ_OTY value ni IssuedQty ki assign cheyadam
                foreach (DataRow row in dt.Rows)
                {
                    decimal reqQty = row["REQ_OTY"] != DBNull.Value ? Convert.ToDecimal(row["REQ_OTY"]) : 0m;
                    row["IssuedQty"] = reqQty;
                }
                GridData = dt; // Store in ViewState or Session if needed
                gvSubParts.DataSource = dt;
                gvSubParts.DataBind();
                foreach (DataRow row in dt.Rows)
                {
                    string inPartNo = row["PART_NO"]?.ToString();
                    if (!string.IsNullOrEmpty(inPartNo))
                    {
                        // Your additional logic here if needed
                    }
                }
            }
        }






        protected void gvSubParts_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = e.Row.DataItem as DataRowView;
                TextBox txtIssuedQty = e.Row.FindControl("txtIssuedQty") as TextBox;
                if (txtIssuedQty != null)
                {
                    txtIssuedQty.Attributes.Add("data-req-qty", drv["REQ_OTY"].ToString());
                }
            }
        }

        private DataTable GridData
        {
            get
            {
                if (ViewState["GridData"] == null)
                    ViewState["GridData"] = new DataTable();
                return (DataTable)ViewState["GridData"];
            }
            set
            {
                ViewState["GridData"] = value;
            }
        }



        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        // Validate GridData
        //        if (GridData.Rows.Count == 0)
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = "No data to save. Please add records to the grid.";
        //            return;
        //        }

        //        // Check for missing RACK_NO in GridData
        //        foreach (DataRow row in GridData.Rows)
        //        {
        //            string rackNo = row["RACK_NO"]?.ToString();
        //            string partNo = row["PART_NO"]?.ToString();
        //            // First check if this part is SUB-FG
        //            bool isSubFG = false;
        //            string subFgQuery = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PART_NO AND type='SUB-FG'";

        //            if (con.State == ConnectionState.Closed)
        //                con.Open();

        //            using (SqlCommand cmdCheck = new SqlCommand(subFgQuery, con))
        //            {
        //                cmdCheck.Parameters.AddWithValue("@PART_NO", partNo);
        //                isSubFG = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
        //            }

        //            if (!isSubFG && string.IsNullOrEmpty(rackNo))
        //            {
        //                lbalert.Visible = true;
        //                lbalert.Text = $"Please do the store in for Part No {partNo}. Rack number is missing.";
        //                return;
        //            }

        //        }

        //        // Validate IssuedQty in GridView + update GridData
        //        bool hasValidQuantity = false;
        //        foreach (GridViewRow row in gvSubParts.Rows)
        //        {
        //            if (row.RowType == DataControlRowType.DataRow)
        //            {
        //                string partNo = row.Cells[2].Text;
        //                TextBox txtIssuedQty = row.FindControl("txtIssuedQty") as TextBox;

        //                if (txtIssuedQty != null && !string.IsNullOrEmpty(txtIssuedQty.Text))
        //                {
        //                    if (decimal.TryParse(txtIssuedQty.Text, out decimal issuedQty) && issuedQty > 0)
        //                    {
        //                        hasValidQuantity = true;
        //                        DataRow[] rows = GridData.Select($"PART_NO = '{partNo}'");
        //                        if (rows.Length > 0)
        //                            rows[0]["IssuedQty"] = issuedQty;
        //                    }
        //                    else
        //                    {
        //                        lbalert.Visible = true;
        //                        lbalert.Text = $"Error: Invalid issued quantity for Part No {partNo}!";
        //                        return;
        //                    }
        //                }
        //            }
        //        }

        //        if (!hasValidQuantity)
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = "Error: Enter the quantity for at least one part!";
        //            return;
        //        }

        //        // Final validation: IssuedQty must exactly match RequestedQty
        //        foreach (DataRow row in GridData.Rows)
        //        {
        //            string partNo = row["PART_NO"]?.ToString() ?? "";
        //            decimal issuedQty = row["IssuedQty"] is DBNull ? 0m : Convert.ToDecimal(row["IssuedQty"]);
        //            decimal reqQty = row["REQ_OTY"] is DBNull ? 0m : Convert.ToDecimal(row["REQ_OTY"]);

        //            if (issuedQty != reqQty)
        //            {
        //                lbalert.Visible = true;
        //                lbalert.Text = issuedQty > reqQty
        //                    ? $"Error: Issued quantity ({issuedQty}) for Part No {partNo} exceeds requested quantity ({reqQty})!"
        //                    : $"Error: Issued quantity ({issuedQty}) for Part No {partNo} is less than requested quantity ({reqQty})! Partial issue not allowed.";
        //                return;
        //            }
        //        }

        //        // Session values
        //        string matReqNo = Session["matReqNo"]?.ToString();
        //        string woNo = Session["woNo"]?.ToString();
        //        string fgPartNo = Session["itemNo"]?.ToString();

        //        if (string.IsNullOrEmpty(matReqNo) || string.IsNullOrEmpty(woNo) || string.IsNullOrEmpty(fgPartNo))
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = "Session data missing. Please scan a valid material request first.";
        //            return;
        //        }

        //        string msNo = GenerateNextMSNo();

        //        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //        {
        //            con.Open();
        //            SqlTransaction transaction = con.BeginTransaction();

        //            try
        //            {
        //                foreach (DataRow row in GridData.Rows)
        //                {
        //                    string partNo = row["PART_NO"].ToString();
        //                    decimal issuedQty = Convert.ToDecimal(row["IssuedQty"]);
        //                    string partName = row["PART_NAME"].ToString();

        //                    if (issuedQty <= 0) continue;

        //                    // CHECK IF PART IS SUB-FG
        //                    bool isSubFG = false;
        //                    string subFgQuery = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PART_NO and type='SUB-FG'"; // Change table name if different
        //                    using (SqlCommand cmdCheck = new SqlCommand(subFgQuery, con, transaction))
        //                    {
        //                        cmdCheck.Parameters.AddWithValue("@PART_NO", partNo);
        //                        isSubFG = (int)cmdCheck.ExecuteScalar() > 0;
        //                    }

        //                    if (isSubFG)
        //                    {
        //                        // SUB-FG: DIRECT DEDUCTION FROM STOCK ONLY (NO FIFO)
        //                        decimal currentStock = 0;
        //                        string stockQuery = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
        //                        using (SqlCommand cmd = new SqlCommand(stockQuery, con, transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            currentStock = Convert.ToDecimal(cmd.ExecuteScalar());
        //                        }

        //                        if (currentStock < issuedQty)
        //                        {
        //                            lbalert.Visible = true;
        //                            lbalert.Text = $"Insufficient stock for Sub-FG Part No: {partNo}. Required: {currentStock}";
        //                            transaction.Rollback();
        //                            return;
        //                        }

        //                        // Direct deduct from STOCK
        //                        string updateStock = @"UPDATE STOCK SET QTY = QTY - @Qty, 
        //                                       F_USER_STAMP = @User, F_TIME_STAMP = @Time 
        //                                       WHERE PART_ID = @PartNo";
        //                        using (SqlCommand cmd = new SqlCommand(updateStock, con, transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue("@Qty", issuedQty);
        //                            cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
        //                            cmd.Parameters.AddWithValue("@Time", DateTime.Now);
        //                            cmd.ExecuteNonQuery();
        //                        }

        //                        // Insert single row in MATERIAL_ISSUE (no GR_NO for Sub-FG)
        //                        string insertMI = @"INSERT INTO MATERIAL_ISSUE 
        //                    (MATREQ_NO, PART_NO, PART_NAME, ISSUED_QTY, STATUS, USER_STAMP, TIME_STAMP, MS_NO, WO_NO)
        //                    VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @USER_STAMP, @TIME_STAMP, @MS_NO, @WO_NO)";
        //                        using (SqlCommand cmd = new SqlCommand(insertMI, con, transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
        //                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
        //                            cmd.Parameters.AddWithValue("@PART_NAME", partName);
        //                            cmd.Parameters.AddWithValue("@ISSUED_QTY", issuedQty);
        //                            cmd.Parameters.AddWithValue("@STATUS", "ISSUED");
        //                            cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
        //                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
        //                            cmd.Parameters.AddWithValue("@MS_NO", msNo);
        //                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
        //                            cmd.ExecuteNonQuery();
        //                        }
        //                    }
        //                    else
        //                    {
        //                        // NORMAL RAW MATERIAL → YOUR OLD FULL FIFO LOGIC (100% UNCHANGED)
        //                        string stockQuery = "SELECT CAST(ISNULL(QTY, 0) AS DECIMAL(18,2)) AS QTY FROM STOCK WHERE PART_ID = @PartNo;";
        //                        decimal stockQtyDb = 0;
        //                        using (SqlCommand stockCmd = new SqlCommand(stockQuery, con, transaction))
        //                        {
        //                            stockCmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            stockQtyDb = Convert.ToDecimal(stockCmd.ExecuteScalar());
        //                        }

        //                        if (stockQtyDb < issuedQty)
        //                        {
        //                            lbalert.Visible = true;
        //                            lbalert.Text = $"Insufficient stock for Part No: {partNo}. Required: {issuedQty}, Available: {stockQtyDb}";
        //                            transaction.Rollback();
        //                            return;
        //                        }

        //                        // Your full FIFO code starts here (exactly same as before)
        //                        string storeQuery = @"
        //                    SELECT GRN.GR_NO, GRN.GR_DATE, GRN.PART_NO, ST.QTY, ST.ID
        //                    FROM GOODS_RECEIPT_DETAILS GRN
        //                    JOIN STORE_TRANSACTION ST ON GRN.GR_NO = ST.GR_NO AND GRN.PART_NO = ST.PART_NO
        //                    WHERE GRN.PART_NO = @PartNo AND ST.QTY > 0
        //                    ORDER BY GRN.GR_DATE ASC";

        //                        DataTable dt = new DataTable();
        //                        using (SqlCommand storeCmd = new SqlCommand(storeQuery, con, transaction))
        //                        {
        //                            storeCmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            using (SqlDataAdapter da = new SqlDataAdapter(storeCmd))
        //                                da.Fill(dt);
        //                        }

        //                        if (dt.Rows.Count == 0)
        //                        {
        //                            lbalert.Visible = true;
        //                            lbalert.Text = $"Part {partNo} not found in store or no available stock.";
        //                            transaction.Rollback();
        //                            return;
        //                        }

        //                        List<string> grNos = new List<string>();
        //                        List<decimal> deductedQuantities = new List<decimal>();
        //                        decimal remaining = issuedQty;

        //                        foreach (DataRow dr in dt.Rows)
        //                        {
        //                            if (remaining <= 0) break;
        //                            decimal thisQty = Convert.ToDecimal(dr["QTY"]);
        //                            decimal deductThis = Math.Min(thisQty, remaining);

        //                            string updateStore = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Deduct, UserStamp = @USER_STAMP, TimeStamp = @TIME_STAMP WHERE ID = @ID";
        //                            using (SqlCommand cmd = new SqlCommand(updateStore, con, transaction))
        //                            {
        //                                cmd.Parameters.AddWithValue("@Deduct", deductThis);
        //                                cmd.Parameters.AddWithValue("@ID", dr["ID"]);
        //                                cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
        //                                cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
        //                                cmd.ExecuteNonQuery();
        //                            }

        //                            grNos.Add(dr["GR_NO"].ToString());
        //                            deductedQuantities.Add(deductThis);
        //                            remaining -= deductThis;
        //                        }

        //                        // Update STOCK table
        //                        string updateStockQuery = "UPDATE STOCK SET QTY = QTY - @Deduct, F_USER_STAMP = @F_USER_STAMP, F_TIME_STAMP = @F_TIME_STAMP WHERE PART_ID = @PartNo";
        //                        using (SqlCommand cmd = new SqlCommand(updateStockQuery, con, transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue("@Deduct", issuedQty);
        //                            cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            cmd.Parameters.AddWithValue("@F_USER_STAMP", lbusername.Text);
        //                            cmd.Parameters.AddWithValue("@F_TIME_STAMP", DateTime.Now);
        //                            cmd.ExecuteNonQuery();
        //                        }

        //                        // Insert into MATERIAL_ISSUE (multiple rows with GR_NO)
        //                        for (int i = 0; i < grNos.Count; i++)
        //                        {
        //                            string insertQuery = @"
        //                        INSERT INTO MATERIAL_ISSUE
        //                        (MATREQ_NO, PART_NO, PART_NAME, ISSUED_QTY, STATUS, USER_STAMP, TIME_STAMP, MS_NO, GR_NO, WO_NO)
        //                        VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @USER_STAMP, @TIME_STAMP, @MS_NO, @GR_NO, @WO_NO)";

        //                            using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
        //                            {
        //                                cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
        //                                cmd.Parameters.AddWithValue("@PART_NO", partNo);
        //                                cmd.Parameters.AddWithValue("@PART_NAME", partName);
        //                                cmd.Parameters.AddWithValue("@ISSUED_QTY", deductedQuantities[i]);
        //                                cmd.Parameters.AddWithValue("@STATUS", "ISSUED");
        //                                cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
        //                                cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
        //                                cmd.Parameters.AddWithValue("@MS_NO", msNo);
        //                                cmd.Parameters.AddWithValue("@GR_NO", grNos[i]);
        //                                cmd.Parameters.AddWithValue("@WO_NO", woNo);
        //                                cmd.ExecuteNonQuery();
        //                            }
        //                        }
        //                    }

        //                    // STOCK_LEDGER ENTRY (Common for both Sub-FG and Normal parts)
        //                    DateTime currentDate = DateTime.Today;
        //                    string checkLedger = "SELECT COUNT(*) FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
        //                    bool ledgerExists = false;
        //                    using (SqlCommand cmd = new SqlCommand(checkLedger, con, transaction))
        //                    {
        //                        cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                        cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
        //                        ledgerExists = (int)cmd.ExecuteScalar() > 0;
        //                    }

        //                    if (ledgerExists)
        //                    {
        //                        string updateLedger = @"UPDATE STOCK_LEDGER SET ISSUED_QTY = ISNULL(ISSUED_QTY,0) + @IssuedQty, 
        //                                        [TIMESTAMP] = @Now, USER_STAMP = @User
        //                                        WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
        //                        using (SqlCommand cmd = new SqlCommand(updateLedger, con, transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
        //                            cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
        //                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
        //                            cmd.Parameters.AddWithValue("@Now", DateTime.Now);
        //                            cmd.ExecuteNonQuery();
        //                        }
        //                    }
        //                    else
        //                    {
        //                        decimal openingQty = 0, openingVal = 0;
        //                        string prevDay = @"SELECT TOP 1 ISNULL(SUM(CLOSING_QTY),0), ISNULL(SUM(CLOSING_VALUE),0)
        //                                   FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
        //                                   GROUP BY CAST([TIMESTAMP] AS DATE) ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
        //                        using (SqlCommand cmd = new SqlCommand(prevDay, con, transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
        //                            using (SqlDataReader r = cmd.ExecuteReader())
        //                            {
        //                                if (r.Read())
        //                                {
        //                                    openingQty = r.GetDecimal(0);
        //                                    openingVal = r.GetDecimal(1);
        //                                }
        //                            }
        //                        }

        //                        string insertLedger = @"INSERT INTO STOCK_LEDGER 
        //                    (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
        //                     ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
        //                    VALUES (@PartNo, @OQty, @OVal, 0, 0, @IssuedQty, 0, 0, @Now, @User)";
        //                        using (SqlCommand cmd = new SqlCommand(insertLedger, con, transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                            cmd.Parameters.AddWithValue("@OQty", openingQty);
        //                            cmd.Parameters.AddWithValue("@OVal", openingVal);
        //                            cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
        //                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
        //                            cmd.Parameters.AddWithValue("@Now", DateTime.Now);
        //                            cmd.ExecuteNonQuery();
        //                        }
        //                    }
        //                }

        //                // Close Material Request & Work Order
        //                var partNos = GridData.AsEnumerable().Select(r => r["PART_NO"].ToString()).Distinct();
        //                foreach (string pn in partNos)
        //                {
        //                    string closeMR = "UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @MR AND PART_NO = @PN";
        //                    using (SqlCommand cmd = new SqlCommand(closeMR, con, transaction))
        //                    {
        //                        cmd.Parameters.AddWithValue("@MR", matReqNo);
        //                        cmd.Parameters.AddWithValue("@PN", pn);
        //                        cmd.ExecuteNonQuery();
        //                    }
        //                }

        //                string closeWO = "UPDATE tbl_WorkOrder SET STATUS = 'Closed' WHERE WO_NO = @WO";
        //                using (SqlCommand cmd = new SqlCommand(closeWO, con, transaction))
        //                {
        //                    cmd.Parameters.AddWithValue("@WO", woNo);
        //                    cmd.ExecuteNonQuery();
        //                }

        //                transaction.Commit();
        //                GridData.Clear();
        //                lbalert.Visible = true;
        //                lbalert.Text = "Data saved successfully!";
        //                Response.Redirect("MATERIAL_ISSUE.aspx");
        //            }
        //            catch (Exception ex)
        //            {
        //                transaction.Rollback();
        //                lbalert.Visible = true;
        //                lbalert.Text = "Error: " + ex.Message;
        //            }
        //            finally
        //            {
        //                con.Close();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        lbalert.Visible = true;
        //        lbalert.Text = "Error: " + ex.Message;
        //    }
        //}


        protected void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = null;
            SqlTransaction transaction = null;

            try
            {
                // SINGLE CONNECTION - reuse for everything
                con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
                con.Open();
                transaction = con.BeginTransaction();

                // ============ VALIDATION PHASE (within same connection) ============

                // Validate GridData
                if (GridData.Rows.Count == 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "No data to save. Please add records to the grid.";
                    return;
                }

                // Check for missing RACK_NO in GridData
                foreach (DataRow row in GridData.Rows)
                {
                    string rackNo = row["RACK_NO"]?.ToString();
                    string partNo = row["PART_NO"]?.ToString();

                    // First check if this part is SUB-FG - USING SAME TRANSACTION
                    bool isSubFG = false;
                    string subFgQuery = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PART_NO AND type='SUB-FG'";

                    using (SqlCommand cmdCheck = new SqlCommand(subFgQuery, con, transaction))
                    {
                        cmdCheck.Parameters.AddWithValue("@PART_NO", partNo ?? "");
                        isSubFG = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
                    }

                    if (!isSubFG && string.IsNullOrEmpty(rackNo))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = $"Please do the store in for Part No {partNo}. Rack number is missing.";
                        transaction.Rollback();
                        return;
                    }
                }

                // Validate IssuedQty in GridView + update GridData
                bool hasValidQuantity = false;
                foreach (GridViewRow row in gvSubParts.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        string partNo = row.Cells[2].Text;
                        TextBox txtIssuedQty = row.FindControl("txtIssuedQty") as TextBox;

                        if (txtIssuedQty != null && !string.IsNullOrEmpty(txtIssuedQty.Text))
                        {
                            if (decimal.TryParse(txtIssuedQty.Text, out decimal issuedQty) && issuedQty > 0)
                            {
                                hasValidQuantity = true;
                                DataRow[] rows = GridData.Select($"PART_NO = '{partNo}'");
                                if (rows.Length > 0)
                                    rows[0]["IssuedQty"] = issuedQty;
                            }
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Error: Invalid issued quantity for Part No {partNo}!";
                                transaction.Rollback();
                                return;
                            }
                        }
                    }
                }

                if (!hasValidQuantity)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Error: Enter the quantity for at least one part!";
                    transaction.Rollback();
                    return;
                }

                // Final validation: IssuedQty must exactly match RequestedQty
                foreach (DataRow row in GridData.Rows)
                {
                    string partNo = row["PART_NO"]?.ToString() ?? "";
                    decimal issuedQty = row["IssuedQty"] is DBNull ? 0m : Convert.ToDecimal(row["IssuedQty"]);
                    decimal reqQty = row["REQ_OTY"] is DBNull ? 0m : Convert.ToDecimal(row["REQ_OTY"]);

                    if (issuedQty != reqQty)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = issuedQty > reqQty
                            ? $"Error: Issued quantity ({issuedQty}) for Part No {partNo} exceeds requested quantity ({reqQty})!"
                            : $"Error: Issued quantity ({issuedQty}) for Part No {partNo} is less than requested quantity ({reqQty})! Partial issue not allowed.";
                        transaction.Rollback();
                        return;
                    }
                }

                // Session values
                string matReqNo = Session["matReqNo"]?.ToString();
                string woNo = Session["woNo"]?.ToString();
                string fgPartNo = Session["itemNo"]?.ToString();

                if (string.IsNullOrEmpty(matReqNo) || string.IsNullOrEmpty(woNo) || string.IsNullOrEmpty(fgPartNo))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Session data missing. Please scan a valid material request first.";
                    transaction.Rollback();
                    return;
                }

                string msNo = GenerateNextMSNo();

                // ============ ACTUAL INSERT/UPDATE PHASE ============

                foreach (DataRow row in GridData.Rows)
                {
                    string partNo = row["PART_NO"].ToString();
                    decimal issuedQty = Convert.ToDecimal(row["IssuedQty"]);
                    string partName = row["PART_NAME"].ToString();

                    if (issuedQty <= 0) continue;

                    // CHECK IF PART IS SUB-FG
                    bool isSubFG = false;
                    string subFgQuery = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PART_NO and type='SUB-FG'";
                    using (SqlCommand cmdCheck = new SqlCommand(subFgQuery, con, transaction))
                    {
                        cmdCheck.Parameters.AddWithValue("@PART_NO", partNo);
                        isSubFG = (int)cmdCheck.ExecuteScalar() > 0;
                    }

                    if (isSubFG)
                    {
                        // SUB-FG: DIRECT DEDUCTION FROM STOCK ONLY (NO FIFO)
                        decimal currentStock = 0;
                        string stockQuery = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(stockQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            currentStock = Convert.ToDecimal(cmd.ExecuteScalar());
                        }

                        if (currentStock < issuedQty)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Insufficient stock for Sub-FG Part No: {partNo}. Required: {issuedQty}, Available: {currentStock}";
                            transaction.Rollback();
                            return;
                        }

                        // Direct deduct from STOCK
                        string updateStock = @"UPDATE STOCK SET QTY = QTY - @Qty, 
                                       F_USER_STAMP = @User, F_TIME_STAMP = @Time 
                                       WHERE PART_ID = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(updateStock, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Qty", issuedQty);
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Time", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        // Insert single row in MATERIAL_ISSUE (no GR_NO for Sub-FG)
                        string insertMI = @"INSERT INTO MATERIAL_ISSUE 
                            (MATREQ_NO, PART_NO, PART_NAME, ISSUED_QTY, STATUS, USER_STAMP, TIME_STAMP, MS_NO, WO_NO)
                            VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @USER_STAMP, @TIME_STAMP, @MS_NO, @WO_NO)";
                        using (SqlCommand cmd = new SqlCommand(insertMI, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@PART_NAME", partName);
                            cmd.Parameters.AddWithValue("@ISSUED_QTY", issuedQty);
                            cmd.Parameters.AddWithValue("@STATUS", "ISSUED");
                            cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@MS_NO", msNo);
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // NORMAL RAW MATERIAL → FIFO LOGIC
                        string stockQuery = "SELECT CAST(ISNULL(QTY, 0) AS DECIMAL(18,2)) AS QTY FROM STOCK WHERE PART_ID = @PartNo;";
                        decimal stockQtyDb = 0;
                        using (SqlCommand stockCmd = new SqlCommand(stockQuery, con, transaction))
                        {
                            stockCmd.Parameters.AddWithValue("@PartNo", partNo);
                            stockQtyDb = Convert.ToDecimal(stockCmd.ExecuteScalar());
                        }

                        if (stockQtyDb < issuedQty)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Insufficient stock for Part No: {partNo}. Required: {issuedQty}, Available: {stockQtyDb}";
                            transaction.Rollback();
                            return;
                        }

                        // FIFO logic
                        string storeQuery = @"
                            SELECT GRN.GR_NO, GRN.GR_DATE, GRN.PART_NO, ST.QTY, ST.ID
                            FROM GOODS_RECEIPT_DETAILS GRN
                            JOIN STORE_TRANSACTION ST ON GRN.GR_NO = ST.GR_NO AND GRN.PART_NO = ST.PART_NO
                            WHERE GRN.PART_NO = @PartNo AND ST.QTY > 0
                            ORDER BY GRN.GR_DATE ASC";

                        DataTable dt = new DataTable();
                        using (SqlCommand storeCmd = new SqlCommand(storeQuery, con, transaction))
                        {
                            storeCmd.Parameters.AddWithValue("@PartNo", partNo);
                            using (SqlDataAdapter da = new SqlDataAdapter(storeCmd))
                                da.Fill(dt);
                        }

                        if (dt.Rows.Count == 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Part {partNo} not found in store or no available stock.";
                            transaction.Rollback();
                            return;
                        }

                        List<string> grNos = new List<string>();
                        List<decimal> deductedQuantities = new List<decimal>();
                        decimal remaining = issuedQty;

                        foreach (DataRow dr in dt.Rows)
                        {
                            if (remaining <= 0) break;
                            decimal thisQty = Convert.ToDecimal(dr["QTY"]);
                            decimal deductThis = Math.Min(thisQty, remaining);

                            string updateStore = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Deduct, UserStamp = @USER_STAMP, TimeStamp = @TIME_STAMP WHERE ID = @ID";
                            using (SqlCommand cmd = new SqlCommand(updateStore, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Deduct", deductThis);
                                cmd.Parameters.AddWithValue("@ID", dr["ID"]);
                                cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                                cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                cmd.ExecuteNonQuery();
                            }

                            grNos.Add(dr["GR_NO"].ToString());
                            deductedQuantities.Add(deductThis);
                            remaining -= deductThis;
                        }

                        // Update STOCK table
                        string updateStockQuery = "UPDATE STOCK SET QTY = QTY - @Deduct, F_USER_STAMP = @F_USER_STAMP, F_TIME_STAMP = @F_TIME_STAMP WHERE PART_ID = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(updateStockQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Deduct", issuedQty);
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            cmd.Parameters.AddWithValue("@F_USER_STAMP", lbusername.Text);
                            cmd.Parameters.AddWithValue("@F_TIME_STAMP", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        // Insert into MATERIAL_ISSUE (multiple rows with GR_NO)
                        for (int i = 0; i < grNos.Count; i++)
                        {
                            string insertQuery = @"
                                INSERT INTO MATERIAL_ISSUE
                                (MATREQ_NO, PART_NO, PART_NAME, ISSUED_QTY, STATUS, USER_STAMP, TIME_STAMP, MS_NO, GR_NO, WO_NO)
                                VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @USER_STAMP, @TIME_STAMP, @MS_NO, @GR_NO, @WO_NO)";

                            using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                                cmd.Parameters.AddWithValue("@PART_NAME", partName);
                                cmd.Parameters.AddWithValue("@ISSUED_QTY", deductedQuantities[i]);
                                cmd.Parameters.AddWithValue("@STATUS", "ISSUED");
                                cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                                cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                cmd.Parameters.AddWithValue("@MS_NO", msNo);
                                cmd.Parameters.AddWithValue("@GR_NO", grNos[i]);
                                cmd.Parameters.AddWithValue("@WO_NO", woNo);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // STOCK_LEDGER ENTRY (Common for both Sub-FG and Normal parts)
                    DateTime currentDate = DateTime.Today;
                    string checkLedger = "SELECT COUNT(*) FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                    bool ledgerExists = false;
                    using (SqlCommand cmd = new SqlCommand(checkLedger, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                        cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                        ledgerExists = (int)cmd.ExecuteScalar() > 0;
                    }

                    if (ledgerExists)
                    {
                        string updateLedger = @"UPDATE STOCK_LEDGER SET ISSUED_QTY = ISNULL(ISSUED_QTY,0) + @IssuedQty, 
                                                [TIMESTAMP] = @Now, USER_STAMP = @User
                                                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                        using (SqlCommand cmd = new SqlCommand(updateLedger, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        decimal openingQty = 0, openingVal = 0;
                        string prevDay = @"SELECT TOP 1 ISNULL(SUM(CLOSING_QTY),0), ISNULL(SUM(CLOSING_VALUE),0)
                           FROM STOCK_LEDGER WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
                           GROUP BY CAST([TIMESTAMP] AS DATE) ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
                        using (SqlCommand cmd = new SqlCommand(prevDay, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            cmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    openingQty = r.GetDecimal(0);
                                    openingVal = r.GetDecimal(1);
                                }
                            }
                        }

                        string insertLedger = @"INSERT INTO STOCK_LEDGER 
                            (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
                             ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
                            VALUES (@PartNo, @OQty, @OVal, 0, 0, @IssuedQty, 0, 0, @Now, @User)";
                        using (SqlCommand cmd = new SqlCommand(insertLedger, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            cmd.Parameters.AddWithValue("@OQty", openingQty);
                            cmd.Parameters.AddWithValue("@OVal", openingVal);
                            cmd.Parameters.AddWithValue("@IssuedQty", issuedQty);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                // Close Material Request & Work Order
                var partNos = GridData.AsEnumerable().Select(r => r["PART_NO"].ToString()).Distinct();
                foreach (string pn in partNos)
                {
                    string closeMR = "UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @MR AND PART_NO = @PN";
                    using (SqlCommand cmd = new SqlCommand(closeMR, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MR", matReqNo);
                        cmd.Parameters.AddWithValue("@PN", pn);
                        cmd.ExecuteNonQuery();
                    }
                }

                string closeWO = "UPDATE tbl_WorkOrder SET STATUS = 'Closed' WHERE WO_NO = @WO";
                using (SqlCommand cmd = new SqlCommand(closeWO, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@WO", woNo);
                    cmd.ExecuteNonQuery();
                }

                // COMMIT - ALL OR NOTHING
                transaction.Commit();
                GridData.Clear();
                lbalert.Visible = true;
                lbalert.Text = "Data saved successfully!";
                Response.Redirect("MATERIAL_ISSUE.aspx");
            }
            catch (Exception ex)
            {
                // ROLLBACK on any error
                if (transaction != null)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch { }
                }

                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                    con.Close();
                if (con != null)
                    con.Dispose();
            }
        }
        private string GenerateNextMSNo()
        {
            string newMSNo = "MI0000000001";

            try
            {
                string query = @"
SELECT TOP 1 MS_NO
FROM MATERIAL_ISSUE
WHERE MS_NO LIKE 'MI%'
  AND TRY_CONVERT(BIGINT, SUBSTRING(MS_NO, 3, LEN(MS_NO))) IS NOT NULL
ORDER BY TRY_CONVERT(BIGINT, SUBSTRING(MS_NO, 3, LEN(MS_NO))) DESC";

                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null && !string.IsNullOrWhiteSpace(result.ToString()))
                    {
                        string lastMSNo = result.ToString().Trim();   // Example: MI0000000001
                        string numericPart = lastMSNo.Substring(2);  // 0000000001

                        if (long.TryParse(numericPart, out long number))
                        {
                            number++;
                            newMSNo = "MI" + number.ToString("D10");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error generating MS_NO: " + ex.Message;
            }

            return newMSNo;
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            GridData.Clear();
            gvSubParts.DataSource = null;
            gvSubParts.DataBind();
            lbalert.Visible = true;
            lbalert.Text = "Grid cleared successfully!";
        }
    }
}
