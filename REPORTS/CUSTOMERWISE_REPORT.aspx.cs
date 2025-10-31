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
    public partial class CUSTOMERWISE_REPORT : System.Web.UI.Page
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
                tranname();
                vechno();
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
                    //ddlcomidname.Items.Insert(0, new ListItem("Select Company", ""));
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
        public void tranname()
        {
            string query = "SELECT distinct TRANS_ID FROM VEHICLE_MASTER ";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Bind Department Dropdown
                    ddltransname.DataSource = dt;
                    ddltransname.DataTextField = "TRANS_ID";
                    ddltransname.DataValueField = "TRANS_ID";
                    ddltransname.DataBind();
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
            ddltransname.Items.Insert(0, new ListItem("Select", ""));
        }
        protected void vechno()
        {
            string query = "SELECT VEHICLE_NO FROM VEHICLE_MASTER ";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Bind Department Dropdown
                    ddlvecNoName.DataSource = dt;
                    ddlvecNoName.DataTextField = "VEHICLE_NO";
                    ddlvecNoName.DataValueField = "VEHICLE_NO";
                    ddlvecNoName.DataBind();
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
            ddlvecNoName.Items.Insert(0, new ListItem("Select", ""));
        }

        protected void Search_Click(object sender, EventArgs e)
        {
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            //var selectedCompanies = Request.Form[ddlcomidname.UniqueID]?.Split(',').Select(id => id.Trim()).ToList() ?? new List<string>();
            List<string> selectedtrans = new List<string>();
            foreach (ListItem item in ddltransname.Items)
            {
                if (item.Selected)
                {
                    selectedtrans.Add(item.Value);
                }
            }

            List<string> selectedvec = new List<string>();
            foreach (ListItem item in ddlvecNoName.Items)
            {
                if (item.Selected)
                {
                    selectedvec.Add(item.Value);
                }
            }

            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }




            //String query = "SELECT  GRD.ID, GRD.CGST_PER,GRD.SGST_PER,GRD.IGST_PER,GR.GR_NO,  GR.GR_DATE,GR.SAPPO, GRD.GE_NO,GRD.MC_NO,GRD.DIFFERENCE,GRD.MILL_CODE,GRD.BATCH_NO,GRD.GE_DATE,GRD.ATTR1 as SCARB,GRD.ATTR2 AS RM,GRD.BASICVALUE_INR,GRD.FREIGHT_CHARGES,GRD.LANDING_CHARGES,GRD.INSURANCE,GRD.BCD,GRD.SWS,GRD.IGST_CKD,GRD.CLEARANCE,GRD.FREIGHT_CHARGESAMT,GRD.LANDING_CHARGESAMT,GRD.INSURANCEAMT,GRD.BCDAMT,GRD.SWSAMT,GRD.IGST_CKDAMT,GRD.CLEARANCEAMT,GRD.TOTALCOST,  GRD.PO_NO,(SELECT TOP 1 PR_NO FROM PURCHASE_ORDERDETAILS WHERE PO_NO= GRD.PO_NO ) AS PR_NO,(SELECT TOP 1 PO_QTY FROM PURCHASE_ORDERDETAILS WHERE PO_NO= GRD.PO_NO AND PO_PART_NO=GRD.PART_NO ) AS PO_QTY,GRD.INPUTQTY,GRD.CHANGEINPUTQTY,GR.TYPE,  GR.COMPANY_ID,  GR.COMPANY_NAME AS COMP_NAME, GR.INV_DC_NO, GR.INV_DC_DATE,GRD.VENGRQTY,GRD.VENGRKG, GRD.DC_NO, GRD.TIMESTAMP AS DC_DATE, GRD.PART_NO AS PART_NO,(SELECT top 1 type FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as part_type,(SELECT top 1 ATTR3 FROM DC_DETAILS WHERE PART_NO=GRD.PART_NO AND PONO= GRD.PO_NO) as YIELD, GRD.PART_NAME,(SELECT top 1 CHAPTER_HEADING FROM PART_MASTER WHERE PART_NO=GRD.PART_NO) as HSN_CODE,(select top 1  UOM from PART_MASTER where PART_NO = GRD.PART_NO) as UOM , GRD.ACTUAL_QTY,CASE WHEN GR.TYPE IN ('CKD','ASSET') THEN CAST(GRD.RATE AS VARCHAR(20)) ELSE FORMAT(FLOOR(GRD.RATE * 100) / 100.0, '0.##')  END AS RATE, GRD.TOTAL_AMT, GRD.SGST_RATE,GRD.INV_DCQTY,GRD.CGST_RATE, GRD.IGST_RATE, GR.NET_AMT,(GRD.TOTAL_AMT + GRD.SGST_RATE + GRD.CGST_RATE + GRD.IGST_RATE) AS total_rate FROM  [GOODS_RECEIPT] GR INNER JOIN  [GOODS_RECEIPT_DETAILS] GRD ON  GR.GR_NO = GRD.GR_NO WHERE (GR.STATUS != 'CANCEL' or GR.STATUS is null) AND  1=1";
            //String query = "SELECT VEHICLE_NO,TRANS_NAME,SUM(CASE WHEN STATUS = 'LOAD' THEN 1 ELSE 0 END) AS INVOICE,SUM(CASE WHEN INVOICE_NO='0' and STATUS = 'ACTIVE' THEN 1 ELSE 0 END) AS EMPTY,(SUM(CASE WHEN STATUS = 'LOAD' THEN 1 ELSE 0 END) + SUM(CASE WHEN INVOICE_NO='0' and STATUS = 'ACTIVE' THEN 1 ELSE 0 END)) AS TOTAL FROM [GATE_ENTRY]  GROUP BY VEHICLE_NO,TRANS_NAME ORDER BY VEHICLE_NO where   1=1";

            //String query = "SELECT  COMP_ID,COMP_NAME,VEHICLE_NO,TRANS_NAME, SUM(CASE WHEN STATUS = 'LOAD' THEN 1 ELSE 0 END) AS INVOICE, SUM(CASE WHEN INVOICE_NO='0' AND STATUS = 'ACTIVE' THEN 1 ELSE 0 END) AS EMPTY, (SUM(CASE WHEN STATUS = 'LOAD' THEN 1 ELSE 0 END) + SUM(CASE WHEN INVOICE_NO='0' AND STATUS = 'ACTIVE' THEN 1 ELSE 0 END)) AS TOTAL FROM [GATE_ENTRY] WHERE 1=1";
          
            
            String query = "SELECT  COMP_ID,COMP_NAME,VEHICLE_NO,TRANS_NAME, COUNT(DISTINCT CASE WHEN STATUS = 'LOAD' THEN TRIP_ID END) AS INVOICE_NO,COUNT(DISTINCT CASE WHEN INVOICE_NO = '0' AND STATUS = 'ACTIVE' THEN TRIP_ID END) AS EMPTY,(COUNT(DISTINCT CASE WHEN STATUS = 'LOAD' THEN TRIP_ID END) + COUNT(DISTINCT CASE WHEN INVOICE_NO = '0' AND STATUS = 'ACTIVE' THEN TRIP_ID END)) AS TOTAL FROM [GATE_ENTRY] WHERE 1=1";        
            
            if (selectedCompanies.Any())
            {
                // Use IN clause to filter by multiple company IDs
                string companyIds = string.Join("','", selectedCompanies);
                query += " AND COMP_ID IN ('" + companyIds + "')";
            }
            if (selectedtrans.Any())
            {
                // Use IN clause to filter by multiple company IDs
                string trans = string.Join("','", selectedtrans);
                query += " AND TRANS_NAME IN ('" + trans + "')";
            }


            if (selectedvec.Any())
            {
                // Use IN clause to filter by multiple company IDs
                string veh = string.Join("','", selectedvec);
                query += " AND VEHICLE_NO IN ('" + veh + "')";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    query += $" AND TIME_STAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
                }
                else
                {
                    // Handle invalid date input
                    Console.WriteLine("Invalid date format.");
                    return;
                }
            }
            query += " GROUP BY  COMP_ID,COMP_NAME,VEHICLE_NO,TRANS_NAME ORDER BY COMP_ID,VEHICLE_NO";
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
            Response.Redirect("CUSTOMERWISE_REPORT.aspx");
        }
    }
}