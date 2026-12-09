using System;
using System.Configuration;
using System.Data.SqlClient;

namespace IERP.Master
{
    public partial class Plant_Image_View : System.Web.UI.Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            lbusername.Text = Convert.ToString(Session["username"]);

            if (!IsPostBack)
            {
                LoadImage();
            }
        }

        // Loads plant name + image of the latest (top) plant record automatically
        private void LoadImage()
        {
            string stored = "";
            string plantName = "";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 PLANT_NAME, IMAGE_BASE64 FROM PLANT_MASTER ORDER BY CREATED_ON DESC", con))
            {
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        if (!dr.IsDBNull(0)) plantName = dr.GetString(0).Trim();
                        if (!dr.IsDBNull(1)) stored = dr.GetString(1).Trim();
                    }
                }
            }

            lbPlantName.Text = plantName;

            if (string.IsNullOrEmpty(stored))
            {
                imgPlant.Visible = false;
                lbalert.Text = "No image uploaded.";
                return;
            }

            // Accept both "data:image/png;base64,...." and plain Base64
            if (!stored.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                string mime = stored.StartsWith("/9j/") ? "image/jpeg" : "image/png";
                stored = "data:" + mime + ";base64," + stored;
            }

            imgPlant.Src = stored;
            imgPlant.Visible = true;
        }
    }
}