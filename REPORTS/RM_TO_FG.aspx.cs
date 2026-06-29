using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace IERP.REPORTS
{
    public partial class RM_TO_FG : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            lbusername.Text = Session["disname"]?.ToString() ?? "User";
            if (!IsPostBack)
            {
                BindPartNoName();
            }
        }
        private void BindPartNoName()
        {
            string query = @"SELECT DISTINCT PART_NO, PART_NAME
                             FROM PART_MASTER
                             WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                ddlPartNoName.DataSource = dt;
                ddlPartNoName.DataTextField = "DisplayText";
                ddlPartNoName.DataValueField = "PART_NO";
                ddlPartNoName.DataBind();
                ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
                con.Close();
            }
        }

        private string GetPartType(string partNo)
        {
            string type = string.Empty;
            string query = "SELECT [type] FROM PART_MASTER WHERE PART_NO = @PartNo";
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    type = result.ToString();
                }
                conn.Close();
            }
            return type;
        }

        private string GetPartName(string partNo)
        {
            string name = string.Empty;
            string query = "SELECT PART_NAME FROM PART_MASTER WHERE PART_NO = @PartNo";
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    name = result.ToString();
                }
                conn.Close();
            }
            return name;
        }

        private List<string> GetAllAncestors(string partNo)
        {
            List<string> ancestors = new List<string>();
            HashSet<string> visited = new HashSet<string>();
            Queue<string> queue = new Queue<string>();
            queue.Enqueue(partNo);
            visited.Add(partNo);

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                string query = "SELECT FGINPART_NO FROM BOM WHERE INPART_NO = @Current";
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Current", current);
                    conn.Open();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string parent = rdr.GetString(0);
                            if (!visited.Contains(parent))
                            {
                                visited.Add(parent);
                                queue.Enqueue(parent);
                                ancestors.Add(parent);
                            }
                        }
                    }
                    conn.Close();
                }
            }
            return ancestors;
        }

        private void BindStockGrid()
        {
            string selectedPart = ddlPartNoName.SelectedValue ?? "";
            if (string.IsNullOrEmpty(selectedPart))
            {
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("RM_PART_NO");
            dt.Columns.Add("RM_PART_NAME");
            dt.Columns.Add("FG_PART_NO");
            dt.Columns.Add("FG_PART_NAME");

            string type = GetPartType(selectedPart);
            string partName = GetPartName(selectedPart);

            if (type == "RAW MATERIAL")
            {
                List<string> allAncestors = GetAllAncestors(selectedPart);
                List<string> fgList = new List<string>();
                foreach (string anc in allAncestors)
                {
                    if (GetPartType(anc) == "FINISHED GOODS")
                    {
                        fgList.Add(anc);
                    }
                }

                if (fgList.Count == 0)
                {
                    // No FG found, perhaps add a row with RM only
                    DataRow row = dt.NewRow();
                    row["RM_PART_NO"] = selectedPart;
                    row["RM_PART_NAME"] = partName;
                    row["FG_PART_NO"] = "";
                    row["FG_PART_NAME"] = "";
                    dt.Rows.Add(row);
                }
                else
                {
                    foreach (string fg in fgList)
                    {
                        string fgName = GetPartName(fg);
                        DataRow row = dt.NewRow();
                        row["RM_PART_NO"] = selectedPart;
                        row["RM_PART_NAME"] = partName;
                        row["FG_PART_NO"] = fg;
                        row["FG_PART_NAME"] = fgName;
                        dt.Rows.Add(row);
                    }
                }
            }
            else if (type == "FINISHED GOODS")
            {
                // Show as FG
                DataRow row = dt.NewRow();
                row["RM_PART_NO"] = "";
                row["RM_PART_NAME"] = "";
                row["FG_PART_NO"] = selectedPart;
                row["FG_PART_NAME"] = partName;
                dt.Rows.Add(row);
            }
            else
            {
                // For other types, perhaps show as is or nothing
                DataRow row = dt.NewRow();
                row["RM_PART_NO"] = selectedPart;
                row["RM_PART_NAME"] = partName;
                row["FG_PART_NO"] = "";
                row["FG_PART_NAME"] = "";
                dt.Rows.Add(row);
            }

            GridDetail.DataSource = dt;
            GridDetail.DataBind();
        }
        protected void GridDetail_PreRender(object sender, EventArgs e)
        {
            if (GridDetail.Rows.Count > 0)
            {
                GridDetail.UseAccessibleHeader = true;
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindStockGrid();
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlPartNoName.SelectedIndex = 0;
            GridDetail.DataSource = null;
            GridDetail.DataBind();
        }
    }
}