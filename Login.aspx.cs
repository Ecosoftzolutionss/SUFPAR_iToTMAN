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
            if (!IsPostBack)
            {
                LoadPlantLogo();
                LoadPlantBackground(); // 👈 NEW
            }

            user.Focus();
        }


        private void LoadPlantLogo()
        {
            try
            {
                string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                using (SqlConnection con2 = new SqlConnection(conStr))
                {
                    string qry = "SELECT TOP 1 ATTR1 FROM PLANT_MASTER";

                    using (SqlCommand cmd = new SqlCommand(qry, con2))
                    {
                        con2.Open();
                        object result = cmd.ExecuteScalar();
                        con2.Close();

                        if (result != null && !string.IsNullOrWhiteSpace(result.ToString()))
                        {

                            string rawPath = result.ToString().Trim().Replace("\\", "/");

                            if (!rawPath.StartsWith("~/") && !rawPath.StartsWith("/"))
                            {
                                rawPath = "~/" + rawPath.TrimStart('/');
                            }

                    
                            string physicalPath = Server.MapPath(rawPath);

                            if (System.IO.File.Exists(physicalPath))
                            {
                                string encodedPath = rawPath.Replace(" ", "%20"); // 👈 NEW: space fix

                                imgCompanyLogo.ImageUrl = ResolveUrl(encodedPath);
                                imgCompanyLogo.Visible = true;
                                litNoLogo.Visible = false;
                            }
                            else
                            {
                      
                                imgCompanyLogo.Visible = false;
                                litNoLogo.Visible = true;
                            }
                        }
                        else
                        {
                           
                            imgCompanyLogo.Visible = false;
                            litNoLogo.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
           
                imgCompanyLogo.Visible = false;
                litNoLogo.Visible = true;
            }
        }

        private void LoadPlantBackground()
        {
            try
            {
                string folderVirtualPath = "~/UploadedLogos/";
                string folderPhysicalPath = Server.MapPath(folderVirtualPath);

                if (System.IO.Directory.Exists(folderPhysicalPath))
                {
                    string[] files = System.IO.Directory.GetFiles(folderPhysicalPath);

                    string match = files.FirstOrDefault(f =>
                        string.Equals(
                            System.IO.Path.GetFileName(f),
                            "sufpar_background.png",
                            StringComparison.Ordinal)); // Ordinal = case-sensitive

                    if (match != null)
                    {
                        ApplyBodyBackground(folderVirtualPath + "sufpar_background.png");
                    }
                   
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            
            }
        }

        private void ApplyBodyBackground(string virtualPath)
        {
            bodyTag.Style["background-image"] = "url('" + ResolveUrl(virtualPath) + "')";
            bodyTag.Style["background-size"] = "cover";
            bodyTag.Style["background-position"] = "center";
            bodyTag.Style["background-repeat"] = "no-repeat";
            bodyTag.Style["background-attachment"] = "fixed";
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

                        // 👈 NEW: WEBPRIVILEGE read chey (redirect mundu reader close cheyyali)
                        string webPrivilege = rdr["WEBPRIVILEGE"] == DBNull.Value
                            ? ""
                            : rdr["WEBPRIVILEGE"].ToString();

                        rdr.Close();
                        con.Close();

                    
                        string[] privileges = webPrivilege.Split(',');
                        bool hasDashboardView = privileges.Length > 192 && privileges[192].Trim() == "1";

                     
                        string targetPage = hasDashboardView
                            ? "MOT_DASHBOARD.aspx"
                            : "~/Master/Plant_Image_View.aspx";

                        // 👈 NEW: false + CompleteRequest → ThreadAbortException catch lo LogErrors ki podhu
                        Response.Redirect(targetPage, false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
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
            finally // 👈 NEW: exception vachina connection leak avvakunda
            {
                if (con.State == System.Data.ConnectionState.Open)
                    con.Close();
            }
        }
    }
}