using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class PRODUCTION_LIST : System.Web.UI.Page
    {
        private string[] privileges;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                }
            }
            DetailGrid();
        }


        private string[] GetPrivileges7(string userId)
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


        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges7(userId);
                if (privileges.Length < 108)
                {
                    return;
                }
                string permission1 = privileges[86]; // Assuming permission is at index 0
                TableCell actionCell = e.Row.Cells[7];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Issue");
                if (editButton != null && editButton.Text != "0")
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }




        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(" SELECT * FROM tbl_WorkOrder WHERE STATUS = 'Closed' ORDER BY ID DESC; ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GridDetail.DataSource = ds;
                GridDetail.DataBind();
                GridDetail.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridDetail.DataSource = ds;
                GridDetail.DataBind();
                int columncount = GridDetail.Rows[0].Cells.Count;
                GridDetail.Rows[0].Cells.Clear();
                GridDetail.Rows[0].Cells.Add(new TableCell());
                GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                GridDetail.Rows[0].Cells[0].Text = "No Records Found";
            }
            GridDetail.UseAccessibleHeader = true;
            GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            return;
        }

        protected void Issued_Command(object sender, CommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split(',');
            if (args.Length == 3)
            {
                Session["wono"] = args[0]; // WO_NO
                Session["itemno"] = args[1]; // Item_No
                Session["qtytoproduce"] = args[2]; // QuantitytoProduce
            }
            Response.Redirect("PRODUCTION_PLAN.aspx");
        }
    }
}