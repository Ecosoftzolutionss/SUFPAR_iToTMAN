using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace IERP.PURCHASE
{
    public partial class BUDGETEDIT : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                budgetfin();
                lbalert.Text = "";
                lbusername.Text = Session["Username"]?.ToString() ?? "User"; // Set username from session
            }
        }
        private void budgetfin()
        {
            if (!IsPostBack)
            {
                try
                {
                    string query = "SELECT DISTINCT DEPARTMENT FROM BUDGET_DETAILS  ";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader();
                            ddldepart.DataSource = rdr;
                            ddldepart.DataTextField = "DEPARTMENT";
                            ddldepart.DataValueField = "DEPARTMENT";
                            ddldepart.DataBind();
                            rdr.Close();
                        }
                    }
                    ddldepart.Items.Insert(0, new ListItem("Select DEPARTMENT", ""));
                }
                catch (Exception ex)
                {

                }
            }
        }


        protected void updateDate_Click(object sender, EventArgs e)
        {

            try
            {

                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    bool hasValidData = false;
                    string poNo = ddldepart.Text.Trim();

                    if (string.IsNullOrEmpty(poNo))
                    {
                        lbalert.Visible = true;

                        lbalert.Text = "Please Department  before updating.";
                        ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                        return;
                    }
                    
                    decimal totalBalanceQty = 0;
                    decimal cgstPer = 0;
                    decimal sgstPer = 0;

                    foreach (GridViewRow row in GridDetail.Rows)
                    {
                        string fin = GridDetail.DataKeys[row.RowIndex]["FIN_YEAR"].ToString();
                        string depar = GridDetail.DataKeys[row.RowIndex]["DEPARTMENT"].ToString();
                        string divi = GridDetail.DataKeys[row.RowIndex]["DIVISION"].ToString();
                        string ratbudgete = GridDetail.DataKeys[row.RowIndex]["BUDGET"].ToString();
                        TextBox txtBalance = (TextBox)row.FindControl("txtBalance");

                        // Fetch PO_CGST_PER and PO_SGST_PER
                        //string fetchTaxQuery = "SELECT BUDGET FROM BUDGET_MASTER WHERE [FIN_YEAR] = @PO_NO AND [DEPARTMENT] = @PO_PART_NO AND PO_PART_NAME = @PO_PART_NAME";
                        //using (SqlCommand cmdFetch = new SqlCommand(fetchTaxQuery, con))
                        //{
                        //    cmdFetch.Parameters.AddWithValue("@PO_NO", poNumber);
                        //    cmdFetch.Parameters.AddWithValue("@PO_PART_NO", partNo);
                        //    cmdFetch.Parameters.AddWithValue("@PO_PART_NAME", partName);
                        //    using (SqlDataReader reader = cmdFetch.ExecuteReader())
                        //    {
                        //        if (reader.Read())
                        //        {
                        //            cgstPer = reader.IsDBNull(0) ? 0 : Convert.ToDecimal(reader[0]);
                        //            sgstPer = reader.IsDBNull(1) ? 0 : Convert.ToDecimal(reader[1]);
                        //        }
                        //    }
                        //}

                        decimal devbud = 0;
                        devbud = Convert.ToDecimal(ratbudgete) + Convert.ToDecimal(txtBalance.Text);


                        // Update PURCHASE_ORDERDETAILS with new balance quantity
                        string updateDetailQuery = "UPDATE BUDGET_MASTER SET BUDGET = '" + devbud + "',TIMESTAMP = @Timestamp,USERSTAMP = @USERSTAMP WHERE [FIN_YEAR] = '"+ fin + "' AND [DEPARTMENT] = '"+ depar + "' AND [DIVISION] = '"+ divi + "'";
                     
                        using (SqlCommand cmd = new SqlCommand(updateDetailQuery, con))
                        {                       
                            
                            cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                            cmd.ExecuteNonQuery();
                        }

                        lbalert.Visible = true;
                        lbalert.Text = "Amount updated successfully.";                       
                        
                    }
                    GridDetail.DataSource = null;
                    GridDetail.DataBind();
                    updateDate.Visible = false;


                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
            }







        }

        protected void ddldepart_SelectedIndexChanged(object sender, EventArgs e)
        {
            string budget = ddldepart.Text.Trim();
            if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
            {
                if (string.IsNullOrEmpty(budget))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please select Department.";
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                    return;
                }

                try
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "SELECT * from BUDGET_MASTER where DEPARTMENT = @bud";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@bud", budget);
                            using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                sda.Fill(dt);

                                if (dt.Rows.Count > 0)
                                {
                                    GridDetail.DataSource = dt;
                                    GridDetail.DataBind();
                                    lbalert.Text = "";
                                    updateDate.Visible = true;
                                    
                                }
                                else
                                {
                                    lbalert.Visible = true;

                                    lbalert.Text = "No data found ";
                                    GridDetail.DataSource = null;
                                    GridDetail.DataBind();
                                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lbalert.Visible = true;

                    lbalert.Text = "Error: " + ex.Message;
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Po Amendment!";
                return;
            }
        }

       
    }
}