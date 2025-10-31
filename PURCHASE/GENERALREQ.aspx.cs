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
                txtScan.Focus();
                txtScan.Text=string.Empty;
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
            string permission = arr[69];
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
            //SqlCommand cmd = new SqlCommand(" SELECT * FROM MATERIAL_REQUEST WHERE STATUS = 'Open' ORDER BY ID DESC; ", con);
            SqlCommand cmd = new SqlCommand("SELECT MR.* FROM MATERIAL_REQUEST MR JOIN PART_MASTER PM ON MR.PART_NO = PM.PART_NO WHERE MR.STATUS = 'Open' AND MR.WO_NO IS NULL ORDER BY MR.ID DESC; ", con);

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
        protected void txtScan_TextChanged(object sender, EventArgs e)
        {
            string scannedValue = txtScan.Text.Trim();
            if (string.IsNullOrEmpty(scannedValue))
            {
                return;
            }

            // Split the scanned value by space
            string[] parts = scannedValue.Split(' ');
            if (parts.Length < 2)
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid QR code format.');", true);
                lbalert.Visible = true;
                lbalert.Text = "Invalid QR code format!";

                txtScan.Text = "";
                txtScan.Focus();
                return;
            }

            string matReqNo = parts[0]; // Material Request ID
            string partNo = parts[1];   // Part No

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM MATERIAL_REQUEST WHERE MATREQ_NO = @MatReqNo AND PART_NO = @PartNo AND STATUS = 'Open' AND WO_NO IS NULL", con);
                cmd.Parameters.AddWithValue("@MatReqNo", matReqNo);
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string partName = reader["PART_NAME"].ToString(); // Store PART_NAME for txtitemname
                    reader.Close();
                    labeldata(matReqNo, partNo); // Populate textboxes
                    txtitemname.Text = partName; // Set item name
                    LoadStockGrid(partNo); // Load stock grid
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "showModal();", true);
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No open material request found for this Material Request ID and Part No.');", true);
                    txtScan.Focus();
                    lbalert.Visible = true;
                    lbalert.Text = "No open material request found for this Material Request ID and Part No!";
                    return;
                }
                con.Close();
            }
            txtScan.Text = ""; // Clear scan input after processing
        }

        private void labeldata(string mtno, string partno)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT WO_NO, PART_NO, PART_NAME, MATREQ_DATE, REQ_OTY,LINE,ISSUE_DATE FROM MATERIAL_REQUEST WHERE MATREQ_NO = @MatNo AND PART_NO = @partno", con);
                cmd.Parameters.AddWithValue("@MatNo", mtno);
                cmd.Parameters.AddWithValue("@partno", partno);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtwoid.Text = reader["WO_NO"].ToString();
                    txtitemno.Text = reader["PART_NO"].ToString();
                    txtdate.Text = Convert.ToDateTime(reader["MATREQ_DATE"]).ToString("yyyy-MM-dd");
                    txtreqty.Text = reader["REQ_OTY"].ToString();
                    txtmatreqno.Text = mtno;
                    txtissuedate.Text = reader["ISSUE_DATE"].ToString();
                    txtline.Text = reader["LINE"].ToString();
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
                    //btnSave.Visible = true;
                    //btnClear.Visible = true;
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
                    //btnSave.Visible = false;
                    //btnClear.Visible = false;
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
                            string lastMSNo = result.ToString(); // e.g., MS0000000001
                            string numericPart = lastMSNo.Substring(2); // Extract numeric part (0000000001)
                            if (long.TryParse(numericPart, out long number))
                            {
                                number++; // Increment the number
                                newMSNo = "MI" + number.ToString("D10"); // Format with leading zeros (e.g., MS0000000002)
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
        protected void btnSave_Click(object sender, EventArgs e)
        {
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


                bool hasValidEntry = false;  // <-- flag to check at least one entry
                                             // Step 1: Validate location (RACK_NO) is not empty
                foreach (GridViewRow gvrow1 in gvStock.Rows)
                {
                    TextBox txtQty1 = (TextBox)gvrow1.FindControl("txtqty");
                    TextBox txtLoc = (TextBox)gvrow1.FindControl("txtloc");
                    TextBox txtGrNo = (TextBox)gvrow1.FindControl("txtgr");

                    if (txtQty1 != null && !string.IsNullOrWhiteSpace(txtQty1.Text))
                    {
                        hasValidEntry = true; // Found at least one quantity entry

                        // Check if location is empty
                        if (txtLoc == null || string.IsNullOrWhiteSpace(txtLoc.Text))
                        {
                            string grNo = txtGrNo != null ? txtGrNo.Text : "Unknown";
                            lbalert.Visible = true;
                            lbalert.Text = "Please do the store selection for GR NO: " + grNo + " and Part No: " + itemno;
                            // Trigger JavaScript alert
                            //ClientScript.RegisterStartupScript(this.GetType(), "alert", "showAlert('Please do the store selection for GR NO: " + grNo + " and Part No: " + itemno + "');", true);
                            txtScan.Focus();
                            txtScan.Text = string.Empty;
                            return;

                        }

                        decimal issueQty1 = 0;
                        if (!decimal.TryParse(txtQty1.Text.Trim(), out issueQty1))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Invalid quantity entered in row " + (gvrow1.RowIndex + 1) + ". Please enter a numeric value.";
                            txtScan.Focus();
                            txtScan.Text = string.Empty;
                            return;
                        }
                        if (issueQty1 > requestedQty)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Error: Total issued quantity ({issueQty1}) exceeds requested quantity ({requestedQty})!";
                            txtScan.Focus();
                            txtScan.Text = string.Empty;
                            return;
                        }
                    }
                }

                if (!hasValidEntry)  // 🚨 No quantity entered in any row
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter at least one issue quantity before saving.";
                    txtScan.Focus();
                    txtScan.Text = string.Empty;
                    return;
                }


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

                        // 1. Insert into MATERIAL_ISSUE
                        string insertQry = @"INSERT INTO MATERIAL_ISSUE 
                (MATREQ_NO,PART_NO,PART_NAME,ISSUED_QTY,STATUS,USER_STAMP,TIME_STAMP,BATCH_NO,ISSUE_DATE,LINE,MS_NO,GR_NO,COMMENT) 
                VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @Userstamp, @Timestamp,@BATCH_NO,@ISSUE_DATE,@LINE,@MS_NO,@GR_NO,@COMMENT)";

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(insertQry, conn))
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
                                conn.Open();
                                cmd.ExecuteNonQuery();
                                conn.Close();
                            }
                        }

                        // 2. Update STORE_TRANSACTION (minus qty)
                        string updateStoreQry = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Qty WHERE GR_NO = @GrNo AND PART_NO = @PartNo";
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(updateStoreQry, conn))
                            {
                                cmd.Parameters.AddWithValue("@Qty", issueQty);
                                cmd.Parameters.AddWithValue("@GrNo", grNo);
                                cmd.Parameters.AddWithValue("@PartNo", itemno);
                                conn.Open();
                                cmd.ExecuteNonQuery();
                                conn.Close();
                            }
                        }

                        // 3. Update STOCK (minus qty)
                        string updateStockQry = "UPDATE STOCK SET QTY = QTY - @Qty WHERE PART_ID = @PartNo";
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(updateStockQry, conn))
                            {
                                cmd.Parameters.AddWithValue("@Qty", issueQty);
                                cmd.Parameters.AddWithValue("@PartNo", itemno);
                                conn.Open();
                                cmd.ExecuteNonQuery();
                                conn.Close();
                            }
                        }

                        // 4. If required qty completed, close MATERIAL_REQUEST

                            string closeReqQry = "UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @MATREQ_NO AND PART_NO = @PartNo";
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(closeReqQry, conn))
                                {
                                    cmd.Parameters.AddWithValue("@MATREQ_NO", mtno);
                                    cmd.Parameters.AddWithValue("@PartNo", itemno);
                                    conn.Open();
                                    cmd.ExecuteNonQuery();
                                    conn.Close();
                                }
                            }

                        if (!string.IsNullOrEmpty(itemno))
                        {
                            DateTime currentDate = DateTime.Today;

                            // Check if a record exists in STOCK_LEDGER for the current date
                            string checkLedgerQuery = @"
        SELECT COUNT(*)
        FROM STOCK_LEDGER
        WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                            bool recordExists = false;
                            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                            using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, con))
                            {
                                checkLedgerCmd.Parameters.AddWithValue("@PartNo", itemno);
                                checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                con.Open();
                                recordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                                con.Close();
                            }

                            if (recordExists)
                            {
                                // Update existing record for the current date
                                string updateLedgerQuery = @"
            UPDATE STOCK_LEDGER
            SET ISSUED_QTY = ISNULL(ISSUED_QTY, 0) + @IssuedQty,
                [TIMESTAMP] = @Now,
                USER_STAMP = @User
            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                                using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, con))
                                {
                                    updateLedgerCmd.Parameters.AddWithValue("@IssuedQty", issueQty);
                                    updateLedgerCmd.Parameters.AddWithValue("@PartNo", itemno);
                                    updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                    updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                    updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                    con.Open();
                                    updateLedgerCmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                            else
                            {
                                // Fetch previous day's SUM(CLOSING_QTY) and SUM(CLOSING_VALUE)
                                decimal openingStockQty = 0;
                                decimal openingStockValue = 0;
                                string previousDayQuery = @"
            SELECT ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
            FROM STOCK_LEDGER
            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @PreviousDay";
                                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                                using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, con))
                                {
                                    previousDayCmd.Parameters.AddWithValue("@PartNo", itemno);
                                    previousDayCmd.Parameters.AddWithValue("@PreviousDay", currentDate.AddDays(-1));
                                    con.Open();
                                    using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            openingStockQty = reader.GetDecimal(0);
                                            openingStockValue = reader.GetDecimal(1);
                                        }
                                    }
                                    con.Close();
                                }

                                // Insert new record for the current date
                                string insertLedgerQuery = @"
            INSERT INTO STOCK_LEDGER
            (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
             ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
            VALUES
            (@PartNo, @OpeningStockQty, @OpeningStockValue, 0, 0,
             @IssuedQty, 0, 0, @Now, @User)";
                                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                                using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, con))
                                {
                                    insertLedgerCmd.Parameters.AddWithValue("@PartNo", itemno);
                                    insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                    insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                    insertLedgerCmd.Parameters.AddWithValue("@IssuedQty", issueQty);
                                    insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                    insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                    con.Open();
                                    insertLedgerCmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }

                    }
                }
                DetailGrid();
                lbalert.Visible= true;
                lbalert.Text = "Data saved successfully!";
                txtScan.Focus();
                txtScan.Text = string.Empty;
                return;

            }
            catch (Exception ex)
            {
                lbalert.Text = "Error: " + ex.Message;
                lbalert.CssClass = "text-danger";
            }
        }

        protected void Issue_Command(object sender, CommandEventArgs e)
        {
           
            string[] args = e.CommandArgument.ToString().Split('|');
            string matReqNo = args[0];  // MATREQ_NO
            string partNo = args[1];    // PART_NO
            string partName = args[2];
            string issueDate = args[3];  // ISSUE_DATE
            string line = args[4];      // LINE
            Session["mtno"] = matReqNo;
            Session["partNo"] = partNo;
            Session["partName"] = partName;
            Session["issueDate"] = issueDate;
            Session["line"] = line;
            Response.Redirect("GENERALISSUE.aspx");

        }

    }
}