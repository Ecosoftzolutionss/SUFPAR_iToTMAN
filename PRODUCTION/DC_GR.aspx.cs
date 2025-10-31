using iTextSharp.text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using OnBarcode.Barcode;
using OnBarcode.Barcode;
using QRCoder;
using SqlServerTypes;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using static iTextSharp.text.pdf.AcroFields;

namespace IERP
{
    public partial class DC_GR : System.Web.UI.Page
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
            string permission = arr[113];
            if (permission == "2")
            {
                Add.Visible = true;

            }
            else
            {
                Add.Visible = false;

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
            public string PO_NO { get; set; }
            public string PART_ID { get; set; }
            public string PART_NAME { get; set; }
            public string INV_DC_QTY { get; set; }
            public string ACTUAL_QTY { get; set; }
            public string RATE { get; set; }
            public string TOTAL_AMOUNT { get; set; }
        }
        public void company()
        {
            string query = "SELECT DISTINCT COMPANY_ID  FROM DC WHERE COMPANY_ID IS NOT NULL ";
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
                txtponumber.Items.Clear();
                txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                LoadCompanyName(compId);
            }
        }
        public void LoadDcNo(string compId)
        {
            string query = @"
SELECT DISTINCT D.DC_NO 
FROM [DC] D 
INNER JOIN DC_DETAILS DD ON D.DC_NO = DD.DC_NO
WHERE D.[COMPANY_ID] = @COMP_ID 
  AND D.DC_NO IS NOT NULL 
  AND D.[STATUS] IN ('DC','INWARD DC') 
  AND DD.BAL_QTY > '0' AND DD.BAL_QTY > '0.00'";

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
                        ddldcno.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC", ""));
                        if (txtponumber.Items.Count > 0)
                            txtponumber.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")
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
            LoadPONumbers(dcNo);
        }
        public void LoadPONumbers(string dcNo)
        {
            //string query = "SELECT DISTINCT PO_NO FROM [PURCHASE_ORDER] WHERE [PO_COMPANYID] = @COMP_ID AND PO_NO IS NOT NULL AND (PO_TYPE = 'GENERAL' OR PO_TYPE = 'CKD') ";
            string query = "SELECT DISTINCT dc.PONO FROM DC_DETAILS dc INNER JOIN DC d on dc.DC_NO = d.DC_NO WHERE d.DC_NO = @dc AND dc.PONO IS NOT NULL AND d.STATUS IN ('DC','INWARD DC') ";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@dc", dcNo);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    if (dt.Rows.Count > 0)
                    {
                        txtponumber.Visible = true;
                        txtponumber.DataSource = dt;
                        txtponumber.DataTextField = "PONO";
                        txtponumber.DataValueField = "PONO";
                        txtponumber.DataBind();
                        txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));

                        lbalert.Visible = false; // Hide alert if shown previously
                    }
                    else
                    {
                        //txtponumber.Items.Clear(); // Clear any previous data


                        lbalert.Visible = true;
                        lbalert.Text = "No Records Found";
                        txtponumber.Items.Clear();
                        txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                        if (ddlPartno_name.Items.Count > 0)
                            ddlPartno_name.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")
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
        protected void txtponumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedPONumber = txtponumber.SelectedValue;

            if (!string.IsNullOrEmpty(selectedPONumber))
            {
                LoadPartNumbers(selectedPONumber);
            }
            else
            {
                ddlPartno_name.Items.Clear();
                ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
            }
        }
        public void LoadPartNumbers(string poNumber)
        {
            string dcNo = ddldcno.SelectedValue;
            string query = "SELECT DISTINCT (FG_NO  + ' | ' + FG_PART_NAME) as Part_No_Name  FROM DC_DETAILS WHERE PONO = @PONumber  AND (STATUS IN ('DC','INWARD DC') AND DC_NO = @DC_NO)";


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PONumber", poNumber);
                    cmd.Parameters.AddWithValue("@DC_NO", dcNo);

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
            txtponumber.Text = "";
            txtvechicleno.Text = "";
            txtdcinvoiceno.Text = "";
            txtinvdcdate.Text = "";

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
            ClearGrids();
            Response.Redirect("DC_GR.aspx");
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
            // Initialize totals and flags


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

            // Input validations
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

            // Validate INWARD_QTY (from txtAdditionalCharge)
            decimal inwardQty = 0;
            if (string.IsNullOrWhiteSpace(txtAdditionalCharge.Text) || !decimal.TryParse(txtAdditionalCharge.Text, out inwardQty) || inwardQty <= 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Valid Inward Quantity in Additional Charge";
                txtAdditionalCharge.Text = "";
                txtAdditionalCharge.BorderColor = System.Drawing.Color.Red;
                goto UpdateUI;
            }

            // Validate INWARD_QTY against BAL_QTY for each row
            foreach (GridViewRow gvrow in GridView1.Rows)
            {
                TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                if (decimal.TryParse(txtBalQty?.Text, out decimal balQty) && inwardQty > balQty)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Inward Qty Can't be More Than BAL Qty";
                    txtAdditionalCharge.Text = "";
                    txtAdditionalCharge.BorderColor = System.Drawing.Color.Red;
                    goto UpdateUI;
                }
            }

            // Track cumulative inward quantities per part
            Dictionary<(string partId, string poNo, string dcNo, string fgNo), decimal> dtCumulativeQty = new Dictionary<(string, string, string, string), decimal>();
            foreach (DataRow row in dt.Rows)
            {
                string poNo = row["PO_NO"].ToString();
                string partId = row["PO_PART_NO"].ToString();
                string dcNo = row["DC_NO"].ToString();
                string fgNo = row["FG_NO"].ToString();
                decimal qty = decimal.TryParse(row["INWARD_QTY"].ToString(), out decimal q) ? q : 0;
                var key = (partId, poNo, dcNo, fgNo);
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
                // Validate invoice number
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
                int sNo = dt.Rows.Count + 1;
                int sNo1 = dt1.Rows.Count + 1;
                foreach (GridViewRow rowS in GridView1.Rows)
                {
                    if (rowS.RowType == DataControlRowType.DataRow)
                    {
                        // Extract data from cells
                        string dcNo = rowS.Cells[0].Text.Trim();
                        string fgNo = rowS.Cells[1].Text.Trim();
                        string subAssemblyUsage = rowS.Cells[2].Text.Trim();
                        string poNo = rowS.Cells[3].Text.Trim();
                        string partId = rowS.Cells[4].Text.Trim();
                        string partName = rowS.Cells[5].Text.Trim();
                        string usage = rowS.Cells[6].Text.Trim();
                        decimal sgst = decimal.TryParse(rowS.Cells[10].Text.Trim(), out decimal d4) ? d4 : 0;
                        decimal cgst = decimal.TryParse(rowS.Cells[11].Text.Trim(), out decimal d5) ? d5 : 0;
                        decimal igst = decimal.TryParse(rowS.Cells[12].Text.Trim(), out decimal d6) ? d6 : 0;

                        // Extract data from TextBox controls
                        TextBox txtactqty1 = rowS.FindControl("txtPoRate") as TextBox;
                        TextBox txtpoqty = rowS.FindControl("txtPOQty") as TextBox;
                        TextBox txtpobalqty = rowS.FindControl("txtBalQty") as TextBox;
                        TextBox txtbatchno = rowS.FindControl("txtbatchno") as TextBox;

                        // Parse quantities
                        decimal rate = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                        decimal exciseDuty = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                        decimal additionalCharge = string.IsNullOrEmpty(txtAdditionalCharge.Text) ? 0 : Convert.ToDecimal(txtAdditionalCharge.Text);
                        decimal totalAmount = (inwardQty * rate) + exciseDuty + additionalCharge;
                        decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;

                        // Validate total inward quantity
                        bool isDuplicatePart = dt.AsEnumerable().Any(row => row["PO_PART_NO"].ToString() == partId && row["DC_NO"].ToString() == dcNo && row["FG_NO"].ToString() == fgNo);
                        if (isDuplicatePart)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Part No: {partId} with DC No: {dcNo} and FG No: {fgNo} already added.";
                            goto UpdateUI;
                        }

                        var lookupKey = (partId, poNo, dcNo, fgNo);
                        decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                        decimal totalInwardQty = existingQtyInDt + inwardQty;

                        if (totalInwardQty > balQty)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Inward Quantity for Part No: {partId} exceeds Balance Quantity ({balQty})!";
                            txtAdditionalCharge.Text = "";
                            txtAdditionalCharge.BorderColor = System.Drawing.Color.Red;
                            goto UpdateUI;
                        }

                        // Validate batch number if provided
                        if (!string.IsNullOrEmpty(txtbatchno?.Text))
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
                            bool isDuplicateBatch = dt.AsEnumerable().Any(row => row.Field<string>("BATCH_NO")?.ToUpper() == txtbatchno.Text.ToUpper());
                            if (isDuplicateBatch)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Batch No is already found.";
                                goto UpdateUI;
                            }
                        }

                        // Add data to dt
                        DataRow dr = dt.NewRow();
                        dr["SNo"] = sNo++;
                        dr["DC_NO"] = dcNo;
                        dr["FG_NO"] = fgNo;
                        dr["SUB_ASSEMBLY_USAGE"] = subAssemblyUsage;
                        dr["PO_NO"] = poNo;
                        dr["PO_PART_NO"] = partId;
                        dr["PO_PART_NAME"] = partName;
                        dr["PO_USAGE"] = usage;
                        dr["INWARD_QTY"] = inwardQty;
                        dr["PO_QTY"] = txtpoqty.Text;
                        dr["PO_BAL_QTY"] = txtpobalqty.Text;
                        dr["RATE"] = rate;
                        dr["PO_SGST_PER"] = sgst;
                        dr["PO_CGST_PER"] = cgst;
                        dr["PO_IGST_PER"] = igst;
                        dr["EXCISE_DUTY"] = exciseDuty;
                        dr["ADDITIONAL_CHARGE"] = additionalCharge;
                        dr["TOTAL_AMOUNT"] = totalAmount;
                        dr["BATCH_NO"] = txtbatchno?.Text ?? string.Empty;
                        dt.Rows.Add(dr);

                        // Update cumulative quantity
                        var key = (partId, poNo, dcNo, fgNo);
                        if (dtCumulativeQty.ContainsKey(key))
                            dtCumulativeQty[key] += inwardQty;
                        else
                            dtCumulativeQty[key] = inwardQty;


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
            dt.Columns.Add("FG_NO", typeof(string));
            dt.Columns.Add("SUB_ASSEMBLY_USAGE", typeof(string));
            dt.Columns.Add("PO_NO", typeof(string));
            dt.Columns.Add("PO_PART_NO", typeof(string));
            dt.Columns.Add("PO_PART_NAME", typeof(string));
            dt.Columns.Add("PO_USAGE", typeof(string));
            dt.Columns.Add("INWARD_QTY", typeof(decimal)); // New column for INWARD_QTY
            dt.Columns.Add("PO_QTY", typeof(string));
            dt.Columns.Add("PO_BAL_QTY", typeof(string));
            dt.Columns.Add("RATE", typeof(decimal));
            dt.Columns.Add("PO_SGST_PER", typeof(decimal));
            dt.Columns.Add("PO_CGST_PER", typeof(decimal));
            dt.Columns.Add("PO_IGST_PER", typeof(decimal));
            dt.Columns.Add("EXCISE_DUTY", typeof(decimal)); // Store Excise Duty
            dt.Columns.Add("ADDITIONAL_CHARGE", typeof(decimal)); // Store Additional Charge
            dt.Columns.Add("TOTAL_AMOUNT", typeof(decimal));
            dt.Columns.Add("BATCH_NO", typeof(string));
            return dt;
        }
        private DataTable CreateDataTable1()
        {
            DataTable dt1 = new DataTable();
            dt1.Columns.Add("SNo", typeof(int));
            dt1.Columns.Add("DC_NO", typeof(string));
            dt1.Columns.Add("FG_NO", typeof(string)); // Added FG_NO
            dt1.Columns.Add("PO_NO", typeof(string));
            dt1.Columns.Add("PO_PART_NO", typeof(string));
            dt1.Columns.Add("PO_PART_NAME", typeof(string));
            dt1.Columns.Add("ACTUAL_QTY", typeof(string));
            dt1.Columns.Add("REJECTED_QTY", typeof(string));
            dt1.Columns.Add("REMARKS", typeof(string));
            return dt1;
        }

        private void BindGrid1(DataTable dt1)
        {
            // Bind the updated DataTable to the GridView
            //Qtycheck.DataSource = dt1;
            //Qtycheck.DataBind();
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
            public string FGNo { get; set; } // SUB-ASSEMBLY PART NO
            public string SubAssemblyUsage { get; set; } // SUB-ASSEMBLY USAGE
            public string PONumber { get; set; }
            public string PartNumber { get; set; } // Child Part No
            public string PartName { get; set; } // Child Part Name
            public string POUsage { get; set; }
            public string InwardQuantity { get; set; }
            public string POQuantity { get; set; }
            public string POBalQuantity { get; set; }
            public string Rate { get; set; }
            public string ExciseDuty { get; set; }
            public string AdditionalCharge { get; set; }
            public string SGST { get; set; }
            public string CGST { get; set; }
            public string IGST { get; set; }
            public string TotalAmount { get; set; }
        }

        public class SecondGridData
        {
            public string DCNumber { get; set; }
            public string PONumber { get; set; }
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
                    FGNo = ((TextBox)row.FindControl("txtfgno")).Text,
                    SubAssemblyUsage = ((TextBox)row.FindControl("txtsubassusg")).Text,
                    PONumber = ((TextBox)row.FindControl("txtpono")).Text,
                    PartNumber = ((TextBox)row.FindControl("txtpartno")).Text,
                    PartName = ((TextBox)row.FindControl("txtpartname")).Text,
                    POUsage = ((TextBox)row.FindControl("txtusage")).Text,
                    InwardQuantity = ((TextBox)row.FindControl("txtinwardqty")).Text,
                    POQuantity = ((TextBox)row.FindControl("txtpoqty")).Text,
                    POBalQuantity = ((TextBox)row.FindControl("txtpobalqty")).Text,
                    Rate = ((TextBox)row.FindControl("txtrate")).Text,
                    ExciseDuty = ((TextBox)row.FindControl("txtexcise")).Text,
                    AdditionalCharge = ((TextBox)row.FindControl("txtadditionalcharge")).Text,
                    SGST = ((TextBox)row.FindControl("txtsgst")).Text,
                    CGST = ((TextBox)row.FindControl("txtcgst")).Text,
                    IGST = ((TextBox)row.FindControl("txtigst")).Text,
                    TotalAmount = ((TextBox)row.FindControl("txttotalamt")).Text
                };
                firstGridDataList.Add(data);
            }
            return firstGridDataList;
        }

        //private List<SecondGridData> GetSecondGridData()
        //{

        //    var secondGridDataList = new List<SecondGridData>();
        //    foreach (GridViewRow row in Qtycheck.Rows)
        //    {
        //        var data = new SecondGridData
        //        {
        //            DCNumber = ((TextBox)row.FindControl("txtdcno")).Text,
        //            PONumber = ((TextBox)row.FindControl("txtpono")).Text,
        //            PartNumber = ((TextBox)row.FindControl("txtpartno")).Text,
        //            PartName = ((TextBox)row.FindControl("txtpartname")).Text,
        //            ActualQuantity = ((TextBox)row.FindControl("txtactqty")).Text,
        //            RejectedQuantity = ((TextBox)row.FindControl("txtrejqty")).Text,
        //            Remarks = ((TextBox)row.FindControl("txtremarks")).Text
        //        };
        //        secondGridDataList.Add(data);
        //    }
        //    return secondGridDataList;
        //}


        private string GenerateNextGENumber(SqlConnection con)
        {
            string lastGENumber = null;

            // Fetch the last GE_NO number from the database
            string query = "SELECT TOP 1 GE_NO FROM GOODS_RECEIPT_DETAILS ORDER BY GE_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastGENumber = result != null ? result.ToString() : null;
            }

            // Generate the next GE_NO number
            if (!string.IsNullOrEmpty(lastGENumber) && long.TryParse(lastGENumber, out long lastNumber))
            {
                return (lastNumber + 1).ToString();
            }
            else
            {
                return "5100000001"; // Default for first entry
            }
        }
        private string GenerateNextGRNumber(SqlConnection con)
        {
            string lastGRNumber = null;

            // Fetch the last GR_NO number from the database
            string query = "SELECT TOP 1 GR_NO FROM GOODS_RECEIPT_DETAILS ORDER BY GR_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastGRNumber = result != null ? result.ToString() : null;
            }

            // Generate the next GR_NO number
            if (!string.IsNullOrEmpty(lastGRNumber) && long.TryParse(lastGRNumber, out long lastNumber))
            {
                return (lastNumber + 1).ToString();
            }
            else
            {
                return "5200000001"; // Default for first entry
            }
        }
        private string GenerateNextQCNumber(SqlConnection con)
        {
            string lastGRNumber = null;
            string query = "SELECT TOP 1 QC_NO FROM QUALITY_TRANSACTION ORDER BY QC_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastGRNumber = result != null ? result.ToString() : null;
            }

            if (!string.IsNullOrEmpty(lastGRNumber) && lastGRNumber.StartsWith("QC"))
            {
                int lastNumber = int.Parse(lastGRNumber.Substring(2));
                return "QC" + (lastNumber + 1).ToString("D4");
            }
            else
            {
                return "QC0001"; // Default for first entry
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            // Input validations (unchanged)
            if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vehicle No ";
                txtvechicleno.Focus();
                Save.Visible = true;
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice No ";
                txtdcinvoiceno.Focus();
                Save.Visible = true;
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice Date ";
                txtinvdcdate.Focus();
                Save.Visible = true;
                return;
            }

            Add.Visible = true;
            clear.Visible = true;
            var firstGridData = GetFirstGridData();
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string nextGENumber = GenerateNextGENumber(conn);
                string nextGRNumber = GenerateNextGRNumber(conn);
                string nextQCNumber = GenerateNextQCNumber(conn);

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        var fgGroups = firstGridData.GroupBy(item => new { item.FGNo, item.DCNumber, item.PONumber })
     .Select(g => new
     {
         FGNo = g.Key.FGNo,
         DCNumber = g.Key.DCNumber,
         PONumber = g.Key.PONumber,
         TotalInwardQty = g.First().InwardQuantity != null ? decimal.Parse(g.First().InwardQuantity) * (decimal.TryParse(g.First().SubAssemblyUsage, out decimal usage) ? usage : 1) : 0,
         TotalAmount = decimal.TryParse(g.First().TotalAmount, out decimal amt) ? amt : 0,
         TotalSGST = decimal.TryParse(g.First().SGST, out decimal sgst) ? (amt * sgst / 100) : 0,
         TotalCGST = decimal.TryParse(g.First().CGST, out decimal cgst) ? (amt * cgst / 100) : 0,
         TotalIGST = decimal.TryParse(g.First().IGST, out decimal igst) ? (amt * igst / 100) : 0,
         Rate = g.First().Rate,
         ExciseDuty = g.First().ExciseDuty,
         AdditionalCharge = g.First().AdditionalCharge
     });

                        // Insert into GOODS_RECEIPT per FG_NO
                        foreach (var fgGroup in fgGroups)
                        {
                            string query2 = @"INSERT INTO GOODS_RECEIPT (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, INV_DC_NO, INV_DC_DATE, COMPANY_ID, COMPANY_NAME, VEHICLE_NO, DEPARTMENT, DIVISION, CGST_AMT, SGST_AMT, IGST_AMT, TOTAL_AMT, TAX_AMT, NET_AMT, USERSTAMP, TIMESTAMP) 
                                     VALUES (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @InvDCNo, @InvDate, @CmpId, @CmpName, @VehicleNumber, @Department, @Division, @CGST, @SGST, @IGST, @TotalAmt, @TAX_AMT, @NET_AMT, @Userstamp, @Timestamp)";
                            using (SqlCommand cmd2 = new SqlCommand(query2, conn, transaction))
                            {
                                string cmpid = "", cmpname = "";
                                string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                                using (SqlCommand cmd4 = new SqlCommand(query4, conn, transaction))
                                {
                                    cmd4.Parameters.AddWithValue("@PONo", fgGroup.PONumber);
                                    using (SqlDataReader rdr4 = cmd4.ExecuteReader())
                                    {
                                        if (rdr4.Read())
                                        {
                                            cmpid = rdr4["PO_COMPANYID"].ToString();
                                            cmpname = rdr4["PO_COMPANYNAME"].ToString();
                                        }
                                    }
                                }

                                decimal taxamt = fgGroup.TotalSGST + fgGroup.TotalCGST + fgGroup.TotalIGST;
                                decimal netamt = taxamt + fgGroup.TotalAmount;

                                cmd2.Parameters.AddWithValue("@GENumber", nextGENumber);
                                cmd2.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                cmd2.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                cmd2.Parameters.AddWithValue("@InvDCNo", txtdcinvoiceno.Text);
                                cmd2.Parameters.AddWithValue("@InvDate", txtinvdcdate.Text);
                                cmd2.Parameters.AddWithValue("@CmpId", cmpid);
                                cmd2.Parameters.AddWithValue("@CmpName", cmpname);
                                cmd2.Parameters.AddWithValue("@VehicleNumber", txtvechicleno.Text);
                                cmd2.Parameters.AddWithValue("@Department", "");
                                cmd2.Parameters.AddWithValue("@Division", "");
                                cmd2.Parameters.AddWithValue("@CGST", fgGroup.TotalCGST);
                                cmd2.Parameters.AddWithValue("@SGST", fgGroup.TotalSGST);
                                cmd2.Parameters.AddWithValue("@IGST", fgGroup.TotalIGST);
                                cmd2.Parameters.AddWithValue("@TotalAmt", fgGroup.TotalAmount);
                                cmd2.Parameters.AddWithValue("@TAX_AMT", taxamt);
                                cmd2.Parameters.AddWithValue("@NET_AMT", netamt);
                                cmd2.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd2.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                cmd2.ExecuteNonQuery();
                            }

                            // Fetch FG_PART_NAME from DC_DETAILS
                            string fgPartName = "";
                            string fgPartNameQuery = "SELECT FG_PART_NAME FROM [DC_DETAILS] WHERE FG_NO = @FGNo AND DC_NO = @DCNumber AND PONO = @PONumber";
                            using (SqlCommand cmdFgPart = new SqlCommand(fgPartNameQuery, conn, transaction))
                            {
                                cmdFgPart.Parameters.AddWithValue("@FGNo", fgGroup.FGNo);
                                cmdFgPart.Parameters.AddWithValue("@DCNumber", fgGroup.DCNumber);
                                cmdFgPart.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                using (SqlDataReader rdrFgPart = cmdFgPart.ExecuteReader())
                                {
                                    if (rdrFgPart.Read())
                                    {
                                        fgPartName = rdrFgPart["FG_PART_NAME"] != DBNull.Value ? rdrFgPart["FG_PART_NAME"].ToString() : "";
                                    }
                                }
                            }

                            // Insert into GOODS_RECEIPT_DETAILS using FG_NO
                            string query1 = @"INSERT INTO GOODS_RECEIPT_DETAILS (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, DC_NO, PART_NO, PART_NAME, INV_DCQTY, ACTUAL_QTY, RATE, MC_NO, MILL_CODE, SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE, TOTAL_AMT, USERSTAMP, TIMESTAMP, COMP_NAME,Duty) 
                                     VALUES (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @DCNumber, @PartNumber, @PartName, @InvoiceQty, @ActualQty, @Rate, @MCNumber, @MillCode, @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp, @compname,@duty)";
                            using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            {
                                var firstItem = firstGridData.FirstOrDefault(x => x.FGNo == fgGroup.FGNo);
                                decimal sgst = decimal.TryParse(firstItem?.SGST, out decimal s) ? s : 0;
                                decimal cgst = decimal.TryParse(firstItem?.CGST, out decimal c) ? c : 0;
                                decimal igst = decimal.TryParse(firstItem?.IGST, out decimal i) ? i : 0;
                                decimal rate = decimal.TryParse(fgGroup.Rate, out decimal r) ? r : 0;
                                decimal exciseDuty = decimal.TryParse(fgGroup.ExciseDuty, out decimal ed) ? ed : 0;
                                decimal additionalCharge = decimal.TryParse(fgGroup.AdditionalCharge, out decimal ac) ? ac : 0;
                                string sgstamt = (fgGroup.TotalAmount * sgst / 100).ToString("0.00");
                                string cgstamt = (fgGroup.TotalAmount * cgst / 100).ToString("0.00");
                                string igstamt = (fgGroup.TotalAmount * igst / 100).ToString("0.00");

                                cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                cmd1.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                cmd1.Parameters.AddWithValue("@DCNumber", fgGroup.DCNumber);
                                cmd1.Parameters.AddWithValue("@PartNumber", fgGroup.FGNo); // Use FG_NO
                                cmd1.Parameters.AddWithValue("@PartName", fgPartName); // Use FG_PART_NAME from DC_DETAILS
                                cmd1.Parameters.AddWithValue("@InvoiceQty", fgGroup.TotalInwardQty);
                                cmd1.Parameters.AddWithValue("@ActualQty", fgGroup.TotalInwardQty);
                                cmd1.Parameters.AddWithValue("@Rate", rate);
                                cmd1.Parameters.AddWithValue("@MCNumber", "0");
                                cmd1.Parameters.AddWithValue("@MillCode", "0");
                                cmd1.Parameters.AddWithValue("@SGST", sgst);
                                cmd1.Parameters.AddWithValue("@CGST", cgst);
                                cmd1.Parameters.AddWithValue("@IGST", igst);
                                cmd1.Parameters.AddWithValue("@SGSTAmt", sgstamt);
                                cmd1.Parameters.AddWithValue("@CGSTAmt", cgstamt);
                                cmd1.Parameters.AddWithValue("@IGSTAmt", igstamt);
                                cmd1.Parameters.AddWithValue("@TotalAmt", fgGroup.TotalAmount);
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                cmd1.Parameters.AddWithValue("@compname", compname.Text.Trim());
                                cmd1.Parameters.AddWithValue("@duty", txtexcise.Text);
                                cmd1.ExecuteNonQuery();
                            }

                            // Insert into STORE_TRANSACTION using FG_NO
                            string storeQuery = @"INSERT INTO STORE_TRANSACTION 
                                         (GR_NO, STORE_NAME, RACK_NO, PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP, STATUS, QTYKGS) 
                                         VALUES (@GRNumber, @Store, @RackNo, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp, @Status, @QtyINKG)";
                            using (SqlCommand cmd1 = new SqlCommand(storeQuery, conn, transaction))
                            {
                                string[] storeRack = ddlStore.SelectedItem.Text.Split('-');
                                string storeName = storeRack[0].Trim();
                                string rackNo = storeRack.Length > 1 ? storeRack[1].Trim() : "";
                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                cmd1.Parameters.AddWithValue("@Store", storeName);
                                cmd1.Parameters.AddWithValue("@RackNo", rackNo);
                                cmd1.Parameters.AddWithValue("@PartNumber", fgGroup.FGNo); // Use FG_NO
                                cmd1.Parameters.AddWithValue("@PartName", fgPartName); // Use FG_PART_NAME from DC_DETAILS
                                cmd1.Parameters.AddWithValue("@Qty", fgGroup.TotalInwardQty);
                                cmd1.Parameters.AddWithValue("@QtyINKG", fgGroup.TotalInwardQty);
                                cmd1.Parameters.AddWithValue("@Status", "OPEN");
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                cmd1.ExecuteNonQuery();
                            }

                            // Update STOCK using FG_NO
                            string stockQuery = "SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PartNo";
                            decimal stockQty = 0, stockQtyKg = 0;
                            bool recordExists = false;

                            using (SqlCommand cmd = new SqlCommand(stockQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                using (SqlDataReader rdr = cmd.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        recordExists = true;
                                        stockQty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
                                        stockQtyKg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;
                                    }
                                }
                            }

                            decimal totalQty = stockQty + fgGroup.TotalInwardQty;
                            decimal totalQtyKg = stockQtyKg + fgGroup.TotalInwardQty;

                            if (recordExists)
                            {
                                string updateStockQuery = "UPDATE STOCK SET QTY = @Qty, QTY_KG = @QtyKg, F_USER_STAMP = @Userstamp, F_TIME_STAMP = @Timestamp WHERE PART_ID = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(updateStockQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                    cmd.Parameters.AddWithValue("@Qty", totalQty);
                                    cmd.Parameters.AddWithValue("@QtyKg", totalQtyKg);
                                    cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string insertStockQuery = "INSERT INTO STOCK (PART_ID, QTY, QTY_KG, F_STATUS, F_USER_STAMP, F_TIME_STAMP) VALUES (@PartNo, @Qty, @QtyKg, @Status, @Userstamp, @Timestamp)";
                                using (SqlCommand cmd = new SqlCommand(insertStockQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                    cmd.Parameters.AddWithValue("@Qty", fgGroup.TotalInwardQty);
                                    cmd.Parameters.AddWithValue("@QtyKg", fgGroup.TotalInwardQty);
                                    cmd.Parameters.AddWithValue("@Status", "NEW");
                                    cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            DateTime currentDate = DateTime.Today;
                            // 2. STOCK_LEDGER (Insert/Update) - NEW LOGIC
                            if (!string.IsNullOrEmpty(fgGroup.FGNo) && fgGroup.TotalInwardQty > 0)
                            {
                                // Check if the part exists in STOCK_LEDGER for the current date
                                string checkLedgerQuery = @"
                            SELECT COUNT(*)
                            FROM STOCK_LEDGER
                            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                bool ledgerRecordExists = false;
                                using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, conn, transaction))
                                {
                                    checkLedgerCmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                    checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                    ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                                }

                                // Get previous day's SUM(CLOSING_QTY) and SUM(CLOSING_VALUE) as OPENING_STOCK_QTY and OPENING_STOCK_VALUE
                                decimal openingStockQty = 0;
                                decimal openingStockValue = 0;
                                string previousDayQuery = @"
                            SELECT ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
                            FROM STOCK_LEDGER
                            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @PreviousDay";
                                using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, conn, transaction))
                                {
                                    previousDayCmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                    previousDayCmd.Parameters.AddWithValue("@PreviousDay", currentDate.AddDays(-1));
                                    using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            openingStockQty = reader.GetDecimal(0);
                                            openingStockValue = reader.GetDecimal(1);
                                        }
                                    }
                                }

                                // Calculate RECEIPT_VALUE
                               

                                if (ledgerRecordExists)
                                {
                                    // Update existing record in STOCK_LEDGER
                                    string updateLedgerQuery = @"
                                UPDATE STOCK_LEDGER
                                SET RECEIPT_QTY = RECEIPT_QTY + @ReceivedQty,
                                    [TIMESTAMP] = @Now,
                                    USER_STAMP = @User
                                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                    using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, conn, transaction))
                                    {
                                        updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", fgGroup.TotalInwardQty);
                                        updateLedgerCmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                        updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                        updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                        updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                        updateLedgerCmd.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    // Insert new record into STOCK_LEDGER
                                    string insertLedgerQuery = @"
                                INSERT INTO STOCK_LEDGER
                                (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
                                 [TIMESTAMP], USER_STAMP)
                                VALUES
                                (@PartNo, @OpeningStockQty, @OpeningStockValue, @ReceivedQty, 0,
                                 @Now, @User)";
                                    using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, conn, transaction))
                                    {
                                        insertLedgerCmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                        insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", fgGroup.TotalInwardQty);
                                        insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                        insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                        insertLedgerCmd.ExecuteNonQuery();
                                    }
                                }
                            }


                            // Update DC_DETAILS using FG_NO
                            // Update DC_DETAILS using FG_NO
                            string updateDcQuery = @"UPDATE DC_DETAILS
                        SET BAL_QTY = CAST(CAST(ISNULL(TRY_CAST(BAL_QTY AS DECIMAL(18,2)), 0) - @InwardQty AS DECIMAL(18,2)) AS VARCHAR),
                            INWARD_QTY = CAST(CAST(ISNULL(TRY_CAST(INWARD_QTY AS DECIMAL(18,2)), 0) + @InwardQty AS DECIMAL(18,2)) AS VARCHAR),
                            INWARD_DATE = @InwardDate,
                            INWARD_DCNO = @InwardDCNo,
                            INWARD_DC_TIMESTAMP = @InwardDCTimestamp,
GR_NO = @GRNumber,
                            STATUS = 'INWARD DC'
                        WHERE DC_NO = @DCNumber
                        AND PONO = @PONumber
                        AND FG_NO = @FGNo";
                            using (SqlCommand cmdUpdateDc = new SqlCommand(updateDcQuery, conn, transaction))
                            {
                                var firstItem = firstGridData.FirstOrDefault(x => x.FGNo == fgGroup.FGNo);
                                decimal inwardQty = decimal.TryParse(firstItem?.InwardQuantity, out decimal qty) ? qty : 0;

                                // Validate that inwardQty is within DECIMAL(18,2) range
                                if (inwardQty > 9999999999999999.99m || inwardQty < -9999999999999999.99m)
                                {
                                    throw new Exception($"InwardQty ({inwardQty}) exceeds DECIMAL(18,2) range for FG_NO: {fgGroup.FGNo}, DC_NO: {fgGroup.DCNumber}, PO_NO: {fgGroup.PONumber}");
                                }

                                // Check BAL_QTY and INWARD_QTY for valid numeric values
                                string checkQuery = "SELECT BAL_QTY, INWARD_QTY FROM DC_DETAILS WHERE DC_NO = @DCNumber AND PONO = @PONumber AND FG_NO = @FGNo";
                                string balQtyStr = "", inwardQtyStr = "";
                                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                                {
                                    checkCmd.Parameters.AddWithValue("@DCNumber", fgGroup.DCNumber);
                                    checkCmd.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                    checkCmd.Parameters.AddWithValue("@FGNo", fgGroup.FGNo);
                                    using (SqlDataReader rdr = checkCmd.ExecuteReader())
                                    {
                                        if (rdr.Read())
                                        {
                                            balQtyStr = rdr["BAL_QTY"] != DBNull.Value ? rdr["BAL_QTY"].ToString() : "";
                                            inwardQtyStr = rdr["INWARD_QTY"] != DBNull.Value ? rdr["INWARD_QTY"].ToString() : "";
                                        }
                                    }
                                }

                                // Validate BAL_QTY
                                if (!string.IsNullOrWhiteSpace(balQtyStr) && !decimal.TryParse(balQtyStr, out decimal balQty))
                                {
                                    throw new Exception($"Invalid BAL_QTY value '{balQtyStr}' for FG_NO: {fgGroup.FGNo}, DC_NO: {fgGroup.DCNumber}, PO_NO: {fgGroup.PONumber}");
                                }

                                // Validate INWARD_QTY
                                if (!string.IsNullOrWhiteSpace(inwardQtyStr) && !decimal.TryParse(inwardQtyStr, out decimal inwardQtyExisting))
                                {
                                    throw new Exception($"Invalid INWARD_QTY value '{inwardQtyStr}' for FG_NO: {fgGroup.FGNo}, DC_NO: {fgGroup.DCNumber}, PO_NO: {fgGroup.PONumber}");
                                }

                                // Check for potential overflow in BAL_QTY and INWARD_QTY
                                decimal balQtyNumeric = decimal.TryParse(balQtyStr, out decimal bq) ? bq : 0;
                                decimal inwardQtyNumeric = decimal.TryParse(inwardQtyStr, out decimal iq) ? iq : 0;
                                decimal newBalQty = balQtyNumeric - inwardQty;
                                decimal newInwardQty = inwardQtyNumeric + inwardQty;

                                if (newBalQty > 9999999999999999.99m || newBalQty < -9999999999999999.99m ||
                                    newInwardQty > 9999999999999999.99m || newInwardQty < -9999999999999999.99m)
                                {
                                    throw new Exception($"Arithmetic overflow in BAL_QTY ({newBalQty}) or INWARD_QTY ({newInwardQty}) for FG_NO: {fgGroup.FGNo}, DC_NO: {fgGroup.DCNumber}, PO_NO: {fgGroup.PONumber}");
                                }

                                cmdUpdateDc.Parameters.AddWithValue("@InwardQty", inwardQty);
                                cmdUpdateDc.Parameters.AddWithValue("@DCNumber", fgGroup.DCNumber);
                                cmdUpdateDc.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                cmdUpdateDc.Parameters.AddWithValue("@FGNo", fgGroup.FGNo);
                                cmdUpdateDc.Parameters.AddWithValue("@InwardDate", DateTime.Now);
                                cmdUpdateDc.Parameters.AddWithValue("@InwardDCNo", txtdcinvoiceno.Text?.Trim() ?? "");
                                cmdUpdateDc.Parameters.AddWithValue("@InwardDCTimestamp", DateTime.TryParse(txtinvdcdate.Text, out DateTime dcInvDate) ? (object)dcInvDate : DBNull.Value);
                                cmdUpdateDc.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                int rowsAffected = cmdUpdateDc.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    Console.WriteLine($"Warning: No rows updated in DC_DETAILS for FG_NO: {fgGroup.FGNo}, DC_NO: {fgGroup.DCNumber}, PO_NO: {fgGroup.PONumber}");
                                }
                            }




                        }
                            
                        // Insert child parts into DC_CHILD_STOCK
                        foreach (var item in firstGridData)
                        {
                            decimal inwardQty = decimal.TryParse(item.InwardQuantity, out decimal qty) ? qty : 0;
                            decimal poUsage = decimal.TryParse(item.POUsage, out decimal usage) ? usage : 1;
                            decimal actualQtyWithUsage = inwardQty * poUsage;

                            string stockQuery = "SELECT QTY, QTY_KG FROM DC_CHILD_STOCK WHERE PART_ID = @PartNo";
                            decimal stockQty = 0, stockQtyKg = 0;
                            using (SqlCommand cmd = new SqlCommand(stockQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                using (SqlDataReader rdr = cmd.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        stockQty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
                                        stockQtyKg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;
                                    }
                                }
                            }

                            decimal totalQty = stockQty + actualQtyWithUsage;
                            decimal totalQtyKg = stockQtyKg + actualQtyWithUsage;

                            if (stockQty > 0)
                            {
                                string updateStockQuery = "UPDATE DC_CHILD_STOCK SET QTY = @Qty, QTY_KG = @QtyKg, F_USER_STAMP = @Userstamp, F_TIME_STAMP = @Timestamp WHERE PART_ID = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(updateStockQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    cmd.Parameters.AddWithValue("@Qty", totalQty);
                                    cmd.Parameters.AddWithValue("@QtyKg", totalQtyKg);
                                    cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string insertStockQuery = "INSERT INTO DC_CHILD_STOCK (PART_ID, QTY, QTY_KG, F_STATUS, F_USER_STAMP, F_TIME_STAMP) VALUES (@PartNo,@Qty, @QtyKg, @Status, @Userstamp, @Timestamp)";
                                using (SqlCommand cmd = new SqlCommand(insertStockQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    cmd.Parameters.AddWithValue("@Qty", actualQtyWithUsage);
                                    cmd.Parameters.AddWithValue("@QtyKg", actualQtyWithUsage);
                                    cmd.Parameters.AddWithValue("@Status", "NEW");
                                    cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // STOCK_LEDGER for Child Parts
                            if (!string.IsNullOrEmpty(item.PartNumber) && actualQtyWithUsage > 0)
                            {
                                DateTime currentDate = DateTime.Today;

                                // Check if STOCK_LEDGER record exists for the child part on the current date
                                string checkLedgerQuery = @"
            SELECT COUNT(*)
            FROM STOCK_LEDGER
            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                bool ledgerRecordExists = false;
                                using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, conn, transaction))
                                {
                                    checkLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                    ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                                }

                                // Get previous day's SUM(CLOSING_QTY) and SUM(CLOSING_VALUE) as OPENING_STOCK_QTY and OPENING_STOCK_VALUE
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
                                    }
                                }

                                if (ledgerRecordExists)
                                {
                                    // Update existing STOCK_LEDGER record
                                    string updateLedgerQuery = @"
                UPDATE STOCK_LEDGER
                SET RECEIPT_QTY = RECEIPT_QTY + @ReceivedQty,
                    [TIMESTAMP] = @Now,
                    USER_STAMP = @User
                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                                    using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, conn, transaction))
                                    {
                                        updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", actualQtyWithUsage);
                                        updateLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                        updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                        updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                        updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                        updateLedgerCmd.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    // Insert new STOCK_LEDGER record
                                    string insertLedgerQuery = @"
                INSERT INTO STOCK_LEDGER
                (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
                 [TIMESTAMP], USER_STAMP)
                VALUES
                (@PartNo, @OpeningStockQty, @OpeningStockValue, @ReceivedQty, 0,
                 @Now, @User)";
                                    using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, conn, transaction))
                                    {
                                        insertLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                        insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", actualQtyWithUsage);
                                        insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                        insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                        insertLedgerCmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // Update PURCHASE_ORDERDETAILS
                        foreach (var fgGroup in fgGroups)
                        {
                            string mattype = "";
                            string partQuery = "SELECT MATERIAL_TYPE FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlCommand cmd = new SqlCommand(partQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                using (SqlDataReader rdr = cmd.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        mattype = rdr["MATERIAL_TYPE"].ToString();
                                    }
                                }
                            }

                            decimal inwardQty = firstGridData.FirstOrDefault(x => x.FGNo == fgGroup.FGNo)?.InwardQuantity != null
                                ? decimal.Parse(firstGridData.FirstOrDefault(x => x.FGNo == fgGroup.FGNo).InwardQuantity)
                                : 0;
                            decimal poqty = firstGridData.FirstOrDefault(x => x.FGNo == fgGroup.FGNo)?.POQuantity != null
                                ? decimal.Parse(firstGridData.FirstOrDefault(x => x.FGNo == fgGroup.FGNo).POQuantity)
                                : 0;
                            decimal balQty = poqty - inwardQty;

                            string updqry2 = "UPDATE PURCHASE_ORDERDETAILS SET PO_BALQTY = @Qty WHERE PO_PART_NO = @PartNo AND PO_NO = @PONumber";
                            using (SqlCommand cmd2 = new SqlCommand(updqry2, conn, transaction))
                            {
                                cmd2.Parameters.AddWithValue("@PartNo", fgGroup.FGNo);
                                cmd2.Parameters.AddWithValue("@Qty", balQty);
                                cmd2.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                cmd2.ExecuteNonQuery();
                            }

                            // Update PURCHASE_ORDERDETAILS status
                            string updatePODetailsStatusQuery = @"UPDATE PURCHASE_ORDERDETAILS 
                                                        SET PO_STATUS = 'CANCEL' 
                                                        WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,4)) = 0";
                            using (SqlCommand updateDetailsCmd = new SqlCommand(updatePODetailsStatusQuery, conn, transaction))
                            {
                                updateDetailsCmd.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                updateDetailsCmd.ExecuteNonQuery();
                            }

                            // Check and update PURCHASE_ORDER status
                            string checkPOBalanceQuery = "SELECT COUNT(*) FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,4)) > 0";
                            using (SqlCommand checkCmd = new SqlCommand(checkPOBalanceQuery, conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                int nonZeroCount = (int)checkCmd.ExecuteScalar();
                                if (nonZeroCount == 0)
                                {
                                    string updatePOStatusQuery = "UPDATE PURCHASE_ORDER SET PO_STATUS = 'CANCEL' WHERE PO_NO = @PONumber";
                                    using (SqlCommand updateCmd = new SqlCommand(updatePOStatusQuery, conn, transaction))
                                    {
                                        updateCmd.Parameters.AddWithValue("@PONumber", fgGroup.PONumber);
                                        updateCmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // Update DC status
                        foreach (var fgGroup in fgGroups)
                        {
                            string updateDCStatusQuery = "UPDATE DC SET STATUS = 'INWARD DC' WHERE DC_NO = @DCNumber";
                            using (SqlCommand updateCmd_dc = new SqlCommand(updateDCStatusQuery, conn, transaction))
                            {
                                updateCmd_dc.Parameters.AddWithValue("@DCNumber", fgGroup.DCNumber);
                                updateCmd_dc.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        // Clear UI
                        ddlcomidname.Text = "";
                        txtponumber.Text = "";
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

                        DetailGrid();
                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;
                        ClearGrids();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        lbalert.Visible = true;
                        lbalert.Text = "Error occurred: " + ex.Message;
                    }
                }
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



        //protected void Reprint_Command(object sender, CommandEventArgs e)
        //{
        //    string[] args = Convert.ToString(e.CommandArgument).Split(',');
        //    string grno = args[0];
        //    string PART_NO = args[1];


        //    GRTemplate(grno.ToString().Trim(), PART_NO.ToString().Trim());

        //    //ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        //}


        public void Template(string docno, string compid, string pono, string partno)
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


                string calculation = "Select DISTINCT [FG_NO], [FG_PART_NAME], [INWARD_QTY], [UOM], [HSN_CODE], [RATE], [ASS_VALUE], [PONO] " +
                     "From [DC_Details] " +
                     "where [DC_NO] = '" + docno + "' " +
                     "AND [PONO] = '" + pono + "' " +
                     "AND [FG_NO] = '" + partno + "' ";
                SqlDataReader rdr2 = Utilities.executeQuery(calculation);
                int serialNumber = 1;
                while (rdr2.Read())
                {
                    serialno = serialNumber++;
                    ProductNo = rdr2["FG_NO"].ToString().Trim();
                    Description = rdr2["FG_PART_NAME"].ToString();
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
                string mimeType, encoding, extension;
                string[] streamids;
                Microsoft.Reporting.WebForms.Warning[] warnings;

                byte[] singlePdf = ReportViewer1.LocalReport.Render(
                    "PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);

                // Merge into 4 pages
                using (MemoryStream ms = new MemoryStream())
                {
                    Document document = new Document();
                    PdfCopy copy = new PdfCopy(document, ms);
                    document.Open();

                    for (int i = 0; i < 4; i++) // repeat 4 times
                    {
                        PdfReader reader = new PdfReader(singlePdf);
                        for (int j = 1; j <= reader.NumberOfPages; j++)
                        {
                            copy.AddPage(copy.GetImportedPage(reader, j));
                        }
                        reader.Close();
                    }

                    document.Close();

                    byte[] finalPdf = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=DC_IN.pdf");
                    Response.BinaryWrite(finalPdf);
                    Response.End();
                }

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
            string pono = args.Length > 1 ? args[1].Trim() : string.Empty;   // PONO
            string partno = args.Length > 2 ? args[2].Trim() : string.Empty; // PART_NO

            string compid_qry = "Select [COMPANY_ID] From [DC] where [DC_NO] = '" + docno + "' ";
            SqlDataReader rdr = Utilities.executeQuery(compid_qry);
            if (rdr.Read())
            {
                companyid = rdr["COMPANY_ID"].ToString();
            }
            rdr.Close();

            // Template method lo kuda new parameters add cheyyali
            Template(docno, companyid, pono, partno);

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }



        public void GRTemplate(string grno, string part_no)
        {
            try
            {
                this.DsReport = new DataSet();

                // Create one DataTable for all rows
                DataTable InvoiceTable = new DataTable("MUL_INV_HMI");
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("COMP_NAME", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("bar_code_image1", typeof(byte[])));

                string qry1 = @"SELECT GR_NO, GR_DATE, PART_NO, PART_NAME, attr2 AS count, 
                        ACTUAL_QTY, MC_NO, MILL_CODE, BATCH_NO, DC_NO, TIMESTAMP 
                        FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = @grno AND PART_NO = @partno";

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(qry1, con))
                {
                    cmd.Parameters.AddWithValue("@grno", grno);
                    cmd.Parameters.AddWithValue("@partno", part_no);
                    con.Open();
                    SqlDataReader rdr1 = cmd.ExecuteReader();

                    while (rdr1.Read())
                    {
                        int printCount = 1;
                        if (decimal.TryParse(rdr1["count"]?.ToString(), out decimal result))
                            printCount = (int)Math.Ceiling(result);

                        if (result == 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Please Enter Box Count First";
                            return;
                        }

                        for (int i = 0; i < printCount; i++)
                        {
                            DataRow dr = InvoiceTable.NewRow();
                            string b_code = rdr1["GR_NO"].ToString() + " " + rdr1["PART_NO"].ToString();
                            dr["INV_NO_1"] = rdr1["GR_NO"].ToString();
                            dr["COMP_NAME"] = rdr1["PART_NO"].ToString();

                            // Generate QR Code
                            OnBarcode.Barcode.QRCode qrcode_IRP = new OnBarcode.Barcode.QRCode
                            {
                                Data = b_code,
                                ProcessTilde = false,
                                FNC1 = FNC1.FNC1_NONE,
                                ECL = QRCodeECL.L,
                                DataMode = QRCodeDataMode.Auto,
                                Version = QRCodeVersion.V1,
                                UOM = UnitOfMeasure.PIXEL,
                                X = 3,
                                Resolution = 72,
                                Rotate = Rotate.Rotate0
                            };

                            using (MemoryStream ms = new MemoryStream())
                            {
                                qrcode_IRP.ImageFormat = System.Drawing.Imaging.ImageFormat.Bmp;
                                qrcode_IRP.drawBarcode(ms);
                                dr["bar_code_image1"] = ms.ToArray();
                            }

                            InvoiceTable.Rows.Add(dr);
                        }
                    }
                    rdr1.Close();
                }

                // 🔑 Now prepare individual PDFs per row and merge
                List<byte[]> pdfList = new List<byte[]>();
                string rdlcPath = Server.MapPath("~/Account/GRLabel.rdlc");

                foreach (DataRow row in InvoiceTable.Rows)
                {
                    LocalReport rpt = new LocalReport();
                    rpt.ReportPath = rdlcPath;
                    rpt.DataSources.Clear();

                    // one row per render
                    DataTable tempTable = InvoiceTable.Clone();
                    tempTable.ImportRow(row);

                    rpt.DataSources.Add(new ReportDataSource("MUL_INV_HMI", tempTable));
                    pdfList.Add(rpt.Render("PDF"));
                }

                // Merge all PDFs into one
                string fileName = $"GRLabel_{grno}_{DateTime.Now:yyyyMMddHHmmssfff}.pdf";
                string tempFolder = Server.MapPath("~/TempDownloads");
                if (!Directory.Exists(tempFolder)) Directory.CreateDirectory(tempFolder);
                string filePath = Path.Combine(tempFolder, fileName);

                MergePDFs(pdfList, filePath);

                string fileUrl = ResolveUrl("~/TempDownloads/" + fileName);
                string script = $"var fileUrls = ['{fileUrl}']; previewFile();";
                ScriptManager.RegisterStartupScript(this, GetType(), "previewFile", script, true);
            }
            catch (Exception ex)
            {
                LogErrors(ex);
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('❌ Error: {ex.Message}');", true);
            }
        }

        private void MergePDFs(List<byte[]> pdfFiles, string outputFilePath)
        {
            using (FileStream stream = new FileStream(outputFilePath, FileMode.Create))
            {
                Document doc = new Document();
                PdfCopy pdf = new PdfCopy(doc, stream);
                doc.Open();

                foreach (var pdfBytes in pdfFiles)
                {
                    using (PdfReader reader = new PdfReader(pdfBytes))
                    {
                        for (int i = 1; i <= reader.NumberOfPages; i++)
                        {
                            pdf.AddPage(pdf.GetImportedPage(reader, i));
                        }
                    }
                }

                doc.Close();
            }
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
            string poNumber = txtponumber.SelectedValue;
            string query = @"
SELECT 
    D.DC_NO,
    DD.PONO AS PO_NO,
    DD.FG_NO,
DD.SUB_ASSEMBLY_USAGE,
    DD.PART_NO AS PO_PART_NO,
    DD.PART_NAME AS PO_PART_NAME,
    DD.USAGE AS PO_USAGE,
    DD.QTY AS PO_QTY,
    DD.BAL_QTY AS PO_BALQTY,
    DD.RATE AS PO_RATE,
    D.SGST_PER AS PO_SGST_PER,
    D.CGST_PER AS PO_CGST_PER,
    D.IGST_PER AS PO_IGST_PER
FROM DC D
INNER JOIN DC_DETAILS DD ON D.DC_NO = DD.DC_NO
WHERE D.DC_NO = @DCNO
  AND DD.PONO = @PONO
  AND DD.FG_NO = @FGNO";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DCNO", dcNo);
                    cmd.Parameters.AddWithValue("@PONO", poNumber);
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
                        //cbqtychk.Visible = true;
                        ddlPartno_name.Visible = true;
                    }
                }
            }
        }



    }
}