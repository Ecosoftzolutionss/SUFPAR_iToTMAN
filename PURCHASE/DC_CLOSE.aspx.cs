using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
namespace IERP
{
    public partial class DC_CLOSE : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();

            if (!IsPostBack)
            {
                LoadDCs();
                DetailGrid();
                lbalert.Visible = false;

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
        }


        private string[] GetPrivileges(string userId)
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
            if (arr.Length < 108)
            {
                return;
            }
            string permission = arr[57];
            if (permission == "2")
            {
                Save.Visible = true;
            }
            else
            {
                Save.Visible = false;
            }
        }

        private void DetailGrid()
        {

            con.Open();
            SqlCommand cmd = new SqlCommand(@"SELECT DISTINCT
    d.[DC_NO],
    d.[DC_DATE],
    d.[CHALLAN_DATE],
    d.[FG_NO],
    d.[FG_PART_NAME],
    d.[PART_NO],
    d.[PART_NAME],
    d.[UOM],
    d.[RATE],
    d.[QTY],
    d.[HSN_CODE],
    d.[ASS_VALUE],
    d.[BAL_QTY]
FROM DC_DETAILS d
WHERE STATUS = 'DC CLOSED'
", con);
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

        private void LoadDCs()
        {
            string query = "SELECT DC_NO FROM [DC] WHERE STATUS = 'DC'";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    if (dt.Rows.Count > 0)
                    {
                        DC.DataSource = dt;
                        DC.DataTextField = "DC_NO";
                        DC.DataValueField = "DC_NO";
                        DC.DataBind();
                        DC.Items.Insert(0, new ListItem("Select DC", "0"));
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "No Open DCs Found";
                        DC.Items.Clear();
                        DC.Items.Insert(0, new ListItem("Select DC", ""));
                    }
                }
            }
        }

        protected void DC_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDC = DC.SelectedValue;
            if (selectedDC != "0")
            {
                LoadDCDetails(selectedDC);
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        private void LoadDCDetails(string dcNo)
        {
            string query = @"SELECT DISTINCT [DC_NO], [DC_DATE], [CHALLAN_DATE], [PART_NO], [PART_NAME], [UOM], [RATE], [QTY], FG_NO,FG_PART_NAME,
                             [HSN_CODE], [ASS_VALUE], [DELIVERED_QTY], [BAL_QTY] 
                             FROM [DC_DETAILS] WHERE [DC_NO] = @DC_NO";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DC_NO", dcNo);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    if (dt.Rows.Count > 0)
                    {
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "No Details Found for Selected DC";
                        GridView1.DataSource = null;
                        GridView1.DataBind();
                    }
                }
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            string selectedDC = DC.SelectedValue;
            if (selectedDC == "0" || GridView1.Rows.Count == 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "Please select a valid DC and ensure details are loaded.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Update remarks in DC_DETAILS
                    foreach (GridViewRow row in GridView1.Rows)
                    {
                        TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
                        string remarks = txtRemarks.Text.Trim();

                        string updateDetailsQuery = "UPDATE [DC_DETAILS] SET [STATUS] = 'DC CLOSED', [REMARKS] = @REMARKS WHERE [DC_NO] = @DC_NO AND [PART_NO] = @PART_NO";
                        using (SqlCommand cmd = new SqlCommand(updateDetailsQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@REMARKS", remarks);
                            cmd.Parameters.AddWithValue("@DC_NO", selectedDC);
                            cmd.Parameters.AddWithValue("@PART_NO", GridView1.DataKeys[row.RowIndex].Value.ToString());
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Close the DC in DC table
                    string updateDCQuery = "UPDATE [DC] SET [STATUS] = 'DC CLOSED' WHERE [DC_NO] = @DC_NO";
                    using (SqlCommand cmd = new SqlCommand(updateDCQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DC_NO", selectedDC);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    lbalert.Visible = true;
                    lbalert.Text = "DC Closed Successfully.";
                    LoadDCs(); // Refresh dropdown
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                    DC.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    lbalert.Visible = true;
                    lbalert.Text = "Error: " + ex.Message;
                }
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            DC.SelectedIndex = 0;
            GridView1.DataSource = null;
            GridView1.DataBind();
            lbalert.Visible = false;
        }
    }
}