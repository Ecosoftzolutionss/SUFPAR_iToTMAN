using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class CREDIT_DEBIT_MANUAL : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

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
                LoadCompanies();
                LoadPartNoName();
                LoadPartTypes();

                // Auto-search from query string (date range)
                if (!string.IsNullOrEmpty(Request.QueryString["fromDate"]) &&
                    !string.IsNullOrEmpty(Request.QueryString["toDate"]))
                {
                    txtFromDate.Text = Request.QueryString["fromDate"];
                    txtToDate.Text = Request.QueryString["toDate"];
                    btnSearch_Click(null, null);
                }
                // Auto-search from year + month
                else if (!string.IsNullOrEmpty(Request.QueryString["year"]) &&
                         !string.IsNullOrEmpty(Request.QueryString["month"]))
                {
                    if (int.TryParse(Request.QueryString["year"], out int yr) &&
                        int.TryParse(Request.QueryString["month"], out int mo) &&
                        mo >= 1 && mo <= 12)
                    {
                        var start = new DateTime(yr, mo, 1);
                        var end = start.AddMonths(1).AddDays(-1);
                        txtFromDate.Text = start.ToString("yyyy-MM-dd");
                        txtToDate.Text = end.ToString("yyyy-MM-dd");
                        btnSearch_Click(null, null);
                    }
                }
            }
        }

        private void LoadCompanies()
        {
             var con = new SqlConnection(connStr);
            string sql = @"SELECT DISTINCT COMP_ID, COMP_NAME 
                           FROM CUSTOMER_MASTER 
                           WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL 
                           ORDER BY COMP_NAME";

             var cmd = new SqlCommand(sql, con);
            try
            {
                con.Open();
                 var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);

                ddlcomidname.DataSource = dt;
                ddlcomidname.DataTextField = "COMP_NAME";
                ddlcomidname.DataValueField = "COMP_ID";
                ddlcomidname.DataBind();
            }
            catch (Exception ex)
            {
                // log error - Utilities.LogErrors(ex);
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void LoadPartNoName()
        {
             var con = new SqlConnection(connStr);
            string sql = @"SELECT DISTINCT PART_NO, PART_NAME 
                           FROM PART_MASTER 
                           WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL 
                           ORDER BY PART_NO";

             var cmd = new SqlCommand(sql, con);
            try
            {
                con.Open();
                 var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);

                ddlPartNoName.DataSource = dt;
                ddlPartNoName.DataTextField = "PART_NO";   // or "PART_NO + ' - ' + PART_NAME"
                ddlPartNoName.DataValueField = "PART_NO";
                ddlPartNoName.DataBind();

                ddlPartNoName.Items.Insert(0, new ListItem("-- Select Part --", ""));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void LoadPartTypes()
        {
             var con = new SqlConnection(connStr);
            string sql = "SELECT DISTINCT [type] FROM PART_MASTER WHERE [type] IS NOT NULL ORDER BY [type]";

             var cmd = new SqlCommand(sql, con);
            try
            {
                con.Open();
                 var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);

                ddlparttype.DataSource = dt;
                ddlparttype.DataTextField = "type";
                ddlparttype.DataValueField = "type";
                ddlparttype.DataBind();

                ddlparttype.Items.Insert(0, new ListItem("-- Select Type --", ""));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string CurrentTransactionType = ddlTransactionType.SelectedValue;
            string connStringName = (CurrentTransactionType == "Purchase") ? "strcon" : "strcon7";
            string connectionString = ConfigurationManager.ConnectionStrings[connStringName].ConnectionString;

            var selectedCompanies = ddlcomidname.GetSelectedValues().ToList();

            string sql = @"
SELECT 
    h.DB_CR_NO,
    h.DB_CR_DATE,
    h.COMP_ID,
    h.COMP_NAME,
    d.HSN_CODE,
    d.QTY,
    d.NEW_RATE,
    d.SGST_PER,
    d.CGST_PER,
    d.IGST_PER,
    d.SGST_RATE,
    d.CGST_RATE,
    d.IGST_RATE,
    d.TOTAL_PRICE,
    h.FREIGHT_AMOUNT,
    h.MANPOWER_AMOUNT,
d.PART_NO,
d.PART_NAME
FROM DB_CR_NOTE h
INNER JOIN DB_CR_NOTE_DETAILS d 
    ON h.DB_CR_NO = d.DB_CR_NO
WHERE h.NOTE_TYPE LIKE @NoteType";

            var cmdParams = new List<SqlParameter>
    {
        new SqlParameter("@NoteType", "%" + CurrentTransactionType + "%")
    };

            // Company filter
            if (selectedCompanies.Any())
            {
                sql += " AND h.COMP_ID IN (" + string.Join(",", selectedCompanies.Select((_, i) => "@C" + i)) + ")";

                for (int i = 0; i < selectedCompanies.Count; i++)
                {
                    cmdParams.Add(new SqlParameter("@C" + i, selectedCompanies[i]));
                }
            }

            // Part No filter
            if (!string.IsNullOrWhiteSpace(ddlPartNoName.SelectedValue))
            {
                sql += " AND d.PART_NO = @PartNo";
                cmdParams.Add(new SqlParameter("@PartNo", ddlPartNoName.SelectedValue));
            }

            // Part Type filter
            if (!string.IsNullOrWhiteSpace(ddlparttype.SelectedValue))
            {
                sql += @" AND EXISTS (
                    SELECT 1 
                    FROM PART_MASTER pm 
                    WHERE pm.PART_NO = d.PART_NO 
                    AND pm.[type] = @PartType)";
                cmdParams.Add(new SqlParameter("@PartType", ddlparttype.SelectedValue));
            }

            // Date filter
            if (DateTime.TryParse(txtFromDate.Text, out DateTime from) &&
                DateTime.TryParse(txtToDate.Text, out DateTime to))
            {
                sql += " AND h.DB_CR_DATE BETWEEN @From AND @To";
                cmdParams.Add(new SqlParameter("@From", from.Date));
                cmdParams.Add(new SqlParameter("@To", to.Date.AddDays(1).AddTicks(-1)));
            }

            sql += " ORDER BY h.DB_CR_NO";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (cmdParams.Count > 0)
                    cmd.Parameters.AddRange(cmdParams.ToArray());

                try
                {
                    con.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        GridDetail.ShowHeaderWhenEmpty = true;
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();

                        GridViewRow row = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Normal);
                        TableCell cell = new TableCell();
                        cell.ColumnSpan = GridDetail.Columns.Count;
                        cell.Text = "No Records Found";
                        cell.HorizontalAlign = HorizontalAlign.Center;

                        row.Cells.Add(cell);
                        GridDetail.Controls[0].Controls.Add(row);
                    }

                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                    lbalert.Text = "Error: " + ex.Message;

                    GridDetail.DataSource = null;
                    GridDetail.DataBind();
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Path);
        }
    }

    // Optional helper extension (add to a static class if you want)
    public static class ListBoxExtensions
    {
        public static List<string> GetSelectedValues(this ListBox lb)
        {
            return lb.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Value).ToList();
        }
    }
}