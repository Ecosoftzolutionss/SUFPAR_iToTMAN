using DocumentFormat.OpenXml.Office.Word;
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
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
namespace IERP.PURCHASE
{
    public partial class MANUAL_GOODS_RECEIPT : System.Web.UI.Page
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
                cbqtychk.Visible = false;
                Add.Visible = false;
                clear.Visible = false;
                ddlStore.Visible = false;
                Save.Visible = false;
                StoreSection.Visible = false;
                qualitySection.Visible = false;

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
            if (arr.Length < 100)
            {
                return;
            }
            string permission = arr[49];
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
            TextBox txtGR_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtGR_NO");
            TextBox txtPART_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtPART_NO");
            TextBox txtACTUAL_QTY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtACTUAL_QTY");
            TextBox txtBOX_QUANTITY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtBOX_QUANTITY");
            Button btnSave = (Button)this.Master.FindControl("MainContent").FindControl("btnSave");

            if (decimal.TryParse(txtACTUAL_QTY.Text.Trim(), out decimal actualQty) &&
                decimal.TryParse(txtBOX_QUANTITY.Text.Trim(), out decimal boxQty))
            {
                if (boxQty <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showError", "alert('Box quantity must be greater than 0.');", true);
                    txtBOX_QUANTITY.Text = string.Empty;
                    return;
                }
                if (boxQty > actualQty)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showError", "alert('Box quantity cannot exceed actual quantity.');", true);
                    txtBOX_QUANTITY.Text = string.Empty;
                    return;
                }

                // Perform division and round up
                decimal count = actualQty / boxQty;
                count = Math.Ceiling(count);

                // Update the database
                string grNo = txtGR_NO.Text.Trim();
                string partNo = txtPART_NO.Text.Trim();
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    string query = @"
                UPDATE GOODS_RECEIPT_DETAILS
                SET attr1 = @BoxCount, attr2 = @Count
                WHERE gr_no = @GRNo AND part_no = @PartNo AND actual_qty = @ActualQty";
                    using (SqlCommand cmd = new SqlCommand(query, con))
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
                                ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess", "alert('Database updated successfully.');", true);
                                txtBOX_QUANTITY.Text = boxQty.ToString();
                                btnSave.Visible = false; // Hide Save button after successful save
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "showError", "alert('Update failed: No matching record found.');", true);
                                txtBOX_QUANTITY.Text = string.Empty;
                            }
                        }
                        catch (Exception ex)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showError", $"alert('Database error: {ex.Message.Replace("'", "\\'")}');", true);
                            txtBOX_QUANTITY.Text = string.Empty;
                        }
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showError", "alert('Invalid input. Please enter valid numbers.');", true);
                txtBOX_QUANTITY.Text = string.Empty;
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            TextBox txtGR_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtGR_NO");
            TextBox txtPART_NO = (TextBox)this.Master.FindControl("MainContent").FindControl("txtPART_NO");
            TextBox txtACTUAL_QTY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtACTUAL_QTY");
            TextBox txtBOX_QUANTITY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtBOX_QUANTITY");

            if (decimal.TryParse(txtACTUAL_QTY.Text.Trim(), out decimal actualQty) &&
                decimal.TryParse(txtBOX_QUANTITY.Text.Trim(), out decimal boxQty))
            {
                if (boxQty <= 0)
                {
                    lbldep.Text = "Box quantity must be greater than 0.";
                    lbldep.CssClass = "text-danger fw-bold";
                    lbldep.Visible = true;
                    return;
                }

                if (boxQty > actualQty)
                {
                    lbldep.Text = "Box quantity cannot exceed actual quantity.";
                    lbldep.CssClass = "text-danger fw-bold";
                    lbldep.Visible = true;
                    return;
                }

                decimal count = actualQty / boxQty;
                count = Math.Ceiling(count); // Round up the count

                lbldep.Text = $"Count: {count}";
                lbldep.CssClass = "text-success fw-bold";
                lbldep.Visible = true;

                string grNo = txtGR_NO.Text.Trim();
                string partNo = txtPART_NO.Text.Trim();

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    string query = @"
                UPDATE GOODS_RECEIPT_DETAILS
                SET attr1 = @BoxCount, attr2 = @Count
                WHERE gr_no = @GRNo AND part_no = @PartNo AND actual_qty = @ActualQty";

                    using (SqlCommand cmd = new SqlCommand(query, con))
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
                                lbldep.Text += " - Database updated successfully.";
                                lbldep.CssClass = "text-success fw-bold";
                            }
                            else
                            {
                                lbldep.Text = "Update failed: No matching record found.";
                                lbldep.CssClass = "text-danger fw-bold";
                            }
                        }
                        catch (Exception ex)
                        {
                            lbldep.Text = "Database error: " + ex.Message;
                            lbldep.CssClass = "text-danger fw-bold";
                        }
                    }
                }
            }
            else
            {
                lbldep.Text = "Invalid input. Please enter valid numbers.";
                lbldep.CssClass = "text-danger fw-bold";
                lbldep.Visible = true;
            }
        }



        private void DetailGrid()
        {
            string TYPE = "GENERAL";
            string TYPE1 = "CKD";

            con.Open();
            SqlCommand cmd = new SqlCommand(@"
SELECT 
    gr.ID,
    gr.GR_NO,
    gr.GR_DATE,
    grd.PART_NO,
    gr.COMPANY_NAME,
    gr.INV_DC_NO,
    gr.INV_DC_DATE,
    gr.VEHICLE_NO,
    grd.TOTAL_AMT,
    grd.ACTUAL_QTY
FROM GOODS_RECEIPT gr
LEFT JOIN GOODS_RECEIPT_DETAILS grd 
    ON gr.GR_NO = grd.GR_NO
ORDER BY gr.ID DESC;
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
                    ddlcomidname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Supplier", ""));

                    txtponumber.Items.Clear();
                    txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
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
                LoadPartsByCompany(compId);  // ← THIS IS NEW & MAIN
                LoadCompanyName(compId);
            }
            else
            {
                txtponumber.Items.Clear();
                txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                LoadCompanyName(compId);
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
        public void LoadPartsByCompany(string compId)
        {
            string query = @"
        SELECT DISTINCT POD.PO_PART_NO + ' | ' + POD.PO_PART_NAME AS PartDisplay,
                        POD.PO_PART_NO, POD.PO_PART_NAME
        FROM PURCHASE_ORDER PO
        INNER JOIN PURCHASE_ORDERDETAILS POD ON PO.PO_NO = POD.PO_NO
        WHERE PO.PO_COMPANYID = @COMP_ID
          AND POD.PO_STATUS = 'Open'
          AND (PO.PO_EXPIRYDATE IS NULL OR PO.PO_EXPIRYDATE > CAST(GETDATE() AS DATE))
        ORDER BY POD.PO_PART_NAME";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@COMP_ID", compId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                if (dt.Rows.Count > 0)
                {
                    ddlPartno_name.DataSource = dt;
                    ddlPartno_name.DataTextField = "PartDisplay";
                    ddlPartno_name.DataValueField = "PO_PART_NO";  // We'll use PART_NO as key
                    ddlPartno_name.DataBind();
                    ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Part --", "0"));
                    ddlPartno_name.Visible = true;
                    lbalert.Visible = false;
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "No Parts found for this supplier";
                    ddlPartno_name.Items.Clear();
                    ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Part --", "0"));
                }
            }
        }
        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedPartNo = ddlPartno_name.SelectedValue;
            string compId = ddlcomidname.SelectedValue;

            txtponumber.Items.Clear();
            GridView1.DataSource = null;
            GridView1.DataBind();

            if (selectedPartNo != "0" && !string.IsNullOrEmpty(compId))
            {
                LoadPONumbersByCompanyAndPart(compId, selectedPartNo);

                // Optional: Show part name in a label
                string partText = ddlPartno_name.SelectedItem.Text;
                // lblSelectedPart.Text = partText;
            }
            else
            {
                txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
            }
        }

        public void LoadPONumbersByCompanyAndPart(string compId, string partNo)
        {
            string query = @"
        SELECT DISTINCT PO.PO_NO
        FROM PURCHASE_ORDER PO
        INNER JOIN PURCHASE_ORDERDETAILS POD ON PO.PO_NO = POD.PO_NO
        WHERE PO.PO_COMPANYID = @COMP_ID
          AND POD.PO_PART_NO = @PART_NO
          AND POD.PO_STATUS = 'Open'
          AND PO.PO_STATUS = 'Open'
          AND (PO.PO_EXPIRYDATE IS NULL OR PO.PO_EXPIRYDATE > CAST(GETDATE() AS DATE))
        ORDER BY PO.PO_NO";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@COMP_ID", compId);
                cmd.Parameters.AddWithValue("@PART_NO", partNo);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                if (dt.Rows.Count > 0)
                {
                    txtponumber.DataSource = dt;
                    txtponumber.DataTextField = "PO_NO";
                    txtponumber.DataValueField = "PO_NO";
                    txtponumber.DataBind();
                    txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                    txtponumber.Visible = true;
                    lbalert.Visible = false;
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "No Open PO found for this Part";
                    txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                }
            }
        }
        protected void txtponumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            string poNo = txtponumber.SelectedValue;
            string partNo = ddlPartno_name.SelectedValue;

            if (!string.IsNullOrEmpty(poNo) && partNo != "0")
            {
                LoadPODetails(poNo, partNo);
                // ✅ SHOW buttons AFTER grid loads
                if (GridView1.Rows.Count > 0)
                {
                    Add.Visible = true;
                    clear.Visible = true;
                }
            }
        }

        public void LoadPODetails(string poNo, string partNo)
        {
            string query = @"
        SELECT PO_NO, PO_PART_NO, PO_TYPE, PO_PART_NAME, PO_QTY, PO_BALQTY, 
               PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER
        FROM PURCHASE_ORDERDETAILS 
        WHERE PO_NO = @PO_NO AND PO_PART_NO = @PART_NO AND PO_STATUS = 'Open'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PO_NO", poNo);
                cmd.Parameters.AddWithValue("@PART_NO", partNo);

                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(r);

                GridView1.DataSource = dt;
                GridView1.DataBind();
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

            Response.Redirect("MANUAL_GOODS_RECEIPT.aspx");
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


                //if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Please Enter Vehicle No  ";
                //    txtvechicleno.Focus();
                //    goto UpdateUI;
                //}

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
                    TextBox txtbatchno = gvrow.Cells[10].FindControl("txtbatchno") as TextBox;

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
                    //if (Convert.ToDecimal(txtindcqty.Text) > Convert.ToDecimal((gvrow.Cells[4].FindControl("txtBalQty") as TextBox).Text))
                    //{
                    //    lbalert.Visible = true;
                    //    lbalert.Text = "INV/DC Qty Can't be More Than BAL Qty";
                    //    txtindcqty.Text = "";
                    //    txtindcqty.BorderColor = System.Drawing.Color.Red;
                    //    goto UpdateUI;
                    //}
                }
                // Track cumulative actual quantities per part in dt
                //Dictionary<string, decimal> dtCumulativeQty = new Dictionary<string, decimal>();
                //foreach (DataRow row in dt.Rows)
                //{
                //    string partId = row["PO_PART_NO"].ToString();
                //    decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;
                //    if (dtCumulativeQty.ContainsKey(partId))
                //        dtCumulativeQty[partId] += qty;
                //    else
                //        dtCumulativeQty[partId] = qty;
                //}
                Dictionary<(string partId, string poNo), decimal> dtCumulativeQty = new Dictionary<(string, string), decimal>();

                // Populating the dictionary
                foreach (DataRow row in dt.Rows)
                {
                    string poNo = row["PO_NO"].ToString();
                    string partId = row["PO_PART_NO"].ToString();
                    decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;

                    var key = (partId, poNo);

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
                    string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @invdcno";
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
                            //return;
                        }
                    }

                    // Process GridView rows
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        if (rowS.RowType == DataControlRowType.DataRow)
                        {
                            // Extract data from cells
                            string poNo = rowS.Cells[0].Text.Trim();
                            string partId = rowS.Cells[1].Text.Trim();
                            string partName = rowS.Cells[2].Text.Trim();
                            string sgst = rowS.Cells[8].Text.Trim();
                            string cgst = rowS.Cells[9].Text.Trim();
                            string igst = rowS.Cells[10].Text.Trim();

                            // Extract data from TextBox controls
                            TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                            TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                            TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                            TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                            TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                            TextBox txtbatchno = (TextBox)rowS.FindControl("txtbatchno");

                            // Parse quantities
                            //decimal invDcQty = decimal.TryParse(txtinvdcqty?.Text, out decimal dcQty) ? dcQty : 0;
                            //decimal actQty = decimal.TryParse(txtactqty?.Text, out decimal qty) ? qty : 0;
                            //decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            //decimal rate = actQty1;
                            //decimal exe = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                            //decimal totalAmount = actQty * actQty1 + exe;
                            //decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;
                            decimal invDcQty = 0;
                            decimal actQty = 0;
                            bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                            bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;

                            decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            decimal rate = actQty1;
                            decimal exe = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                            decimal totalAmount = actQty * actQty1; // From Code B
                            decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;
                            // Validate total actual quantity
                            //decimal existingQtyInDt = dtCumulativeQty.ContainsKey(partId) ? dtCumulativeQty[partId] : 0;

                            bool isDuplicatePart = dt.AsEnumerable().Any(row => row["PO_PART_NO"].ToString() == partId);
                            if (isDuplicatePart)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Part No: {partId} already added.";
                                goto UpdateUI;
                            }



                            var lookupKey = (partId, poNo);
                            decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                            decimal totalActualQty = existingQtyInDt + actQty;
                            //if (invDcQty < actQty)
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = "Inv QtyKg Not Greater Than Inv Qty";
                            //    txtactqty.Text = "";
                            //    txtactqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI; // Keep UI visible
                            //}
                            //if ((Convert.ToDecimal((txtpobalqty).Text.ToString()) < Convert.ToDecimal(((txtinvdcqty)).Text.ToString())))    // CHECK INVOICE QTY IS MORE THAN PO QTY
                            //{
                            //    lbalert.Visible = true;
                            //    //lbalert.Text = "Po Quantity is more than  Actual Quantity";
                            //    lbalert.Text = " INV/DC Qty  Can't be More Than BAL Qty";
                            //    txtinvdcqty.Text = "";
                            //    txtinvdcqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI; // Keep UI visible
                            //}
                            //if (totalActualQty > shi)
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = $"Actual Quantity for Part No: {partId} exceeds Balance Quantity ({shi})!";
                            //    txtactqty.Text = "";
                            //    txtactqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI;
                            //    //return;
                            //}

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
                                        //return;
                                    }
                                }

                                bool isDuplicateBatch = dt.AsEnumerable().Any(row => row["BATCH NO"].ToString() == txtbatchno.Text.ToUpper());
                                if (isDuplicateBatch)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Batch No is already found.";
                                    goto UpdateUI;
                                    //return;
                                }
                            }
                            // Add data to dt (from second code, with first code's column names)
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                // Add data to dt
                                DataRow dr = dt.NewRow();
                                dr["PO_NO"] = poNo;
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
                                //dr["BATCH NO"] = txtbatchno?.Text.ToUpper() ?? "";
                                dt.Rows.Add(dr);

                                // Update cumulative quantity
                                var key = (partId, poNo);
                                if (dtCumulativeQty.ContainsKey(key))
                                    dtCumulativeQty[key] += actQty;
                                else
                                    dtCumulativeQty[key] = actQty;
                            }
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                // Add data to dt1
                                DataRow dr1 = dt1.NewRow();
                                dr1["PO_NO"] = poNo;
                                dr1["PO_PART_NO"] = partId;
                                dr1["PO_PART_NAME"] = partName;
                                dr1["ACTUAL_QTY"] = actQty;
                                dr1["REJECTED_QTY"] = 0;
                                dr1["REMARKS"] = "";
                                dt1.Rows.Add(dr1);
                            }
                        }
                    }
                }

                //sufpar update 

                //Session["QualityData"] = dt1;   // send dt1 to next page
                //Response.Redirect("Quality_Check.aspx");
                //return;
                //doned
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
                    qualitySection.Visible = false;
                    StoreSection.Visible = false;
                    Save.Visible = false;
                    cbqtychk.Visible = false;
                }
                else
                {
                    cbqtychk.Visible = true;
                    ddlStore.Visible = true;
                    qualitySection.Visible = true;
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

                //if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Please Enter Vehicle No  ";
                //    txtvechicleno.Focus();
                //    goto UpdateUI;
                //}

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
                    TextBox txtbatchno = gvrow.Cells[10].FindControl("txtbatchno") as TextBox;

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
                    //if (Convert.ToDecimal(txtindcqty.Text) > Convert.ToDecimal((gvrow.Cells[4].FindControl("txtBalQty") as TextBox).Text))
                    //{
                    //    lbalert.Visible = true;
                    //    lbalert.Text = "INV/DC Qty Can't be More Than BAL Qty";
                    //    txtindcqty.Text = "";
                    //    txtindcqty.BorderColor = System.Drawing.Color.Red;
                    //    goto UpdateUI;
                    //}
                }
                // Track cumulative actual quantities per part in dt
                //Dictionary<string, decimal> dtCumulativeQty = new Dictionary<string, decimal>();
                //foreach (DataRow row in dt.Rows)
                //{
                //    string partId = row["PO_PART_NO"].ToString();
                //    decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;
                //    if (dtCumulativeQty.ContainsKey(partId))
                //        dtCumulativeQty[partId] += qty;
                //    else
                //        dtCumulativeQty[partId] = qty;
                //}

                // Corrected dictionary declaration
                Dictionary<(string partId, string poNo), decimal> dtCumulativeQty = new Dictionary<(string, string), decimal>();

                // Populating the dictionary
                foreach (DataRow row in dt.Rows)
                {
                    string poNo = row["PO_NO"].ToString();
                    string partId = row["PO_PART_NO"].ToString();
                    decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;

                    var key = (partId, poNo);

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
                            return;
                        }
                    }

                    // Process GridView rows
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        if (rowS.RowType == DataControlRowType.DataRow)
                        {
                            // Extract data from cells
                            string poNo = rowS.Cells[0].Text.Trim();
                            string partId = rowS.Cells[1].Text.Trim();
                            string partName = rowS.Cells[2].Text.Trim();
                            string sgst = rowS.Cells[8].Text.Trim();
                            string cgst = rowS.Cells[9].Text.Trim();
                            string igst = rowS.Cells[10].Text.Trim();

                            // Extract data from TextBox controls
                            TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                            TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                            TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                            TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                            TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                            TextBox txtbatchno = (TextBox)rowS.FindControl("txtbatchno");

                            // Parse quantities
                            //decimal invDcQty = decimal.TryParse(txtinvdcqty?.Text, out decimal dcQty) ? dcQty : 0;
                            //decimal actQty = decimal.TryParse(txtactqty?.Text, out decimal qty) ? qty : 0;
                            //decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            //decimal rate = actQty1;
                            //decimal exe = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                            //decimal totalAmount = actQty * actQty1 + exe;
                            //decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;

                            decimal invDcQty = 0;
                            decimal actQty = 0;
                            bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                            bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;

                            decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            decimal rate = actQty1;
                            decimal exe = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                            decimal totalAmount = actQty * actQty1; // From Code B
                            decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;
                            // Validate total actual quantity
                            //decimal existingQtyInDt = dtCumulativeQty.ContainsKey(partId) ? dtCumulativeQty[partId] : 0;

                            bool isDuplicatePart = dt.AsEnumerable().Any(row => row["PO_PART_NO"].ToString() == partId);
                            if (isDuplicatePart)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Part No: {partId} already added.";
                                goto UpdateUI;
                            }


                            var lookupKey = (partId, poNo);
                            decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                            decimal totalActualQty = existingQtyInDt + actQty;
                            //if (invDcQty < actQty)
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = "Actuall Qty Not Greater Than Inv Qty";
                            //    txtactqty.Text = "";
                            //    txtactqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI; // Keep UI visible
                            //}
                            //if ((Convert.ToDecimal((txtpobalqty).Text.ToString()) < Convert.ToDecimal(((txtinvdcqty)).Text.ToString())))    // CHECK INVOICE QTY IS MORE THAN PO QTY
                            //{
                            //    lbalert.Visible = true;
                            //    //lbalert.Text = "Po Quantity is more than  Actual Quantity";
                            //    lbalert.Text = " INV/DC Qty  Can't be More Than BAL Qty";
                            //    txtinvdcqty.Text = "";
                            //    txtinvdcqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI; // Keep UI visible
                            //}
                            //if (totalActualQty > balQty)
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = $"Actual Quantity for Part No: {partId} exceeds Balance Quantity ({balQty})!";
                            //    txtactqty.Text = "";
                            //    txtactqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI;
                            //    //return;
                            //}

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
                                        //return;
                                    }
                                }

                                bool isDuplicateBatch = dt.AsEnumerable().Any(row => row["BATCH NO"].ToString() == txtbatchno.Text.ToUpper());
                                if (isDuplicateBatch)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Batch No is already found.";
                                    goto UpdateUI;
                                    //return;
                                }
                            }

                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                // Add data to dt
                                DataRow dr = dt.NewRow();
                                dr["PO_NO"] = poNo;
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
                                //dr["BATCH NO"] = txtbatchno?.Text.ToUpper() ?? "";
                                dt.Rows.Add(dr);

                                // Update cumulative quantity using (partId, poNo) as the key
                                var key = (partId, poNo);
                                if (dtCumulativeQty.ContainsKey(key))
                                    dtCumulativeQty[key] += actQty;
                                else
                                    dtCumulativeQty[key] = actQty;
                            }

                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                // Add data to dt1
                                DataRow dr1 = dt1.NewRow();
                                dr1["PO_NO"] = poNo;
                                dr1["PO_PART_NO"] = partId;
                                dr1["PO_PART_NAME"] = partName;
                                dr1["ACTUAL_QTY"] = actQty;
                                dr1["REJECTED_QTY"] = 0;
                                dr1["REMARKS"] = "";
                                dt1.Rows.Add(dr1);
                            }
                        }
                    }
                }
                //sufpar upadate  ds

                //Session["QualityData"] = dt1;   // send dt1 to next page
                //Response.Redirect("Quality_Check.aspx");
                //return;
                //done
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
                    qualitySection.Visible = false;
                    StoreSection.Visible = false;
                    Save.Visible = false;
                    cbqtychk.Visible = false;
                }
                else
                {
                    cbqtychk.Visible = true;
                    ddlStore.Visible = true;
                    qualitySection.Visible = true;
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
            dt.Columns.Add("PO_NO", typeof(string));
            dt.Columns.Add("PO_PART_NO", typeof(string));
            dt.Columns.Add("PO_PART_NAME", typeof(string));
            dt.Columns.Add("INV_DC_QTY", typeof(decimal));
            dt.Columns.Add("ACTUAL_QTY", typeof(decimal));
            dt.Columns.Add("PO_QTY", typeof(string));
            dt.Columns.Add("PO_BAL_QTY", typeof(string));
            dt.Columns.Add("RATE", typeof(decimal));
            //dt.Columns.Add("INPUT_QTY", typeof(string));

            //dt.Columns.Add("CHANGEINPUT_QTY", typeof(string));

            ////dt.Columns.Add("MC NUMBER", typeof(string));
            ////dt.Columns.Add("MILL CODE", typeof(string));
            //dt.Columns.Add("BATCH NO", typeof(string));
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
            Qtycheck.DataSource = dt1;
            Qtycheck.DataBind();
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
            public string PONumber { get; set; }
            public string PartNumber { get; set; }
            public string PartName { get; set; }
            public string InvoiceQuantity { get; set; }
            public string ActualQuantity { get; set; }
            public string POQuantity { get; set; }
            public string POBalQuantity { get; set; }
            //public string InputQuantity { get; set; }
            //public string ChangeInputQuantity { get; set; }
            public string Rate { get; set; }
            //public string MCNumber { get; set; }
            //public string MillCode { get; set; }
            //public string BatchNo { get; set; }
            public string SGST { get; set; }
            public string CGST { get; set; }
            public string IGST { get; set; }
            public string TotalAmount { get; set; }
        }

        public class SecondGridData
        {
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
                    PONumber = ((TextBox)row.FindControl("txtpono")).Text,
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

        private List<SecondGridData> GetSecondGridData()
        {
            var secondGridDataList = new List<SecondGridData>();
            foreach (GridViewRow row in Qtycheck.Rows)
            {
                var data = new SecondGridData
                {
                    PONumber = ((TextBox)row.FindControl("txtpono")).Text,
                    PartNumber = ((TextBox)row.FindControl("txtpartno")).Text,
                    PartName = ((TextBox)row.FindControl("txtpartname")).Text,
                    ActualQuantity = ((TextBox)row.FindControl("txtactqty")).Text,
                    RejectedQuantity = ((TextBox)row.FindControl("txtrejqty")).Text,
                    Remarks = ((TextBox)row.FindControl("txtremarks")).Text
                };
                secondGridDataList.Add(data);
            }
            return secondGridDataList;
        }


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

        private string GenerateNextGRNumber(SqlConnection con)
        {
            // Get current financial year code like "2526", "2627"
            string financialYear = GetCurrentFinancialYear();

            string lastGRNumber = null;

            // Fetch the last GR_NO that starts with the current financial year
            string query = "SELECT TOP 1 GR_NO FROM GOODS_RECEIPT_DETAILS WHERE GR_NO LIKE @fy + '%' ORDER BY GR_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@fy", "SUFGRN" + financialYear);
                object result = cmd.ExecuteScalar();
                lastGRNumber = result != null ? result.ToString() : null;
            }

            if (!string.IsNullOrEmpty(lastGRNumber))
            {
                // Extract the numeric part after SUFGRN + financial year
                string numberPart = lastGRNumber.Substring(10); // SUFGRN(6) + FY(4) = 10 chars
                if (long.TryParse(numberPart, out long lastNumber))
                {
                    long nextNumber = lastNumber + 1;
                    return $"SUFGRN{financialYear}{nextNumber.ToString("D8")}";
                }
            }

            // If no record found, start from 00000001
            return $"SUFGRN{financialYear}00000001";
        }


        // Helper method to calculate the current financial year code
        private string GetCurrentFinancialYear()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            int endYear = startYear + 1;

            // Get last two digits of each year
            string fy = (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
            return fy;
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

             if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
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
            else if (ddlStore.SelectedIndex <= 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Store";
                txtinvdcdate.Focus();
                Save.Visible = true;  // Maybe you meant Save.Visible = false?
                return;
            }
            Add.Visible = true;
            clear.Visible = true;

            var firstGridData = GetFirstGridData();
            var secondGridData = GetSecondGridData();
            string store = ddlStore.SelectedItem.ToString();

            string ponumber = "";
            string partnumber = "";
            decimal price = 0;

            // Store original ActualQuantity for each item before any adjustments (for PO balance and QC calculation)
            // Using Dictionary to avoid modifying the model classes
            Dictionary<string, string> originalActuals = new Dictionary<string, string>();
            foreach (var item in firstGridData)
            {
                string key = $"{item.PONumber}_{item.PartNumber}";
                originalActuals[key] = item.ActualQuantity;
            }

            // Validation: Check if RejectedQuantity > ActualQuantity when quality check is enabled
            if (cbqtychk.Checked)
            {
                foreach (var firstItem in firstGridData)
                {
                    var matchingSecondItems = secondGridData
                        .Where(s => s.PONumber == firstItem.PONumber && s.PartNumber == firstItem.PartNumber)
                        .ToList();

                    if (matchingSecondItems.Any())
                    {
                        foreach (var secondItem in matchingSecondItems)
                        {
                            if (string.IsNullOrWhiteSpace(secondItem.RejectedQuantity))
                            {
                                // If no value is entered, skip this record without validation
                                continue;
                            }

                            decimal actualQty;
                            decimal rejectedQty;

                            // Parse quantities and handle invalid inputs
                            if (!decimal.TryParse(firstItem.ActualQuantity, out actualQty) || !decimal.TryParse(secondItem.RejectedQuantity, out rejectedQty))
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Invalid quantity format for Part No: {firstItem.PartNumber}, PO No: {firstItem.PONumber}";
                                Save.Visible = true;
                                return;
                            }

                            // Validate: RejectedQty should be greater than 0
                            if (rejectedQty <= 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Rejected Quantity must be greater than 0 for Part No: {firstItem.PartNumber}, PO No: {firstItem.PONumber}";
                                Save.Visible = true;
                                return;
                            }

                            // Validate: RejectedQty should not exceed ActualQty
                            if (rejectedQty > actualQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Rejected Quantity ({rejectedQty}) cannot be greater than Actual Quantity ({actualQty}) for Part No: {firstItem.PartNumber}, PO No: {firstItem.PONumber}";
                                Save.Visible = true;
                                return;
                            }

                            // Adjust ActualQuantity: ActualQty = ActualQty - RejectedQty (for stock/receipt)
                            firstItem.ActualQuantity = (actualQty - rejectedQty).ToString();
                        }
                    }
                }
            }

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
                        byte[] pdfBytes = null;
                        string fileName = null;

                        if (fuInvoicePDF.HasFile)
                        {
                            string extension = Path.GetExtension(fuInvoicePDF.FileName).ToLower();
                            if (extension != ".pdf")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Only PDF files are allowed!');", true);
                                return;
                            }

                            // Optional: size limit (e.g. 10 MB)
                            if (fuInvoicePDF.PostedFile.ContentLength > 10 * 1024 * 1024)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('File size exceeds 10MB limit!');", true);
                                return;
                            }

                            pdfBytes = fuInvoicePDF.FileBytes;
                            fileName = fuInvoicePDF.FileName;
                        }
                        // ========================
                        // LOOP → Item-wise inserts
                        // ========================
                        foreach (var item in firstGridData)
                        {
                            ponumber = item.PONumber;
                            partnumber = item.PartNumber;

                            decimal poqty = Convert.ToDecimal(item.POBalQuantity);
                            decimal acqty = Convert.ToDecimal(item.InvoiceQuantity);
                            // Use original ActualQuantity for PO balance calculation (full received qty, including rejected)
                            string originalActualStr = originalActuals[$"{item.PONumber}_{item.PartNumber}"];
                            decimal originalCoilQty = Convert.ToDecimal(originalActualStr);
                            decimal coilqty = Convert.ToDecimal(item.ActualQuantity); // Adjusted for stock (good qty only)
                            decimal balsheet = poqty - acqty;
                            // For balcoil, always subtract the full original received qty from PO balance
                            decimal balcoil = poqty - originalCoilQty;

                            decimal sgst = Convert.ToDecimal(item.SGST);
                            decimal cgst = Convert.ToDecimal(item.CGST);
                            decimal igst = Convert.ToDecimal(item.IGST);
                            price = Convert.ToDecimal(item.TotalAmount);

                            string sgstamt = (price * sgst / 100).ToString("0.00");
                            string cgstamt = (price * cgst / 100).ToString("0.00");
                            string igstamt = (price * igst / 100).ToString("0.00");

                            // 1. GOODS_RECEIPT_DETAILS
                            //            string query1 = @"INSERT INTO GOODS_RECEIPT_DETAILS 
                            //(GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,PART_NO,PART_NAME,INV_DCQTY,ACTUAL_QTY,
                            // RATE,MC_NO,MILL_CODE,SGST_PER,CGST_PER,IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE,
                            // TOTAL_AMT,USERSTAMP,TIMESTAMP,COMP_NAME,Duty)
                            //VALUES (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @PartNumber,
                            // @PartName, @InvoiceQty, @ActualQty, @Rate, @MCNumber, @MillCode,  
                            // @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, 
                            // @Userstamp, @Timestamp,@compname,@duty)";


                            //using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            //{
                            //    cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                            //    cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                            //    cmd1.Parameters.AddWithValue("@PONumber", item.PONumber);
                            //    cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                            //    cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                            //    cmd1.Parameters.AddWithValue("@InvoiceQty", item.InvoiceQuantity);
                            //    cmd1.Parameters.AddWithValue("@ActualQty", item.ActualQuantity); // Adjusted good qty
                            //    cmd1.Parameters.AddWithValue("@Rate", item.Rate);
                            //    cmd1.Parameters.AddWithValue("@MCNumber", "0");
                            //    cmd1.Parameters.AddWithValue("@MillCode", "0");
                            //    cmd1.Parameters.AddWithValue("@SGST", sgst);
                            //    cmd1.Parameters.AddWithValue("@CGST", cgst);
                            //    cmd1.Parameters.AddWithValue("@IGST", igst);
                            //    cmd1.Parameters.AddWithValue("@SGSTAmt", sgstamt);
                            //    cmd1.Parameters.AddWithValue("@CGSTAmt", cgstamt);
                            //    cmd1.Parameters.AddWithValue("@IGSTAmt", igstamt);
                            //    cmd1.Parameters.AddWithValue("@duty", txtexcise.Text);
                            //    cmd1.Parameters.AddWithValue("@TotalAmt", item.TotalAmount);
                            //    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                            //    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                            //    cmd1.Parameters.AddWithValue("@compname", compname.Text.Trim());
                            //    cmd1.ExecuteNonQuery();
                            //}

                            //sufpar update

                            string[] storeRack = ddlStore.SelectedItem.Text.Split('-');
                            string storeName = storeRack[0].Trim();
                             string rackNo = storeRack.Length > 1 ? storeRack[1].Trim() : "";
                            string query1 = @"INSERT INTO GOODS_RECEIPT_DETAILS 
                            (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,PART_NO,PART_NAME,INV_DCQTY,ACTUAL_QTY,
                            RATE,MC_NO,MILL_CODE,SGST_PER,CGST_PER,IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE,
                            TOTAL_AMT,USERSTAMP,TIMESTAMP,COMP_NAME,Duty,STATUS,ATTR6,ATTR7)
                            VALUES (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @PartNumber,
                             @PartName, @InvoiceQty, @ActualQty, @Rate, @MCNumber, @MillCode,  
                             @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, 
                             @Userstamp, @Timestamp,@compname,@duty,'OPEN',@Store,@RackNo)";


                            using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            {
                                cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                cmd1.Parameters.AddWithValue("@PONumber", item.PONumber);
                                cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                cmd1.Parameters.AddWithValue("@PartName", item.PartName);

                                cmd1.Parameters.AddWithValue("@InvoiceQty", Convert.ToDecimal(item.InvoiceQuantity));
                                cmd1.Parameters.AddWithValue("@ActualQty", Convert.ToDecimal(item.ActualQuantity));
                                cmd1.Parameters.AddWithValue("@Rate", Convert.ToDecimal(item.Rate));

                                cmd1.Parameters.AddWithValue("@MCNumber", "0");
                                cmd1.Parameters.AddWithValue("@MillCode", "0");

                                cmd1.Parameters.AddWithValue("@SGST", sgst);
                                cmd1.Parameters.AddWithValue("@CGST", cgst);
                                cmd1.Parameters.AddWithValue("@IGST", igst);

                                cmd1.Parameters.AddWithValue("@SGSTAmt", Convert.ToDecimal(sgstamt));
                                cmd1.Parameters.AddWithValue("@CGSTAmt", Convert.ToDecimal(cgstamt));
                                cmd1.Parameters.AddWithValue("@IGSTAmt", Convert.ToDecimal(igstamt));

                                cmd1.Parameters.AddWithValue("@duty", string.IsNullOrWhiteSpace(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text));

                                cmd1.Parameters.AddWithValue("@TotalAmt", Convert.ToDecimal(item.TotalAmount));

                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                cmd1.Parameters.AddWithValue("@compname", compname.Text.Trim());
                                cmd1.Parameters.AddWithValue("@Store", storeName);
                                cmd1.Parameters.AddWithValue("@RackNo", rackNo);
                                cmd1.ExecuteNonQuery();
                            }

                            //doned


//                            // 2. STORE_TRANSACTION
//                            string Store_qry = @"INSERT INTO STORE_TRANSACTION 
//                (GR_NO,STORE_NAME, RACK_NO,PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP,STATUS,QTYKGS) 
//                VALUES (@GRNumber,@Store,@RackNo, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp,@status,@QtyINKG)";

//                            using (SqlCommand cmd1 = new SqlCommand(Store_qry, conn, transaction))
//                            {
//                                string[] storeRack = ddlStore.SelectedItem.Text.Split('-');
//                                string storeName = storeRack[0].Trim();
//                                string rackNo = storeRack.Length > 1 ? storeRack[1].Trim() : "";

//                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
//                                cmd1.Parameters.AddWithValue("@Store", storeName);
//                                cmd1.Parameters.AddWithValue("@RackNo", rackNo);
//                                cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
//                                cmd1.Parameters.AddWithValue("@PartName", item.PartName);
//                                cmd1.Parameters.AddWithValue("@Qty", item.ActualQuantity); // Adjusted good qty
//                                cmd1.Parameters.AddWithValue("@QtyINKG", item.ActualQuantity); // Adjusted good qty
//                                cmd1.Parameters.AddWithValue("@status", "OPEN");
//                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
//                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
//                                cmd1.ExecuteNonQuery();
//                            }

//                            // 3. STOCK (Insert/Update)
//                            string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
//                            using (SqlCommand cmd = new SqlCommand(stockpart, conn, transaction))
//                            {
//                                cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
//                                using (SqlDataReader rdr = cmd.ExecuteReader())
//                                {
//                                    if (rdr.Read())
//                                    {
//                                        decimal stockqty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
//                                        decimal qtykg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;
//                                        rdr.Close();

//                                        decimal totqty = stockqty + Convert.ToDecimal(item.ActualQuantity); // Adjusted good qty
//                                        decimal totinputqty = qtykg + Convert.ToDecimal(item.ActualQuantity); // Adjusted good qty

//                                        string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG = @totQty WHERE PART_ID = @PartNo";
//                                        using (SqlCommand _cmd = new SqlCommand(updqry, conn, transaction))
//                                        {
//                                            _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
//                                            _cmd.Parameters.AddWithValue("@Qty", totqty);
//                                            _cmd.Parameters.AddWithValue("@totQty", totinputqty);
//                                            _cmd.ExecuteNonQuery();
//                                        }
//                                    }
//                                    else
//                                    {
//                                        rdr.Close();
//                                        string insertqry = "INSERT INTO STOCK (PART_ID,QTY,F_STATUS,F_USER_STAMP,F_TIME_STAMP,QTY_KG) VALUES (@PartNo,@Qty,@Status,@Userstamp,@Timestamp,@totQty)";
//                                        using (SqlCommand _cmd = new SqlCommand(insertqry, conn, transaction))
//                                        {
//                                            _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
//                                            _cmd.Parameters.AddWithValue("@Qty", item.ActualQuantity); // Adjusted good qty
//                                            _cmd.Parameters.AddWithValue("@totQty", item.ActualQuantity); // Adjusted good qty
//                                            _cmd.Parameters.AddWithValue("@Status", "NEW");
//                                            _cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
//                                            _cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
//                                            _cmd.ExecuteNonQuery();
//                                        }
//                                    }
//                                }
//                            }

//                            DateTime currentDate = DateTime.Today;
//                            // 2. STOCK_LEDGER (Insert/Update) - NEW LOGIC
//                            if (!string.IsNullOrEmpty(item.PartNumber) && item.ActualQuantity != null)
//                            {
//                                // Check if the part exists in STOCK_LEDGER for the current date
//                                string checkLedgerQuery = @"
//                    SELECT COUNT(*)
//                    FROM STOCK_LEDGER
//                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
//                                bool ledgerRecordExists = false;
//                                using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, conn, transaction))
//                                {
//                                    checkLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
//                                    checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
//                                    ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
//                                }

//                                // Get opening stock from previous day or last available day
//                                decimal openingStockQty = 0;
//                                decimal openingStockValue = 0;
//                                string previousDayQuery = @"
//SELECT TOP 1 ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
//FROM STOCK_LEDGER
//WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
//GROUP BY CAST([TIMESTAMP] AS DATE)
//ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
//                                using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, conn, transaction))
//                                {
//                                    previousDayCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
//                                    previousDayCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
//                                    using (SqlDataReader reader = previousDayCmd.ExecuteReader())
//                                    {
//                                        if (reader.Read())
//                                        {
//                                            openingStockQty = reader.GetDecimal(0);
//                                            openingStockValue = reader.GetDecimal(1);
//                                        }
//                                    }
//                                }
//                                // Calculate RECEIPT_VALUE using adjusted qty (good qty only)
//                                decimal receiptValue = item.Rate != null && item.ActualQuantity != null
//                                    ? Math.Round(Convert.ToDecimal(item.ActualQuantity) * Convert.ToDecimal(item.Rate), 2)
//                                    : 0;

//                                if (ledgerRecordExists)
//                                {
//                                    // Update existing record in STOCK_LEDGER
//                                    string updateLedgerQuery = @"
//                        UPDATE STOCK_LEDGER
//                        SET RECEIPT_QTY = RECEIPT_QTY + @ReceivedQty,
//                            RECEIPT_VALUE = RECEIPT_VALUE + @ReceiptValue,
//                            [TIMESTAMP] = @Now,
//                            USER_STAMP = @User
//                        WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
//                                    using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, conn, transaction))
//                                    {
//                                        updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", item.ActualQuantity); // Adjusted good qty
//                                        updateLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
//                                        updateLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
//                                        updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
//                                        updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                        updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
//                                        updateLedgerCmd.ExecuteNonQuery();
//                                    }
//                                }
//                                else
//                                {
//                                    // Insert new record into STOCK_LEDGER
//                                    string insertLedgerQuery = @"
//                        INSERT INTO STOCK_LEDGER
//                        (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
//                         [TIMESTAMP], USER_STAMP)
//                        VALUES
//                        (@PartNo, @OpeningStockQty, @OpeningStockValue, @ReceivedQty, @ReceiptValue,
//                         @Now, @User)";
//                                    using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, conn, transaction))
//                                    {
//                                        insertLedgerCmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
//                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
//                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
//                                        insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", item.ActualQuantity); // Adjusted good qty
//                                        insertLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
//                                        insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
//                                        insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
//                                        insertLedgerCmd.ExecuteNonQuery();
//                                    }
//                                }
//                            }

                            // 4. PURCHASE_ORDERDETAILS update
                            string mattype = "";
                            string part1 = "SELECT MATERIAL_TYPE FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlCommand cmd = new SqlCommand(part1, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                object res = cmd.ExecuteScalar();
                                if (res != null) mattype = res.ToString();
                            }

                            // Use balcoil with originalCoilQty for subtraction (full received qty)
                            string updqry2 = "UPDATE PURCHASE_ORDERDETAILS SET PO_BALQTY = @Qty WHERE PO_PART_NO = @PartNo AND PO_NO = @PONumber";
                            using (SqlCommand _cmd2 = new SqlCommand(updqry2, conn, transaction))
                            {
                                _cmd2.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                _cmd2.Parameters.AddWithValue("@Qty", (mattype == "SHEET" ? balsheet : balcoil)); // Now balcoil uses original
                                _cmd2.Parameters.AddWithValue("@PONumber", item.PONumber);
                                _cmd2.ExecuteNonQuery();
                            }

                            //string updateDetailsStatusQuery = @"UPDATE PURCHASE_ORDERDETAILS SET PO_STATUS = 'CANCEL' 
                            //                    WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,4)) = 0";
                            //using (SqlCommand updateDetailsCmd = new SqlCommand(updateDetailsStatusQuery, conn, transaction))
                            //{
                            //    updateDetailsCmd.Parameters.AddWithValue("@PONumber", item.PONumber);
                            //    updateDetailsCmd.ExecuteNonQuery();
                            //}

                            string checkBalanceQuery = "SELECT COUNT(*) FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,4)) > 0";
                            using (SqlCommand checkCmd = new SqlCommand(checkBalanceQuery, conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@PONumber", item.PONumber);
                                int nonZeroCount = (int)checkCmd.ExecuteScalar();

                                if (nonZeroCount == 0)
                                {
                                    //string updatePOStatusQuery = "UPDATE PURCHASE_ORDER SET PO_STATUS = 'CANCEL' WHERE PO_NO = @PONumber";
                                    //using (SqlCommand updateCmd = new SqlCommand(updatePOStatusQuery, conn, transaction))
                                    //{
                                    //    updateCmd.Parameters.AddWithValue("@PONumber", item.PONumber);
                                    //    updateCmd.ExecuteNonQuery();
                                    //}
                                }
                            }
                        }

                        // ========================
                        // AFTER LOOP → GOODS_RECEIPT (header one record)
                        // ========================
                        decimal price7 = string.IsNullOrEmpty(txtprice.Text) ? 0 : Convert.ToDecimal(txtprice.Text);
                        string GRD_qry = "SELECT sum(SGST_RATE) as SGST_RATE, sum(CGST_RATE) as CGST_RATE, sum(IGST_RATE) as IGST_RATE, sum(TOTAL_AMT) as TOTAL_AMT FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = @GRNumber";
                        decimal totalSGST = 0, totalCGST = 0, totalIGST = 0, totalAMT = 0, taxamt = 0, netamt = 0;

                        using (SqlCommand cmd = new SqlCommand(GRD_qry, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    totalSGST = rdr["SGST_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr["SGST_RATE"]) : 0;
                                    totalCGST = rdr["CGST_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr["CGST_RATE"]) : 0;
                                    totalIGST = rdr["IGST_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr["IGST_RATE"]) : 0;
                                    totalAMT = rdr["TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr["TOTAL_AMT"]) : 0;
                                }
                            }
                        }

                        taxamt = totalSGST + totalCGST + totalIGST;
                        netamt = taxamt + totalAMT+ price7;

                        string cmpid = "", cmpname = "";
                        string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                        using (SqlCommand cmd4 = new SqlCommand(query4, conn, transaction))
                        {
                            cmd4.Parameters.AddWithValue("@PONo", ponumber);
                            using (SqlDataReader rdr4 = cmd4.ExecuteReader())
                            {
                                if (rdr4.Read())
                                {
                                    cmpid = Convert.ToString(rdr4["PO_COMPANYID"]);
                                    cmpname = Convert.ToString(rdr4["PO_COMPANYNAME"]);
                                }
                            }
                        }

                        string query2 = @"INSERT INTO GOODS_RECEIPT 
                (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,INV_DC_NO,INV_DC_DATE,COMPANY_ID,COMPANY_NAME,
                 VEHICLE_NO,DEPARTMENT,DIVISION,CGST_AMT,SGST_AMT,IGST_AMT,TOTAL_AMT,TAX_AMT,NET_AMT,
                 USERSTAMP,TIMESTAMP,TYPE,ATTR1,DC_INVOICE_PDF, DC_INVOICE_FILENAME)
                VALUES (@GENumber,@Timestamp,@GRNumber,@Timestamp,@PONumber,@InvDCNo,@InvDate,
                 @CmpId,@CmpName,@VehicleNumber,@Department,@Division,@CGST,@SGST,@IGST,@TotalAmt,
                 @TAX_AMT,@NET_AMT,@Userstamp,@Timestamp,@type,@ATTR1,@PDF_DATA, @PDF_FILENAME)";

                        using (SqlCommand cmd2 = new SqlCommand(query2, conn, transaction))
                        {
                            cmd2.Parameters.AddWithValue("@GENumber", nextGENumber);
                            cmd2.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                            cmd2.Parameters.AddWithValue("@PONumber", ponumber);
                            cmd2.Parameters.AddWithValue("@InvDCNo", txtdcinvoiceno.Text);
                            cmd2.Parameters.AddWithValue("@InvDate", txtinvdcdate.Text);
                            cmd2.Parameters.AddWithValue("@CmpId", cmpid);
                            cmd2.Parameters.AddWithValue("@CmpName", cmpname);
                            cmd2.Parameters.AddWithValue("@VehicleNumber", txtvechicleno.Text);
                            cmd2.Parameters.AddWithValue("@Department", "");
                            cmd2.Parameters.AddWithValue("@Division", "");
                            cmd2.Parameters.AddWithValue("@CGST", totalCGST);
                            cmd2.Parameters.AddWithValue("@SGST", totalSGST);
                            cmd2.Parameters.AddWithValue("@IGST", totalIGST);
                            cmd2.Parameters.AddWithValue("@TotalAmt", totalAMT);
                            cmd2.Parameters.AddWithValue("@TAX_AMT", taxamt);
                            cmd2.Parameters.AddWithValue("@NET_AMT", netamt);
                            cmd2.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                            cmd2.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                            cmd2.Parameters.AddWithValue("@type", "");
                            cmd2.Parameters.AddWithValue("@ATTR1", price7);
                            if (pdfBytes != null && pdfBytes.Length > 0)
                            {
                                cmd2.Parameters.AddWithValue("@PDF_DATA", pdfBytes);
                                cmd2.Parameters.AddWithValue("@PDF_FILENAME", fileName);
                            }
                            else
                            {
                                cmd2.Parameters.Add("@PDF_DATA", SqlDbType.VarBinary).Value = DBNull.Value;
                                cmd2.Parameters.AddWithValue("@PDF_FILENAME", DBNull.Value);
                            }
                            cmd2.ExecuteNonQuery();
                        }

                        // ========================
                        // QUALITY TRANSACTION sow
                        // ========================
                    //    if (cbqtychk.Checked)
                    //    {
                    //        foreach (var item in secondGridData)
                    //        {
                    //            string query3 = @"INSERT INTO QUALITY_TRANSACTION 
                    //(QC_NO, GE_NO, GR_NO, PO_NO, PART_NO, PART_NAME, ACTUAL_QTY, REJECTED_QTY, REMARKS, USERSTAMP, TIMESTAMP) 
                    //VALUES (@QCNumber, @GENumber, @GRNumber, @PONumber, @PartNumber, @PartName, @ActualQty, @RejectedQty, @Remarks, @Userstamp, @Timestamp)";

                    //            using (SqlCommand cmd3 = new SqlCommand(query3, conn, transaction))
                    //            {
                    //                cmd3.Parameters.AddWithValue("@QCNumber", nextQCNumber);
                    //                cmd3.Parameters.AddWithValue("@GENumber", nextGENumber);
                    //                cmd3.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                    //                cmd3.Parameters.AddWithValue("@PONumber", item.PONumber);
                    //                cmd3.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                    //                cmd3.Parameters.AddWithValue("@PartName", item.PartName);
                    //                // Use original actual qty for QC record (full received) - lookup from dict
                    //                string key = $"{item.PONumber}_{item.PartNumber}";
                    //                string originalActualForQC = originalActuals.ContainsKey(key) ? originalActuals[key] : item.ActualQuantity;
                    //                cmd3.Parameters.AddWithValue("@ActualQty", originalActualForQC);
                    //                cmd3.Parameters.AddWithValue("@RejectedQty", item.RejectedQuantity);
                    //                cmd3.Parameters.AddWithValue("@Remarks", item.Remarks);
                    //                cmd3.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                    //                cmd3.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                    //                cmd3.ExecuteNonQuery();
                    //            }
                    //        }
                    //    }

                        //sow 
                        // Final Commit
                        transaction.Commit();

                        // UI Clear & Success
                        ddlcomidname.Text = "";
                        txtponumber.Text = "";
                        if (ddlPartno_name.Items.Count > 0) ddlPartno_name.SelectedIndex = 0;
                        compname.Text = "";
                        txtvechicleno.Text = "";
                        txtdcinvoiceno.Text = "";
                        txtinvdcdate.Text = "";
                        cbqtychk.Checked = false;
                        ddlStore.SelectedIndex = 0;
                        Add.Visible = false;
                        clear.Visible = false;
                        ddlcomidname.Enabled = true;
                        cbqtychk.Visible = false;
                        ddlStore.Visible = false;
                        Save.Visible = false;
                        StoreSection.Visible = false;
                        qualitySection.Visible = false;

                        DetailGrid();
                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;
                        ClearGrids();
                    }
                    catch (Exception ex)
                    {
                        if (transaction != null) transaction.Rollback();
                        // handle/log exception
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
            TextBox txtBOX_QUANTITY = (TextBox)this.Master.FindControl("MainContent").FindControl("txtBOX_QUANTITY");
            Button btnSave = (Button)this.Master.FindControl("MainContent").FindControl("btnSave");

            // Populate modal fields
            txtGR_NO.Text = grNo;
            txtPART_NO.Text = partNo;
            txtACTUAL_QTY.Text = actualQty;

            // Fetch BOX_QUANTITY from database
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query = "SELECT attr1 FROM GOODS_RECEIPT_DETAILS WHERE gr_no = @GRNo AND part_no = @PartNo";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@GRNo", grNo);
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    try
                    {
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            decimal boxQty = Convert.ToDecimal(result);
                            txtBOX_QUANTITY.Text = boxQty.ToString();
                            btnSave.Visible = false; // Hide Save button if BOX_QUANTITY exists
                        }
                        else
                        {
                            txtBOX_QUANTITY.Text = string.Empty; // Clear if no BOX_QUANTITY
                            btnSave.Visible = true; // Show Save button
                        }
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showError", $"alert('Error fetching data: {ex.Message.Replace("'", "\\'")}');", true);
                        txtBOX_QUANTITY.Text = string.Empty;
                        btnSave.Visible = true;
                    }
                }
            }

            // Show modal
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "$('#boxModal').modal('show');", true);
        }



        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string[] args = Convert.ToString(e.CommandArgument).Split(',');
            string grno = args[0];
            string PART_NO = args[1];


            GRTemplate(grno.ToString().Trim() , PART_NO.ToString().Trim());

            //ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }
       

        public void Template(string grno)
        {
            try
            {
                this.DsReport = new DataSet();

                // Create a single DataTable
                DataTable InvoiceTable = new DataTable("MUL_INV_HMI");
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INVOICE_DATE", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("COMP_NAME", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("COMP_ID", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("COMP_ADDR", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PO_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("ECC_NO", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("RANGE_OFF", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("DIVISION_OFF", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TIN_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CST_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TNGST_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("bar_code_image1", typeof(byte[])));

                // Fetch general details for GR_NO
                string qry = $"SELECT COMPANY_NAME, INV_DC_NO, INV_DC_DATE FROM GOODS_RECEIPT WHERE GR_NO = '{grno}'";
                SqlDataReader rdr = executeQuery(qry);
                string companyName = "", invDcNo = "", invDcDate = "";

                if (rdr.Read())
                {
                    companyName = rdr["COMPANY_NAME"].ToString();
                    invDcNo = rdr["INV_DC_NO"].ToString();
                    invDcDate = Convert.ToDateTime(rdr["INV_DC_DATE"]).ToString("dd-MM-yyyy");
                }
                rdr.Close();

                // Fetch multiple part numbers for GR_NO
                string qry1 = $"SELECT GR_NO, GR_DATE, PART_NO, PART_NAME, ACTUAL_QTY, MC_NO, MILL_CODE, BATCH_NO, DC_NO, TIMESTAMP FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = '{grno}'";
                SqlDataReader rdr1 = executeQuery(qry1);

                while (rdr1.Read())
                {
                    DataRow dr = InvoiceTable.NewRow();

                    string b_code = rdr1["GR_NO"].ToString() + "_" + rdr1["PART_NO"].ToString();

                    dr["INV_NO_1"] = rdr1["GR_NO"].ToString();
                    dr["INV_NO_2"] = Convert.ToDateTime(rdr1["GR_DATE"]).ToString("dd-MM-yyyy");
                    dr["INV_NO_3"] = companyName;
                    dr["INV_NO_4"] = rdr1["PART_NO"].ToString();
                    dr["INVOICE_DATE"] = rdr1["PART_NAME"].ToString();
                    dr["COMP_NAME"] = rdr1["ACTUAL_QTY"].ToString();
                    dr["COMP_ID"] = rdr1["MC_NO"].ToString();
                    dr["COMP_ADDR"] = rdr1["MILL_CODE"].ToString();
                    dr["PO_NO"] = rdr1["BATCH_NO"].ToString();

                    dr["ECC_NO"] = invDcNo;
                    dr["RANGE_OFF"] = invDcDate;
                    dr["DIVISION_OFF"] = rdr1["DC_NO"].ToString();
                    dr["AMORTISATIONCOST10"] = Convert.ToDateTime(rdr1["TIMESTAMP"]).ToString("dd-MM-yyyy");

                    // Generate QR Code
                    OnBarcode.Barcode.QRCode qrcode_IRP = new OnBarcode.Barcode.QRCode();
                    qrcode_IRP.Data = b_code;
                    qrcode_IRP.ProcessTilde = false;
                    qrcode_IRP.FNC1 = FNC1.FNC1_NONE;
                    qrcode_IRP.ECL = QRCodeECL.L;
                    qrcode_IRP.DataMode = QRCodeDataMode.Auto;
                    qrcode_IRP.Version = QRCodeVersion.V1;

                    qrcode_IRP.UOM = UnitOfMeasure.PIXEL;
                    qrcode_IRP.X = 3;
                    qrcode_IRP.LeftMargin = 0;
                    qrcode_IRP.RightMargin = 0;
                    qrcode_IRP.TopMargin = 0;
                    qrcode_IRP.BottomMargin = 0;
                    qrcode_IRP.Resolution = 72;
                    qrcode_IRP.Rotate = Rotate.Rotate0;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        qrcode_IRP.ImageFormat = System.Drawing.Imaging.ImageFormat.Bmp;
                        qrcode_IRP.drawBarcode(ms);

                        byte[] barcodeInBytes = ms.ToArray();
                        dr["bar_code_image1"] = barcodeInBytes;
                    }
                    InvoiceTable.Rows.Add(dr);

                    string path = Server.MapPath("~/Account/GR.rdlc");

                    ReportViewer1.ProcessingMode = ProcessingMode.Local;
                    ReportViewer1.LocalReport.ReportPath = path;
                    ReportViewer1.LocalReport.DataSources.Clear();

                    // Bind only one dataset for all parts
                    ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("MUL_INV_HMI", InvoiceTable));

                    ReportViewer1.LocalReport.Refresh();
                }
                rdr1.Close();
            }
            catch (Exception ex)
            {
                LogErrors(ex);
            }
        }


        public void GRTemplate(string grno, string part_no)
        {
            try
            {
                this.DsReport = new DataSet();

                DataTable InvoiceTable = new DataTable("MUL_INV_HMI");
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("COMP_NAME", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PART_NAME", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("QTY", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INVOICE_DATE", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("bar_code_image1", typeof(byte[])));

                string qry1 = @"SELECT GR_NO, GR_DATE, PART_NO, PART_NAME, ACTUAL_QTY
                        FROM GOODS_RECEIPT_DETAILS 
                        WHERE GR_NO = @grno AND PART_NO = @partno";

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(qry1, con))
                {
                    cmd.Parameters.AddWithValue("@grno", grno);
                    cmd.Parameters.AddWithValue("@partno", part_no);
                    con.Open();
                    using (SqlDataReader rdr1 = cmd.ExecuteReader())
                    {
                        while (rdr1.Read())
                        {
                            AddLabelRow(InvoiceTable, rdr1);
                        }
                    }
                }

                List<byte[]> pdfList = new List<byte[]>();
                string rdlcPath = Server.MapPath("~/Account/GRLabel.rdlc");

                foreach (DataRow row in InvoiceTable.Rows)
                {
                    using (LocalReport rpt = new LocalReport())
                    {
                        rpt.ReportPath = rdlcPath;
                        rpt.DataSources.Clear();

                        DataTable tempTable = InvoiceTable.Clone();
                        tempTable.ImportRow(row);
                        rpt.DataSources.Add(new ReportDataSource("MUL_INV_HMI", tempTable));
                        pdfList.Add(rpt.Render("PDF"));
                    }
                }

                // Memory lo merge (file ledu)
                byte[] mergedPdf = MergePDFsToBytes(pdfList);

                string fileName = $"GRLabel_{grno}_{DateTime.Now:yyyyMMddHHmmssfff}.pdf";

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "inline; filename=" + fileName);
                Response.AddHeader("Content-Length", mergedPdf.Length.ToString());
                Response.BinaryWrite(mergedPdf);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                LogErrors(ex);
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    $"alert('❌ Error: {HttpUtility.JavaScriptStringEncode(ex.Message)}');", true);
            }
        }
        private byte[] MergePDFsToBytes(List<byte[]> pdfList)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document();
                PdfCopy copy = new PdfCopy(doc, ms);
                doc.Open();

                foreach (byte[] pdf in pdfList)
                {
                    PdfReader reader = new PdfReader(pdf);
                    for (int i = 1; i <= reader.NumberOfPages; i++)
                    {
                        copy.AddPage(copy.GetImportedPage(reader, i));
                    }
                    reader.Close();
                }

                doc.Close();
                return ms.ToArray();
            }
        }
        private void AddLabelRow(DataTable table, SqlDataReader rdr)
        {
            DataRow dr = table.NewRow();

            // Barcode content simplified (only GR_NO + PART_NO)
            string b_code = rdr["GR_NO"].ToString() + " " + rdr["PART_NO"].ToString();

            dr["INV_NO_1"] = rdr["PART_NO"].ToString();       // Part No
            dr["COMP_NAME"] = rdr["GR_NO"].ToString();        // GR No
            dr["PART_NAME"] = rdr["PART_NAME"].ToString();    // Part Name
            dr["QTY"] = rdr["ACTUAL_QTY"].ToString();         // Actual Qty
            dr["INVOICE_DATE"] = Convert.ToDateTime(rdr["GR_DATE"]).ToString("dd-MMM-yyyy");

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

            table.Rows.Add(dr);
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
                    qualitySection.Visible = false;
                    cbqtychk.Visible = false;
                    ddlStore.Visible = false;
                }
                else
                {
                    //// Show buttons if there are rows left
                    //btn_SaveTransport.Visible = true;
                    //btn_clear.Visible = true;

                    Save.Visible = true;
                    StoreSection.Visible = true;
                    qualitySection.Visible = true;
                    cbqtychk.Visible = true;
                    ddlStore.Visible = true;
                }
           
                Add.Visible = true;
                clear.Visible = true;
  
          
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Check if the row is a data row (not header or footer)
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the PO_TYPE value from the current row's data
                string poType = DataBinder.Eval(e.Row.DataItem, "PO_TYPE").ToString();
                e.Row.Cells[2].Text = Server.HtmlDecode(e.Row.Cells[2].Text);
                // Find the TextBox control in the current row
                TextBox txtPoRate = e.Row.FindControl("txtPoRate") as TextBox;

                // Check if the TextBox control is found and set ReadOnly based on PO_TYPE
                if (txtPoRate != null)
                {
                    if (poType == "CKD")
                    {
                        // Make the TextBox editable if PO_TYPE is "CKD"
                        txtPoRate.BorderStyle = BorderStyle.Groove;
                        txtPoRate.ReadOnly = false;
                    }
                    else
                    {
                        // Make the TextBox readonly if PO_TYPE is not "CKD"
                        txtPoRate.ReadOnly = true;
                    }
                }
            }
        }


        protected void Add_Confirm_Click(object sender, EventArgs e)
        {
            DataTable beforeDt = ViewState["GridData"] as DataTable;
            int rowsBefore = beforeDt != null ? beforeDt.Rows.Count : 0;

            Add_Click(sender, e);   // existing logic, unchanged

            DataTable afterDt = ViewState["GridData"] as DataTable;
            int rowsAfter = afterDt != null ? afterDt.Rows.Count : 0;

            // Success = no alert raised by Add_Click and at least one new row added
            if (!lbalert.Visible && rowsAfter > rowsBefore)
            {
                ViewState["LastAddCount"] = rowsAfter - rowsBefore;
                ScriptManager.RegisterStartupScript(this, GetType(), "confirmGR",
                    "window.addEventListener('load', function () { showConfirmGR(); });", true);
            }
        }

        protected void btnEditPopup_Click(object sender, EventArgs e)
        {
            DataTable dt = ViewState["GridData"] as DataTable ?? CreateDataTable();
            DataTable dt1 = ViewState["GridData1"] as DataTable ?? CreateDataTable1();
            int n = ViewState["LastAddCount"] != null ? (int)ViewState["LastAddCount"] : 0;

            // Undo only the rows added by the last Add click (nothing was saved to DB)
            for (int i = 0; i < n; i++)
            {
                if (dt.Rows.Count > 0) dt.Rows.RemoveAt(dt.Rows.Count - 1);
                if (dt1.Rows.Count > 0) dt1.Rows.RemoveAt(dt1.Rows.Count - 1);
            }
            ViewState["LastAddCount"] = 0;
            ViewState["GridData"] = dt;
            ViewState["GridData1"] = dt1;
            BindGrid(dt);
            BindGrid1(dt1);

            bool hasRows = dt.Rows.Count > 0;
            Save.Visible = hasRows;
            StoreSection.Visible = hasRows;
            qualitySection.Visible = hasRows;
            cbqtychk.Visible = hasRows;
            ddlStore.Visible = hasRows;
            ddlcomidname.Enabled = !hasRows;   // supplier unlocks only if nothing is added
            Add.Visible = true;
            clear.Visible = true;
        }


    }
}