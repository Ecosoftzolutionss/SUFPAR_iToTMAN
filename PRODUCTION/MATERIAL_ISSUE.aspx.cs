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
using System.Windows.Controls.Primitives;
using System.Windows.Media.TextFormatting;
using System.Xml.Linq;
using static IERP.WORK_ORDER;

namespace IERP
{
    public partial class MATERIAL_ISSUE : System.Web.UI.Page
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
                txtScan.Text = string.Empty;
                txtScan.Focus();
                BindDepartment1();
            }
            DetailGrid();
          
            //lbalert.Visible = false;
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
            string permission = arr[53];
            if (permission == "2")
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges(userId);

                if (privileges == null)  // safer check
                {
                    return;
                }

                string permission = privileges[53];  // ← you use it twice anyway, so one variable is enough

                // Fix: index 4 = the "Option" column that contains the LinkButton
                TableCell actionCell = e.Row.Cells[4];

                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton issueButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Issue");

                if (issueButton != null)
                {
                    issueButton.Visible = permission == "2";
                }
            }
        }
        private void BindDepartment1()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
SELECT DISTINCT WO_Department AS DEPT_NAME
FROM tbl_WorkOrder
ORDER BY DEPT_NAME;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DropDownList1.DataSource = dt;
                    DropDownList1.DataBind();
                }
            }

            // Default option
            DropDownList1.Items.Insert(0,
                new ListItem("-- Select --", ""));
        }
        protected void ddlWODepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dept = DropDownList1.SelectedValue;

            DetailGrid(dept);   // dept empty ayithe → all data
        }

        private void DetailGrid(string dept = "")
        {
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            string query = @"
        SELECT DISTINCT *
        FROM tbl_WorkOrder
        WHERE STATUS = 'Pending'";

            // department select ayithe matrame filter apply avvali
            if (!string.IsNullOrEmpty(dept))
            {
                query += " AND WO_Department = @WO_Department";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(dept))
                    {
                        cmd.Parameters.AddWithValue("@WO_Department", dept);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        con.Open();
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
                    }
                }
            }

            GridDetail.UseAccessibleHeader = true;
            if (GridDetail.Rows.Count > 0)
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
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
                lbalert.Visible = true;
                lbalert.Text = "Invalid QR code format!";
                txtScan.Text = "";
                txtScan.Focus();
                return;
            }

            string matReqNo = parts[0]; // Material Request ID
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // Query MATERIAL_REQUEST table
                string query = @"
            SELECT WO_NO, PART_NO, PART_NAME, MATREQ_DATE, REQ_OTY, LINE, ISSUE_DATE
            FROM MATERIAL_REQUEST 
            WHERE MATREQ_NO = @MatReqNo AND STATUS = 'Open' AND WO_NO IS NOT NULL";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MatReqNo", matReqNo);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string woNo = reader["WO_NO"].ToString();
                    reader.Close();

                    // Now get Item_No and item_name from tbl_WorkOrder
                    string workOrderQuery = @"
                SELECT Item_No, item_name 
                FROM tbl_WorkOrder 
                WHERE WO_NO = @WoNo";
                    SqlCommand workOrderCmd = new SqlCommand(workOrderQuery, con);
                    workOrderCmd.Parameters.AddWithValue("@WoNo", woNo);

                    SqlDataReader workOrderReader = workOrderCmd.ExecuteReader();
                    if (workOrderReader.Read())
                    {
                        string itemNo = workOrderReader["Item_No"].ToString();
                        string itemName = workOrderReader["item_name"].ToString();

                        // Store into session
                        Session["matReqNo"] = matReqNo;
                        Session["woNo"] = woNo;
                        Session["itemNo"] = itemNo;
                        Session["itemName"] = itemName;
                        workOrderReader.Close();
                        con.Close();

                        // redirect to WORK_ISSUE page
                        Response.Redirect("WORK_ISSUE.aspx");
                    }
                    else
                    {
                        workOrderReader.Close();
                        lbalert.Visible = true;
                        lbalert.Text = "WorkOrder details not found!";
                        txtScan.Text = "";
                        txtScan.Focus();
                    }
                }
                else
                {
                    reader.Close();
                    lbalert.Visible = true;
                    lbalert.Text = "No open material request found for this Material Request ID!";
                    txtScan.Text = "";
                    txtScan.Focus();
                }
                con.Close();
            }
            txtScan.Text = ""; // Clear scan input after processing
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
        //        //string issueDate = txtissuedate.Text.Trim();
        //        //string line = txtline.Text.Trim();

        //        decimal requestedQty = 0;
        //        string msNo = GenerateNextMSNo();
        //        decimal.TryParse(txtreqty.Text.Trim(), out requestedQty);

        //        bool hasValidEntry = false;  // <-- flag to check at least one entry
        //        foreach (GridViewRow gvrow1 in gvStock.Rows)
        //        {
        //            TextBox txtQty1 = (TextBox)gvrow1.FindControl("txtqty");

        //            if (txtQty1 != null && !string.IsNullOrWhiteSpace(txtQty1.Text))
        //            {
        //                hasValidEntry = true; // found at least one
        //                decimal issueQty1 = 0;
        //                if (!decimal.TryParse(txtQty1.Text.Trim(), out issueQty1))
        //                {
        //                    lbalert.Visible = true;
        //                    lbalert.Text = "Invalid quantity entered in row " + (gvrow1.RowIndex + 1) + ". Please enter a numeric value.";
        //                    txtScan.Text = string.Empty;
        //                    txtScan.Focus();
        //                    return;
        //                }

        //                if (issueQty1 > requestedQty)
        //                {
        //                    lbalert.Visible = true;
        //                    lbalert.Text = $"Error: Total issued quantity ({issueQty1}) exceeds requested quantity ({requestedQty})!";
        //                    txtScan.Text = string.Empty;
        //                    txtScan.Focus();
        //                    return;
        //                }
        //            }
        //        }

        //        if (!hasValidEntry)  // 🚨 No quantity entered in any row
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = "Please enter at least one issue quantity before saving.";
        //            txtScan.Text = string.Empty;
        //            txtScan.Focus();
        //            return;
        //        }


        //        // Validate total issued quantity against requested quantity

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
        //        (MATREQ_NO,PART_NO,PART_NAME,ISSUED_QTY,STATUS,USER_STAMP,TIME_STAMP,BATCH_NO,MS_NO,GR_NO,COMMENT) 
        //        VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @Userstamp, @Timestamp,@BATCH_NO,@MS_NO,@GR_NO,@COMMENT)";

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
        //                        cmd.Parameters.AddWithValue("@MS_NO", msNo);
        //                        cmd.Parameters.AddWithValue("@GR_NO", grNo);
        //                        cmd.Parameters.AddWithValue("@COMMENT", comment);
        //                        conn.Open();
        //                        cmd.ExecuteNonQuery();
        //                        conn.Close();
        //                    }
        //                }

        //                // 2. Update STORE_TRANSACTION (minus qty)
        //                string updateStoreQry = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Qty,UserStamp = @UserStamp,TimeStamp = @TimeStamp WHERE GR_NO = @GrNo AND PART_NO = @PartNo";
        //                using (SqlConnection conn = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(updateStoreQry, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@Qty", issueQty);
        //                        cmd.Parameters.AddWithValue("@GrNo", grNo);
        //                        cmd.Parameters.AddWithValue("@PartNo", itemno);
        //                        cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
        //                        cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
        //                        conn.Open();
        //                        cmd.ExecuteNonQuery();
        //                        conn.Close();
        //                    }
        //                }

        //                // 3. Update STOCK (minus qty)
        //                string updateStockQry = "UPDATE STOCK SET QTY = QTY - @Qty,F_USER_STAMP = @F_USER_STAMP,F_TIME_STAMP = @F_TIME_STAMP WHERE PART_ID = @PartNo";
        //                using (SqlConnection conn = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(updateStockQry, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@Qty", issueQty);
        //                        cmd.Parameters.AddWithValue("@PartNo", itemno);
        //                        cmd.Parameters.AddWithValue("@F_USER_STAMP", lbusername.Text);
        //                        cmd.Parameters.AddWithValue("@F_TIME_STAMP", DateTime.Now);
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
        //                string updqry2 = "UPDATE tbl_WorkOrder SET STATUS = 'Closed' WHERE WO_NO = @woid";
        //                using (SqlConnection _con2 = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
        //                    {
        //                        _cmd2.Parameters.AddWithValue("@woid", woid);
        //                        _con2.Open();
        //                        _cmd2.ExecuteNonQuery();
        //                        _con2.Close();
        //                    }
        //                }

        //            }
        //        }
        //        DetailGrid();
        //        lbalert.Visible = true;
        //        lbalert.Text = "Data saved successfully!";
        //        txtScan.Text = string.Empty;
        //        txtScan.Focus();
        //        return;
        //    }
        //    catch (Exception ex)
        //    {
        //        lbalert.Visible = true;
        //        lbalert.Text = "Error: " + ex.Message;
        //        return;
        //    }
        //}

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

                decimal requestedQty = 0;
                string msNo = GenerateNextMSNo();
                decimal.TryParse(txtreqty.Text.Trim(), out requestedQty);

                bool hasValidEntry = false;
                foreach (GridViewRow gvrow1 in gvStock.Rows)
                {
                    TextBox txtQty1 = (TextBox)gvrow1.FindControl("txtqty");
                    if (txtQty1 != null && !string.IsNullOrWhiteSpace(txtQty1.Text))
                    {
                        hasValidEntry = true;
                        decimal issueQty1 = 0;
                        if (!decimal.TryParse(txtQty1.Text.Trim(), out issueQty1))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Invalid quantity in row " + (gvrow1.RowIndex + 1);
                            return;
                        }
                        if (issueQty1 > requestedQty)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Issued quantity ({issueQty1}) exceeds requested ({requestedQty})!";
                            return;
                        }
                    }
                }

                if (!hasValidEntry)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter at least one issue quantity.";
                    return;
                }

                // ✅ TRANSACTION START - EK CONNECTION, EK TRANSACTION
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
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
                                string batchNo = txtBatch.Text;
                                string grNo = txtGrNo.Text;
                                string comment = txtComment.Text;

                                // 1. INSERT into MATERIAL_ISSUE
                                string insertQry = @"INSERT INTO MATERIAL_ISSUE 
                        (MATREQ_NO,PART_NO,PART_NAME,ISSUED_QTY,STATUS,USER_STAMP,TIME_STAMP,BATCH_NO,MS_NO,GR_NO,COMMENT) 
                        VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @STATUS, @Userstamp, @Timestamp,@BATCH_NO,@MS_NO,@GR_NO,@COMMENT)";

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
                                    cmd.Parameters.AddWithValue("@MS_NO", msNo);
                                    cmd.Parameters.AddWithValue("@GR_NO", grNo);
                                    cmd.Parameters.AddWithValue("@COMMENT", comment);
                                    cmd.ExecuteNonQuery();
                                }

                                // 2. UPDATE STORE_TRANSACTION (minus qty)
                                string updateStoreQry = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Qty,UserStamp = @UserStamp,TimeStamp = @TimeStamp WHERE GR_NO = @GrNo AND PART_NO = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(updateStoreQry, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@Qty", issueQty);
                                    cmd.Parameters.AddWithValue("@GrNo", grNo);
                                    cmd.Parameters.AddWithValue("@PartNo", itemno);
                                    cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text);
                                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }

                                // 3. UPDATE STOCK (minus qty)
                                string updateStockQry = "UPDATE STOCK SET QTY = QTY - @Qty,F_USER_STAMP = @F_USER_STAMP,F_TIME_STAMP = @F_TIME_STAMP WHERE PART_ID = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(updateStockQry, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@Qty", issueQty);
                                    cmd.Parameters.AddWithValue("@PartNo", itemno);
                                    cmd.Parameters.AddWithValue("@F_USER_STAMP", lbusername.Text);
                                    cmd.Parameters.AddWithValue("@F_TIME_STAMP", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }

                                // 4. UPDATE MATERIAL_REQUEST
                                string closeReqQry = "UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @MATREQ_NO AND PART_NO = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(closeReqQry, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@MATREQ_NO", mtno);
                                    cmd.Parameters.AddWithValue("@PartNo", itemno);
                                    cmd.ExecuteNonQuery();
                                }

                                // 5. UPDATE tbl_WorkOrder
                                string updqry2 = "UPDATE tbl_WorkOrder SET STATUS = 'Closed' WHERE WO_NO = @woid";
                                using (SqlCommand cmd = new SqlCommand(updqry2, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@woid", woid);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // ✅ SABB SUCCESS - COMMIT TRANSACTION
                        transaction.Commit();
                        DetailGrid();
                        lbalert.Visible = true;
                        lbalert.Text = "Data saved successfully!";
                        txtScan.Text = string.Empty;
                        txtScan.Focus();
                    }
                    catch (Exception ex)
                    {
                        // ❌ ERROR - ROLLBACK TRANSACTION (sabb undo ho jayega)
                        transaction.Rollback();
                        lbalert.Visible = true;
                        lbalert.Text = "Error: " + ex.Message + " - All changes have been rolled back.";
                        Utilities.LogErrors(ex);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
                Utilities.LogErrors(ex);
            }
        }
        protected void Issue_Command(object sender, CommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split('|');
            string woNo = args[0]; // WO_NO
            string itemNo = args[1]; // Item_No

            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Query MATERIAL_REQUEST table to get MATREQ_NO and other details
                string query = @"
            SELECT MATREQ_NO, PART_NO, PART_NAME, MATREQ_DATE, REQ_OTY, LINE, ISSUE_DATE
            FROM MATERIAL_REQUEST
            WHERE WO_NO = @WoNo AND STATUS = 'Open' AND WO_NO IS NOT NULL";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@WoNo", woNo);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string matReqNo = reader["MATREQ_NO"].ToString();
                    reader.Close();

                    // Query tbl_WorkOrder to get item_name
                    string workOrderQuery = @"
                SELECT item_name
                FROM tbl_WorkOrder
                WHERE WO_NO = @WoNo AND Item_No = @ItemNo";
                    SqlCommand workOrderCmd = new SqlCommand(workOrderQuery, con);
                    workOrderCmd.Parameters.AddWithValue("@WoNo", woNo);
                    workOrderCmd.Parameters.AddWithValue("@ItemNo", itemNo);
                    SqlDataReader workOrderReader = workOrderCmd.ExecuteReader();

                    if (workOrderReader.Read())
                    {
                        string itemName = workOrderReader["item_name"].ToString();
                        workOrderReader.Close();

                        // Store data in session
                        Session["matReqNo"] = matReqNo;
                        Session["woNo"] = woNo;
                        Session["itemNo"] = itemNo;
                        Session["itemName"] = itemName;

                        // Optional: Fetch subparts for the Item_No (assuming a table like tbl_SubParts exists)
                        


         
                        con.Close();

                        // Redirect to WORK_ISSUE.aspx
                        Response.Redirect("WORK_ISSUE.aspx");
                    }
                    else
                    {
                        workOrderReader.Close();
                        con.Close();
                        // Display error message
                        lbalert.Visible = true;
                        lbalert.Text = "WorkOrder details not found for this Item!";
                        return;
                    }
                }
                else
                {
                    reader.Close();
                    con.Close();
                    // Display error message
                    lbalert.Visible = true;
                    lbalert.Text = "No open material request found for this Work Order!";
                    return;
                }
            }
        }

    }
}