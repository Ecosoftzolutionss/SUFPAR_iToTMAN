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
    public partial class GR_INSPECTION_REPORT : System.Web.UI.Page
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
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Get filter values
            string grno = txtgrno.Text.Trim();
            string partNo = ddlPartNoName.Text.Trim();
            string qcno = txtqcno.Text;
            string companyname = ddlcomidname.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            // Build the SQL query based on the filters
            ////string query = "SELECT DISTINCT QC_T.ID,   QC_T.QC_NO, QC_T.TIMESTAMP, QC_T.GR_NO, QC_T.TIMESTAMP, CM.COMP_NAME, GR.COMPANY_ID, GR.INV_DC_NO, QC_T.PART_NO, QC_T.PART_NAME, QC_T.ACTUAL_QTY, QC_T.REJECTED_QTY, QC_T.REMARKS FROM   [QUALITY_TRANSACTION] AS QC_T LEFT JOIN  [GOODS_RECEIPT] AS GR ON GR.GR_NO = QC_T.GR_NO LEFT JOIN     [CUSTOMER_MASTER] AS CM ON CM.COMP_ID = GR.COMPANY_ID  JOIN [GOODS_RECEIPT_DETAILS] AS GRD    ON GRD.GR_NO = QC_T.GR_NO    AND GRD.PART_NO = QC_T.PART_NO  WHERE  1=1";
            // Add conditions based on the filters
            string query = "SELECT DISTINCT  QC_T.ID,     QC_T.QC_NO,   QC_T.TIMESTAMP,   QC_T.GR_NO,    CM.COMP_NAME,    GR.COMPANY_ID,   GR.INV_DC_NO,    QC_T.PART_NO,   QC_T.PART_NAME,    QC_T.ACTUAL_QTY,    QC_T.REJECTED_QTY,    QC_T.REMARKS,    GRD.MC_NO,    GRD.MILL_CODE,    GRD.BATCH_NO FROM [QUALITY_TRANSACTION] AS QC_T JOIN [GOODS_RECEIPT] AS GR ON GR.GR_NO = QC_T.GR_NO JOIN [CUSTOMER_MASTER] AS CM ON CM.COMP_ID = GR.COMPANY_ID JOIN [GOODS_RECEIPT_DETAILS] AS GRD ON GRD.GR_NO = QC_T.GR_NO AND GRD.PART_NO = QC_T.PART_NO  WHERE 1=1 AND QC_NO IS NOT NULL";
          
            if (!string.IsNullOrEmpty(grno))
            {
                query += " AND QC_T.GR_NO='" + grno + "'";
            }
            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND QC_T.PART_NO='" + partNo + "'";
            }
            if (!string.IsNullOrEmpty(qcno))
            {
                query += " AND QC_T.QC_NO ='" + qcno + "'";
            }
            if (!string.IsNullOrEmpty(companyname))
            {
                query += " AND GR.COMPANY_ID = '" + companyname + "'";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND QC_T.TIMESTAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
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
            Response.Redirect("GR_INSPECTION_REPORT.aspx");
        }

    }
}