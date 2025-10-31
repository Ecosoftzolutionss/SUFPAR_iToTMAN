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
using System.IO;

namespace IERP.REPORTS
{
    public partial class LEDGER_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        public static string _sConString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            if (!IsPostBack)
            {
                PopulateFinancialYears();
                BindPartNoName();
                SetControlStates();
                BindparttypeDropdown();
            }

        }
        private void PopulateFinancialYears()
        {
            ddfinyear.Items.Clear();
            ddfinyear.Items.Add(new ListItem("Select", "")); // Default item

            int currentYear = DateTime.Now.Year;

            for (int i = 0; i < 10; i++)
            {
                string year = (currentYear - i).ToString();
                ddfinyear.Items.Add(new ListItem(year, year));
            }
        }
        protected void BindparttypeDropdown()
        {
            string query = "SELECT distinct type FROM PART_MASTER ";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Bind Department Dropdown
                    ddlparttype.DataSource = dt;
                    ddlparttype.DataTextField = "type";
                    ddlparttype.DataValueField = "type";
                    ddlparttype.DataBind();
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            ddlparttype.Items.Insert(0, new ListItem("Select", ""));
        }
        private void BindPartNoName()
        {
           
            string query = "SELECT DISTINCT PART_ID, PART_NAME FROM PART_MASTER WHERE PART_ID IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "PART_ID + ' | ' + PART_NAME");
                    // Bind the concatenated string to the DropDownList
                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlPartNoName.DataValueField = "PART_ID";
                    //ddlPartNoName.DataValueField = "PART_NAME";
                    ddlPartNoName.DataBind();
                    // Insert a default "Select" option at the top of the dropdown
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
        protected void Search_Click(object sender, EventArgs e)
        {
           
            string query = @"
;WITH SummaryData AS (
    SELECT 
        S.LED_PARTNO,
        CAST(MAX(S.LED_MPRICE) AS DECIMAL(18,3)) AS LED_MPRICE,

        SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) AS LED_OPENINGNOS,
        SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) AS LED_OPENINGNKGS,
        SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) AS LED_RECEIPTNOS,
        SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) AS LED_RECEIPTKGS,
        SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2))) AS LED_ISSUENOS,
        SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2))) AS LED_ISSUEKGS,

        SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) +
        SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) -
        SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2))) AS LED_CLOSENOS,

        SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) +
        SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) -
        SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2))) AS LED_CLOSEKGS,

        MAX(CAST(S.[TIMESTAMP] AS DATE)) AS [TIMESTAMP],
        MAX(P.MATERIAL_TYPE) AS MATERIAL_TYPE,
        MAX(P.TYPE) AS TYPE,

        CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)	
            ELSE				
                SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)
        END
AS DECIMAL(18,3)) AS  OPEN_VALUE,
CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)	
            ELSE				
                SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)
        END 
AS DECIMAL(18,3)) AS RECEIPT_VALUE,
CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)	
            ELSE				
                SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)
        END 
AS DECIMAL(18,3)) AS ISSUE_VALUE,
CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                (
                    SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) +
                    SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) -
                    SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2)))
                ) * MAX(S.LED_MPRICE)
            ELSE				
                (
                    SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) +
                    SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) -
                    SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2)))
                ) * MAX(S.LED_MPRICE)
        END
AS DECIMAL(18,3)) AS close_VALUE


    FROM STOCK_LEDGER S
    LEFT JOIN PART_MASTER P ON S.LED_PARTNO = P.PART_NO
    WHERE 1 = 1 /***FILTERS***/
    GROUP BY S.LED_PARTNO
)
SELECT 
    ROW_NUMBER() OVER (ORDER BY LED_PARTNO) AS SNO,
    LED_PARTNO,
    LED_OPENINGNOS,
    LED_OPENINGNKGS,
    LED_RECEIPTNOS,
    LED_RECEIPTKGS,
    LED_ISSUENOS,
    LED_ISSUEKGS,
    LED_CLOSENOS,
    LED_CLOSEKGS,
    TIMESTAMP,
    MATERIAL_TYPE,
    TYPE,
    LED_MPRICE,
    OPEN_VALUE,
    RECEIPT_VALUE,
    CLOSE_VALUE,
    ISSUE_VALUE
FROM SummaryData;
";

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                string filterConditions = "";

                if (!string.IsNullOrEmpty(ddfinyear.SelectedValue))
                {
                    filterConditions += " AND YEAR(S.[TIMESTAMP]) = @FinancialYear";
                    if (int.TryParse(ddfinyear.SelectedValue, out int year))
                        cmd.Parameters.AddWithValue("@FinancialYear", year);
                }

                if (!string.IsNullOrEmpty(ddmonth.SelectedValue))
                {
                    if (DateTime.TryParseExact(ddmonth.SelectedValue, "MMMM", System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out DateTime monthDate))
                    {
                        int monthNumber = monthDate.Month;
                        filterConditions += " AND MONTH(S.[TIMESTAMP]) = @Month";
                        cmd.Parameters.AddWithValue("@Month", monthNumber);
                    }
                }

                if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
                {
                    if (DateTime.TryParse(txtFromDate.Text, out DateTime fromDate) &&
                        DateTime.TryParse(txtToDate.Text, out DateTime toDate))
                    {
                        filterConditions += " AND CAST(S.[TIMESTAMP] AS DATE) BETWEEN @FromDate AND @ToDate";
                        cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                        cmd.Parameters.AddWithValue("@ToDate", toDate.Date);
                    }
                }

                if (!string.IsNullOrEmpty(ddlPartNoName.SelectedValue))
                {
                    filterConditions += " AND S.LED_PARTNO = @PartNo";
                    cmd.Parameters.AddWithValue("@PartNo", ddlPartNoName.SelectedValue);
                }

                if (!string.IsNullOrEmpty(ddlparttype.SelectedValue))
                {
                    filterConditions += " AND P.type = @PartType";
                    cmd.Parameters.AddWithValue("@PartType", ddlparttype.SelectedValue);
                }

                query = query.Replace("/***FILTERS***/", filterConditions);
                cmd.CommandText = query;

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
                    Utilities.LogErrors(ex);
                }
            }

        }
       private  void binddata()
        {
            string query = @"
;WITH SummaryData AS (
    SELECT 
        S.LED_PARTNO,
        CAST(MAX(S.LED_MPRICE) AS DECIMAL(18,3)) AS LED_MPRICE,

        SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) AS LED_OPENINGNOS,
        SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) AS LED_OPENINGNKGS,
        SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) AS LED_RECEIPTNOS,
        SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) AS LED_RECEIPTKGS,
        SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2))) AS LED_ISSUENOS,
        SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2))) AS LED_ISSUEKGS,

        SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) +
        SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) -
        SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2))) AS LED_CLOSENOS,

        SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) +
        SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) -
        SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2))) AS LED_CLOSEKGS,

        MAX(CAST(S.[TIMESTAMP] AS DATE)) AS [TIMESTAMP],
        MAX(P.MATERIAL_TYPE) AS MATERIAL_TYPE,
        MAX(P.TYPE) AS TYPE,

        CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)	
            ELSE				
                SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)
        END
AS DECIMAL(18,3)) AS  OPEN_VALUE,
CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)	
            ELSE				
                SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)
        END 
AS DECIMAL(18,3)) AS RECEIPT_VALUE,
CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)	
            ELSE				
                SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2))) * MAX(S.LED_MPRICE)
        END 
AS DECIMAL(18,3)) AS ISSUE_VALUE,
CAST(
        CASE 
            WHEN MAX(P.MATERIAL_TYPE) = 'COIL' THEN 
                (
                    SUM(CAST(ISNULL(S.LED_OPENINGNKGS, '0') AS DECIMAL(18, 2))) +
                    SUM(CAST(ISNULL(S.LED_RECEIPTKGS, '0') AS DECIMAL(18, 2))) -
                    SUM(CAST(ISNULL(S.LED_ISSUEKGS, '0') AS DECIMAL(18, 2)))
                ) * MAX(S.LED_MPRICE)
            ELSE				
                (
                    SUM(CAST(ISNULL(S.LED_OPENINGNOS, '0') AS DECIMAL(18, 2))) +
                    SUM(CAST(ISNULL(S.LED_RECEIPTNOS, '0') AS DECIMAL(18, 2))) -
                    SUM(CAST(ISNULL(S.LED_ISSUENOS, '0') AS DECIMAL(18, 2)))
                ) * MAX(S.LED_MPRICE)
        END
AS DECIMAL(18,3)) AS close_VALUE


    FROM STOCK_LEDGER S
    LEFT JOIN PART_MASTER P ON S.LED_PARTNO = P.PART_NO
    WHERE 1 = 1 /***FILTERS***/
    GROUP BY S.LED_PARTNO
)
SELECT 
    ROW_NUMBER() OVER (ORDER BY LED_PARTNO) AS SNO,
    LED_PARTNO,
    LED_OPENINGNOS,
    LED_OPENINGNKGS,
    LED_RECEIPTNOS,
    LED_RECEIPTKGS,
    LED_ISSUENOS,
    LED_ISSUEKGS,
    LED_CLOSENOS,
    LED_CLOSEKGS,
    TIMESTAMP,
    MATERIAL_TYPE,
    TYPE,
    LED_MPRICE,
    OPEN_VALUE,
    RECEIPT_VALUE,
    CLOSE_VALUE,
    ISSUE_VALUE
FROM SummaryData;
";

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                string filterConditions = "";

                if (!string.IsNullOrEmpty(ddfinyear.SelectedValue))
                {
                    filterConditions += " AND YEAR(S.[TIMESTAMP]) = @FinancialYear";
                    if (int.TryParse(ddfinyear.SelectedValue, out int year))
                        cmd.Parameters.AddWithValue("@FinancialYear", year);
                }

                if (!string.IsNullOrEmpty(ddmonth.SelectedValue))
                {
                    if (DateTime.TryParseExact(ddmonth.SelectedValue, "MMMM", System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out DateTime monthDate))
                    {
                        int monthNumber = monthDate.Month;
                        filterConditions += " AND MONTH(S.[TIMESTAMP]) = @Month";
                        cmd.Parameters.AddWithValue("@Month", monthNumber);
                    }
                }

                if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
                {
                    if (DateTime.TryParse(txtFromDate.Text, out DateTime fromDate) &&
                        DateTime.TryParse(txtToDate.Text, out DateTime toDate))
                    {
                        filterConditions += " AND CAST(S.[TIMESTAMP] AS DATE) BETWEEN @FromDate AND @ToDate";
                        cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                        cmd.Parameters.AddWithValue("@ToDate", toDate.Date);
                    }
                }

                if (!string.IsNullOrEmpty(ddlPartNoName.SelectedValue))
                {
                    filterConditions += " AND S.LED_PARTNO = @PartNo";
                    cmd.Parameters.AddWithValue("@PartNo", ddlPartNoName.SelectedValue);
                }

                if (!string.IsNullOrEmpty(ddlparttype.SelectedValue))
                {
                    filterConditions += " AND P.type = @PartType";
                    cmd.Parameters.AddWithValue("@PartType", ddlparttype.SelectedValue);
                }

                query = query.Replace("/***FILTERS***/", filterConditions);
                cmd.CommandText = query;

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
                    Utilities.LogErrors(ex);
                }
            }
        }




        protected void ddfinyear_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetControlStates();
        }

        protected void ddmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetControlStates();
        }
        protected void txtFromDate_TextChanged(object sender, EventArgs e)
        {
            SetControlStates();
        }
        private void SetControlStates()
        {
            bool isFinYearSelected = !string.IsNullOrEmpty(ddfinyear.SelectedValue);
            bool isMonthSelected = !string.IsNullOrEmpty(ddmonth.SelectedValue);
            bool isFromDateEntered = !string.IsNullOrEmpty(txtFromDate.Text);

            if (isFromDateEntered)
            {
                // Rule 2: FromDate has data, disable finyear and month
                ddfinyear.Enabled = false;
                ddmonth.Enabled = false;
                txtFromDate.ReadOnly = false;
                txtToDate.ReadOnly = false;
            }
            else if (isFinYearSelected && isMonthSelected)
            {
                // Rule 1: FinYear and Month selected, disable from/to date
                ddfinyear.Enabled = true;
                ddmonth.Enabled = true;
                txtFromDate.ReadOnly = true;
                txtToDate.ReadOnly = true;
            }
            else
            {
                // No special condition, enable everything
                ddfinyear.Enabled = true;
                ddmonth.Enabled = true;
                txtFromDate.ReadOnly = false;
                txtToDate.ReadOnly = false;
            }
        }


        protected void Clear_Click(object sender, EventArgs e)
        {
            ddfinyear.SelectedIndex = -1;
            ddmonth.SelectedIndex = -1;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            ddlPartNoName.SelectedIndex = -1;
            ddlparttype.SelectedIndex = -1;

            ddfinyear.Enabled = true;
            ddmonth.Enabled = true;
            ddlPartNoName.Enabled = true;
            ddlparttype.Enabled = true;

            txtFromDate.ReadOnly = false;
            txtToDate.ReadOnly = false;

        }



        protected void GridDetail_DataBound(object sender, EventArgs e)
        {
            GridView grid = (GridView)sender;

            GridViewRow headerRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            headerRow.TableSection = TableRowSection.TableHeader;

            headerRow.Cells.Add(CreateHeaderCell("S.No", 1));
            headerRow.Cells.Add(CreateHeaderCell("PART NO", 1));
            headerRow.Cells.Add(CreateHeaderCell("OPENING STOCK", 4));
            headerRow.Cells.Add(CreateHeaderCell("PURCHASE STOCK", 4));
            headerRow.Cells.Add(CreateHeaderCell("CONSUMPTION STOCK", 4));
            headerRow.Cells.Add(CreateHeaderCell("CLOSING STOCK", 4));

            if (grid.HeaderRow != null && grid.HeaderRow.Parent is Table parentTable)
            {
                parentTable.Rows.AddAt(0, headerRow);
            }
        }

        private TableCell CreateHeaderCell(string text, int colspan)
        {
            return new TableHeaderCell
            {
                Text = text,
                ColumnSpan = colspan,
                HorizontalAlign = HorizontalAlign.Center,
                Font = { Bold = true }
            };
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            GridDetail.AllowPaging = false;

            // Rebind the data
            binddata();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=StockLedger.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            using (StringWriter sw = new StringWriter())
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {
                Table table = new Table { GridLines = GridLines.Both };

                // Add custom merged header
                TableRow mergedHeader = new TableRow { TableSection = TableRowSection.TableHeader };
                mergedHeader.Cells.Add(CreateExcelHeader("S.No", 1));
                mergedHeader.Cells.Add(CreateExcelHeader("PART NO", 1));
                mergedHeader.Cells.Add(CreateExcelHeader("OPENING STOCK", 4));
                mergedHeader.Cells.Add(CreateExcelHeader("PURCHASE STOCK", 4));
                mergedHeader.Cells.Add(CreateExcelHeader("CONSUMPTION STOCK", 4));
                mergedHeader.Cells.Add(CreateExcelHeader("CLOSING STOCK", 4));
                table.Rows.Add(mergedHeader);

                // Add header
                if (GridDetail.HeaderRow != null)
                {
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    table.Rows.Add(GridDetail.HeaderRow);
                }

                // Add rows
                foreach (GridViewRow row in GridDetail.Rows)
                {
                    row.TableSection = TableRowSection.TableBody;
                    table.Rows.Add(row);
                }

                table.RenderControl(hw);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        
        }

        private TableHeaderCell CreateExcelHeader(string text, int colspan)
        {
            return new TableHeaderCell
            {
                Text = text,
                ColumnSpan = colspan,
                HorizontalAlign = HorizontalAlign.Center,
                Font = { Bold = true }
            };

        }
    }
}