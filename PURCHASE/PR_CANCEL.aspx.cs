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
    public partial class PR_CANCEL : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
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
            string prNo = txtprnumber.Text.Trim();
            if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
            {
                if (!string.IsNullOrEmpty(prNo))
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = @"
                SELECT * 
                FROM PR  
                WHERE PR_NO = @PRNO 
                  AND PR_STATUS = 'OPEN'
                  AND MONTH(PR_TIMESTAMP) = MONTH(GETDATE()) 
                  AND YEAR(PR_TIMESTAMP) = YEAR(GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@PRNO", prNo);

                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                Grid_View.DataSource = dt;
                                Grid_View.DataBind();
                                btnCancel.Visible = true;
                            }
                            else
                            {
                                Grid_View.DataSource = null;
                                Grid_View.DataBind();
                                btnCancel.Visible = false;
                                lbalert.Text = "NO RECORDS FOUND OR ALREADY CANCELLED, OR OUTSIDE CURRENT MONTH";
                                lbalert.Visible = true;
                            }
                        }
                    }
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "You don't have permission to cancel!";
                return;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Grid_View.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenModal", "showModal();", true);
                lbalert.Text = ""; // Clear alert if any
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "NO DATA TO CANCEL";
                return;
            }
        }

        protected void btnSaveRemarks_Click(object sender, EventArgs e)
        {

            string remarks = txtRemarks.Text.Trim();
            string prNo = txtprnumber.Text.Trim(); // Get PO NO from input
            string currentmonth = DateTime.Now.ToString("MMM").ToUpper(); // E.g., "JUL"

            decimal usedbudget = 0;

            if (!string.IsNullOrEmpty(prNo))
            {
                decimal prAssamt = 0; string part_type = ""; string divi = ""; string depart = "";
                string chk_qry = "SELECT top 1  PR_TOTAL_AMT,PR_TYPE,PR_DIVISION,PR_DEPARTMENT FROM PR WHERE PR_NO = @PRNo";

                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(chk_qry, sqlcon))
                    {
                        cmd.Parameters.AddWithValue("@PRNo", prNo);
                        sqlcon.Open();

                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.Read())
                        {
                            // Use alias or index to get the aggregated value
                            prAssamt = rdr["PR_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr["PR_TOTAL_AMT"]) : 0;
                            part_type = rdr["PR_TYPE"].ToString();
                            divi = rdr["PR_DIVISION"].ToString();
                            depart = rdr["PR_DEPARTMENT"].ToString();
                        }
                        sqlcon.Close();
                    }
                    if (part_type != "JOBWORK")
                    {

                        // revet the amt

                        //string currentmonth = DateTime.Now.ToString("MMM");

                        //decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                        //decimal usedbudget = Convert.ToDecimal(lbavlbudget.Text);




                        // Mapping to full column names in DB
                        Dictionary<string, string> monthMap = new Dictionary<string, string>
    {
        { "JAN", "JAN" },
        { "FEB", "FEB" },
        { "MAR", "MAR" },
        { "APR", "APRIL" },
        { "MAY", "MAY" },
        { "JUN", "JUNE" },
        { "JUL", "JULY" },
        { "AUG", "AUG" },
        { "SEP", "SEP" },
        { "OCT", "OCT" },
        { "NOV", "NOV" },
        { "DEC", "DEC" }
    };

                        if (monthMap.ContainsKey(currentmonth))
                        {
                            string monthPrefix = monthMap[currentmonth];
                            string planColumn = $"{monthPrefix}_PLAN";
                            string actualColumn = $"{monthPrefix}_ACTUAL";

                            string query = $@"
            SELECT {planColumn}, {actualColumn}
            FROM BUDGET_DETAILS
            WHERE DEPARTMENT = @Department AND DIVISION = @Division";

                            using (SqlConnection sqlcon1 = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(query, sqlcon1))
                                {
                                    cmd.Parameters.AddWithValue("@Department", depart);
                                    cmd.Parameters.AddWithValue("@Division", divi);

                                    sqlcon1.Open();
                                    SqlDataReader reader = cmd.ExecuteReader();

                                    if (reader.Read())
                                    {
                                        usedbudget = Convert.ToDecimal(reader[actualColumn].ToString());
                                        // Optionally use `usedbudget` here
                                    }
                                    sqlcon1.Close();
                                }
                            }
                        }

                        decimal actualbudget = usedbudget - prAssamt;

                        using (SqlConnection con1 = new SqlConnection(connectionString))
                        {
                            con.Open();

                            string totalbudget_qry = "";
                            if (currentmonth == "JAN")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET JAN_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }
                            else if (currentmonth == "FEB")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET FEB_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }
                            else if (currentmonth == "MAR")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAR_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }

                            else if (currentmonth == "APR")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET APRIL_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }
                            else if (currentmonth == "MAY")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }

                            else if (currentmonth == "JUN")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET JUNE_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }
                            else if (currentmonth == "JUL")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET JULY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }
                            else if (currentmonth == "AUG")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET AUG_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }

                            else if (currentmonth == "SEP")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET SEP_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }

                            else if (currentmonth == "OCT")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET OCT_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }

                            else if (currentmonth == "NOV")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET NOV_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }
                            else if (currentmonth == "DEC")
                            {
                                totalbudget_qry = "UPDATE BUDGET_DETAILS SET DEC_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                            }

                            if (!string.IsNullOrEmpty(totalbudget_qry))
                            {
                                using (SqlCommand cmd = new SqlCommand(totalbudget_qry, con))
                                {
                                    cmd.Parameters.AddWithValue("@ActualBudget", actualbudget);
                                    cmd.Parameters.AddWithValue("@Department", depart);
                                    cmd.Parameters.AddWithValue("@Division", divi);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            con.Close();

                            txtRemarks.Text = string.Empty;
                            txtprnumber.Text = string.Empty;                           
                            Grid_View.Visible = false;
                            lbalert.Visible = true;
                            lbalert.Text = "PR CANCELLED SUCCESSFULLY";
                        }
                    }
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE PR SET PR_STATUS = @Status, PR_REMARKS = @Remarks WHERE PR_NO = @ID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", prNo);
                        cmd.Parameters.AddWithValue("@Remarks", remarks);
                        cmd.Parameters.AddWithValue("@Status", "CANCEL");
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

            }
        }

        }
      
}