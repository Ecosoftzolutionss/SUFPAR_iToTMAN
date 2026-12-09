using iText.Kernel.Pdf;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using OnBarcode.Barcode;
using Org.BouncyCastle.Asn1.Ocsp;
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
using System.Web.UI.WebControls.WebParts;
using System.Windows;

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
            Add.Visible = true;
            if (!IsPostBack)
            {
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
                //LoadPoNo();
                company();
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
            string permission = arr[105];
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
                using (System.Data.SqlClient.SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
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
SELECT
    DDT.ID,
    DDT.PONO AS PO_NO,
    DDT.DC_NO,
    DDT.DC_DATE,
    DC.COMPANY_ID,
CM.COMP_NAME,
    DDT.PART_NO,
    DDT.QTY,
    DC.DC_TYPE,
    DDT.INWARD_DCNO,
    DC.DC_PDF_NAME
FROM DC_DETAILS DDT
INNER JOIN DC DC
    ON DDT.DC_NO = DC.DC_NO
INNER JOIN CUSTOMER_MASTER CM ON  DC.COMPANY_ID = CM.COMP_ID 
WHERE DC.DC_TYPE = 'JOB-WORK'
ORDER BY DDT.DC_DATE DESC, DDT.DC_NO DESC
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
        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DownloadPDF")
                return;
            string dcNo = e.CommandArgument.ToString();
            byte[] pdfBytes = null;
            string pdfName = "DC.pdf";
            string sql = @"
        SELECT DC_PDF, DC_PDF_NAME
        FROM DC
        WHERE DC_NO = @DC_NO";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@DC_NO", dcNo);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        pdfBytes = dr["DC_PDF"] as byte[]; // ← safe (returns null if DBNull)
                        pdfName = dr["DC_PDF_NAME"] as string ?? "DC.pdf";
                    }
                }
            }
            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", $"attachment; filename=\"{pdfName}\"");
                Response.BinaryWrite(pdfBytes);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                // Prevent blank page / confusing behavior
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write($"No PDF document found for DC NO: {dcNo}");
                Response.End();
            }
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
            // JOB-WORK POs nundi distinct Company ID + Name load
            string query = @"
        SELECT DISTINCT 
            PO_COMPANYID, 
            PO_COMPANYNAME,
            (PO_COMPANYID + ' | ' + ISNULL(PO_COMPANYNAME, '')) AS DisplayText
        FROM PURCHASE_ORDER 
        WHERE PO_TYPE = 'JOB-WORK' 
          AND PO_COMPANYID IS NOT NULL 
          AND PO_STATUS = 'Open'
        ORDER BY PO_COMPANYID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "DisplayText";   // ID | Name
                    ddlcomidname.DataValueField = "PO_COMPANYID"; // Value = Company ID
                    ddlcomidname.DataBind();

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

            // Clear previous PO & Part dropdowns
            ddlpono.Items.Clear();
            ddlpono.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
            ddlPartno_name.Items.Clear();
            ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Part --", "0"));
            GridView1.DataSource = null;
            GridView1.DataBind();

            if (!string.IsNullOrEmpty(compId))
            {
                LoadCompanyName(compId);
                LoadPoNoByCompany(compId);   // ← new method
            }
            else
            {
                compname.Text = "";
            }
        }
        public void LoadPoNoByCompany(string companyId)
        {
            string query = @"
        SELECT DISTINCT PO_NO 
        FROM PURCHASE_ORDER 
        WHERE PO_TYPE = 'JOB-WORK' 
          AND PO_STATUS = 'Open' 
          AND PO_COMPANYID = @CompanyId
          AND PO_NO IS NOT NULL
        ORDER BY PO_NO";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@CompanyId", companyId);
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count > 0)
                    {
                        ddlpono.Visible = true;
                        ddlpono.DataSource = dt;
                        ddlpono.DataTextField = "PO_NO";
                        ddlpono.DataValueField = "PO_NO";
                        ddlpono.DataBind();
                        ddlpono.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                        lbalert.Visible = false;
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "No JOB-WORK POs Found for this Company";
                        ddlpono.Items.Clear();
                        ddlpono.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO No", ""));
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
        public void LoadPoNo()
        {
            string query = "SELECT DISTINCT PO_NO FROM [PURCHASE_ORDERDETAILS] WHERE PO_TYPE = 'JOB-WORK' AND PO_STATUS = 'Open' AND PO_NO IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    if (dt.Rows.Count > 0)
                    {
                        ddlpono.Visible = true;
                        ddlpono.DataSource = dt;
                        ddlpono.DataTextField = "PO_NO";
                        ddlpono.DataValueField = "PO_NO";
                        ddlpono.DataBind();
                        ddlpono.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                        lbalert.Visible = false; // Hide alert if shown previously
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "No JOB-WORK POs Found";
                        ddlpono.Items.Clear();
                        ddlpono.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO No", ""));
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
        protected void ddlpono_SelectedIndexChanged(object sender, EventArgs e)
        {
            string poNo = ddlpono.SelectedValue;
            LoadPartNumbers(poNo);
        }
        public void LoadPartNumbers(string poNo)
        {
            string query = "SELECT DISTINCT (PO_PART_NO + ' | ' + PO_PART_NAME) as Part_No_Name FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @poNo AND PO_STATUS = 'Open'";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@poNo", poNo);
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
                            ddlPartno_name.DataValueField = "Part_No_Name"; // Hidden Value
                            ddlPartno_name.DataBind();
                            ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Part --", "0"));
                            string _userId = Session["id"]?.ToString();
                            if (!string.IsNullOrEmpty(_userId))
                            {
                                string[] privileges = GetPrivileges(_userId);
                                if (privileges.Length > 105 && privileges[105] == "2")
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
                            ddlPartno_name.Items.Clear(); // Safely clear the dropdown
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
            ddlpono.Items.Clear();
            if (ddlPartno_name.Items.Count > 0)
                ddlPartno_name.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")
            // Disable the Add button after clearing
            string _userId = Session["id"]?.ToString();
            if (!string.IsNullOrEmpty(_userId))
            {
                string[] privileges = GetPrivileges(_userId);
                if (privileges.Length > 105 && privileges[105] == "2")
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
                else if (ddlcomidname.SelectedIndex == 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Choose Supplier Name";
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
                Dictionary<(string partId, string poNo), decimal> dtCumulativeQty = new Dictionary<(string, string), decimal>();
                // Populating the dictionary
                foreach (DataRow row in dt.Rows)
                {
                    string partId = row["PO_PART_NO"].ToString();
                    string poNo = row["PO_NO"].ToString();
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
                    string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE INV_DC_NO = @invdcno";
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
                            string poNo = rowS.Cells[0].Text.Trim(); // PO_NO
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
                            // Use PO_NO from grid
                            string dcNo = poNo; // Reuse as poNo for compatibility
                            // Validate total actual quantity
                            bool isDuplicatePart = dt.AsEnumerable().Any(row => row["PO_PART_NO"].ToString() == partId && row["PO_NO"].ToString() == poNo);
                            if (isDuplicatePart)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Part No: {partId} with PO No: {poNo} already added.";
                                goto UpdateUI;
                            }
                            var lookupKey = (partId, poNo);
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
                                dt.Rows.Add(dr);
                                // Update cumulative quantity
                                var key = (partId, poNo);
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
                else if (ddlcomidname.SelectedIndex == 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Choose Supplier Name";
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
                Dictionary<(string partId, string poNo), decimal> dtCumulativeQty = new Dictionary<(string, string), decimal>();
                // Populating the dictionary
                foreach (DataRow row in dt.Rows)
                {
                    string partId = row["PO_PART_NO"].ToString();
                    string poNo = row["PO_NO"].ToString();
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
                    string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE INV_DC_NO = @invdcno";
                    using (SqlCommand cmd4 = new SqlCommand(query5, con))
                    {
       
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
                            string poNo = rowS.Cells[0].Text.Trim(); // PO_NO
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
                            // Use PO_NO from grid
                            string dcNo = poNo; // Reuse as poNo for compatibility
                            // Validate total actual quantity
                            bool isDuplicatePart = dt.AsEnumerable().Any(row => row["PO_PART_NO"].ToString() == partId && row["PO_NO"].ToString() == poNo);
                            if (isDuplicatePart)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Part No: {partId} with PO No: {poNo} already added.";
                                goto UpdateUI;
                            }
                            var lookupKey = (partId, poNo);
                            decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                            decimal totalActualQty = existingQtyInDt + actQty;
                            if (invDcQty < actQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Actual Qty Not Greater Than Inv Qty";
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
                                dt.Rows.Add(dr);
                                // Update cumulative quantity
                                var key = (partId, poNo);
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
                    if ((string.IsNullOrWhiteSpace(txtindcqty.Text))) // CHECK INV/DC QTY IS EMPTY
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
            dt1.Columns.Add("SNo", typeof(int)); // Serial Number
            dt1.Columns.Add("PO_NO", typeof(string));
            dt1.Columns.Add("PO_PART_NO", typeof(string)); // Part No
            dt1.Columns.Add("PO_PART_NAME", typeof(string)); // Part Name
            dt1.Columns.Add("ACTUAL_QTY", typeof(string)); // Actual Quantity
            dt1.Columns.Add("REJECTED_QTY", typeof(string)); // Rejected Quantity
            dt1.Columns.Add("REMARKS", typeof(string)); // Remarks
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
            ddlStore.DataValueField = "ID"; // Store the ID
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
            public string Rate { get; set; }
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
                    Rate = ((TextBox)row.FindControl("txtrate")).Text,
                    SGST = ((TextBox)row.FindControl("txtsgst")).Text,
                    CGST = ((TextBox)row.FindControl("txtcgst")).Text,
                    IGST = ((TextBox)row.FindControl("txtigst")).Text,
                    TotalAmount = ((TextBox)row.FindControl("txttotalamt")).Text
                };
                firstGridDataList.Add(data);
            }
            return firstGridDataList;
        }
        private string GetCurrentFinancialYear()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            int endYear = startYear + 1;
            return (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
        }
        //protected void Save_Click(object sender, EventArgs e)
        //{
        //    // Basic validation
        //    if (ddlStore.SelectedIndex == 0)
        //    {
        //        ShowAlert("Please Choose Rack No");
        //        return;
        //    }

        //    if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
        //    {
        //        ShowAlert("Please Enter DC/Invoice No", txtdcinvoiceno);
        //        return;
        //    }
        //    if (string.IsNullOrWhiteSpace(txtinvdcdate.Text) || !DateTime.TryParse(txtinvdcdate.Text, out _))
        //    {
        //        ShowAlert("Please Enter valid DC/Invoice Date", txtinvdcdate);
        //        return;
        //    }
        //    DataTable dt = ViewState["GridData"] as DataTable;
        //    if (dt == null || dt.Rows.Count == 0)
        //    {
        //        ShowAlert("No items added to save.");
        //        return;
        //    }
        //    byte[] pdfBytes = null;
        //    string pdfName = null;
        //    // ✅ Accept PDF
        //    if (fuDCPdf.HasFile)
        //    {
        //        string ext = Path.GetExtension(fuDCPdf.FileName).ToLower();
        //        if (ext != ".pdf")
        //        {
        //            lbalert.Text = "Only PDF allowed";
        //            lbalert.ForeColor = Color.Red;
        //            return;
        //        }
        //        pdfName = fuDCPdf.FileName;
        //        using (BinaryReader br = new BinaryReader(fuDCPdf.PostedFile.InputStream))
        //        {
        //            pdfBytes = br.ReadBytes(fuDCPdf.PostedFile.ContentLength);
        //        }
        //    }
        //    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        conn.Open();
        //        using (SqlTransaction transaction = conn.BeginTransaction())
        //        {
        //            try
        //            {
        //                // Generate numbers
        //                string grNo = GenerateNextGRNumber7(conn, transaction);
        //                string geNo = GenerateNextGENumber(conn, transaction);
        //                string financialYear = GetCurrentFinancialYear(); // e.g., "2526"
        //                string dcNo = GenerateNextDCNumber(conn, transaction, financialYear);
        //                // Parse store & rack
        //                string[] storeRack = ddlStore.SelectedItem?.Text.Split(new[] { '-' }, 2) ?? new string[0];
        //                string storeName = storeRack.Length > 0 ? storeRack[0].Trim() : "";
        //                string rackNo = storeRack.Length > 1 ? storeRack[1].Trim() : "";
        //                decimal grandTaxable = 0m;
        //                decimal grandNet = 0m;
        //                DateTime dcDate = DateTime.Parse(txtinvdcdate.Text.Trim());
        //                // Collect affected POs
        //                HashSet<string> affectedPOs = new HashSet<string>();
        //                foreach (DataRow row in dt.Rows)
        //                {
        //                    string poNo = row["PO_NO"]?.ToString().Trim() ?? "";
        //                    string partNo = row["PO_PART_NO"]?.ToString().Trim() ?? "";
        //                    string partName = row["PO_PART_NAME"]?.ToString().Trim() ?? "";
        //                    decimal invDcQty = Convert.ToDecimal(row["INV_DC_QTY"]);
        //                    decimal actualQty = Convert.ToDecimal(row["ACTUAL_QTY"]);
        //                    decimal rate = Convert.ToDecimal(row["RATE"]);
        //                    decimal sgstPer = Convert.ToDecimal(row["PO_SGST_PER"]);
        //                    decimal cgstPer = Convert.ToDecimal(row["PO_CGST_PER"]);
        //                    decimal igstPer = Convert.ToDecimal(row["PO_IGST_PER"]);
        //                    // Calculations
        //                    decimal taxableAmt = Math.Round(actualQty * rate, 2);
        //                    decimal sgstAmt = Math.Round(taxableAmt * sgstPer / 100, 2);
        //                    decimal cgstAmt = Math.Round(taxableAmt * cgstPer / 100, 2);
        //                    decimal igstAmt = Math.Round(taxableAmt * igstPer / 100, 2);
        //                    decimal netAmt = taxableAmt + sgstAmt + cgstAmt + igstAmt;
        //                    grandTaxable += taxableAmt;
        //                    grandNet += netAmt;
        //                    // 1. Insert GOODS_RECEIPT_DETAILS
        //                    string insertGrDetails = @"
        //                INSERT INTO GOODS_RECEIPT_DETAILS
        //                (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, PART_NO, PART_NAME, INV_DCQTY, ACTUAL_QTY,
        //                 RATE, MC_NO, MILL_CODE, SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE,
        //                 TOTAL_AMT, USERSTAMP, TIMESTAMP, COMP_NAME, Duty, STATUS, ATTR6, ATTR7)
        //                VALUES
        //                (@GE_NO, @Date, @GR_NO, @Date, @PO_NO, @PART_NO, @PART_NAME, @INV_DCQTY, @ACTUAL_QTY,
        //                 @RATE, '0', '0', @SGST_PER, @CGST_PER, @IGST_PER, @SGST_AMT, @CGST_AMT, @IGST_AMT,
        //                 @TOTAL_AMT, @USERSTAMP, @TIMESTAMP, @COMP_NAME, @Duty, 'OPEN', @Store, @Rack)";
        //                    using (SqlCommand cmdGrDet = new SqlCommand(insertGrDetails, conn, transaction))
        //                    {
        //                        cmdGrDet.Parameters.AddWithValue("@GE_NO", geNo);
        //                        cmdGrDet.Parameters.AddWithValue("@GR_NO", grNo);
        //                        cmdGrDet.Parameters.AddWithValue("@Date", DateTime.Now);
        //                        cmdGrDet.Parameters.AddWithValue("@PO_NO", poNo);
        //                        cmdGrDet.Parameters.AddWithValue("@PART_NO", partNo);
        //                        cmdGrDet.Parameters.AddWithValue("@PART_NAME", partName);
        //                        cmdGrDet.Parameters.AddWithValue("@INV_DCQTY", invDcQty);
        //                        cmdGrDet.Parameters.AddWithValue("@ACTUAL_QTY", actualQty);
        //                        cmdGrDet.Parameters.AddWithValue("@RATE", rate);
        //                        cmdGrDet.Parameters.AddWithValue("@SGST_PER", sgstPer);
        //                        cmdGrDet.Parameters.AddWithValue("@CGST_PER", cgstPer);
        //                        cmdGrDet.Parameters.AddWithValue("@IGST_PER", igstPer);
        //                        cmdGrDet.Parameters.AddWithValue("@SGST_AMT", sgstAmt);
        //                        cmdGrDet.Parameters.AddWithValue("@CGST_AMT", cgstAmt);
        //                        cmdGrDet.Parameters.AddWithValue("@IGST_AMT", igstAmt);
        //                        cmdGrDet.Parameters.AddWithValue("@TOTAL_AMT", netAmt);
        //                        cmdGrDet.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
        //                        cmdGrDet.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
        //                        cmdGrDet.Parameters.AddWithValue("@COMP_NAME", compname.Text.Trim());
        //                        cmdGrDet.Parameters.AddWithValue("@Duty", string.IsNullOrWhiteSpace(txtexcise.Text) ? 0m : Convert.ToDecimal(txtexcise.Text));
        //                        cmdGrDet.Parameters.AddWithValue("@Store", storeName);
        //                        cmdGrDet.Parameters.AddWithValue("@Rack", rackNo);
        //                        cmdGrDet.ExecuteNonQuery();
        //                    }
        //                    // 2. Insert STORE_TRANSACTION
        //                    string insertStoreTran = @"
        //                INSERT INTO STORE_TRANSACTION
        //                (GR_NO, STORE_NAME, RACK_NO, PART_NO, PART_NAME, QTY, QTYKGS, TIMESTAMP, USERSTAMP, STATUS)
        //                VALUES (@GR_NO, @STORE, @RACK, @PART_NO, @PART_NAME, @QTY, @QTYKGS, @TIMESTAMP, @USERSTAMP, 'OPEN')";
        //                    using (SqlCommand cmdStore = new SqlCommand(insertStoreTran, conn, transaction))
        //                    {
        //                        cmdStore.Parameters.AddWithValue("@GR_NO", grNo);
        //                        cmdStore.Parameters.AddWithValue("@STORE", storeName);
        //                        cmdStore.Parameters.AddWithValue("@RACK", rackNo);
        //                        cmdStore.Parameters.AddWithValue("@PART_NO", partNo);
        //                        cmdStore.Parameters.AddWithValue("@PART_NAME", partName);
        //                        cmdStore.Parameters.AddWithValue("@QTY", actualQty);
        //                        cmdStore.Parameters.AddWithValue("@QTYKGS", actualQty);
        //                        cmdStore.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
        //                        cmdStore.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
        //                        cmdStore.ExecuteNonQuery();
        //                    }
        //                    // 3. Update / Insert STOCK
        //                    UpdateOrInsertStock(conn, transaction, partNo, actualQty);
        //                    // 4. Update / Insert STOCK_LEDGER
        //                    UpdateOrInsertStockLedger(conn, transaction, partNo, actualQty);
        //                    // 5. Insert DC_DETAILS
        //                    string insertDcDetails = @"
        //                INSERT INTO DC_DETAILS
        //                (DC_NO, DC_DATE, CHALLAN_DATE, PONO, PART_NO, PART_NAME, QTY, DELIVERED_QTY, BAL_QTY,
        //                 RATE, ASS_VALUE, SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE,
        //                 TOTAL_AMT, NET_AMT, STATUS, USERSTAMP, TIMESTAMP, GR_NO,INWARD_DCNO,INWARD_DC_TIMESTAMP)
        //                VALUES
        //                (@DC_NO, @DC_DATE, @CHALLAN_DATE, @PO_NO, @PART_NO, @PART_NAME, @QTY, @DELIVERED_QTY, @QTY,
        //                 @RATE, @ASS_VALUE, @SGST_PER, @CGST_PER, @IGST_PER, @SGST_AMT, @CGST_AMT, @IGST_AMT,
        //                 @TAXABLE, @NET_AMT, 'INWARD DC', @USERSTAMP, @TIMESTAMP, @GR_NO,@INWARD_DCNO,@DC_DATE)";
        //                    using (SqlCommand cmdDcDet = new SqlCommand(insertDcDetails, conn, transaction))
        //                    {
        //                        cmdDcDet.Parameters.AddWithValue("@DC_NO", dcNo);
        //                        cmdDcDet.Parameters.AddWithValue("@DC_DATE", DateTime.Now);
        //                        cmdDcDet.Parameters.AddWithValue("@CHALLAN_DATE", dcDate);
        //                        cmdDcDet.Parameters.AddWithValue("@PO_NO", poNo);
        //                        cmdDcDet.Parameters.AddWithValue("@PART_NO", partNo);
        //                        cmdDcDet.Parameters.AddWithValue("@PART_NAME", partName);
        //                        cmdDcDet.Parameters.AddWithValue("@QTY", actualQty);
        //                        cmdDcDet.Parameters.AddWithValue("@DELIVERED_QTY", actualQty);
        //                        cmdDcDet.Parameters.AddWithValue("@RATE", rate);
        //                        cmdDcDet.Parameters.AddWithValue("@ASS_VALUE", taxableAmt);
        //                        cmdDcDet.Parameters.AddWithValue("@SGST_PER", sgstPer);
        //                        cmdDcDet.Parameters.AddWithValue("@CGST_PER", cgstPer);
        //                        cmdDcDet.Parameters.AddWithValue("@IGST_PER", igstPer);
        //                        cmdDcDet.Parameters.AddWithValue("@SGST_AMT", sgstAmt);
        //                        cmdDcDet.Parameters.AddWithValue("@CGST_AMT", cgstAmt);
        //                        cmdDcDet.Parameters.AddWithValue("@IGST_AMT", igstAmt);
        //                        cmdDcDet.Parameters.AddWithValue("@TAXABLE", taxableAmt);
        //                        cmdDcDet.Parameters.AddWithValue("@NET_AMT", netAmt);
        //                        cmdDcDet.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
        //                        cmdDcDet.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
        //                        cmdDcDet.Parameters.AddWithValue("@GR_NO", grNo);
        //                        cmdDcDet.Parameters.AddWithValue("@INWARD_DCNO", txtdcinvoiceno.Text?.Trim() ?? string.Empty);
        //                        cmdDcDet.ExecuteNonQuery();
        //                    }
        //                    // 6. Update PO Balance
        //                    UpdatePOBalance(conn, transaction, poNo, partNo, actualQty, dcNo);
        //                    // Collect affected PO
        //                    affectedPOs.Add(poNo);
        //                }
        //                // After processing all items, update PO statuses for affected POs
        //                foreach (string poNumber in affectedPOs)
        //                {
        //                    // Update details where balance is 0 to 'CANCEL'
        //                    string updateDetailsStatusQuery = @"UPDATE PURCHASE_ORDERDETAILS SET PO_STATUS = 'CANCEL'
        //                                                        WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,2)) = 0";
        //                    using (SqlCommand updateDetailsCmd = new SqlCommand(updateDetailsStatusQuery, conn, transaction))
        //                    {
        //                        updateDetailsCmd.Parameters.AddWithValue("@PONumber", poNumber);
        //                        updateDetailsCmd.ExecuteNonQuery();
        //                    }

        //                    // Check if any non-zero balances remain
        //                    string checkBalanceQuery = "SELECT COUNT(*) FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,2)) > 0";
        //                    using (SqlCommand checkCmd = new SqlCommand(checkBalanceQuery, conn, transaction))
        //                    {
        //                        checkCmd.Parameters.AddWithValue("@PONumber", poNumber);
        //                        int nonZeroCount = (int)checkCmd.ExecuteScalar();
        //                        if (nonZeroCount == 0)
        //                        {
        //                            // Update header if all details are zero
        //                            string updatePOStatusQuery = "UPDATE PURCHASE_ORDER SET PO_STATUS = 'CANCEL' WHERE PO_NO = @PONumber";
        //                            using (SqlCommand updateCmd = new SqlCommand(updatePOStatusQuery, conn, transaction))
        //                            {
        //                                updateCmd.Parameters.AddWithValue("@PONumber", poNumber);
        //                                updateCmd.ExecuteNonQuery();
        //                            }
        //                        }
        //                    }
        //                }
        //                // 7. Insert DC Header
        //                InsertDCHeader(conn, transaction, dcNo, dcDate, grandTaxable, grandNet, pdfBytes, pdfName);
        //                // 8. Insert GOODS_RECEIPT (header)
        //                InsertGoodsReceiptHeader(conn, transaction, geNo, grNo, dcNo, grandTaxable, grandNet /* add other totals if needed */);
        //                transaction.Commit();
        //                ShowAlert($"Saved Successfully!<br/>GR No: <b>{grNo}</b> | DC No: <b>{dcNo}</b>", success: true);
        //                Response.Redirect("DC_GR.aspx");
        //            }
        //            catch (Exception ex)
        //            {
        //                transaction.Rollback();
        //                ShowAlert("Error: " + ex.Message);
        //            }
        //        }
        //    }
        //}

        protected void Save_Click(object sender, EventArgs e)
        {
            // ---- Double-submit guard: same session lo already save in-progress unte block ----
            if (Session["SaveInProgress_DC_GR"] != null && (bool)Session["SaveInProgress_DC_GR"])
            {
                ShowAlert("Save already in progress, please wait...");
                return;
            }
            Session["SaveInProgress_DC_GR"] = true;

            try
            {
                // Basic validation
                if (ddlStore.SelectedIndex == 0)
                {
                    ShowAlert("Please Choose Rack No");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
                {
                    ShowAlert("Please Enter DC/Invoice No", txtdcinvoiceno);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtinvdcdate.Text) || !DateTime.TryParse(txtinvdcdate.Text, out _))
                {
                    ShowAlert("Please Enter valid DC/Invoice Date", txtinvdcdate);
                    return;
                }
                DataTable dt = ViewState["GridData"] as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    ShowAlert("No items added to save.");
                    return;
                }
                byte[] pdfBytes = null;
                string pdfName = null;
                // Accept PDF
                if (fuDCPdf.HasFile)
                {
                    string ext = Path.GetExtension(fuDCPdf.FileName).ToLower();
                    if (ext != ".pdf")
                    {
                        lbalert.Text = "Only PDF allowed";
                        lbalert.ForeColor = Color.Red;
                        return;
                    }
                    pdfName = fuDCPdf.FileName;
                    using (BinaryReader br = new BinaryReader(fuDCPdf.PostedFile.InputStream))
                    {
                        pdfBytes = br.ReadBytes(fuDCPdf.PostedFile.ContentLength);
                    }
                }
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Generate numbers (locked queries inside - see updated methods below)
                            string grNo = GenerateNextGRNumber7(conn, transaction);
                            string geNo = GenerateNextGENumber(conn, transaction);
                            string financialYear = GetCurrentFinancialYear();
                            string dcNo = GenerateNextDCNumber(conn, transaction, financialYear);

                            // ---- Invoice number duplicate check, locked so 2 parallel txns can't both pass ----
                            string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WITH (UPDLOCK, HOLDLOCK) WHERE INV_DC_NO = @invdcno";
                            using (SqlCommand cmdChk = new SqlCommand(query5, conn, transaction))
                            {
                                cmdChk.Parameters.AddWithValue("@invdcno", txtdcinvoiceno.Text.Trim());
                                int existingCount = (int)cmdChk.ExecuteScalar();
                                if (existingCount > 0)
                                {
                                    transaction.Rollback();
                                    ShowAlert("Invoice number already exists for this customer.");
                                    return;
                                }
                            }

                            // Parse store & rack
                            string[] storeRack = ddlStore.SelectedItem?.Text.Split(new[] { '-' }, 2) ?? new string[0];
                            string storeName = storeRack.Length > 0 ? storeRack[0].Trim() : "";
                            string rackNo = storeRack.Length > 1 ? storeRack[1].Trim() : "";
                            decimal grandTaxable = 0m;
                            decimal grandNet = 0m;
                            DateTime dcDate = DateTime.Parse(txtinvdcdate.Text.Trim());

                            // ---- Process EVERY row in dt (grid) exactly once ----
                            HashSet<string> affectedPOs = new HashSet<string>();
                            HashSet<string> processedPartsInThisSave = new HashSet<string>(); // safety: no same part twice in same save
                            foreach (DataRow row in dt.Rows)
                            {
                                string poNo = row["PO_NO"]?.ToString().Trim() ?? "";
                                string partNo = row["PO_PART_NO"]?.ToString().Trim() ?? "";
                                string partName = row["PO_PART_NAME"]?.ToString().Trim() ?? "";

                                string dedupKey = poNo + "|" + partNo;
                                if (processedPartsInThisSave.Contains(dedupKey))
                                {
                                    // already processed this PO+Part in this very save call -> skip, avoid double insert
                                    continue;
                                }
                                processedPartsInThisSave.Add(dedupKey);

                                decimal invDcQty = Convert.ToDecimal(row["INV_DC_QTY"]);
                                decimal actualQty = Convert.ToDecimal(row["ACTUAL_QTY"]);
                                decimal rate = Convert.ToDecimal(row["RATE"]);
                                decimal sgstPer = Convert.ToDecimal(row["PO_SGST_PER"]);
                                decimal cgstPer = Convert.ToDecimal(row["PO_CGST_PER"]);
                                decimal igstPer = Convert.ToDecimal(row["PO_IGST_PER"]);

                                decimal taxableAmt = Math.Round(actualQty * rate, 2);
                                decimal sgstAmt = Math.Round(taxableAmt * sgstPer / 100, 2);
                                decimal cgstAmt = Math.Round(taxableAmt * cgstPer / 100, 2);
                                decimal igstAmt = Math.Round(taxableAmt * igstPer / 100, 2);
                                decimal netAmt = taxableAmt + sgstAmt + cgstAmt + igstAmt;
                                grandTaxable += taxableAmt;
                                grandNet += netAmt;

                                // 1. Insert GOODS_RECEIPT_DETAILS
                                string insertGrDetails = @"
                    INSERT INTO GOODS_RECEIPT_DETAILS
                    (GE_NO, GE_DATE, GR_NO, GR_DATE, PO_NO, PART_NO, PART_NAME, INV_DCQTY, ACTUAL_QTY,
                     RATE, MC_NO, MILL_CODE, SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE,
                     TOTAL_AMT, USERSTAMP, TIMESTAMP, COMP_NAME, Duty, STATUS, ATTR6, ATTR7)
                    VALUES
                    (@GE_NO, @Date, @GR_NO, @Date, @PO_NO, @PART_NO, @PART_NAME, @INV_DCQTY, @ACTUAL_QTY,
                     @RATE, '0', '0', @SGST_PER, @CGST_PER, @IGST_PER, @SGST_AMT, @CGST_AMT, @IGST_AMT,
                     @TOTAL_AMT, @USERSTAMP, @TIMESTAMP, @COMP_NAME, @Duty, 'OPEN', @Store, @Rack)";
                                using (SqlCommand cmdGrDet = new SqlCommand(insertGrDetails, conn, transaction))
                                {
                                    cmdGrDet.Parameters.AddWithValue("@GE_NO", geNo);
                                    cmdGrDet.Parameters.AddWithValue("@GR_NO", grNo);
                                    cmdGrDet.Parameters.AddWithValue("@Date", DateTime.Now);
                                    cmdGrDet.Parameters.AddWithValue("@PO_NO", poNo);
                                    cmdGrDet.Parameters.AddWithValue("@PART_NO", partNo);
                                    cmdGrDet.Parameters.AddWithValue("@PART_NAME", partName);
                                    cmdGrDet.Parameters.AddWithValue("@INV_DCQTY", invDcQty);
                                    cmdGrDet.Parameters.AddWithValue("@ACTUAL_QTY", actualQty);
                                    cmdGrDet.Parameters.AddWithValue("@RATE", rate);
                                    cmdGrDet.Parameters.AddWithValue("@SGST_PER", sgstPer);
                                    cmdGrDet.Parameters.AddWithValue("@CGST_PER", cgstPer);
                                    cmdGrDet.Parameters.AddWithValue("@IGST_PER", igstPer);
                                    cmdGrDet.Parameters.AddWithValue("@SGST_AMT", sgstAmt);
                                    cmdGrDet.Parameters.AddWithValue("@CGST_AMT", cgstAmt);
                                    cmdGrDet.Parameters.AddWithValue("@IGST_AMT", igstAmt);
                                    cmdGrDet.Parameters.AddWithValue("@TOTAL_AMT", netAmt);
                                    cmdGrDet.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                    cmdGrDet.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                                    cmdGrDet.Parameters.AddWithValue("@COMP_NAME", compname.Text.Trim());
                                    cmdGrDet.Parameters.AddWithValue("@Duty", string.IsNullOrWhiteSpace(txtexcise.Text) ? 0m : Convert.ToDecimal(txtexcise.Text));
                                    cmdGrDet.Parameters.AddWithValue("@Store", storeName);
                                    cmdGrDet.Parameters.AddWithValue("@Rack", rackNo);
                                    cmdGrDet.ExecuteNonQuery();
                                }

                                // 2. Insert STORE_TRANSACTION
                                string insertStoreTran = @"
                    INSERT INTO STORE_TRANSACTION
                    (GR_NO, STORE_NAME, RACK_NO, PART_NO, PART_NAME, QTY, QTYKGS, TIMESTAMP, USERSTAMP, STATUS)
                    VALUES (@GR_NO, @STORE, @RACK, @PART_NO, @PART_NAME, @QTY, @QTYKGS, @TIMESTAMP, @USERSTAMP, 'OPEN')";
                                using (SqlCommand cmdStore = new SqlCommand(insertStoreTran, conn, transaction))
                                {
                                    cmdStore.Parameters.AddWithValue("@GR_NO", grNo);
                                    cmdStore.Parameters.AddWithValue("@STORE", storeName);
                                    cmdStore.Parameters.AddWithValue("@RACK", rackNo);
                                    cmdStore.Parameters.AddWithValue("@PART_NO", partNo);
                                    cmdStore.Parameters.AddWithValue("@PART_NAME", partName);
                                    cmdStore.Parameters.AddWithValue("@QTY", actualQty);
                                    cmdStore.Parameters.AddWithValue("@QTYKGS", actualQty);
                                    cmdStore.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                                    cmdStore.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                    cmdStore.ExecuteNonQuery();
                                }

                                // 3. Update / Insert STOCK
                                UpdateOrInsertStock(conn, transaction, partNo, actualQty);
                                // 4. Update / Insert STOCK_LEDGER
                                UpdateOrInsertStockLedger(conn, transaction, partNo, actualQty);

                                // 5. Insert DC_DETAILS
                                string insertDcDetails = @"
                    INSERT INTO DC_DETAILS
                    (DC_NO, DC_DATE, CHALLAN_DATE, PONO, PART_NO, PART_NAME, QTY, DELIVERED_QTY, BAL_QTY,
                     RATE, ASS_VALUE, SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE,
                     TOTAL_AMT, NET_AMT, STATUS, USERSTAMP, TIMESTAMP, GR_NO,INWARD_DCNO,INWARD_DC_TIMESTAMP)
                    VALUES
                    (@DC_NO, @DC_DATE, @CHALLAN_DATE, @PO_NO, @PART_NO, @PART_NAME, @QTY, @DELIVERED_QTY, @QTY,
                     @RATE, @ASS_VALUE, @SGST_PER, @CGST_PER, @IGST_PER, @SGST_AMT, @CGST_AMT, @IGST_AMT,
                     @TAXABLE, @NET_AMT, 'INWARD DC', @USERSTAMP, @TIMESTAMP, @GR_NO,@INWARD_DCNO,@DC_DATE)";
                                using (SqlCommand cmdDcDet = new SqlCommand(insertDcDetails, conn, transaction))
                                {
                                    cmdDcDet.Parameters.AddWithValue("@DC_NO", dcNo);
                                    cmdDcDet.Parameters.AddWithValue("@DC_DATE", DateTime.Now);
                                    cmdDcDet.Parameters.AddWithValue("@CHALLAN_DATE", dcDate);
                                    cmdDcDet.Parameters.AddWithValue("@PO_NO", poNo);
                                    cmdDcDet.Parameters.AddWithValue("@PART_NO", partNo);
                                    cmdDcDet.Parameters.AddWithValue("@PART_NAME", partName);
                                    cmdDcDet.Parameters.AddWithValue("@QTY", actualQty);
                                    cmdDcDet.Parameters.AddWithValue("@DELIVERED_QTY", actualQty);
                                    cmdDcDet.Parameters.AddWithValue("@RATE", rate);
                                    cmdDcDet.Parameters.AddWithValue("@ASS_VALUE", taxableAmt);
                                    cmdDcDet.Parameters.AddWithValue("@SGST_PER", sgstPer);
                                    cmdDcDet.Parameters.AddWithValue("@CGST_PER", cgstPer);
                                    cmdDcDet.Parameters.AddWithValue("@IGST_PER", igstPer);
                                    cmdDcDet.Parameters.AddWithValue("@SGST_AMT", sgstAmt);
                                    cmdDcDet.Parameters.AddWithValue("@CGST_AMT", cgstAmt);
                                    cmdDcDet.Parameters.AddWithValue("@IGST_AMT", igstAmt);
                                    cmdDcDet.Parameters.AddWithValue("@TAXABLE", taxableAmt);
                                    cmdDcDet.Parameters.AddWithValue("@NET_AMT", netAmt);
                                    cmdDcDet.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                    cmdDcDet.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                                    cmdDcDet.Parameters.AddWithValue("@GR_NO", grNo);
                                    cmdDcDet.Parameters.AddWithValue("@INWARD_DCNO", txtdcinvoiceno.Text?.Trim() ?? string.Empty);
                                    cmdDcDet.ExecuteNonQuery();
                                }

                                // 6. Update PO Balance
                                UpdatePOBalance(conn, transaction, poNo, partNo, actualQty, dcNo);
                                affectedPOs.Add(poNo);
                            }

                            // Update PO statuses for affected POs
                            foreach (string poNumber in affectedPOs)
                            {
                                string updateDetailsStatusQuery = @"UPDATE PURCHASE_ORDERDETAILS SET PO_STATUS = 'CANCEL'
                                                            WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,2)) = 0";
                                using (SqlCommand updateDetailsCmd = new SqlCommand(updateDetailsStatusQuery, conn, transaction))
                                {
                                    updateDetailsCmd.Parameters.AddWithValue("@PONumber", poNumber);
                                    updateDetailsCmd.ExecuteNonQuery();
                                }

                                string checkBalanceQuery = "SELECT COUNT(*) FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND TRY_CAST(PO_BALQTY AS DECIMAL(18,2)) > 0";
                                using (SqlCommand checkCmd = new SqlCommand(checkBalanceQuery, conn, transaction))
                                {
                                    checkCmd.Parameters.AddWithValue("@PONumber", poNumber);
                                    int nonZeroCount = (int)checkCmd.ExecuteScalar();
                                    if (nonZeroCount == 0)
                                    {
                                        string updatePOStatusQuery = "UPDATE PURCHASE_ORDER SET PO_STATUS = 'CANCEL' WHERE PO_NO = @PONumber";
                                        using (SqlCommand updateCmd = new SqlCommand(updatePOStatusQuery, conn, transaction))
                                        {
                                            updateCmd.Parameters.AddWithValue("@PONumber", poNumber);
                                            updateCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            // 7. Insert DC Header
                            InsertDCHeader(conn, transaction, dcNo, dcDate, grandTaxable, grandNet, pdfBytes, pdfName);
                            // 8. Insert GOODS_RECEIPT (header)
                            InsertGoodsReceiptHeader(conn, transaction, geNo, grNo, dcNo, grandTaxable, grandNet);

                            transaction.Commit();

                            // Save success ayyaka viewstate grid clear cheyyi (Redirect chestunnam kabatti anthaga avasaram ledu, but safety)
                            ViewState["GridData"] = null;

                            ShowAlert($"Saved Successfully!<br/>GR No: <b>{grNo}</b> | DC No: <b>{dcNo}</b>", success: true);
                            Response.Redirect("DC_GR.aspx");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            ShowAlert("Error: " + ex.Message);
                        }
                    }
                }
            }
            finally
            {
                // Redirect ayithe ee line run avvadu (kani error unte, ikkade release avuthundi)
                Session["SaveInProgress_DC_GR"] = false;
            }
        }

        private void ShowAlert(string message, TextBox focusControl = null, bool success = false)
        {
            lbalert.Visible = true;
            lbalert.Text = message;
            lbalert.CssClass = success ? "text-success fw-bold" : "text-danger fw-bold";
            focusControl?.Focus();
        }
        //private string GenerateNextDCNumber(SqlConnection conn, SqlTransaction tran, string finYear)
        //{
        //    string prefix = "DC" + finYear;
        //    string query = @"SELECT TOP 1 DC_NO
        //             FROM DC_DETAILS
        //             WHERE DC_NO LIKE @prefix + '%'
        //             ORDER BY DC_NO DESC";
        //    using (SqlCommand cmd = new SqlCommand(query, conn, tran))
        //    {
        //        cmd.Parameters.AddWithValue("@prefix", prefix);
        //        object result = cmd.ExecuteScalar();
        //        if (result == null)
        //            return prefix + "00000001";
        //        string lastNo = result.ToString();
        //        string numPart = lastNo.Substring(lastNo.Length - 8);
        //        if (long.TryParse(numPart, out long lastSeq))
        //            return prefix + (lastSeq + 1).ToString("D8");
        //        return prefix + "00000001";
        //    }
        //}
        private void UpdateOrInsertStock(SqlConnection conn, SqlTransaction tran, string partNo, decimal qtyToAdd)
        {
            decimal currentQty = 0m;
            decimal currentKg = 0m;
            bool exists = false;
            using (SqlCommand cmd = new SqlCommand("SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PART_NO", conn, tran))
            {
                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        exists = true;
                        // Handle QTY (decimal NULL)
                        currentQty = rdr.IsDBNull(0) ? 0m : rdr.GetDecimal(0);
                        // Handle QTY_KG (varchar NULL or string) - SAFELY convert to decimal
                        if (rdr.IsDBNull(1))
                        {
                            currentKg = 0m;
                        }
                        else
                        {
                            string kgStr = rdr.GetString(1).Trim();
                            if (string.IsNullOrEmpty(kgStr) || !decimal.TryParse(kgStr, out currentKg))
                            {
                                currentKg = 0m; // fallback if invalid data
                            }
                        }
                    }
                }
            }
            decimal newQty = currentQty + qtyToAdd;
            decimal newKg = currentKg + qtyToAdd;
            string sql = exists
                ? "UPDATE STOCK SET QTY = @QTY, QTY_KG = @QTYKG, F_USER_STAMP = @USER, F_TIME_STAMP = @NOW WHERE PART_ID = @PART_NO"
                : "INSERT INTO STOCK (PART_ID, QTY, QTY_KG, F_STATUS, F_USER_STAMP, F_TIME_STAMP) VALUES (@PART_NO, @QTY, @QTYKG, 'NEW', @USER, @NOW)";

            Utilities.LogJobWorkInwardDCQuery(sql);

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                cmd.Parameters.AddWithValue("@QTY", newQty);
                // Important: Pass QTY_KG as string since column is varchar
                cmd.Parameters.AddWithValue("@QTYKG", newKg.ToString("F2")); // e.g., "15.50" - consistent format
                cmd.Parameters.AddWithValue("@USER", lbusername.Text);
                cmd.Parameters.AddWithValue("@NOW", DateTime.Now);
                cmd.ExecuteNonQuery();
            }
        }
        private void UpdateOrInsertStockLedger(SqlConnection conn, SqlTransaction tran, string partNo, decimal qty)
        {
            DateTime today = DateTime.Today;
            // Get last closing qty before today
            decimal opening = 0m;
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 ISNULL(CLOSING_QTY, 0)
          FROM STOCK_LEDGER
          WHERE PART_NO = @PART_NO AND CAST([TIMESTAMP] AS DATE) < @Today
          ORDER BY [TIMESTAMP] DESC", conn, tran))
            {
                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                cmd.Parameters.AddWithValue("@Today", today);
                object res = cmd.ExecuteScalar();
                opening = res != null ? Convert.ToDecimal(res) : 0m;
            }
            // Check if entry exists for today
            bool exists = false;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM STOCK_LEDGER WHERE PART_NO = @PART_NO AND CAST([TIMESTAMP] AS DATE) = @Today",
                conn, tran))
            {
                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                cmd.Parameters.AddWithValue("@Today", today);
                exists = (int)cmd.ExecuteScalar() > 0;
            }
            if (exists)
            {
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE STOCK_LEDGER SET RECEIPT_QTY = ISNULL(RECEIPT_QTY, 0) + @QTY, [TIMESTAMP] = @NOW, USER_STAMP = @USER WHERE PART_NO = @PART_NO AND CAST([TIMESTAMP] AS DATE) = @Today",
                    conn, tran))
                {
                    cmd.Parameters.AddWithValue("@QTY", qty);
                    cmd.Parameters.AddWithValue("@NOW", DateTime.Now);
                    cmd.Parameters.AddWithValue("@USER", lbusername.Text);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    cmd.Parameters.AddWithValue("@Today", today);
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO STOCK_LEDGER (PART_NO, OPENING_STOCK_QTY, RECEIPT_QTY, RECEIPT_VALUE, [TIMESTAMP], USER_STAMP)
              VALUES (@PART_NO, @OPENING, @QTY, 0, @NOW, @USER)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    cmd.Parameters.AddWithValue("@OPENING", opening);
                    cmd.Parameters.AddWithValue("@QTY", qty);
                    cmd.Parameters.AddWithValue("@NOW", DateTime.Now);
                    cmd.Parameters.AddWithValue("@USER", lbusername.Text);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void UpdatePOBalance(SqlConnection conn, SqlTransaction tran, string poNo, string partNo, decimal qty, string dcNo)
        {
            string sql = @"
        UPDATE PURCHASE_ORDERDETAILS
        SET
            PO_BALQTY = CAST(ISNULL(TRY_CAST(PO_BALQTY AS DECIMAL(18,2)), 0) - @QTY AS VARCHAR(50)),
            PO_TIMESTAMP = @NOW
        WHERE PO_NO = @PO_NO AND PO_PART_NO = @PART_NO";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@QTY", qty);
                cmd.Parameters.AddWithValue("@NOW", DateTime.Now);
                cmd.Parameters.AddWithValue("@PO_NO", poNo);
                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                cmd.ExecuteNonQuery();
            }
        }
        private void InsertDCHeader(
    SqlConnection conn,
    SqlTransaction tran,
    string dcNo,
    DateTime challanDate,
    decimal totalAmt,
    decimal netAmt,
    byte[] pdfBytes, // ✅ FIXED
    string pdfName)
        {
            string sql = @"
        INSERT INTO DC
        (DC_TYPE, DC_NO, DC_DATE, CHALLAN_DATE, COMPANY_ID, VEHICLE_NO,
         TOTAL_AMT, NET_AMT, STATUS, USERSTAMP, TIMESTAMP, CREATEDBY,DC_PDF, DC_PDF_NAME)
        VALUES
        ('JOB-WORK', @DC_NO, @NOW, @CHALLAN_DATE, @COMPANY_ID, @VEHICLE_NO,
         @TOTAL_AMT, @NET_AMT, 'INWARD DC', @USER, @NOW, @USER,@DC_PDF, @DC_PDF_NAME)";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@DC_NO", dcNo);
                cmd.Parameters.AddWithValue("@NOW", DateTime.Now);
                cmd.Parameters.AddWithValue("@CHALLAN_DATE", challanDate);
                cmd.Parameters.AddWithValue("@COMPANY_ID", ddlcomidname.SelectedValue);
                cmd.Parameters.AddWithValue("@VEHICLE_NO", txtvechicleno.Text.Trim());
                cmd.Parameters.AddWithValue("@TOTAL_AMT", totalAmt);
                cmd.Parameters.AddWithValue("@NET_AMT", netAmt);
                cmd.Parameters.AddWithValue("@USER", lbusername.Text);
                cmd.Parameters.Add("@DC_PDF", SqlDbType.VarBinary).Value =
                    (object)pdfBytes ?? DBNull.Value;
                cmd.Parameters.AddWithValue("@DC_PDF_NAME",
                    (object)pdfName ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
        private void InsertGoodsReceiptHeader(SqlConnection conn, SqlTransaction tran, string geNo, string grNo, string dcNo, decimal totalAmt, decimal netAmt)
        {
            // Adjust fields as per your actual table structure
            string sql = @"
        INSERT INTO GOODS_RECEIPT
        (GE_NO, GE_DATE, GR_NO, GR_DATE, INV_DC_NO, INV_DC_DATE, COMPANY_ID, COMPANY_NAME,
         VEHICLE_NO, CGST_AMT, SGST_AMT, IGST_AMT, TOTAL_AMT, NET_AMT, USERSTAMP, TIMESTAMP, TYPE)
        VALUES (@GE_NO, @Date, @GR_NO, @Date, @InvDCNo, @InvDate, @CmpId, @CmpName,
                @Vehicle, 0, 0, 0, @TotalAmt, @NetAmt, @User, @Timestamp, '')";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@GE_NO", geNo);
                cmd.Parameters.AddWithValue("@GR_NO", grNo);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                cmd.Parameters.AddWithValue("@InvDCNo", txtdcinvoiceno.Text.Trim());
                cmd.Parameters.AddWithValue("@InvDate", DateTime.Parse(txtinvdcdate.Text));
                cmd.Parameters.AddWithValue("@CmpId", ddlcomidname.SelectedValue);
                cmd.Parameters.AddWithValue("@CmpName", compname.Text.Trim());
                cmd.Parameters.AddWithValue("@Vehicle", txtvechicleno.Text.Trim());
                cmd.Parameters.AddWithValue("@TotalAmt", totalAmt);
                cmd.Parameters.AddWithValue("@NetAmt", netAmt);
                cmd.Parameters.AddWithValue("@User", lbusername.Text);
                cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                cmd.ExecuteNonQuery();
            }
        }
        private string GenerateNextGRNumber7(SqlConnection con, SqlTransaction transaction)
        {
            string financialYear = GetCurrentFinancialYear();
            string prefix = "SUFDCGRN" + financialYear;
            string likePattern = prefix + "%";
            string lastGRNumber = null;
            string query = @"SELECT TOP 1 GR_NO
                 FROM GOODS_RECEIPT_DETAILS WITH (UPDLOCK, HOLDLOCK)
                 WHERE GR_NO LIKE @Pattern
                 ORDER BY GR_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.AddWithValue("@Pattern", likePattern);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    lastGRNumber = result.ToString().Trim();
                }
            }
            if (!string.IsNullOrEmpty(lastGRNumber) && lastGRNumber.StartsWith(prefix))
            {
                string numberPart = lastGRNumber.Substring(prefix.Length);
                if (long.TryParse(numberPart, out long lastNumber))
                {
                    long nextNumber = lastNumber + 1;
                    return prefix + nextNumber.ToString("D8");
                }
            }
            return prefix + "00000001";
        }

        private string GenerateNextGENumber(SqlConnection con, SqlTransaction transaction)
        {
            string lastGENumber = null;
            string query = "SELECT TOP 1 GE_NO FROM GOODS_RECEIPT_DETAILS WITH (UPDLOCK, HOLDLOCK) ORDER BY GE_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                object result = cmd.ExecuteScalar();
                lastGENumber = result != null ? result.ToString() : null;
            }
            if (!string.IsNullOrEmpty(lastGENumber) && long.TryParse(lastGENumber, out long lastNumber))
            {
                return (lastNumber + 1).ToString();
            }
            return "5100000001";
        }
        private string GenerateNextDCNumber(SqlConnection conn, SqlTransaction tran, string finYear)
        {
            string prefix = "DC" + finYear;
            string query = @"SELECT TOP 1 DC_NO
                 FROM DC_DETAILS WITH (UPDLOCK, HOLDLOCK)
                 WHERE DC_NO LIKE @prefix + '%'
                 ORDER BY DC_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, conn, tran))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix);
                object result = cmd.ExecuteScalar();
                if (result == null)
                    return prefix + "00000001";
                string lastNo = result.ToString();
                string numPart = lastNo.Substring(lastNo.Length - 8);
                if (long.TryParse(numPart, out long lastSeq))
                    return prefix + (lastSeq + 1).ToString("D8");
                return prefix + "00000001";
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
                lbalert.Text = "Please Enter Vehicle No ";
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
            GridView1.DataSource = null; // Clear the grid data source
            GridView1.DataBind(); // Rebind the gridview to reflect the empty state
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
        public void Template(string docno, string compid, string partno)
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
                string from_qry = "Select [COMP_NAME],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO],[Del_COMP_NAME],[del_add1],[del_add2],[del_add3],[del_add4],[Del_Pincode],[D_GST] From [CUSTOMER_MASTER] where [COMP_ID] = '" + compid + "' ";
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
                //string taxCal_qry = "Select [TOTAL_AMT],[CGST_PER],[SGST_PER],[IGST_PER],[CGST_AMT],[SGST_AMT],[IGST_AMT],[NET_AMT] From [DC] where [DC_NO] = '" + docno + "' ";
                string taxCal_qry = "Select [PO_NO],[PO_DATE],[TIMESTAMP],[VEHICLE_NO],[TOTAL_AMT],[CGST_PER],[SGST_PER],[IGST_PER],[CGST_AMT],[SGST_AMT],[IGST_AMT],[NET_AMT],PO_TYPE,ATTR1,REQUEST_PER,RESPONSE_PER,REQ_INVNO From [PURCHASE_ORDER] where [PO_NO] = '" + docno + "' ";
                SqlDataReader dc_rdr = Utilities.executeQuery(taxCal_qry);
                while (dc_rdr.Read())
                {
                    //ex16 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd HH:mm:ss");
                    ex16 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("dd-MM-yyyy HH:mm:ss");
                    ex17 = dc_rdr["PO_NO"].ToString();
                    //ex18 = dc_rdr["CHALLAN_DATE"].ToString();
                    //ex18 = Convert.ToDateTime(dc_rdr["CHALLAN_DATE"]).ToString("yyyy-MM-dd");
                    //ex20 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd");
                    //ex22 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd");
                    ex18 = Convert.ToDateTime(dc_rdr["PO_DATE"]).ToString("dd-MM-yyyy");
                    ex20 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("dd-MM-yyyy");
                    ex21 = dc_rdr["PO_NO"].ToString();
                    ex22 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("dd-MM-yyyy");
                    ex24 = dc_rdr["VEHICLE_NO"].ToString();
                    CONTAINER = dc_rdr["PO_TYPE"].ToString();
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
                string calculation = "Select DISTINCT [PO_PART_NO], [PO_PART_NAME], [INWARD_QTY], [UOM], [HSN_CODE], [PO_RATE], [ASS_VALUE], [PO_NO] " +
                     "From [PURCHASE_ORDERDETAILS] " +
                     "where [PO_NO] = '" + docno + "' " +
                     "AND [PO_PART_NO] = '" + partno + "' ";
                SqlDataReader rdr2 = Utilities.executeQuery(calculation);
                int serialNumber = 1;
                while (rdr2.Read())
                {
                    serialno = serialNumber++;
                    ProductNo = rdr2["PO_PART_NO"].ToString().Trim();
                    Description = rdr2["PO_PART_NAME"].ToString();
                    Qty = rdr2["INWARD_QTY"].ToString().Trim();
                    Size = rdr2["UOM"].ToString().Trim();
                    HSNCode = rdr2["HSN_CODE"].ToString().Trim();
                    Rate = rdr2["PO_RATE"].ToString().Trim();
                    GrossWgt = rdr2["ASS_VALUE"].ToString().Trim();
                    InvoiceTable.Rows.Add(fromcompanyname.ToString().Trim(), range.ToString().Trim(), division.ToString().Trim(), commisionerate.ToString().Trim(), fromgstin.ToString().Trim(), compname.ToString().Trim(), ex11.ToString().Trim(), ex12.ToString().Trim(), ex14.ToString().Trim(), ex15.ToString().Trim(), ex16.ToString().Trim(), ex17.ToString().Trim(), ex18.ToString().Trim(), ex19.ToString().Trim(), ex20.ToString().Trim(), ex21.ToString().Trim(), ex22.ToString().Trim(), ex23.ToString().Trim(), ex24.ToString().Trim(), serialno.ToString().Trim(), ProductNo.ToString().Trim(), Description.ToString().Trim(), Qty.ToString().Trim(), Size.ToString().Trim(), HSNCode.ToString().Trim(), Rate.ToString().Trim(), Specification.ToString().Trim(), netweight.ToString().Trim(), GrossWgt.ToString().Trim(), TotalAmount.ToString().Trim(), CGST_Rate.ToString().Trim(), SGST_Rate.ToString().Trim(), IGST_Rate.ToString().Trim(), TotalCGSTAmout.ToString().Trim(), TotalSGSTAmount.ToString().Trim(), TotalIGSTAmount.ToString().Trim(), TotalNetAmount.ToString().Trim(), CONTAINER.ToString().Trim(), CONTAINER1.ToString().Trim(), CONTAINER2.ToString().Trim(), CONTAINER3.ToString().Trim(), CONTAINER4.ToString().Trim());
                }
                rdr2.Close();
                ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", this.DsReport.Tables[0].Copy());
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/ManualPO.rdlc"); // Adjusted for PO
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
        private object pdfBytes;
        private object pdfName;
        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            // Multiple values ni split chestunnam
            string[] args = e.CommandArgument.ToString().Split(',');
            string docno = args[0].Trim(); // PO_NO
            string partno = args.Length > 1 ? args[1].Trim() : string.Empty; // PART_NO
            string compid_qry = "Select [COMPANY_ID] From [PURCHASE_ORDER] where [PO_NO] = '" + docno + "' ";
            SqlDataReader rdr = Utilities.executeQuery(compid_qry);
            if (rdr.Read())
            {
                companyid = rdr["COMPANY_ID"].ToString();
            }
            rdr.Close();
            // Template method lo kuda new parameters add cheyyali
            Template(docno, companyid, partno);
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
                    Save.Visible = false;
                    StoreSection.Visible = false;
                    ddlStore.Visible = false;
                }
                else
                {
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
            // // Get the PO_TYPE value from the current row's data
            // string poType = DataBinder.Eval(e.Row.DataItem, "PO_TYPE").ToString();
            // // Find the TextBox control in the current row
            // TextBox txtPoRate = e.Row.FindControl("txtPoRate") as TextBox;
            // // Check if the TextBox control is found and set ReadOnly based on PO_TYPE
            // if (txtPoRate != null)
            // {
            // if (poType == "CKD")
            // {
            // // Make the TextBox editable if PO_TYPE is "CKD"
            // txtPoRate.BorderStyle = BorderStyle.Groove;
            // txtPoRate.ReadOnly = false;
            // }
            // else
            // {
            // // Make the TextBox readonly if PO_TYPE is not "CKD"
            // txtPoRate.ReadOnly = true;
            // }
            // }
            //}
        }
        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
            string partNo = str[0].Trim();
            string partName = str[1].Trim();
            string poNo = ddlpono.SelectedValue;
            string query = @"
SELECT
    POD.PO_NO,
    POD.PO_PART_NO,
    POD.PO_PART_NAME,
    POD.PO_QTY,
    POD.PO_BALQTY,
    POD.PO_RATE,
    POD.PO_SGST_PER,
    POD.PO_CGST_PER,
    POD.PO_IGST_PER
FROM PURCHASE_ORDERDETAILS POD
WHERE POD.PO_NO = @PONO
  AND POD.PO_PART_NO = @PARTNO
  AND POD.PO_TYPE = 'JOB-WORK'";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PONO", poNo);
                    cmd.Parameters.AddWithValue("@PARTNO", partNo);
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
                            if (privileges.Length > 105 && privileges[105] == "2")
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