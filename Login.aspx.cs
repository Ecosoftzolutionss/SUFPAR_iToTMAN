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
using System.Net;
using System.Net.Sockets;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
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
       


        public string GetSystemNoByUsername(string username)
        {
            string systemNo = "";

            try
            {
                // ✅ Connection String (Web.config nundi)
                string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string qry = "SELECT SYSTEM_NO FROM USER_MASTER WHERE USER_NAME = @username";

                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        con.Open();

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            systemNo = result.ToString();
                        }

                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

            return systemNo;
        }

        protected void but_Click(object sender, EventArgs e)
        {
            try
            {
                Label1.Visible = false;
                string username = user.Text.Trim();
                string password = pass.Text.Trim();

                string deviceId = hdnDeviceId.Value; // ✅ Frontend device id
                string systemNo = GetSystemNoByUsername(username); // ✅ DB system no

                // 🔥 STEP 1: SYSTEM CHECK
                bool isValidSystem = false;

                // SYSTEM_NO split (comma separated)
                string[] systemList = systemNo.Split(',');

                foreach (string sys in systemList)
                {
                    if (sys.Trim() == deviceId)
                    {
                        isValidSystem = true;
                        break;
                    }
                }

                // ❌ If no match
                if (!isValidSystem)
                {
                    Label1.Visible = true;
                    Label1.Text = "ACCESS DENIED - INVALID SYSTEM";
                    return;
                }

                // 🔥 STEP 2: LOGIN CHECK
                con.Open();
                string qry = "SELECT * FROM USER_MASTER WHERE USER_NAME=@username AND PASSWORD=@password";

                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    SqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.Read())
                    {
                        Session["id"] = rdr["USER_ID"].ToString();
                        Session["username"] = rdr["USER_NAME"].ToString();
                        Session["disname"] = rdr["USER_NAME"].ToString();
                        Session["department"] = rdr["USER_DEPT"].ToString();
                        Session["division"] = rdr["USER_DIV"].ToString();
                        Session["system_no"] = rdr["SYSTEM_NO"].ToString();

                        Response.Redirect("MOT_DASHBOARD.aspx");
                    }
                    else
                    {
                        Label1.Visible = true;
                        Label1.Text = "Wrong Credentials";
                    }

                    rdr.Close();
                }

                con.Close();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
    }
}
   