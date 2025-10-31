using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace IERP
{
    public partial class SiteMaster : MasterPage
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ToString());

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            Session["UserName"] = Session["UserName"].ToString();
            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
        }
        protected void lnkDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MOT_DASHBOARD.aspx"); // root lo unte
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
            if (arr.Length < 65)
            {
                return;
            }
            if (arr[0] == "1")
            {
                user.Visible = true;
            }
            else
            {
                user.Visible = false;
            }
            if (arr[4] == "1")
            {
                part.Visible = true;
            }
            else
            {
                part.Visible = false;
            }
            if (arr[8] == "1")
            {
                comid.Visible = true;
            }
            else
            {
                comid.Visible = false;
            }
            if (arr[12] == "1")
            {
                Li1.Visible = true;
            }
            else
            {
                Li1.Visible = false;
            }
            if (arr[16] == "1")
            {
                department.Visible = true;
            }
            else
            {
                department.Visible = false;
            }
            if (arr[20] == "1")
            {
                machine.Visible = true;
            }
            else
            {
                machine.Visible = false;
            }
            if (arr[24] == "1")
            {
                storemaster.Visible = true; //STORE
            }
            else
            {
                storemaster.Visible = false; //STORE
            }
            if (arr[28] == "1")
            {
                transport.Visible = true;
            }
            else
            {
                transport.Visible = false;
            }
            if (arr[32] == "1")
            {
                price.Visible = true;
            }
            else
            {
                price.Visible = false;
            }
            if (arr[36] == "1")
            {
                tax.Visible = true;
            }
            else
            {
                tax.Visible = false;
            }
            if (arr[40] == "1")
            {
                purchaseorder.Visible = true;
            }
            else
            {
                purchaseorder.Visible = false;
            }
            if (arr[44] == "1")
            {
               Li27.Visible = true; //PO APPROVAL
            }
            else
            {
                Li27.Visible = false; //PO APPROVAL
            }
           
            if (arr[48] == "1")
            {
                manualguds.Visible = true;
            }
            else
            {
                manualguds.Visible = false;
            }
            if (arr[52] == "1")
            {
                Li3.Visible = true;
            }
            else
            {
                Li3.Visible = false;
            }
            if (arr[56] == "1")
            {
                Li2.Visible = true;
            }
            else
            {
                Li2.Visible = false;
            }
            if (arr[60] == "1")
            {
                report.Visible = true;
            }
            else
            {
                report.Visible = false;
            }
            if (arr[64] == "1")
            {
                Li13.Visible = true;
            }
            else
            {
                Li13.Visible = false;
            }
            if (arr[68] == "1")
            {
                Li4.Visible = true;
            }
            else
            {
                Li4.Visible = false;
            }
            if (arr[72] == "1")
            {
                Li5.Visible = true;
            }
            else
            {
                Li5.Visible = false;
            }

        }

    }
}