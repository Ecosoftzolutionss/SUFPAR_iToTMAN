using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace IERP
{
    public partial class PRODUCTION_RETURN_REPORT : System.Web.UI.Page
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
                BindparttypeDropdown();
                if (!string.IsNullOrEmpty(Request.QueryString["fromDate"]) &&
!string.IsNullOrEmpty(Request.QueryString["toDate"]))
                {
                    DateTime fromDate = Convert.ToDateTime(Request.QueryString["fromDate"]);
                    DateTime toDate = Convert.ToDateTime(Request.QueryString["toDate"]);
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
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void BindparttypeDropdown()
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
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string partNo = ddlPartNoName.Text.Trim();
            string parttype = ddlparttype.Text;
            string wono = txtwono.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            string query = @"
;WITH LatestPart AS (
    SELECT PM.PART_NO, PM.SPECIFICATION, PM.TYPE, PM.UOM
    FROM PART_MASTER PM
    INNER JOIN (
        SELECT PART_NO, MAX(TIME_STAMP) AS MAX_TS
        FROM PART_MASTER
        GROUP BY PART_NO
    ) X ON PM.PART_NO = X.PART_NO AND PM.TIME_STAMP = X.MAX_TS
),
SingleMR AS (
    SELECT MR.*,
           ROW_NUMBER() OVER (PARTITION BY MR.MATREQ_NO ORDER BY MR.TIME_STAMP DESC) AS rn
    FROM MATERIAL_REQUEST MR
)
SELECT DISTINCT
    PR.ID,
    PR.WORK_ORDER_NO AS WO_NO,
    PR.PART_NO,
    PR.PART_NAME,
    MR.MATREQ_NO AS REQ_ID,
    MR.REQ_OTY AS REQ_QTY,
    MI.ISSUED_QTY,
    MI.ISSUE_DATE AS ISSUED_DATE,
    PR.RETURNED_QTY AS RETURN_QTY,
    PR.TIME_STAMP AS RETURN_DATE,
    LP.UOM,
    LP.TYPE AS PART_TYPE
FROM PRODUCTION_RETURN PR
LEFT JOIN MATERIAL_ISSUE MI
    ON PR.MTR_NO = MI.MATREQ_NO
LEFT JOIN SingleMR MR
    ON MI.MATREQ_NO = MR.MATREQ_NO AND MR.rn = 1
LEFT JOIN LatestPart LP
    ON PR.PART_NO = LP.PART_NO
WHERE PR.STATUS = 'Approved'";

            // Use a list to collect conditions
            List<string> conditions = new List<string>();
            SqlCommand cmd = new SqlCommand(query, con);

            // Add parameters
            if (!string.IsNullOrEmpty(partNo))
            {
                conditions.Add("PR.PART_NO = @PartNo");
                cmd.Parameters.AddWithValue("@PartNo", partNo);
            }
            if (!string.IsNullOrEmpty(parttype))
            {
                conditions.Add("LP.TYPE = @PartType");
                cmd.Parameters.AddWithValue("@PartType", parttype);
            }
            if (!string.IsNullOrEmpty(wono))
            {
                conditions.Add("PR.WORK_ORDER_NO = @Wono");
                cmd.Parameters.AddWithValue("@Wono", wono);
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    // Ensure toDate includes the full day
                    toDateTime = toDateTime.Date.AddHours(23).AddMinutes(59).AddSeconds(59).AddMilliseconds(999);
                    conditions.Add("PR.TIME_STAMP BETWEEN @FromDate AND @ToDate");
                    cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
                    cmd.Parameters.AddWithValue("@ToDate", toDateTime);
                }
                else
                {
                    // Log or display error for invalid date format
                    lbalert.Text = "Invalid date format in From Date or To Date.";
                    return;
                }
            }

            // Append conditions with AND if any exist
            if (conditions.Count > 0)
            {
                query += " AND " + string.Join(" AND ", conditions);
                cmd.CommandText = query; // Update the command text with conditions
            }

            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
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
            catch (Exception ex)
            {

            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PRODUCTION_RETURN_REPORT.aspx");
        }
    }
}