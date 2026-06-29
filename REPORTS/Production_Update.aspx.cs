using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class Production_Update : System.Web.UI.Page
    {
        string connectionString =
            ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
                Response.Redirect("~/Login.aspx");

            lbusername.Text = Session["disname"]?.ToString();

            if (!IsPostBack)
            {
                BindDepartment();
                // ❌ NO GRID LOAD HERE
            }
        }

        // ---------------- DEPARTMENT ----------------
        private void BindDepartment()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT DEPT_NAME FROM DEPARTMENT_MASTER ORDER BY DEPT_NAME";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlDepartment.DataSource = dt;
                ddlDepartment.DataBind();
            }

            ddlDepartment.Items.Insert(0, new ListItem("-- Select --", ""));
        }

        // ---------------- GRID LOADER ----------------
        private void LoadGrid(string partNo = "", string department = "")
        {
            string wono = Session["wono"]?.ToString();

            string query = @"
                SELECT *
                FROM WORKORDER_DETAILS
                WHERE (@WO_NO IS NULL OR WO_NO = @WO_NO)
                  AND (@PART_NO = '' OR PART_NO = @PART_NO)
                  AND (@DEPARTMENT = '' OR DEPARTMENT = @DEPARTMENT)
                ORDER BY TIMESTAMP DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PART_NO", partNo ?? "");
                cmd.Parameters.AddWithValue("@DEPARTMENT", department ?? "");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridDetail.ShowHeaderWhenEmpty = true;

                if (dt.Rows.Count > 0)
                {
                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();
                }
                else
                {
                    GridDetail.DataSource = null;
                    GridDetail.DataBind();
                }

                GridDetail.UseAccessibleHeader = true;
                if (GridDetail.HeaderRow != null)
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        // ---------------- SEARCH  ----------------
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string partNo = txtSearchPartNo.Text.Trim();
            string department = ddlDepartment.SelectedValue;

            LoadGrid(partNo, department);
        }

        // ---------------- CLEAR ----------------
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchPartNo.Text = "";
            ddlDepartment.SelectedIndex = 0;
            lbalert.Text = "";

            GridDetail.DataSource = null;
            GridDetail.DataBind();
        }
    }
}
