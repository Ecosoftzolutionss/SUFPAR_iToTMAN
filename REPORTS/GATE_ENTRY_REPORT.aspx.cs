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
namespace IERP
{
    public partial class GATE_ENTRY_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            //string reportPath = Server.MapPath("~/REPORTS/GATE_ENTRY_REPORT.aspx");
            if (!IsPostBack)
            {

            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Get filter values
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            // Build the SQL query based on the filters
            string query = "SELECT DISTINCT  GR_D.ID,  GR_D.GE_NO,GR_D.BATCH_NO,GR_D.MILL_CODE,GR_D.MC_NO,  GR_D.GE_DATE,GR_D.DC_NO ,CM.COMP_NAME, GR.INV_DC_NO, TM.TRANS_NAME, GR.VEHICLE_NO,  GR_D.PART_NO, GR_D.PART_NAME, (select top 1  UOM from PART_MASTER where PART_NO = GR_D.PART_NO) as UOM,   GR_D.ACTUAL_QTY,   GR_D.RATE FROM  [GOODS_RECEIPT_DETAILS] AS GR_D LEFT JOIN   [GOODS_RECEIPT] AS GR ON GR.GR_NO = GR_D.GR_NO LEFT JOIN   [CUSTOMER_MASTER] AS CM ON CM.COMP_ID = GR.COMPANY_ID LEFT JOIN  [VEHICLE_MASTER] AS VM ON VM.VEHICLE_NO = GR.VEHICLE_NO LEFT JOIN  [TRANSPORT_MASTER] AS TM ON TM.TRANS_ID = VM.TRANS_ID WHERE GR.STATUS IS NULL AND 1 = 1 ";
            // Add conditions based on the filters
           
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND GR_D.TIMESTAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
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
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("GATE_ENTRY_REPORT.aspx");
        }

    }
}