using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static iTextSharp.text.pdf.AcroFields;

namespace IERP.PURCHASE
{
    public partial class GRNUPDATE : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            lbalert.Visible = false;
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
        }

        protected void updateDate_Click(object sender, EventArgs e)
        {

            {
                string invDate = invdate.Text.Trim();
                string invNo = txtinvno.Text.Trim();
                string grNo = textgrno.Text.Trim();
                string grndate = txtgrndate.Text.Trim();


                if (string.IsNullOrEmpty(invDate) && string.IsNullOrEmpty(invNo) && string.IsNullOrEmpty(grndate))
                {
                    // One or both fields are empty
                    // You can show a message or handle the error
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please enter  Invoice Date or Invoice Number.');", true);
                    return;
                }
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                if (!string.IsNullOrEmpty(invDate) && !string.IsNullOrEmpty(invNo))
                {
                    DateTime parsedDate;
                    bool isValidDate = DateTime.TryParse(invdate.Text.Trim(), out parsedDate);
                    string invDateFormatted = "";

                    if (isValidDate)
                    {
                        invDateFormatted = parsedDate.ToString("dd/MM/yyyy"); // This is a string in your desired format
                    }
                    else
                    {
                        // Handle invalid date input
                        lbalert.Visible = true;
                        lbalert.Text = "Invalid invoice date format.";
                        return;
                    }

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE GOODS_RECEIPT SET INV_DC_DATE = @invDate,INV_DC_NO = @inv WHERE GR_NO = @GR_NO";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@invdate", invDateFormatted);
                            cmd.Parameters.AddWithValue("@inv", invNo);
                            cmd.Parameters.AddWithValue("@GR_NO", grNo);

                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            con.Close();

                            if (rowsAffected > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Invoice date or No updated successfully!";

                            }
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Check invoice date or no";
                            }
                        }
                    }

                }


                else if (!string.IsNullOrEmpty(invNo))
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE GOODS_RECEIPT SET INV_DC_NO = @inv WHERE GR_NO = @GR_NO";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@inv", invNo);
                            cmd.Parameters.AddWithValue("@GR_NO", grNo);


                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            con.Close();

                            if (rowsAffected > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Invoice No updated successfully!";

                            }
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Check invoice number";
                            }
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(invDate))
                {
                    DateTime parsedDate;
                    bool isValidDate = DateTime.TryParse(invdate.Text.Trim(), out parsedDate);
                    string invDateFormatted = "";

                    if (isValidDate)
                    {
                        invDateFormatted = parsedDate.ToString("dd/MM/yyyy"); // This is a string in your desired format
                    }
                    else
                    {
                        // Handle invalid date input
                        lbalert.Visible = true;
                        lbalert.Text = "Invalid invoice date format.";
                        return;
                    }


                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE GOODS_RECEIPT SET INV_DC_DATE = @invDate WHERE GR_NO =@GR_NO";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@invdate", invDateFormatted);
                            cmd.Parameters.AddWithValue("@GR_NO", grNo);

                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            con.Close();

                            if (rowsAffected > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Invoice Date updated successfully!";
                            }
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Check invoice date";
                            }
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(grndate))
                {
                    DateTime parsedDate;
                    bool isValidDate = DateTime.TryParse(txtgrndate.Text.Trim(), out parsedDate);
                    string invDateFormatted = "";

                    if (isValidDate)
                    {
                        invDateFormatted = parsedDate.ToString("yyyy-MM-dd hh:mm:ss:fff"); // This is a string in your desired format
                    }
                    else
                    {
                        // Handle invalid date input
                        lbalert.Visible = true;
                        lbalert.Text = "Invalid invoice date format.";
                        return;
                    }

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE GOODS_RECEIPT SET GR_DATE = @invDate,GE_DATE=@invDate,TIMESTAMP=@invDate WHERE GR_NO =@GR_NO";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@invdate", invDateFormatted);
                            cmd.Parameters.AddWithValue("@GR_NO", grNo);
                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            con.Close();
                        }
                       
                    }
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE GOODS_RECEIPT_DETAILS SET GR_DATE = @invDate,GE_DATE=@invDate,TIMESTAMP=@invDate WHERE GR_NO =@GR_NO";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@invdate", invDateFormatted);
                            cmd.Parameters.AddWithValue("@GR_NO", grNo);

                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            con.Close();

                            if (rowsAffected > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "GRN Date updated successfully!";
                            }
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Check invoice date";
                            }
                        }

                    }

                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "INCORRECT VAUE";
                }


            }
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            string grNo = textgrno.Text.Trim();
            if (!string.IsNullOrEmpty(grNo))
            {
                string part = "SELECT * FROM GOODS_RECEIPT WHERE GR_NO = '" + grNo + "' and (STATUS != 'CANCEL' OR STATUS IS NULL)  ";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(part, con))
                    {
                        con.Open();
                        SqlDataReader rdr1 = cmd.ExecuteReader();
                        if (rdr1.Read())
                        {
                            //stockqty = Convert.ToDecimal(rdr["QTY"]);
                            lblinv.Text = rdr1["INV_DC_NO"].ToString();
                            lblindate.Text = rdr1["INV_DC_DATE"].ToString();
                            lblgrndate.Text = rdr1["GR_DATE"].ToString();
                            rdr1.Close();
                        }
                    }
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "Please enter GRNO.";
                return;
            }
            }

        protected void clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("GRNUPDATE.aspx");
        }
    }
}