using System;

namespace IERP
{
    public partial class WORKORDER_CANCEL : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null || Session["disname"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            lbusername.Text = Session["disname"].ToString();
        }
    }
}