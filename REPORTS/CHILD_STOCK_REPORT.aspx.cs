using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class CHILD_STOCK_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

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
            string query = @"
                SELECT DISTINCT PART_NO, PART_NAME FROM PART_MASTER WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                        ddlPartNoName.DataSource = dt;
                        ddlPartNoName.DataTextField = "DisplayText";
                        ddlPartNoName.DataValueField = "PART_NO";
                        ddlPartNoName.DataBind();
                        ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
                    }
                }
                catch (Exception ex)
                {
                    lbalert.Text = "Error loading parts: " + ex.Message;
                    lbalert.ForeColor = System.Drawing.Color.Red;
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string partNo = ddlPartNoName.SelectedValue.Trim();

            string query = @"
WITH PM AS (
    SELECT * FROM (
        SELECT PART_NO, PART_NAME, UOM, TYPE,
               ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY PART_NO) AS rn
        FROM PART_MASTER
    ) t
    WHERE rn = 1
)
SELECT
    S.*,
    P.PART_NAME AS PARTNAME,
    P.UOM,
    P.TYPE
FROM DC_CHILD_STOCK S
LEFT JOIN PM P ON P.PART_NO = S.PART_ID";

            List<string> filters = new List<string>();
            if (!string.IsNullOrEmpty(partNo))
            {
                filters.Add("S.PART_ID = @PartNo");
            }
            if (filters.Count > 0)
            {
                query += " WHERE " + string.Join(" AND ", filters);
            }

            // Make sure you have your connection string defined
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(partNo))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                }

                try
                {
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            GridDetail.DataSource = ds;
                            GridDetail.DataBind();
                        }
                        else
                        {
                            DataTable dt = new DataTable();
                            dt.Columns.Add("Message");
                            dt.Rows.Add("No Records Found");
                            GridDetail.DataSource = dt;
                            GridDetail.DataBind();

                            GridDetail.Rows[0].Cells[0].ColumnSpan = dt.Columns.Count;
                        }
                    }

                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                catch (Exception ex)
                {
                    lbalert.Text = "Error fetching data: " + ex.Message;
                    lbalert.ForeColor = System.Drawing.Color.Red;
                }
            }
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {

            ddlPartNoName.SelectedIndex = 0;
            GridDetail.DataSource = null;
            GridDetail.DataBind();
            lbalert.Text = "";
        }
    }
}