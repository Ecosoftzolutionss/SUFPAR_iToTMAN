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
using Org.BouncyCastle.Tls;

namespace IERP.PURCHASE
{
    public partial class Cancel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lbalert.Visible = false;
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
        }


        protected void btnsearch_Click(object sender, EventArgs e)
        {
            string poNo = txtponumber.Text.Trim();
            if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
            {
                if (!string.IsNullOrEmpty(poNo))
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = @"
                SELECT 
                    d.PO_NO, 
                    d.PO_PART_NO, 
                    d.PO_RATE,
                    d.PO_PART_NAME, 
                    d.PO_RATE, 
                    d.PO_QTY, 
                    d.PO_BALQTY,
                    p.PO_EXPIRYDATE,
                    p.PO_STATUS
                FROM PURCHASE_ORDERDETAILS d
                INNER JOIN PURCHASE_ORDER p ON d.PO_NO = p.PO_NO
                WHERE d.PO_NO = @PONO  ";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@PONO", poNo);

                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                // Check for cancel status
                                string status = dt.Rows[0]["PO_STATUS"].ToString();
                                if (status.Equals("CANCEL", StringComparison.OrdinalIgnoreCase))
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Cannot display PO with PO_NO: {poNo} because it is already Cancelled.";
                                    Grid_View.DataSource = null;
                                    Grid_View.DataBind();
                                    expiredate.Text = string.Empty;
                                    btnCancel.Visible = false;
                                    return;
                                }

                                Grid_View.DataSource = dt;
                                Grid_View.DataBind();

                                if (dt.Rows[0]["PO_EXPIRYDATE"] != DBNull.Value)
                                {
                                    DateTime expiry = Convert.ToDateTime(dt.Rows[0]["PO_EXPIRYDATE"]);
                                    expiredate.Text = expiry.ToString("yyyy-MM-dd");
                                }
                                else
                                {
                                    expiredate.Text = string.Empty;
                                }

                                btnCancel.Visible = true;
                            }
                            else
                            {
                                Grid_View.DataSource = null;
                                Grid_View.DataBind();
                                expiredate.Text = string.Empty;
                                btnCancel.Visible = false;
                                lbalert.Text = "NO RECORDS FOUND";
                                lbalert.Visible = true;
                            }
                        }
                    }
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to cancel!";

                return;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if(Grid_View.Rows.Count < 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "NO DATA TO CANCEL";
                return;
            }

            bool allQtyMatch = true;

            foreach (GridViewRow row in Grid_View.Rows)
            {
                string qtyStr = row.Cells[4].Text;       // PO_QTY column index
                string balQtyStr = row.Cells[5].Text;    // PO_BALQTY column index

                if (decimal.TryParse(qtyStr, out decimal qty) && decimal.TryParse(balQtyStr, out decimal balQty))
                {
                    if (qty != balQty)
                    {
                        allQtyMatch = false;
                        break;
                    }
                }
            }

            if (allQtyMatch && Grid_View.Rows.Count > 0)
            {
                
                // Open the modal popup
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenModal", "showModal();", true);
                lbalert.Text = ""; // Clear alert if any
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "ALREADY DONE GR";
            }
        }

        protected void btnSaveRemarks_Click(object sender, EventArgs e)
        {
            string remarks = txtRemarks.Text.Trim();
            string poNo = txtponumber.Text.Trim(); // Get PO NO from input
            string prNo = "";


            if (!string.IsNullOrEmpty(poNo))
            {
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 1. Update PO_STATUS in PURCHASE_ORDERDETAILS
                    string updateDetailsQuery = @"UPDATE PURCHASE_ORDERDETAILS 
                                          SET PO_STATUS = 'CANCEL' 
                                          WHERE PO_NO = @PONO";

                    using (SqlCommand cmdDetails = new SqlCommand(updateDetailsQuery, con))
                    {
                        cmdDetails.Parameters.AddWithValue("@PONO", poNo);
                        cmdDetails.ExecuteNonQuery();
                    }

                    // 2. Update PO_STATUS and ATTR1 (remarks) in PURCHASE_ORDER
                    string updateOrderQuery = @"UPDATE PURCHASE_ORDER 
                                        SET PO_STATUS = 'CANCEL',
                                            ATTR1 = @REMARKS
                                        WHERE PO_NO = @PONO";

                    using (SqlCommand cmdOrder = new SqlCommand(updateOrderQuery, con))
                    {
                        cmdOrder.Parameters.AddWithValue("@PONO", poNo);
                        cmdOrder.Parameters.AddWithValue("@REMARKS", remarks);
                        cmdOrder.ExecuteNonQuery();
                    }

                    // 3. Get PR_NO from PURCHASE_ORDER
                    string getPRQuery = @"SELECT PR_NO FROM PURCHASE_ORDER WHERE PO_NO = @PONO";


                    using (SqlCommand cmdGetPR = new SqlCommand(getPRQuery, con))
                    {
                        cmdGetPR.Parameters.AddWithValue("@PONO", poNo);
                        object result = cmdGetPR.ExecuteScalar();
                        if (result != null)
                        {
                            prNo = result.ToString();
                        }
                    }

                    // 4. Update PR_STATUS in PR table if PR_NO exists
                    if (!string.IsNullOrEmpty(prNo))
                    {
                        string updatePRQuery = @"UPDATE PR 
                                         SET PR_STATUS = 'OPEN' 
                                         WHERE PR_NO = @PRNO";

                        using (SqlCommand cmdUpdatePR = new SqlCommand(updatePRQuery, con))
                        {
                            cmdUpdatePR.Parameters.AddWithValue("@PRNO", prNo);
                            cmdUpdatePR.ExecuteNonQuery();
                        }
                    }
                }
                string connectionString1 = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString1))
                {
                    con.Open();

                    foreach (GridViewRow row in Grid_View.Rows)
                    {
                        string partNo = row.Cells[1].Text.Trim();  // Part No
                        string qty = row.Cells[5].Text.Trim();     // Quantity
                       

                        string updatePRQuery = @"UPDATE PR 
                                 SET PR_BALQTY = @QTY
                                 WHERE PR_NO = @PRNO AND PR_PART_NO = @PARTNO";

                        using (SqlCommand cmdUpdatePR = new SqlCommand(updatePRQuery, con))
                        {
                            cmdUpdatePR.Parameters.AddWithValue("@PRNO", prNo);
                            cmdUpdatePR.Parameters.AddWithValue("@PARTNO", partNo);
                            cmdUpdatePR.Parameters.AddWithValue("@QTY", qty);

                            cmdUpdatePR.ExecuteNonQuery();
                        }
                    }
                }

                // Clear textbox and close modal
                txtRemarks.Text = string.Empty;
                txtponumber.Text = string.Empty;
                expiredate.Text = string.Empty;
                Grid_View.Visible = false;
                lbalert.Visible = true;
                lbalert.Text = "PO CANCELLED SUCCESSFULLY";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "HideModal", "hideModal();", true);

            }

            // Optional success message
           
        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string poNo = txtponumber.Text.Trim(); // Get PO NO from input
            string expireDateText = expiredate.Text.Trim(); // Get updated expiry date from textbox

            if (!string.IsNullOrEmpty(poNo) && !string.IsNullOrEmpty(expireDateText))
            {
                DateTime expireDate;
                bool isValidDate = DateTime.TryParse(expireDateText, out expireDate);

                if (isValidDate)
                {
                    // Compare with today's date
                    DateTime today = DateTime.Today;

                    if (expireDate < today)
                    {
                        // If expiry date is smaller than today's date, show a popup message
                        //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Expiry date cannot be smaller than today.');", true);
                        lbalert.Visible = true;
                        lbalert.Text = "Expiry date cannot be smaller than today";

                    }
                    else
                    {
                        // Proceed with the update if expiry date is valid and not smaller than today
                        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            string query = "UPDATE PURCHASE_ORDER SET PO_EXPIRYDATE = @ExpireDate WHERE PO_NO = @PONo";

                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@PONo", poNo);
                                cmd.Parameters.AddWithValue("@ExpireDate", expireDate);

                                con.Open();
                                int rowsAffected = cmd.ExecuteNonQuery();
                                con.Close();

                                if (rowsAffected > 0)
                                {
                                    // Show success message
                                    //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Expiry date updated successfully!');", true);
                                    lbalert.Visible = true;
                                    lbalert.Text = "Expiry date updated successfully!";

                                }
                                else
                                {
                                    // Show error message if update fails
                                    //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Update failed. Check PO number.');", true);
                                    lbalert.Visible = true;
                                    lbalert.Text = "Update failed. Check PO number";
                                }
                            }
                        }
                    }
                }
                else
                {
                    // If the entered date is not a valid date, show an error
                    //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Please enter a valid expiry date.');", true);
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter a valid expiry date";
                }
            }
            else
            {
                // If PO number or expiry date is empty, show an error
                //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('PO number or Expiry date cannot be empty.');", true);
                lbalert.Visible = true;
                lbalert.Text = "PO number or Expiry date cannot be empty";
            }
        }

    }
}