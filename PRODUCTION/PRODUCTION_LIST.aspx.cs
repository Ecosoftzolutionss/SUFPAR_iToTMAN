using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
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
            //DetailGrid();
            string username = Session["disname"].ToString();
            lbusername.Text = username;

            DetailGrid(); // Direct call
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
                string permission1 = privileges[98]; // Assuming permission is at index 0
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
            string username = Session["disname"].ToString();
            string userDept = "";

            // STEP 1: Get Department
            using (SqlConnection con1 = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string userQuery = "SELECT USER_DEPT FROM USER_MASTER WHERE USER_NAME = @USERNAME";
                SqlCommand cmdUser = new SqlCommand(userQuery, con1);
                cmdUser.Parameters.AddWithValue("@USERNAME", username);

                con1.Open();
                object result = cmdUser.ExecuteScalar();
                if (result != null)
                {
                    userDept = result.ToString();
                }
            }

            // STEP 2: Load WorkOrder Data
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query;

                if (username.ToUpper() == "ADMIN")
                {
                    // Admin → Show all
                    query = "SELECT * FROM tbl_WorkOrder WHERE STATUS = 'Closed' ORDER BY ID DESC";
                }
                else
                {
                    // Department wise
                    query = "SELECT * FROM tbl_WorkOrder WHERE STATUS = 'Closed' AND WO_Department = @DEPT ORDER BY ID DESC";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                if (username.ToUpper() != "ADMIN")
                {
                    cmd.Parameters.AddWithValue("@DEPT", userDept);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();   // ✅ Using DataTable (Better than DataSet)
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();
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
                }

                GridDetail.UseAccessibleHeader = true;
                if (GridDetail.HeaderRow != null)
                {
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
        }



        protected void Issued_Command(object sender, CommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split(',');
            if (args.Length == 4)
            {
                string woNo = args[0];
                string itemNo = args[1];
                string qty = args[2];
                string bomNo = args[3];   // ✔ NEW

                Session["wono"] = woNo;
                Session["itemno"] = itemNo;
                Session["qtytoproduce"] = qty;
                Session["bomno"] = bomNo;

                // ✔ Get FGQC using BOM_NO
                string fgqc = GetFGQC_ByBomNo(bomNo);
                Session["fgqc"] = fgqc;
            }

            Response.Redirect("PRODUCTION_PLAN.aspx");
        }

        private string GetFGQC_ByBomNo(string bomNo)
        {
            string fgqc = "0"; // default

            string query = "SELECT TOP 1 FGQC FROM BOM WHERE BOM_NO = @bomNo";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@bomNo", bomNo);
                con.Open();

                object result = cmd.ExecuteScalar();
                con.Close();

                if (result != null && result != DBNull.Value)
                {
                    fgqc = result.ToString(); // returns 1 or 0
                }
            }

            return fgqc;
        }


    }
}