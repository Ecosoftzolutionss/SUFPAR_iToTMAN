using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class CREDIT_DEBIT_REPORT : System.Web.UI.Page
    {
        private readonly string connStrPurchase = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString; // Purchase DB
        private readonly string connStrSales = ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString; // Sales DB

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"]?.ToString() ?? "User";
            if (!IsPostBack)
            {
                LoadCompanies();
                LoadPartNoName();

                // Optional drill-down from chart/report link
                if (Request.QueryString["fromDate"] != null && Request.QueryString["toDate"] != null)
                {
                    txtFromDate.Text = Request.QueryString["fromDate"];
                    txtToDate.Text = Request.QueryString["toDate"];
                    btnSearch_Click(null, null);
                }
                // month/year drill-down (optional)
                else if (Request.QueryString["year"] != null && Request.QueryString["month"] != null)
                {
                    if (int.TryParse(Request.QueryString["year"], out int yr) &&
                        int.TryParse(Request.QueryString["month"], out int mon) &&
                        mon >= 1 && mon <= 12)
                    {
                        var from = new DateTime(yr, mon, 1);
                        var to = from.AddMonths(1).AddDays(-1);
                        txtFromDate.Text = from.ToString("yyyy-MM-dd");
                        txtToDate.Text = to.ToString("yyyy-MM-dd");
                        btnSearch_Click(null, null);
                    }
                }
            }
        }

        private void LoadCompanies()
        {
            // Assuming companies are in Purchase DB - adjust if needed
            string sql = @"SELECT DISTINCT COMP_ID, COMP_NAME
                           FROM CUSTOMER_MASTER
                           WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL
                           ORDER BY COMP_NAME";
            var conn = new SqlConnection(connStrPurchase);
            var cmd = new SqlCommand(sql, conn);
            var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            ddlcomidname.DataSource = dt;
            ddlcomidname.DataTextField = "COMP_NAME";
            ddlcomidname.DataValueField = "COMP_ID";
            ddlcomidname.DataBind();
            ddlcomidname.Items.Insert(0, new ListItem("Select Supplier/Customer...", ""));
        }

        private void LoadPartNoName()
        {
            // Assuming part master is in Purchase DB - move to Sales if needed
            string sql = @"SELECT DISTINCT PART_NO, PART_NAME
                           FROM PART_MASTER
                           WHERE PART_NO IS NOT NULL
                           ORDER BY PART_NO";
            var conn = new SqlConnection(connStrPurchase);
            var cmd = new SqlCommand(sql, conn);
            var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
            ddlPartNoName.DataSource = dt;
            ddlPartNoName.DataTextField = "DisplayText";
            ddlPartNoName.DataValueField = "PART_NO";
            ddlPartNoName.DataBind();
            ddlPartNoName.Items.Insert(0, new ListItem("All Parts...", ""));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lbalert.Text = "";
            string partNo = ddlPartNoName.SelectedValue?.Trim();
            DateTime? from = null, to = null;
            if (DateTime.TryParse(txtFromDate.Text, out DateTime f))
                from = f.Date;
            if (DateTime.TryParse(txtToDate.Text, out DateTime t))
                to = t.Date.AddDays(1).AddSeconds(-1); // up to end of day
            var selectedCompIds = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
                if (item.Selected)
                    selectedCompIds.Add(item.Value);
            // Fetch data
            DataTable dtPurchase = GetPurchaseDebitCredit(from, to, partNo, selectedCompIds);
            DataTable dtSales = GetSalesDebitCredit(from, to, partNo, selectedCompIds);
            // Combine (keeping schema from purchase – adjust if needed)
            DataTable dtCombined = dtPurchase.Clone();
            dtCombined.Merge(dtPurchase, false, MissingSchemaAction.Add);
            dtCombined.Merge(dtSales, false, MissingSchemaAction.Add);
            // Optional: sort combined result if not already sorted in SQL
            // dtCombined.DefaultView.Sort = "DB_CR_DATE DESC, DB_CR_NO DESC";
            // dtCombined = dtCombined.DefaultView.ToTable();
            GridDetail.DataSource = dtCombined;
            if (dtCombined.Rows.Count == 0)
            {
                if (dtCombined.Columns.Count == 0)
                {
                    // If no columns (likely due to query error), skip binding and show message
                    lbalert.Text += " No data available due to query errors.";
                    return;
                }
                // Trick 1: Add dummy row to force grid to render
                dtCombined.Rows.Add(dtCombined.NewRow());
                GridDetail.DataBind();
                // Trick 2: Replace content of the only row
                if (GridDetail.Rows.Count > 0)
                {
                    GridDetail.Rows[0].Cells.Clear();
                    var cell = new TableCell
                    {
                        Text = "No Records Found",
                        ColumnSpan = GridDetail.Columns.Count > 0 ? GridDetail.Columns.Count : 10, // fallback number
                        HorizontalAlign = HorizontalAlign.Center,
                        ForeColor = System.Drawing.Color.OrangeRed,
                        Font = { Bold = true, Size = FontUnit.Larger }
                    };
                    GridDetail.Rows[0].Cells.Add(cell);
                }
            }
            else
            {
                GridDetail.DataBind();
            }
            // Accessibility improvements
            GridDetail.UseAccessibleHeader = true;
            if (GridDetail.HeaderRow != null)
            {
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            // Optional: still show in label if you want
            // if (dtCombined.Rows.Count == 0) lbalert.Text = "No records found.";
        }

        private DataTable GetPurchaseDebitCredit(DateTime? from, DateTime? to, string partNo, List<string> compIds)
        {
            var dt = new DataTable();
            // Adjust column names & table names according to your ACTUAL purchase DB schema
            string sql = @"
SELECT
    'Purchase' AS Source,
    n.DB_CR_NO AS DB_CR_NO,
    n.DB_CR_DATE AS DB_CR_DATE,
    n.NOTE_TYPE AS NOTE_TYPE,
    n.REASON AS REASON,
    d.INVOICE_TYPE AS INVOICE_TYPE, -- or actual column
    n.DOC_TYPE AS DOC_TYPE,
    d.PART_NO AS PART_NO,
    d.PART_NAME AS PART_NAME,
    d.HSN_CODE AS HSN_CODE,
    d.QTY AS INV_QTY,
    d.ACTUAL_QTY AS ACTUAL_QTY, -- if exists
    d.OLD_RATE AS OLD_RATE,
    d.NEW_RATE AS NEW_RATE,
    d.RATE_DIFFERENCE AS RATE_DIFFERENCE,
    d.TOTAL_PRICE AS REJECTED_AMOUNT,
    d.SGST_RATE AS SGST_RATE, 
    d.CGST_RATE AS CGST_RATE,
    d.IGST_RATE AS IGST_RATE,
    d.SGST_PER AS SGST_PER, 
    d.CGST_PER AS CGST_PER,
    d.IGST_PER AS IGST_PER,
    n.COMP_ID,
    d.TOTAL_AMOUNT AS TOTAL_AMOUNT
FROM DB_CR_NOTE n
INNER JOIN DB_CR_NOTE_DETAILS d ON d.DB_CR_NO = n.DB_CR_NO
WHERE 1=1
    AND (@From IS NULL OR n.DB_CR_DATE >= @From)
    AND (@To IS NULL OR n.DB_CR_DATE <= @To)
    AND (@PartNo IS NULL OR d.PART_NO = @PartNo)
";
            // Add company filter dynamically
            string compFilter = "";
            var conn = new SqlConnection(connStrPurchase);
            var cmd = new SqlCommand("", conn); // Set sql later
            cmd.Parameters.AddWithValue("@From", from ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@To", to ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PartNo", string.IsNullOrWhiteSpace(partNo) ? (object)DBNull.Value : partNo);
            if (compIds != null && compIds.Count > 0)
            {
                var paramNames = new List<string>();
                for (int i = 0; i < compIds.Count; i++)
                {
                    string paramName = "@CompId" + i;
                    paramNames.Add(paramName);
                    cmd.Parameters.AddWithValue(paramName, compIds[i]);
                }
                compFilter = " AND n.COMP_ID IN (" + string.Join(", ", paramNames) + ")";
            }
            sql += compFilter + @"
ORDER BY n.DB_CR_DATE DESC, n.DB_CR_NO";
            cmd.CommandText = sql;
            var da = new SqlDataAdapter(cmd);
            try
            {
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                lbalert.Text = "Purchase data error: " + ex.Message;
            }
            return dt;
        }

        private DataTable GetSalesDebitCredit(DateTime? from, DateTime? to, string partNo, List<string> compIds)
        {
            var dt = new DataTable();
            // Adjust column names & table names according to your ACTUAL sales DB schema
            string sql = @"
SELECT
    'Sales' AS Source,
    n.DB_CR_NO AS DB_CR_NO,
    n.DB_CR_DATE AS DB_CR_DATE,
    n.NOTE_TYPE AS NOTE_TYPE,
    n.REASON AS REASON,
    n.INVOICE_TYPE AS INVOICE_TYPE,
    n.DOC_TYPE AS DOC_TYPE,
    d.PART_NO AS PART_NO,
    d.PART_NAME AS PART_NAME,
    d.HSN_CODE AS HSN_CODE,
    d.INV_QTY AS INV_QTY,
    d.QTY AS ACTUAL_QTY,
    d.OLD_RATE AS OLD_RATE,
    d.NEW_RATE AS NEW_RATE,
    d.RATE_DIFFERENCE AS RATE_DIFFERENCE,
    d.TOTAL_PRICE AS REJECTED_AMOUNT,
    d.SGST_PER AS SGST_PER,
    d.CGST_PER AS CGST_PER,
    d.IGST_PER AS IGST_PER,
    d.SGST_RATE AS SGST_RATE,
    d.CGST_RATE AS CGST_RATE,
    d.IGST_RATE AS IGST_RATE,
    d.TOTAL_TAX_AMOUNT AS TOTAL_TAX_AMOUNT,
    n.COMP_ID,
    d.TOTAL_AMOUNT AS TOTAL_AMOUNT
FROM DB_CR_NOTE n
INNER JOIN DB_CR_NOTE_DETAILS d ON d.DB_CR_NO = n.DB_CR_NO
WHERE 1=1
    AND (@From IS NULL OR n.DB_CR_DATE >= @From)
    AND (@To IS NULL OR n.DB_CR_DATE <= @To)
    AND (@PartNo IS NULL OR d.PART_NO = @PartNo)
";
            // Add company filter dynamically
            string compFilter = "";
            var conn = new SqlConnection(connStrSales);
            var cmd = new SqlCommand("", conn); // Set sql later
            cmd.Parameters.AddWithValue("@From", from ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@To", to ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PartNo", string.IsNullOrWhiteSpace(partNo) ? (object)DBNull.Value : partNo);
            if (compIds != null && compIds.Count > 0)
            {
                var paramNames = new List<string>();
                for (int i = 0; i < compIds.Count; i++)
                {
                    string paramName = "@CompId" + i;
                    paramNames.Add(paramName);
                    cmd.Parameters.AddWithValue(paramName, compIds[i]);
                }
                compFilter = " AND n.COMP_ID IN (" + string.Join(", ", paramNames) + ")";
            }
            sql += compFilter + @"
ORDER BY n.DB_CR_DATE DESC, n.DB_CR_NO";
            cmd.CommandText = sql;
            var da = new SqlDataAdapter(cmd);
            try
            {
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                lbalert.Text += " Sales data error: " + ex.Message;
            }
            return dt;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }
    }
}