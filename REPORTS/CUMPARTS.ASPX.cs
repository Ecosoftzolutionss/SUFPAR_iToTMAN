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

namespace IERP.REPORTS
{
    public partial class CUMPARTS : System.Web.UI.Page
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
       
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string companyname = ddlcomidname.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            // Base SQL query with CTE
            string query = @"
        WITH AggregatedParts AS (
            SELECT 
                MULTI_PART_DETAILS.PART_NO AS PARTNO, 
                MULTI_PART_DETAILS.PART_NAME AS PARTNAME, 
                SUM(CAST(MULTI_PART_DETAILS.QTY AS INT)) AS PQTY
            FROM 
                MULTI_PART_DETAILS 
            INNER JOIN
                INVOICE ON MULTI_PART_DETAILS.INVOICE_NO = CAST(INVOICE.INVOICE_NO AS varchar(20))  
                AND INVOICE.INVOICE_DATE = MULTI_PART_DETAILS.INVOICE_DATE  
            WHERE 
                INVOICE.COMP_ID = @CompanyID 
                AND INVOICE.INV_STATUS != 'DEACTIVE'
    ";

            // Add date range conditions dynamically
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    query += $" AND INVOICE.TIME_STAMP >= '{formattedFromDate}' AND INVOICE.TIME_STAMP <= '{formattedToDate}'";
                }
                else
                {
                    Console.WriteLine("Invalid date format.");
                    return;
                }
            }

            // Complete the query
            query += @"
        GROUP BY 
            MULTI_PART_DETAILS.PART_NO, 
            MULTI_PART_DETAILS.PART_NAME
        )
        SELECT 
            PM.PART_NO AS PARTNO,
            PM.PART_NAME AS PARTNAME,
            COALESCE(AP.PQTY, 0) AS PQTY
        FROM 
            [iToTMAN_NEW].[dbo].[PART_MASTER] PM
        LEFT JOIN 
            AggregatedParts AP 
            ON PM.PART_NO = AP.PARTNO 
            AND PM.PART_NAME = AP.PARTNAME
        WHERE 
            PM.ACTIVATE_STATE = @CompanyID
        ORDER BY 
            PM.PART_NO, 
            PM.PART_NAME;
    ";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    // Add parameter to prevent SQL injection
                    cmd.Parameters.AddWithValue("@CompanyID", string.IsNullOrEmpty(companyname) ? (object)DBNull.Value : companyname);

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
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

    }
}