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
            string userId = Session["id"]?.ToString();
            string[] privileges = string.IsNullOrEmpty(userId) ? Array.Empty<string>() : GetPrivileges(userId);

            // Dashboard View privilege = index 192 (User Master lo last menu: DASHBOARD)
            bool hasDashboard = privileges.Length > 192 && privileges[192].Trim() == "1";

            if (hasDashboard)
            {
                Response.Redirect("~/MOT_DASHBOARD.aspx");
            }
            else
            {
                Response.Redirect("~/Master/Plant_Image_View.aspx");
            }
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
                machine_list.Visible = true;
            }
            else
            {
                machine_list.Visible = false;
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
            //if (arr[60] == "1")
            //{
            //    report.Visible = true;
            //}
            //else
            //{
            //    report.Visible = false;
            //}
            //if (arr[64] == "1")
            //{
            //    Li13.Visible = true;
            //}
            //else
            //{
            //    Li13.Visible = false;
            //}
            if (arr[64] == "1")
            {
                Li4.Visible = true;
                Royal.Visible = true;
            }
            else
            {
                Li4.Visible = false;
                Royal.Visible = false;
            }

            if (arr[68] == "1")
            {
                Li5.Visible = true;
            }
            else
            {
                Li5.Visible = false;
            }
            if (arr[72] == "1")
            {
                Li7.Visible = true;
            }
            else
            {
                Li7.Visible = false;
            }
            if (arr[76] == "1")
            {
                Li10.Visible = true;
            }
            else
            {
                Li10.Visible = false;
            }
            if (arr[80] == "1")
            {
                Li12.Visible = true;
                Li18.Visible = true;
            }
            else
            {
                Li12.Visible = false;
                Li18.Visible = false;
            }
            if (arr[84] == "1")
            {
                dc7.Visible = true;
            }
            else
            {
                dc7.Visible = false;
            }

            if (arr[88] == "1")
            {
                Li16.Visible = true;
            }
            else
            {
                Li16.Visible = false;
            }
            if (arr[92] == "1")
            {
                Li17.Visible = true;
            }
            else
            {
                Li17.Visible = false;
            }
            if (arr[96] == "1")
            {
                Li8.Visible = true;
            }
            else
            {
                Li8.Visible = false;
            }
            if (arr[100] == "1")
            {
                Li9.Visible = true;
            }
            else
            {
                Li9.Visible = false;
            }
            if (arr[104] == "1")
            {
                Li14.Visible = true;
            }
            else
            {
                Li14.Visible = false;
            }
            //
            if (arr[108] == "1")
            {
                report1.Visible = true;
            }
            else
            {
                report1.Visible = false;
            }
            if (arr[112] == "1")
            {
                report2.Visible = true;
            }
            else
            {
                report2.Visible = false;
            }
            if (arr[116] == "1")
            {
                report3.Visible = true;
            }
            else
            {
                report3.Visible = false;
            }
            if (arr[120] == "1")
            {
                report41.Visible = true;
                report42.Visible = true;
                report43.Visible = true;
                Li15.Visible = true;
            }
            else
            {
                report41.Visible = false;
                report42.Visible = false;
                report43.Visible = false;
                Li15.Visible = false;
            }
            if (arr[124] == "1")
            {
                report5.Visible = true;
                Li29.Visible = true;
                Li32.Visible = true;
            }
            else
            {
                report5.Visible = false;
                Li29.Visible = false;
                Li32.Visible = false;
            }
            if (arr[128] == "1")
            {
                report6.Visible = true;
            }
            else
            {
                report6.Visible = false;
            }
            if (arr[132] == "1")
            {
                report7.Visible = true;
            }
            else
            {
                report7.Visible = false;
            }
            if (arr[136] == "1")
            {
                Li11.Visible = true;
            }
            else
            {
                Li11.Visible = false;
            }
            if (arr[140] == "1")
            {
                report8.Visible = true;
            }
            else
            {
                report8.Visible = false;
            }
            if (arr[144] == "1")
            {
                report9.Visible = true;
            }
            else
            {
                report9.Visible = false;
            }
            if (arr[148] == "1")
            {
                report10.Visible = true;
            }
            else
            {
                report10.Visible = false;
            }
            if (arr[152] == "1")
            {
                report11.Visible = true;
            }
            else
            {
                report11.Visible = false;
            }
            if (arr[156] == "1")
            {
                report12.Visible = true;
            }
            else
            {
                report12.Visible = false;
            }
            if (arr[160] == "1")
            {
                report13.Visible = true;
                Li20.Visible = true;
            }
            else
            {
                report13.Visible = false;
                Li20.Visible = false;
            }
            if (arr[164] == "1")
            {
                Li6.Visible = true;
                Li19.Visible = true;
            }
            else
            {
                Li6.Visible = false;
                Li19.Visible = false;
            }
            if (arr[168] == "1")
            {
                Li745.Visible = true;
            }
            else
            {
                Li745.Visible = false;
            }
            if (arr[172] == "1")
            {
                Li3436.Visible = true;
            }
            else
            {
                Li3436.Visible = false;
            }
            if (arr[176] == "1")
            {
                line.Visible = true;
            }
            else
            {
                line.Visible = false;
            }
            if (arr[180] == "1")
            {
                Li23.Visible = true;
            }
            else
            {
                Li23.Visible = false;
            }
            if (arr[184] == "1")
            {
                report14.Visible = true;
            }
            else
            {
                report14.Visible = false;
            }
            if (arr[188] == "1")
            {
                report15.Visible = true;
            }
            else
            {
                report15.Visible = false;
            }
        }

    }
}