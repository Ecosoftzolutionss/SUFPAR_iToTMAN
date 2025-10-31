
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
SELECT MR.MATREQ_NO, 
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
GROUP BY MR.MATREQ_NO, B.INPART_NO, B.INPART_NAME, S.QTY, MR.REQ_OTY;";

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

                // Optional: default value set cheyadam
                foreach (DataRow row in dt.Rows)
                {
                    row["IssuedQty"] = 0;
                }

                GridData = dt; // Store in ViewState or Session if needed
                gvSubParts.DataSource = dt;
                gvSubParts.DataBind();
                foreach (DataRow row in dt.Rows)
                {
                    string inPartNo = row["PART_NO"]?.ToString();
                    if (!string.IsNullOrEmpty(inPartNo))
                    {
                        BindOutputParts(inPartNo);
                    }
                }
            }
        }
        private void BindOutputParts(string inPartNo)
        {
            if (string.IsNullOrEmpty(inPartNo)) return;
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query = @"
                SELECT b.FGINPART_NO AS INPART_NO, b.INPART_NO AS OUTPART_NO, b.INPART_NAME AS OUTPART_NAME, ISNULL(b.USAGE, 0) AS OUTPUT_USAGE
                FROM BOM b
                INNER JOIN PART_MASTER pm ON b.INPART_NO = pm.PART_NO
                WHERE b.FGINPART_NO = @INPART_NO";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@INPART_NO", inPartNo);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                // Only proceed if data is returned
                if (dt.Rows.Count == 0)
                {
                    return;
                }
                // Merge new data with existing OutputPartsData, avoiding duplicates
                DataTable mergedDt = OutputPartsData.Clone();
                // Copy existing rows to mergedDt
                foreach (DataRow existingRow in OutputPartsData.Rows)
                {
                    DataRow newRow = mergedDt.NewRow();
                    newRow["INPART_NO"] = existingRow["INPART_NO"];
                    newRow["OUTPART_NO"] = existingRow["OUTPART_NO"];
                    newRow["OUTPART_NAME"] = existingRow["OUTPART_NAME"];
                    newRow["OUTPUT_USAGE"] = existingRow["OUTPUT_USAGE"];
                    mergedDt.Rows.Add(newRow);
                }
                // Add new rows from dt, checking for duplicates
                foreach (DataRow row in dt.Rows)
                {
                    string outPartNo = row["OUTPART_NO"]?.ToString() ?? "";
                    string inPartNoCheck = row["INPART_NO"]?.ToString() ?? "";
                    // Skip if OUTPART_NO is empty
                    if (string.IsNullOrEmpty(outPartNo)) continue;
                    DataRow[] existingRows = mergedDt.Select($"INPART_NO = '{inPartNoCheck}' AND OUTPART_NO = '{outPartNo}'");
                    if (existingRows.Length == 0)
                    {
                        DataRow newRow = mergedDt.NewRow();
                        newRow["INPART_NO"] = inPartNoCheck;
                        newRow["OUTPART_NO"] = outPartNo;
                        newRow["OUTPART_NAME"] = row["OUTPART_NAME"]?.ToString() ?? "";
                        // Safely convert OUTPUT_USAGE, default to 0 if null or invalid
                        decimal outputUsage;
                        newRow["OUTPUT_USAGE"] = decimal.TryParse(row["OUTPUT_USAGE"]?.ToString(), out outputUsage) ? outputUsage : 0;
                        mergedDt.Rows.Add(newRow);
                    }
                }
                OutputPartsData = mergedDt;
                gvOutputParts.DataSource = OutputPartsData;
                gvOutputParts.DataBind();
            }
        }

        protected void btnToggleOutputGrid_Click(object sender, EventArgs e)
        {
            if (gvOutputParts.Visible)
            {
                gvOutputParts.Visible = false;
                btnToggleOutputGrid.Text = "Show Output Parts";
            }
            else
            {
                gvOutputParts.Visible = true;
                btnToggleOutputGrid.Text = "Hide Output Parts";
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



        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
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
                    if (string.IsNullOrEmpty(rackNo))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = $"Please do the store in for Part No {partNo}. Rack number is missing.";
                        return;
                    }
                }

                // Validate IssuedQty in GridView
                foreach (GridViewRow row in gvSubParts.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        string partNo = row.Cells[2].Text; // PART_NO column
                        TextBox txtIssuedQty = row.FindControl("txtIssuedQty") as TextBox;
                        if (txtIssuedQty != null && !decimal.TryParse(txtIssuedQty.Text, out decimal issuedQty))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Error: Invalid quantity entered for Part No {partNo}!";
                            return;
                        }
                    }
                }

                // Check if at least one valid IssuedQty is entered
                bool hasValidQuantity = false;
                foreach (GridViewRow row in gvSubParts.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        string partNo = row.Cells[2].Text; // PART_NO column
                        TextBox txtIssuedQty = row.FindControl("txtIssuedQty") as TextBox;
                        if (txtIssuedQty != null && !string.IsNullOrEmpty(txtIssuedQty.Text))
                        {
                            if (decimal.TryParse(txtIssuedQty.Text, out decimal issuedQty))
                            {
                                if (issuedQty > 0) // Ensure quantity is positive
                                {
                                    hasValidQuantity = true;
                                    DataRow[] rows = GridData.Select($"PART_NO = '{partNo}'");
                                    if (rows.Length > 0)
                                    {
                                        rows[0]["IssuedQty"] = issuedQty; // Update GridData with valid IssuedQty
                                    }
                                }
                            }
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Error: Invalid issued quantity for Part No {partNo}!";
                                return;
                            }
                        }
                    }
                }

                // If no valid quantities were entered, show error and stop
                if (!hasValidQuantity)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Error: Enter the quantity for at least one part!";
                    return;
                }

                // Validate IssuedQty against RequestedQty
                foreach (DataRow row in GridData.Rows)
                {
                    string partNo = row["PART_NO"]?.ToString() ?? string.Empty;
                    decimal issuedQty = row["IssuedQty"] is DBNull ? 0m : Convert.ToDecimal(row["IssuedQty"]);
                    decimal reqQty = row["REQ_OTY"] is DBNull ? 0m : Convert.ToDecimal(row["REQ_OTY"]);
                    if (issuedQty != reqQty)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = issuedQty > reqQty
                            ? $"Error: Issued quantity ({issuedQty}) for Part No {partNo} exceeds requested quantity ({reqQty})!"
                            : $"Error: Issued quantity ({issuedQty}) for Part No {partNo} is less than requested quantity ({reqQty})! Partial issue not allowed.";
                        return;
                    }
                }

                // Retrieve session values
                string matReqNo = Session["matReqNo"]?.ToString();
                string woNo = Session["woNo"]?.ToString();
                string fgPartNo = Session["itemNo"]?.ToString();
                if (string.IsNullOrEmpty(matReqNo) || string.IsNullOrEmpty(woNo) || string.IsNullOrEmpty(fgPartNo))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Session data missing. Please scan a valid material request first.";
                    return;
                }

                // Validate stock for INPART_NO and OUTPART_NO before transaction
                foreach (DataRow row in GridData.Rows)
                {
                    string partNo = row["PART_NO"].ToString();
                    decimal issuedQty = Convert.ToDecimal(row["IssuedQty"]);
                    if (issuedQty <= 0) continue;

                    // Check INPART_NO stock
                    decimal inPartStock = 0;
                    string inPartStockQuery = @"SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PART_NO";
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand(inPartStockQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            inPartStock = Convert.ToDecimal(cmd.ExecuteScalar());
                        }
                        con.Close();
                    }
                    if (inPartStock < issuedQty)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = $"Stock not available for INPART_NO: {partNo}. Required: {issuedQty}, Available: {inPartStock}";
                        return;
                    }

                    // Check OUTPART_NO in BOM
                    DataTable outputParts = new DataTable();
                    string bomQuery = @"
                SELECT b.INPART_NO AS OUTPART_NO, ISNULL(b.USAGE, 0) AS OUTPUT_USAGE, pm.ACTIVATE_STATE
                FROM BOM b
                INNER JOIN PART_MASTER pm ON b.INPART_NO = pm.PART_NO
                WHERE b.FGINPART_NO = @INPART_NO";
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand(bomQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@INPART_NO", partNo);
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                da.Fill(outputParts);
                            }
                        }
                        con.Close();
                    }

                    // Validate stock for OUTPART_NO
                    foreach (DataRow outRow in outputParts.Rows)
                    {
                        string outPartNo = outRow["OUTPART_NO"]?.ToString();
                        if (string.IsNullOrEmpty(outPartNo)) continue;

                        string activateState = outRow["ACTIVATE_STATE"]?.ToString();
                        //if (string.IsNullOrEmpty(activateState) || activateState == "INACTIVE")
                        //{
                        //    lbalert.Visible = true;
                        //    lbalert.Text = $"Subpart {outPartNo} is inactive for INPART_NO: {partNo}";
                        //    return;
                        //}

                        decimal outputUsage = decimal.TryParse(outRow["OUTPUT_USAGE"]?.ToString(), out decimal usage) ? usage : 0;
                        decimal requiredOutQty = issuedQty * outputUsage;
                        if (requiredOutQty <= 0) continue;

                        decimal outPartStock = 0;
                        decimal childStoreQty = 0;
                        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                        {
                            con.Open();
                            // Fetch stock from STOCK table
                            string childStockQuery = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlCommand childStockCmd = new SqlCommand(childStockQuery, con))
                            {
                                childStockCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                outPartStock = Convert.ToDecimal(childStockCmd.ExecuteScalar());
                            }

                            // Fetch store transactions for FIFO
                            string childStoreQuery = @"
                        SELECT GRN.GR_NO, GRN.GR_DATE, GRN.PART_NO, ST.QTY, ST.ID
                        FROM GOODS_RECEIPT_DETAILS GRN
                        JOIN STORE_TRANSACTION ST ON GRN.GR_NO = ST.GR_NO AND GRN.PART_NO = ST.PART_NO
                        WHERE GRN.PART_NO = @PartNo AND ST.QTY > 0
                        ORDER BY GRN.GR_DATE ASC";
                            DataTable childDt = new DataTable();
                            using (SqlCommand childStoreCmd = new SqlCommand(childStoreQuery, con))
                            {
                                childStoreCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                using (SqlDataAdapter da = new SqlDataAdapter(childStoreCmd))
                                {
                                    da.Fill(childDt);
                                }
                            }

                            if (childDt.Rows.Count == 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Subpart {outPartNo} not found in store or no available stock for INPART_NO: {partNo}";
                                con.Close();
                                return;
                            }

                            // Calculate total store quantity
                            foreach (DataRow dr in childDt.Rows)
                            {
                                childStoreQty += Convert.ToDecimal(dr["QTY"]);
                            }

                            // Check stock consistency
                            if (Math.Abs(outPartStock - childStoreQty) > 0.01m)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Stock discrepancy for OUTPART_NO: {outPartNo}. STOCK: {outPartStock}, STORE: {childStoreQty}";
                                con.Close();
                                return;
                            }

                            // Validate available quantity
                            decimal childAvailableQty = Math.Min(outPartStock, childStoreQty);
                            if (requiredOutQty > childAvailableQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Insufficient stock for OUTPART_NO: {outPartNo}. Required: {requiredOutQty}, Available: {childAvailableQty}";
                                con.Close();
                                return;
                            }
                            con.Close();
                        }
                    }
                }

                // Generate MS_NO
                string msNo = GenerateNextMSNo();

                // Start transaction
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();
                    try
                    {
                        foreach (DataRow row in GridData.Rows)
                        {
                            string partNo = row["PART_NO"].ToString();
                            decimal issuedQty = Convert.ToDecimal(row["IssuedQty"]);
                            decimal reqQty = Convert.ToDecimal(row["REQ_OTY"]);
                            decimal stockQty = Convert.ToDecimal(row["STOCK_QTY"]);
                            string partName = row["PART_NAME"].ToString();

                            // Validate IssuedQty
                            if (issuedQty > reqQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Error: Issued quantity ({issuedQty}) for Part No {partNo} exceeds requested quantity ({reqQty})!";
                                transaction.Rollback();
                                return;
                            }
                            if (issuedQty > stockQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Error: Issued quantity ({issuedQty}) for Part No {partNo} exceeds available stock ({stockQty})!";
                                transaction.Rollback();
                                return;
                            }
                            if (issuedQty < 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Error: Issued quantity for Part No {partNo} cannot be negative!";
                                transaction.Rollback();
                                return;
                            }
                            if (issuedQty <= 0) continue;

                            // Fetch stock from STOCK table
                            string stockQuery = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlCommand stockCmd = new SqlCommand(stockQuery, con, transaction))
                            {
                                stockCmd.Parameters.AddWithValue("@PartNo", partNo);
                                decimal stockQtyDb = Convert.ToDecimal(stockCmd.ExecuteScalar());

                                // Fetch store transactions for FIFO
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
                                    {
                                        da.Fill(dt);
                                    }
                                }

                                if (dt.Rows.Count == 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Part {partNo} not found in store or no available stock.";
                                    transaction.Rollback();
                                    return;
                                }

                                // Calculate total store quantity
                                decimal storeQty = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    storeQty += Convert.ToDecimal(dr["QTY"]);
                                }

                                // Check stock consistency
                                if (Math.Abs(stockQtyDb - storeQty) > 0.01m)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Stock discrepancy for PART_NO: {partNo}. STOCK: {stockQtyDb}, STORE: {storeQty}";
                                    transaction.Rollback();
                                    return;
                                }

                                // Validate available quantity
                                decimal availableQty = Math.Min(stockQtyDb, storeQty);
                                if (issuedQty > availableQty)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Insufficient stock for PART_NO: {partNo}. Required: {issuedQty}, Available: {availableQty}";
                                    transaction.Rollback();
                                    return;
                                }

                                // Deduct from STORE_TRANSACTION in FIFO order
                                List<string> grNos = new List<string>();
                                List<decimal> deductedQuantities = new List<decimal>();
                                decimal remaining = issuedQty;
                                decimal totalDeducted = 0;

                                foreach (DataRow dr in dt.Rows)
                                {
                                    if (remaining <= 0) break;
                                    decimal thisQty = Convert.ToDecimal(dr["QTY"]);
                                    decimal deductThis = Math.Min(thisQty, remaining);

                                    string updateStoreQuery = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Deduct, UserStamp = @USER_STAMP, TimeStamp = @TIME_STAMP WHERE ID = @ID";
                                    using (SqlCommand updateStoreCmd = new SqlCommand(updateStoreQuery, con, transaction))
                                    {
                                        updateStoreCmd.Parameters.AddWithValue("@Deduct", deductThis);
                                        updateStoreCmd.Parameters.AddWithValue("@ID", dr["ID"]);
                                        updateStoreCmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                                        updateStoreCmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                        updateStoreCmd.ExecuteNonQuery();
                                    }

                                    grNos.Add(dr["GR_NO"].ToString());
                                    deductedQuantities.Add(deductThis);
                                    remaining -= deductThis;
                                    totalDeducted += deductThis;
                                }

                                // Update STOCK table
                                if (totalDeducted > 0)
                                {
                                    string updateStockQuery = "UPDATE STOCK SET QTY = QTY - @Deduct, F_USER_STAMP = @F_USER_STAMP, F_TIME_STAMP = @F_TIME_STAMP WHERE PART_ID = @PartNo";
                                    using (SqlCommand updateStockCmd = new SqlCommand(updateStockQuery, con, transaction))
                                    {
                                        updateStockCmd.Parameters.AddWithValue("@Deduct", totalDeducted);
                                        updateStockCmd.Parameters.AddWithValue("@PartNo", partNo);
                                        updateStockCmd.Parameters.AddWithValue("@F_USER_STAMP", lbusername.Text);
                                        updateStockCmd.Parameters.AddWithValue("@F_TIME_STAMP", DateTime.Now);
                                        updateStockCmd.ExecuteNonQuery();
                                    }
                                }

                                // Insert into MATERIAL_ISSUE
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

                                // Update or insert into STOCK_LEDGER
                                if (!string.IsNullOrEmpty(partNo))
                                {
                                    DateTime currentDate = DateTime.Today;
                                    string checkLedgerQuery = @"
                                SELECT COUNT(*)
                                FROM STOCK_LEDGER
                                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                    using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, con, transaction))
                                    {
                                        checkLedgerCmd.Parameters.AddWithValue("@PartNo", partNo);
                                        checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                        bool recordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;

                                        if (recordExists)
                                        {
                                            string updateLedgerQuery = @"
                                        UPDATE STOCK_LEDGER
                                        SET ISSUED_QTY = ISNULL(ISSUED_QTY, 0) + @IssuedQty,
                                            [TIMESTAMP] = @Now,
                                            USER_STAMP = @User
                                        WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                            using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, con, transaction))
                                            {
                                                updateLedgerCmd.Parameters.AddWithValue("@IssuedQty", totalDeducted);
                                                updateLedgerCmd.Parameters.AddWithValue("@PartNo", partNo);
                                                updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                                updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                                updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                                updateLedgerCmd.ExecuteNonQuery();
                                            }
                                        }
                                        else
                                        {
                                            //    decimal openingStockQty = 0;
                                            //    decimal openingStockValue = 0;
                                            //    string previousDayQuery = @"
                                            //SELECT ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
                                            //FROM STOCK_LEDGER
                                            //WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @PreviousDay";
                                            //    using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, con, transaction))
                                            //    {
                                            //        previousDayCmd.Parameters.AddWithValue("@PartNo", partNo);
                                            //        previousDayCmd.Parameters.AddWithValue("@PreviousDay", currentDate.AddDays(-1));
                                            //        using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                                            //        {
                                            //            if (reader.Read())
                                            //            {
                                            //                openingStockQty = reader.GetDecimal(0);
                                            //                openingStockValue = reader.GetDecimal(1);
                                            //            }
                                            //        }
                                            //    }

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

                                            string insertLedgerQuery = @"
                                        INSERT INTO STOCK_LEDGER
                                        (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
                                         ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
                                        VALUES
                                        (@PartNo, @OpeningStockQty, @OpeningStockValue, 0, 0,
                                         @IssuedQty, 0, 0, @Now, @User)";
                                            using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, con, transaction))
                                            {
                                                insertLedgerCmd.Parameters.AddWithValue("@PartNo", partNo);
                                                insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                                insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                                insertLedgerCmd.Parameters.AddWithValue("@IssuedQty", totalDeducted);
                                                insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                                insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                                insertLedgerCmd.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }

                                // Handle OUTPART_NO (child parts)
                                DataTable outputParts = new DataTable();
                                string bomQuery = @"
                            SELECT b.INPART_NO AS OUTPART_NO, ISNULL(b.USAGE, 0) AS OUTPUT_USAGE, pm.ACTIVATE_STATE
                            FROM BOM b
                            INNER JOIN PART_MASTER pm ON b.INPART_NO = pm.PART_NO
                            WHERE b.FGINPART_NO = @INPART_NO";
                                using (SqlCommand bomCmd = new SqlCommand(bomQuery, con, transaction))
                                {
                                    bomCmd.Parameters.AddWithValue("@INPART_NO", partNo);
                                    using (SqlDataAdapter da = new SqlDataAdapter(bomCmd))
                                    {
                                        da.Fill(outputParts);
                                    }
                                }

                                foreach (DataRow outRow in outputParts.Rows)
                                {
                                    string outPartNo = outRow["OUTPART_NO"]?.ToString();
                                    if (string.IsNullOrEmpty(outPartNo)) continue;

                                    //string activateState = outRow["ACTIVATE_STATE"]?.ToString();
                                    //if (string.IsNullOrEmpty(activateState) || activateState == "INACTIVE")
                                    //{
                                    //    lbalert.Visible = true;
                                    //    lbalert.Text = $"Subpart {outPartNo} is inactive for INPART_NO: {partNo}";
                                    //    transaction.Rollback();
                                    //    return;
                                    //}

                                    decimal outputUsage = decimal.TryParse(outRow["OUTPUT_USAGE"]?.ToString(), out decimal usage) ? usage : 0;
                                    decimal outPartQty = issuedQty * outputUsage;
                                    if (outPartQty <= 0) continue;

                                    // Fetch PART_NAME from PART_MASTER
                                    string outPartName = string.Empty;
                                    string outPartNameQuery = @"SELECT PART_NAME FROM PART_MASTER WHERE PART_NO = @PART_NO";
                                    using (SqlCommand outPartNameCmd = new SqlCommand(outPartNameQuery, con, transaction))
                                    {
                                        outPartNameCmd.Parameters.AddWithValue("@PART_NO", outPartNo);
                                        object outPartNameResult = outPartNameCmd.ExecuteScalar();
                                        outPartName = outPartNameResult != null ? outPartNameResult.ToString() : "Unknown";
                                    }


                                        // Fetch stock from STOCK table
                                        string childStockQuery = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
                                        using (SqlCommand childStockCmd = new SqlCommand(childStockQuery, con, transaction))
                                        {
                                            childStockCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                            decimal childStockQtyDb = Convert.ToDecimal(childStockCmd.ExecuteScalar());

                                            // Fetch store transactions for FIFO
                                            string childStoreQuery = @"
                                        SELECT GRN.GR_NO, GRN.GR_DATE, GRN.PART_NO, ST.QTY, ST.ID
                                        FROM GOODS_RECEIPT_DETAILS GRN
                                        JOIN STORE_TRANSACTION ST ON GRN.GR_NO = ST.GR_NO AND GRN.PART_NO = ST.PART_NO
                                        WHERE GRN.PART_NO = @PartNo AND ST.QTY > 0
                                        ORDER BY GRN.GR_DATE ASC";
                                            DataTable childDt = new DataTable();
                                            using (SqlCommand childStoreCmd = new SqlCommand(childStoreQuery, con, transaction))
                                            {
                                                childStoreCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                                using (SqlDataAdapter da = new SqlDataAdapter(childStoreCmd))
                                                {
                                                    da.Fill(childDt);
                                                }
                                            }

                                            if (childDt.Rows.Count == 0)
                                            {
                                                lbalert.Visible = true;
                                                lbalert.Text = $"Subpart {outPartNo} not found in store or no available stock.";
                                                transaction.Rollback();
                                                return;
                                            }

                                            // Calculate total store quantity
                                            decimal childStoreQty = 0;
                                            foreach (DataRow dr in childDt.Rows)
                                            {
                                                childStoreQty += Convert.ToDecimal(dr["QTY"]);
                                            }

                                            // Check stock consistency
                                            if (Math.Abs(childStockQtyDb - childStoreQty) > 0.01m)
                                            {
                                                lbalert.Visible = true;
                                                lbalert.Text = $"Stock discrepancy for OUTPART_NO: {outPartNo}. STOCK: {childStockQtyDb}, STORE: {childStoreQty}";
                                                transaction.Rollback();
                                                return;
                                            }

                                            // Validate available quantity
                                            decimal childAvailableQty = Math.Min(childStockQtyDb, childStoreQty);
                                            if (outPartQty > childAvailableQty)
                                            {
                                                lbalert.Visible = true;
                                                lbalert.Text = $"Insufficient stock for OUTPART_NO: {outPartNo}. Required: {outPartQty}, Available: {childAvailableQty}";
                                                transaction.Rollback();
                                                return;
                                            }

                                            // Deduct from STORE_TRANSACTION in FIFO order
                                            List<string> childGrNos = new List<string>();
                                            List<decimal> childDeductedQuantities = new List<decimal>();
                                            decimal childRemaining = outPartQty;
                                            decimal childTotalDeducted = 0;

                                            foreach (DataRow dr in childDt.Rows)
                                            {
                                                if (childRemaining <= 0) break;
                                                decimal thisQty = Convert.ToDecimal(dr["QTY"]);
                                                decimal deductThis = Math.Min(thisQty, childRemaining);

                                                string childUpdateStoreQuery = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Deduct, UserStamp = @USER_STAMP, TimeStamp = @TIME_STAMP WHERE ID = @ID";
                                                using (SqlCommand childUpdateStoreCmd = new SqlCommand(childUpdateStoreQuery, con, transaction))
                                                {
                                                    childUpdateStoreCmd.Parameters.AddWithValue("@Deduct", deductThis);
                                                    childUpdateStoreCmd.Parameters.AddWithValue("@ID", dr["ID"]);
                                                    childUpdateStoreCmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                                                    childUpdateStoreCmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                                    childUpdateStoreCmd.ExecuteNonQuery();
                                                }

                                                childGrNos.Add(dr["GR_NO"].ToString());
                                                childDeductedQuantities.Add(deductThis);
                                                childRemaining -= deductThis;
                                                childTotalDeducted += deductThis;
                                            }

                                            // Update STOCK table
                                            if (childTotalDeducted > 0)
                                            {
                                                string childUpdateStockQuery = "UPDATE STOCK SET QTY = QTY - @Deduct, F_USER_STAMP = @F_USER_STAMP, F_TIME_STAMP = @F_TIME_STAMP WHERE PART_ID = @PartNo";
                                                using (SqlCommand childUpdateStockCmd = new SqlCommand(childUpdateStockQuery, con, transaction))
                                                {
                                                    childUpdateStockCmd.Parameters.AddWithValue("@Deduct", childTotalDeducted);
                                                    childUpdateStockCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                                    childUpdateStockCmd.Parameters.AddWithValue("@F_USER_STAMP", lbusername.Text);
                                                    childUpdateStockCmd.Parameters.AddWithValue("@F_TIME_STAMP", DateTime.Now);
                                                    childUpdateStockCmd.ExecuteNonQuery();
                                                }
                                            }

                                            // Insert into MATERIAL_ISSUE
                                            for (int i = 0; i < childGrNos.Count; i++)
                                            {
                                                string childInsertQuery = @"
                                            INSERT INTO MATERIAL_ISSUE
                                            (MATREQ_NO, PART_NO, PART_NAME, ISSUED_QTY, STATUS, USER_STAMP, TIME_STAMP, MS_NO, GR_NO, WO_NO)
                                            VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @USER_STAMP, @TIME_STAMP, @MS_NO, @GR_NO, @WO_NO)";
                                                using (SqlCommand childInsertCmd = new SqlCommand(childInsertQuery, con, transaction))
                                                {
                                                    childInsertCmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                                                    childInsertCmd.Parameters.AddWithValue("@PART_NO", outPartNo);
                                                    childInsertCmd.Parameters.AddWithValue("@PART_NAME", outPartName);
                                                    childInsertCmd.Parameters.AddWithValue("@ISSUED_QTY", childDeductedQuantities[i]);
                                                    childInsertCmd.Parameters.AddWithValue("@STATUS", "ISSUED");
                                                    childInsertCmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                                                    childInsertCmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                                    childInsertCmd.Parameters.AddWithValue("@MS_NO", msNo);
                                                    childInsertCmd.Parameters.AddWithValue("@GR_NO", childGrNos[i]);
                                                    childInsertCmd.Parameters.AddWithValue("@WO_NO", woNo);
                                                    childInsertCmd.ExecuteNonQuery();
                                                }
                                            }

                                            // STOCK_LEDGER entry for OUTPART_NO
                                            if (!string.IsNullOrEmpty(outPartNo))
                                            {
                                                DateTime currentDate = DateTime.Today;
                                                string checkLedgerQuery = @"
                                            SELECT COUNT(*)
                                            FROM STOCK_LEDGER
                                            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                                using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, con, transaction))
                                                {
                                                    checkLedgerCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                                    checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                                    bool recordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;

                                                    if (recordExists)
                                                    {
                                                        string updateLedgerQuery = @"
                                                    UPDATE STOCK_LEDGER
                                                    SET ISSUED_QTY = ISNULL(ISSUED_QTY, 0) + @IssuedQty,
                                                        [TIMESTAMP] = @Now,
                                                        USER_STAMP = @User
                                                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                                        using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, con, transaction))
                                                        {
                                                            updateLedgerCmd.Parameters.AddWithValue("@IssuedQty", childTotalDeducted);
                                                            updateLedgerCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                                            updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                                            updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                                            updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                                            updateLedgerCmd.ExecuteNonQuery();
                                                        }
                                                    }
                                                    else
                                                    {
                                                    //    decimal openingStockQty = 0;
                                                    //    decimal openingStockValue = 0;
                                                    //    string previousDayQuery = @"
                                                    //SELECT ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
                                                    //FROM STOCK_LEDGER
                                                    //WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @PreviousDay";
                                                    //    using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, con, transaction))
                                                    //    {
                                                    //        previousDayCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                                    //        previousDayCmd.Parameters.AddWithValue("@PreviousDay", currentDate.AddDays(-1));
                                                    //        using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                                                    //        {
                                                    //            if (reader.Read())
                                                    //            {
                                                    //                openingStockQty = reader.GetDecimal(0);
                                                    //                openingStockValue = reader.GetDecimal(1);
                                                    //            }
                                                    //        }
                                                    //    }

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
                                                        previousDayCmd.Parameters.AddWithValue("@PartNo", outPartNo);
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

                                                    string insertLedgerQuery = @"
                                                    INSERT INTO STOCK_LEDGER
                                                    (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
                                                     ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
                                                    VALUES
                                                    (@PartNo, @OpeningStockQty, @OpeningStockValue, 0, 0,
                                                     @IssuedQty, 0, 0, @Now, @User)";
                                                        using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, con, transaction))
                                                        {
                                                            insertLedgerCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                                            insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                                            insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                                            insertLedgerCmd.Parameters.AddWithValue("@IssuedQty", childTotalDeducted);
                                                            insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                                            insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                                            insertLedgerCmd.ExecuteNonQuery();
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    
                                    // Handle MOT012 case if needed (e.g., no stock deduction, only MATERIAL_ISSUE entry)
                                }
                            }
                        }

                        // Update MATERIAL_REQUEST status to Closed
                        var partNos = GridData.AsEnumerable().Select(row => row["PART_NO"].ToString()).Distinct();
                        foreach (string partNo in partNos)
                        {
                            string closeReqQuery = @"
                        UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @MATREQ_NO AND PART_NO = @PART_NO";
                            using (SqlCommand cmd = new SqlCommand(closeReqQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Update tbl_WorkOrder status to Closed
                        string updateWorkOrderQuery = @"
                    UPDATE tbl_WorkOrder SET STATUS = 'Closed' WHERE WO_NO = @WO_NO";
                        using (SqlCommand updateWorkOrderCmd = new SqlCommand(updateWorkOrderQuery, con, transaction))
                        {
                            updateWorkOrderCmd.Parameters.AddWithValue("@WO_NO", woNo);
                            updateWorkOrderCmd.ExecuteNonQuery();
                        }

                        // Commit transaction
                        transaction.Commit();
                        GridData.Clear();
                        lbalert.Visible = true;
                        lbalert.Text = "✔ Data saved successfully!";
                        Response.Redirect("MATERIAL_ISSUE.aspx");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        lbalert.Visible = true;
                        lbalert.Text = $"Error: {ex.Message}";
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = $"Error: {ex.Message}";
            }
        }
        private string GenerateNextMSNo()
        {
            string newMSNo = "MI0000000001";
            try
            {
                string query = "SELECT TOP 1 MS_NO FROM MATERIAL_ISSUE ORDER BY MS_NO DESC";
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && !string.IsNullOrEmpty(result.ToString()))
                    {
                        string lastMSNo = result.ToString();
                        string numericPart = lastMSNo.Substring(2);
                        if (long.TryParse(numericPart, out long number))
                        {
                            number++;
                            newMSNo = "MI" + number.ToString("D10");
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error generating MS_NO: " + ex.Message;
            }
            return newMSNo;
        }
        private string GenerateNextProdMSNo()
        {
            string newMSNo = "PI0000000001";
            try
            {
                string query = "SELECT TOP 1 MS_NO FROM PRODUCTION_ISSUE ORDER BY MS_NO DESC";
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && !string.IsNullOrEmpty(result.ToString()))
                    {
                        string lastMSNo = result.ToString();
                        string numericPart = lastMSNo.Substring(2);
                        if (long.TryParse(numericPart, out long number))
                        {
                            number++;
                            newMSNo = "PI" + number.ToString("D10");
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error generating PRODUCTION MS_NO: " + ex.Message;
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
