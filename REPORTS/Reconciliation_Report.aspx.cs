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
    public partial class Reconciliation_Report : System.Web.UI.Page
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
                BindparttypeDropdown();

                // Bind your dropdown here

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
                    //ddlcomidname.Items.Insert(0, new ListItem("Select Company", ""));
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private void BindPartNoName()
        {
            // SQL query to fetch PART_ID and PART_NAME from PART_MASTER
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
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        protected void BindparttypeDropdown()
        {
            string query = "SELECT distinct type FROM PART_MASTER ";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Bind Department Dropdown
                    ddlparttype.DataSource = dt;
                    ddlparttype.DataTextField = "type";
                    ddlparttype.DataValueField = "type";
                    ddlparttype.DataBind();
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
            ddlparttype.Items.Insert(0, new ListItem("Select", ""));
        }


        protected void Search_Click(object sender, EventArgs e)
        {
            string partNo = ddlPartNoName.Text.Trim();
            string parttype = ddlparttype.Text;
            //string companyname = ddlcomidname.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            //var selectedCompanies = Request.Form[ddlcomidname.UniqueID]?.Split(',').Select(id => id.Trim()).ToList() ?? new List<string>();
            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }

            // Build the SQL query based on the filters
            //string query = "SELECT  GRD.ID, GR.GR_NO,  GR.GR_DATE,GR.SAPPO, GRD.GE_NO,GRD.MC_NO,GRD.DIFFERENCE,GRD.MILL_CODE,GRD.BATCH_NO,GRD.GE_DATE,GRD.ATTR1 as SCARB,GRD.ATTR2 AS RM,GRD.BASICVALUE_INR,GRD.FREIGHT_CHARGES,GRD.LANDING_CHARGES,GRD.INSURANCE,GRD.BCD,GRD.SWS,GRD.IGST_CKD,GRD.CLEARANCE,GRD.FREIGHT_CHARGESAMT,GRD.LANDING_CHARGESAMT,GRD.INSURANCEAMT,GRD.BCDAMT,GRD.SWSAMT,GRD.IGST_CKDAMT,GRD.CLEARANCEAMT,GRD.TOTALCOST,  GRD.PO_NO,GRD.INPUTQTY,GRD.CHANGEINPUTQTY,GR.TYPE,  GR.COMPANY_ID,  GR.COMPANY_NAME AS COMP_NAME, GR.INV_DC_NO, GR.INV_DC_DATE,GRD.VENGRQTY,GRD.VENGRKG, GRD.DC_NO, GRD.TIMESTAMP AS DC_DATE, GRD.PART_NO AS PART_NO,(SELECT top 1 type FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as part_type, GRD.PART_NAME,(SELECT top 1 CHAPTER_HEADING FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as HSN_CODE,(select top 1  UOM from PART_MASTER where PART_NO = GRD.PART_NO) as UOM , GRD.ACTUAL_QTY,  GRD.RATE, GRD.TOTAL_AMT, GRD.SGST_RATE,GRD.INV_DCQTY,GRD.CGST_RATE, GRD.IGST_RATE, GR.NET_AMT,(GRD.TOTAL_AMT + GRD.SGST_RATE + GRD.CGST_RATE + GRD.IGST_RATE) AS total_rate FROM  [GOODS_RECEIPT] GR INNER JOIN  [GOODS_RECEIPT_DETAILS] GRD ON  GR.GR_NO = GRD.GR_NO WHERE GR.STATUS IS NULL AND  1=1";

            String query = "SELECT  GRD.ID, GRD.CGST_PER,GRD.SGST_PER,GRD.IGST_PER,GR.GR_NO,  GR.GR_DATE,GR.SAPPO, GRD.GE_NO,GRD.MC_NO,GRD.DIFFERENCE,GRD.MILL_CODE,GRD.BATCH_NO,GRD.GE_DATE,GRD.ATTR1 as SCARB,GRD.ATTR2 AS RM,GRD.BASICVALUE_INR,GRD.FREIGHT_CHARGES,GRD.LANDING_CHARGES,GRD.INSURANCE,GRD.BCD,GRD.SWS,GRD.IGST_CKD,GRD.CLEARANCE,GRD.FREIGHT_CHARGESAMT,GRD.LANDING_CHARGESAMT,GRD.INSURANCEAMT,GRD.BCDAMT,GRD.SWSAMT,GRD.IGST_CKDAMT,GRD.CLEARANCEAMT,GRD.TOTALCOST,  GRD.PO_NO,(SELECT TOP 1 PR_NO FROM PURCHASE_ORDERDETAILS WHERE PO_NO= GRD.PO_NO ) AS PR_NO,(SELECT TOP 1 PO_QTY FROM PURCHASE_ORDERDETAILS WHERE PO_NO= GRD.PO_NO AND PO_PART_NO=GRD.PART_NO ) AS PO_QTY,GRD.INPUTQTY,GRD.CHANGEINPUTQTY,GR.TYPE,  GR.COMPANY_ID,  GR.COMPANY_NAME AS COMP_NAME, GR.INV_DC_NO, GR.INV_DC_DATE,GRD.VENGRQTY,GRD.VENGRKG, GRD.DC_NO, GRD.TIMESTAMP AS DC_DATE, GRD.PART_NO AS PART_NO,(SELECT top 1 type FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as part_type,(SELECT top 1 ATTR3 FROM DC_DETAILS WHERE PART_NO=GRD.PART_NO AND PONO= GRD.PO_NO) as YIELD, GRD.PART_NAME,(SELECT top 1 CHAPTER_HEADING FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as HSN_CODE,(select top 1  UOM from PART_MASTER where PART_NO = GRD.PART_NO) as UOM , GRD.ACTUAL_QTY,CASE WHEN GR.TYPE IN ('CKD','ASSET') THEN CAST(GRD.RATE AS VARCHAR(20)) ELSE FORMAT(FLOOR(GRD.RATE * 100) / 100.0, '0.##')  END AS RATE, GRD.TOTAL_AMT, GRD.SGST_RATE,GRD.INV_DCQTY,GRD.CGST_RATE, GRD.IGST_RATE, GR.NET_AMT,(GRD.TOTAL_AMT + GRD.SGST_RATE + GRD.CGST_RATE + GRD.IGST_RATE) AS total_rate FROM  [GOODS_RECEIPT] GR INNER JOIN  [GOODS_RECEIPT_DETAILS] GRD ON  GR.GR_NO = GRD.GR_NO WHERE (GR.STATUS != 'CANCEL' or GR.STATUS is null) AND  1=1";
           
            //string query = "SELECT  GRD.ID, GR.GR_NO,  GR.GR_DATE,GR.SAPPO, GRD.GE_NO,GRD.MC_NO,GRD.DIFFERENCE,GRD.MILL_CODE,GRD.BATCH_NO,GRD.GE_DATE,GRD.ATTR1 as SCARB,GRD.ATTR2 AS RM, GRD.PO_NO,GRD.INPUTQTY,GRD.CHANGEINPUTQTY,GR.TYPE,  GR.COMPANY_ID,  GR.COMPANY_NAME AS COMP_NAME, GR.INV_DC_NO, GR.INV_DC_DATE,GRD.VENGRQTY,GRD.VENGRKG, GRD.DC_NO, GRD.TIMESTAMP AS DC_DATE, GRD.PART_NO AS PART_NO,(SELECT top 1 type FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as part_type, GRD.PART_NAME,(SELECT top 1 CHAPTER_HEADING FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as HSN_CODE,(select top 1  UOM from PART_MASTER where PART_NO = GRD.PART_NO) as UOM , GRD.ACTUAL_QTY,  GRD.RATE, GRD.TOTAL_AMT, GRD.SGST_RATE,GRD.INV_DCQTY,GRD.CGST_RATE, GRD.IGST_RATE, GR.NET_AMT,(GRD.TOTAL_AMT + GRD.SGST_RATE + GRD.CGST_RATE + GRD.IGST_RATE) AS total_rate FROM  [GOODS_RECEIPT] GR INNER JOIN  [GOODS_RECEIPT_DETAILS] GRD ON  GR.GR_NO = GRD.GR_NO WHERE GR.STATUS IS NULL AND  1=1";

            // Add conditions based on the filters

            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND GRD.PART_NO='" + partNo + "'";
            }
            if (!string.IsNullOrEmpty(parttype))
            {
                query += " AND (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = GRD.PART_NO) ='" + parttype + "'";
            }
            //if (!string.IsNullOrEmpty(companyname))
            //{
            //    query += " AND GR.COMPANY_ID = '" + companyname + "'";
            //}
            if (selectedCompanies.Any())
            {
                // Use IN clause to filter by multiple company IDs
                string companyIds = string.Join("','", selectedCompanies);
                query += " AND GR.COMPANY_ID IN ('" + companyIds + "')";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND GRD.TIMESTAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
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
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reconciliation_REPORT.aspx");
        }
    }
}