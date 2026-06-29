using OfficeOpenXml.Packaging.Ionic.Zlib;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows;
namespace IERP
{
    public partial class GOODS_RECEIPT_REPORT_DIFF : System.Web.UI.Page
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
                company();
                BindPartNoName();
                BindparttypeDropdown();

                // 🔹 If chart clicked and month/year passed, auto bind data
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

        public void company()
        {
            string query = "SELECT DISTINCT COMP_ID, COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "COMP_ID + ' | ' + COMP_NAME");

                    // Bind the concatenated string to the DropDownList
                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlcomidname.DataValueField = "COMP_ID";    // Use PART_ID as the value for each item in the dropdown
                    ddlcomidname.DataBind();

                    // Insert a default "Select" option at the top of the dropdown
                    //ddlcomidname.Items.Insert(0, new ListItem("Select Company", ""));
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
        private void BindPartNoName()
        {
            // SQL query to fetch PART_ID and PART_NAME from PART_MASTER
            string query = "SELECT DISTINCT PART_NO, PART_NAME FROM PART_MASTER WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                    // Bind the concatenated string to the DropDownList
                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlPartNoName.DataValueField = "PART_NO";
                    //ddlPartNoName.DataValueField = "PART_NAME";
                    ddlPartNoName.DataBind();
                    // Insert a default "Select" option at the top of the dropdown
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
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
            ddlparttype.Items.Insert(0, new ListItem("Select", ""));
        }

        //        protected void btnSearch_Click(object sender, EventArgs e)
        //        {
        //            // Get filter values
        //            string partNo = ddlPartNoName.Text.Trim();
        //            string parttype = ddlparttype.Text;
        //            string fromDate = txtFromDate.Text;
        //            string toDate = txtToDate.Text;
        //            List<string> selectedCompanies = new List<string>();
        //            foreach (ListItem item in ddlcomidname.Items)
        //            {
        //                if (item.Selected)
        //                {
        //                    selectedCompanies.Add(item.Value);
        //                }
        //            }

        //            // Build the SQL query with GROUP BY, MAX(GR.GR_DATE), and LEFT JOIN to QUALITY_TRANSACTION
        //            string query = @"
        //SELECT
        //    GRD.ID,
        //    GR.GR_NO,
        //    MAX(GR.GR_DATE) AS GR_DATE,
        //    GR.COMPANY_ID,
        //    GR.COMPANY_NAME AS COMP_NAME,
        //    GRD.PO_NO,
        //    (SELECT TOP 1 PO.PO_TYPE
        //     FROM PURCHASE_ORDER PO
        //     WHERE PO.PO_NO = GRD.PO_NO) AS PO_TYPE,
        //    GR.INV_DC_NO,
        //    MAX(GR.INV_DC_DATE) AS INV_DC_DATE,
        //    GRD.PART_NO,
        //    GRD.PART_NAME,
        //    SR.QTY,
        //    SR.RACK_NO,
        //    GRD.ACTUAL_QTY,
        //    GRD.INV_DCQTY,  -- Added INV_DCQTY
        //    QT.REMARKS,
        //    QT.REJECTED_QTY,
        //GR.VEHICLE_NO 
        //FROM GOODS_RECEIPT GR
        //INNER JOIN GOODS_RECEIPT_DETAILS GRD
        //    ON GR.GR_NO = GRD.GR_NO
        //INNER JOIN STORE_TRANSACTION SR
        //    ON GRD.GR_NO = SR.GR_NO
        //    AND GRD.PART_NO = SR.PART_NO
        //LEFT JOIN QUALITY_TRANSACTION QT
        //    ON GRD.GR_NO = QT.GR_NO
        //    AND GRD.PART_NO = QT.PART_NO
        //WHERE COALESCE(GR.STATUS, '') != 'CANCEL'
        //AND GRD.INV_DCQTY != GRD.ACTUAL_QTY";

        //            // Apply filters
        //            if (!string.IsNullOrEmpty(partNo))
        //            {
        //                query += " AND GRD.PART_NO = @PartNo";
        //            }
        //            if (!string.IsNullOrEmpty(parttype))
        //            {
        //                query += " AND (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = GRD.PART_NO) = @PartType";
        //            }
        //            if (selectedCompanies.Any())
        //            {
        //                string companyIds = string.Join("','", selectedCompanies);
        //                query += " AND GR.COMPANY_ID IN ('" + companyIds + "')";
        //            }
        //            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
        //            {
        //                DateTime fromDateTime, toDateTime;
        //                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
        //                {
        //                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
        //                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
        //                    query += " AND CAST(GRD.TIMESTAMP AS DATE) BETWEEN @FromDate AND @ToDate";

        //                }
        //            }

        //            // Add GROUP BY clause
        //            query += @"
        //GROUP BY
        //    GRD.ID,
        //    GR.GR_NO,
        //    GR.COMPANY_ID,
        //    GR.COMPANY_NAME,
        //    GRD.PO_NO,
        //    GR.INV_DC_NO,
        //    GRD.PART_NO,
        //    GRD.PART_NAME,
        //    SR.QTY,
        //    SR.RACK_NO,
        //GRD.INV_DCQTY,
        //GRD.ACTUAL_QTY,
        //QT.REMARKS,
        //    QT.REJECTED_QTY,
        //GR.VEHICLE_NO";

        //            using (SqlCommand cmd = new SqlCommand(query, con))
        //            {
        //                try
        //                {
        //                    // Add parameters to prevent SQL injection
        //                    if (!string.IsNullOrEmpty(partNo))
        //                    {
        //                        cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                    }
        //                    if (!string.IsNullOrEmpty(parttype))
        //                    {
        //                        cmd.Parameters.AddWithValue("@PartType", parttype);
        //                    }
        //                    if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
        //                    {
        //                        DateTime fromDateTime, toDateTime;
        //                        if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
        //                        {
        //                            cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
        //                            cmd.Parameters.AddWithValue("@ToDate", toDateTime);
        //                        }
        //                    }

        //                    con.Open();
        //                    SqlDataAdapter da = new SqlDataAdapter(cmd);
        //                    System.Data.DataSet ds = new System.Data.DataSet();
        //                    da.Fill(ds);

        //                    if (ds.Tables[0].Rows.Count > 0)
        //                    {
        //                        GridDetail.DataSource = ds;
        //                        GridDetail.DataBind();
        //                    }
        //                    else
        //                    {
        //                        GridDetail.DataSource = ds;
        //                        GridDetail.DataBind();
        //                        int columncount = GridDetail.Rows[0].Cells.Count;
        //                        GridDetail.Rows[0].Cells.Clear();
        //                        GridDetail.Rows[0].Cells.Add(new TableCell());
        //                        GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
        //                        GridDetail.Rows[0].Cells[0].Text = "No Records Found";
        //                    }

        //                    GridDetail.UseAccessibleHeader = true;
        //                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        //                }
        //                catch (Exception ex)
        //                {
        //                    Utilities.LogErrors(ex);
        //                    // Optionally display error to user
        //                    // lbalert.Visible = true;
        //                    // lbalert.Text = "An error occurred: " + ex.Message;
        //                }
        //                finally
        //                {
        //                    con.Close();
        //                }
        //            }
        //        }
        //

        //sufpar

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Get filter values
            string partNo = ddlPartNoName.Text.Trim();
            string parttype = ddlparttype.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }

            // SQL: join to external GOODS_RECEIPT (GR_EXT) on PO_NO and expose TOTAL_AMT as Value
            string query = @"
SELECT
    GRD.ID,
    GR.GR_NO,
    MAX(GR.GR_DATE) AS GR_DATE,
    GR.COMPANY_ID,
    GR.COMPANY_NAME AS COMP_NAME,
    GRD.PO_NO,
    (SELECT TOP 1 PO.PO_TYPE
     FROM PURCHASE_ORDER PO
     WHERE PO.PO_NO = GRD.PO_NO) AS PO_TYPE,
    GR.INV_DC_NO,
    MAX(GR.INV_DC_DATE) AS INV_DC_DATE,
    GRD.PART_NO,
    GRD.PART_NAME,
    SR.QTY,
    SR.RACK_NO,
    GRD.ACTUAL_QTY,
    GRD.INV_DCQTY,
    QT.REMARKS,
    QT.REJECTED_QTY,
    GR.VEHICLE_NO,
    -- pull TOTAL_AMT from external GOODS_RECEIPT table and return as Value
    MAX(GR_EXT.TOTAL_AMT) AS Value
FROM GOODS_RECEIPT GR
INNER JOIN GOODS_RECEIPT_DETAILS GRD
    ON GR.GR_NO = GRD.GR_NO
INNER JOIN STORE_TRANSACTION SR
    ON GRD.GR_NO = SR.GR_NO
    AND GRD.PART_NO = SR.PART_NO
LEFT JOIN QUALITY_TRANSACTION QT
    ON GRD.GR_NO = QT.GR_NO
    AND GRD.PART_NO = QT.PART_NO
-- left join to external database table by PO_NO
LEFT JOIN [GOODS_RECEIPT] GR_EXT
    ON GRD.PO_NO = GR_EXT.PO_NO
WHERE COALESCE(GR.STATUS, '') != 'CANCEL'AND SR.STORE_NAME <> 'PHYSICAL'
AND GRD.INV_DCQTY != GRD.ACTUAL_QTY";

            // Apply filters
            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND GRD.PART_NO = @PartNo";
            }
            if (!string.IsNullOrEmpty(parttype))
            {
                query += " AND (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = GRD.PART_NO) = @PartType";
            }
            if (selectedCompanies.Any())
            {
                string companyIds = string.Join("','", selectedCompanies);
                query += " AND GR.COMPANY_ID IN ('" + companyIds + "')";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    query += " AND CAST(GRD.TIMESTAMP AS DATE) BETWEEN @FromDate AND @ToDate";
                }
            }

            // GROUP BY (Value uses MAX so no need to include GR_EXT.TOTAL_AMT in GROUP BY)
            query += @"
GROUP BY
    GRD.ID,
    GR.GR_NO,
    GR.COMPANY_ID,
    GR.COMPANY_NAME,
    GRD.PO_NO,
    GR.INV_DC_NO,
    GRD.PART_NO,
    GRD.PART_NAME,
    SR.QTY,
    SR.RACK_NO,
    GRD.INV_DCQTY,
    GRD.ACTUAL_QTY,
    QT.REMARKS,
    QT.REJECTED_QTY,
    GR.VEHICLE_NO";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    // Add parameters to prevent SQL injection
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                    }
                    if (!string.IsNullOrEmpty(parttype))
                    {
                        cmd.Parameters.AddWithValue("@PartType", parttype);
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
                    System.Data.DataSet ds = new System.Data.DataSet();
                    da.Fill(ds);

                    // Bind data
                    GridDetail.ShowHeaderWhenEmpty = true;
                    if (ds.Tables.Count > 0)
                        GridDetail.DataSource = ds.Tables[0];
                    else
                        GridDetail.DataSource = null;
                    GridDetail.DataBind();

                    // If empty, show "No Records Found"
                    if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    {
                        if (GridDetail.Rows.Count > 0)
                        {
                            int columncount = GridDetail.Rows[0].Cells.Count;
                            GridDetail.Rows[0].Cells.Clear();
                            GridDetail.Rows[0].Cells.Add(new TableCell());
                            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                        }
                    }

                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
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


        //



        protected void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all session data

            Response.Redirect("GOODS_RECEIPT_REPORT_DIFF.aspx");
        }
        //decimal grandTotal = 0;
        //protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    // Accumulate total for data rows
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        object obj = DataBinder.Eval(e.Row.DataItem, "TOTAL_AMT");
        //        if (obj != DBNull.Value && obj != null)
        //        {
        //            decimal value;
        //            if (decimal.TryParse(obj.ToString(), out value))
        //            {
        //                grandTotal += value;
        //            }
        //        }
        //    }

        //    // Display total in footer
        //    if (e.Row.RowType == DataControlRowType.Footer)
        //    {
        //        e.Row.Cells[0].Text = "Total Value"; // Label in first column
        //        e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Right;

        //        // Find the index of TOTAL_AMT column
        //        // TOTAL_AMT is the 34th column in your markup (index starts from 0)
        //        int totalAmtColumnIndex = 33;

        //        e.Row.Cells[totalAmtColumnIndex].Text = grandTotal.ToString("N2");
        //        e.Row.Cells[totalAmtColumnIndex].HorizontalAlign = HorizontalAlign.Center;
        //        e.Row.Font.Bold = true;

        //        e.Row.Font.Size = 13;
        //    }
        //}


        private decimal SafeToDecimal(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            decimal result;
            if (decimal.TryParse(value.ToString(), out result))
                return result;
            return 0;
        }

        decimal totalAmt = 0;
        decimal totalSgst = 0;
        decimal totalCgst = 0;
        decimal totalIgst = 0;
        decimal totalRate = 0;

        //CKD
        decimal FREIGHT_ = 0;
        decimal LANDING_ = 0;
        decimal INSURANCE = 0;
        decimal BCD = 0;
        decimal SWS = 0;
        decimal IGST_ = 0;
        decimal CLEARA = 0;
        decimal TOTA = 0;
        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                totalAmt += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "TOTAL_AMT"));
                totalSgst += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "SGST_RATE"));
                totalCgst += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "CGST_RATE"));
                totalIgst += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "IGST_RATE"));
                totalRate += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "total_rate"));

                //CKD
                FREIGHT_ += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "FREIGHT_CHARGESAMT"));
                LANDING_ += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "LANDING_CHARGESAMT"));
                INSURANCE += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "INSURANCEAMT"));
                BCD += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "BCDAMT"));
                SWS += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "SWSAMT"));
                IGST_ += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "IGST_CKDAMT"));
                CLEARA += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "CLEARANCEAMT"));
                TOTA += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "TOTALCOST"));
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Font.Bold = true;
                e.Row.Cells[0].Text = "TOTAL VALUE";
                e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Right;

                // column indexes (starting from 0)
                int totalAmtCol = 33;    // TOTAL_AMT
                int sgstCol = 37;        // SGST_RATE
                int cgstCol = 38;        // CGST_RATE
                int igstCol = 39;        // IGST_RATE
                int totalRateCol = 40;   // total_rate


                //CKD
                int FREIGHT_AMT = 49;
                int LANDING_AMT = 50;
                int INSURANCE_AMT = 51;
                int BCD_AMT = 52;
                int SWS_AMT = 53;
                int IGST_AMT = 54;
                int CLEARA_AMT = 55;
                int TOTA_AMT = 56;



                e.Row.Cells[totalAmtCol].Text = totalAmt.ToString("N2");
                e.Row.Cells[sgstCol].Text = totalSgst.ToString("N2");
                e.Row.Cells[cgstCol].Text = totalCgst.ToString("N2");
                e.Row.Cells[igstCol].Text = totalIgst.ToString("N2");
                e.Row.Cells[totalRateCol].Text = totalRate.ToString("N2");


                //CKD
                e.Row.Cells[FREIGHT_AMT].Text = FREIGHT_.ToString("N2");
                e.Row.Cells[LANDING_AMT].Text = LANDING_.ToString("N2");
                e.Row.Cells[INSURANCE_AMT].Text = INSURANCE.ToString("N2");
                e.Row.Cells[BCD_AMT].Text = BCD.ToString("N2");
                e.Row.Cells[SWS_AMT].Text = SWS.ToString("N2");
                e.Row.Cells[IGST_AMT].Text = IGST_.ToString("N2");
                e.Row.Cells[CLEARA_AMT].Text = CLEARA.ToString("N2");
                e.Row.Cells[TOTA_AMT].Text = TOTA.ToString("N2");
            }
        }
    }
}