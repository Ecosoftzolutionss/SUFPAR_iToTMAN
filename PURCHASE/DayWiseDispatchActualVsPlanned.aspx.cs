using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class DayWiseDispatchActualVsPlanned : System.Web.UI.Page
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        string connectionString7 = System.Configuration.ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            if (!IsPostBack)
            {
                lbalert.Text = "";
                lbusername.Text = Session["Username"]?.ToString() ?? "User";
                BindYearDropdown();
                BindPartNoDropdown();
                GridView1.Visible = false;
            }
        }

        private void BindYearDropdown()
        {
            int currentYear = DateTime.Now.Year;
            ddlYear.Items.Clear();
            ddlYear.Items.Add(new ListItem("Select Year", "0"));

            for (int year = 2000; year <= currentYear + 5; year++)
            {
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            }

            ddlYear.SelectedValue = currentYear.ToString();
        }

        private void BindPartNoDropdown()
        {
            try
            {
                DataTable dtParts = new DataTable();

                // Fetch distinct Part Nos from both tables using UNION
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT DISTINCT PART_NO
                        FROM ACTUAL_AND_PLANNED
                        UNION
                        SELECT DISTINCT PrdNm AS PART_NO
                        FROM IRPMulti_Part_Details";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtParts);
                }

                ddlPartNo.DataSource = dtParts;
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
            string partNo = ddlPartNo.SelectedValue; // Part No is optional
            int totalDays = DateTime.DaysInMonth(year, month);

            try
            {
                // Get Planned Data (daily per part)
                DataTable dtPlanned = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT PART_NO, DAY([TIMESTAMP]) AS DayOfMonth, SUM(CAST(QTY AS DECIMAL(18,2))) AS PlannedQty
                        FROM ACTUAL_AND_PLANNED
                        WHERE YEAR([TIMESTAMP]) = @year AND MONTH([TIMESTAMP]) = @month";
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        query += " AND PART_NO = @partNo";
                    }
                    query += " GROUP BY PART_NO, DAY([TIMESTAMP])";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        cmd.Parameters.AddWithValue("@partNo", partNo);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtPlanned);
                }

                // Get Actual Data (daily per part)
                DataTable dtActual = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString7))
                {
                    string query = @"
                        SELECT PrdNm AS PART_NO, DAY(CreatedDate) AS DayOfMonth, SUM(CAST(Qty AS DECIMAL(18,2))) AS ActualQty
                        FROM [IRPMulti_Part_Details]
                        WHERE YEAR(CreatedDate) = @year AND MONTH(CreatedDate) = @month";
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        query += " AND PrdNm = @partNo";
                    }
                    query += " GROUP BY PrdNm, DAY(CreatedDate)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        cmd.Parameters.AddWithValue("@partNo", partNo);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtActual);
                }

                // Merge parts with totals
                DataTable dtMerged = new DataTable();
                dtMerged.Columns.Add("PART_NO", typeof(string));
                dtMerged.Columns.Add("TotalPlanned", typeof(decimal));
                dtMerged.Columns.Add("TotalActual", typeof(decimal));

                var allParts = dtPlanned.AsEnumerable().Select(r => r["PART_NO"].ToString())
                    .Union(dtActual.AsEnumerable().Select(r => r["PART_NO"].ToString()))
                    .Distinct().ToList();

                foreach (var part in allParts)
                {
                    DataRow newRow = dtMerged.NewRow();
                    newRow["PART_NO"] = part;

                    decimal totalPlanned = dtPlanned.AsEnumerable()
                        .Where(r => r["PART_NO"].ToString() == part)
                        .Sum(r => Convert.ToDecimal(r["PlannedQty"]));

                    decimal totalActual = dtActual.AsEnumerable()
                        .Where(r => r["PART_NO"].ToString() == part)
                        .Sum(r => Convert.ToDecimal(r["ActualQty"]));

                    newRow["TotalPlanned"] = totalPlanned;
                    newRow["TotalActual"] = totalActual;

                    dtMerged.Rows.Add(newRow);
                }

                // Create GridView Columns
                GridView1.Columns.Clear();

                BoundField partCol = new BoundField
                {
                    HeaderText = "PART NO",
                    DataField = "PART_NO"
                };
                GridView1.Columns.Add(partCol);

                for (int day = 1; day <= totalDays; day++)
                {
                    TemplateField tf = new TemplateField();
                    tf.HeaderText = day.ToString("D2");
                    tf.ItemStyle.CssClass = "split-cell";
                    tf.ItemStyle.Width = Unit.Pixel(60);
                    tf.ItemStyle.Height = Unit.Pixel(40);
                    tf.ItemTemplate = new PerDayTemplate(day, dtPlanned, dtActual, totalDays);
                    GridView1.Columns.Add(tf);
                }

                GridView1.DataSource = dtMerged;
                GridView1.DataBind();
                GridView1.Visible = true;

                if (dtMerged.Rows.Count == 0)
                {
                    lbalert.Text = "No records found for the selected month, year, and part number.";
                }
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error: " + ex.Message;
            }
        }
    }

    // Template for per-day Planned (top) and Actual (bottom) with diagonal split
    public class PerDayTemplate : ITemplate
    {
        private readonly int _dayOfMonth;
        private readonly DataTable _dtPlanned;
        private readonly DataTable _dtActual;
        private readonly int _totalDays;

        public PerDayTemplate(int dayOfMonth, DataTable dtPlanned, DataTable dtActual, int totalDays)
        {
            _dayOfMonth = dayOfMonth;
            _dtPlanned = dtPlanned;
            _dtActual = dtActual;
            _totalDays = totalDays;
        }

        public void InstantiateIn(System.Web.UI.Control container)
        {
            Literal l = new Literal();
            l.DataBinding += new EventHandler(Literal_DataBinding);
            container.Controls.Add(l);
        }

        private void Literal_DataBinding(object sender, EventArgs e)
        {
            Literal literal = (Literal)sender;
            GridViewRow row = (GridViewRow)literal.NamingContainer;
            DataRowView drv = (DataRowView)row.DataItem;

            string partNo = drv["PART_NO"].ToString();

            // Calculate Per Day Planned as Total Planned divided by total days in the month
            decimal totalPlanned = Convert.ToDecimal(drv["TotalPlanned"]);
            decimal perDayPlanned = _totalDays > 0 ? totalPlanned / _totalDays : 0;

            var actualRow = _dtActual.AsEnumerable()
                .FirstOrDefault(r => r["PART_NO"].ToString() == partNo && Convert.ToInt32(r["DayOfMonth"]) == _dayOfMonth);

            decimal perDayActual = actualRow != null ? Convert.ToDecimal(actualRow["ActualQty"]) : 0;

            // Determine cell background color and actual text color based on Planned vs Actual
            string cellClass = perDayActual >= perDayPlanned ? "cell-green" : "cell-red";
            string actualTextClass = perDayActual >= perDayPlanned ? "actual-green" : "actual-red";

            // Updated layout: Planned at the top, Actual at the bottom with dynamic text color
            literal.Text = $"<div class=\"split-cell {cellClass}\">" +
                           $"<div class=\"planned\">{perDayPlanned:0.##}</div>" +
                           $"<div class=\"actual {actualTextClass}\">{perDayActual:0.##}</div>" +
                           $"</div>";
        }
    }
}