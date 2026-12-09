using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class ROYAL_ENFIELD_PACKING_REPORT : System.Web.UI.Page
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
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string partNo = ddlPartNoName.SelectedValue.Trim();
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            string query = @"
SELECT 
    D.ID,
    D.SEMI_PACKING_NO,
    D.RUNNING_NO,
    D.INPART_NO,
    PM_IN.PART_NAME AS INPART_NAME,
    D.OUTPART_NO,
    PM_OUT.PART_NAME AS OUTPART_NAME,
    D.SCANNED_QTY,
    D.STATUS,
    D.F_USER_STAMP,
    D.F_TIME_STAMP
FROM ROYAL_ENFIELD_PACKING_DETAILS D
LEFT JOIN PART_MASTER PM_IN  ON D.INPART_NO  = PM_IN.PART_NO
LEFT JOIN PART_MASTER PM_OUT ON D.OUTPART_NO = PM_OUT.PART_NO
WHERE 1=1";

            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND (D.OUTPART_NO = @PartNo OR D.INPART_NO = @PartNo)";
            }

            DateTime fromDateTime, toDateTime;
            bool hasDateRange = !string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate)
                                 && DateTime.TryParse(fromDate, out fromDateTime)
                                 && DateTime.TryParse(toDate, out toDateTime);

            if (hasDateRange)
            {
                query += " AND CAST(D.F_TIME_STAMP AS DATE) BETWEEN @FromDate AND @ToDate";
            }

            query += " ORDER BY D.F_TIME_STAMP DESC";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                    }
                    if (hasDateRange)
                    {
                        DateTime.TryParse(fromDate, out fromDateTime);
                        DateTime.TryParse(toDate, out toDateTime);
                        cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
                        cmd.Parameters.AddWithValue("@ToDate", toDateTime);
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
            Response.Redirect("ROYAL_ENFIELD_PACKING_REPORT.aspx");
        }
    }
}