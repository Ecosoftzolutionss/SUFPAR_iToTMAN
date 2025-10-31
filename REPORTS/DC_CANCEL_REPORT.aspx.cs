using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace IERP.REPORTS
{
    public partial class DC_CANCEL_REPORT : System.Web.UI.Page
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
            string prNo = ddlPartNoName.Text.Trim();
            //string partName = ddlPartNoName.Text;
            //string companyname = ddlcomidname.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }
            // Build the SQL query based on the filters
            //string query = "SELECT DISTINCT DC_DETAILS.ID,DC_DETAILS.PONO, DC_DETAILS.DC_NO, DC_DETAILS.DC_DATE, DC.DC_TYPE,DC.NET_AMT, DC.COMPANY_ID,DC.VEHICLE_NO, CUSTOMER_MASTER.COMP_NAME,  DC_DETAILS.PART_NO, DC_DETAILS.ATTR1, PART_MASTER.SPECIFICATION, PART_MASTER.UOM, DC_DETAILS.QTY, DC_DETAILS.BAL_QTY, DC_DETAILS.RATE,DC_DETAILS.INPART_NO,(SELECT TOP 1  PART_NAME FROM PART_MASTER  WHERE PART_NO= DC_DETAILS.INPART_NO ) AS PART_NAME,DC_DETAILS.ISSUE_WT,DC_DETAILS.ATTR2,   DC_DETAILS.TOTAL_AMT, DC_DETAILS.SGST_RATE, DC_DETAILS.CGST_RATE, DC_DETAILS.IGST_RATE FROM  DC_DETAILS LEFT JOIN DC ON DC.DC_NO = DC_DETAILS.DC_NO LEFT JOIN  CUSTOMER_MASTER ON CUSTOMER_MASTER.COMP_ID = DC.COMPANY_ID LEFT JOIN   PART_MASTER ON PART_MASTER.PART_NO = DC_DETAILS.PART_NO  AND DC.COMPANY_ID = PART_MASTER.ACTIVATE_STATE WHERE 1=1";


            string query = "SELECT DISTINCT DD.ID,DD.PONO,DD.DC_NO,DD.SCRAP,D.ATTR3,DD.DC_DATE,D.DC_TYPE,D.NET_AMT,D.PREPAREDBY,D.COMPANY_ID,D.VEHICLE_NO,CM.COMP_NAME,DD.PART_NO,DD.ATTR1,PM.SPECIFICATION,PM.UOM,DD.QTY,DD.BAL_QTY,DD.ATTR3 AS YIELD_QTY_NOS,DD.ATTR4 AS YIELD_QTY_KG,DD.RATE,(SELECT TOP 1 PO_RATE FROM PURCHASE_ORDERDETAILS WHERE PO_PART_NO = DD.PART_NO) AS PO_RATE,PM.TYPE,PM.MATERIAL_TYPE,DD.INPART_NO,(SELECT TOP 1 PART_NAME FROM PART_MASTER  WHERE PART_NO = DD.INPART_NO) AS PART_NAME,DD.ISSUE_WT,DD.ATTR2,DD.TOTAL_AMT,DD.SGST_RATE,DD.CGST_RATE,DD.IGST_RATE FROM DC_DETAILS DD LEFT JOIN DC D ON DD.DC_NO = D.DC_NO LEFT JOIN PART_MASTER PM ON DD.INPART_NO = PM.PART_NO LEFT JOIN CUSTOMER_MASTER CM ON D.COMPANY_ID = CM.COMP_ID WHERE 1 = 1 AND (DD.DCSTATUS ='CANCEL')";



            //string query = "SELECT DISTINCT DC_DETAILS.ID, DC_DETAILS.DC_NO, DC_DETAILS.DC_DATE, DC.DC_TYPE,DC.TOTAL_AMT, DC.COMPANY_ID, CUSTOMER_MASTER.COMP_NAME,  DC_DETAILS.PART_NO, DC_DETAILS.PART_NAME, PART_MASTER.SPECIFICATION, PART_MASTER.UOM, DC_DETAILS.QTY, DC_DETAILS.BAL_QTY, DC_DETAILS.RATE,   DC_DETAILS.TOTAL_AMT, DC_DETAILS.SGST_RATE, DC_DETAILS.CGST_RATE, DC_DETAILS.IGST_RATE FROM  DC_DETAILS LEFT JOIN   DC ON DC.DC_NO = DC_DETAILS.DC_NO LEFT JOIN  CUSTOMER_MASTER ON CUSTOMER_MASTER.COMP_ID = DC.COMPANY_ID LEFT JOIN   PART_MASTER ON PART_MASTER.PART_NO = DC_DETAILS.PART_NO WHERE 1=1";
            // Add conditions based on the filters
            //if (!string.IsNullOrEmpty(prNo))
            //{
            //    query += " AND DC_DETAILS.PART_NO='" + prNo + "'";
            //}
            //if (!string.IsNullOrEmpty(companyname))
            //{
            //    query += " AND DC.COMPANY_ID = '" + companyname + "'";
            //}
            // Check for PART_NO (prNo)
            if (!string.IsNullOrEmpty(prNo))
            {
                query += " AND DD.INPART_NO = '" + prNo + "'";
            }

            //if (!string.IsNullOrEmpty(companyname))
            //{
            //    query += " AND D.COMPANY_ID = '" + companyname + "'";
            //}
            if (selectedCompanies.Any())
            {
                // Use IN clause to filter by multiple company IDs
                string companyIds = string.Join("','", selectedCompanies);
                query += " AND D.COMPANY_ID IN ('" + companyIds + "')";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND DD.DC_DATE BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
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
                    Utilities.LogErrors(ex);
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
            Response.Redirect("DC_CANCEL_REPORT.aspx");
        }
    }
}