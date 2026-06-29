using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class CLOSING_STOCK : Page
    {
        private readonly string _conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null) Response.Redirect("~/Login.aspx");

            lbusername.Text = Session["disname"]?.ToString() ?? "";
            lbalert.Visible = false;

            if (!IsPostBack)
            {
                BindPartTypes();
                BindPartNoName();
            }
        }

        #region Dropdown binding (same as STOCK_LEDGER_REPORT)

        private void BindPartTypes()
        {
            const string sql = "SELECT DISTINCT TYPE FROM PART_MASTER WHERE TYPE IS NOT NULL";
            using (var con = new SqlConnection(_conStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                ddlparttype.DataSource = dt;
                ddlparttype.DataTextField = ddlparttype.DataValueField = "TYPE";
                ddlparttype.DataBind();
                ddlparttype.Items.Insert(0, new ListItem("Select Type", ""));
            }
        }

        private void BindPartNoName()
        {
            const string sql = @"SELECT DISTINCT PART_NO, PART_NAME 
                                 FROM PART_MASTER 
                                 WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (var con = new SqlConnection(_conStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");

                ddlPartNoName.DataSource = dt;
                ddlPartNoName.DataTextField = "DisplayText";
                ddlPartNoName.DataValueField = "PART_NO";
                ddlPartNoName.DataBind();
                ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
            }
        }

        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var partNo = ddlPartNoName.SelectedValue.Trim();
                var partType = ddlparttype.SelectedValue.Trim();
                var fromDate = txtFromDate.Text.Trim();
                var toDate = txtToDate.Text.Trim();

                // --------------------------------------------------------------
                // 1️⃣ Base query with date placeholder
                // --------------------------------------------------------------
                string baseSql = @"
WITH Filtered AS (
    SELECT  
        S.*,
        ROW_NUMBER() OVER (PARTITION BY S.PART_NO ORDER BY S.[TIMESTAMP] DESC) AS rn
    FROM STOCK_LEDGER S
    LEFT JOIN PART_MASTER P ON P.PART_NO = S.PART_NO
    WHERE P.TYPE <> 'CONSUMABLE'
      /**DATE_FILTER_PLACEHOLDER**/
)
SELECT  
    F.PART_NO,
    PM.PART_NAME,
    PM.TYPE,
    F.OPENING_STOCK_QTY,
    F.CLOSING_QTY,
    CONVERT(VARCHAR(19), F.[TIMESTAMP], 120) AS [TIMESTAMP]
FROM Filtered F
LEFT JOIN PART_MASTER PM ON PM.PART_NO = F.PART_NO
WHERE F.rn = 1
";

                // --------------------------------------------------------------
                // 2️⃣ Build dynamic date filter inside CTE
                // --------------------------------------------------------------
                string dateFilter = "";
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    dateFilter = "AND CAST(S.[TIMESTAMP] AS DATE) BETWEEN @FromDate AND @ToDate";
                else if (!string.IsNullOrEmpty(fromDate))
                    dateFilter = "AND CAST(S.[TIMESTAMP] AS DATE) >= @FromDate";
                else if (!string.IsNullOrEmpty(toDate))
                    dateFilter = "AND CAST(S.[TIMESTAMP] AS DATE) <= @ToDate";

                baseSql = baseSql.Replace("/**DATE_FILTER_PLACEHOLDER**/", dateFilter);

                // --------------------------------------------------------------
                // 3️⃣ Add filters (PartNo, PartType) outside
                // --------------------------------------------------------------
                var filters = new List<string>();

                if (!string.IsNullOrEmpty(partNo))
                    filters.Add("F.PART_NO = @PartNo");

                if (!string.IsNullOrEmpty(partType))
                    filters.Add("PM.TYPE = @PartType");

                if (filters.Count > 0)
                    baseSql += " AND " + string.Join(" AND ", filters);

                baseSql += " ORDER BY F.[TIMESTAMP] DESC";

                // --------------------------------------------------------------
                // 4️⃣ Execute and bind grid
                // --------------------------------------------------------------
                using (var con = new SqlConnection(_conStr))
                using (var cmd = new SqlCommand(baseSql, con))
                {
                    if (!string.IsNullOrEmpty(partNo))
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                    if (!string.IsNullOrEmpty(partType))
                        cmd.Parameters.AddWithValue("@PartType", partType);
                    if (!string.IsNullOrEmpty(fromDate))
                        cmd.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(fromDate).Date);
                    if (!string.IsNullOrEmpty(toDate))
                        cmd.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(toDate).Date);

                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();
                    }
                    else
                    {
                        // No data found message
                        dt.Rows.Add(dt.NewRow());
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();

                        int colCount = GridDetail.Rows[0].Cells.Count;
                        GridDetail.Rows[0].Cells.Clear();
                        GridDetail.Rows[0].Cells.Add(new TableCell
                        {
                            ColumnSpan = colCount,
                            Text = "No Records Found",
                            HorizontalAlign = HorizontalAlign.Center
                        });
                    }

                    GridDetail.UseAccessibleHeader = true;
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error: " + ex.Message;
                lbalert.Visible = true;
            }
        }



        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }
    }
}