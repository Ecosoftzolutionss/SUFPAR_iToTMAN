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

namespace IERP.Maintenance
{
    public partial class DAILY_MAINTENANCE_REPORT : System.Web.UI.Page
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

                BindLineName();
                BindMacNameNo();
                BindMechanicName();
            }
        }

        private void BindLineName()
        {
            string query = "SELECT LINE_NAME FROM LINE_MASTER";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlLine.DataSource = dr;
                    ddlLine.DataTextField = "LINE_NAME";   // what user sees
                    ddlLine.DataValueField = "LINE_NAME";  // value (same here)

                    ddlLine.DataBind();
                    //ddlLineName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Supplier", ""));
                }
            }

            // Add default item at top
            ddlLine.Items.Insert(0, new ListItem("Select", ""));
        }

        private void BindMacNameNo()
        {
            string query = "SELECT CONCAT(MACHINE_NAME, ' | ', MACHINE_NO) AS MachineInfo FROM MACHINE_MASTER;";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlMachine.DataSource = dr;
                    ddlMachine.DataTextField = "MachineInfo";   // what user sees
                    ddlMachine.DataValueField = "MachineInfo";  // value (same here)

                    ddlMachine.DataBind();
                }
            }

            // Add default item at top
            ddlMachine.Items.Insert(0, new ListItem("Select", ""));
        }

        private void BindMechanicName()
        {
            string query = "SELECT DISTINCT MECHANIC_NAME FROM DAILY_MAINTENANCE_RECORD";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlMachanic.DataSource = dr;
                    ddlMachanic.DataTextField = "MECHANIC_NAME";   // what user sees
                    ddlMachanic.DataValueField = "MECHANIC_NAME";  // value (same here)

                    ddlMachanic.DataBind();
                }
            }

            // Add default item at top
            ddlMachanic.Items.Insert(0, new ListItem("Select", ""));
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;

            Response.AddHeader("content-disposition", "attachment;filename=MaintenanceReport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            // Disable paging
            GridDetail.AllowPaging = false;

            // 🔥 Rebind grid with SAME FILTER LOGIC
            DataTable dt = GetData();   // <-- IMPORTANT (reuse your query logic)

            GridDetail.DataSource = dt;
            GridDetail.DataBind();

            // Header styling
            if (GridDetail.HeaderRow != null)
            {
                foreach (TableCell cell in GridDetail.HeaderRow.Cells)
                {
                    cell.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B9BD5");
                    cell.ForeColor = System.Drawing.Color.White;
                    cell.Font.Bold = true;
                }
            }

            // Render grid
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

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            DataTable dt = GetData();

            if (dt.Rows.Count > 0)
            {
                GridDetail.DataSource = dt;
                GridDetail.DataBind();
                GridDetail.Visible = true;
            }
            else
            {
                dt.Rows.Add(dt.NewRow());
                GridDetail.DataSource = dt;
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

        private DataTable GetData()
        {
            string query = "SELECT * FROM DAILY_MAINTENANCE_RECORD WHERE 1=1";

            if (txtFromDate.Text != "")
            {
                query += " AND TIME_STAMP >= '" + txtFromDate.Text + "'";
            }

            if (txtToDate.Text != "")
            {
                query += " AND TIME_STAMP <= DATEADD(DAY, 1, '" + txtToDate.Text + "')";
            }

            if (ddlMachine.SelectedValue != "")
            {
                string[] macData = ddlMachine.SelectedValue.Split('|');
                string macName = macData[0].Trim();
                string macNumber = macData[1].Trim();
                query += $" AND MACHINE_NAME = '{macName}' AND MACHINE_NUMBER = '{macNumber}'";
            }

            if (ddlMachanic.SelectedValue != "")
            {
                query += " AND MECHANIC_NAME = '" + ddlMachanic.SelectedValue + "'";
            }

            if (ddlStatus.SelectedValue != "")
            {
                query += " AND STATUS = '" + ddlStatus.SelectedValue + "'";
            }

            if (ddlLine.SelectedValue != "")
            {
                query += " AND LINE_NAME = '" + ddlLine.SelectedValue + "'";
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            // Clear TextBoxes
            txtFromDate.Text = "";
            txtToDate.Text = "";

            // Reset DropDownLists
            ddlMachine.SelectedIndex = 0;
            ddlMachanic.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            ddlLine.SelectedIndex = 0;

            // Clear label (if used for messages)
            lbalert.Text = "";
            GridDetail.Visible = false;
        }
    }
}