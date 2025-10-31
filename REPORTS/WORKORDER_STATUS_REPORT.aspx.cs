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
    public partial class WORKORDER_STATUS_REPORT : System.Web.UI.Page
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

            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string wono = txtworkorderno.Text.Trim();
            string processname = txtprocessno.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            // Build the SQL query based on the filters
            string query = "SELECT DISTINCT * FROM tbl_WorkOrder WHERE 1=1";
            // Add conditions based on the filters
            if (!string.IsNullOrEmpty(wono))
            {
                query += " AND WO_NO='" + wono + "'";
            }
            if (!string.IsNullOrEmpty(processname))
            {
                query += " AND Process  = '" + processname + "'";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND TimeStamp BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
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
            Response.Redirect("WORKORDER_STATUS_REPORT.aspx");
        }

    }
}