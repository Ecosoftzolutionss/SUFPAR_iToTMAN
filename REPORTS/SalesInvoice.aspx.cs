using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class SalesInvoice : Page
    {
        // ✅ USE strcon7 (VERY IMPORTANT)
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCustomers();
                BindParts();
   
                // Assuming session or something for username, adjust as needed
                // lbusername.Text = Session["username"].ToString();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string customerIds = string.Join(",", ddlCustomer.Items.Cast<ListItem>()
                .Where(li => li.Selected)
                .Select(li => li.Value));

            string partNo = ddlPart.SelectedValue;

            DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Text)
                ? (DateTime?)null
                : DateTime.Parse(txtFromDate.Text).Date;

            DateTime? toDate = string.IsNullOrEmpty(txtToDate.Text)
                ? (DateTime?)null
                : DateTime.Parse(txtToDate.Text).Date;

            // Validate date range
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                return;
            }

            LoadInvoiceGrid(customerIds, partNo, fromDate, toDate);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
            ddlPart.SelectedIndex = 0;
            txtFromDate.Text = "";
            txtToDate.Text = "";
            GridDetail.DataSource = null;
            GridDetail.DataBind();

        }

        private void LoadInvoiceGrid(
            string customerIds = "",
            string partNo = "",
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            string sql = @"
SELECT
    I.S_INVOICE_NO     AS InvoiceNo,
    I.PREFIX_INVOICE_NO AS PrefixInvoiceNo,
    M.INVOICE_DATE     AS InvoiceDate,
    I.COMP_ID          AS CompanyID,
    I.COMP_NAME        AS CompanyName,

    M.PART_NO          AS PartNo,
    M.PART_NAME        AS PartName,
    M.QTY              AS Qty,
    M.RATE             AS Rate,
    M.TOTAL_PRICE      AS TotalAmount,

    M.SGST_AMOUNT      AS SGSTAmount,
    M.CGST_AMOUNT      AS CGSTAmount,
    M.IGST_AMOUNT      AS IGSTAmount,

    M.TOTAL_INVOICE    AS InvoiceAmount,
    M.STATUS
FROM dbo.INVOICE I
INNER JOIN dbo.MULTI_PART_DETAILS M
    ON M.INVOICE_NO = I.S_INVOICE_NO AND M.INVOICE_DATE = I.INVOICE_DATE
WHERE I.INV_STATUS <> 'REJECTED'

  AND (@PART_NO = '' OR M.PART_NO = @PART_NO)

  AND (
        @FROMDATE IS NULL
        OR M.INVOICE_DATE >= @FROMDATE
      )

  AND (
        @TODATE IS NULL
        OR M.INVOICE_DATE < DATEADD(DAY, 1, @TODATE)
      )
";

            // Customer filter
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
                    sql += " AND I.COMP_ID IN (";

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

            sql += " ORDER BY M.INVOICE_DATE DESC";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                // Part
                cmd.Parameters.Add("@PART_NO", SqlDbType.VarChar).Value =
                    string.IsNullOrEmpty(partNo)
                        ? ""
                        : partNo.Trim();

                // From Date
                cmd.Parameters.Add("@FROMDATE", SqlDbType.DateTime).Value =
                    fromDate.HasValue
                        ? (object)fromDate.Value.Date
                        : DBNull.Value;

                // To Date
                cmd.Parameters.Add("@TODATE", SqlDbType.DateTime).Value =
                    toDate.HasValue
                        ? (object)toDate.Value.Date
                        : DBNull.Value;

                // Customer parameters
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
                    GridDetail.HeaderRow.TableSection =
                        TableRowSection.TableHeader;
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

        private void BindParts()
        {
            // SQL query to fetch PART_NO and PART_NAME from PART_MASTER
            string query = "SELECT DISTINCT PART_NO, PART_NAME FROM MULTI_PART_DETAILS WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_NO and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");

                    // Bind the concatenated string to the DropDownList
                    ddlPart.DataSource = dt;
                    ddlPart.DataTextField = "DisplayText"; // Display the concatenated PART_NO and PART_NAME
                    ddlPart.DataValueField = "PART_NO"; // Use PART_NO as the value
                    ddlPart.DataBind();

                    // Insert a default "Select" option at the top of the dropdown
                    ddlPart.Items.Insert(0, new ListItem("Select Part", ""));
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
            }
        }
    }
}