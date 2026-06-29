using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class GRN_INVOICE_DATA : System.Web.UI.Page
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
                LoadSuppliers();
            }
        }

        private void LoadSuppliers()
        {
            string sql = @"SELECT DISTINCT COMP_ID, COMP_NAME 
                           FROM CUSTOMER_MASTER 
                           WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL 
                           ORDER BY COMP_NAME";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "COMP_NAME";
                    ddlcomidname.DataValueField = "COMP_ID";
                    ddlcomidname.DataBind();
                }
                catch (Exception ex)
                {
                    lbalert.Text = "Error loading suppliers: " + ex.Message;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string from = txtFromDate.Text.Trim();
            string to = txtToDate.Text.Trim();

            string sql = @"
SELECT 
    GR.GR_NO,
    GR.GR_DATE,
    GR.COMPANY_ID,
    GR.COMPANY_NAME,
    CM.TNGST_NO AS GST_NO,
    GR.PO_NO,
    GR.INV_DC_NO,
    GR.INV_DC_DATE,
    GR.VEHICLE_NO,
    GR.CGST_AMT,
    GR.SGST_AMT,
    GR.IGST_AMT,
    GR.TAX_AMT,
    GR.TOTAL_AMT,
    GR.NET_AMT,
    GR.ATTR1
FROM GOODS_RECEIPT GR
LEFT JOIN CUSTOMER_MASTER CM
    ON LTRIM(RTRIM(CM.COMP_NAME)) = LTRIM(RTRIM(GR.COMPANY_NAME))
WHERE COALESCE(GR.STATUS, '') <> 'CANCEL'
  AND GR.TYPE <> 'PHYSICAL'
";

            var parameters = new List<SqlParameter>();

            // 📅 Date Filter
            if (DateTime.TryParse(from, out DateTime dtFrom) &&
                DateTime.TryParse(to, out DateTime dtTo))
            {
                sql += " AND CAST(GR.GR_DATE AS DATE) BETWEEN @From AND @To";
                parameters.Add(new SqlParameter("@From", dtFrom.Date));
                parameters.Add(new SqlParameter("@To", dtTo.Date));
            }
            else
            {
                // 👉 Current date default
                sql += " AND CAST(GR.GR_DATE AS DATE) = CAST(GETDATE() AS DATE)";
            }

            // 🏢 Company Filter
            if (ddlcomidname.GetSelectedIndices().Length > 0)
            {
                var indices = ddlcomidname.GetSelectedIndices();
                string placeholders = string.Join(",", indices.Select((_, i) => "@p" + i));

                sql += " AND GR.COMPANY_ID IN (" + placeholders + ")";

                for (int i = 0; i < indices.Length; i++)
                {
                    parameters.Add(new SqlParameter(
                        "@p" + i,
                        ddlcomidname.Items[indices[i]].Value
                    ));
                }
            }

            sql += " ORDER BY GR.GR_DATE DESC";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                try
                {
                    if (parameters.Count > 0)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();

                    // ❌ No Records UI
                    if (dt.Rows.Count == 0)
                    {
                        DataTable emptyTable = dt.Clone();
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

                    // ♿ Accessible Header
                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;

                    lbalert.Text = "";
                }
                catch (Exception ex)
                {
                    lbalert.Text = "Error: " + ex.Message;
                    GridDetail.DataSource = null;
                    GridDetail.DataBind();
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }

        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DownloadPDF") return;

            string grNo = e.CommandArgument.ToString();
            byte[] pdfData = null;
            string fileName = $"GRN_{grNo}_Invoice.pdf";

            string sql = @"
                SELECT DC_INVOICE_PDF, ISNULL(DC_INVOICE_FILENAME, '') AS DC_INVOICE_FILENAME
                FROM GOODS_RECEIPT 
                WHERE GR_NO = @GR_NO";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@GR_NO", grNo);

                try
                {
                    con.Open();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            pdfData = rdr["DC_INVOICE_PDF"] as byte[];
                            string dbFile = rdr["DC_INVOICE_FILENAME"].ToString();
                            if (!string.IsNullOrWhiteSpace(dbFile))
                                fileName = dbFile;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Error reading PDF: {ex.Message}');", true);
                    return;
                }
            }

            if (pdfData != null && pdfData.Length > 0)
            {
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                Response.BinaryWrite(pdfData);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "nopdf",
                    $"alert('No PDF available for GRN {grNo}');", true);
            }
        }
    }
}