using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class WORKORDER_STATUS_REPORT : System.Web.UI.Page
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
                LoadProcessDropdown();
            }
        }

        private void LoadProcessDropdown()
        {
            try
            {
                string query = @"SELECT DISTINCT PROCESS 
                                 FROM WORKORDER_DETAILS 
                                 WHERE PROCESS IS NOT NULL 
                                 ORDER BY PROCESS";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlProcess.DataSource = dt;
                    ddlProcess.DataTextField = "PROCESS";
                    ddlProcess.DataValueField = "PROCESS";
                    ddlProcess.DataBind();
                }
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error loading processes: " + ex.Message;
                lbalert.CssClass = "text-danger";
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string wono = txtworkorderno.Text.Trim();
            string process = ddlProcess.SelectedValue;
            string fromDate = txtFromDate.Text.Trim();
            string toDate = txtToDate.Text.Trim();

            string query = @"
                SELECT 
                    L.LOG_ID,
                    L.WO_NO,
                    L.PART_NO,
                    L.PART_NAME,
                    L.WO_QTY,
                    L.PRODUCED_QTY,
                    L.REJE_QTY,
  ISNULL(L.OK_QTY, 0) AS OK_QTY,
                    L.LOG_TYPE,
                    L.USERSTAMP,
                    L.[TIMESTAMP] AS Log_DateTime,
                    L.STATUS,
                    D.PROCESS,
D.MACHINE_NAME,
                    WO.[TimeStamp] AS WO_Date     -- ← This is the Work Order Date you want
                FROM WORKORDER_PRODUCTION_LOG L
                INNER JOIN WORKORDER_DETAILS D ON L.WO_NO = D.WO_NO
                INNER JOIN tbl_WorkOrder WO ON L.WO_NO = WO.WO_NO
                WHERE 1 = 1";

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;

                if (!string.IsNullOrEmpty(wono))
                {
                    query += " AND L.WO_NO = @WO_NO";
                    cmd.Parameters.AddWithValue("@WO_NO", wono);
                }

                if (!string.IsNullOrEmpty(process) && process != "")
                {
                    query += " AND D.PROCESS = @PROCESS";
                    cmd.Parameters.AddWithValue("@PROCESS", process);
                }

                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    if (DateTime.TryParse(fromDate, out DateTime dtFrom) &&
                        DateTime.TryParse(toDate, out DateTime dtTo))
                    {
                        query += " AND L.[TIMESTAMP] BETWEEN @FromDate AND @ToDate";
                        cmd.Parameters.AddWithValue("@FromDate", dtFrom.Date);
                        cmd.Parameters.AddWithValue("@ToDate", dtTo.Date.AddDays(1).AddSeconds(-1));
                    }
                    else
                    {
                        lbalert.Text = "Please enter valid dates!";
                        lbalert.CssClass = "text-danger blinking-text";
                        return;
                    }
                }

                query += " ORDER BY L.[TIMESTAMP] DESC";

                cmd.CommandText = query;

                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();

                        int columnCount = GridDetail.Columns.Count;
                        GridDetail.Rows[0].Cells.Clear();
                        GridDetail.Rows[0].Cells.Add(new TableCell
                        {
                            ColumnSpan = columnCount,
                            Text = "No Records Found",
                            HorizontalAlign = HorizontalAlign.Center
                        });
                    }

                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                catch (Exception ex)
                {
                    lbalert.Text = "Error: " + ex.Message;
                    lbalert.CssClass = "text-danger blinking-text";
                }
                finally
                {
                    if (con.State == ConnectionState.Open) con.Close();
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("WORKORDER_STATUS_REPORT.aspx");
        }
    }
}