using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class MANUAL_PACKING_REPORT : System.Web.UI.Page
    {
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
                BindPartNoName();
                BindPartTypeDropdown();

                // If date range passed via query string, auto-bind data
                if (!string.IsNullOrEmpty(Request.QueryString["fromDate"]) &&
                    !string.IsNullOrEmpty(Request.QueryString["toDate"]))
                {
                    DateTime fromDate = Convert.ToDateTime(Request.QueryString["fromDate"]);
                    DateTime toDate = Convert.ToDateTime(Request.QueryString["toDate"]);
                    txtFromDate.Text = fromDate.ToString("yyyy-MM-dd");
                    txtToDate.Text = toDate.ToString("yyyy-MM-dd");
                    btnSearch_Click(null, null);
                }
                // Fallback to year and month (for chart click compatibility)
                else if (!string.IsNullOrEmpty(Request.QueryString["year"]) &&
                         !string.IsNullOrEmpty(Request.QueryString["month"]))
                {
                    int selectedYear = Convert.ToInt32(Request.QueryString["year"]);
                    int selectedMonth = Convert.ToInt32(Request.QueryString["month"]);
                    DateTime fromDate = new DateTime(selectedYear, selectedMonth, 1);
                    DateTime toDate = fromDate.AddMonths(1).AddDays(-1);
                    txtFromDate.Text = fromDate.ToString("yyyy-MM-dd");
                    txtToDate.Text = toDate.ToString("yyyy-MM-dd");
                    btnSearch_Click(null, null);
                }
            }
        }

        private void BindPartNoName()
        {
            string query = "SELECT DISTINCT PART_NO, PART_NAME FROM PART_MASTER WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "DisplayText";
                    ddlPartNoName.DataValueField = "PART_NO";
                    ddlPartNoName.DataBind();
                    ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void BindPartTypeDropdown()
        {
            string query = "SELECT DISTINCT type FROM PART_MASTER";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    ddlparttype.DataSource = dt;
                    ddlparttype.DataTextField = "type";
                    ddlparttype.DataValueField = "type";
                    ddlparttype.DataBind();
                    ddlparttype.Items.Insert(0, new ListItem("Select", ""));
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string partNo = ddlPartNoName.SelectedValue.Trim();
            string partType = ddlparttype.SelectedValue.Trim();
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            string query = @"
SELECT 
    ID,
    PACKING_NO,
    PART_NO,
    PART_NAME,
    STUFF_QTY,
    QTY,
    F_STATUS,
    F_USER_STAMP,
    F_TIME_STAMP
FROM PACKING_DETAILS
WHERE 1=1 AND PACKING_TYPE = 'Manual'";

            // Apply filters
            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND PART_NO = @PartNo";
            }
            if (!string.IsNullOrEmpty(partType))
            {
                query += " AND PART_NO IN (SELECT PART_NO FROM PART_MASTER WHERE type = @PartType)";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    query += " AND CAST(F_TIME_STAMP AS DATE) BETWEEN @FromDate AND @ToDate";
                }
            }

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                    }
                    if (!string.IsNullOrEmpty(partType))
                    {
                        cmd.Parameters.AddWithValue("@PartType", partType);
                    }
                    if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    {
                        DateTime fromDateTime, toDateTime;
                        if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                        {
                            cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
                            cmd.Parameters.AddWithValue("@ToDate", toDateTime);
                        }
                    }

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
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
                    }
                    GridDetail.UseAccessibleHeader = true;
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("MANUAL_PACKING_REPORT.aspx");
        }
    }
}