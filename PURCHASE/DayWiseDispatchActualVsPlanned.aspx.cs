using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Globalization;

namespace IERP
{
    public partial class DayWiseDispatchActualVsPlanned : System.Web.UI.Page
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        string connectionString7 = System.Configuration.ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
                Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
            {
                ddlPageSize.SelectedValue = "10";
                lbalert.Text = "";
                lbusername.Text = Session["Username"]?.ToString() ?? "User";
                BindYearDropdown();
                BindCompanyDropdown();
                BindPartNoDropdown();
                GridView1.Visible = false;
                lblTotalPlannedQty.Text = "";
                lblTotalActualQty.Text = "";
                lblTotalPlannedValue.Text = "";
                lblTotalActualValue.Text = "";
                lblTotalPlannedPercent.Text = "";
                lblTotalActualPercent.Text = "";
            }
        }

        // ─────────────────────────────────────────────
        //  DROPDOWNS
        // ─────────────────────────────────────────────

        private void BindYearDropdown()
        {
            int currentYear = DateTime.Now.Year;
            ddlYear.Items.Clear();
            ddlYear.Items.Add(new ListItem("Select Year", "0"));
            for (int year = 2000; year <= currentYear + 5; year++)
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            ddlYear.SelectedValue = currentYear.ToString();
        }

        private void BindCompanyDropdown()
        {
            try
            {
                DataTable dt = new DataTable();
                // COMPANY NAME comes from ACTUAL_AND_PLANNED.CUSTOMER_NAME
                // which equals INVOICE.COMP_NAME
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT DISTINCT CUSTOMER_NAME AS COMP_NAME
                        FROM   [ACTUAL_AND_PLANNED]
                        WHERE  CUSTOMER_NAME IS NOT NULL AND CUSTOMER_NAME <> ''
                        ORDER BY CUSTOMER_NAME";
                    new SqlDataAdapter(new SqlCommand(query, con)).Fill(dt);
                }
                ddlCompany.DataSource = dt;
                ddlCompany.DataTextField = "COMP_NAME";
                ddlCompany.DataValueField = "COMP_NAME";
                ddlCompany.DataBind();
                ddlCompany.Items.Insert(0, new ListItem("Select Company", ""));
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error loading Company dropdown: " + ex.Message;
            }
        }

        private void BindPartNoDropdown()
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    //string query = @"
                    //    SELECT DISTINCT PART_NO FROM [ACTUAL_AND_PLANNED] where 
                    //    ORDER BY PART_NO";
                    //new SqlDataAdapter(new SqlCommand(query, con)).Fill(dt);
                    string query = @"
                        SELECT DISTINCT A.PART_NO
                        FROM ACTUAL_AND_PLANNED A
                        INNER JOIN PART_MASTER P ON P.PART_NO = A.PART_NO
                        WHERE P.TYPE = 'FINISHED GOODS'";
                    new SqlDataAdapter(new SqlCommand(query, con)).Fill(dt);
                }
                ddlPartNo.DataSource = dt;
                ddlPartNo.DataTextField = "PART_NO";
                ddlPartNo.DataValueField = "PART_NO";
                ddlPartNo.DataBind();
                ddlPartNo.Items.Insert(0, new ListItem("Select Part No", ""));
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error loading Part No dropdown: " + ex.Message;
            }
        }

        // ─────────────────────────────────────────────
        //  EXPORT
        // ─────────────────────────────────────────────

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (ViewState["ExportData"] == null)
            {
                lbalert.Text = "Please load data before exporting.";
                return;
            }
            DataTable dt = ViewState["ExportData"] as DataTable;

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=DayWiseReport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("COMPANY\tPART NO\tPART NAME\tUOM\tPLANNED\tACTUAL\n");
            foreach (DataRow row in dt.Rows)
            {
                sb.Append(row["COMP_NAME"].ToString() + "\t" +
                          row["PART_NO"].ToString() + "\t" +
                          row["PART_NAME"].ToString() + "\t" +
                          row["UOM"].ToString() + "\t" +
                          row["TotalPlanned"].ToString() + "\t" +
                          row["TotalActual"].ToString() + "\n");
            }
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        // ─────────────────────────────────────────────
        //  ROW DATA BOUND
        // ─────────────────────────────────────────────

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool empty = true;
                foreach (TableCell cell in e.Row.Cells)
                {
                    if (!string.IsNullOrWhiteSpace(cell.Text) && cell.Text != "&nbsp;")
                    { empty = false; break; }
                }
                if (empty)
                {
                    e.Row.Cells.Clear();
                    TableCell cell = new TableCell
                    {
                        ColumnSpan = GridView1.Columns.Count,
                        Text = "No Records Found",
                        HorizontalAlign = HorizontalAlign.Center,
                        ForeColor = System.Drawing.Color.Red,
                        Font = { Bold = true }
                    };
                    e.Row.Cells.Add(cell);
                }
            }
        }

        // ─────────────────────────────────────────────
        //  LOAD / SEARCH BUTTON
        // ─────────────────────────────────────────────

        //        protected void Load_Click(object sender, EventArgs e)
        //        {
        //            lbalert.Text = "";
        //            GridView1.Visible = false;

        //            if (ddlYear.SelectedValue == "0" || ddlMonth.SelectedValue == "0")
        //            {
        //                lbalert.Text = "Please select year and month.";
        //                return;
        //            }

        //            int year = int.Parse(ddlYear.SelectedValue);
        //            int month = int.Parse(ddlMonth.SelectedValue);
        //            string company = ddlCompany.SelectedValue;  // "" = All  (this is CUSTOMER_NAME / COMP_NAME)
        //            string partNo = ddlPartNo.SelectedValue;   // "" = All

        //            int totalDays = DateTime.DaysInMonth(year, month);
        //            DateTime monthStart = new DateTime(year, month, 1);
        //            DateTime monthEnd = new DateTime(year, month, totalDays);

        //            DateTime today = DateTime.Today;
        //            DateTime tillDateEnd;
        //            if (year == today.Year && month == today.Month) tillDateEnd = today;
        //            else if (monthEnd < today) tillDateEnd = monthEnd;
        //            else tillDateEnd = monthStart.AddDays(-1);
        //            //else tillDateEnd = monthEnd;
        //            try
        //            {
        //                // ══════════════════════════════════════════════════════════════
        //                //  1. PLANNED  (day-wise)
        //                //     KEY JOIN:  ap.CUSTOMER_NAME  = COMP_NAME (company filter)
        //                //                ap.PART_NO used directly  – no cross-table join needed
        //                // ══════════════════════════════════════════════════════════════
        //                DataTable dtPlanned = new DataTable();
        //                using (SqlConnection con = new SqlConnection(connectionString))
        //                {
        //                    string q = @"
        //                        SELECT
        //                            ap.PART_NO,
        //                            ap.CUSTOMER_NAME                  AS COMP_NAME,
        //                            DAY(ap.[TIMESTAMP])               AS DayOfMonth,
        //                            SUM(ISNULL(ap.REVISION_PLAN, ISNULL(ap.PPC_PLAN, 0)))  AS PlannedQty 
        //                        FROM [ACTUAL_AND_PLANNED] ap
        // INNER JOIN PART_MASTER pm ON pm.PART_NO = ap.PART_NO
        //                        WHERE YEAR(ap.[TIMESTAMP])  = @year
        //                          AND MONTH(ap.[TIMESTAMP]) = @month
        //AND pm.TYPE = 'FINISHED GOODS'";

        //                    if (!string.IsNullOrEmpty(partNo)) q += " AND ap.PART_NO       = @partNo";
        //                    if (!string.IsNullOrEmpty(company)) q += " AND ap.CUSTOMER_NAME = @company";

        //                    q += " GROUP BY ap.PART_NO, ap.CUSTOMER_NAME, DAY(ap.[TIMESTAMP])";

        //                    var cmd = new SqlCommand(q, con);
        //                    cmd.Parameters.AddWithValue("@year", year);
        //                    cmd.Parameters.AddWithValue("@month", month);
        //                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
        //                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

        //                    new SqlDataAdapter(cmd).Fill(dtPlanned);
        //                }

        //                // ══════════════════════════════════════════════════════════════
        //                //  2. ACTUAL  (day-wise)
        //                //     KEY JOIN:  MULTI_PART_DETAILS.INVOICE_NO = INVOICE.S_INVOICE_NO
        //                //                INVOICE.COMP_NAME  = ACTUAL_AND_PLANNED.CUSTOMER_NAME
        //                //     So: join INVOICE to get COMP_NAME, then filter by it
        //                // ══════════════════════════════════════════════════════════════
        //                DataTable dtActual = new DataTable();
        //                using (SqlConnection con = new SqlConnection(connectionString7))
        //                {
        //                    string q = @"
        //                        SELECT
        //                            mpd.PART_NO,
        //                            i.COMP_NAME,
        //                            DAY(mpd.INVOICE_DATE)                       AS DayOfMonth,
        //                            SUM(CAST(mpd.Qty AS DECIMAL(18,2)))         AS ActualQty
        //                        FROM [MULTI_PART_DETAILS] mpd
        //                        INNER JOIN [INVOICE] i ON mpd.INVOICE_NO = i.S_INVOICE_NO
        // INNER JOIN PART_MASTER pm
        //            ON pm.PART_NO = mpd.PART_NO
        //                        WHERE YEAR(mpd.INVOICE_DATE)  = @year
        //                          AND MONTH(mpd.INVOICE_DATE) = @month
        //AND pm.PART_TYPE = 'FINISHED GOODS'";

        //                    if (!string.IsNullOrEmpty(partNo)) q += " AND mpd.PART_NO  = @partNo";
        //                    if (!string.IsNullOrEmpty(company)) q += " AND i.COMP_NAME  = @company";

        //                    q += " GROUP BY mpd.PART_NO, i.COMP_NAME, DAY(mpd.INVOICE_DATE)";

        //                    var cmd = new SqlCommand(q, con);
        //                    cmd.Parameters.AddWithValue("@year", year);
        //                    cmd.Parameters.AddWithValue("@month", month);
        //                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
        //                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

        //                    new SqlDataAdapter(cmd).Fill(dtActual);
        //                }

        //                // ══════════════════════════════════════════════════════════════
        //                //  3. MONTH R0 / R1 TOTALS
        //                //     CUSTOMER_NAME from ACTUAL_AND_PLANNED = COMP_NAME
        //                // ══════════════════════════════════════════════════════════════
        //                DataTable dtMonthPlan = new DataTable();
        //                using (SqlConnection con = new SqlConnection(connectionString))
        //                {
        //                    string q = @"
        //                        SELECT
        //                            ap.PART_NO,
        //                            ap.CUSTOMER_NAME                                              AS COMP_NAME,
        //                            SUM(ISNULL(ap.PPC_PLAN, 0))                                  AS R0,
        //                            SUM(ISNULL(ap.REVISION_PLAN, ISNULL(ap.PPC_PLAN, 0)))        AS R1
        //                        FROM [ACTUAL_AND_PLANNED] ap
        //INNER JOIN PART_MASTER pm ON pm.PART_NO = ap.PART_NO
        //                        WHERE YEAR(ap.[TIMESTAMP])  = @year
        //                          AND MONTH(ap.[TIMESTAMP]) = @month
        //AND pm.TYPE = 'FINISHED GOODS'";

        //                    if (!string.IsNullOrEmpty(partNo)) q += " AND ap.PART_NO       = @partNo";
        //                    if (!string.IsNullOrEmpty(company)) q += " AND ap.CUSTOMER_NAME = @company";

        //                    q += " GROUP BY ap.PART_NO, ap.CUSTOMER_NAME";

        //                    var cmd = new SqlCommand(q, con);
        //                    cmd.Parameters.AddWithValue("@year", year);
        //                    cmd.Parameters.AddWithValue("@month", month);
        //                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
        //                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

        //                    new SqlDataAdapter(cmd).Fill(dtMonthPlan);
        //                }

        //                // ══════════════════════════════════════════════════════════════
        //                //  4. TILL DATE REQUIREMENT
        //                // ══════════════════════════════════════════════════════════════
        //                DataTable dtTillReq = new DataTable();
        //                using (SqlConnection con = new SqlConnection(connectionString))
        //                {
        //                    string q = @"
        //                        SELECT
        //                            ap.PART_NO,
        //                            ap.CUSTOMER_NAME                                              AS COMP_NAME,
        //                            SUM(ISNULL(ap.REVISION_PLAN, ISNULL(ap.PPC_PLAN, 0)))        AS TillDateRequirement
        //                        FROM [ACTUAL_AND_PLANNED] ap
        //INNER JOIN PART_MASTER pm ON pm.PART_NO = ap.PART_NO
        //                        WHERE ap.[TIMESTAMP] >= @monthStart
        //                          AND ap.[TIMESTAMP] <  DATEADD(DAY, 1, @tillDateEnd)
        //AND pm.TYPE = 'FINISHED GOODS'";

        //                    if (!string.IsNullOrEmpty(partNo)) q += " AND ap.PART_NO       = @partNo";
        //                    if (!string.IsNullOrEmpty(company)) q += " AND ap.CUSTOMER_NAME = @company";

        //                    q += " GROUP BY ap.PART_NO, ap.CUSTOMER_NAME";

        //                    var cmd = new SqlCommand(q, con);
        //                    cmd.Parameters.AddWithValue("@monthStart", monthStart);
        //                    cmd.Parameters.AddWithValue("@tillDateEnd", tillDateEnd);
        //                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
        //                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

        //                    new SqlDataAdapter(cmd).Fill(dtTillReq);
        //                }

        //                // ══════════════════════════════════════════════════════════════
        //                //  5. TILL DATE DISPATCH  (strcon7)
        //                //     INVOICE.COMP_NAME = CUSTOMER_NAME
        //                // ══════════════════════════════════════════════════════════════
        //                DataTable dtTillDispatch = new DataTable();
        //                using (SqlConnection con = new SqlConnection(connectionString7))
        //                {
        //                    string q = @"
        //                        SELECT
        //                            mpd.PART_NO,
        //                            i.COMP_NAME,
        //                            SUM(CAST(mpd.Qty AS DECIMAL(18,2)))  AS TillDateDispatch
        //                        FROM [MULTI_PART_DETAILS] mpd
        //                        INNER JOIN [INVOICE] i ON mpd.INVOICE_NO = i.S_INVOICE_NO
        //INNER JOIN PART_MASTER pm
        //            ON pm.PART_NO = mpd.PART_NO
        //                        WHERE mpd.INVOICE_DATE >= @monthStart
        //                          AND mpd.INVOICE_DATE <  DATEADD(DAY, 1, @tillDateEnd)
        //AND pm.PART_TYPE = 'FINISHED GOODS'";


        //                    if (!string.IsNullOrEmpty(partNo)) q += " AND mpd.PART_NO  = @partNo";
        //                    if (!string.IsNullOrEmpty(company)) q += " AND i.COMP_NAME  = @company";

        //                    q += " GROUP BY mpd.PART_NO, i.COMP_NAME";

        //                    var cmd = new SqlCommand(q, con);
        //                    cmd.Parameters.AddWithValue("@monthStart", monthStart);
        //                    cmd.Parameters.AddWithValue("@tillDateEnd", tillDateEnd);
        //                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
        //                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

        //                    new SqlDataAdapter(cmd).Fill(dtTillDispatch);
        //                }

        //                // ══════════════════════════════════════════════════════════════
        //                //  6. PART MASTER
        //                // ══════════════════════════════════════════════════════════════
        //                DataTable dtPartNames = new DataTable();
        //                using (SqlConnection con = new SqlConnection(connectionString))
        //                {
        //                    new SqlDataAdapter(
        //                        new SqlCommand("SELECT PART_NO, PART_NAME, UOM FROM [PART_MASTER]", con)
        //                    ).Fill(dtPartNames);
        //                }

        //                // ══════════════════════════════════════════════════════════════
        //                //  7. MERGE  – unique (COMP_NAME, PART_NO) keys
        //                //     COMP_NAME here  = ACTUAL_AND_PLANNED.CUSTOMER_NAME
        //                //                     = INVOICE.COMP_NAME
        //                // ══════════════════════════════════════════════════════════════
        //                DataTable dtMerged = new DataTable();
        //                dtMerged.Columns.Add("COMP_NAME", typeof(string));
        //                dtMerged.Columns.Add("PART_NO", typeof(string));
        //                dtMerged.Columns.Add("PART_NAME", typeof(string));
        //                dtMerged.Columns.Add("UOM", typeof(string));
        //                dtMerged.Columns.Add("R0", typeof(decimal));
        //                dtMerged.Columns.Add("R1", typeof(decimal));
        //                dtMerged.Columns.Add("TotalDispatch", typeof(decimal));
        //                dtMerged.Columns.Add("TotalDispatchPercentage", typeof(decimal));
        //                dtMerged.Columns.Add("MonthBacklog", typeof(decimal));
        //                dtMerged.Columns.Add("TillDateRequirement", typeof(decimal));
        //                dtMerged.Columns.Add("TillDateDispatch", typeof(decimal));
        //                dtMerged.Columns.Add("TillDatePercentage", typeof(decimal));
        //                dtMerged.Columns.Add("TillDateBacklog", typeof(decimal));
        //                dtMerged.Columns.Add("TotalPlanned", typeof(decimal));
        //                dtMerged.Columns.Add("TotalActual", typeof(decimal));

        //                // Unique (COMP_NAME, PART_NO) from all 5 datasets
        //                var allKeys = dtPlanned.AsEnumerable()
        //                    .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() })
        //                    .Union(dtActual.AsEnumerable()
        //                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
        //                    .Union(dtMonthPlan.AsEnumerable()
        //                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
        //                    .Union(dtTillReq.AsEnumerable()
        //                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
        //                    .Union(dtTillDispatch.AsEnumerable()
        //                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
        //                    .Distinct()
        //                    .ToList();

        //                foreach (var key in allKeys)
        //                {
        //                    string kComp = key.Comp ?? "";
        //                    string kPart = key.Part ?? "";

        //                    DataRow newRow = dtMerged.NewRow();
        //                    newRow["COMP_NAME"] = kComp;
        //                    newRow["PART_NO"] = kPart;

        //                    // Part master lookup
        //                    var nameRow = dtPartNames.AsEnumerable()
        //                        .FirstOrDefault(r => r["PART_NO"].ToString().Trim()
        //                            .Equals(kPart.Trim(), StringComparison.OrdinalIgnoreCase));
        //                    newRow["PART_NAME"] = nameRow != null ? nameRow["PART_NAME"].ToString() : "";
        //                    newRow["UOM"] = nameRow != null ? nameRow["UOM"].ToString() : "";

        //                    // Match helper – COMP_NAME + PART_NO (case-insensitive)
        //                    bool Match(DataRow r)
        //                        => r["PART_NO"].ToString().Trim().Equals(kPart.Trim(), StringComparison.OrdinalIgnoreCase)
        //                        && (r["COMP_NAME"].ToString() ?? "").Equals(kComp, StringComparison.OrdinalIgnoreCase);

        //                    decimal r0 = dtMonthPlan.AsEnumerable().Where(Match)
        //                                    .Sum(r => Convert.ToDecimal(r["R0"]));
        //                    decimal r1 = dtMonthPlan.AsEnumerable().Where(Match)
        //                                    .Sum(r => Convert.ToDecimal(r["R1"]));
        //                    decimal totalDispatch = dtActual.AsEnumerable().Where(Match)
        //                                    .Sum(r => Convert.ToDecimal(r["ActualQty"]));
        //                    decimal tillDateRequirement = dtTillReq.AsEnumerable().Where(Match)
        //                                    .Sum(r => Convert.ToDecimal(r["TillDateRequirement"]));
        //                    decimal tillDateDispatch = dtTillDispatch.AsEnumerable().Where(Match)
        //                                    .Sum(r => Convert.ToDecimal(r["TillDateDispatch"]));
        //                    decimal totalPlanned = dtPlanned.AsEnumerable().Where(Match)
        //                                    .Sum(r => Convert.ToDecimal(r["PlannedQty"]));

        //                    decimal totalDispatchPct = r1 > 0 ? (totalDispatch / r1) * 100 : 0;
        //                    decimal monthBacklog = r1 - totalDispatch;
        //                    decimal tillDatePct = tillDateRequirement > 0 ? (tillDateDispatch / tillDateRequirement) * 100 : 0;
        //                    decimal tillDateBacklog = tillDateRequirement - tillDateDispatch;

        //                    newRow["R0"] = r0;
        //                    newRow["R1"] = r1;
        //                    newRow["TotalDispatch"] = totalDispatch;
        //                    newRow["TotalDispatchPercentage"] = totalDispatchPct;
        //                    newRow["MonthBacklog"] = monthBacklog;
        //                    newRow["TillDateRequirement"] = tillDateRequirement;
        //                    newRow["TillDateDispatch"] = tillDateDispatch;
        //                    newRow["TillDatePercentage"] = tillDatePct;
        //                    newRow["TillDateBacklog"] = tillDateBacklog;
        //                    newRow["TotalPlanned"] = totalPlanned;
        //                    newRow["TotalActual"] = totalDispatch;

        //                    dtMerged.Rows.Add(newRow);
        //                }

        //                // ══════════════════════════════════════════════════════════════
        //                //  8. BUILD GRIDVIEW COLUMNS
        //                // ══════════════════════════════════════════════════════════════
        //                GridView1.Columns.Clear();

        //                GridView1.Columns.Add(new BoundField { HeaderText = "COMPANY", DataField = "COMP_NAME" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "PART NO", DataField = "PART_NO" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "PART NAME", DataField = "PART_NAME" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "UOM", DataField = "UOM" });

        //                var totalCol = new TemplateField { HeaderText = "TOTAL" };
        //                totalCol.ItemStyle.CssClass = "split-cell";
        //                totalCol.ItemStyle.Width = Unit.Pixel(70);
        //                totalCol.ItemTemplate = new PerDayTemplate.TotalTemplate();
        //                GridView1.Columns.Add(totalCol);

        //                var pctCol = new TemplateField { HeaderText = "%" };
        //                pctCol.ItemStyle.CssClass = "split-cell";
        //                pctCol.ItemStyle.Width = Unit.Pixel(70);
        //                pctCol.ItemTemplate = new PerDayTemplate.PercentageTemplate();
        //                GridView1.Columns.Add(pctCol);

        //                GridView1.Columns.Add(new BoundField { HeaderText = "R0", DataField = "R0", DataFormatString = "{0:0.##}" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "R1", DataField = "R1", DataFormatString = "{0:0.##}" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "Total Dispatch", DataField = "TotalDispatch", DataFormatString = "{0:0.##}" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "Total Dispatch (%)", DataField = "TotalDispatchPercentage", DataFormatString = "{0:0.##}%" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "Month Backlog", DataField = "MonthBacklog", DataFormatString = "{0:0.##}" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Requirement", DataField = "TillDateRequirement", DataFormatString = "{0:0.##}" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Dispatch", DataField = "TillDateDispatch", DataFormatString = "{0:0.##}" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "%", DataField = "TillDatePercentage", DataFormatString = "{0:0.##}%" });
        //                GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Backlog", DataField = "TillDateBacklog", DataFormatString = "{0:0.##}" });

        //                // Day columns
        //                for (int day = 1; day <= totalDays; day++)
        //                {
        //                    var tf = new TemplateField { HeaderText = day.ToString("D2") };
        //                    tf.ItemStyle.CssClass = "split-cell";
        //                    tf.ItemStyle.Width = Unit.Pixel(60);
        //                    tf.ItemStyle.Height = Unit.Pixel(40);
        //                    tf.ItemTemplate = new PerDayTemplate(day, dtPlanned, dtActual, totalDays);
        //                    GridView1.Columns.Add(tf);
        //                }

        //                GridView1.DataSource = dtMerged;
        //                GridView1.DataBind();
        //                //GridView1.HeaderRow.Cells[8].Text = "Total<br/>Dispatch";
        //                //GridView1.HeaderRow.Cells[9].Text = "Total<br/>Dispatch (%)";
        //                //GridView1.HeaderRow.Cells[10].Text = "Month<br/>Backlog";
        //                //GridView1.HeaderRow.Cells[11].Text = "Till Date<br/>Requirement";
        //                //GridView1.HeaderRow.Cells[12].Text = "Till Date<br/>Dispatch";
        //                //GridView1.HeaderRow.Cells[14].Text = "Till Date<br/>Backlog";
        //                //GridView1.Visible = true;
        //                //ViewState["ExportData"] = dtMerged;

        //                // ── Safe header cell updates ──────────────────────────────────────
        //                if (GridView1.HeaderRow != null && GridView1.HeaderRow.Cells.Count > 14)
        //                {
        //                    GridView1.HeaderRow.Cells[8].Text = "Total<br/>Dispatch";
        //                    GridView1.HeaderRow.Cells[9].Text = "Total<br/>Dispatch (%)";
        //                    GridView1.HeaderRow.Cells[10].Text = "Month<br/>Backlog";
        //                    GridView1.HeaderRow.Cells[11].Text = "Till Date<br/>Requirement";
        //                    GridView1.HeaderRow.Cells[12].Text = "Till Date<br/>Dispatch";
        //                    GridView1.HeaderRow.Cells[14].Text = "Till Date<br/>Backlog";
        //                }
        //                else
        //                {
        //                    lbalert.Text = "No records found.";
        //                    GridView1.Visible = false;
        //                    return;
        //                }
        //                GridView1.Visible = true;
        //                ViewState["ExportData"] = dtMerged;
        //                // ══════════════════════════════════════════════════════════════
        //                //  9. SUMMARY LABELS
        //                // ══════════════════════════════════════════════════════════════
        //                decimal totalPlannedQty = dtMerged.AsEnumerable().Sum(r => Convert.ToDecimal(r["R0"]));
        //                decimal totalActualQty = dtMerged.AsEnumerable().Sum(r => Convert.ToDecimal(r["TotalDispatch"]));

        //                lblTotalPlannedQty.Text = totalPlannedQty.ToString("N0");
        //                lblTotalActualQty.Text = totalActualQty.ToString("N0");

        //                decimal totalPlannedPct = totalPlannedQty > 0 ? 100 : 0;
        //                decimal totalActualPct = totalPlannedQty > 0 ? (totalActualQty / totalPlannedQty) * 100 : 0;

        //                lblTotalPlannedPercent.Text = totalPlannedPct.ToString("N2") + "%";
        //                lblTotalActualPercent.Text = totalActualPct.ToString("N2") + "%";

        //                // Planned Value
        //                decimal totalPlannedValue = 0;
        //                try
        //                {
        //                    using (SqlConnection con = new SqlConnection(connectionString))
        //                    {
        //                        string qv = @"
        //                            SELECT SUM(ISNULL(ap.PPC_PLAN, 0) * ISNULL(pm.BASIC, 0)) AS PlannedValue
        //                            FROM   [ACTUAL_AND_PLANNED] ap
        //                            LEFT JOIN [PART_MASTER] pm ON ap.PART_NO = pm.PART_NO
        //                            WHERE YEAR(ap.[TIMESTAMP])  = @year
        //                              AND MONTH(ap.[TIMESTAMP]) = @month";

        //                        if (!string.IsNullOrEmpty(partNo)) qv += " AND ap.PART_NO       = @partNo";
        //                        if (!string.IsNullOrEmpty(company)) qv += " AND ap.CUSTOMER_NAME = @company";

        //                        var cmd = new SqlCommand(qv, con);
        //                        cmd.Parameters.AddWithValue("@year", year);
        //                        cmd.Parameters.AddWithValue("@month", month);
        //                        if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
        //                        if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

        //                        con.Open();
        //                        object res = cmd.ExecuteScalar();
        //                        totalPlannedValue = (res != null && res != DBNull.Value) ? Convert.ToDecimal(res) : 0;
        //                    }
        //                }
        //                catch { totalPlannedValue = 0; }

        //                // Actual Value
        //                decimal totalActualValue = 0;
        //                try
        //                {
        //                    using (SqlConnection con = new SqlConnection(connectionString7))
        //                    {
        //                        string qv = @"
        //                            SELECT SUM(CAST(mpd.TOTAL_PRICE AS DECIMAL(18,2))) AS ActualValue
        //                            FROM   [MULTI_PART_DETAILS] mpd
        //                            INNER JOIN [INVOICE] i ON mpd.INVOICE_NO = i.S_INVOICE_NO
        //                            WHERE YEAR(mpd.INVOICE_DATE)  = @year
        //                              AND MONTH(mpd.INVOICE_DATE) = @month";

        //                        if (!string.IsNullOrEmpty(partNo)) qv += " AND mpd.PART_NO = @partNo";
        //                        if (!string.IsNullOrEmpty(company)) qv += " AND i.COMP_NAME = @company";

        //                        var cmd = new SqlCommand(qv, con);
        //                        cmd.Parameters.AddWithValue("@year", year);
        //                        cmd.Parameters.AddWithValue("@month", month);
        //                        if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
        //                        if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

        //                        con.Open();
        //                        object res = cmd.ExecuteScalar();
        //                        totalActualValue = (res != null && res != DBNull.Value) ? Convert.ToDecimal(res) : 0;
        //                    }
        //                }
        //                catch { totalActualValue = 0; }

        //                lblTotalPlannedValue.Text = totalPlannedValue.ToString("N2");
        //                lblTotalActualValue.Text = totalActualValue.ToString("N2");

        //                GridView1.UseAccessibleHeader = true;
        //                if (GridView1.HeaderRow != null)
        //                    GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;

        //                ScriptManager.RegisterStartupScript(this, GetType(), "dt", "initGrid();", true);
        //            }
        //            catch (Exception ex)
        //            {
        //                lbalert.Text = "Error: " + ex.Message;
        //            }
        //        }

        // ---------- state ----------
        public int CurrentPage
        {
            get { return ViewState["CurrentPage"] == null ? 0 : (int)ViewState["CurrentPage"]; }
            set { ViewState["CurrentPage"] = value; }
        }

        public int PageSizeRows
        {
            get
            {
                int v;
                return (int.TryParse(ddlPageSize.SelectedValue, out v) && v > 0) ? v : 1000000;   // All
            }
        }

        // ---------- events ----------
        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e) { CurrentPage = 0; RenderGrid(); }
        protected void txtSearch_TextChanged(object sender, EventArgs e) { CurrentPage = 0; RenderGrid(); }

        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            CurrentPage = Convert.ToInt32(e.CommandArgument);
            RenderGrid();
        }

        // ---------- search filter ----------
        private static bool Has(object val, string s)
        {
            return Convert.ToString(val).IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private List<DataRow> GetFilteredRows(DataTable dt)
        {
            string s = txtSearch.Text.Trim();
            IEnumerable<DataRow> q = dt.AsEnumerable();
            if (s != "")
                q = q.Where(r => Has(r["COMP_NAME"], s) || Has(r["PART_NO"], s) || Has(r["PART_NAME"], s));
            return q.ToList();
        }

        // ---------- grid columns (same columns as before) ----------
        private void BuildColumns(int totalDays, DataTable dtPlanned, DataTable dtActual)
        {
            GridView1.Columns.Clear();

            GridView1.Columns.Add(new BoundField { HeaderText = "COMPANY", DataField = "COMP_NAME" });
            GridView1.Columns.Add(new BoundField { HeaderText = "PART NO", DataField = "PART_NO" });
            GridView1.Columns.Add(new BoundField { HeaderText = "PART NAME", DataField = "PART_NAME" });
            GridView1.Columns.Add(new BoundField { HeaderText = "UOM", DataField = "UOM" });

            var totalCol = new TemplateField { HeaderText = "TOTAL" };
            totalCol.ItemStyle.CssClass = "split-cell";
            totalCol.ItemStyle.Width = Unit.Pixel(70);
            totalCol.ItemTemplate = new PerDayTemplate.TotalTemplate();
            GridView1.Columns.Add(totalCol);

            var pctCol = new TemplateField { HeaderText = "%" };
            pctCol.ItemStyle.CssClass = "split-cell";
            pctCol.ItemStyle.Width = Unit.Pixel(70);
            pctCol.ItemTemplate = new PerDayTemplate.PercentageTemplate();
            GridView1.Columns.Add(pctCol);

            GridView1.Columns.Add(new BoundField { HeaderText = "R0", DataField = "R0", DataFormatString = "{0:0.##}" });
            GridView1.Columns.Add(new BoundField { HeaderText = "R1", DataField = "R1", DataFormatString = "{0:0.##}" });
            GridView1.Columns.Add(new BoundField { HeaderText = "Total Dispatch", DataField = "TotalDispatch", DataFormatString = "{0:0.##}" });
            GridView1.Columns.Add(new BoundField { HeaderText = "Total Dispatch (%)", DataField = "TotalDispatchPercentage", DataFormatString = "{0:0.##}%" });
            GridView1.Columns.Add(new BoundField { HeaderText = "Month Backlog", DataField = "MonthBacklog", DataFormatString = "{0:0.##}" });
            GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Requirement", DataField = "TillDateRequirement", DataFormatString = "{0:0.##}" });
            GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Dispatch", DataField = "TillDateDispatch", DataFormatString = "{0:0.##}" });
            GridView1.Columns.Add(new BoundField { HeaderText = "%", DataField = "TillDatePercentage", DataFormatString = "{0:0.##}%" });
            GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Backlog", DataField = "TillDateBacklog", DataFormatString = "{0:0.##}" });

            for (int day = 1; day <= totalDays; day++)
            {
                var tf = new TemplateField { HeaderText = day.ToString("D2") };
                tf.ItemStyle.CssClass = "split-cell";
                tf.ItemStyle.Width = Unit.Pixel(60);
                tf.ItemStyle.Height = Unit.Pixel(40);
                tf.ItemTemplate = new PerDayTemplate(day, dtPlanned, dtActual, totalDays);
                GridView1.Columns.Add(tf);
            }
        }

        // ---------- bind one page from the cached data ----------
        private void RenderGrid()
        {
            DataTable dtMerged = Session["DW_Merged"] as DataTable;
            DataTable dtPlanned = Session["DW_Planned"] as DataTable;
            DataTable dtActual = Session["DW_Actual"] as DataTable;

            if (dtMerged == null || dtPlanned == null || dtActual == null || Session["DW_Days"] == null)
            {
                GridView1.Visible = false;
                lbalert.Text = "Please click Search to load data.";
                return;
            }

            int totalDays = (int)Session["DW_Days"];
            BuildColumns(totalDays, dtPlanned, dtActual);

            List<DataRow> filtered = GetFilteredRows(dtMerged);
            int total = filtered.Count;
            int size = PageSizeRows;

            DataTable pageDt = dtMerged.Clone();
            foreach (DataRow r in filtered.Skip(CurrentPage * size).Take(size))
                pageDt.ImportRow(r);

            GridView1.DataSource = pageDt;
            GridView1.DataBind();

            if (GridView1.HeaderRow != null && GridView1.HeaderRow.Cells.Count > 14)
            {
                GridView1.HeaderRow.Cells[8].Text = "Total<br/>Dispatch";
                GridView1.HeaderRow.Cells[9].Text = "Total<br/>Dispatch (%)";
                GridView1.HeaderRow.Cells[10].Text = "Month<br/>Backlog";
                GridView1.HeaderRow.Cells[11].Text = "Till Date<br/>Requirement";
                GridView1.HeaderRow.Cells[12].Text = "Till Date<br/>Dispatch";
                GridView1.HeaderRow.Cells[14].Text = "Till Date<br/>Backlog";
                GridView1.UseAccessibleHeader = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
            }

            GridView1.Visible = true;
            BuildPager(total);
        }

        // ---------- pager: 1 2 3 4 5 ... last ----------
        private void BuildPager(int totalRows)
        {
            int size = PageSizeRows;
            int totalPages = (int)Math.Ceiling(totalRows / (double)size);

            int from = totalRows == 0 ? 0 : CurrentPage * size + 1;
            int to = Math.Min(totalRows, (CurrentPage + 1) * size);
            lblInfo.Text = "Showing " + from.ToString("N0") + " to " + to.ToString("N0") +
                           " of " + totalRows.ToString("N0") + " entries";

            DataTable p = new DataTable();
            p.Columns.Add("Text", typeof(string));
            p.Columns.Add("Page", typeof(int));
            p.Columns.Add("Enabled", typeof(bool));
            p.Columns.Add("Css", typeof(string));

            if (totalPages > 1)
            {
                p.Rows.Add("Previous", Math.Max(0, CurrentPage - 1), CurrentPage > 0, "");

                int start = Math.Max(0, Math.Min(CurrentPage - 2, totalPages - 5));
                int end = Math.Min(totalPages - 1, start + 4);

                if (start > 0)
                {
                    p.Rows.Add("1", 0, true, "");
                    if (start > 1) p.Rows.Add("...", 0, false, "ellipsis");
                }
                for (int i = start; i <= end; i++)
                    p.Rows.Add((i + 1).ToString(), i, i != CurrentPage, i == CurrentPage ? "active" : "");
                if (end < totalPages - 1)
                {
                    if (end < totalPages - 2) p.Rows.Add("...", 0, false, "ellipsis");
                    p.Rows.Add(totalPages.ToString(), totalPages - 1, true, "");
                }

                p.Rows.Add("Next", Math.Min(totalPages - 1, CurrentPage + 1), CurrentPage < totalPages - 1, "");
            }
            rptPager.DataSource = p;
            rptPager.DataBind();
        }

        // ---------- Export Excel (all rows for the current search, Plan / Actual per day) ----------
        protected void btnExcel_Click(object sender, EventArgs e)
        {
            DataTable dtMerged = Session["DW_Merged"] as DataTable;
            DataTable dtPlanned = Session["DW_Planned"] as DataTable;
            DataTable dtActual = Session["DW_Actual"] as DataTable;

            if (dtMerged == null || dtPlanned == null || dtActual == null || Session["DW_Days"] == null)
            {
                lbalert.Text = "Please load data before exporting.";
                return;
            }

            int totalDays = (int)Session["DW_Days"];
            string title = Session["DW_Title"] as string ?? "Day Wise Dispatch Report";
            CultureInfo inv = CultureInfo.InvariantCulture;

            Func<string, string, int, string> key = (c, p, d) =>
                (c ?? "").Trim().ToUpperInvariant() + "|" + (p ?? "").Trim().ToUpperInvariant() + "|" + d;

            var plan = new Dictionary<string, decimal>();
            foreach (DataRow r in dtPlanned.Rows)
            {
                string k = key(Convert.ToString(r["COMP_NAME"]), Convert.ToString(r["PART_NO"]), Convert.ToInt32(r["DayOfMonth"]));
                decimal v = Convert.ToDecimal(r["PlannedQty"]);
                plan[k] = plan.ContainsKey(k) ? plan[k] + v : v;
            }
            var act = new Dictionary<string, decimal>();
            foreach (DataRow r in dtActual.Rows)
            {
                string k = key(Convert.ToString(r["COMP_NAME"]), Convert.ToString(r["PART_NO"]), Convert.ToInt32(r["DayOfMonth"]));
                decimal v = Convert.ToDecimal(r["ActualQty"]);
                act[k] = act.ContainsKey(k) ? act[k] + v : v;
            }

            string[] fixedHeads = { "COMPANY", "PART NO", "PART NAME", "UOM", "TOTAL", "%", "R0", "R1",
        "Total Dispatch", "Total Dispatch (%)", "Month Backlog", "Till Date Requirement",
        "Till Date Dispatch", "%", "Till Date Backlog" };

            StringBuilder sb = new StringBuilder();
            sb.Append("<table border='1'>");
            sb.Append("<tr style='background:#005BAC;color:#fff;font-weight:bold'>");
            foreach (string h in fixedHeads) sb.Append("<th rowspan='2'>" + HttpUtility.HtmlEncode(h) + "</th>");
            for (int d = 1; d <= totalDays; d++) sb.Append("<th colspan='2'>" + d.ToString("D2") + "</th>");
            sb.Append("</tr><tr style='background:#005BAC;color:#fff;font-weight:bold'>");
            for (int d = 1; d <= totalDays; d++) sb.Append("<th>Plan</th><th>Actual</th>");
            sb.Append("</tr>");

            foreach (DataRow r in GetFilteredRows(dtMerged))
            {
                string comp = Convert.ToString(r["COMP_NAME"]);
                string part = Convert.ToString(r["PART_NO"]);
                decimal tp = Convert.ToDecimal(r["TotalPlanned"]);
                decimal ta = Convert.ToDecimal(r["TotalActual"]);
                decimal ppct = tp > 0 ? 100 : 0;
                decimal apct = tp > 0 ? (ta / tp) * 100 : 0;

                sb.Append("<tr>");
                sb.Append("<td>" + HttpUtility.HtmlEncode(comp) + "</td>");
                sb.Append("<td style='mso-number-format:\"\\@\"'>" + HttpUtility.HtmlEncode(part) + "</td>");
                sb.Append("<td>" + HttpUtility.HtmlEncode(Convert.ToString(r["PART_NAME"])) + "</td>");
                sb.Append("<td>" + HttpUtility.HtmlEncode(Convert.ToString(r["UOM"])) + "</td>");
                sb.Append("<td>" + tp.ToString("0.##", inv) + " / " + ta.ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + ppct.ToString("0.##", inv) + " / " + apct.ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["R0"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["R1"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["TotalDispatch"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["TotalDispatchPercentage"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["MonthBacklog"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["TillDateRequirement"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["TillDateDispatch"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["TillDatePercentage"]).ToString("0.##", inv) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["TillDateBacklog"]).ToString("0.##", inv) + "</td>");

                for (int d = 1; d <= totalDays; d++)
                {
                    string k = key(comp, part, d);
                    decimal pv = plan.ContainsKey(k) ? plan[k] : 0;
                    decimal av = act.ContainsKey(k) ? act[k] : 0;
                    sb.Append("<td>" + pv.ToString("0.##", inv) + "</td><td>" + av.ToString("0.##", inv) + "</td>");
                }
                sb.Append("</tr>");
            }
            sb.Append("</table>");

            string fileName = string.Concat(title.Split(Path.GetInvalidFileNameChars())) + ".xls";

            Response.Clear();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
            Response.Write("<html><head><meta charset='utf-8'></head><body>" + sb.ToString() + "</body></html>");
            Response.Flush();
            Response.End();
        }
        protected void Load_Click(object sender, EventArgs e)
        {
            lbalert.Text = "";
            GridView1.Visible = false;

            if (ddlYear.SelectedValue == "0" || ddlMonth.SelectedValue == "0")
            {
                lbalert.Text = "Please select year and month.";
                return;
            }

            int year = int.Parse(ddlYear.SelectedValue);
            int month = int.Parse(ddlMonth.SelectedValue);
            string company = ddlCompany.SelectedValue;  // "" = All  (this is CUSTOMER_NAME / COMP_NAME)
            string partNo = ddlPartNo.SelectedValue;   // "" = All

            int totalDays = DateTime.DaysInMonth(year, month);
            DateTime monthStart = new DateTime(year, month, 1);
            DateTime monthEnd = new DateTime(year, month, totalDays);

            DateTime today = DateTime.Today;
            DateTime tillDateEnd;
            if (year == today.Year && month == today.Month) tillDateEnd = today;
            else if (monthEnd < today) tillDateEnd = monthEnd;
            else tillDateEnd = monthStart.AddDays(-1);
            //else tillDateEnd = monthEnd;
            try
            {
                // ══════════════════════════════════════════════════════════════
                //  1. PLANNED  (day-wise)
                //     KEY JOIN:  ap.CUSTOMER_NAME  = COMP_NAME (company filter)
                //                ap.PART_NO used directly  – no cross-table join needed
                // ══════════════════════════════════════════════════════════════
                DataTable dtPlanned = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string q = @"
                        SELECT
                            ap.PART_NO,
                            ap.CUSTOMER_NAME                  AS COMP_NAME,
                            DAY(ap.[TIMESTAMP])               AS DayOfMonth,
                            SUM(ISNULL(ap.REVISION_PLAN, ISNULL(ap.PPC_PLAN, 0)))  AS PlannedQty 
                        FROM [ACTUAL_AND_PLANNED] ap
 
                        WHERE YEAR(ap.[TIMESTAMP])  = @year
                          AND MONTH(ap.[TIMESTAMP]) = @month
AND EXISTS (SELECT 1 FROM PART_MASTER pm
            WHERE pm.PART_NO = ap.PART_NO AND pm.TYPE = 'FINISHED GOODS')";

                    if (!string.IsNullOrEmpty(partNo)) q += " AND ap.PART_NO       = @partNo";
                    if (!string.IsNullOrEmpty(company)) q += " AND ap.CUSTOMER_NAME = @company";

                    q += " GROUP BY ap.PART_NO, ap.CUSTOMER_NAME, DAY(ap.[TIMESTAMP])";

                    var cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

                    new SqlDataAdapter(cmd).Fill(dtPlanned);
                }

                // ══════════════════════════════════════════════════════════════
                //  2. ACTUAL  (day-wise) - prevent duplicate JOIN multiplication
                //     KEY JOIN:  MULTI_PART_DETAILS.INVOICE_NO = INVOICE.S_INVOICE_NO
                //                INVOICE.COMP_NAME  = ACTUAL_AND_PLANNED.CUSTOMER_NAME
                //     So: join INVOICE to get COMP_NAME, then filter by it
                // ══════════════════════════════════════════════════════════════
                DataTable dtActual = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString7))
                {
                    string q = @"
                        SELECT
                            mpd.PART_NO,
                            i.COMP_NAME,
                            DAY(mpd.INVOICE_DATE)                       AS DayOfMonth,
                            SUM(CAST(mpd.Qty AS DECIMAL(18,2)))         AS ActualQty
                        FROM [MULTI_PART_DETAILS] mpd
                        INNER JOIN (
                            SELECT S_INVOICE_NO, MAX(COMP_NAME) AS COMP_NAME
                            FROM [INVOICE]
                            GROUP BY S_INVOICE_NO
                            HAVING COUNT(DISTINCT COMP_NAME) = 1
                        ) i ON mpd.INVOICE_NO = i.S_INVOICE_NO
 WHERE EXISTS (
                            SELECT 1 FROM PART_MASTER pm
                            WHERE pm.PART_NO = mpd.PART_NO
                              AND pm.PART_TYPE = 'FINISHED GOODS'
                        )
                          AND YEAR(mpd.INVOICE_DATE)  = @year
                          AND MONTH(mpd.INVOICE_DATE) = @month";

                    if (!string.IsNullOrEmpty(partNo)) q += " AND mpd.PART_NO  = @partNo";
                    if (!string.IsNullOrEmpty(company)) q += " AND i.COMP_NAME  = @company";

                    q += " GROUP BY mpd.PART_NO, i.COMP_NAME, DAY(mpd.INVOICE_DATE)";

                    var cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

                    new SqlDataAdapter(cmd).Fill(dtActual);
                }

                // ══════════════════════════════════════════════════════════════
                //  3. MONTH R0 / R1 TOTALS
                //     CUSTOMER_NAME from ACTUAL_AND_PLANNED = COMP_NAME
                // ══════════════════════════════════════════════════════════════
                DataTable dtMonthPlan = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string q = @"
                        SELECT
                            ap.PART_NO,
                            ap.CUSTOMER_NAME                                              AS COMP_NAME,
                            SUM(ISNULL(ap.PPC_PLAN, 0))                                  AS R0,
                            SUM(ISNULL(ap.REVISION_PLAN, ISNULL(ap.PPC_PLAN, 0)))        AS R1
                        FROM [ACTUAL_AND_PLANNED] ap

                        WHERE YEAR(ap.[TIMESTAMP])  = @year
                          AND MONTH(ap.[TIMESTAMP]) = @month
AND EXISTS (SELECT 1 FROM PART_MASTER pm
            WHERE pm.PART_NO = ap.PART_NO AND pm.TYPE = 'FINISHED GOODS')";

                    if (!string.IsNullOrEmpty(partNo)) q += " AND ap.PART_NO       = @partNo";
                    if (!string.IsNullOrEmpty(company)) q += " AND ap.CUSTOMER_NAME = @company";

                    q += " GROUP BY ap.PART_NO, ap.CUSTOMER_NAME";

                    var cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

                    new SqlDataAdapter(cmd).Fill(dtMonthPlan);
                }

                // ══════════════════════════════════════════════════════════════
                //  4. TILL DATE REQUIREMENT
                // ══════════════════════════════════════════════════════════════
                DataTable dtTillReq = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string q = @"
                        SELECT
                            ap.PART_NO,
                            ap.CUSTOMER_NAME                                              AS COMP_NAME,
                            SUM(ISNULL(ap.REVISION_PLAN, ISNULL(ap.PPC_PLAN, 0)))        AS TillDateRequirement
                        FROM [ACTUAL_AND_PLANNED] ap

                        WHERE ap.[TIMESTAMP] >= @monthStart
                          AND ap.[TIMESTAMP] <  DATEADD(DAY, 1, @tillDateEnd)
AND EXISTS (SELECT 1 FROM PART_MASTER pm
            WHERE pm.PART_NO = ap.PART_NO AND pm.TYPE = 'FINISHED GOODS')";

                    if (!string.IsNullOrEmpty(partNo)) q += " AND ap.PART_NO       = @partNo";
                    if (!string.IsNullOrEmpty(company)) q += " AND ap.CUSTOMER_NAME = @company";

                    q += " GROUP BY ap.PART_NO, ap.CUSTOMER_NAME";

                    var cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@monthStart", monthStart);
                    cmd.Parameters.AddWithValue("@tillDateEnd", tillDateEnd);
                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

                    new SqlDataAdapter(cmd).Fill(dtTillReq);
                }

                // ══════════════════════════════════════════════════════════════
                //  5. TILL DATE DISPATCH  (strcon7) - prevent duplicate JOIN multiplication
                //     INVOICE.COMP_NAME = CUSTOMER_NAME
                // ══════════════════════════════════════════════════════════════
                DataTable dtTillDispatch = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString7))
                {
                    string q = @"
                        SELECT
                            mpd.PART_NO,
                            i.COMP_NAME,
                            SUM(CAST(mpd.Qty AS DECIMAL(18,2)))  AS TillDateDispatch
                        FROM [MULTI_PART_DETAILS] mpd
                        INNER JOIN (
                            SELECT S_INVOICE_NO, MAX(COMP_NAME) AS COMP_NAME
                            FROM [INVOICE]
                            GROUP BY S_INVOICE_NO
                            HAVING COUNT(DISTINCT COMP_NAME) = 1
                        ) i ON mpd.INVOICE_NO = i.S_INVOICE_NO
WHERE EXISTS (
                            SELECT 1 FROM PART_MASTER pm
                            WHERE pm.PART_NO = mpd.PART_NO
                              AND pm.PART_TYPE = 'FINISHED GOODS'
                        )
                          AND mpd.INVOICE_DATE >= @monthStart
                          AND mpd.INVOICE_DATE <  DATEADD(DAY, 1, @tillDateEnd)";


                    if (!string.IsNullOrEmpty(partNo)) q += " AND mpd.PART_NO  = @partNo";
                    if (!string.IsNullOrEmpty(company)) q += " AND i.COMP_NAME  = @company";

                    q += " GROUP BY mpd.PART_NO, i.COMP_NAME";

                    var cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@monthStart", monthStart);
                    cmd.Parameters.AddWithValue("@tillDateEnd", tillDateEnd);
                    if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
                    if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

                    new SqlDataAdapter(cmd).Fill(dtTillDispatch);
                }

                // ══════════════════════════════════════════════════════════════
                //  6. PART MASTER
                // ══════════════════════════════════════════════════════════════
                DataTable dtPartNames = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    new SqlDataAdapter(
                        new SqlCommand("SELECT PART_NO, PART_NAME, UOM FROM [PART_MASTER]", con)
                    ).Fill(dtPartNames);
                }

                // ══════════════════════════════════════════════════════════════
                //  7. MERGE  – unique (COMP_NAME, PART_NO) keys
                //     COMP_NAME here  = ACTUAL_AND_PLANNED.CUSTOMER_NAME
                //                     = INVOICE.COMP_NAME
                // ══════════════════════════════════════════════════════════════
                DataTable dtMerged = new DataTable();
                dtMerged.Columns.Add("COMP_NAME", typeof(string));
                dtMerged.Columns.Add("PART_NO", typeof(string));
                dtMerged.Columns.Add("PART_NAME", typeof(string));
                dtMerged.Columns.Add("UOM", typeof(string));
                dtMerged.Columns.Add("R0", typeof(decimal));
                dtMerged.Columns.Add("R1", typeof(decimal));
                dtMerged.Columns.Add("TotalDispatch", typeof(decimal));
                dtMerged.Columns.Add("TotalDispatchPercentage", typeof(decimal));
                dtMerged.Columns.Add("MonthBacklog", typeof(decimal));
                dtMerged.Columns.Add("TillDateRequirement", typeof(decimal));
                dtMerged.Columns.Add("TillDateDispatch", typeof(decimal));
                dtMerged.Columns.Add("TillDatePercentage", typeof(decimal));
                dtMerged.Columns.Add("TillDateBacklog", typeof(decimal));
                dtMerged.Columns.Add("TotalPlanned", typeof(decimal));
                dtMerged.Columns.Add("TotalActual", typeof(decimal));

                // Unique (COMP_NAME, PART_NO) from all 5 datasets
                var allKeys = dtPlanned.AsEnumerable()
                    .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() })
                    .Union(dtActual.AsEnumerable()
                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
                    .Union(dtMonthPlan.AsEnumerable()
                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
                    .Union(dtTillReq.AsEnumerable()
                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
                    .Union(dtTillDispatch.AsEnumerable()
                        .Select(r => new { Comp = r["COMP_NAME"].ToString(), Part = r["PART_NO"].ToString() }))
                    .Distinct()
                    .ToList();

                foreach (var key in allKeys)
                {
                    string kComp = key.Comp ?? "";
                    string kPart = key.Part ?? "";

                    DataRow newRow = dtMerged.NewRow();
                    newRow["COMP_NAME"] = kComp;
                    newRow["PART_NO"] = kPart;

                    // Part master lookup
                    var nameRow = dtPartNames.AsEnumerable()
                        .FirstOrDefault(r => r["PART_NO"].ToString().Trim()
                            .Equals(kPart.Trim(), StringComparison.OrdinalIgnoreCase));
                    newRow["PART_NAME"] = nameRow != null ? nameRow["PART_NAME"].ToString() : "";
                    newRow["UOM"] = nameRow != null ? nameRow["UOM"].ToString() : "";

                    // Match helper – COMP_NAME + PART_NO (case-insensitive)
                    bool Match(DataRow r)
                        => r["PART_NO"].ToString().Trim().Equals(kPart.Trim(), StringComparison.OrdinalIgnoreCase)
                        && (r["COMP_NAME"].ToString() ?? "").Equals(kComp, StringComparison.OrdinalIgnoreCase);

                    decimal r0 = dtMonthPlan.AsEnumerable().Where(Match)
                                    .Sum(r => Convert.ToDecimal(r["R0"]));
                    decimal r1 = dtMonthPlan.AsEnumerable().Where(Match)
                                    .Sum(r => Convert.ToDecimal(r["R1"]));
                    decimal totalDispatch = dtActual.AsEnumerable().Where(Match)
                                    .Sum(r => Convert.ToDecimal(r["ActualQty"]));
                    decimal tillDateRequirement = dtTillReq.AsEnumerable().Where(Match)
                                    .Sum(r => Convert.ToDecimal(r["TillDateRequirement"]));
                    decimal tillDateDispatch = dtTillDispatch.AsEnumerable().Where(Match)
                                    .Sum(r => Convert.ToDecimal(r["TillDateDispatch"]));
                    decimal totalPlanned = dtPlanned.AsEnumerable().Where(Match)
                                    .Sum(r => Convert.ToDecimal(r["PlannedQty"]));

                    decimal totalDispatchPct = r1 > 0 ? (totalDispatch / r1) * 100 : 0;
                    decimal monthBacklog = r1 - totalDispatch;
                    decimal tillDatePct = tillDateRequirement > 0 ? (tillDateDispatch / tillDateRequirement) * 100 : 0;
                    decimal tillDateBacklog = tillDateRequirement - tillDateDispatch;

                    newRow["R0"] = r0;
                    newRow["R1"] = r1;
                    newRow["TotalDispatch"] = totalDispatch;
                    newRow["TotalDispatchPercentage"] = totalDispatchPct;
                    newRow["MonthBacklog"] = monthBacklog;
                    newRow["TillDateRequirement"] = tillDateRequirement;
                    newRow["TillDateDispatch"] = tillDateDispatch;
                    newRow["TillDatePercentage"] = tillDatePct;
                    newRow["TillDateBacklog"] = tillDateBacklog;
                    newRow["TotalPlanned"] = totalPlanned;
                    newRow["TotalActual"] = totalDispatch;

                    dtMerged.Rows.Add(newRow);
                }

                // ══════════════════════════════════════════════════════════════
                //  8. BUILD GRIDVIEW COLUMNS
                // ══════════════════════════════════════════════════════════════
                GridView1.Columns.Clear();

                GridView1.Columns.Add(new BoundField { HeaderText = "COMPANY", DataField = "COMP_NAME" });
                GridView1.Columns.Add(new BoundField { HeaderText = "PART NO", DataField = "PART_NO" });
                GridView1.Columns.Add(new BoundField { HeaderText = "PART NAME", DataField = "PART_NAME" });
                GridView1.Columns.Add(new BoundField { HeaderText = "UOM", DataField = "UOM" });

                var totalCol = new TemplateField { HeaderText = "TOTAL" };
                totalCol.ItemStyle.CssClass = "split-cell";
                totalCol.ItemStyle.Width = Unit.Pixel(70);
                totalCol.ItemTemplate = new PerDayTemplate.TotalTemplate();
                GridView1.Columns.Add(totalCol);

                var pctCol = new TemplateField { HeaderText = "%" };
                pctCol.ItemStyle.CssClass = "split-cell";
                pctCol.ItemStyle.Width = Unit.Pixel(70);
                pctCol.ItemTemplate = new PerDayTemplate.PercentageTemplate();
                GridView1.Columns.Add(pctCol);

                GridView1.Columns.Add(new BoundField { HeaderText = "R0", DataField = "R0", DataFormatString = "{0:0.##}" });
                GridView1.Columns.Add(new BoundField { HeaderText = "R1", DataField = "R1", DataFormatString = "{0:0.##}" });
                GridView1.Columns.Add(new BoundField { HeaderText = "Total Dispatch", DataField = "TotalDispatch", DataFormatString = "{0:0.##}" });
                GridView1.Columns.Add(new BoundField { HeaderText = "Total Dispatch (%)", DataField = "TotalDispatchPercentage", DataFormatString = "{0:0.##}%" });
                GridView1.Columns.Add(new BoundField { HeaderText = "Month Backlog", DataField = "MonthBacklog", DataFormatString = "{0:0.##}" });
                GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Requirement", DataField = "TillDateRequirement", DataFormatString = "{0:0.##}" });
                GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Dispatch", DataField = "TillDateDispatch", DataFormatString = "{0:0.##}" });
                GridView1.Columns.Add(new BoundField { HeaderText = "%", DataField = "TillDatePercentage", DataFormatString = "{0:0.##}%" });
                GridView1.Columns.Add(new BoundField { HeaderText = "Till Date Backlog", DataField = "TillDateBacklog", DataFormatString = "{0:0.##}" });

                // Day columns
                for (int day = 1; day <= totalDays; day++)
                {
                    var tf = new TemplateField { HeaderText = day.ToString("D2") };
                    tf.ItemStyle.CssClass = "split-cell";
                    tf.ItemStyle.Width = Unit.Pixel(60);
                    tf.ItemStyle.Height = Unit.Pixel(40);
                    tf.ItemTemplate = new PerDayTemplate(day, dtPlanned, dtActual, totalDays);
                    GridView1.Columns.Add(tf);
                }

                GridView1.DataSource = dtMerged;
                GridView1.DataBind();
                //GridView1.HeaderRow.Cells[8].Text = "Total<br/>Dispatch";
                //GridView1.HeaderRow.Cells[9].Text = "Total<br/>Dispatch (%)";
                //GridView1.HeaderRow.Cells[10].Text = "Month<br/>Backlog";
                //GridView1.HeaderRow.Cells[11].Text = "Till Date<br/>Requirement";
                //GridView1.HeaderRow.Cells[12].Text = "Till Date<br/>Dispatch";
                //GridView1.HeaderRow.Cells[14].Text = "Till Date<br/>Backlog";
                //GridView1.Visible = true;
                //ViewState["ExportData"] = dtMerged;

                // ── Safe header cell updates ──────────────────────────────────────
                if (GridView1.HeaderRow != null && GridView1.HeaderRow.Cells.Count > 14)
                {
                    GridView1.HeaderRow.Cells[8].Text = "Total<br/>Dispatch";
                    GridView1.HeaderRow.Cells[9].Text = "Total<br/>Dispatch (%)";
                    GridView1.HeaderRow.Cells[10].Text = "Month<br/>Backlog";
                    GridView1.HeaderRow.Cells[11].Text = "Till Date<br/>Requirement";
                    GridView1.HeaderRow.Cells[12].Text = "Till Date<br/>Dispatch";
                    GridView1.HeaderRow.Cells[14].Text = "Till Date<br/>Backlog";
                }
                else
                {
                    lbalert.Text = "No records found.";
                    GridView1.Visible = false;
                    return;
                }
                GridView1.Visible = true;
                ViewState["ExportData"] = dtMerged;

                // ══════════════════════════════════════════════════════════════
                //  8. CACHE DATA + SHOW FIRST PAGE
                // ══════════════════════════════════════════════════════════════
                if (dtMerged.Rows.Count == 0)
                {
                    Session["DW_Merged"] = null;
                    lbalert.Text = "No records found.";
                    GridView1.Visible = false;
                    return;
                }

                string title = "Day Wise Dispatch Report - " + ddlMonth.SelectedItem.Text + " " + year
                             + (!string.IsNullOrEmpty(company) ? " - " + company : "");

                Session["DW_Merged"] = dtMerged;
                Session["DW_Planned"] = dtPlanned;
                Session["DW_Actual"] = dtActual;
                Session["DW_Days"] = totalDays;
                Session["DW_Title"] = title;

                CurrentPage = 0;
                txtSearch.Text = "";
                RenderGrid();

                // ══════════════════════════════════════════════════════════════
                //  9. SUMMARY LABELS
                // ══════════════════════════════════════════════════════════════
                decimal totalPlannedQty = dtMerged.AsEnumerable().Sum(r => Convert.ToDecimal(r["R0"]));
                decimal totalActualQty = dtMerged.AsEnumerable().Sum(r => Convert.ToDecimal(r["TotalDispatch"]));

                lblTotalPlannedQty.Text = totalPlannedQty.ToString("N0");
                lblTotalActualQty.Text = totalActualQty.ToString("N0");

                decimal totalPlannedPct = totalPlannedQty > 0 ? 100 : 0;
                decimal totalActualPct = totalPlannedQty > 0 ? (totalActualQty / totalPlannedQty) * 100 : 0;

                lblTotalPlannedPercent.Text = totalPlannedPct.ToString("N2") + "%";
                lblTotalActualPercent.Text = totalActualPct.ToString("N2") + "%";

                // Planned Value
                decimal totalPlannedValue = 0;
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string qv = @"
                            SELECT SUM(ISNULL(ap.PPC_PLAN, 0) * ISNULL(pm.BASIC, 0)) AS PlannedValue
                            FROM   [ACTUAL_AND_PLANNED] ap
                            LEFT JOIN (
                                SELECT PART_NO, MAX(BASIC) AS BASIC
                                FROM PART_MASTER
                                GROUP BY PART_NO
                            ) pm ON ap.PART_NO = pm.PART_NO
                            WHERE YEAR(ap.[TIMESTAMP])  = @year
                              AND MONTH(ap.[TIMESTAMP]) = @month";

                        if (!string.IsNullOrEmpty(partNo)) qv += " AND ap.PART_NO       = @partNo";
                        if (!string.IsNullOrEmpty(company)) qv += " AND ap.CUSTOMER_NAME = @company";

                        var cmd = new SqlCommand(qv, con);
                        cmd.Parameters.AddWithValue("@year", year);
                        cmd.Parameters.AddWithValue("@month", month);
                        if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
                        if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

                        con.Open();
                        object res = cmd.ExecuteScalar();
                        totalPlannedValue = (res != null && res != DBNull.Value) ? Convert.ToDecimal(res) : 0;
                    }
                }
                catch { totalPlannedValue = 0; }

                // Actual Value
                decimal totalActualValue = 0;
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString7))
                    {
                        string qv = @"
                            SELECT SUM(CAST(mpd.TOTAL_PRICE AS DECIMAL(18,2))) AS ActualValue
                            FROM   [MULTI_PART_DETAILS] mpd
                            INNER JOIN (
                            SELECT S_INVOICE_NO, MAX(COMP_NAME) AS COMP_NAME
                            FROM [INVOICE]
                            GROUP BY S_INVOICE_NO
                            HAVING COUNT(DISTINCT COMP_NAME) = 1
                        ) i ON mpd.INVOICE_NO = i.S_INVOICE_NO
                              AND YEAR(mpd.INVOICE_DATE)  = @year
                              AND MONTH(mpd.INVOICE_DATE) = @month";

                        if (!string.IsNullOrEmpty(partNo)) qv += " AND mpd.PART_NO = @partNo";
                        if (!string.IsNullOrEmpty(company)) qv += " AND i.COMP_NAME = @company";

                        var cmd = new SqlCommand(qv, con);
                        cmd.Parameters.AddWithValue("@year", year);
                        cmd.Parameters.AddWithValue("@month", month);
                        if (!string.IsNullOrEmpty(partNo)) cmd.Parameters.AddWithValue("@partNo", partNo);
                        if (!string.IsNullOrEmpty(company)) cmd.Parameters.AddWithValue("@company", company);

                        con.Open();
                        object res = cmd.ExecuteScalar();
                        totalActualValue = (res != null && res != DBNull.Value) ? Convert.ToDecimal(res) : 0;
                    }
                }
                catch { totalActualValue = 0; }

                lblTotalPlannedValue.Text = totalPlannedValue.ToString("N2");
                lblTotalActualValue.Text = totalActualValue.ToString("N2");

                //GridView1.UseAccessibleHeader = true;
                //if (GridView1.HeaderRow != null)
                //    GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;

                //ScriptManager.RegisterStartupScript(this, GetType(), "dt", "initGrid();", true);
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error: " + ex.Message;
            }
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  TEMPLATES
    // ══════════════════════════════════════════════════════════════════════════

    public class PerDayTemplate : ITemplate
    {
        private readonly int _day;
        private readonly DataTable _dtPlanned;
        private readonly DataTable _dtActual;
        private readonly int _totalDays;

        public PerDayTemplate(int day, DataTable dtPlanned, DataTable dtActual, int totalDays)
        {
            _day = day;
            _dtPlanned = dtPlanned;
            _dtActual = dtActual;
            _totalDays = totalDays;
        }

        public void InstantiateIn(Control container)
        {
            Literal l = new Literal();
            l.DataBinding += Literal_DataBinding;
            container.Controls.Add(l);
        }

        private void Literal_DataBinding(object sender, EventArgs e)
        {
            Literal lit = (Literal)sender;
            GridViewRow row = (GridViewRow)lit.NamingContainer;
            DataRowView drv = (DataRowView)row.DataItem;

            string partNo = drv["PART_NO"].ToString();
            string compName = drv["COMP_NAME"].ToString();   // = CUSTOMER_NAME

            var pRow = _dtPlanned.AsEnumerable().FirstOrDefault(r =>
                r["PART_NO"].ToString().Trim().Equals(partNo.Trim(), StringComparison.OrdinalIgnoreCase) &&
                (r["COMP_NAME"].ToString() ?? "").Equals(compName, StringComparison.OrdinalIgnoreCase) &&
                Convert.ToInt32(r["DayOfMonth"]) == _day);

            var aRow = _dtActual.AsEnumerable().FirstOrDefault(r =>
                r["PART_NO"].ToString().Trim().Equals(partNo.Trim(), StringComparison.OrdinalIgnoreCase) &&
                (r["COMP_NAME"].ToString() ?? "").Equals(compName, StringComparison.OrdinalIgnoreCase) &&
                Convert.ToInt32(r["DayOfMonth"]) == _day);

            decimal planned = pRow != null ? Convert.ToDecimal(pRow["PlannedQty"]) : 0;
            decimal actual = aRow != null ? Convert.ToDecimal(aRow["ActualQty"]) : 0;

            string cellClass = actual >= planned ? "cell-green" : "cell-red";
            string actualTextClass = actual >= planned ? "actual-green" : "actual-red";

            lit.Text =
                $"<div class=\"split-cell {cellClass}\">" +
                $"<div class=\"planned\">{planned:0.##}</div>" +
                $"<div class=\"actual {actualTextClass}\">{actual:0.##}</div>" +
                $"</div>";
        }

        // ── TOTAL TEMPLATE ────────────────────────────────────────────────────
        public class TotalTemplate : ITemplate
        {
            public void InstantiateIn(Control container)
            {
                Literal l = new Literal();
                l.DataBinding += (s, e) =>
                {
                    Literal lit = (Literal)s;
                    GridViewRow row = (GridViewRow)lit.NamingContainer;
                    DataRowView drv = (DataRowView)row.DataItem;

                    decimal planned = Convert.ToDecimal(drv["TotalPlanned"]);
                    decimal actual = Convert.ToDecimal(drv["TotalActual"]);

                    string cc = actual >= planned ? "cell-green" : "cell-red";
                    string atc = actual >= planned ? "actual-green" : "actual-red";

                    lit.Text =
                        $"<div class=\"split-cell {cc}\">" +
                        $"<div class=\"planned\">{planned:0.##}</div>" +
                        $"<div class=\"actual {atc}\">{actual:0.##}</div>" +
                        $"</div>";
                };
                container.Controls.Add(l);
            }
        }

        // ── PERCENTAGE TEMPLATE ───────────────────────────────────────────────
        public class PercentageTemplate : ITemplate
        {
            public void InstantiateIn(Control container)
            {
                Literal l = new Literal();
                l.DataBinding += (s, e) =>
                {
                    Literal lit = (Literal)s;
                    GridViewRow row = (GridViewRow)lit.NamingContainer;
                    DataRowView drv = (DataRowView)row.DataItem;

                    decimal planned = Convert.ToDecimal(drv["TotalPlanned"]);
                    decimal actual = Convert.ToDecimal(drv["TotalActual"]);

                    decimal plannedPct = planned > 0 ? 100 : 0;
                    decimal actualPct = planned > 0 ? (actual / planned) * 100 : 0;

                    string cc = actualPct >= plannedPct ? "cell-green" : "cell-red";
                    string atc = actualPct >= plannedPct ? "actual-green" : "actual-red";

                    lit.Text =
                        $"<div class=\"split-cell {cc}\">" +
                        $"<div class=\"planned\">{plannedPct:0.##}%</div>" +
                        $"<div class=\"actual {atc}\">{actualPct:0.##}%</div>" +
                        $"</div>";
                };
                container.Controls.Add(l);
            }
        }
    }
}