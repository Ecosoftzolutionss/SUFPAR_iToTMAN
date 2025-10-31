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
using System.Windows.Controls.Primitives;

namespace IERP
{
    public partial class PO_REPORT : System.Web.UI.Page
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
                    ddlcomidname.Items.Insert(0, new ListItem("Select Company", ""));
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
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            ddlparttype.Items.Insert(0, new ListItem("Select", ""));
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string pono = txtpono.Text.Trim();
            string partNo = ddlPartNoName.Text.Trim();
            string parttype = ddlparttype.Text;
            //string companyname = ddlcomidname.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            // Build the SQL query based on the filters
            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }
            //string query= "SELECT PO_D.ID,PO_D.PO_NO,PO_D.PR_NO,(SELECT TOP 1 PR_TIMESTAMP FROM PR WHERE PR_NO = PO_D.PR_NO ORDER BY PR_TIMESTAMP DESC) AS PRDATE,PO_D.PO_DATE,PO.PO_EXPIRYDATE,PO_D.PO_TYPE,PO.PO_TAXTYPE,PO_D.PO_DEPARTMENT, PO_D.PO_COMPANYID,(SELECT  TNGST_NO FROM  CUSTOMER_MASTER WHERE COMP_ID=PO_D.PO_COMPANYID ) AS GSTIN,(SELECT  PAN_NO FROM  CUSTOMER_MASTER WHERE COMP_ID=PO_D.PO_COMPANYID ) AS PAN_NO,(SELECT ISNULL(ADDRESS_1, '') + ISNULL(ADDRESS_2, '') + ISNULL(ADDRESS_3, '') + ISNULL(ADDRESS_4, '') FROM CUSTOMER_MASTER WHERE COMP_ID = PO_D.PO_COMPANYID) AS ADDRESSS,PO_D.PO_COMPANYNAME,PO_D.PO_PART_NO,(SELECT TOP 1 TYPE FROM PART_MASTER WHERE PART_NO = PO_D.PO_PART_NO ORDER BY TYPE) AS TYPE,PO_D.PO_PART_NAME,PO_D.PO_BALQTY,CASE WHEN PO_D.PO_BALQTY = '0' OR  PO_D.PO_BALQTY = '0.00' THEN 'CLOSE' ELSE PO_D.PO_STATUS END AS PO_STATUS,PO_D.PO_UOM,PO_D.PO_QTY,PO_D.PO_RATE,PO_D.PO_SGST_PER,PO_D.PO_CGST_PER,PO_D.PO_IGST_PER,PO_D.PO_SGST_RATE,PO_D.PO_CGST_RATE,PO_D.PO_IGST_RATE,PO_D.PO_ASS_VALUE,(PO_D.PO_SGST_RATE + PO_D.PO_CGST_RATE + PO_D.PO_IGST_RATE + PO_D.PO_ASS_VALUE) AS Totamt,((PO_D.PO_SGST_RATE + PO_D.PO_CGST_RATE + PO_D.PO_IGST_RATE + PO_D.PO_ASS_VALUE) * PO.CURVALUE) AS Exchangeamt,PO.CURVALUE, PO.PO_NET_AMT FROM PURCHASE_ORDERDETAILS AS PO_D JOIN PURCHASE_ORDER AS PO ON PO.PO_NO = PO_D.PO_NO  WHERE PO.PO_STATUS != 'CANCEL'AND 1 = 1";

            string query = @" SELECT 
    PO_D.ID,
PO.FREIGHT_VALUE,PO.PACKAGE_VALUE,PO.DYN_NAME,PO.DYN_VALUE,
    PO_D.PO_NO,
    PO_D.PR_NO,
    (SELECT TOP 1 PR_TIMESTAMP FROM PR WHERE PR_NO = PO_D.PR_NO ORDER BY PR_TIMESTAMP DESC) AS PRDATE,
    PO_D.PO_DATE,
    PO.PO_EXPIRYDATE,
    PO_D.PO_TYPE,
    PO.PO_TAXTYPE,
    PO_D.PO_DEPARTMENT,
    PO_D.PO_COMPANYID,
    CM.TNGST_NO AS GSTIN,
    CM.PAN_NO,
    COALESCE(CM.ADDRESS_1, '') + ' ' + COALESCE(CM.ADDRESS_2, '') + ' ' + COALESCE(CM.ADDRESS_3, '') + ' ' + COALESCE(CM.ADDRESS_4, '') AS ADDRESSS,
    PO_D.PO_COMPANYNAME,
    PO_D.PO_PART_NO,
    (SELECT TOP 1 TYPE FROM PART_MASTER WHERE PART_NO = PO_D.PO_PART_NO AND TYPE !='PART') AS TYPE,
    PO_D.PO_PART_NAME,
    PO_D.PO_BALQTY,
  CASE 
    WHEN TRY_CAST(PO_D.PO_BALQTY AS DECIMAL(18,2)) = 0 THEN 'CLOSE' 
    ELSE PO_D.PO_STATUS 
END AS PO_STATUS,
    PO_D.PO_UOM,
    PO_D.PO_QTY,
    PO_D.PO_RATE,
    PO_D.PO_SGST_PER,
    PO_D.PO_CGST_PER,
    PO_D.PO_IGST_PER,
    PO_D.PO_SGST_RATE,
    PO_D.PO_CGST_RATE,
    PO_D.PO_IGST_RATE,
    PO_D.PO_ASS_VALUE,
    (PO_D.PO_SGST_RATE + PO_D.PO_CGST_RATE + PO_D.PO_IGST_RATE + PO_D.PO_ASS_VALUE) AS Totamt,
    ((PO_D.PO_SGST_RATE + PO_D.PO_CGST_RATE + PO_D.PO_IGST_RATE + PO_D.PO_ASS_VALUE) * PO.CURVALUE) AS Exchangeamt,
    PO.CURVALUE,
    PO.PO_NET_AMT
FROM 
    PURCHASE_ORDERDETAILS AS PO_D
JOIN 
    PURCHASE_ORDER AS PO ON PO.PO_NO = PO_D.PO_NO
LEFT JOIN 
    CUSTOMER_MASTER AS CM ON CM.COMP_ID = PO_D.PO_COMPANYID
WHERE 
    PO.PO_STATUS != 'CANCEL' AND 1 = 1";




            if (!string.IsNullOrEmpty(pono))
            {
                query += " AND PO_D.PO_NO='" + pono + "'";
            }
            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND PO_D.PO_PART_NO='" + partNo + "'";
            }
          
            if (selectedCompanies.Any())
            {
                // Use IN clause to filter by multiple company IDs
                string companyIds = string.Join("','", selectedCompanies);
                query += " AND PO_D.PO_COMPANYID IN ('" + companyIds + "')";
            }
            if (!string.IsNullOrEmpty(parttype))
            {
                query += " AND (SELECT TOP 1 TYPE FROM PART_MASTER WHERE PART_NO = PO_D.PO_PART_NO ORDER BY TYPE) = '" + parttype + "'";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND PO_D.PO_DATE BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
                }
                else
                {
                    // Handle invalid date input
                    Console.WriteLine("Invalid date format.");
                    return;
                }
            }
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    System.Data.DataSet ds = new System.Data.DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        GridDetail.DataSource = ds;
                        GridDetail.DataBind();
                    }
                    else
                    {
                        // No records found, show message
                        ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                        GridDetail.DataSource = ds;
                        GridDetail.DataBind();
                        // Merge cells to show "No Records Found" message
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
                    // Handle exceptions
                    //Console.WriteLine(ex.Message);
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
            Response.Redirect("PO_REPORT.aspx");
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

        decimal FREIGHT_ = 0;
        decimal PACKAGE_ = 0;
        decimal DYN_ = 0;
        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                totalAmt += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "PO_ASS_VALUE"));
                totalSgst += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "PO_SGST_RATE"));
                totalCgst += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "PO_CGST_RATE"));
                totalIgst += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "PO_IGST_RATE"));
                totalRate += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "Totamt"));


                FREIGHT_ += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "FREIGHT_VALUE"));
                PACKAGE_ += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "PACKAGE_VALUE"));
                DYN_ += SafeToDecimal(DataBinder.Eval(e.Row.DataItem, "DYN_VALUE"));
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Font.Bold = true;
                e.Row.Cells[0].Text = "TOTAL VALUE";
                e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Right;

                // column indexes (starting from 0)
                int totalAmtCol = 17;    // TOTAL_AMT
                int sgstCol = 21;        // SGST_RATE
                int cgstCol = 22;        // CGST_RATE
                int igstCol = 23;        // IGST_RATE
                int totalRateCol = 24;   // total_rate

                int FREIGHTCOL = 31;       
                int PACKAGECOL = 32;       
                int DYNCOL = 34;  



                e.Row.Cells[totalAmtCol].Text = totalAmt.ToString("N2");
                e.Row.Cells[sgstCol].Text = totalSgst.ToString("N2");
                e.Row.Cells[cgstCol].Text = totalCgst.ToString("N2");
                e.Row.Cells[igstCol].Text = totalIgst.ToString("N2");
                e.Row.Cells[totalRateCol].Text = totalRate.ToString("N2");

                e.Row.Cells[FREIGHTCOL].Text = FREIGHT_.ToString("N2");
                e.Row.Cells[PACKAGECOL].Text = PACKAGE_.ToString("N2");
                e.Row.Cells[DYNCOL].Text = DYN_.ToString("N2");
            }
            }
        }
}