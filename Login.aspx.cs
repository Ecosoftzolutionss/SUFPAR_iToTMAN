using IERP;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HSMI_E2MS
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string updateQuery = @"UPDATE STOCK
SET 
    QTY = CASE 
            WHEN TRY_CAST(QTY AS FLOAT) < 0 THEN 0 
            ELSE TRY_CAST(QTY AS INT) 
          END,
    QTY_KG = CASE 
               WHEN TRY_CAST(QTY_KG AS FLOAT) < 0 THEN 0 
               ELSE TRY_CAST(QTY_KG AS INT)
             END
WHERE TRY_CAST(QTY AS FLOAT) < 0 OR TRY_CAST(QTY_KG AS FLOAT) < 0;";

                using (SqlCommand cmd1 = new SqlCommand(updateQuery, con))
                {               
                    con.Open();
                    cmd1.ExecuteNonQuery();
                    con.Close();
                }
            }

            using (SqlConnection con1 = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string updateQuery1 = @"UPDATE STORE_TRANSACTION
SET 
    QTY = CASE 
            WHEN TRY_CAST(QTY AS FLOAT) < 0 THEN 0 
            ELSE TRY_CAST(QTY AS INT) 
          END,
    QTYKGS = CASE 
               WHEN TRY_CAST(QTYKGS AS FLOAT) < 0 THEN 0 
               ELSE TRY_CAST(QTYKGS AS INT)
             END,STATUS='CLOSE'
WHERE TRY_CAST(QTY AS FLOAT) < 0 OR TRY_CAST(QTYKGS AS FLOAT) < 0;";

                using (SqlCommand cmd2 = new SqlCommand(updateQuery1, con1))
                {
                    con1.Open();
                    cmd2.ExecuteNonQuery();
                    con1.Close();
                }
            }

            user.Focus();
        }
        protected void but_Click(object sender, EventArgs e)
        {
            try
            {
                Label1.Visible = false;
                string username = user.Text.Trim();
                string password = pass.Text.Trim();

                if (username == "ADMIN" && password == "admin@123")
                {
                    Session["id"] = "1";
                    Session["disname"] = "Admin";
                    //    con.Open();
                    //    string qry = "SELECT * FROM [ADMIN] WHERE   [USERNAME] = '" + username.Trim() + "' and [PASSWORD] = '" + password.Trim() + "' ";
                    //    SqlDataReader rdr = Utilities.executeQuery(qry);
                    //    if (rdr.Read())
                    //    {
                    //        Session["id"] = rdr["ID"].ToString();
                    //        Session["username"] = rdr["USERNAME"].ToString();
                    //        Session["dpass"] = rdr["PASSWORD"].ToString();
                    //        Session["disname"] = rdr["DISPLAYNAME"].ToString();
                    //        Session["plant"] = rdr["PLANT"].ToString();
                    //        Label1.Text = rdr["ID"].ToString();
                    //        Response.Redirect("Dashboard.aspx");
                    //    }
                    //    else
                    //    {
                    //        Label1.Visible = true;
                    //        Label1.Text = "Wrong Credentials";

                    //        pass.Focus();
                    //        pass.Text = "";
                    //        user.Text = "";
                    //    }
                    //    con.Close();
                    Response.Redirect("MOT_DASHBOARD.aspx");
                }
                else
                {
                    con.Open();
                    string qry = "SELECT * FROM USER_MASTER WHERE  [USER_NAME] = '" + username.Trim() + "' and [PASSWORD] = '" + password.Trim() + "' ";
                    SqlDataReader rdr = Utilities.executeQuery(qry);
                    if (rdr.Read())
                    {
                        Session["id"] = rdr["USER_ID"].ToString();
                        Session["username"] = rdr["USER_NAME"].ToString();                     
                        Session["disname"] = rdr["USER_NAME"].ToString();
                        Session["dpass"] = rdr["PASSWORD"].ToString();
                        Session["department"] = rdr["USER_DEPT"].ToString();
                        Session["division"] = rdr["USER_DIV"].ToString();
                        //Label1.Text = rdr["USER_ID"].ToString();

                        if (password.Trim() == Session["dpass"].ToString())
                        {
                            Response.Redirect("MOT_DASHBOARD.aspx");
                        }
                        else
                        {
                            Label1.Visible = true;
                            Label1.Text = "Wrong Credentials";
                            pass.Focus();
                            pass.Text = "";
                            user.Text = "";
                            return;
                        }
                    }
                    else
                    {
                        Label1.Visible = true;
                        Label1.Text = "Wrong Credentials";

                        pass.Focus();
                        pass.Text = "";
                        user.Text = "";
                    }
                    rdr.Close();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
    }
}
   