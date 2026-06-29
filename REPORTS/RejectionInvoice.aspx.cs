using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace IERP
{
    public partial class RejectionInvoice : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // load only when search / clear
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string customer = txtCustomer.Text.Trim();
            string part = txtPart.Text.Trim();

            DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Text)
                ? (DateTime?)null
                : Convert.ToDateTime(txtFromDate.Text);

            DateTime? toDate = string.IsNullOrEmpty(txtToDate.Text)
                ? (DateTime?)null
                : Convert.ToDateTime(txtToDate.Text);

            LoadInvoiceGrid(customer, part, fromDate, toDate);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomer.Text = "";
            txtPart.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";

            LoadInvoiceGrid();
        }

        private void LoadInvoiceGrid(
            string customer = "",
            string part = "",
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            string sql = @"
                SELECT
                    I.S_INVOICE_NO   AS InvoiceNo,
                    I.INVOICE_DATE   AS InvoiceDate,
                    I.COMP_ID        AS CompanyID,
                    I.COMP_NAME      AS CompanyName,
                    I.PART_NO        AS PartNo,
                    I.PART_NAME      AS PartName,
                    I.QTY            AS Qty,
                    I.RATE           AS Rate,
                    I.TOTAL_PRICE    AS TotalAmount,
                    I.USER_STAMP     AS UserStamp,
                    I.TIME_STAMP     AS TimeStamp
                FROM dbo.INVOICE I
                INNER JOIN dbo.MULTI_PART_DETAILS M
                    ON M.INVOICE_NO = I.S_INVOICE_NO
                   AND M.PART_NO   = I.PART_NO
                WHERE I.INV_STATUS = 'REJECTED'
                  AND (@CUSTOMER = '' OR I.COMP_NAME LIKE '%' + @CUSTOMER + '%')
                  AND (
                        @PART = ''
                        OR I.PART_NO LIKE '%' + @PART + '%'
                        OR I.PART_NAME LIKE '%' + @PART + '%'
                      )
                  AND (@FROMDATE IS NULL OR I.INVOICE_DATE >= @FROMDATE)
                  AND (@TODATE IS NULL OR I.INVOICE_DATE <= @TODATE)
                ORDER BY I.TIME_STAMP DESC";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@CUSTOMER", customer ?? "");
                cmd.Parameters.AddWithValue("@PART", part ?? "");
                cmd.Parameters.AddWithValue("@FROMDATE", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TODATE", (object)toDate ?? DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridDetail.DataSource = dt;
                GridDetail.DataBind();

                if (GridDetail.HeaderRow != null)
                    GridDetail.HeaderRow.TableSection = System.Web.UI.WebControls.TableRowSection.TableHeader;

                ScriptManager.RegisterStartupScript(
                    this, GetType(),
                    "initRejectionInvoiceTable",
                    "initRejectionInvoiceTable();",
                    true);
            }
        }
    }
}
