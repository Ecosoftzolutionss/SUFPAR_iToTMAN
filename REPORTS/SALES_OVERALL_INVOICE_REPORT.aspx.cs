using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class SALES_OVERALL_INVOICE_REPORT : Page
    {
        // ✅ USE strcon7 (VERY IMPORTANT)
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCustomers();
                // Assuming session or something for username, adjust as needed
                // lbusername.Text = Session["username"].ToString();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string customerIds = string.Join(",", ddlCustomer.Items.Cast<ListItem>()
                .Where(li => li.Selected)
                .Select(li => li.Value));

            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
            {
                fromDate = DateTime.Parse(txtFromDate.Text).Date;
            }

            if (!string.IsNullOrWhiteSpace(txtToDate.Text))
            {
                toDate = DateTime.Parse(txtToDate.Text).Date;
            }

            // Validate date range
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                lbalert.Text = "From Date cannot be greater than To Date.";
                return;
            }

            lbalert.Text = "";

            LoadInvoiceGrid(customerIds, fromDate, toDate);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
            txtFromDate.Text = "";
            txtToDate.Text = "";
            GridDetail.DataSource = null;
            GridDetail.DataBind();
        }

        private void LoadInvoiceGrid(
            string customerIds = "",
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            string sql = @"
SELECT
    S_INVOICE_NO AS InvoiceNo,
    INVOICE_DATE AS InvoiceDate,
    COMP_ID AS CompanyID,
    COMP_NAME AS CompanyName,
    PO_NO,
    TNGST_NO,
    QTY AS Qty,
    RATE AS Rate,
    TOTAL_PRICE AS TotalAmount,
    CHAPTER,
    TOTAL_INVOICE AS InvoiceAmount,
    TRANS_NAME,
    VEHICLE_NO,
    TIME_STAMP,
    SGST_RATE,
    CGST_RATE,
    IGST_RATE,
    SGST_AMOUNT,
    CGST_AMOUNT,
    IGST_AMOUNT,
    PREFIX_INVOICE_NO AS PrefixInvoiceNo
FROM dbo.INVOICE
WHERE INV_STATUS <> 'REJECTED'
  AND (@FROMDATE IS NULL OR INVOICE_DATE >= @FROMDATE)
  AND (@TODATE IS NULL OR INVOICE_DATE < DATEADD(DAY, 1, @TODATE))
";

            List<string> customerIdList = new List<string>();

            if (!string.IsNullOrEmpty(customerIds))
            {
                customerIdList = customerIds
                    .Split(',')
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrEmpty(x))
                    .ToList();

                if (customerIdList.Count > 0)
                {
                    sql += " AND COMP_ID IN (";

                    for (int i = 0; i < customerIdList.Count; i++)
                    {
                        sql += "@CUST" + i;

                        if (i < customerIdList.Count - 1)
                        {
                            sql += ",";
                        }
                    }

                    sql += ")";
                }
            }

            sql += " ORDER BY INVOICE_DATE DESC";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                // FROM DATE
                cmd.Parameters.Add("@FROMDATE", SqlDbType.DateTime).Value =
                    fromDate.HasValue
                        ? (object)fromDate.Value.Date
                        : DBNull.Value;

                // TO DATE
                cmd.Parameters.Add("@TODATE", SqlDbType.DateTime).Value =
                    toDate.HasValue
                        ? (object)toDate.Value.Date
                        : DBNull.Value;

                // CUSTOMER PARAMETERS
                for (int i = 0; i < customerIdList.Count; i++)
                {
                    cmd.Parameters.Add("@CUST" + i, SqlDbType.VarChar).Value =
                        customerIdList[i];
                }

                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                GridDetail.ShowHeaderWhenEmpty = true;
                GridDetail.DataSource = dt;
                GridDetail.DataBind();
                GridDetail.UseAccessibleHeader = true;

                if (GridDetail.HeaderRow != null)
                {
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "initSalesInvoiceTable",
                    "initSalesInvoiceTable();",
                    true
                );
            }
        }

        private void BindCustomers()
        {
            string query = "SELECT DISTINCT COMP_ID, COMP_NAME FROM INVOICE WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL";
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate COMP_ID and COMP_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "COMP_ID + ' | ' + COMP_NAME");

                    // Bind the concatenated string to the ListBox
                    ddlCustomer.DataSource = dt;
                    ddlCustomer.DataTextField = "DisplayText"; // Display the concatenated COMP_ID and COMP_NAME
                    ddlCustomer.DataValueField = "COMP_ID"; // Use COMP_ID as the value for each item
                    ddlCustomer.DataBind();
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
            }
        }
    }
}