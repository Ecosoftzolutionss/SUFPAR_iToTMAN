using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class FG_ISSUE_REPORT : System.Web.UI.Page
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
                SELECT DISTINCT FG_PART_NO, PART_NAME 
                FROM FG_ISSUE 
                WHERE FG_PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dt.Columns.Add("DisplayText", typeof(string), "FG_PART_NO + ' | ' + PART_NAME");
                        ddlPartNoName.DataSource = dt;
                        ddlPartNoName.DataTextField = "DisplayText";
                        ddlPartNoName.DataValueField = "FG_PART_NO";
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
            string fromDate = txtFromDate.Text.Trim();
            string toDate = txtToDate.Text.Trim();

            // Validate: if one date given, other must also be given
            if ((!string.IsNullOrEmpty(fromDate) && string.IsNullOrEmpty(toDate)) ||
                (string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate)))
            {
                lbalert.Text = "Please select both From Date and To Date.";
                lbalert.ForeColor = System.Drawing.Color.Red;
                return;
            }

            lbalert.Text = "";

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
    S.ISSUE_NO,
    S.FG_PART_NO,
    S.PART_NAME,
    S.ISSUED_QTY,
    S.REFERENCE_NO,
    S.STATUS,
    S.USER_STAMP,
    S.TIME_STAMP,
    S.REMARKS,
    S.APPROVED_BY,
    S.APPROVED_TIME,
    S.ISSUE_TYPE,
    P.PART_NAME AS PARTNAME,
    P.UOM,
    P.TYPE
FROM FG_ISSUE S
LEFT JOIN PM P ON P.PART_NO = S.FG_PART_NO";

            List<string> filters = new List<string>();

            if (!string.IsNullOrEmpty(partNo))
                filters.Add("S.FG_PART_NO = @PartNo");

            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                filters.Add("CAST(S.TIME_STAMP AS DATE) BETWEEN @FromDate AND @ToDate");

            if (filters.Count > 0)
                query += " WHERE " + string.Join(" AND ", filters);

            query += " ORDER BY S.TIME_STAMP DESC";

            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(partNo))
                    cmd.Parameters.AddWithValue("@PartNo", partNo);

                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    cmd.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(fromDate).ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(toDate).ToString("yyyy-MM-dd"));
                }

                try
                {
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            GridDetail.DataSource = ds;
                            GridDetail.DataBind();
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
                    }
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
            txtFromDate.Text = "";
            txtToDate.Text = "";
            GridDetail.DataSource = null;
            GridDetail.DataBind();
            lbalert.Text = "";
        }
    }
}