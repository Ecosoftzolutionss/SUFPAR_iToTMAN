using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class PRODUCTION_ENTRY_DAYWISE_REPORTS : System.Web.UI.Page
    {
        private string[] privileges;
        string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection conStr1 = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["username"].ToString();

            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);
                    SetVisibility(privileges);
                }

                BindDept();
            }
        }

        private void BindDept()
        {
            string query = "SELECT USER_DEPT FROM USER_MASTER";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlDept.DataSource = dr;
                    ddlDept.DataTextField = "USER_DEPT";   // what user sees
                    ddlDept.DataValueField = "USER_DEPT";  // value (same here)

                    ddlDept.DataBind();
                }
            }

            // Add default item at top
            ddlDept.Items.Insert(0, new ListItem("Select", ""));
        }

        private string GetFilterQuery()
        {
            string query = "SELECT * FROM PRODUCTION_ENTRY_DAYWISE WHERE 1=1";

            if (!string.IsNullOrEmpty(txtFromDate.Text))
            {
                query += $" AND ENTRY_DATE >= '{txtFromDate.Text}'";
            }
            if (!string.IsNullOrEmpty(txtToDate.Text))
            {
                query += $" AND ENTRY_DATE < DATEADD(DAY, 1, '{txtToDate.Text}')";
            }
            if (!string.IsNullOrEmpty(ddlDept.SelectedValue))
            {
                query += $" AND DEPARTMENT = '{ddlDept.SelectedValue}'";
            }

            return query;
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            Session["previousQuery"] = null;
            Response.Redirect("PRODUCTION_ENTRY_DAYWISE_REPORTS.aspx");
        }

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            string query = GetFilterQuery();
            Session["previousQuery"] = query;
            BindGrid(query);
        }

        private void BindGrid(string query)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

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
                            GridDetail.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                        }

                        GridDetail.UseAccessibleHeader = true;
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            string query = GetFilterQuery();

            Response.Clear();
            Response.Buffer = true;

            Response.AddHeader("content-disposition", "attachment;filename=ProductionDaywiseReport.xls");

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            GridDetail.AllowPaging = false;

            // Rebind Grid
            BindGrid(query);

            foreach (TableCell cell in GridDetail.HeaderRow.Cells)
            {
                cell.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B9BD5");
                cell.ForeColor = System.Drawing.Color.White;
                cell.Font.Bold = true;
            }

            GridDetail.RenderControl(hw);

            Response.Output.Write(sw.ToString());

            Response.Flush();
            Response.End();
        }

        public override void VerifyRenderingInServerForm(System.Web.UI.Control control)
        {
            // Required for GridView export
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

        private void SetVisibility(string[] arr)
        {
            if (arr.Length < 100) return;

            string addPermission = arr[188];
            System.Diagnostics.Debug.WriteLine("arr[188]: " + arr[188]);

            //Save_Draft.Visible = addPermission == "2";
        }
    }
}