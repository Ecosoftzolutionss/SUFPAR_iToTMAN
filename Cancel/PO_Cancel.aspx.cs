using System;

namespace IERP.CancelPages
{
    public partial class PO_CancelPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            lbusername.Text = Convert.ToString(Session["disname"]);
        }
    }
}