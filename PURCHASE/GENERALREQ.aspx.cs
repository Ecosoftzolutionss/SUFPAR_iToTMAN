using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.PURCHASE
{
    public partial class GENERALREQ : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
            DetailGrid();
            lbalert.Visible = false;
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
            if (arr.Length < 108)
            {
                return;
            }
            string permission = arr[173];
            if (permission == "2")
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }

        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT MR.MATREQ_NO, MR.MATREQ_DATE AS REQ_DATE, MR.ISSUE_DATE AS ISSUED_DATE,MR.PART_NO,MR.PART_NAME, MR.LINE AS LINE_NUMBER FROM MATERIAL_REQUEST MR JOIN PART_MASTER PM ON MR.PART_NO = PM.PART_NO WHERE MR.STATUS = 'Open' AND MR.WO_NO IS NULL ORDER BY MR.ID DESC; ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridDetail.DataSource = ds;
                GridDetail.DataBind();
                GridDetail.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridDetail.DataSource = ds;
                GridDetail.DataBind();
                int columncount = GridDetail.Rows[0].Cells.Count;
                GridDetail.Rows[0].Cells.Clear();
                GridDetail.Rows[0].Cells.Add(new TableCell());
                GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                GridDetail.Rows[0].Cells[0].Text = "No Records Found";
            }
            GridDetail.UseAccessibleHeader = true;
            GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            return;
        }

        protected void Issue_Command(object sender, CommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split('|');

            string matReqNo = args[0]; // MATREQ_NO
            string reqDate = args[1]; // REQ_DATE
            string issuedDate = args[2]; // ISSUED_DATE
            string line = args[3]; // LINE_NUMBER
            string partNo = args[4]; // PART_NO  ✅

            // Direct ga PART_NO use cheyyachu
            txtitemno.Text = partNo;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
            SELECT WO_NO, PART_NAME, REQ_OTY 
            FROM MATERIAL_REQUEST 
            WHERE MATREQ_NO = @MatReqNo 
              AND PART_NO = @PartNo
              AND STATUS = 'Open'", con);

                cmd.Parameters.AddWithValue("@MatReqNo", matReqNo);
                cmd.Parameters.AddWithValue("@PartNo", partNo);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtwoid.Text = reader["WO_NO"].ToString();
                    txtitemname.Text = reader["PART_NAME"].ToString();
                    txtreqty.Text = reader["REQ_OTY"].ToString();

                    txtmatreqno.Text = matReqNo;
                    txtdate.Text = Convert.ToDateTime(reqDate).ToString("yyyy-MM-dd");
                    txtissuedate.Text = issuedDate;
                    txtline.Text = line;

                    LoadStockGrid(partNo); // ✅ PART_NO use
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "showModal();", true);
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "No open material request found!";
                }
                reader.Close();
                con.Close();
            }
        }


        private void LoadStockGrid(string partno)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM STORE_TRANSACTION WHERE PART_NO = @PartNo AND QTY != '0.00' ORDER BY ID DESC", con);
                cmd.Parameters.AddWithValue("@PartNo", partno);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                con.Close();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvStock.DataSource = ds;
                    gvStock.DataBind();
                    gvStock.Visible = true;
                }
                else
                {
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    gvStock.DataSource = ds;
                    gvStock.DataBind();
                    int columncount = gvStock.Rows[0].Cells.Count;
                    gvStock.Rows[0].Cells.Clear();
                    gvStock.Rows[0].Cells.Add(new TableCell());
                    gvStock.Rows[0].Cells[0].ColumnSpan = columncount;
                    gvStock.Rows[0].Cells[0].Text = "No Records Found";
                }
                gvStock.UseAccessibleHeader = true;
                gvStock.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        private string GenerateNextMSNo()
        {
            string newMSNo = "MI0000000001"; // Default first number
            try
            {
                string query = "SELECT TOP 1 MS_NO FROM MATERIAL_ISSUE ORDER BY MS_NO DESC";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && !string.IsNullOrEmpty(result.ToString()))
                        {
                            string lastMSNo = result.ToString(); // e.g., MI0000000001
                            string numericPart = lastMSNo.Substring(2); // Extract numeric part (0000000001)
                            if (long.TryParse(numericPart, out long number))
                            {
                                number++; // Increment the number
                                newMSNo = "MI" + number.ToString("D10"); // Format with leading zeros (e.g., MI0000000002)
                            }
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex); // Log error but return default or handle appropriately
            }
            return newMSNo;
        }

        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string woid = txtwoid.Text.Trim();
        //        string itemno = txtitemno.Text.Trim();
        //        string itemname = txtitemname.Text.Trim();
        //        string date = txtdate.Text.Trim();
        //        string reqty = txtreqty.Text.Trim();
        //        string mtno = txtmatreqno.Text.Trim();
        //        string issueDate = txtissuedate.Text.Trim();
        //        string line = txtline.Text.Trim();
        //        decimal requestedQty = 0;
        //        string msNo = GenerateNextMSNo();
        //        decimal.TryParse(txtreqty.Text.Trim(), out requestedQty);
        //        bool hasValidEntry = false; // <-- flag to check at least one entry

        //        // Step 1: Validate location (RACK_NO) is not empty
        //        decimal totalIssueQty = 0;

        //        foreach (GridViewRow gvrow1 in gvStock.Rows)
        //        {
        //            TextBox txtQty1 = (TextBox)gvrow1.FindControl("txtqty");
        //            TextBox txtLoc = (TextBox)gvrow1.FindControl("txtloc");
        //            TextBox txtGrNo = (TextBox)gvrow1.FindControl("txtgr");

        //            if (txtQty1 != null && !string.IsNullOrWhiteSpace(txtQty1.Text))
        //            {
        //                hasValidEntry = true; // At least one qty entered

        //                // Location validation
        //                if (txtLoc == null || string.IsNullOrWhiteSpace(txtLoc.Text))
        //                {
        //                    string grNo = txtGrNo != null ? txtGrNo.Text : "Unknown";
        //                    lbalert.Visible = true;
        //                    lbalert.Text = "Please do the store selection for GR NO: " + grNo + " and Part No: " + itemno;
        //                    return;
        //                }

        //                // Quantity validation
        //                decimal rowQty;
        //                if (!decimal.TryParse(txtQty1.Text.Trim(), out rowQty))
        //                {
        //                    lbalert.Visible = true;
        //                    lbalert.Text = "Invalid quantity entered in row " + (gvrow1.RowIndex + 1) + ". Please enter a numeric value.";
        //                    return;
        //                }

        //                totalIssueQty += rowQty; // ✅ Correct accumulation
        //            }
        //        }

        //        // Final validation
        //        if (totalIssueQty > requestedQty)
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = $"Error: Total issued quantity ({totalIssueQty}) exceeds requested quantity ({requestedQty})!";
        //            return;
        //        }

        //        if (!hasValidEntry) // No quantity entered in any row
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = "Please enter at least one issue quantity before saving.";
        //            return;
        //        }

        //        foreach (GridViewRow gvrow in gvStock.Rows)
        //        {
        //            TextBox txtQty = (TextBox)gvrow.FindControl("txtqty");
        //            TextBox txtComment = (TextBox)gvrow.FindControl("txtcomment");
        //            TextBox txtBatch = (TextBox)gvrow.FindControl("txtbat");
        //            TextBox txtGrNo = (TextBox)gvrow.FindControl("txtgr");
        //            TextBox txtStockQty = (TextBox)gvrow.FindControl("txtstockqty");
        //            if (txtQty != null && !string.IsNullOrWhiteSpace(txtQty.Text))
        //            {
        //                decimal issueQty = Convert.ToDecimal(txtQty.Text);
        //                decimal currentStock = Convert.ToDecimal(txtStockQty.Text);
        //                string batchNo = txtBatch.Text;
        //                string grNo = txtGrNo.Text;
        //                string comment = txtComment.Text;

        //                // 1. Insert into MATERIAL_ISSUE
        //                string insertQry = @"INSERT INTO MATERIAL_ISSUE
        //        (MATREQ_NO,PART_NO,PART_NAME,ISSUED_QTY,STATUS,USER_STAMP,TIME_STAMP,BATCH_NO,ISSUE_DATE,LINE,MS_NO,GR_NO,COMMENT)
        //        VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @Userstamp, @Timestamp,@BATCH_NO,@ISSUE_DATE,@LINE,@MS_NO,@GR_NO,@COMMENT)";
        //                using (SqlConnection conn = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(insertQry, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@MATREQ_NO", mtno);
        //                        cmd.Parameters.AddWithValue("@PART_NO", itemno);
        //                        cmd.Parameters.AddWithValue("@PART_NAME", itemname);
        //                        cmd.Parameters.AddWithValue("@ISSUED_QTY", issueQty);
        //                        cmd.Parameters.AddWithValue("@STATUS", "ISSUED");
        //                        cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
        //                        cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
        //                        cmd.Parameters.AddWithValue("@BATCH_NO", batchNo);
        //                        cmd.Parameters.AddWithValue("@ISSUE_DATE", issueDate);
        //                        cmd.Parameters.AddWithValue("@LINE", line);
        //                        cmd.Parameters.AddWithValue("@MS_NO", msNo);
        //                        cmd.Parameters.AddWithValue("@GR_NO", grNo);
        //                        cmd.Parameters.AddWithValue("@COMMENT", comment);
        //                        conn.Open();
        //                        cmd.ExecuteNonQuery();
        //                        conn.Close();
        //                    }
        //                }

        //                // 2. Update STORE_TRANSACTION (minus qty)
        //                string updateStoreQry = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Qty WHERE GR_NO = @GrNo AND PART_NO = @PartNo";
        //                using (SqlConnection conn = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(updateStoreQry, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@Qty", issueQty);
        //                        cmd.Parameters.AddWithValue("@GrNo", grNo);
        //                        cmd.Parameters.AddWithValue("@PartNo", itemno);
        //                        conn.Open();
        //                        cmd.ExecuteNonQuery();
        //                        conn.Close();
        //                    }
        //                }

        //                // 3. Update STOCK (minus qty)
        //                string updateStockQry = "UPDATE STOCK SET QTY = QTY - @Qty WHERE PART_ID = @PartNo";
        //                using (SqlConnection conn = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(updateStockQry, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@Qty", issueQty);
        //                        cmd.Parameters.AddWithValue("@PartNo", itemno);
        //                        conn.Open();
        //                        cmd.ExecuteNonQuery();
        //                        conn.Close();
        //                    }
        //                }

        //                // 4. If required qty completed, close MATERIAL_REQUEST
        //                string closeReqQry = "UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @MATREQ_NO AND PART_NO = @PartNo";
        //                using (SqlConnection conn = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(closeReqQry, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@MATREQ_NO", mtno);
        //                        cmd.Parameters.AddWithValue("@PartNo", itemno);
        //                        conn.Open();
        //                        cmd.ExecuteNonQuery();
        //                        conn.Close();
        //                    }
        //                }

        //                if (!string.IsNullOrEmpty(itemno))
        //                {
        //                    DateTime now = DateTime.Now;
        //                    DateTime currentDate = now.Date;  // safer than DateTime.Today in some scenarios

        //                    string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        //                    using (SqlConnection con = new SqlConnection(connStr))
        //                    {
        //                        con.Open();
        //                        using (SqlTransaction tran = con.BeginTransaction())
        //                        {
        //                            try
        //                            {
        //                                // 1. Check if today's record exists
        //                                string checkQuery = @"
        //            SELECT COUNT(*)
        //            FROM STOCK_LEDGER
        //            WHERE PART_NO = @PartNo 
        //            AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

        //                                using (SqlCommand cmdCheck = new SqlCommand(checkQuery, con, tran))
        //                                {
        //                                    cmdCheck.Parameters.AddWithValue("@PartNo", itemno);
        //                                    cmdCheck.Parameters.AddWithValue("@CurrentDate", currentDate);

        //                                    bool exists = (int)cmdCheck.ExecuteScalar() > 0;

        //                                    if (exists)
        //                                    {
        //                                        // 2A. Update – just add to ISSUED_QTY
        //                                        string updateQuery = @"
        //                    UPDATE STOCK_LEDGER
        //                    SET ISSUED_QTY   = ISNULL(ISSUED_QTY, 0) + @IssuedQty,
        //                        [TIMESTAMP]  = @Now,
        //                        USER_STAMP   = @User
        //                    WHERE PART_NO = @PartNo 
        //                    AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

        //                                        using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, con, tran))
        //                                        {
        //                                            cmdUpdate.Parameters.AddWithValue("@IssuedQty", issueQty);
        //                                            cmdUpdate.Parameters.AddWithValue("@PartNo", itemno);
        //                                            cmdUpdate.Parameters.AddWithValue("@CurrentDate", currentDate);
        //                                            cmdUpdate.Parameters.AddWithValue("@User", lbusername.Text);
        //                                            cmdUpdate.Parameters.AddWithValue("@Now", now);

        //                                            cmdUpdate.ExecuteNonQuery();
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        // 2B. Get previous closing (LAST record of previous day – not SUM)
        //                                        decimal prevClosingQty = 0;
        //                                        decimal prevClosingValue = 0;

        //                                        string prevQuery = @"
        //                    SELECT TOP 1 
        //                        CLOSING_QTY, 
        //                        CLOSING_VALUE
        //                    FROM STOCK_LEDGER
        //                    WHERE PART_NO = @PartNo 
        //                    AND [TIMESTAMP] < @TodayMidnight
        //                    ORDER BY [TIMESTAMP] DESC";

        //                                        using (SqlCommand cmdPrev = new SqlCommand(prevQuery, con, tran))
        //                                        {
        //                                            cmdPrev.Parameters.AddWithValue("@PartNo", itemno);
        //                                            cmdPrev.Parameters.AddWithValue("@TodayMidnight", currentDate);

        //                                            using (SqlDataReader r = cmdPrev.ExecuteReader())
        //                                            {
        //                                                if (r.Read() && !r.IsDBNull(0))
        //                                                {
        //                                                    prevClosingQty = r.GetDecimal(0);
        //                                                    prevClosingValue = r.GetDecimal(1);
        //                                                }
        //                                            }
        //                                        }

        //                                        // 3. Insert new day record
        //                                        string insertQuery = @"
        //                    INSERT INTO STOCK_LEDGER
        //                    (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, 
        //                     RECEIPT_QTY, RECEIPT_VALUE,
        //                     ISSUED_QTY, RETURN_QTY, RETURN_VALUE,
        //                     [TIMESTAMP], USER_STAMP)
        //                    VALUES
        //                    (@PartNo, @OpenQty, @OpenValue, 
        //                     0, 0,
        //                     @IssuedQty, 0, 0,
        //                     @Now, @User)";

        //                                        using (SqlCommand cmdInsert = new SqlCommand(insertQuery, con, tran))
        //                                        {
        //                                            cmdInsert.Parameters.AddWithValue("@PartNo", itemno);
        //                                            cmdInsert.Parameters.AddWithValue("@OpenQty", prevClosingQty);
        //                                            cmdInsert.Parameters.AddWithValue("@OpenValue", prevClosingValue);
        //                                            cmdInsert.Parameters.AddWithValue("@IssuedQty", issueQty);
        //                                            cmdInsert.Parameters.AddWithValue("@Now", now);
        //                                            cmdInsert.Parameters.AddWithValue("@User", lbusername.Text);

        //                                            cmdInsert.ExecuteNonQuery();
        //                                        }
        //                                    }

        //                                    tran.Commit();
        //                                }
        //                            }
        //                            catch
        //                            {
        //                                tran.Rollback();
        //                                throw; // or log error
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        DetailGrid();
        //        lbalert.Visible = true;
        //        lbalert.Text = "Data saved successfully!";
        //        return;
        //    }
        //    catch (Exception ex)
        //    {
        //        lbalert.Text = "Error: " + ex.Message;
        //        lbalert.CssClass = "text-danger";
        //    }
        //}

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection conn = null;
            SqlTransaction transaction = null;

            try
            {
                string woid = txtwoid.Text.Trim();
                string itemno = txtitemno.Text.Trim();
                string itemname = txtitemname.Text.Trim();
                string date = txtdate.Text.Trim();
                string reqty = txtreqty.Text.Trim();
                string mtno = txtmatreqno.Text.Trim();
                string issueDate = txtissuedate.Text.Trim();
                string line = txtline.Text.Trim();
                decimal requestedQty = 0;
                string msNo = GenerateNextMSNo();
                decimal.TryParse(txtreqty.Text.Trim(), out requestedQty);
                bool hasValidEntry = false;

                // ===== SINGLE CONNECTION & TRANSACTION START =====
                conn = new SqlConnection(connectionString);
                conn.Open();
                transaction = conn.BeginTransaction();

                // Step 1: Validate location (RACK_NO) is not empty
                decimal totalIssueQty = 0;

                foreach (GridViewRow gvrow1 in gvStock.Rows)
                {
                    TextBox txtQty1 = (TextBox)gvrow1.FindControl("txtqty");
                    TextBox txtLoc = (TextBox)gvrow1.FindControl("txtloc");
                    TextBox txtGrNo = (TextBox)gvrow1.FindControl("txtgr");

                    if (txtQty1 != null && !string.IsNullOrWhiteSpace(txtQty1.Text))
                    {
                        hasValidEntry = true;

                        // Location validation
                        if (txtLoc == null || string.IsNullOrWhiteSpace(txtLoc.Text))
                        {
                            string grNo = txtGrNo != null ? txtGrNo.Text : "Unknown";
                            lbalert.Visible = true;
                            lbalert.Text = "Please do the store selection for GR NO: " + grNo + " and Part No: " + itemno;
                            transaction.Rollback();
                            return;
                        }

                        // Quantity validation
                        decimal rowQty;
                        if (!decimal.TryParse(txtQty1.Text.Trim(), out rowQty))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Invalid quantity entered in row " + (gvrow1.RowIndex + 1) + ". Please enter a numeric value.";
                            transaction.Rollback();
                            return;
                        }

                        totalIssueQty += rowQty;
                    }
                }

                // Final validation
                if (totalIssueQty > requestedQty)
                {
                    lbalert.Visible = true;
                    lbalert.Text = $"Error: Total issued quantity ({totalIssueQty}) exceeds requested quantity ({requestedQty})!";
                    transaction.Rollback();
                    return;
                }

                if (!hasValidEntry)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter at least one issue quantity before saving.";
                    transaction.Rollback();
                    return;
                }

                // ===== PROCESS EACH ROW WITH SAME TRANSACTION =====
                foreach (GridViewRow gvrow in gvStock.Rows)
                {
                    TextBox txtQty = (TextBox)gvrow.FindControl("txtqty");
                    TextBox txtComment = (TextBox)gvrow.FindControl("txtcomment");
                    TextBox txtBatch = (TextBox)gvrow.FindControl("txtbat");
                    TextBox txtGrNo = (TextBox)gvrow.FindControl("txtgr");
                    TextBox txtStockQty = (TextBox)gvrow.FindControl("txtstockqty");

                    if (txtQty != null && !string.IsNullOrWhiteSpace(txtQty.Text))
                    {
                        decimal issueQty = Convert.ToDecimal(txtQty.Text);
                        decimal currentStock = Convert.ToDecimal(txtStockQty.Text);
                        string batchNo = txtBatch.Text;
                        string grNo = txtGrNo.Text;
                        string comment = txtComment.Text;

                        // ===== 1. INSERT INTO MATERIAL_ISSUE (SAME TRANSACTION) =====
                        string insertQry = @"INSERT INTO MATERIAL_ISSUE
                        (MATREQ_NO,PART_NO,PART_NAME,ISSUED_QTY,STATUS,USER_STAMP,TIME_STAMP,BATCH_NO,ISSUE_DATE,LINE,MS_NO,GR_NO,COMMENT)
                        VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @Userstamp, @Timestamp,@BATCH_NO,@ISSUE_DATE,@LINE,@MS_NO,@GR_NO,@COMMENT)";
                        using (SqlCommand cmd = new SqlCommand(insertQry, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MATREQ_NO", mtno);
                            cmd.Parameters.AddWithValue("@PART_NO", itemno);
                            cmd.Parameters.AddWithValue("@PART_NAME", itemname);
                            cmd.Parameters.AddWithValue("@ISSUED_QTY", issueQty);
                            cmd.Parameters.AddWithValue("@STATUS", "ISSUED");
                            cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                            cmd.Parameters.AddWithValue("@BATCH_NO", batchNo);
                            cmd.Parameters.AddWithValue("@ISSUE_DATE", issueDate);
                            cmd.Parameters.AddWithValue("@LINE", line);
                            cmd.Parameters.AddWithValue("@MS_NO", msNo);
                            cmd.Parameters.AddWithValue("@GR_NO", grNo);
                            cmd.Parameters.AddWithValue("@COMMENT", comment);
                            cmd.ExecuteNonQuery();
                        }

                        // ===== 2. UPDATE STORE_TRANSACTION (SAME TRANSACTION) =====
                        string updateStoreQry = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Qty WHERE GR_NO = @GrNo AND PART_NO = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(updateStoreQry, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Qty", issueQty);
                            cmd.Parameters.AddWithValue("@GrNo", grNo);
                            cmd.Parameters.AddWithValue("@PartNo", itemno);
                            cmd.ExecuteNonQuery();
                        }

                        // ===== 3. UPDATE STOCK (SAME TRANSACTION) =====
                        string updateStockQry = "UPDATE STOCK SET QTY = QTY - @Qty WHERE PART_ID = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(updateStockQry, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Qty", issueQty);
                            cmd.Parameters.AddWithValue("@PartNo", itemno);
                            cmd.ExecuteNonQuery();
                        }

                        // ===== 4. UPDATE MATERIAL_REQUEST STATUS (SAME TRANSACTION) =====
                        string closeReqQry = "UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @MATREQ_NO AND PART_NO = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(closeReqQry, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MATREQ_NO", mtno);
                            cmd.Parameters.AddWithValue("@PartNo", itemno);
                            cmd.ExecuteNonQuery();
                        }

                        // ===== 5. STOCK LEDGER UPDATE/INSERT (SAME TRANSACTION) =====
                        if (!string.IsNullOrEmpty(itemno))
                        {
                            DateTime now = DateTime.Now;
                            DateTime currentDate = now.Date;

                            // Check if today's record exists
                            string checkQuery = @"
                    SELECT COUNT(*)
                    FROM STOCK_LEDGER
                    WHERE PART_NO = @PartNo 
                    AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

                            using (SqlCommand cmdCheck = new SqlCommand(checkQuery, conn, transaction))
                            {
                                cmdCheck.Parameters.AddWithValue("@PartNo", itemno);
                                cmdCheck.Parameters.AddWithValue("@CurrentDate", currentDate);

                                bool exists = (int)cmdCheck.ExecuteScalar() > 0;

                                if (exists)
                                {
                                    // Update existing record
                                    string updateQuery = @"
                            UPDATE STOCK_LEDGER
                            SET ISSUED_QTY   = ISNULL(ISSUED_QTY, 0) + @IssuedQty,
                                [TIMESTAMP]  = @Now,
                                USER_STAMP   = @User
                            WHERE PART_NO = @PartNo 
                            AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

                                    using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, conn, transaction))
                                    {
                                        cmdUpdate.Parameters.AddWithValue("@IssuedQty", issueQty);
                                        cmdUpdate.Parameters.AddWithValue("@PartNo", itemno);
                                        cmdUpdate.Parameters.AddWithValue("@CurrentDate", currentDate);
                                        cmdUpdate.Parameters.AddWithValue("@User", lbusername.Text);
                                        cmdUpdate.Parameters.AddWithValue("@Now", now);

                                        cmdUpdate.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    // Get previous closing
                                    decimal prevClosingQty = 0;
                                    decimal prevClosingValue = 0;

                                    string prevQuery = @"
                            SELECT TOP 1 
                                CLOSING_QTY, 
                                CLOSING_VALUE
                            FROM STOCK_LEDGER
                            WHERE PART_NO = @PartNo 
                            AND [TIMESTAMP] < @TodayMidnight
                            ORDER BY [TIMESTAMP] DESC";

                                    using (SqlCommand cmdPrev = new SqlCommand(prevQuery, conn, transaction))
                                    {
                                        cmdPrev.Parameters.AddWithValue("@PartNo", itemno);
                                        cmdPrev.Parameters.AddWithValue("@TodayMidnight", currentDate);

                                        using (SqlDataReader r = cmdPrev.ExecuteReader())
                                        {
                                            if (r.Read() && !r.IsDBNull(0))
                                            {
                                                prevClosingQty = r.GetDecimal(0);
                                                prevClosingValue = r.GetDecimal(1);
                                            }
                                        }
                                    }

                                    // Insert new day record
                                    string insertQuery = @"
                            INSERT INTO STOCK_LEDGER
                            (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, 
                             RECEIPT_QTY, RECEIPT_VALUE,
                             ISSUED_QTY, RETURN_QTY, RETURN_VALUE,
                             [TIMESTAMP], USER_STAMP)
                            VALUES
                            (@PartNo, @OpenQty, @OpenValue, 
                             0, 0,
                             @IssuedQty, 0, 0,
                             @Now, @User)";

                                    using (SqlCommand cmdInsert = new SqlCommand(insertQuery, conn, transaction))
                                    {
                                        cmdInsert.Parameters.AddWithValue("@PartNo", itemno);
                                        cmdInsert.Parameters.AddWithValue("@OpenQty", prevClosingQty);
                                        cmdInsert.Parameters.AddWithValue("@OpenValue", prevClosingValue);
                                        cmdInsert.Parameters.AddWithValue("@IssuedQty", issueQty);
                                        cmdInsert.Parameters.AddWithValue("@Now", now);
                                        cmdInsert.Parameters.AddWithValue("@User", lbusername.Text);

                                        cmdInsert.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }
                }

                // ===== COMMIT ALL CHANGES =====
                transaction.Commit();
                DetailGrid();
                lbalert.Visible = true;
                lbalert.Text = "Data saved successfully!";
                return;
            }
            catch (Exception ex)
            {
                // ===== ROLLBACK ON ANY ERROR =====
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
                lbalert.CssClass = "text-danger";
            }
            finally
            {
                // ===== PROPER CLEANUP =====
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
                if (conn != null)
                    conn.Dispose();
            }
        }
    }
}