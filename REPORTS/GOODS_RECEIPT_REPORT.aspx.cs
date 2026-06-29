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
    public partial class GOODS_RECEIPT_REPORT : System.Web.UI.Page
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
                    ddlcomidname.DataTextField = "DisplayText"; // Display the concatenated PART_ID and PART_NAME
                    ddlcomidname.DataValueField = "COMP_ID"; // Use PART_ID as the value for each item in the dropdown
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
                    ddlPartNoName.DataTextField = "DisplayText"; // Display the concatenated PART_ID and PART_NAME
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
        //sufpar hsn
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Get filter values
            string partNo = ddlPartNoName.Text.Trim();
            string partType = ddlparttype.Text.Trim();
            string fromDate = txtFromDate.Text.Trim();
            string toDate = txtToDate.Text.Trim();
            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }
            // Build the SQL query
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
     WHERE PO.PO_NO = GRD.PO_NO
     AND PO.PO_COMPANYID = GR.COMPANY_ID) AS PO_TYPE,
    GR.INV_DC_NO,
    MAX(GR.INV_DC_DATE) AS INV_DC_DATE,
    GRD.PART_NO,
    PM.CHAPTER_HEADING AS HSN,
    GRD.RATE AS Rate,
    GRD.PART_NAME,
    SR.QTY,
    SR.RACK_NO,
    GRD.ACTUAL_QTY,
    GRD.INV_DCQTY,
    QT.REMARKS,
    QT.REJECTED_QTY,
    GR.VEHICLE_NO,
    GRD.TOTAL_AMT AS Value,
    GRD.SGST_RATE,
    GRD.CGST_RATE,
    GRD.IGST_RATE,
    GRD.TIMESTAMP,
    GRD.IMAGE_PATH,
SR.STORE_NAME
FROM GOODS_RECEIPT GR
INNER JOIN GOODS_RECEIPT_DETAILS GRD ON GR.GR_NO = GRD.GR_NO
INNER JOIN STORE_TRANSACTION SR ON GRD.GR_NO = SR.GR_NO AND GRD.PART_NO = SR.PART_NO
LEFT JOIN QUALITY_TRANSACTION QT ON GRD.GR_NO = QT.GR_NO AND GRD.PART_NO = QT.PART_NO
LEFT JOIN PART_MASTER PM ON GRD.PART_NO = PM.PART_NO
WHERE COALESCE(GR.STATUS, '') != 'CANCEL'";
            // Apply filters dynamically
            List<SqlParameter> parameters = new List<SqlParameter>();
            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND GRD.PART_NO = @PartNo";
                parameters.Add(new SqlParameter("@PartNo", partNo));
            }
            if (!string.IsNullOrEmpty(partType))
            {
                query += " AND EXISTS (SELECT 1 FROM PART_MASTER PM2 WHERE PM2.PART_NO = GRD.PART_NO AND PM2.type = @PartType)";
                parameters.Add(new SqlParameter("@PartType", partType));
            }
            if (selectedCompanies.Any())
            {
                query += " AND GR.COMPANY_ID IN (" + string.Join(",", selectedCompanies.Select((_, i) => $"@Company{i}")) + ")";
                for (int i = 0; i < selectedCompanies.Count; i++)
                {
                    parameters.Add(new SqlParameter($"@Company{i}", selectedCompanies[i]));
                }
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                if (DateTime.TryParse(fromDate, out DateTime fromDateTime) && DateTime.TryParse(toDate, out DateTime toDateTime))
                {
                    query += " AND CAST(GRD.TIMESTAMP AS DATE) BETWEEN @FromDate AND @ToDate";
                    parameters.Add(new SqlParameter("@FromDate", fromDateTime.Date));
                    parameters.Add(new SqlParameter("@ToDate", toDateTime.Date));
                }
            }
            // GROUP BY clause
            query += @"
GROUP BY
    GRD.ID,
    GR.GR_NO,
    GR.COMPANY_ID,
    GR.COMPANY_NAME,
    GRD.PO_NO,
    GR.INV_DC_NO,
    GRD.PART_NO,
    PM.CHAPTER_HEADING,
    GRD.RATE,
    GRD.PART_NAME,
    SR.QTY,
    SR.RACK_NO,
    GRD.ACTUAL_QTY,
    GRD.INV_DCQTY,
    QT.REMARKS,
    QT.REJECTED_QTY,
    GR.VEHICLE_NO,
    GRD.TOTAL_AMT,
    GRD.SGST_RATE,
    GRD.CGST_RATE,
    GRD.IGST_RATE,
    GRD.TIMESTAMP,
    GRD.IMAGE_PATH,
SR.STORE_NAME";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    // Add all parameters safely
                    cmd.Parameters.AddRange(parameters.ToArray());
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    GridDetail.DataSource = ds.Tables.Count > 0 ? ds.Tables[0] : null;
                    GridDetail.DataBind();
                    // Show "No Records Found" if empty
                    if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    {
                        DataTable emptyTable = new DataTable();
                        foreach (DataColumn col in ds.Tables[0].Columns)
                        {
                            emptyTable.Columns.Add(col.ColumnName);
                        }
                        emptyTable.Rows.Add(emptyTable.NewRow());
                        GridDetail.DataSource = emptyTable;
                        GridDetail.DataBind();
                        GridDetail.Rows[0].Cells.Clear();
                        GridDetail.Rows[0].Cells.Add(new TableCell
                        {
                            Text = "No Records Found",
                            ColumnSpan = GridDetail.Columns.Count,
                            HorizontalAlign = HorizontalAlign.Center,
                            ForeColor = System.Drawing.Color.Red,
                            Font = { Bold = true }
                        });
                    }
                    // For accessibility
                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
                    {
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                    // Optional: Show user-friendly message
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('An error occurred while searching.');", true);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }
        //
        protected void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all session data
            Response.Redirect("GOODS_RECEIPT_REPORT.aspx");
        }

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
                int totalAmtCol = 33; // TOTAL_AMT
                int sgstCol = 37; // SGST_RATE
                int cgstCol = 38; // CGST_RATE
                int igstCol = 39; // IGST_RATE
                int totalRateCol = 40; // total_rate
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
        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DownloadPDF")
                return;
            string id = e.CommandArgument.ToString();
            byte[] pdfBytes = null;
            string fileName = "GR_Document.pdf";
            string sql = @"
        SELECT IMAGE_PATH
        FROM GOODS_RECEIPT_DETAILS
        WHERE ID = @ID";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    pdfBytes = (byte[])result;
                }
                con.Close();
            }
            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                Response.BinaryWrite(pdfBytes);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write("No PDF file found for this record.");
                Response.End();
            }
        }
    }
}