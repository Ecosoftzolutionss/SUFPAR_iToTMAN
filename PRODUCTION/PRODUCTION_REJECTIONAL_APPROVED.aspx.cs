using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class PRODUCTION_REJECTIONAL_APPROVED : System.Web.UI.Page
    {
        private string[] privileges;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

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
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);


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


        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges7(userId);
                if (privileges.Length < 108)
                {
                    return;
                }
                string permission1 = privileges[102]; // Assuming permission is at index 0
                TableCell actionCell = e.Row.Cells[5];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "View");
                if (editButton != null && editButton.Text != "0")
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT WORK_ORDER_NO, PART_NO, PART_NAME, QUANTITY_TO_PRODUCE FROM PRODUCTION_REJECT WHERE STATUS = 'Partial Approve'", con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            GridDetail.DataSource = dt;
                            GridDetail.DataBind();
                            GridDetail.Visible = true;
                        }
                        else
                        {
                            dt.Rows.Add(dt.NewRow());
                            GridDetail.DataSource = dt;
                            GridDetail.DataBind();
                            int columncount = GridDetail.Rows[0].Cells.Count;
                            GridDetail.Rows[0].Cells.Clear();
                            GridDetail.Rows[0].Cells.Add(new TableCell());
                            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                        }
                        GridDetail.UseAccessibleHeader = true;
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
        }

        protected void View_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName != "View") return;

            try
            {
                string[] args = e.CommandArgument.ToString().Split('|');
                if (args.Length < 2)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Invalid command arguments.');", true);
                    return;
                }

                string woNo = args[0];
                string partNo = args[1];
  
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    // Query to fetch common fields (Work Order No, Part No, Part Name, MatReq No)
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT DISTINCT WORK_ORDER_NO, PART_NO, PART_NAME, MTR_NO 
                  FROM PRODUCTION_REJECT 
                  WHERE WORK_ORDER_NO = @WO_NO 
                  AND PART_NO = @PART_NO", con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);

                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtwoid.Text = dr["WORK_ORDER_NO"]?.ToString() ?? string.Empty;
                                txtpartno.Text = dr["PART_NO"]?.ToString() ?? string.Empty;
                                txtpartname.Text = dr["PART_NAME"]?.ToString() ?? string.Empty;

                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No rejection details found.');", true);
                                return;
                            }
                        }
                    }

                    // Query to fetch all records for GridView (Subpart No, Quantities, Images, GR No)
                    using (SqlCommand cmdGrid = new SqlCommand(
                        @"SELECT SUBPART_NO, QUANTITY_TO_PRODUCE, PRODUCED_QUANTITY, AVAILABLE_QTY, 
                         REJECTED_QTY, PART_IMAGE,MTR_NO 
                  FROM PRODUCTION_REJECT 
                  WHERE STATUS = 'Partial Approve' AND WORK_ORDER_NO = @WO_NO 
                  AND PART_NO = @PART_NO", con))
                    {
                        cmdGrid.Parameters.AddWithValue("@WO_NO", woNo);
                        cmdGrid.Parameters.AddWithValue("@PART_NO", partNo);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmdGrid))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            if (dt.Rows.Count > 0)
                            {
                                gvRejectionDetails.DataSource = dt;
                                gvRejectionDetails.DataBind();
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No rejection details found for GridView.');", true);
                                return;
                            }
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal", "showModal();", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        private string GenerateNextMRNo(SqlConnection con)
        {
            string lastMRNo = null;
            // Ensure the connection is open
            if (con.State != System.Data.ConnectionState.Open)
            {
                con.Open();
            }

            // Get the latest MATREQ_NO from the database
            string query = "SELECT TOP 1 MATREQ_NO FROM [MATERIAL_REQUEST] ORDER BY MATREQ_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastMRNo = result != null ? result.ToString() : null;
            }

            // Generate the next Material Request number
            if (!string.IsNullOrEmpty(lastMRNo) && lastMRNo.StartsWith("MR"))
            {
                int lastNumber = int.Parse(lastMRNo.Substring(2));
                return "MR" + (lastNumber + 1).ToString("D10");
            }
            return "MR0000000001"; // Default for the first entry
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                // Get data from textboxes 
                string woNo = txtwoid.Text.Trim();
                string partNo = txtpartno.Text.Trim();
                string remarks = txtremarks.Text.Trim();
                string userStamp = lbusername.Text.Trim().ToUpper();

                // Validate textbox inputs 
                if (string.IsNullOrEmpty(woNo) || string.IsNullOrEmpty(partNo))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Work Order No and Part No are required.');", true);
                    return;
                }

                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Fetch BOM_NO from tbl_WorkOrder using the existing woNo (same work order)
                    string bomNo = "";
                    string itemNo = "";
                    string itemName = "";
                    string process = "";
                    string getWorkOrderQuery = @" 
                SELECT BOM_NO, Item_No, item_name, Process 
                FROM [tbl_WorkOrder] 
                WHERE WO_NO = @WO_NO";
                    using (SqlCommand cmd = new SqlCommand(getWorkOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                bomNo = dr["BOM_NO"] != DBNull.Value ? dr["BOM_NO"].ToString() : "";
                                itemNo = dr["Item_No"] != DBNull.Value ? dr["Item_No"].ToString() : "";
                                itemName = dr["item_name"] != DBNull.Value ? dr["item_name"].ToString() : "";
                                process = dr["Process"] != DBNull.Value ? dr["Process"].ToString() : "";
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(bomNo))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('BOM_NO not found for the work order.');", true);
                        return;
                    }
                    decimal totalRejectedQty = 0;
                    // Loop through each GridView row 
                    string newMRNo = GenerateNextMRNo(con);
                    foreach (GridViewRow row in gvRejectionDetails.Rows)
                    {
                        if (row.RowType != DataControlRowType.DataRow) continue;

   
                        string matReqNo = row.Cells[0].Text.Trim(); // MTR_NO 
                        string subPartNo = row.Cells[1].Text.Trim(); // SUBPART_NO 

                        if (string.IsNullOrEmpty(matReqNo) || string.IsNullOrEmpty(subPartNo))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid data in one of the rejection records.');", true);
                            continue; // Skip this row 
                        }

                        // 1. Update PRODUCTION_REJECT 
                        string updateProductionQuery = @" 
                    UPDATE PRODUCTION_REJECT 
                    SET STATUS = 'Approval', 
                        TIME_STMAP = @TIME_STAMP, 
                        USERSTAMP = @USERSTAMP, 
                        REMARKS = @REMARKS 
                    WHERE WORK_ORDER_NO = @WO_NO 
                    AND PART_NO = @PART_NO 
                    AND SUBPART_NO = @SUBPART_NO";
                        using (SqlCommand cmd = new SqlCommand(updateProductionQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@SUBPART_NO", subPartNo);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                            cmd.Parameters.AddWithValue("@REMARKS", remarks);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Update MATERIAL_ISSUE 
                        string updateMaterialQuery = @" 
                    UPDATE MATERIAL_ISSUE 
                    SET STATUS = 'Reject Approved', 
                        TIME_STAMP = @TIME_STAMP, 
                        USER_STAMP = @USERSTAMP, 
                        COMMENT = @REMARKS 
                    WHERE PART_NO = @PART_NO 
                    AND WO_NO = @WO_NO AND STATUS = 'Rejected Waiting For Approval'";
                        using (SqlCommand cmd = new SqlCommand(updateMaterialQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@PART_NO", subPartNo);
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                            cmd.Parameters.AddWithValue("@REMARKS", remarks);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Fetch rejected qty and subpart name 
                        decimal rejectedQty = 0;
                        decimal woQty = 0;
                        decimal proQty = 0;
                        string partName = "";
                        string selectQuery = @" 
                    SELECT REJECTED_QTY, SUBPART_NAME
                    FROM PRODUCTION_REJECT 
                    WHERE WORK_ORDER_NO = @WO_NO 
                    AND PART_NO = @PART_NO 
                    AND SUBPART_NO = @SUBPART_NO";
                        using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@SUBPART_NO", subPartNo);
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    rejectedQty = dr["REJECTED_QTY"] != DBNull.Value ? Convert.ToDecimal(dr["REJECTED_QTY"]) : 0;
                                    partName = dr["SUBPART_NAME"] != DBNull.Value ? dr["SUBPART_NAME"].ToString() : "";
                                }
                            }
                        }

                        string selectQuery1 = @"
    SELECT TOP 1 WORK_ORDER_QTY, PRODUCED_QTY
    FROM WORKORDER_DETAILS
    WHERE WO_NO = @WO_NO
      AND PART_NO = @PART_NO
    ORDER BY [TIMESTAMP] DESC";

                        using (SqlCommand cmd = new SqlCommand(selectQuery1, con))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    woQty = dr["WORK_ORDER_QTY"] != DBNull.Value ? Convert.ToDecimal(dr["WORK_ORDER_QTY"]) : 0;
                                    proQty = dr["PRODUCED_QTY"] != DBNull.Value ? Convert.ToDecimal(dr["PRODUCED_QTY"]) : 0;
                                }
                            }
                        }

                        // 4. Insert into MATERIAL_REQUEST only for rejected subpart with rejected qty
                        totalRejectedQty = woQty; // 👈 accumulate
                       
                        if (rejectedQty > 0)
                        {


                       
                            string insertQuery = @" 
                        INSERT INTO MATERIAL_REQUEST 
                        (MATREQ_NO, MATREQ_DATE, PART_NO, PART_NAME, REQ_OTY, PROCESS, STATUS, USER_STAMP, TIME_STAMP, ISSUE_DATE, LINE, WO_NO) 
                        VALUES 
                        (@MATREQ_NO, @MATREQ_DATE, @PART_NO, @PART_NAME, @REQ_QTY, @PROCESS, 'Open', @USER_STAMP, @TIME_STAMP, @ISSUE_DATE, @LINE, @WO_NO)";
                            using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@MATREQ_NO", newMRNo);
                                cmd.Parameters.AddWithValue("@MATREQ_DATE", DateTime.Now);
                                cmd.Parameters.AddWithValue("@PART_NO", subPartNo);
                                cmd.Parameters.AddWithValue("@PART_NAME", partName);
                                cmd.Parameters.AddWithValue("@REQ_QTY", rejectedQty);
                                cmd.Parameters.AddWithValue("@PROCESS", "Rejected Qty Request");
                                cmd.Parameters.AddWithValue("@USER_STAMP", userStamp);
                                cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                cmd.Parameters.AddWithValue("@ISSUE_DATE", DBNull.Value);
                                cmd.Parameters.AddWithValue("@LINE", DBNull.Value);
                                cmd.Parameters.AddWithValue("@WO_NO", woNo);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    } // end foreach 

                    string updateTblWorkOrderQuery = @"
    UPDATE tbl_WorkOrder
    SET STATUS = 'Pending',
        UserStamp = @USERSTAMP
    WHERE WO_NO = @WO_NO AND Item_No = @PART_NO ";

                    using (SqlCommand cmd = new SqlCommand(updateTblWorkOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        cmd.Parameters.AddWithValue("@USERSTAMP", userStamp);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No records updated in tbl_WorkOrder.');", true);
                            return;
                        }
                    }
                    // 4. Insert into tbl_WorkOrder using the same WO_NO and rejected quantity

                    //string insertWorkOrderQuery = @" 
                    //    INSERT INTO [tbl_WorkOrder] 
                    //    ([WO_NO], [BOM_NO], [Item_No], [item_name], [QuantitytoProduce], [UserStamp], [TimeStamp], [STATUS], [Process]) 
                    //    VALUES 
                    //    (@WO_NO, @BOM_NO, @Item_No, @item_name, @QuantitytoProduce, @UserStamp, GETDATE(), @STATUS, @Process)";
                    //    using (SqlCommand cmd = new SqlCommand(insertWorkOrderQuery, con))
                    //    {
                    //        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                    //        cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                    //        cmd.Parameters.AddWithValue("@Item_No", itemNo); // Use subPartNo as Item_No 
                    //        cmd.Parameters.AddWithValue("@item_name", itemName); // Use subPartName as item_name 
                    //        cmd.Parameters.AddWithValue("@QuantitytoProduce", totalRejectedQty); // Use rejectedQty 
                    //        cmd.Parameters.AddWithValue("@UserStamp", userStamp);
                    //        cmd.Parameters.AddWithValue("@STATUS", "Pending"); // Set status to Open 
                    //        cmd.Parameters.AddWithValue("@Process", "Rejected Qty Request"); // Override process 
                    //        cmd.ExecuteNonQuery();
                    //    }


                    //Update WORKORDER_DETAILS
                    string updateWorkOrderQuery = @" 
                UPDATE WORKORDER_DETAILS 
                SET STATUS = 'Reject Approved',
                    USERSTAMP = @USERSTAMP 
                WHERE PART_NO = @PART_NO 
                AND WO_NO = @WO_NO";
                    using (SqlCommand cmd = new SqlCommand(updateWorkOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        cmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No records updated in WORKORDER_DETAILS.');", true);
                            return;
                        }
                    }

                    

                } // end using SqlConnection 

                // Refresh grid and show success message 
                BindGrid();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Approved successfully.'); hideModal();", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
            }
        }


        protected void btnCancel_Click(object sender, EventArgs e)
{

}

    }
}