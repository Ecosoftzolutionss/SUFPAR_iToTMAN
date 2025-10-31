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
    public partial class PRICEMASTER_REPORT : System.Web.UI.Page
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
                BindPartNoName();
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
                    ddlpartno.DataSource = dt;
                    ddlpartno.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlpartno.DataValueField = "PART_ID";
                    //ddlPartNoName.DataValueField = "PART_NAME";
                    ddlpartno.DataBind();
                    // Insert a default "Select" option at the top of the dropdown
                    ddlpartno.Items.Insert(0, new ListItem("Select Part", ""));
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
        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From PR  ORDER BY ID DESC ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridDetail.DataSource = ds;
                GridDetail.DataBind();
                GridDetail.Visible = true;
            }
            else
            {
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
            return;
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //string companyid = ddlcomidname.Text.Trim();
            string partName = ddlpartno.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            // Build the SQL query based on the filters
            //string query = "SELECT    PRICE_MASTER.ID,  PRICE_MASTER.PART_NO,   PRICE_MASTER.COMPANY_ID,     PRICE_MASTER.PRICE,    PRICE_MASTER.EFFECTIVE_FROM,   PRICE_MASTER.EXPIRY_TO,     PRICE_MASTER.USERSTAMP,    PRICE_MASTER.TIMESTAMP,   COALESCE(PART_MASTER.PART_NAME, '') AS PART_NAME,  COALESCE(CUSTOMER_MASTER.COMP_NAME, '') AS COMP_NAME FROM PRICE_MASTER LEFT JOIN PART_MASTER     ON PRICE_MASTER.PART_NO = PART_MASTER.PART_NO   AND PRICE_MASTER.COMPANY_ID = PART_MASTER.ACTIVATE_STATE LEFT JOIN CUSTOMER_MASTER  ON PRICE_MASTER.COMPANY_ID = CUSTOMER_MASTER.COMP_ID WHERE 1=1";
            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }


            string query = "SELECT  (select top 1  COMP_NAME from  CUSTOMER_MASTER where COMP_ID = PRICE_MASTER.COMPANY_ID) as COMP_NAME,(select top 1  PART_NAME from  PART_MASTER where PART_NO = PRICE_MASTER.PART_NO) as PART_NAME,PRICE_MASTER.ID,  PRICE_MASTER.PART_NO,   PRICE_MASTER.COMPANY_ID,     PRICE_MASTER.PRICE,  PRICE_MASTER.EFFECTIVE_FROM,   PRICE_MASTER.EXPIRY_TO,     PRICE_MASTER.USERSTAMP,    PRICE_MASTER.TIMESTAMP,   (select top 1  type from  PART_MASTER where PART_NO = PRICE_MASTER.PART_NO) as type  FROM PRICE_MASTER LEFT JOIN PART_MASTER ON PRICE_MASTER.PART_NO = PART_MASTER.PART_NO  AND PRICE_MASTER.COMPANY_ID = PART_MASTER.ACTIVATE_STATE WHERE 1=1";
            // Add conditions based on the filters

            //if (!string.IsNullOrEmpty(companyid))
            //{
            //    query += " AND PRICE_MASTER.COMPANY_ID='" + companyid + "'";
            //}
            if (selectedCompanies.Any())
            {
                // Use IN clause to filter by multiple company IDs
                string companyIds = string.Join("','", selectedCompanies);
                query += " AND PRICE_MASTER.COMPANY_ID IN ('" + companyIds + "')";
            }
            if (!string.IsNullOrEmpty(partName))
            {
                query += " AND PRICE_MASTER.PART_NO ='" + partName + "'";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND PRICE_MASTER.TIMESTAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
                }
                else
                {
                    // Handle invalid date input
                    Console.WriteLine("Invalid date format.");
                    return;
                }
            }
            // Create a command and add parameters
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
            Response.Redirect("PRICEMASTER_REPORT.aspx");
        }


    }
}