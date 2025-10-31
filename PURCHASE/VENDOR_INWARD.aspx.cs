using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Newtonsoft.Json;
using System.Drawing;
using System.Diagnostics;
using Microsoft.Reporting.WebForms;
using System.Web.UI.WebControls;
using SqlServerTypes;
using System.Text;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using OnBarcode.Barcode;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.Web.UI.WebControls;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using OnBarcode.Barcode;
using iTextSharp.text;
using iTextSharp.text.pdf;
namespace IERP.PURCHASE
{
    public partial class VENDOR_INWARD : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        public static string _sConString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        public static string sgst;
        public static string cgst;
        public static string igst;
        public static string prtypes;

        private System.Data.DataSet DsReport;
        private object SqlServerTypes;
        private string barcode_value;
        private Bitmap barcodeInBitmap;


        LocalReport viewer = new LocalReport();

        public byte[] barcodeInBytes;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();

            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();

            if (!IsPostBack)
            {
    
                Add.Visible = false;
                clear.Visible = false;
                ddlStore.Visible = false;
                Save.Visible = false;
                StoreSection.Visible = false;


                store();
                // Handle postback
                string selectedData = Request["__EVENTARGUMENT"];
                if (!string.IsNullOrEmpty(selectedData))
                {
                    var selectedRows = JsonConvert.DeserializeObject<List<RowData>>(selectedData);
                    GridView2.DataSource = selectedRows;
                    GridView2.DataBind();
                }

                DataTable dt = ViewState["GridData"] as DataTable;

                if (dt == null)
                {
                    dt = CreateDataTable(); // Initializes a new DataTable structure
                }

                ViewState["GridData"] = dt; // Store in ViewState
                BindGrid(dt); // Bind to GridView


                DataTable dt1 = ViewState["GridData1"] as DataTable;

                if (dt1 == null)
                {
                    dt1 = CreateDataTable1(); // Initializes a new DataTable structure
                }

                ViewState["GridData1"] = dt1; // Store in ViewState
                BindGrid1(dt1); // Bind to GridView
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }

            }
            DetailGrid();
            lbalert.Visible = false;

            //if (compname.Text == "")
            //{
            //    ddlPartno_name.Visible = false;
            //}
            //else
            //{
            //    ddlPartno_name.Visible = false;
            //}
            lbalert.Visible = false;
        }
        private string[] GetPrivileges(string userId)
        {
            const string sql = "SELECT [WEBPRIVILEGE] FROM [USER_MASTER] WHERE [USER_ID] = @uid";
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        string csv = rdr["WEBPRIVILEGE"].ToString();
                        return csv.Split(',');
                    }
                }
            }
            return Array.Empty<string>();
        }

        private void SetVisibility(string[] arr)
        {
            if (arr.Length < 108)
            {
                return;
            }
            string permission = arr[53];
            if (permission == "2")
            {
                Add.Visible = true;
                Save.Visible = true;
            }
            else
            {
                Add.Visible = false;
                Save.Visible = false;
            }
        }
        protected void txtBOX_QUANTITY_TextChanged(object sender, EventArgs e)
        {
            // Parse the actual and box quantity values
            TextBox txtACTUAL_QTY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtACTUAL_QTY");
            TextBox txtBOX_QUANTITY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtBOX_QUANTITY");
            Label lblCount = (Label)this.Master.FindControl("MainContent").FindControl("lblCount");

            if (decimal.TryParse(txtACTUAL_QTY.Text.Trim(), out decimal actualQty) &&
                decimal.TryParse(txtBOX_QUANTITY.Text.Trim(), out decimal boxQty))
            {
                if (boxQty <= 0)
                {
                    lblCount.Text = "Box quantity must be greater than 0.";
                    lblCount.CssClass = "text-danger fw-bold";
                    return;
                }

                if (boxQty > actualQty)
                {
                    lblCount.Text = "Box quantity cannot exceed actual quantity.";
                    lblCount.CssClass = "text-danger fw-bold";
                    return;
                }

                // Perform division
                decimal count = actualQty / boxQty;
                lblCount.Text = $"Count: {count}";
                lblCount.CssClass = "text-success fw-bold";
            }
            else
            {
                lblCount.Text = "Invalid input. Please enter numbers.";
                lblCount.CssClass = "text-danger fw-bold";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Find controls (adjust if your control hierarchy is different)
            TextBox txtGR_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtGR_NO");
            TextBox txtPART_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtPART_NO");
            TextBox txtACTUAL_QTY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtACTUAL_QTY");
            TextBox txtBOX_QUANTITY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtBOX_QUANTITY");
            Label lblCount = (Label)this.Master.FindControl("MainContent").FindControl("lblCount");

            if (decimal.TryParse(txtACTUAL_QTY.Text.Trim(), out decimal actualQty) &&
                decimal.TryParse(txtBOX_QUANTITY.Text.Trim(), out decimal boxQty))
            {
                if (boxQty <= 0)
                {
                    lblCount.Text = "Box quantity must be greater than 0.";
                    lblCount.CssClass = "text-danger fw-bold";
                    lblCount.Visible = true;
                    return;
                }

                if (boxQty > actualQty)
                {
                    lblCount.Text = "Box quantity cannot exceed actual quantity.";
                    lblCount.CssClass = "text-danger fw-bold";
                    lblCount.Visible = true;
                    return;
                }

                decimal count = actualQty / boxQty;
                lblCount.Text = $"Count: {count}";
                lblCount.CssClass = "text-success fw-bold";
                lblCount.Visible = true;

                // Now update the database
                string grNo = txtGR_NO.Text.Trim();
                string partNo = txtPART_NO.Text.Trim();


                using (System.Data.SqlClient.SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString)) ;
                {
                    string query = @"
                UPDATE GOODS_RECEIPT_DETAILS
                SET attr1 = @BoxCount, attr2 = @Count
                WHERE gr_no = @GRNo AND part_no = @PartNo AND actual_qty = @ActualQty";

                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BoxCount", boxQty);
                        cmd.Parameters.AddWithValue("@Count", count);
                        cmd.Parameters.AddWithValue("@GRNo", grNo);
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                        cmd.Parameters.AddWithValue("@ActualQty", actualQty);

                        try
                        {
                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                lblCount.Text += " - Database updated successfully.";
                                lblCount.CssClass = "text-success fw-bold";
                            }
                            else
                            {
                                lblCount.Text = "Update failed: No matching record found.";
                                lblCount.CssClass = "text-danger fw-bold";
                            }
                        }
                        catch (Exception ex)
                        {
                            lblCount.Text = "Database error: " + ex.Message;
                            lblCount.CssClass = "text-danger fw-bold";
                        }
                    }
                }
            }
            else
            {
                lblCount.Text = "Invalid input. Please enter valid numbers.";
                lblCount.CssClass = "text-danger fw-bold";
                lblCount.Visible = true;
            }
        }


        private void DetailGrid()
        {

            con.Open();
            SqlCommand cmd = new SqlCommand(@"
WITH DistinctData AS (
    SELECT 
        d.[ID], 
        d.[DC_NO], 
        d.[PART_NO], 
        d.[QTY], 
        d.[DELIVERED_QTY],
        d.[INWARD_QTY],
        d.[BAL_QTY], 
        d.[PONO], 
        d.[GR_NO], 
        d.[FG_NO], 
        d.[USAGE], 
        d.[FG_PART_NAME], 
        d.[USAGE_BAL_QTY], 
        dc.[DC_TYPE],
        dc.[DC_DATE],
        dc.[COMPANY_ID],
        ROW_NUMBER() OVER (
            PARTITION BY d.[DC_NO], d.[PONO], d.[FG_NO]
            ORDER BY d.[ID] ASC
        ) AS rn
    FROM [DC_DETAILS] d
    INNER JOIN [DC] dc ON d.[DC_NO] = dc.[DC_NO]
)
SELECT *
FROM DistinctData
WHERE rn = 1;
", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();

            if (!IsPostBack)
            {
                company();

            }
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
        public class RowData
        {
            public string DC_NO { get; set; }
            public string PART_ID { get; set; }
            public string PART_NAME { get; set; }
            public string INV_DC_QTY { get; set; }
            public string ACTUAL_QTY { get; set; }
            public string RATE { get; set; }
            public string TOTAL_AMOUNT { get; set; }
        }
        public void company()
        {
            string query = "SELECT DISTINCT COMPANY_ID  FROM DC WHERE COMPANY_ID IS NOT NULL AND COMPANY_ID <> 'MOT012'";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "COMPANY_ID");

                    // Bind the concatenated string to the DropDownList
                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlcomidname.DataValueField = "COMPANY_ID";    // Use PART_ID as the value for each item in the dropdown
                    ddlcomidname.DataBind();

                    // Insert a default "Select" option at the top of the dropdown
                    ddlcomidname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Company", ""));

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
        protected void ddlcomidname_SelectedIndexChanged(object sender, EventArgs e)
        {
            string compId = ddlcomidname.SelectedValue;

            if (!string.IsNullOrEmpty(compId))
            {
                LoadDcNo(compId);
                LoadCompanyName(compId);
            }
            else
            {
                LoadCompanyName(compId);
            }
        }
        public void LoadDcNo(string compId)
        {
            string query = "SELECT DISTINCT DC_NO FROM [DC] WHERE [COMPANY_ID] = @COMP_ID AND DC_NO IS NOT NULL AND [STATUS] = 'DC' ";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@COMP_ID", compId);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    if (dt.Rows.Count > 0)
                    {
                        ddldcno.Visible = true;
                        ddldcno.DataSource = dt;
                        ddldcno.DataTextField = "DC_NO";
                        ddldcno.DataValueField = "DC_NO";
                        ddldcno.DataBind();
                        ddldcno.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC Number", ""));

                        lbalert.Visible = false; // Hide alert if shown previously
                    }
                    else
                    {
                        //txtponumber.Items.Clear(); // Clear any previous data


                        lbalert.Visible = true;
                        lbalert.Text = "No Records Found";
                        ddldcno.Items.Clear();
                        ddldcno.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Dc No", ""));
                    }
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
        protected void ddldc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dcNo = ddldcno.SelectedValue;
            LoadPartNumbers(dcNo);
        }
        public void LoadCompanyName(string compId)
        {
            string query = "SELECT COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID = @COMP_ID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@COMP_ID", compId);

                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        compname.Text = result.ToString();
                    }
                    else
                    {
                        compname.Text = "Company name not found.";
                    }
                }
                catch (Exception ex)
                {
                    compname.Text = "Error: " + ex.Message;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        public void LoadPartNumbers(string dcNo)
        {
            string dcNo1 = ddldcno.SelectedValue;
            string query = "SELECT DISTINCT (PART_NO  + ' | ' + PART_NAME) as Part_No_Name  FROM DC_DETAILS WHERE DC_NO = @dcNo  AND (STATUS = 'DC') ";


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@dcNo", dcNo1);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        if (dt.Rows.Count > 0)
                        {
                            ddlPartno_name.Visible = true;
                            ddlPartno_name.DataSource = dt;
                            ddlPartno_name.DataTextField = "Part_No_Name"; // Display Name
                            ddlPartno_name.DataValueField = "Part_No_Name";  // Hidden Value
                            ddlPartno_name.DataBind();
                            ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Part --", "0"));

                            string _userId = Session["id"]?.ToString();
                            if (!string.IsNullOrEmpty(_userId))
                            {
                                string[] privileges = GetPrivileges(_userId);
                                if (privileges.Length > 65 && privileges[65] == "2")
                                {
                                    Add.Visible = true;
                                    clear.Visible = true;
                                }
                                else
                                {
                                    Add.Visible = false;
                                    clear.Visible = false;
                                }
                            }

                        }
                        else
                        {

                            lbalert.Visible = true;
                            lbalert.Text = "No Record Found";
                            ddlPartno_name.Items.Clear();  // Safely clear the dropdown
                            ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Part --", "0")); // Optional default item
                        }


                        //Add.Visible = true;
                        //clear.Visible = true;
                        //ddlStore.Visible = true;
                        //StoreSection.Visible = true;
                        //Save.Visible = true;
                        //qualitySection.Visible = true;
                    }
                }

            }
        }
        protected void Clear_Click(object sender, EventArgs e)
        {
       
            txtvechicleno.Text = "";
            txtdcinvoiceno.Text = "";
            txtinvdcdate.Text = "";
            ddldcno.Items.Clear();
            if (ddlPartno_name.Items.Count > 0)
                ddlPartno_name.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")

            // Disable the Add button after clearing
            string _userId = Session["id"]?.ToString();
            if (!string.IsNullOrEmpty(_userId))
            {
                string[] privileges = GetPrivileges(_userId);
                if (privileges.Length > 65 && privileges[65] == "2")
                {
                    Add.Visible = true;
                    clear.Visible = true;

                }
                else
                {
                    Add.Visible = false;
                    clear.Visible = false;
                }
            }
        }


        protected string userrights()
        {
            con.Open();
            string qry = "SELECT * FROM USER_MASTER where [USER_ID]='" + Session["id"] + "' ";
            SqlDataReader rdr = Utilities.executeQuery(qry);
            string userrights = null;
            string accessRight = null;
            if (rdr.Read())
            {
                userrights = rdr["WEBPRIVILEGE"].ToString();
                string[] privilege = userrights.Split(',');
                accessRight = privilege[8];
            }
            rdr.Close();
            con.Close();
            return accessRight;
        }



        protected void Add_Click(object sender, EventArgs e)
        {
            //Validationtextox();
            decimal totalPoQty = 0;
            decimal totalPoBalQty = 0;
            bool isDifferent = false;
            decimal shi = decimal.MinValue; // Max value ni store cheyyadaniki
            foreach (GridViewRow gvrow in GridView1.Rows)
            {
                if (gvrow.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtPoQty = gvrow.FindControl("txtPOQty") as TextBox;
                    TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                    decimal poQty = decimal.TryParse(txtPoQty?.Text, out decimal qty) ? qty : 0;
                    decimal balQty = decimal.TryParse(txtBalQty?.Text, out decimal bQty) ? bQty : 0;
                    // Add to totals
                    totalPoQty += poQty;
                    totalPoBalQty += balQty;
                    // Check if PO QTY and PO BAL QTY are different
                    if (poQty != balQty)
                    {
                        isDifferent = true;
                    }
                    // Max value check for 7th column (balQty)
                    if (balQty > shi)
                    {
                        shi = balQty;
                    }
                }
            }
            // Input validation for text boxes
            if (isDifferent)
            {
                // Initialize DataTables from ViewState
                DataTable dt = ViewState["GridData"] as DataTable;
                DataTable dt1 = ViewState["GridData1"] as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    dt = CreateDataTable();
                }
                if (dt1 == null || dt1.Rows.Count == 0)
                {
                    dt1 = CreateDataTable1();
                }
                if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter Vehicle No ";
                    txtvechicleno.Focus();
                    goto UpdateUI;
                }
                else if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter DC/Invoice No ";
                    txtdcinvoiceno.Focus();
                    goto UpdateUI;
                }
                else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter DC/Invoice Date ";
                    txtinvdcdate.Focus();
                    goto UpdateUI;
                }
                foreach (GridViewRow gvrow in GridView1.Rows)
                {
                    TextBox txtindcqty = gvrow.Cells[6].FindControl("txtinvdcqty") as TextBox;
                    TextBox txtactualqty = gvrow.Cells[7].FindControl("txtactqty") as TextBox;
                    if (string.IsNullOrWhiteSpace(txtindcqty.Text))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Invoice/DC Quantity Can't be Empty";
                        txtindcqty.Text = "";
                        txtindcqty.BorderColor = System.Drawing.Color.Red;
                        goto UpdateUI;
                    }
                    if (string.IsNullOrWhiteSpace(txtactualqty.Text))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Actual Quantity Can't be Empty";
                        txtactualqty.Text = "";
                        txtactualqty.BorderColor = System.Drawing.Color.Red;
                        goto UpdateUI;
                    }
                    if (Convert.ToDecimal(txtindcqty.Text) > Convert.ToDecimal((gvrow.Cells[4].FindControl("txtBalQty") as TextBox).Text))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "INV/DC Qty Can't be More Than BAL Qty";
                        txtindcqty.Text = "";
                        txtindcqty.BorderColor = System.Drawing.Color.Red;
                        goto UpdateUI;
                    }
                }
                // Track cumulative actual quantities per part in dt
                Dictionary<(string partId, string dcNo), decimal> dtCumulativeQty = new Dictionary<(string, string), decimal>();
                // Populating the dictionary
                foreach (DataRow row in dt.Rows)
                {
                    string partId = row["PO_PART_NO"].ToString();
                    string dcNo = row["DC_NO"].ToString();
                    decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;
                    var key = (partId, dcNo);
                    if (dtCumulativeQty.ContainsKey(key))
                        dtCumulativeQty[key] += qty;
                    else
                        dtCumulativeQty[key] = qty;
                }
                // Database connection
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    // Validate invoice number in database
                    string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @invdcno AND STATUS !='CANCEL'";
                    using (SqlCommand cmd4 = new SqlCommand(query5, con))
                    {
                        cmd4.Parameters.AddWithValue("@compname", compname.Text);
                        cmd4.Parameters.AddWithValue("@invdcno", txtdcinvoiceno.Text);
                        int count = (int)cmd4.ExecuteScalar();
                        if (count > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Invoice number already exists for this customer.";
                            goto UpdateUI;
                        }
                    }
                    // Process GridView rows
                    int sNo = dt.Rows.Count + 1; // Incremental SNo for dt
                    int sNo1 = dt1.Rows.Count + 1; // Incremental SNo for dt1
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        if (rowS.RowType == DataControlRowType.DataRow)
                        {
                            // Extract data from cells
                            string dcNo = rowS.Cells[0].Text.Trim(); // DC_NO
                            string partId = rowS.Cells[1].Text.Trim(); // PO_PART_NO
                            string partName = rowS.Cells[2].Text.Trim(); // PO_PART_NAME
                            decimal sgst = decimal.TryParse(rowS.Cells[8].Text.Trim(), out decimal d4) ? d4 : 0; // PO_SGST_PER
                            decimal cgst = decimal.TryParse(rowS.Cells[9].Text.Trim(), out decimal d5) ? d5 : 0; // PO_CGST_PER
                            decimal igst = decimal.TryParse(rowS.Cells[10].Text.Trim(), out decimal d6) ? d6 : 0; // PO_IGST_PER
                                                                                                                  // Extract data from TextBox controls
                            TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                            TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                            TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                            TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                            TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                            TextBox txtbatchno = rowS.Cells[10].FindControl("txtbatchno") as TextBox; // May be null if not in GridView
                                                                                                      // Parse quantities
                            decimal invDcQty = 0;
                            decimal actQty = 0;
                            bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                            bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;
                            decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            decimal rate = actQty1;
                            decimal exe = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                            decimal totalAmount = actQty * actQty1;
                            decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;
                            // Use empty string for PO_NO since it's not in GridView
                            string poNo = string.Empty; // Or source from another control if available
                                                        // Validate total actual quantity
                            bool isDuplicatePart = dt.AsEnumerable().Any(row => row["PO_PART_NO"].ToString() == partId && row["DC_NO"].ToString() == dcNo);
                            if (isDuplicatePart)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Part No: {partId} with DC No: {dcNo} already added.";
                                goto UpdateUI;
                            }
                            var lookupKey = (partId, dcNo);
                            decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                            decimal totalActualQty = existingQtyInDt + actQty;
                            if (invDcQty < actQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Inv QtyKg Not Greater Than Inv Qty";
                                txtactqty.Text = "";
                                txtactqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }
                            if ((Convert.ToDecimal(txtpobalqty.Text.ToString()) < Convert.ToDecimal(txtinvdcqty.Text.ToString())))
                            {
                                lbalert.Visible = true;
                                lbalert.Text = " INV/DC Qty Can't be More Than BAL Qty";
                                txtinvdcqty.Text = "";
                                txtinvdcqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }
                            if (totalActualQty > shi)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Actual Quantity for Part No: {partId} exceeds Balance Quantity ({shi})!";
                                txtactqty.Text = "";
                                txtactqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }
                            // Validate batch number if provided and control exists
                            if (txtbatchno != null && !string.IsNullOrEmpty(txtbatchno.Text))
                            {
                                string query4 = "SELECT COUNT(*) FROM GOODS_RECEIPT_DETAILS WHERE BATCH_NO = @batchno AND STATUS !='CANCEL'";
                                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                                {
                                    cmd4.Parameters.AddWithValue("@batchno", txtbatchno.Text);
                                    int count = (int)cmd4.ExecuteScalar();
                                    if (count > 0)
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = "Batch number already exists.";
                                        goto UpdateUI;
                                    }
                                }
                                bool isDuplicateBatch = dt.AsEnumerable().Any(row => row["BATCH NO"].ToString() == txtbatchno.Text.ToUpper());
                                if (isDuplicateBatch)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Batch No is already found.";
                                    goto UpdateUI;
                                }
                            }
                            // Add data to dt
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                DataRow dr = dt.NewRow();
                                dr["SNo"] = sNo++;
                                dr["DC_NO"] = dcNo;
       
                                dr["PO_PART_NO"] = partId;
                                dr["PO_PART_NAME"] = partName;
                                dr["INV_DC_QTY"] = invDcQty;
                                dr["ACTUAL_QTY"] = actQty;
                                dr["PO_QTY"] = txtpoqty.Text;
                                dr["PO_BAL_QTY"] = txtpobalqty.Text;
                                dr["RATE"] = rate;
                                dr["PO_SGST_PER"] = sgst;
                                dr["PO_CGST_PER"] = cgst;
                                dr["PO_IGST_PER"] = igst;
                                dr["TOTAL_AMOUNT"] = totalAmount;
                                dt.Rows.Add(dr);
                                // Update cumulative quantity
                                var key = (partId, dcNo);
                                if (dtCumulativeQty.ContainsKey(key))
                                    dtCumulativeQty[key] += actQty;
                                else
                                    dtCumulativeQty[key] = actQty;
                            }
                            // Add data to dt1
                            
                        }
                    }
                }
            UpdateUI:
                // Save DataTables to ViewState and rebind GridViews
                ViewState["GridData"] = dt;
                ViewState["GridData1"] = dt1;
                BindGrid(dt);
                BindGrid1(dt1);
                ddlcomidname.Enabled = false;
                // Update UI visibility
                if (dt.Rows.Count == 0)
                {
                    ddlStore.Visible = false;

                    StoreSection.Visible = false;
                    Save.Visible = false;
     
                }
                else
                {

                    ddlStore.Visible = true;

                    StoreSection.Visible = true;
                    Save.Visible = true;
                    ddlPartno_name.Visible = true;
                    ddlcomidname.Enabled = false;
                }
                Add.Visible = true;
                clear.Visible = true;
                ddlPartno_name.Visible = true;
            }
            else
            {
                // Initialize DataTables from ViewState
                DataTable dt = ViewState["GridData"] as DataTable;
                DataTable dt1 = ViewState["GridData1"] as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    dt = CreateDataTable();
                }
                if (dt1 == null || dt1.Rows.Count == 0)
                {
                    dt1 = CreateDataTable1();
                }
                if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter Vehicle No ";
                    txtvechicleno.Focus();
                    goto UpdateUI;
                }
                else if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter DC/Invoice No ";
                    txtdcinvoiceno.Focus();
                    goto UpdateUI;
                }
                else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter DC/Invoice Date ";
                    txtinvdcdate.Focus();
                    goto UpdateUI;
                }
                foreach (GridViewRow gvrow in GridView1.Rows)
                {
                    TextBox txtindcqty = gvrow.Cells[6].FindControl("txtinvdcqty") as TextBox;
                    TextBox txtactualqty = gvrow.Cells[7].FindControl("txtactqty") as TextBox;
                    if (string.IsNullOrWhiteSpace(txtindcqty.Text))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Invoice/DC Quantity Can't be Empty";
                        txtindcqty.Text = "";
                        txtindcqty.BorderColor = System.Drawing.Color.Red;
                        goto UpdateUI;
                    }
                    if (string.IsNullOrWhiteSpace(txtactualqty.Text))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Actual Quantity Can't be Empty";
                        txtactualqty.Text = "";
                        txtactualqty.BorderColor = System.Drawing.Color.Red;
                        goto UpdateUI;
                    }
                    if (Convert.ToDecimal(txtindcqty.Text) > Convert.ToDecimal((gvrow.Cells[4].FindControl("txtBalQty") as TextBox).Text))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "INV/DC Qty Can't be More Than BAL Qty";
                        txtindcqty.Text = "";
                        txtindcqty.BorderColor = System.Drawing.Color.Red;
                        goto UpdateUI;
                    }
                }
                // Corrected dictionary declaration
                Dictionary<(string partId, string dcNo), decimal> dtCumulativeQty = new Dictionary<(string, string), decimal>();
                // Populating the dictionary
                foreach (DataRow row in dt.Rows)
                {
                    string partId = row["PO_PART_NO"].ToString();
                    string dcNo = row["DC_NO"].ToString();
                    decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;
                    var key = (partId, dcNo);
                    if (dtCumulativeQty.ContainsKey(key))
                        dtCumulativeQty[key] += qty;
                    else
                        dtCumulativeQty[key] = qty;
                }
                // Database connection
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    // Validate invoice number in database
                    string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @invdcno AND STATUS !='CANCEL'";
                    using (SqlCommand cmd4 = new SqlCommand(query5, con))
                    {
                        cmd4.Parameters.AddWithValue("@compname", compname.Text);
                        cmd4.Parameters.AddWithValue("@invdcno", txtdcinvoiceno.Text);
                        int count = (int)cmd4.ExecuteScalar();
                        if (count > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Invoice number already exists for this customer.";
                            goto UpdateUI;
                        }
                    }
                    // Process GridView rows
                    int sNo = dt.Rows.Count + 1; // Incremental SNo for dt
                    int sNo1 = dt1.Rows.Count + 1; // Incremental SNo for dt1
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        if (rowS.RowType == DataControlRowType.DataRow)
                        {
                            // Extract data from cells
                            string dcNo = rowS.Cells[0].Text.Trim(); // DC_NO
                            string partId = rowS.Cells[1].Text.Trim(); // PO_PART_NO
                            string partName = rowS.Cells[2].Text.Trim(); // PO_PART_NAME
                            decimal sgst = decimal.TryParse(rowS.Cells[8].Text.Trim(), out decimal d4) ? d4 : 0; // PO_SGST_PER
                            decimal cgst = decimal.TryParse(rowS.Cells[9].Text.Trim(), out decimal d5) ? d5 : 0; // PO_CGST_PER
                            decimal igst = decimal.TryParse(rowS.Cells[10].Text.Trim(), out decimal d6) ? d6 : 0; // PO_IGST_PER
                                                                                                                  // Extract data from TextBox controls
                            TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                            TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                            TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                            TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                            TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                            TextBox txtbatchno = rowS.Cells[10].FindControl("txtbatchno") as TextBox; // May be null if not in GridView
                                                                                                      // Parse quantities
                            decimal invDcQty = 0;
                            decimal actQty = 0;
                            bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                            bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;
                            decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            decimal rate = actQty1;
                            decimal exe = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                            decimal totalAmount = actQty * actQty1;
                            decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;
                            // Use empty string for PO_NO since it's not in GridView
                            string poNo = string.Empty; // Or source from another control if available
                                                        // Validate total actual quantity
                            bool isDuplicatePart = dt.AsEnumerable().Any(row => row["PO_PART_NO"].ToString() == partId && row["DC_NO"].ToString() == dcNo);
                            if (isDuplicatePart)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Part No: {partId} with DC No: {dcNo} already added.";
                                goto UpdateUI;
                            }
                            var lookupKey = (partId, dcNo);
                            decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                            decimal totalActualQty = existingQtyInDt + actQty;
                            if (invDcQty < actQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Actuall Qty Not Greater Than Inv Qty";
                                txtactqty.Text = "";
                                txtactqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }
                            if ((Convert.ToDecimal(txtpobalqty.Text.ToString()) < Convert.ToDecimal(txtinvdcqty.Text.ToString())))
                            {
                                lbalert.Visible = true;
                                lbalert.Text = " INV/DC Qty Can't be More Than BAL Qty";
                                txtinvdcqty.Text = "";
                                txtinvdcqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }
                            if (totalActualQty > balQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Actual Quantity for Part No: {partId} exceeds Balance Quantity ({balQty})!";
                                txtactqty.Text = "";
                                txtactqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }
                            // Validate batch number if provided and control exists
                            if (txtbatchno != null && !string.IsNullOrEmpty(txtbatchno.Text))
                            {
                                string query4 = "SELECT COUNT(*) FROM GOODS_RECEIPT_DETAILS WHERE BATCH_NO = @batchno AND STATUS !='CANCEL'";
                                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                                {
                                    cmd4.Parameters.AddWithValue("@batchno", txtbatchno.Text);
                                    int count = (int)cmd4.ExecuteScalar();
                                    if (count > 0)
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = "Batch number already exists.";
                                        goto UpdateUI;
                                    }
                                }
                                bool isDuplicateBatch = dt.AsEnumerable().Any(row => row["BATCH NO"].ToString() == txtbatchno.Text.ToUpper());
                                if (isDuplicateBatch)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Batch No is already found.";
                                    goto UpdateUI;
                                }
                            }
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                // Add data to dt
                                DataRow dr = dt.NewRow();
                                dr["SNo"] = sNo++;
                                dr["DC_NO"] = dcNo;

                                dr["PO_PART_NO"] = partId;
                                dr["PO_PART_NAME"] = partName;
                                dr["INV_DC_QTY"] = invDcQty;
                                dr["ACTUAL_QTY"] = actQty;
                                dr["PO_QTY"] = txtpoqty.Text;
                                dr["PO_BAL_QTY"] = txtpobalqty.Text;
                                dr["RATE"] = rate;
                                dr["PO_SGST_PER"] = sgst;
                                dr["PO_CGST_PER"] = cgst;
                                dr["PO_IGST_PER"] = igst;
                                dr["TOTAL_AMOUNT"] = totalAmount;
                                dt.Rows.Add(dr);
                                // Update cumulative quantity
                                var key = (partId, dcNo);
                                if (dtCumulativeQty.ContainsKey(key))
                                    dtCumulativeQty[key] += actQty;
                                else
                                    dtCumulativeQty[key] = actQty;
                            }
                            
                        }
                    }
                }
            UpdateUI:
                // Save DataTables to ViewState and rebind GridViews
                ViewState["GridData"] = dt;
                ViewState["GridData1"] = dt1;
                BindGrid(dt);
                BindGrid1(dt1);
                ddlcomidname.Enabled = false;
                // Update UI visibility
                if (dt.Rows.Count == 0)
                {
                    ddlStore.Visible = false;

                    StoreSection.Visible = false;
                    Save.Visible = false;
  
                }
                else
                {
         
                    ddlStore.Visible = true;

                    StoreSection.Visible = true;
                    Save.Visible = true;
                    ddlPartno_name.Visible = true;
                    ddlcomidname.Enabled = false;
                }
                Add.Visible = true;
                clear.Visible = true;
                ddlPartno_name.Visible = true;
            }
        }
        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            string trolleyname;
            string trolleywt;

            foreach (GridViewRow gvrow in GridView1.Rows)
            {
                Validationtextox();
                Add.Visible = true;
                clear.Visible = true;
                if (lbalert.Visible)
                {
                    CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                    chkbox.Checked = false;
                    return;
                }
                CheckBox chk = (CheckBox)gvrow.FindControl("chkSelect");
                if (chk != null && chk.Checked)
                {
                    TextBox txtindcqty = gvrow.Cells[7].FindControl("txtinvdcqty") as TextBox;
                    TextBox txtactualqty = gvrow.Cells[8].FindControl("txtactqty") as TextBox;
                    TextBox txtinputqty = gvrow.Cells[9].FindControl("txtinputqty") as TextBox;
                    TextBox txtmcnumber = gvrow.Cells[10].FindControl("txtmcnumber") as TextBox;
                    TextBox txtmillcode = gvrow.Cells[11].FindControl("txtmillcode") as TextBox;
                    TextBox txtbatchno = gvrow.Cells[12].FindControl("txtbatchno") as TextBox;

                    if ((string.IsNullOrWhiteSpace(txtindcqty.Text)))  // CHECK INV/DC QTY IS EMPTY
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Invoice/DC Quantity Can't be Empty";
                        CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                        chkbox.Checked = false;
                        TextBox txtindcqtys = gvrow.Cells[7].FindControl("txtinvdcqty") as TextBox;
                        txtindcqtys.Text = "";
                        txtindcqtys.BorderColor = System.Drawing.Color.Red;
                        return;
                    }

                }
            }
        }

        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SNo", typeof(int));
            dt.Columns.Add("DC_NO", typeof(string));
            dt.Columns.Add("PO_NO", typeof(string));
            dt.Columns.Add("PO_PART_NO", typeof(string));
            dt.Columns.Add("PO_PART_NAME", typeof(string));
            dt.Columns.Add("INV_DC_QTY", typeof(decimal));
            dt.Columns.Add("ACTUAL_QTY", typeof(decimal));
            dt.Columns.Add("PO_QTY", typeof(string));
            dt.Columns.Add("PO_BAL_QTY", typeof(string));
            dt.Columns.Add("RATE", typeof(decimal));

            dt.Columns.Add("PO_SGST_PER", typeof(decimal));
            dt.Columns.Add("PO_CGST_PER", typeof(decimal));
            dt.Columns.Add("PO_IGST_PER", typeof(decimal));
            dt.Columns.Add("TOTAL_AMOUNT", typeof(decimal));
            return dt;
        }
        private DataTable CreateDataTable1()
        {
            // Create a new DataTable
            DataTable dt1 = new DataTable();

            // Define the columns in the DataTable to match your GridView
            dt1.Columns.Add("SNo", typeof(int));               // Serial Number
            dt1.Columns.Add("DC_NO", typeof(string));
            dt1.Columns.Add("PO_NO", typeof(string));          // PO Number
            dt1.Columns.Add("PO_PART_NO", typeof(string));     // Part No
            dt1.Columns.Add("PO_PART_NAME", typeof(string));   // Part Name
            dt1.Columns.Add("ACTUAL_QTY", typeof(string));     // Actual Quantity
            dt1.Columns.Add("REJECTED_QTY", typeof(string));  // Rejected Quantity
            dt1.Columns.Add("REMARKS", typeof(string));        // Remarks

            return dt1;
        }

        private void BindGrid1(DataTable dt1)
        {
            // Bind the updated DataTable to the GridView

        }

        private void BindGrid(DataTable dt)
        {
            adddetails.DataSource = dt;
            adddetails.DataBind();
        }

        public void store()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("SELECT ID, (STORE_NAME + ' - ' + RACK_NO) AS StoreRack FROM STORE_MASTER ORDER BY STORE_NAME, RACK_NO", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlStore.DataSource = dt2;
            ddlStore.DataTextField = "StoreRack"; // Display Store Name + Rack No
            ddlStore.DataValueField = "ID";       // Store the ID
            ddlStore.DataBind();
            con.Close();
        }

        public class FirstGridData
        {
            public string DCNumber { get; set; }

            public string PartNumber { get; set; }
            public string PartName { get; set; }
            public string InvoiceQuantity { get; set; }
            public string ActualQuantity { get; set; }
            public string POQuantity { get; set; }
            public string POBalQuantity { get; set; }
            public string Rate { get; set; }
            public string SGST { get; set; }
            public string CGST { get; set; }
            public string IGST { get; set; }
            public string TotalAmount { get; set; }
        }

        public class SecondGridData
        {
            public string DCNumber { get; set; }
            public string PartNumber { get; set; }
            public string PartName { get; set; }
            public string ActualQuantity { get; set; }
            public string RejectedQuantity { get; set; }
            public string Remarks { get; set; }
        }

        private List<FirstGridData> GetFirstGridData()
        {
            var firstGridDataList = new List<FirstGridData>();
            foreach (GridViewRow row in adddetails.Rows)
            {
                var data = new FirstGridData
                {
                    DCNumber = ((TextBox)row.FindControl("txtdcno")).Text,
        
                    PartNumber = ((TextBox)row.FindControl("txtpartno")).Text,
                    PartName = ((TextBox)row.FindControl("txtpartname")).Text,
                    InvoiceQuantity = ((TextBox)row.FindControl("txtindcqty")).Text,
                    ActualQuantity = ((TextBox)row.FindControl("txtactualqty")).Text,
                    POQuantity = ((TextBox)row.FindControl("txtpoqty")).Text,
                    POBalQuantity = ((TextBox)row.FindControl("txtpobalqty")).Text,
                    //InputQuantity = ((TextBox)row.FindControl("txtinputqtys")).Text,
                    //ChangeInputQuantity = ((TextBox)row.FindControl("txtchangeinputqtys")).Text,
                    Rate = ((TextBox)row.FindControl("txtrate")).Text,
                    //MCNumber = ((TextBox)row.FindControl("txtmcno")).Text,
                    //MillCode = ((TextBox)row.FindControl("txtmillcode")).Text,
                    //BatchNo = ((TextBox)row.FindControl("txtbatchno")).Text,
                    SGST = ((TextBox)row.FindControl("txtsgst")).Text,
                    CGST = ((TextBox)row.FindControl("txtcgst")).Text,
                    IGST = ((TextBox)row.FindControl("txtigst")).Text,
                    TotalAmount = ((TextBox)row.FindControl("txttotalamt")).Text
                };
                firstGridDataList.Add(data);
            }
            return firstGridDataList;
        }




        //private string GenerateNextGENumber(SqlConnection con)
        //{
        //    string lastGENumber = null;

        //    // Fetch the last GE_NO number from the database
        //    string query = "SELECT TOP 1 GE_NO FROM GOODS_RECEIPT_DETAILS ORDER BY GE_NO DESC";
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        object result = cmd.ExecuteScalar();
        //        lastGENumber = result != null ? result.ToString() : null;
        //    }

        //    // Generate the next GE_NO number
        //    if (!string.IsNullOrEmpty(lastGENumber) && long.TryParse(lastGENumber, out long lastNumber))
        //    {
        //        return (lastNumber + 1).ToString();
        //    }
        //    else
        //    {
        //        return "5100000001"; // Default for first entry
        //    }
        //}
        //private string GenerateNextGRNumber(SqlConnection con)
        //{
        //    string lastGRNumber = null;

        //    // Fetch the last GR_NO number from the database
        //    string query = "SELECT TOP 1 GR_NO FROM GOODS_RECEIPT_DETAILS ORDER BY GR_NO DESC";
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        object result = cmd.ExecuteScalar();
        //        lastGRNumber = result != null ? result.ToString() : null;
        //    }

        //    // Generate the next GR_NO number
        //    if (!string.IsNullOrEmpty(lastGRNumber) && long.TryParse(lastGRNumber, out long lastNumber))
        //    {
        //        return (lastNumber + 1).ToString();
        //    }
        //    else
        //    {
        //        return "5200000001"; // Default for first entry
        //    }
        //}
        //private string GenerateNextQCNumber(SqlConnection con)
        //{
        //    string lastGRNumber = null;
        //    string query = "SELECT TOP 1 QC_NO FROM QUALITY_TRANSACTION ORDER BY QC_NO DESC";
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        object result = cmd.ExecuteScalar();
        //        lastGRNumber = result != null ? result.ToString() : null;
        //    }

        //    if (!string.IsNullOrEmpty(lastGRNumber) && lastGRNumber.StartsWith("QC"))
        //    {
        //        int lastNumber = int.Parse(lastGRNumber.Substring(2));
        //        return "QC" + (lastNumber + 1).ToString("D4");
        //    }
        //    else
        //    {
        //        return "QC0001"; // Default for first entry
        //    }
        //}
        protected void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vehicle No";
                txtvechicleno.Focus();
                Save.Visible = true;
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice No";
                txtdcinvoiceno.Focus();
                Save.Visible = true;
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice Date";
                txtinvdcdate.Focus();
                Save.Visible = true;
                return;
            }

            Add.Visible = true;
            clear.Visible = true;
            var firstGridData = GetFirstGridData();
            string store = ddlStore.SelectedItem.ToString();
            string ponumber = "";
            string partnumber = "";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Pass the transaction to the number-generating methods
                        string nextGENumber = GenerateNextGENumber(conn, transaction);
                        string nextGRNumber = GenerateNextGRNumber(conn, transaction);
                        string nextQCNumber = GenerateNextQCNumber(conn, transaction);

                        foreach (var item in firstGridData)
                        {
                            string dcnumber = item.DCNumber;
                            partnumber = item.PartNumber;
                            decimal poqty = Convert.ToDecimal(item.POBalQuantity);
                            decimal acqty = Convert.ToDecimal(item.InvoiceQuantity);
                            decimal coilqty = Convert.ToDecimal(item.ActualQuantity);
                            decimal balsheet = poqty - acqty;
                            decimal balcoil = poqty - coilqty;
                            decimal sgst = Convert.ToDecimal(item.SGST);
                            decimal cgst = Convert.ToDecimal(item.CGST);
                            decimal igst = Convert.ToDecimal(item.IGST);
                            decimal price = Convert.ToDecimal(item.TotalAmount);
                            string sgstamt = (price * sgst / 100).ToString("0.00");
                            string cgstamt = (price * cgst / 100).ToString("0.00");
                            string igstamt = (price * igst / 100).ToString("0.00");

                            // GOODS_RECEIPT_DETAILS Insert
                            string query1 = @"
                        INSERT INTO GOODS_RECEIPT_DETAILS 
                        (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, DC_NO, PART_NO, PART_NAME, INV_DCQTY, ACTUAL_QTY, 
                         RATE, MC_NO, MILL_CODE, SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE, 
                         TOTAL_AMT, USERSTAMP, TIMESTAMP, COMP_NAME, Duty) 
                        VALUES 
                        (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @DCNumber, @PartNumber, @PartName, 
                         @InvoiceQty, @ActualQty, @Rate, @MCNumber, @MillCode, @SGST, @CGST, @IGST, @SGSTAmt, 
                         @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp, @compname, @duty)";

                            using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            {
                                cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                cmd1.Parameters.AddWithValue("@PONumber", ponumber);
                                cmd1.Parameters.AddWithValue("@DCNumber", item.DCNumber);
                                cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                cmd1.Parameters.AddWithValue("@InvoiceQty", item.InvoiceQuantity);
                                cmd1.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                cmd1.Parameters.AddWithValue("@Rate", item.Rate);
                                cmd1.Parameters.AddWithValue("@MCNumber", "0");
                                cmd1.Parameters.AddWithValue("@MillCode", "0");
                                cmd1.Parameters.AddWithValue("@SGST", sgst);
                                cmd1.Parameters.AddWithValue("@CGST", cgst);
                                cmd1.Parameters.AddWithValue("@IGST", igst);
                                cmd1.Parameters.AddWithValue("@SGSTAmt", sgstamt);
                                cmd1.Parameters.AddWithValue("@CGSTAmt", cgstamt);
                                cmd1.Parameters.AddWithValue("@IGSTAmt", igstamt);
                                cmd1.Parameters.AddWithValue("@TotalAmt", item.TotalAmount);
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                cmd1.Parameters.AddWithValue("@compname", compname.Text.Trim());
                                cmd1.Parameters.AddWithValue("@duty", txtexcise.Text);
                                cmd1.ExecuteNonQuery();
                            }

                            // Fetch MATERIAL_TYPE
                            string mattype = "";
                            string partQuery = "SELECT MATERIAL_TYPE FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlCommand cmd = new SqlCommand(partQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                using (SqlDataReader rdr1 = cmd.ExecuteReader())
                                {
                                    if (rdr1.Read())
                                    {
                                        mattype = rdr1["MATERIAL_TYPE"].ToString();
                                    }
                                    rdr1.Close(); // Explicitly close the reader
                                }
                            }

                            // STORE_TRANSACTION Update/Insert
                            decimal actqtys = Math.Round(Convert.ToDecimal(item.ActualQuantity), 2);
                            decimal invqty = Convert.ToDecimal(item.InvoiceQuantity);
                            bool exists = false;
                            string existingGRNo = "";

                            string storeQuery = @"
                        SELECT TOP 1 st.GR_NO
                        FROM STORE_TRANSACTION st
                        INNER JOIN GOODS_RECEIPT_DETAILS grd
                            ON st.GR_NO = grd.GR_NO
                           AND st.PART_NO = grd.PART_NO
                        WHERE st.PART_NO = @PartNo
                        ORDER BY grd.GR_DATE DESC";

                            using (SqlCommand storeCmd = new SqlCommand(storeQuery, conn, transaction))
                            {
                                storeCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                using (SqlDataReader storeRdr = storeCmd.ExecuteReader())
                                {
                                    if (storeRdr.Read())
                                    {
                                        exists = true;
                                        existingGRNo = storeRdr["GR_NO"].ToString();
                                    }
                                    storeRdr.Close(); // Explicitly close the reader
                                }
                            }

                            if (exists)
                            {
                                string updateStoreQuery = @"
                            UPDATE STORE_TRANSACTION
                            SET QTY = QTY + @AddQty
                            WHERE GR_NO = @GRNumber AND PART_NO = @PartNo";
                                using (SqlCommand updateStoreCmd = new SqlCommand(updateStoreQuery, conn, transaction))
                                {
                                    updateStoreCmd.Parameters.AddWithValue("@AddQty", actqtys);
                                    updateStoreCmd.Parameters.AddWithValue("@GRNumber", existingGRNo);
                                    updateStoreCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    updateStoreCmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string store_qry = @"
                            INSERT INTO STORE_TRANSACTION
                            (GR_NO, STORE_NAME, RACK_NO, PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP, STATUS, QTYKGS)
                            VALUES (@GRNumber, @Store, @RackNo, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp, @Status, @QtyINKG)";
                                using (SqlCommand cmd1 = new SqlCommand(store_qry, conn, transaction))
                                {
                                    string[] storeRack = ddlStore.SelectedItem.Text.Split('-');
                                    string storeName = storeRack[0].Trim();
                                    string rackNo = storeRack.Length > 1 ? storeRack[1].Trim() : "";
                                    cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                    cmd1.Parameters.AddWithValue("@Store", storeName);
                                    cmd1.Parameters.AddWithValue("@RackNo", rackNo);
                                    cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                    cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                    cmd1.Parameters.AddWithValue("@Qty", actqtys);
                                    cmd1.Parameters.AddWithValue("@QtyINKG", actqtys);
                                    cmd1.Parameters.AddWithValue("@Status", "OPEN");
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                    cmd1.ExecuteNonQuery();
                                }
                            }

                            // STOCK Update/Insert
                            decimal stockqty = 0, qtykg = 0;
                            string stockpart = "SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlCommand cmd = new SqlCommand(stockpart, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                using (SqlDataReader rdr = cmd.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        stockqty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
                                        qtykg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;
                                    }
                                    rdr.Close(); // Explicitly close the reader
                                }
                            }

                            decimal totqty = stockqty + actqtys;
                            decimal totinputqty = qtykg + actqtys;

                            if (stockqty > 0 || qtykg > 0)
                            {
                                string updqry = "UPDATE STOCK SET QTY = @Qty, QTY_KG = @totQty WHERE PART_ID = @PartNo";
                                using (SqlCommand _cmd = new SqlCommand(updqry, conn, transaction))
                                {
                                    _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    _cmd.Parameters.AddWithValue("@Qty", totqty);
                                    _cmd.Parameters.AddWithValue("@totQty", totinputqty);
                                    _cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string insertqry = "INSERT INTO STOCK (PART_ID, QTY, F_STATUS, F_USER_STAMP, F_TIME_STAMP, QTY_KG) VALUES (@PartNo, @Qty, @Status, @Userstamp, @Timestamp, @totQty)";
                                using (SqlCommand _cmd = new SqlCommand(insertqry, conn, transaction))
                                {
                                    _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    _cmd.Parameters.AddWithValue("@Qty", actqtys);
                                    _cmd.Parameters.AddWithValue("@totQty", actqtys);
                                    _cmd.Parameters.AddWithValue("@Status", "NEW");
                                    _cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    _cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                    _cmd.ExecuteNonQuery();
                                }
                            }

                            // STOCK_LEDGER Update/Insert
                            DateTime currentDate = DateTime.Today;
                            if (!string.IsNullOrEmpty(item.PartNumber) && item.ActualQuantity != null)
                            {
                                // Check if ledger record exists for the current date
                                bool ledgerRecordExists = false;
                                string checkLedgerQuery = @"
                            SELECT COUNT(*)
                            FROM STOCK_LEDGER
                            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, conn, transaction))
                                {
                                    checkLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                    ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                                }

                                // Fetch previous day's stock quantities
                                decimal openingStockQty = 0;
                                decimal openingStockValue = 0;
                                string previousDayQuery = @"
                            SELECT ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
                            FROM STOCK_LEDGER
                            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @PreviousDay";
                                using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, conn, transaction))
                                {
                                    previousDayCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    previousDayCmd.Parameters.AddWithValue("@PreviousDay", currentDate.AddDays(-1));
                                    using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            openingStockQty = reader.GetDecimal(0);
                                            openingStockValue = reader.GetDecimal(1);
                                        }
                                        reader.Close(); // Explicitly close the reader
                                    }
                                }

                                // Calculate receipt value
                                decimal receiptValue = item.Rate != null && item.ActualQuantity != null
                                    ? Math.Round(Convert.ToDecimal(item.ActualQuantity) * Convert.ToDecimal(item.Rate), 2)
                                    : 0;

                                // Update or insert into STOCK_LEDGER
                                if (ledgerRecordExists)
                                {
                                    string updateLedgerQuery = @"
                                UPDATE STOCK_LEDGER
                                SET RECEIPT_QTY = RECEIPT_QTY + @ReceivedQty,
                                    RECEIPT_VALUE = RECEIPT_VALUE + @ReceiptValue,
                                    [TIMESTAMP] = @Now,
                                    USER_STAMP = @User
                                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                    using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, conn, transaction))
                                    {
                                        updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", item.ActualQuantity);
                                        updateLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
                                        updateLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                        updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                        updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                        updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                        updateLedgerCmd.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    string insertLedgerQuery = @"
                                INSERT INTO STOCK_LEDGER
                                (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
                                 [TIMESTAMP], USER_STAMP)
                                VALUES
                                (@PartNo, @OpeningStockQty, @OpeningStockValue, @ReceivedQty, @ReceiptValue,
                                 @Now, @User)";
                                    using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, conn, transaction))
                                    {
                                        insertLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                        insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", item.ActualQuantity);
                                        insertLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
                                        insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                        insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                        insertLedgerCmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            // DC_DETAILS Update
                            decimal input_qty = Math.Round(mattype == "SHEET" ? acqty : coilqty, 2);
                            const decimal maxDecimal18_2 = 9999999999999999.99M;
                            if (input_qty > maxDecimal18_2)
                            {
                                throw new OverflowException($"Input quantity exceeds limit for PartNumber: {item.PartNumber}");
                            }

                            string update_dc_qry = @"
                        UPDATE DC_DETAILS
                        SET BAL_QTY = CAST(CAST(ISNULL(TRY_CAST(BAL_QTY AS DECIMAL(18,2)), 0) - @InputQty AS DECIMAL(18,2)) AS VARCHAR),
                            INWARD_QTY = CAST(CAST(ISNULL(TRY_CAST(INWARD_QTY AS DECIMAL(18,2)), 0) + @InputQty AS DECIMAL(18,2)) AS VARCHAR),
                            INWARD_DATE = @InwardDate,
                            INWARD_DCNO = @INWARD_DCNO,
                            INWARD_DC_TIMESTAMP = @InwardDCTimestamp,
                            STATUS = CASE WHEN ISNULL(TRY_CAST(BAL_QTY AS DECIMAL(18,2)), 0) - @InputQty = 0 THEN 'INWARD DC' ELSE STATUS END
                        WHERE DC_NO = @DCNumber AND PART_NO = @PartNumber";
                            using (SqlCommand cmd_update_dc = new SqlCommand(update_dc_qry, conn, transaction))
                            {
                                cmd_update_dc.Parameters.AddWithValue("@InputQty", input_qty);
                                cmd_update_dc.Parameters.AddWithValue("@DCNumber", item.DCNumber ?? string.Empty);
                                cmd_update_dc.Parameters.AddWithValue("@PartNumber", item.PartNumber ?? string.Empty);
                                cmd_update_dc.Parameters.AddWithValue("@InwardDate", DateTime.Now);
                                cmd_update_dc.Parameters.AddWithValue("@INWARD_DCNO", txtdcinvoiceno.Text?.Trim() ?? string.Empty);
                                cmd_update_dc.Parameters.AddWithValue("@InwardDCTimestamp", DateTime.TryParse(txtinvdcdate.Text, out var dcInvDate) ? dcInvDate : (object)DBNull.Value);
                                cmd_update_dc.ExecuteNonQuery();
                            }

                            // Check and update DC status
                            string checkDCBalanceQuery = "SELECT COUNT(*) FROM DC_DETAILS WHERE DC_NO = @DCNumber AND TRY_CAST(BAL_QTY AS DECIMAL(18,4)) > 0";
                            using (SqlCommand checkCmd_dc = new SqlCommand(checkDCBalanceQuery, conn, transaction))
                            {
                                checkCmd_dc.Parameters.AddWithValue("@DCNumber", item.DCNumber);
                                int nonZeroCount_dc = (int)checkCmd_dc.ExecuteScalar();
                                if (nonZeroCount_dc == 0)
                                {
                                    string updateDCStatusQuery = "UPDATE DC SET STATUS = 'INWARD DC' WHERE DC_NO = @DCNumber";
                                    using (SqlCommand updateCmd_dc = new SqlCommand(updateDCStatusQuery, conn, transaction))
                                    {
                                        updateCmd_dc.Parameters.AddWithValue("@DCNumber", item.DCNumber);
                                        updateCmd_dc.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // GOODS_RECEIPT Insert
                        decimal totalSGST = 0, totalCGST = 0, totalIGST = 0, totalAMT = 0;
                        string GRD_qry = @"
                    SELECT SUM(SGST_RATE) as SGST_RATE, SUM(CGST_RATE) as CGST_RATE, 
                           SUM(IGST_RATE) as IGST_RATE, SUM(TOTAL_AMT) as TOTAL_AMT 
                    FROM GOODS_RECEIPT_DETAILS 
                    WHERE GE_NO = @GENumber";
                        using (SqlCommand cmd = new SqlCommand(GRD_qry, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@GENumber", nextGENumber);
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    totalSGST = rdr["SGST_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr["SGST_RATE"]) : 0;
                                    totalCGST = rdr["CGST_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr["CGST_RATE"]) : 0;
                                    totalIGST = rdr["IGST_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr["IGST_RATE"]) : 0;
                                    totalAMT = rdr["TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr["TOTAL_AMT"]) : 0;
                                }
                                rdr.Close(); // Explicitly close the reader
                            }
                        }

                        decimal taxamt = totalSGST + totalCGST + totalIGST;
                        decimal netamt = taxamt + totalAMT;

                        string cmpid = "", cmpname = "";
                        string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                        using (SqlCommand cmd4 = new SqlCommand(query4, conn, transaction))
                        {
                            cmd4.Parameters.AddWithValue("@PONo", ponumber);
                            using (SqlDataReader rdr4 = cmd4.ExecuteReader())
                            {
                                if (rdr4.Read())
                                {
                                    cmpid = rdr4["PO_COMPANYID"]?.ToString() ?? "";
                                    cmpname = rdr4["PO_COMPANYNAME"]?.ToString() ?? "";
                                }
                                rdr4.Close(); // Explicitly close the reader
                            }
                        }

                        string query2 = @"
                    INSERT INTO GOODS_RECEIPT 
                    (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, INV_DC_NO, INV_DC_DATE, COMPANY_ID, COMPANY_NAME, 
                     VEHICLE_NO, DEPARTMENT, DIVISION, CGST_AMT, SGST_AMT, IGST_AMT, TOTAL_AMT, TAX_AMT, NET_AMT, 
                     USERSTAMP, TIMESTAMP, TYPE) 
                    VALUES 
                    (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @InvDCNo, @InvDate, @CmpId, @CmpName, 
                     @VehicleNumber, @Department, @Division, @CGST, @SGST, @IGST, @TotalAmt, @TAX_AMT, @NET_AMT, 
                     @Userstamp, @Timestamp, @type)";

                        using (SqlCommand cmd2 = new SqlCommand(query2, conn, transaction))
                        {
                            cmd2.Parameters.AddWithValue("@GENumber", nextGENumber);
                            cmd2.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                            cmd2.Parameters.AddWithValue("@PONumber", ponumber);
                            cmd2.Parameters.AddWithValue("@InvDCNo", txtdcinvoiceno.Text?.Trim() ?? "");
                            cmd2.Parameters.AddWithValue("@InvDate", DateTime.TryParse(txtinvdcdate.Text, out var invDate) ? invDate : (object)DBNull.Value);
                            cmd2.Parameters.AddWithValue("@CmpId", cmpid);
                            cmd2.Parameters.AddWithValue("@CmpName", cmpname);
                            cmd2.Parameters.AddWithValue("@VehicleNumber", txtvechicleno.Text?.Trim() ?? "");
                            cmd2.Parameters.AddWithValue("@Department", "");
                            cmd2.Parameters.AddWithValue("@Division", "");
                            cmd2.Parameters.AddWithValue("@CGST", totalCGST);
                            cmd2.Parameters.AddWithValue("@SGST", totalSGST);
                            cmd2.Parameters.AddWithValue("@IGST", totalIGST);
                            cmd2.Parameters.AddWithValue("@TotalAmt", totalAMT);
                            cmd2.Parameters.AddWithValue("@TAX_AMT", taxamt);
                            cmd2.Parameters.AddWithValue("@NET_AMT", netamt);
                            cmd2.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                            cmd2.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                            cmd2.Parameters.AddWithValue("@type", "");
                            cmd2.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        // Clear form
                        ddlcomidname.Text = "";
                        if (ddlPartno_name.Items.Count > 0)
                            ddlPartno_name.SelectedIndex = 0;
                        compname.Text = "";
                        txtvechicleno.Text = "";
                        txtdcinvoiceno.Text = "";
                        txtinvdcdate.Text = "";
                        ddlStore.SelectedIndex = 0;
                        Add.Visible = false;
                        clear.Visible = false;
                        ddlcomidname.Enabled = true;
                        ddlStore.Visible = false;
                        Save.Visible = false;
                        StoreSection.Visible = false;
                        ddldcno.Items.Clear();
                        DetailGrid();
                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;
                        ClearGrids();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        lbalert.Visible = true;
                        lbalert.Text = $"Error: {ex.Message}";
                    }
                }
            }
        }

        private string GenerateNextGENumber(SqlConnection con, SqlTransaction transaction)
        {
            string lastGENumber = null;
            string query = "SELECT TOP 1 GE_NO FROM GOODS_RECEIPT_DETAILS ORDER BY GE_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                object result = cmd.ExecuteScalar();
                lastGENumber = result != null ? result.ToString() : null;
            }
            if (!string.IsNullOrEmpty(lastGENumber) && long.TryParse(lastGENumber, out long lastNumber))
            {
                return (lastNumber + 1).ToString();
            }
            else
            {
                return "5100000001"; // Default for first entry
            }
        }

        private string GenerateNextGRNumber(SqlConnection con, SqlTransaction transaction)
        {
            string lastGRNumber = null;
            string query = "SELECT TOP 1 GR_NO FROM GOODS_RECEIPT_DETAILS ORDER BY GR_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                object result = cmd.ExecuteScalar();
                lastGRNumber = result != null ? result.ToString() : null;
            }
            if (!string.IsNullOrEmpty(lastGRNumber) && long.TryParse(lastGRNumber, out long lastNumber))
            {
                return (lastNumber + 1).ToString();
            }
            else
            {
                return "5200000001"; // Default for first entry
            }
        }

        private string GenerateNextQCNumber(SqlConnection con, SqlTransaction transaction)
        {
            string lastQCNumber = null;
            string query = "SELECT TOP 1 QC_NO FROM QUALITY_TRANSACTION ORDER BY QC_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                object result = cmd.ExecuteScalar();
                lastQCNumber = result != null ? result.ToString() : null;
            }
            if (!string.IsNullOrEmpty(lastQCNumber) && lastQCNumber.StartsWith("QC") && int.TryParse(lastQCNumber.Substring(2), out int lastNumber))
            {
                return "QC" + (lastNumber + 1).ToString("D4");
            }
            else
            {
                return "QC0001"; // Default for first entry
            }
        }

        public void Validationtextox()
        {
            if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vehicle No  ";
                txtvechicleno.Focus();
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice No ";
                txtdcinvoiceno.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice Date ";
                txtinvdcdate.Focus();
                return;
            }
        }

        //public void refresh()
        //{
        //    Response.Redirect("MANUAL_GOODS_RECEIPT.aspx");
        //}

        protected void ClearGrids()
        {
            // Clear first grid
            DataTable dt = ViewState["GridData"] as DataTable;
            if (dt != null)
            {
                dt.Rows.Clear(); // Clear all rows
                ViewState["GridData"] = dt; // Update ViewState
                BindGrid(dt); // Re-bind the grid
            }

            // Clear second grid
            DataTable dt1 = ViewState["GridData1"] as DataTable;
            if (dt1 != null)
            {
                dt1.Rows.Clear(); // Clear all rows
                ViewState["GridData1"] = dt1; // Update ViewState
                BindGrid1(dt1); // Re-bind the second grid
            }

            GridView1.DataSource = null;  // Clear the grid data source
            GridView1.DataBind();         // Rebind the gridview to reflect the empty state
        }


        protected void BoxQuantity_Command(object sender, CommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split(',');
            string grNo = args[0];
            string partNo = args[1];
            string actualQty = args[2];

            TextBox txtGR_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtGR_NO");
            TextBox txtPART_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtPART_NO");
            TextBox txtACTUAL_QTY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtACTUAL_QTY");



            // Populate modal fields
            txtGR_NO.Text = grNo;
            txtPART_NO.Text = partNo;
            txtACTUAL_QTY.Text = actualQty;



            // Show modal
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "$('#boxModal').modal('show');", true);
        }



        public void Template(string docno, string compid,string partno)
        {
            try
            {
                string[] pc = new string[5];
                //// create a new data set.
                this.DsReport = new System.Data.DataSet();
                //// create a new table with two columns and add the table to the dataset
                DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

                InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("RANGE_OFF", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("DIVISION_OFF", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CST_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TNGST_NO", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("COMP_NAME", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX11", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX12", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX14", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX15", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX16", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("EX17", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX18", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX19", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX20", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX21", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX22", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX23", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX24", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("SNO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("ProductNO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Description", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("QTY", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Size", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("HSNCode", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("GrossWgt", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Specification", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("NetWgt", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("RATE", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("TotalTaxableValue", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CGST_Rate", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("SGST_Rate", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("IGST_Rate", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalCGSTAmout", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalSGSTAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalIGSTAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalInvoiceAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CONTAINER", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CONTAINER1", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("CONTAINER2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CONTAINER3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CONTAINER4", typeof(string)));

                string fromcompanyname = "";
                string range = "";
                string division = "";
                string commisionerate = "";
                string fromgstin = "";
                string CONTAINER = "";
                string CONTAINER1 = "";

                string compname = "";
                string ex11 = "";
                string ex12 = "";
                string ex14 = "";
                string ex15 = "";
                string ex16 = "";

                string ex17 = "";
                string ex18 = "";
                string ex19 = "";
                string ex20 = "";
                string ex21 = "";
                string ex22 = "";
                string ex23 = "";
                string ex24 = "";

                int serialno = 0;
                string ProductNo = "";
                string Description = "";
                string Qty = "";
                string Size = "";
                string HSNCode = "";
                string Rate = "";
                string Specification = "";
                string netweight = "";
                string GrossWgt = "";

                string TotalAmount = "";
                string CGST_Rate = "";
                string TotalCGSTAmout = "";
                string SGST_Rate = "";
                string TotalSGSTAmount = "";
                string IGST_Rate = "";
                string TotalIGSTAmount = "";
                string TotalNetAmount = "";

                string CONTAINER2 = "";
                string CONTAINER3 = "";
                string CONTAINER4 = "";


                this.DsReport.Tables.Add(InvoiceTable);

                string from_qry = "Select [COMP_NAME],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO],[Del_COMP_NAME],[del_add1],[del_add2],[del_add3],[del_add4],[Del_Pincode],[D_GST]  From [CUSTOMER_MASTER] where [COMP_ID] = '" + compid + "' ";
                SqlDataReader from_rdr = Utilities.executeQuery(from_qry);
                if (from_rdr.Read())
                {
                    fromcompanyname = from_rdr["COMP_NAME"].ToString();
                    range = from_rdr["RANGE"].ToString();
                    division = from_rdr["DIVISION"].ToString();
                    commisionerate = from_rdr["COMMISSIONARATE"].ToString();
                    fromgstin = from_rdr["TNGST_NO"].ToString();

                    compname = from_rdr["Del_COMP_NAME"].ToString();
                    ex11 = from_rdr["del_add1"].ToString() + " " + from_rdr["del_add2"].ToString();
                    ex12 = from_rdr["del_add3"].ToString() + " " + from_rdr["del_add4"].ToString();
                    ex14 = from_rdr["Del_Pincode"].ToString();
                    ex15 = from_rdr["D_GST"].ToString();
                }


                //// Tax Calculation 
                //string taxCal_qry = "Select [TOTAL_AMT],[CGST_PER],[SGST_PER],[IGST_PER],[CGST_AMT],[SGST_AMT],[IGST_AMT],[NET_AMT]  From [DC] where [DC_NO] = '" + docno + "' ";
                string taxCal_qry = "Select [DC_NO],[CHALLAN_DATE],[TIMESTAMP],[VEHICLE_NO],[TOTAL_AMT],[CGST_PER],[SGST_PER],[IGST_PER],[CGST_AMT],[SGST_AMT],[IGST_AMT],[NET_AMT],DC_TYPE,ATTR1,REQUEST_PER,RESPONSE_PER,REQ_INVNO  From [DC] where [DC_NO] = '" + docno + "' ";
                SqlDataReader dc_rdr = Utilities.executeQuery(taxCal_qry);
                while (dc_rdr.Read())
                {
                    //ex16 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd HH:mm:ss");
                    ex16 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("dd-MM-yyyy HH:mm:ss");

                    ex17 = dc_rdr["DC_NO"].ToString();
                    //ex18 = dc_rdr["CHALLAN_DATE"].ToString();
                    //ex18 = Convert.ToDateTime(dc_rdr["CHALLAN_DATE"]).ToString("yyyy-MM-dd");
                    //ex20 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd");
                    //ex22 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd");
                    ex18 = Convert.ToDateTime(dc_rdr["CHALLAN_DATE"]).ToString("dd-MM-yyyy");
                    ex20 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("dd-MM-yyyy");
                    ex21 = dc_rdr["DC_NO"].ToString();
                    ex22 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("dd-MM-yyyy");
                    ex24 = dc_rdr["VEHICLE_NO"].ToString();
                    CONTAINER = dc_rdr["DC_TYPE"].ToString();
                    CONTAINER1 = dc_rdr["ATTR1"].ToString();

                    TotalAmount = dc_rdr["TOTAL_AMT"].ToString();

                    CGST_Rate = dc_rdr["CGST_PER"].ToString() + "%";
                    TotalCGSTAmout = dc_rdr["CGST_AMT"].ToString();

                    SGST_Rate = dc_rdr["SGST_PER"].ToString() + "%";
                    TotalSGSTAmount = dc_rdr["SGST_AMT"].ToString();

                    IGST_Rate = dc_rdr["IGST_PER"].ToString() + "%";
                    TotalIGSTAmount = dc_rdr["IGST_AMT"].ToString();

                    TotalNetAmount = dc_rdr["NET_AMT"].ToString();
                    CONTAINER2 = dc_rdr["REQUEST_PER"].ToString();

                    CONTAINER3 = dc_rdr["RESPONSE_PER"].ToString();
                    CONTAINER4 = dc_rdr["REQ_INVNO"].ToString();
                }
                dc_rdr.Close();


                string calculation = "Select DISTINCT [PART_NO], [PART_NAME], [INWARD_QTY], [UOM], [HSN_CODE], [RATE], [ASS_VALUE], [PONO] " +
                     "From [DC_Details] " +
                     "where [DC_NO] = '" + docno + "' " +
                     "AND [PART_NO] = '" + partno + "' ";
                SqlDataReader rdr2 = Utilities.executeQuery(calculation);
                int serialNumber = 1;
                while (rdr2.Read())
                {
                    serialno = serialNumber++;
                    ProductNo = rdr2["PART_NO"].ToString().Trim();
                    Description = rdr2["PART_NAME"].ToString();
                    Qty = rdr2["INWARD_QTY"].ToString().Trim();
                    Size = rdr2["UOM"].ToString().Trim();
                    HSNCode = rdr2["HSN_CODE"].ToString().Trim();
                    Rate = rdr2["RATE"].ToString().Trim();
                    GrossWgt = rdr2["ASS_VALUE"].ToString().Trim();

                    InvoiceTable.Rows.Add(fromcompanyname.ToString().Trim(), range.ToString().Trim(), division.ToString().Trim(), commisionerate.ToString().Trim(), fromgstin.ToString().Trim(), compname.ToString().Trim(), ex11.ToString().Trim(), ex12.ToString().Trim(), ex14.ToString().Trim(), ex15.ToString().Trim(), ex16.ToString().Trim(), ex17.ToString().Trim(), ex18.ToString().Trim(), ex19.ToString().Trim(), ex20.ToString().Trim(), ex21.ToString().Trim(), ex22.ToString().Trim(), ex23.ToString().Trim(), ex24.ToString().Trim(), serialno.ToString().Trim(), ProductNo.ToString().Trim(), Description.ToString().Trim(), Qty.ToString().Trim(), Size.ToString().Trim(), HSNCode.ToString().Trim(), Rate.ToString().Trim(), Specification.ToString().Trim(), netweight.ToString().Trim(), GrossWgt.ToString().Trim(), TotalAmount.ToString().Trim(), CGST_Rate.ToString().Trim(), SGST_Rate.ToString().Trim(), IGST_Rate.ToString().Trim(), TotalCGSTAmout.ToString().Trim(), TotalSGSTAmount.ToString().Trim(), TotalIGSTAmount.ToString().Trim(), TotalNetAmount.ToString().Trim(), CONTAINER.ToString().Trim(), CONTAINER1.ToString().Trim(), CONTAINER2.ToString().Trim(), CONTAINER3.ToString().Trim(), CONTAINER4.ToString().Trim());
                }
                rdr2.Close();

                ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", this.DsReport.Tables[0].Copy());
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/ManualDC.rdlc");
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource1);
                ReportViewer1.LocalReport.Refresh();
                byte[] bytes1 = ReportViewer1.LocalReport.Render("PDF");

            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        //Reprint

        public string companyid = "";
        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            // Multiple values ni split chestunnam
            string[] args = e.CommandArgument.ToString().Split(',');
            string docno = args[0].Trim();   // DC_NO
            string partno = args.Length > 1 ? args[1].Trim() : string.Empty; // PART_NO

            string compid_qry = "Select [COMPANY_ID] From [DC] where [DC_NO] = '" + docno + "' ";
            SqlDataReader rdr = Utilities.executeQuery(compid_qry);
            if (rdr.Read())
            {
                companyid = rdr["COMPANY_ID"].ToString();
            }
            rdr.Close();

            // Template method lo kuda new parameters add cheyyali
            Template(docno, companyid,partno);

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }







        public static bool executeNonQuery(string _sCommandText)
        {
            bool _bResult = false;
            SqlConnection _objCon = new SqlConnection(_sConString);
            SqlCommand _objCmd = new SqlCommand();
            try
            {
                if (_objCon.State == System.Data.ConnectionState.Closed) _objCon.Open();
                _objCmd.Connection = _objCon;
                _objCmd.CommandText = _sCommandText;
                _bResult = Convert.ToBoolean(_objCmd.ExecuteNonQuery());
            }
            catch { }
            finally
            {
                if (_objCon.State == System.Data.ConnectionState.Open) _objCon.Close();
            }
            return _bResult;
        }
        public static SqlDataReader executeQuery(string _sCommandText)
        {
            SqlDataReader rdr1 = null;
            SqlConnection _objCon = new SqlConnection(_sConString);
            SqlCommand _objCmd = new SqlCommand();
            try
            {
                if (_objCon.State == System.Data.ConnectionState.Closed) _objCon.Open();
                _objCmd.Connection = _objCon;
                _objCmd.CommandText = _sCommandText;
                rdr1 = _objCmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex) { }
            finally { }
            return rdr1;
        }
        public static void LogErrors(Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            string path = AppDomain.CurrentDomain.BaseDirectory + "LogError.txt";
            sb.AppendLine();
            sb.Append("Log Time: " + DateTime.Now);
            sb.AppendLine();
            sb.Append("--------------------------------------------------");
            sb.AppendLine();
            if (ex != null)
            {
                sb.Append("Exception: " + ex.ToString());
                if (ex.InnerException != null)
                {
                    sb.Append("Inner Exception: " + ex.InnerException.ToString());
                }
            }
            sb.AppendLine();
            sb.Append("--------------------------------------------------");
            sb.AppendLine();

            File.AppendAllText(path, sb.ToString());
            sb.Clear();
        }

        protected void adddetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int rowIndex = e.RowIndex;

            //DataTable dt = ViewState["GridData"] as DataTable;

            //if (dt == null)
            //{
            //    dt = CreateDataTable(); // Initializes a new DataTable structure
            //}

            //ViewState["GridData"] = dt; // Store in ViewState
            //BindGrid(dt); // Bind to GridView

            // Retrieve the DataTable from ViewState
            DataTable dt = ViewState["GridData"] as DataTable;
            DataTable dt1 = ViewState["GridData1"] as DataTable;

            if (dt != null)
            {
                // Remove the row from the DataTable
                dt.Rows.RemoveAt(rowIndex);
                dt1.Rows.RemoveAt(rowIndex);

                // Save the updated DataTable back to ViewState
                ViewState["GridData"] = dt;
                ViewState["GridData1"] = dt1;

                // Rebind the GridView to reflect the changes
                BindGrid(dt);
                BindGrid1(dt1);

                // Check if there are any rows left in the DataTable and update the visibility of the buttons
                if (dt.Rows.Count == 0)
                {
                    //// Hide buttons if no rows are left
                    //bt.Visible = false;
                    //btn_clear.Visible = false;

                    Save.Visible = false;
                    StoreSection.Visible = false;
    

                    ddlStore.Visible = false;
                }
                else
                {
                    //// Show buttons if there are rows left
                    //btn_SaveTransport.Visible = true;
                    //btn_clear.Visible = true;

                    Save.Visible = true;
                    StoreSection.Visible = true;
                    ddlStore.Visible = true;
                }

                Add.Visible = true;
                clear.Visible = true;


            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Check if the row is a data row (not header or footer)
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    // Get the PO_TYPE value from the current row's data
            //    string poType = DataBinder.Eval(e.Row.DataItem, "PO_TYPE").ToString();

            //    // Find the TextBox control in the current row
            //    TextBox txtPoRate = e.Row.FindControl("txtPoRate") as TextBox;

            //    // Check if the TextBox control is found and set ReadOnly based on PO_TYPE
            //    if (txtPoRate != null)
            //    {
            //        if (poType == "CKD")
            //        {
            //            // Make the TextBox editable if PO_TYPE is "CKD"
            //            txtPoRate.BorderStyle = BorderStyle.Groove;
            //            txtPoRate.ReadOnly = false;
            //        }
            //        else
            //        {
            //            // Make the TextBox readonly if PO_TYPE is not "CKD"
            //            txtPoRate.ReadOnly = true;
            //        }
            //    }
            //}
        }


        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
            string fgNo = str[0].Trim();
            string fgPartName = str[1].Trim();

            string dcNo = ddldcno.SelectedValue;
            string query = @"
SELECT 
    D.DC_NO,
    DD.PART_NO AS PO_PART_NO,
    DD.PART_NAME AS PO_PART_NAME,
    MIN(DD.QTY) AS PO_QTY,
    MIN(DD.BAL_QTY) AS PO_BALQTY,
    MIN(DD.RATE) AS PO_RATE,
    MIN(D.SGST_PER) AS PO_SGST_PER,
    MIN(D.CGST_PER) AS PO_CGST_PER,
    MIN(D.IGST_PER) AS PO_IGST_PER
FROM DC D
INNER JOIN DC_DETAILS DD ON D.DC_NO = DD.DC_NO
WHERE D.DC_NO = @DCNO 
  AND DD.PART_NO = @FGNO
GROUP BY D.DC_NO, DD.PART_NO, DD.PART_NAME";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DCNO", dcNo);
                    cmd.Parameters.AddWithValue("@FGNO", fgNo);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();

                        string _userId = Session["id"]?.ToString();
                        if (!string.IsNullOrEmpty(_userId))
                        {
                            string[] privileges = GetPrivileges(_userId);
                            if (privileges.Length > 65 && privileges[65] == "2")
                            {
                                Add.Visible = true;
                                clear.Visible = true;
                            }
                            else
                            {
                                Add.Visible = false;
                                clear.Visible = false;
                            }
                        }
        
                        ddlPartno_name.Visible = true;
                    }
                }
            }
        }



    }
}