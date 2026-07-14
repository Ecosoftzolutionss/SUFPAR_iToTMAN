using HSMI_E2MS;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Ajax.Utilities;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Controls.Primitives;
using static IERP.PURCHASEREQ;
namespace IERP
{
    public partial class CREDIT_DEBIT_MANUAL : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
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

            //txtprno.Focus();
            if (!IsPostBack)
            {
                company(); //dropdown company id/name                
                taxtype();//dropdown tax type
                budget();
                currency();
                LoadPartNumbers();
                //part();
                //txtexpirydate.Text = DateTime.Now.AddMonths(3).ToString("dd-MM-yyyy");

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
            lbalert.Visible = false;
            DetailGrid();
            //savePrint.Visible=false;    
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
            string permission = arr[81];
            if (permission == "2")
            {

                btn_Add.Visible = true;

            }
            else
            {

                btn_Add.Visible = false;

            }
        }




        private int GetColumnIndexByHeaderText(string headerText)
        {
            foreach (DataControlField column in GridDetail.Columns)
            {
                if (column.HeaderText.Equals(headerText, StringComparison.OrdinalIgnoreCase))
                {
                    return GridDetail.Columns.IndexOf(column);
                }
            }
            return -1;
        }


        public string currentTransactionType
        {
            get
            {
                return ViewState["currentTransactionType"] == null
                    ? "Purchase"
                    : ViewState["currentTransactionType"].ToString();
            }
            set
            {
                ViewState["currentTransactionType"] = value;
            }
        }

        protected void btnPurchase_Click(object sender, EventArgs e)
        {
            currentTransactionType = "Purchase";
            DetailGrid();
        }

        protected void btnSale_Click(object sender, EventArgs e)
        {
            currentTransactionType = "Sale";
            DetailGrid();
        }

        private void DetailGrid()
        {
            string connStringName = (currentTransactionType == "Purchase") ? "strcon" : "strcon7";
            string connectionString = ConfigurationManager.ConnectionStrings[connStringName].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DB_CR_NO, DB_CR_DATE, COMP_ID, COMP_NAME, INV_NO, INV_DATE, TOTAL_QTY, TOTAL_PRICE_AMT, TOTAL_ASSESSABLE, SGST_RATE, CGST_RATE, IGST_RATE, TOTAL_TAX_AMOUNT, TOTAL_NET_AMOUNT, USER_STAMP, TIME_STAMP, NOTE_TYPE, REASON, FREIGHT_AMOUNT, MANPOWER_AMOUNT \r\nFROM DB_CR_NOTE \r\nWHERE DOC_TYPE = 'MANUAL'\r\nORDER BY TIME_STAMP DESC;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        DataSet ds = new DataSet();
                        ds.Tables.Add(dt);

                        if (dt.Rows.Count > 0)
                        {
                            GridDetail.DataSource = dt;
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
                    }
                }
            }

            GridDetail.UseAccessibleHeader = true;
            GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        public void clears()
        {
            txtprno.Text = "";
            txtInvoiceDate.Text = "";
            txtInvoiceNo.Text = string.Empty;
            ddlcomid.SelectedIndex = 0;
            ddlpotype.SelectedIndex = 0;
            ddltax.SelectedIndex = 0;
            gvDetails.DataSource = null;
            gvDetails.DataBind();
            savePrint.Visible = false;
            //clear.Visible = false;
            txtdynvalue.Text = "0";
            txtfreamt.Text = "0";
            txtdynvalue.Text = "0";
            txtprno.Text = "";
            ddlcomid.SelectedIndex = 0;
            ddlpartno.Items.Clear(); // Clear existing items
            ddlpotype.SelectedIndex = 0;
            ddltax.SelectedIndex = 0;

            gvDetails.DataSource = null;
            gvDetails.DataBind();
            savePrint.Visible = false;
            //clear.Visible = false;
            txtdynvalue.Text = "0";
            txtfreamt.Text = "0";
            txtdynvalue.Text = "0";
            ddlcomid.Enabled = true;
        }



        public void currency()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(CURRENCY + ' | ' + SYMBOL) as CURR_SYM   from CURRENCY_LIST", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlcur.DataSource = dt2;
            ddlcur.DataBind();
            con.Close();
        }




        public void taxtype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,TAX_TYPE  from TAX_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddltax.DataSource = dt2;
            ddltax.DataBind();
            con.Close();
        }


        public void company()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(COMP_ID + ' | ' + COMP_NAME) as COMP_ID  from CUSTOMER_MASTER ORDER BY COMP_ID", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlcomid.DataSource = dt2;
            ddlcomid.DataBind();
            con.Close();
        }
        protected void ddlcomid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcomid.SelectedItem != null)
            {
                string text = ddlcomid.SelectedItem.Text;

                if (text.Contains("|"))
                {
                    string[] str = text.Split('|');

                    lblcomid.Text = str[0].Trim();   // company id
                    lblcomname.Text = str[1].Trim(); // company name
                }
                else
                {
                    lblcomid.Text = text;
                    lblcomname.Text = "";
                }
            }
        }

        public void LoadPartNumbers()
        {
            string query = "SELECT PART_NO, (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    ddlpartno.Items.Clear(); // Clear existing items
                    if (dt.Rows.Count > 0)
                    {
                        ddlpartno.Visible = true;
                        ddlpartno.DataSource = dt;
                        ddlpartno.DataTextField = "Part_No_Name";
                        ddlpartno.DataValueField = "PART_NO";
                        ddlpartno.DataBind();

                        lbalert.Visible = false;
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "No Records Found";
                        ddlpartno.Items.Clear();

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

        protected void ddlpartno_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedPartNo = ddlpartno.SelectedValue;

            if (!string.IsNullOrEmpty(selectedPartNo))
            {
                string query = "SELECT UOM, BASIC, CHAPTER_HEADING FROM PART_MASTER WHERE PART_NO = @PartNo";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", selectedPartNo);

                    try
                    {
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();

                        string hsnCode = "";

                        if (rdr.Read())
                        {
                            txtuom.Text = rdr["UOM"].ToString();
                            txtrate.Text = rdr["BASIC"].ToString();
                            txthsncode.Text = rdr["CHAPTER_HEADING"].ToString();

                            hsnCode = rdr["CHAPTER_HEADING"].ToString();
                        }
                        else
                        {
                            txtuom.Text = "";
                            txtrate.Text = "";
                            txthsncode.Text = "";
                        }

                        // CLOSE READER BEFORE CALLING ANY OTHER QUERY
                        rdr.Close();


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
            else
            {
                txtuom.Text = "";
                txtrate.Text = "";
                txthsncode.Text = "";
                ddltax.Items.Clear();
                ddltax.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
            }
        }








        protected void ddltax_SelectedIndexChanged(object sender, EventArgs e)
        {
            string taxtype = ddltax.SelectedItem.Text;
            string hsncode = txthsncode.Text;
            if (taxtype != "0")
            {
                string query = "SELECT [sgst],[cgst],[igst] FROM [TAX_MASTER] WHERE [TAX_TYPE]='"
                 + taxtype + "'";

                SqlDataReader rdr = Utilities.executeQuery(query);
                if (rdr.Read())
                {
                    // Fetch tax values
                    string sgst = rdr["sgst"].ToString();
                    string cgst = rdr["cgst"].ToString();
                    string igst = rdr["igst"].ToString();


                    // Option 1: Update directly (e.g., GridView or UI element)
                    // Option 2: Use ViewState to temporarily hold data
                    ViewState["sgst"] = sgst;
                    ViewState["cgst"] = cgst;
                    ViewState["igst"] = igst;
                }
            }
        }
        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            //CheckBox chkHeader = (CheckBox)sender;
            CheckBox lastCheckedCheckbox = null; // Variable to track the last checked checkbox            



            CheckBox chkRow = (CheckBox)sender;
            GridViewRow gvrow = (GridViewRow)chkRow.NamingContainer; // Get the specific row

            if (!chkRow.Checked)
            {
                // If unchecked, clear calculations for this row only
                ClearCalculations(gvrow);
            }
            else
            {
                // If checked, perform calculations for this row only
                PerformCalculations(gvrow);
                //lastCheckedCheckbox = chkRow;
            }

            // Uncheck header checkbox if any row is manually unchecked
            CheckBox chkHeader = (CheckBox)gvDetails.HeaderRow.FindControl("chkHeader");
            if (chkHeader != null)
            {
                bool allChecked = gvDetails.Rows.Cast<GridViewRow>()
                                    .All(row => ((CheckBox)row.FindControl("chkSelect")).Checked);
                chkHeader.Checked = allChecked; // Update "Select All" checkbox status
            }


        }

        protected void chkHeader_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkHeader = (CheckBox)sender;
            CheckBox lastCheckedCheckbox = null;

            foreach (GridViewRow row in gvDetails.Rows)
            {
                CheckBox chkRow = (CheckBox)row.FindControl("chkSelect");
                if (chkRow != null)
                {
                    chkRow.Checked = chkHeader.Checked;
                    if (!chkHeader.Checked) // If deselecting all, clear calculations
                    {
                        ClearCalculations(row);
                    }
                    else // Perform calculations when selecting all
                    {
                        PerformCalculations(row);
                        //lastCheckedCheckbox = chkRow;
                    }
                    // lastCheckedCheckbox = chkRow; // Update the reference to the last checked checkbox
                }
            }
        }

        private void PerformCalculations(GridViewRow gvrow)
        {
            CheckBox lastCheckedCheckbox = null;

            if (ddlcomid.SelectedItem.Text.Trim() == "Select Company Id/Name")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Company Name/Id";
                ddlcomid.Focus();
                // Uncheck the last checked checkbox
                if (lastCheckedCheckbox != null)
                {
                    lastCheckedCheckbox.Checked = false; // Uncheck the last checked checkbox
                }
                return;
            }
            else if (ddlpotype.SelectedItem.Text.Trim() == "Select Manual Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Credir or Debit Type";
                ddlpotype.Focus();
                // Uncheck the last checked checkbox
                if (lastCheckedCheckbox != null)
                {
                    lastCheckedCheckbox.Checked = false; // Uncheck the last checked checkbox
                }
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtInvoiceDate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice Date ";
                txtInvoiceDate.Focus();
                // Uncheck the last checked checkbox
                if (lastCheckedCheckbox != null)
                {
                    lastCheckedCheckbox.Checked = false; // Uncheck the last checked checkbox
                }
                return;
            }

            // Validate tax type
            if (ddltax.SelectedItem.Text.Trim() == "Tax Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Tax Type";
                ddltax.Focus();

                // Uncheck the last checked checkbox
                if (lastCheckedCheckbox != null)
                {
                    lastCheckedCheckbox.Checked = false; // Uncheck the last checked checkbox
                }

                return;
            }


            TextBox txtPOQty = gvrow.Cells[9].FindControl("txtpoqty") as TextBox;
            TextBox txtRate = gvrow.Cells[8].FindControl("txtrate") as TextBox;
            TextBox txtAmt = gvrow.Cells[10].FindControl("txtamt") as TextBox;


            TextBox partno = gvrow.Cells[2].FindControl("txtpartno") as TextBox;


            // Get values
            string partNoValue = partno?.Text.Trim();
            //string selectedCompanyID = ddlcomid.SelectedValue;


            // Check existence in PART_MASTER
            bool partExists = false;

            string partType = "";

            // Step 1: Get the part type
            string typeQuery = "SELECT TYPE FROM PART_MASTER WHERE PART_NO = @PartNo";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(typeQuery, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNoValue);
                    con.Open();

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        partType = result.ToString();
                    }
                }
            }

            // Step 2: If type is not RAW MATERIAL, check the condition
            //if (partType.ToUpper() != "RAW MATERIAL" && partType.ToUpper() != "")
            //{

            //string query = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_ID = @PartNo AND ACTIVATE_STATE = @CompanyID AND TYPE!='RAW MATERIAL'";
            string query = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PartNo";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNoValue);
                    //cmd.Parameters.AddWithValue("@CompanyID", lblcomid.Text);

                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    partExists = (count > 0);
                }
            }

            // If part not found for the company, alert and stop
            if (!partExists)
            {
                lbalert.Visible = true;
                lbalert.Text = "Part number not found in Part Master for selected Company.";
                if (lastCheckedCheckbox != null)
                    lastCheckedCheckbox.Checked = false;

                return;
            }
            //}


            if (txtPOQty != null && txtRate != null && txtAmt != null &&
                !string.IsNullOrWhiteSpace(txtPOQty.Text) &&
                !string.IsNullOrWhiteSpace(txtRate.Text))
            {
                decimal qty = Convert.ToDecimal(txtPOQty.Text);
                decimal rate = Convert.ToDecimal(txtRate.Text);
                decimal price = rate * qty;

                txtAmt.Text = price.ToString("F8");  // Shows exactly 8 decimal places

                // Assign and calculate tax values
                TextBox txtSGSTPer = gvrow.Cells[11].FindControl("txtsgst") as TextBox;
                TextBox txtCGSTPer = gvrow.Cells[13].FindControl("txtcgst") as TextBox;
                TextBox txtIGSTPer = gvrow.Cells[15].FindControl("txtigst") as TextBox;

                //TextBox txtSGSTAmt = gvrow.Cells[12].FindControl("txtSGSTAmt") as TextBox;
                //TextBox txtCGSTAmt = gvrow.Cells[14].FindControl("txtCGSTAmt") as TextBox;
                //TextBox txtIGSTAmt = gvrow.Cells[16].FindControl("txtIGSTAmt") as TextBox;
                TextBox txtSGSTAmt = gvrow.FindControl("txtSGSTAmt") as TextBox;
                TextBox txtCGSTAmt = gvrow.FindControl("txtCGSTAmt") as TextBox;
                TextBox txtIGSTAmt = gvrow.FindControl("txtIGSTAmt") as TextBox;

                string sgst = ViewState["sgst"]?.ToString();
                string cgst = ViewState["cgst"]?.ToString();
                string igst = ViewState["igst"]?.ToString();

                if (!string.IsNullOrEmpty(sgst) && txtSGSTPer != null)
                {
                    txtSGSTPer.Text = sgst;
                    if (txtSGSTAmt != null) txtSGSTAmt.Text = (price * Convert.ToDecimal(sgst) / 100).ToString("F8");
                }
                if (!string.IsNullOrEmpty(cgst) && txtCGSTPer != null)
                {
                    txtCGSTPer.Text = cgst;
                    if (txtCGSTAmt != null) txtCGSTAmt.Text = (price * Convert.ToDecimal(cgst) / 100).ToString("F8");
                }
                if (!string.IsNullOrEmpty(igst) && txtIGSTPer != null)
                {
                    txtIGSTPer.Text = igst;
                    if (txtIGSTAmt != null) txtIGSTAmt.Text = (price * Convert.ToDecimal(igst) / 100).ToString("F8");
                }
            }
        }

        private void ClearCalculations(GridViewRow gvrow)
        {
            TextBox txtAmt = gvrow.FindControl("txtamt") as TextBox;
            TextBox txtSGSTAmt = gvrow.FindControl("txtSGSTAmt") as TextBox;
            TextBox txtCGSTAmt = gvrow.FindControl("txtCGSTAmt") as TextBox;
            TextBox txtIGSTAmt = gvrow.FindControl("txtIGSTAmt") as TextBox;
            TextBox txtSGSTPer = gvrow.FindControl("txtsgst") as TextBox;
            TextBox txtCGSTPer = gvrow.FindControl("txtcgst") as TextBox;
            TextBox txtIGSTPer = gvrow.FindControl("txtigst") as TextBox;

            if (txtAmt != null) txtAmt.Text = "";
            if (txtSGSTAmt != null) txtSGSTAmt.Text = "";
            if (txtCGSTAmt != null) txtCGSTAmt.Text = "";
            if (txtIGSTAmt != null) txtIGSTAmt.Text = "";
            if (txtSGSTPer != null) txtSGSTPer.Text = "";
            if (txtCGSTPer != null) txtCGSTPer.Text = "";
            if (txtIGSTPer != null) txtIGSTPer.Text = "";
        }






        //private string GenerateNextPRNumber(SqlConnection con, string poType)
        //{
        //    string lastPONumber = null;

        //    // Decide prefix based on PO_TYPE
        //    string prefix = poType == "CREDIT" ? "CNP" : "DNP";

        //    // Get last PO number for this prefix
        //    string query = @"SELECT TOP 1 PO_NO 
        //             FROM CREDIT_DEBIT_MANUAL 
        //             WHERE PO_NO LIKE @prefix + '%' 
        //             ORDER BY PO_NO DESC";

        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        cmd.Parameters.AddWithValue("@prefix", prefix);
        //        object result = cmd.ExecuteScalar();
        //        lastPONumber = result != null ? result.ToString() : null;
        //    }

        //    long nextNumber = 1;

        //    if (!string.IsNullOrEmpty(lastPONumber))
        //    {
        //        // Extract numeric part after prefix
        //        string numberPart = lastPONumber.Substring(prefix.Length);

        //        if (long.TryParse(numberPart, out long lastSeq))
        //        {
        //            nextNumber = lastSeq + 1;
        //        }
        //    }

        //    // Format as 8 digits
        //    string newNumber = nextNumber.ToString("D8");

        //    return prefix + newNumber;
        //}

        //// Helper method to calculate the current financial year
        //private string GetCurrentFinancialYear()
        //{
        //    DateTime today = DateTime.Today;
        //    int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
        //    int endYear = startYear + 1;
        //    return (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
        //}

        private string GetFinYear()
        {
            int y = DateTime.Now.Year;
            int m = DateTime.Now.Month;
            return (m >= 4)
                ? (y % 100) + "/" + ((y + 1) % 100)
                : ((y - 1) % 100) + "/" + (y % 100);
        }


        private string GenerateNextDBCRNo()
        {
            string poType = ddlpotype.SelectedValue;              // CREDIT / DEBIT
            string transType = rblTransactionType.SelectedValue;  // Purchase / Sale

            if (transType == "Purchase")
            {
                if (poType == "CREDIT")
                {
                    return GetNextCNNo();   // CNP
                }
                else
                {
                    return GetNextDNNo();   // DNP
                }
            }
            else // Sale
            {
                if (poType == "CREDIT")
                {
                    return SalesGetNextCNNo();   // CNS
                }
                else
                {
                    return SalesGetNextDNNo();   // DNS
                }
            }
        }

        private string GetNextCNNo()
        {
            string fy = GetFinYear();
            string sql = @" 
                SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
                FROM DB_CR_NOTE_DETAILS 
                WHERE DB_CR_NO LIKE @fy + '-CNP%'";
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();
                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-CNP" + nextNo.ToString("D3");
                }
            }
        }

        private string GetNextDNNo()
        {
            string fy = GetFinYear();
            string sql = @" 
                    SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
                    FROM DB_CR_NOTE_DETAILS 
                    WHERE DB_CR_NO LIKE @fy + '-DNP%'";
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();
                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-DNP" + nextNo.ToString("D3");
                }
            }
        }

        private string SalesGetNextCNNo()
        {
            string fy = GetFinYear();
            string sql = @" 
                SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
                FROM DB_CR_NOTE_DETAILS 
                WHERE DB_CR_NO LIKE @fy + '-CNS%'";
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();
                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-CNS" + nextNo.ToString("D3");
                }
            }
        }

        private string SalesGetNextDNNo()
        {
            string fy = GetFinYear();
            string sql = @" 
                    SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
                    FROM DB_CR_NOTE_DETAILS 
                    WHERE DB_CR_NO LIKE @fy + '-DNS%'"; // Changed to DNS for Sale Debit
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();
                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-DNS" + nextNo.ToString("D3");
                }
            }
        }


        //   protected void savePrint_Click(object sender, EventArgs e)
        //   {
        //       Validationtextox();
        //       if (lbalert.Visible)
        //       {
        //           return;
        //       }

        //       decimal sgstTotal = 0;
        //       decimal cgstTotal = 0;
        //       decimal igstTotal = 0;
        //       decimal itemTotal = 0;           // sum of item amounts
        //       decimal freightAmt = 0;
        //       decimal pkgAmt = 0;
        //       decimal dynValue = 0;
        //       decimal freight = 0;           // new - from txtFreight
        //       decimal manpower = 0;           // new - from txtManPower

        //       bool isAnyCheckboxChecked = false;

        //       if (gvDetails.Rows.Count == 0)
        //       {
        //           lbalert.Visible = true;
        //           lbalert.Text = "Please Click the Add Button To Show Details";
        //           return;
        //       }

        //       // Calculate totals from selected rows
        //       foreach (GridViewRow gvrow in gvDetails.Rows)
        //       {
        //           CheckBox chk = (CheckBox)gvrow.FindControl("chkSelect");
        //           if (chk != null && chk.Checked)
        //           {
        //               isAnyCheckboxChecked = true;

        //               TextBox txtAmt = gvrow.FindControl("txtamt") as TextBox;
        //               TextBox txtSgstAmt = gvrow.FindControl("txtsgstamt") as TextBox;
        //               TextBox txtCgstAmt = gvrow.FindControl("txtcgstamt") as TextBox;
        //               TextBox txtIgstAmt = gvrow.FindControl("txtigstamt") as TextBox;

        //               if (txtAmt != null) itemTotal += SafeDecimal(txtAmt.Text);
        //               if (txtSgstAmt != null) sgstTotal += SafeDecimal(txtSgstAmt.Text);
        //               if (txtCgstAmt != null) cgstTotal += SafeDecimal(txtCgstAmt.Text);
        //               if (txtIgstAmt != null) igstTotal += SafeDecimal(txtIgstAmt.Text);
        //           }
        //       }

        //       if (!isAnyCheckboxChecked)
        //       {
        //           lbalert.Visible = true;
        //           lbalert.Text = "Please select at least one checkbox.";
        //           return;
        //       }

        //       // Read additional charges
        //       decimal.TryParse(txtfreamt.Text.Trim(), out freightAmt);
        //       decimal.TryParse(txtpkgamt.Text.Trim(), out pkgAmt);
        //       decimal.TryParse(txtdynvalue.Text.Trim(), out dynValue);
        //       decimal.TryParse(TextBox1.Text.Trim(), out freight);     // ← your freight textbox (rename to txtFreight later?)
        //       decimal.TryParse(txtManPower.Text.Trim(), out manpower);

        //       // Grand total before tax
        //       decimal grandTotal = itemTotal + freightAmt + pkgAmt + dynValue + freight + manpower;

        //       decimal taxTotal = sgstTotal + cgstTotal + igstTotal;
        //       decimal netAmount = grandTotal + taxTotal;

        //       string netAmountWords = ConvertAmountToWords(netAmount);

        //       string autoPo = "";
        //       string status = "WFA";

        //       string curCountry = "";
        //       string curSymbol = "";
        //       if (ddlcur.SelectedItem != null)
        //       {
        //           string[] curParts = ddlcur.SelectedItem.ToString().Split('|');
        //           if (curParts.Length >= 2)
        //           {
        //               curCountry = curParts[0].Trim();
        //               curSymbol = curParts[1].Trim();
        //           }
        //       }

        //       using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //       {
        //           con.Open();

        //           // Generate PO number
        //           string PO_TYPE = ddlpotype.SelectedValue;   // or SelectedItem.Text
        //           autoPo = GenerateNextPRNumber(con, PO_TYPE);



        //           // ───────────────────────────────────────────────
        //           //          INSERT INTO PURCHASE_ORDER
        //           // ───────────────────────────────────────────────
        //           string poQuery = @"
        //       INSERT INTO CREDIT_DEBIT_MANUAL (
        //           PO_NO, PO_DATE, PO_TYPE, PO_COMPANYID, PO_COMPANYNAME, PO_EXPIRYDATE,
        //           PO_DEPARTMENT, PO_DIVISION, PO_TAXTYPE,
        //           PO_CGST_AMT, PO_SGST_AMT, PO_IGST_AMT, PO_TAX_AMT,
        //           PO_TOTAL_AMT, PO_NET_AMT, PO_TOTAL_AMOUNT_WORDS,
        //           PO_STATUS, PO_USERSTAMP, PO_TIMESTAMP, PO_CREATEDBY, PO_REMARKS,
        //           PRICE_BASIC, PLACE_DELIVERY, CGST, SGST, IGST,
        //           INSURANCE, WARRANTY, MAT_CERTIFICATE, DELIVERY, DISPATCH_MODE,
        //           PAYMENT_TERMS, INSPECTION, LOADING_CHARGES, QTY_VAR, PKG_FORWARDING, FREIGHT,
        //           CURSYM, CURVALUE,
        //           FREIGHT_VALUE, PACKAGE_VALUE, DYN_NAME, DYN_VALUE,
        //           FREIGHT_AMOUNT, MANPOWER_AMOUNT
        //       ) VALUES (
        //           @PONO, @PO_DATE, @PO_TYPE, @COMPANYID, @COMPANYNAME, @EXPIRYDATE,
        //           @DEPARTMENT, @DIVISION, @TAXTYPE,
        //           @CGST_AMT, @SGST_AMT, @IGST_AMT, @TAX_AMT,
        //           @TOTAL_AMT, @NET_AMT, @WORDS,
        //           @STATUS, @USERSTAMP, @TIMESTAMP, @CREATEDBY, @REMARKS,
        //           @PRICE_BASIC, @PLACE_DELIVERY, @CGST, @SGST, @IGST,
        //           @INSURANCE, @WARRANTY, @MAT_CERTIFICATE, @DELIVERY, @DISPATCH_MODE,
        //           @PAYMENT_TERMS, @INSPECTION, @LOADING_CHARGES, @QTY_VAR, @PKG_FORWARDING, @FREIGHT,
        //            @CURSYM, @CURVALUE,
        //           @FREIGHT_VALUE, @PACKAGE_VALUE, @DYN_NAME, @DYN_VALUE,
        //           @FREIGHT_AMOUNT, @MANPOWER_AMOUNT
        //       )";

        //           using (SqlCommand poCmd = new SqlCommand(poQuery, con))
        //           {
        //               poCmd.Parameters.AddWithValue("@PONO", autoPo);
        //               poCmd.Parameters.AddWithValue("@PO_DATE", DateTime.Now);
        //               poCmd.Parameters.AddWithValue("@PO_TYPE", ddlpotype.SelectedItem?.Text ?? "");
        //               poCmd.Parameters.AddWithValue("@COMPANYID", lblcomid.Text);
        //               poCmd.Parameters.AddWithValue("@COMPANYNAME", lblcomname.Text);

        //               DateTime expiryDate;
        //               if (DateTime.TryParseExact(txtInvoiceDate.Text, new[] { "dd-MM-yyyy", "dd/MM/yyyy", "yyyy-MM-dd" },
        //                                          CultureInfo.InvariantCulture, DateTimeStyles.None, out expiryDate))
        //               {
        //                   poCmd.Parameters.AddWithValue("@EXPIRYDATE", expiryDate);
        //               }
        //               else
        //               {
        //                   poCmd.Parameters.AddWithValue("@EXPIRYDATE", DBNull.Value);
        //               }

        //               poCmd.Parameters.AddWithValue("@DEPARTMENT", lbldep.Text);
        //               poCmd.Parameters.AddWithValue("@DIVISION", lbldiv.Text);
        //               poCmd.Parameters.AddWithValue("@TAXTYPE", ddltax.SelectedItem?.Text ?? "");

        //               poCmd.Parameters.Add("@CGST_AMT", SqlDbType.Decimal).Value = sgstTotal;
        //               poCmd.Parameters.Add("@SGST_AMT", SqlDbType.Decimal).Value = cgstTotal;
        //               poCmd.Parameters.Add("@IGST_AMT", SqlDbType.Decimal).Value = igstTotal;
        //               poCmd.Parameters.Add("@TAX_AMT", SqlDbType.Decimal).Value = taxTotal;
        //               poCmd.Parameters.Add("@TOTAL_AMT", SqlDbType.Decimal).Value = itemTotal;
        //               poCmd.Parameters.Add("@NET_AMT", SqlDbType.Decimal).Value = netAmount;
        //               poCmd.Parameters.AddWithValue("@WORDS", netAmountWords);
        //               poCmd.Parameters.AddWithValue("@STATUS", status);
        //               poCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
        //               poCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
        //               poCmd.Parameters.AddWithValue("@CREATEDBY", lbusername.Text);
        //               poCmd.Parameters.Add("@REMARKS", SqlDbType.VarChar, 500).Value =
        //string.IsNullOrWhiteSpace(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text.Trim();


        //               poCmd.Parameters.AddWithValue("@PRICE_BASIC", txtpricebasis.Text);
        //               poCmd.Parameters.AddWithValue("@PLACE_DELIVERY", txtpldeli.Text);
        //               poCmd.Parameters.AddWithValue("@CGST", txtcgst.Text);
        //               poCmd.Parameters.AddWithValue("@SGST", txtsgst.Text);
        //               poCmd.Parameters.AddWithValue("@IGST", txtigst.Text);
        //               poCmd.Parameters.AddWithValue("@INSURANCE", txtinsurance.Text);
        //               poCmd.Parameters.AddWithValue("@WARRANTY", txtwarranty.Text);
        //               poCmd.Parameters.AddWithValue("@MAT_CERTIFICATE", txtmatcertificate.Text);
        //               poCmd.Parameters.AddWithValue("@DELIVERY", txtdelivery.Text);
        //               poCmd.Parameters.AddWithValue("@DISPATCH_MODE", txtdesmode.Text);
        //               poCmd.Parameters.AddWithValue("@PAYMENT_TERMS", txtpayterms.Text);
        //               poCmd.Parameters.AddWithValue("@INSPECTION", txtinspection.Text);
        //               poCmd.Parameters.AddWithValue("@LOADING_CHARGES", txtloadingcharge.Text);
        //               poCmd.Parameters.AddWithValue("@QTY_VAR", txtvariation.Text);
        //               poCmd.Parameters.AddWithValue("@PKG_FORWARDING", txtpkg.Text);
        //               poCmd.Parameters.AddWithValue("@FREIGHT", txtfreight.Text);
        //               poCmd.Parameters.AddWithValue("@CURSYM", curSymbol);
        //               poCmd.Parameters.AddWithValue("@CURVALUE", txtcurvalue.Text ?? "0");
        //               poCmd.Parameters.AddWithValue("@FREIGHT_VALUE", txtfreamt.Text);
        //               poCmd.Parameters.AddWithValue("@PACKAGE_VALUE", txtpkgamt.Text);
        //               poCmd.Parameters.AddWithValue("@DYN_NAME", txtdynname.Text);
        //               poCmd.Parameters.AddWithValue("@DYN_VALUE", txtdynvalue.Text);

        //               // New columns
        //               poCmd.Parameters.AddWithValue("@FREIGHT_AMOUNT", freight);
        //               poCmd.Parameters.AddWithValue("@MANPOWER_AMOUNT", manpower);

        //               poCmd.ExecuteNonQuery();
        //           }

        //           // ───────────────────────────────────────────────
        //           //     INSERT INTO PURCHASE_ORDERDETAILS (per row)
        //           // ───────────────────────────────────────────────
        //           string detailQuery = @"
        //       INSERT INTO CREDIT_DEBIT_MANUAL_DETAILS (
        //           PO_NO, PO_DATE, PO_TYPE, PO_COMPANYID, PO_COMPANYNAME,
        //           PO_DEPARTMENT, PO_DIVISION,
        //           PO_PART_NO, PO_PART_NAME, PO_UOM, PO_RATE, PO_QTY, PO_ASS_VALUE,
        //           PO_SGST_RATE, PO_CGST_RATE, PO_IGST_RATE,
        //           PO_STATUS, PO_USERSTAMP, PO_TIMESTAMP, PO_CREATEDBY,
        //           PO_HSNCODE, PO_BALQTY,
        //           PO_SGST_PER, PO_CGST_PER, PO_IGST_PER,
        //           INVOICE_NO, INVOICE_DATE,
        //           FREIGHT_AMOUNT, MANPOWER_AMOUNT
        //       ) VALUES (
        //           @PONO, @PO_DATE, @PO_TYPE, @COMPANYID, @COMPANYNAME,
        //           @DEPARTMENT, @DIVISION,
        //           @PART_NO, @PART_NAME, @UOM, @RATE, @QTY, @ASS_VALUE,
        //           @SGST_RATE, @CGST_RATE, @IGST_RATE,
        //           @STATUS, @USERSTAMP, @TIMESTAMP, @CREATEDBY,
        //           @HSNCODE, @BalQTY,
        //           @SGST_PER, @CGST_PER, @IGST_PER,
        //           @INVOICE_NO, @INVOICE_DATE,
        //           @FREIGHT_AMOUNT, @MANPOWER_AMOUNT
        //       )";

        //           foreach (GridViewRow gvrow in gvDetails.Rows)
        //           {
        //               CheckBox chk = (CheckBox)gvrow.FindControl("chkSelect");
        //               if (chk != null && chk.Checked)
        //               {
        //                   using (SqlCommand detailCmd = new SqlCommand(detailQuery, con))
        //                   {
        //                       detailCmd.Parameters.AddWithValue("@PONO", autoPo);
        //                       detailCmd.Parameters.AddWithValue("@PO_DATE", DateTime.Now);
        //                       detailCmd.Parameters.AddWithValue("@PO_TYPE", ddlpotype.SelectedItem?.Text ?? "");
        //                       detailCmd.Parameters.AddWithValue("@COMPANYID", lblcomid.Text);
        //                       detailCmd.Parameters.AddWithValue("@COMPANYNAME", lblcomname.Text);
        //                       detailCmd.Parameters.AddWithValue("@DEPARTMENT", lbldep.Text);
        //                       detailCmd.Parameters.AddWithValue("@DIVISION", lbldiv.Text);

        //                       string partNo = (gvrow.FindControl("txtpartno") as TextBox)?.Text.Trim() ?? "";
        //                       string partName = (gvrow.FindControl("txtpartname") as TextBox)?.Text.Trim() ?? "";
        //                       string uom = (gvrow.FindControl("txtuom") as TextBox)?.Text.Trim() ?? "";
        //                       string hsn = (gvrow.FindControl("txthsn") as TextBox)?.Text.Trim() ?? "";
        //                       decimal rate = SafeDecimal((gvrow.FindControl("txtrate") as TextBox)?.Text);
        //                       decimal qty = SafeDecimal((gvrow.FindControl("txtpoqty") as TextBox)?.Text);
        //                       decimal assValue = SafeDecimal((gvrow.FindControl("txtamt") as TextBox)?.Text);
        //                       decimal sgstPer = SafeDecimal((gvrow.FindControl("txtsgst") as TextBox)?.Text);
        //                       decimal cgstPer = SafeDecimal((gvrow.FindControl("txtcgst") as TextBox)?.Text);
        //                       decimal igstPer = SafeDecimal((gvrow.FindControl("txtigst") as TextBox)?.Text);
        //                       decimal sgstAmt = SafeDecimal((gvrow.FindControl("txtsgstamt") as TextBox)?.Text);
        //                       decimal cgstAmt = SafeDecimal((gvrow.FindControl("txtcgstamt") as TextBox)?.Text);
        //                       decimal igstAmt = SafeDecimal((gvrow.FindControl("txtigstamt") as TextBox)?.Text);

        //                       detailCmd.Parameters.AddWithValue("@PART_NO", partNo);
        //                       detailCmd.Parameters.AddWithValue("@PART_NAME", partName);
        //                       detailCmd.Parameters.AddWithValue("@UOM", uom);
        //                       detailCmd.Parameters.AddWithValue("@RATE", rate);
        //                       detailCmd.Parameters.AddWithValue("@QTY", qty);
        //                       detailCmd.Parameters.AddWithValue("@BalQTY", qty);
        //                       detailCmd.Parameters.AddWithValue("@ASS_VALUE", assValue);
        //                       detailCmd.Parameters.AddWithValue("@SGST_PER", sgstPer);
        //                       detailCmd.Parameters.AddWithValue("@CGST_PER", cgstPer);
        //                       detailCmd.Parameters.AddWithValue("@IGST_PER", igstPer);
        //                       detailCmd.Parameters.AddWithValue("@SGST_RATE", sgstAmt);
        //                       detailCmd.Parameters.AddWithValue("@CGST_RATE", cgstAmt);
        //                       detailCmd.Parameters.AddWithValue("@IGST_RATE", igstAmt);
        //                       detailCmd.Parameters.AddWithValue("@HSNCODE", hsn);

        //                       detailCmd.Parameters.AddWithValue("@INVOICE_NO", txtInvoiceNo.Text.Trim());
        //                       detailCmd.Parameters.AddWithValue("@INVOICE_DATE", txtInvoiceDate.Text.Trim() != ""
        //                                                                          ? DateTime.Parse(txtInvoiceDate.Text)
        //                                                                          : (object)DBNull.Value);

        //                       detailCmd.Parameters.AddWithValue("@STATUS", status);
        //                       detailCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
        //                       detailCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
        //                       detailCmd.Parameters.AddWithValue("@CREATEDBY", lbusername.Text);

        //                       // New columns - same value for all rows (header level)
        //                       detailCmd.Parameters.AddWithValue("@FREIGHT_AMOUNT", freight);
        //                       detailCmd.Parameters.AddWithValue("@MANPOWER_AMOUNT", manpower);

        //                       detailCmd.ExecuteNonQuery();
        //                   }

        //                   // Optional: update PR balance if needed (currently commented)
        //                   // ...
        //               }
        //           }

        //           con.Close();
        //       }

        //       lbalert.Visible = true;
        //       lbalert.Text = Alerts.Saved;

        //       DetailGrid();
        //       clears();
        //       ddlcomid.Enabled = true;

        //       Response.Redirect("CREDIT_DEBIT_MANUAL.aspx");
        //   }
        protected void savePrint_Click(object sender, EventArgs e)
        {
            Validationtextox();
            if (lbalert.Visible) return;

            decimal itemTotal = 0, sgstTotal = 0, cgstTotal = 0, igstTotal = 0;
            bool anyChecked = false;

            // Calculate totals from selected rows
            foreach (GridViewRow row in gvDetails.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                if (chk != null && chk.Checked)
                {
                    anyChecked = true;
                    itemTotal += SafeDecimal((row.FindControl("txtamt") as TextBox)?.Text);
                    sgstTotal += SafeDecimal((row.FindControl("txtsgstamt") as TextBox)?.Text);
                    cgstTotal += SafeDecimal((row.FindControl("txtcgstamt") as TextBox)?.Text);
                    igstTotal += SafeDecimal((row.FindControl("txtigstamt") as TextBox)?.Text);
                }
            }

            if (!anyChecked)
            {
                lbalert.Visible = true;
                lbalert.Text = "Please select at least one item";
                return;
            }

            // Additional charges
            decimal freight = SafeDecimal(TextBox1.Text);
            decimal manpower = SafeDecimal(txtManPower.Text);
            decimal netAmount = itemTotal + freight + manpower + sgstTotal + cgstTotal + igstTotal;

            // Generate document number
            string dbCrNo = GenerateNextDBCRNo();
            string dbCrPrefix = dbCrNo.Split('-')[1];   // CNP / DNP / CNS / DNS

            // Choose connection string based on transaction type
            string transType = rblTransactionType.SelectedValue; // "Purchase" or "Sale"
            string connStringName = (transType == "Purchase") ? "strcon" : "strcon7";
            string connectionString = ConfigurationManager.ConnectionStrings[connStringName].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // ==================== HEADER INSERT ====================
                    string headerSql = @"
                INSERT INTO [dbo].[DB_CR_NOTE]
                (
                    DB_CR_NO, DB_CR_DATE, DB_CR_PREFIX, 
                    COMP_ID, COMP_NAME, 
                    TOTAL_QTY, TOTAL_PRICE_AMT, TOTAL_ASSESSABLE,
                    SGST_RATE, CGST_RATE, IGST_RATE,
                    TOTAL_TAX_AMOUNT, TOTAL_NET_AMOUNT,
                    USER_STAMP, TIME_STAMP,
                    NOTE_TYPE, REASON,
                    FREIGHT_AMOUNT, MANPOWER_AMOUNT,DOC_TYPE
                )
                VALUES
                (
                    @DB_CR_NO, @DB_CR_DATE, @DB_CR_PREFIX,
                    @COMP_ID, @COMP_NAME,
                    @TOTAL_QTY, @TOTAL_PRICE_AMT, @TOTAL_ASSESSABLE,
                    @SGST_RATE, @CGST_RATE, @IGST_RATE,
                    @TOTAL_TAX_AMOUNT, @TOTAL_NET_AMOUNT,
                    @USER_STAMP, @TIME_STAMP,
                    @NOTE_TYPE, @REASON,
                    @FREIGHT_AMOUNT, @MANPOWER_AMOUNT,'MANUAL'
                )";

                    using (SqlCommand cmd = new SqlCommand(headerSql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@DB_CR_NO", dbCrNo);
                        cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);
                        cmd.Parameters.AddWithValue("@DB_CR_PREFIX", dbCrPrefix);
                        cmd.Parameters.AddWithValue("@COMP_ID", lblcomid.Text);
                        cmd.Parameters.AddWithValue("@COMP_NAME", lblcomname.Text);
                        cmd.Parameters.AddWithValue("@TOTAL_QTY", gvDetails.Rows.Count); // you can sum actual qty if needed
                        cmd.Parameters.AddWithValue("@TOTAL_PRICE_AMT", itemTotal);
                        cmd.Parameters.AddWithValue("@TOTAL_ASSESSABLE", itemTotal);
                        cmd.Parameters.AddWithValue("@SGST_RATE", sgstTotal > 0 ? ViewState["sgst"] ?? 0 : 0);
                        cmd.Parameters.AddWithValue("@CGST_RATE", cgstTotal > 0 ? ViewState["cgst"] ?? 0 : 0);
                        cmd.Parameters.AddWithValue("@IGST_RATE", igstTotal > 0 ? ViewState["igst"] ?? 0 : 0);
                        cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", sgstTotal + cgstTotal + igstTotal);
                        cmd.Parameters.AddWithValue("@TOTAL_NET_AMOUNT", netAmount);
                        cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                        cmd.Parameters.AddWithValue("@NOTE_TYPE", ddlpotype.SelectedItem.Text + " - " + rblTransactionType.SelectedValue);
                        cmd.Parameters.AddWithValue("@REASON", txtDescription.Text.Trim());

                        // New parameters for freight & manpower
                        cmd.Parameters.AddWithValue("@FREIGHT_AMOUNT", freight);
                        cmd.Parameters.AddWithValue("@MANPOWER_AMOUNT", manpower);

                        cmd.ExecuteNonQuery();
                    }

                    // ==================== DETAILS INSERT ====================
                    string detailSql = @"
                INSERT INTO [dbo].[DB_CR_NOTE_DETAILS]
                (
                    DB_CR_NO, DB_CR_DATE, 
                    PART_NO, PART_NAME, DESCRIPTION, HSN_CODE, UOM,
                    QTY, OLD_RATE, NEW_RATE, RATE_DIFFERENCE,
                    SGST_PER, CGST_PER, IGST_PER,
                    SGST_RATE, CGST_RATE, IGST_RATE,
                    TOTAL_PRICE, TOTAL_TAX_AMOUNT, TOTAL_AMOUNT,INV_NO,INV_DATE
                )
                VALUES
                (
                    @DB_CR_NO, @DB_CR_DATE,
                    @PART_NO, @PART_NAME, @DESCRIPTION, @HSN_CODE, @UOM,
                    @QTY, @OLD_RATE, @NEW_RATE, @RATE_DIFFERENCE,
                    @SGST_PER, @CGST_PER, @IGST_PER,
                    @SGST_RATE, @CGST_RATE, @IGST_RATE,
                    @TOTAL_PRICE, @TOTAL_TAX_AMOUNT, @TOTAL_AMOUNT,@INV_NO,@INV_DATE
                )";

                    foreach (GridViewRow row in gvDetails.Rows)
                    {
                        CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                        if (chk != null && chk.Checked)
                        {
                            using (SqlCommand cmd = new SqlCommand(detailSql, conn, tran))
                            {
                                // Document identifiers
                                cmd.Parameters.AddWithValue("@DB_CR_NO", dbCrNo);
                                cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);

                                // Item details from grid row
                                cmd.Parameters.AddWithValue("@PART_NO", (row.FindControl("txtpartno") as TextBox)?.Text ?? "");
                                cmd.Parameters.AddWithValue("@PART_NAME", (row.FindControl("txtpartname") as TextBox)?.Text ?? "");
                                cmd.Parameters.AddWithValue("@DESCRIPTION", txtDescription.Text.Trim());
                                cmd.Parameters.AddWithValue("@HSN_CODE", (row.FindControl("txthsn") as TextBox)?.Text ?? "");
                                cmd.Parameters.AddWithValue("@UOM", (row.FindControl("txtuom") as TextBox)?.Text ?? "");
                                cmd.Parameters.AddWithValue("@QTY", SafeDecimal((row.FindControl("txtpoqty") as TextBox)?.Text));
                                cmd.Parameters.AddWithValue("@OLD_RATE", 0); // if needed, calculate difference
                                cmd.Parameters.AddWithValue("@NEW_RATE", SafeDecimal((row.FindControl("txtrate") as TextBox)?.Text));
                                cmd.Parameters.AddWithValue("@RATE_DIFFERENCE", 0);

                                // Tax percentages
                                cmd.Parameters.AddWithValue("@SGST_PER", SafeDecimal((row.FindControl("txtsgst") as TextBox)?.Text));
                                cmd.Parameters.AddWithValue("@CGST_PER", SafeDecimal((row.FindControl("txtcgst") as TextBox)?.Text));
                                cmd.Parameters.AddWithValue("@IGST_PER", SafeDecimal((row.FindControl("txtigst") as TextBox)?.Text));

                                // Tax amounts
                                cmd.Parameters.AddWithValue("@SGST_RATE", SafeDecimal((row.FindControl("txtsgstamt") as TextBox)?.Text));
                                cmd.Parameters.AddWithValue("@CGST_RATE", SafeDecimal((row.FindControl("txtcgstamt") as TextBox)?.Text));
                                cmd.Parameters.AddWithValue("@IGST_RATE", SafeDecimal((row.FindControl("txtigstamt") as TextBox)?.Text));

                                // Totals per line
                                decimal totalPrice = SafeDecimal((row.FindControl("txtamt") as TextBox)?.Text);
                                decimal totalTax = SafeDecimal((row.FindControl("txtsgstamt") as TextBox)?.Text) +
                                                   SafeDecimal((row.FindControl("txtcgstamt") as TextBox)?.Text) +
                                                   SafeDecimal((row.FindControl("txtigstamt") as TextBox)?.Text);
                                decimal totalAmount = totalPrice + totalTax;

                                cmd.Parameters.AddWithValue("@TOTAL_PRICE", totalPrice);
                                cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", totalTax);
                                cmd.Parameters.AddWithValue("@TOTAL_AMOUNT", totalAmount);
                                cmd.Parameters.AddWithValue("@INV_NO", (row.FindControl("txtinvoiceno") as TextBox)?.Text ?? "");
                                cmd.Parameters.AddWithValue("@INV_DATE", (row.FindControl("txtinvoicedate") as TextBox)?.Text ?? "");
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    tran.Commit();

                    lbalert.Visible = true;
                    lbalert.Text = "Credit/Debit Note Saved Successfully! No: " + dbCrNo;

                    // Refresh grid and clear form
                    DetailGrid();
                    clears();
                    Response.Redirect("CREDIT_DEBIT_MANUAL.aspx");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    lbalert.Visible = true;
                    lbalert.Text = "Error: " + ex.Message;
                }
            }
        }
        private decimal SafeDecimal(object input)
        {
            if (input == null) return 0.00000000m;

            var value = input.ToString().Replace(",", "").Trim();

            decimal result;
            if (decimal.TryParse(value, out result))
            {
                // Force 8 decimal places
                return Math.Round(result, 8);
            }

            return 0.00000000m;
        }




        public static string ConvertAmountToWords(decimal number)
        {
            if (number < 0)
                return "minus " + ConvertAmountToWords(Math.Abs(number));

            if (number == 0)
                return "zero";

            string words = "";

            // Convert whole number part
            long wholeNumber = (long)number;
            words += ConvertWholeNumberToWords(wholeNumber);

            // Convert decimal part if it exists
            decimal fractionalPart = number - wholeNumber;
            if (fractionalPart > 0)
            {
                words += " point ";
                foreach (char digit in fractionalPart.ToString().Substring(2)) // Skip "0."
                {
                    words += ConvertDigitToWord(digit) + " ";
                }
            }

            return words.Trim();

            //return words.Trim() + " Rupees only";
        }

        private static string ConvertWholeNumberToWords(long number)
        {
            if (number == 0) return "zero";

            if (number < 0) return "minus " + ConvertWholeNumberToWords(Math.Abs(number));

            string words = "";

            if ((number / 10000000) > 0)
            {
                words += ConvertWholeNumberToWords(number / 10000000) + " Crore ";
                number %= 10000000;
            }

            if ((number / 100000) > 0)
            {
                words += ConvertWholeNumberToWords(number / 100000) + " Lakh ";
                number %= 100000;
            }

            if ((number / 1000) > 0)
            {
                words += ConvertWholeNumberToWords(number / 1000) + " Thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += ConvertWholeNumberToWords(number / 100) + " Hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                if (words != "") words += "and ";
                string[] unitsMap = { "zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine",
                              "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
                              "Seventeen", "Eighteen", "Nineteen" };
                string[] tensMap = { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += " " + unitsMap[number % 10];
                }
            }

            return words;
        }

        private static string ConvertDigitToWord(char digit)
        {
            string[] digitsMap = { "zero", "One", "two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
            return digitsMap[int.Parse(digit.ToString())];
        }

        public void Validationtextox()
        {
            if (ddlcomid.SelectedItem.Text.Trim() == "Select Company Id/Name")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Company Name/Id";
                ddlcomid.Focus();
                return;
            }
            else if (ddlpotype.SelectedItem.Text.Trim() == "Select Manual Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Credir or Debit Type";
                ddlpotype.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtInvoiceDate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice Date ";
                txtInvoiceDate.Focus();
                return;
            }
            else
            {
                // ---------- NEW: Expiry date ≥ today ----------
                string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" };
                if (!DateTime.TryParseExact(txtInvoiceDate.Text.Trim(),
                                            formats,
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out DateTime expiryDate))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Invalid Expiry Date format. Use dd-MM-yyyy, dd/MM/yyyy, MM/dd/yyyy or yyyy-MM-dd.";
                    txtInvoiceDate.Focus();
                    return;
                }

                DateTime today = DateTime.Today.AddDays(-1);

                if (expiryDate.Date < today)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Invoice Date cannot be less than yesterday.";
                    txtInvoiceDate.Focus();
                    return;
                }


                // --------------------------------------------
            }
        }

        protected void Print_Command(object sender, CommandEventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }

        protected void Search_Click(object sender, EventArgs e)
        {
            //clear();

            if (string.IsNullOrWhiteSpace(txtprno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter PR Number ";
                txtprno.Focus();
                return;
            }

            con.Open();
            SqlCommand cmd = new SqlCommand("select * from PR where PR_NO = '" + txtprno.Text + "' AND PR_STATUS = 'OPEN'  ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvDetails.DataSource = ds;
                gvDetails.DataBind();
                gvDetails.Visible = true;
                savePrint.Visible = true;
                //clear.Visible = true;
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = Alerts.Notfound;
                gvDetails.Visible = false;
            }

            return;

        }


        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string pono = e.CommandArgument.ToString();

            Template(pono.Trim(), currentTransactionType);

            ScriptManager.RegisterStartupScript(
                this, GetType(), "showModal", "showModal1();", true
            );
        }




        public void Template(string pono, string transType)
        {
            try
            {
                // Determine transaction type from document number prefix
                string connStringName = (transType == "Purchase") ? "strcon" : "strcon7";
                string connectionString = ConfigurationManager.ConnectionStrings[connStringName].ConnectionString;

                this.DsReport = new System.Data.DataSet();
                DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

                // Define columns (unchanged - keep as is)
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
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST9", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST8", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST7", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST6", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST5", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST4", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST3", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST2", typeof(decimal)));//21
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST1", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST", typeof(decimal)));//23

                InvoiceTable.Columns.Add(new DataColumn("VAT", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("TCS", typeof(decimal)));//25
                InvoiceTable.Columns.Add(new DataColumn("TOTAL_INVOICE", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("DATE_PREPARATION", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX26", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX27", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX28", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX29", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX30", typeof(string))); // Terms & Conditions
                InvoiceTable.Columns.Add(new DataColumn("noc1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc2", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY5", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY6", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY7", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY8", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY9", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY10", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST5", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST6", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST7", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST8", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("noc3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc5", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc6", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST9", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST10", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("ProductNo", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Carrier", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Electronic_Ref_No", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("ADD_DUTY", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("EX", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX4", typeof(string)));

                // Variables declaration (same as before)
                string InvoiceNo = "";
                string CONTAINER1 = "";
                string VendorCode = "";
                string Address1 = "";
                string Address2 = "";
                string Address3 = "";

                string noc1 = "";
                string noc2 = "";

                string PoNo = "";
                string PoDate = "";
                string Quot = "";
                string DepartmentName = "";

                string Range = "";
                string Division = "";
                string Commissionerate = "";
                string Gstin = "";

                string MaterialCode = "";
                string Description = "";
                string HSNCode = "";
                string UOM = "";
                string Quantity = "";
                string Rate = "";
                decimal Sgstper;
                decimal SgstRate;
                decimal Cgstper;
                decimal CgstRate;
                decimal Igstper;
                decimal IgstRate;
                decimal discount = 0;
                decimal amount = 0;
                decimal subTotal = 0;
                decimal GrandTotal = 0;
                decimal TotalTaxAmt = 0;
                string MainHeading = "";
                string subHeading = "";
                string subHeadingDate = "";
                string AmountInwords = "";
                string CompName = "";
                string noc3 = ""; string noc4 = ""; string noc5 = ""; string noc6 = "";
                string STUFF_QTY1 = ""; string STUFF_QTY2 = ""; string STUFF_QTY3 = ""; string STUFF_QTY4 = ""; string STUFF_QTY5 = ""; string STUFF_QTY6 = ""; string STUFF_QTY7 = ""; string STUFF_QTY8 = ""; string STUFF_QTY9 = ""; string STUFF_QTY10 = "";
                string RAW_MET_COST1 = ""; string RAW_MET_COST2 = ""; string RAW_MET_COST3 = ""; string RAW_MET_COST4 = ""; string RAW_MET_COST5 = ""; string RAW_MET_COST6 = ""; string RAW_MET_COST7 = ""; string RAW_MET_COST8 = ""; string RAW_MET_COST9 = ""; string RAW_MET_COST10 = "";
                string validityDate = "";
                string cndnCreatedDate = "";

                this.DsReport.Tables.Add(InvoiceTable);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ---- Header from DB_CR_NOTE ----
                    string qry = @"
                SELECT DB_CR_NO, DB_CR_DATE, DB_CR_PREFIX, COMP_ID, COMP_NAME, INV_DATE,
                       TOTAL_QTY, TOTAL_PRICE_AMT, TOTAL_ASSESSABLE, SGST_RATE, CGST_RATE, IGST_RATE,
                       TOTAL_TAX_AMOUNT, TOTAL_NET_AMOUNT, USER_STAMP, TIME_STAMP, NOTE_TYPE, REASON,
                       FREIGHT_AMOUNT, MANPOWER_AMOUNT
                FROM DB_CR_NOTE WHERE DB_CR_NO = @pono";

                    using (SqlCommand cmd = new SqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@pono", pono);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                VendorCode = rdr["COMP_ID"].ToString();
                                PoNo = rdr["DB_CR_NO"].ToString();
                                PoDate = Convert.ToDateTime(rdr["DB_CR_DATE"]).ToString("dd-MM-yyyy");
                                // DepartmentName - not directly available, maybe use NOTE_TYPE or leave empty
                                DepartmentName = ""; // or extract from NOTE_TYPE if needed
                                noc2 = rdr["REASON"].ToString(); // PO_REMARKS -> REASON
                                //validityDate = Convert.ToDateTime(rdr["INV_DATE"]).ToString("dd-MM-yyyy"); // using INV_DATE as expiry? adjust if needed
                                RAW_MET_COST5 = rdr["MANPOWER_AMOUNT"].ToString();
                                RAW_MET_COST6 = rdr["FREIGHT_AMOUNT"].ToString();
                                GrandTotal = rdr["TOTAL_NET_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(rdr["TOTAL_NET_AMOUNT"]) : 0;
                                TotalTaxAmt = rdr["TOTAL_TAX_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(rdr["TOTAL_TAX_AMOUNT"]) : 0;
                                subTotal = rdr["TOTAL_PRICE_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr["TOTAL_PRICE_AMT"]) : 0; ; // assuming TOTAL_PRICE is line total before tax
                                string noteType = rdr["NOTE_TYPE"].ToString(); // e.g., "CREDIT - Purchase"
                                CompName = rdr["COMP_NAME"].ToString();
                                cndnCreatedDate = Convert.ToDateTime(rdr["TIME_STAMP"]).ToString("yyyy-MM-dd HH:mm:ss.fff");
                                if (noteType.Contains("CREDIT"))
                                {
                                    MainHeading = "CREDIT NOTE";
                                    subHeading = "Credit Note No:";
                                    subHeadingDate = "Credit Note Date:";
                                }
                                else
                                {
                                    MainHeading = "DEBIT NOTE";
                                    subHeading = "Debit Note No:";
                                    subHeadingDate = "Debit Note Date:";
                                }
                            }
                        }
                    }

                    // ---- Customer details from CUSTOMER_MASTER (same DB) ----
                    //    string qry1 = @"
                    //SELECT COMP_NAME, ADDRESS_1, ADDRESS_2, ADDRESS_3, ADDRESS_4,
                    //       RANGE, DIVISION, COMMISSIONARATE, TNGST_NO, TERMS_CONDITIONS
                    //FROM CUSTOMER_MASTER WHERE COMP_NAME = @compId";

                    //    using (SqlCommand cmd = new SqlCommand(qry1, conn))
                    //    {
                    //        cmd.Parameters.AddWithValue("@compId", CompName);
                    //        using (SqlDataReader rdr1 = cmd.ExecuteReader())
                    //        {
                    //            if (rdr1.Read())
                    //            {
                    //                noc1 = rdr1["COMP_NAME"].ToString();
                    //                Address1 = rdr1["ADDRESS_1"].ToString();
                    //                Address2 = rdr1["ADDRESS_2"].ToString();
                    //                Address3 = rdr1["ADDRESS_3"].ToString() + " " + rdr1["ADDRESS_4"].ToString();
                    //                Range = rdr1["RANGE"] != DBNull.Value ? rdr1["RANGE"].ToString() : "";
                    //                Division = rdr1["DIVISION"] != DBNull.Value ? rdr1["DIVISION"].ToString() : "";
                    //                Commissionerate = rdr1["COMMISSIONARATE"] != DBNull.Value ? rdr1["COMMISSIONARATE"].ToString() : "";
                    //                Gstin = rdr1["TNGST_NO"] != DBNull.Value ? rdr1["TNGST_NO"].ToString() : "";
                    //                string TermsConditions = rdr1["TERMS_CONDITIONS"] != DBNull.Value ? rdr1["TERMS_CONDITIONS"].ToString() : "";
                    //                // TermsConditions can be assigned to EX30 or another variable if needed
                    //            }
                    //        }
                    //    }



                    string qry1 = "";

                    if (transType == "Purchase")
                    {
                        qry1 = @"
    SELECT COMP_NAME, ADDRESS_1, ADDRESS_2, ADDRESS_3, ADDRESS_4,
           RANGE, DIVISION, COMMISSIONARATE, TNGST_NO, TERMS_CONDITIONS
    FROM CUSTOMER_MASTER 
    WHERE COMP_NAME = @compId";
                    }
                    else
                    {
                        qry1 = @"
    SELECT CLIENT_NAME AS COMP_NAME, ADDRESS_1, ADDRESS_2, ADDRESS_3, ADDRESS_4,
           RANGE, DIVISION, COMMISSIONARATE, TNGST_NO, '' AS TERMS_CONDITIONS
    FROM [CLIENT_MASTER]
    WHERE CLIENT_NAME = @compId";
                    }

                    using (SqlCommand cmd = new SqlCommand(qry1, conn))
                    {
                        cmd.Parameters.AddWithValue("@compId", CompName);

                        using (SqlDataReader rdr1 = cmd.ExecuteReader())
                        {
                            if (rdr1.Read())
                            {
                                noc1 = rdr1["COMP_NAME"].ToString();
                                Address1 = rdr1["ADDRESS_1"].ToString();
                                Address2 = rdr1["ADDRESS_2"].ToString();
                                Address3 = rdr1["ADDRESS_3"].ToString() + " " + rdr1["ADDRESS_4"].ToString();

                                Range = rdr1["RANGE"] != DBNull.Value ? rdr1["RANGE"].ToString() : "";
                                Division = rdr1["DIVISION"] != DBNull.Value ? rdr1["DIVISION"].ToString() : "";
                                Commissionerate = rdr1["COMMISSIONARATE"] != DBNull.Value ? rdr1["COMMISSIONARATE"].ToString() : "";
                                Gstin = rdr1["TNGST_NO"] != DBNull.Value ? rdr1["TNGST_NO"].ToString() : "";

                                string TermsConditions = rdr1["TERMS_CONDITIONS"] != DBNull.Value
                                                         ? rdr1["TERMS_CONDITIONS"].ToString()
                                                         : "";
                            }
                        }
                    }

                    // ---- Details from DB_CR_NOTE_DETAILS ----
                    string qry2 = @"
                SELECT PART_NO, PART_NAME, DESCRIPTION, HSN_CODE, UOM, QTY, NEW_RATE,
                       SGST_PER, CGST_PER, IGST_PER, SGST_RATE, CGST_RATE, IGST_RATE,
                       TOTAL_PRICE, TOTAL_TAX_AMOUNT, TOTAL_AMOUNT,INV_NO
                FROM DB_CR_NOTE_DETAILS WHERE DB_CR_NO = @pono";

                    using (SqlCommand cmd = new SqlCommand(qry2, conn))
                    {
                        cmd.Parameters.AddWithValue("@pono", pono);
                        using (SqlDataReader rdr2 = cmd.ExecuteReader())
                        {
                            int serialNumber = 1;
                            while (rdr2.Read())
                            {
                                int serialno = serialNumber++;

                                MaterialCode = rdr2["PART_NO"].ToString();
                                Description = rdr2["PART_NAME"].ToString();
                                HSNCode = rdr2["HSN_CODE"].ToString();
                                UOM = rdr2["UOM"].ToString();
                                Quantity = rdr2["QTY"].ToString();
                                RAW_MET_COST9 = "IND"; // Currency indicator – set based on your logic

                                Sgstper = Convert.ToDecimal(rdr2["SGST_PER"]);
                                SgstRate = Convert.ToDecimal(rdr2["SGST_RATE"]);
                                Cgstper = Convert.ToDecimal(rdr2["CGST_PER"]);
                                CgstRate = Convert.ToDecimal(rdr2["CGST_RATE"]);
                                Igstper = Convert.ToDecimal(rdr2["IGST_PER"]);
                                IgstRate = Convert.ToDecimal(rdr2["IGST_RATE"]);

                                // InvoiceNo not in details, maybe from header or leave blank
                                InvoiceNo = rdr2["INV_NO"].ToString();

                                // TaxAmount – already have TOTAL_TAX_AMOUNT
                                // TaxAmount = rdr2["TOTAL_TAX_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(rdr2["TOTAL_TAX_AMOUNT"]) : 0;

                                // Amount calculations – use TOTAL_PRICE, TOTAL_AMOUNT etc.
                                amount = rdr2["TOTAL_PRICE"] != DBNull.Value ? Convert.ToDecimal(rdr2["TOTAL_PRICE"]) : 0;
                            
                        

                                // Rate formatting based on currency (RAW_MET_COST9)
                                if (RAW_MET_COST9 == "IND")
                                {
                                    Rate = Convert.ToDecimal(rdr2["NEW_RATE"]).ToString("F2");
                                    AmountInwords = ""; // You may need to generate words separately
                                }
                                else if (RAW_MET_COST9 == "USD")
                                {
                                    Rate = Convert.ToDecimal(rdr2["NEW_RATE"]).ToString("F2");
                                    AmountInwords = ""; // Customize as needed
                                }
                                // Add other currency conditions if required

                                // The following fields are from header or other sources – set defaults
                                STUFF_QTY1 = ""; STUFF_QTY2 = ""; STUFF_QTY3 = ""; STUFF_QTY4 = ""; STUFF_QTY5 = "";
                                STUFF_QTY6 = ""; STUFF_QTY7 = ""; STUFF_QTY8 = ""; STUFF_QTY9 = ""; STUFF_QTY10 = "";
                                RAW_MET_COST1 = ""; RAW_MET_COST2 = ""; RAW_MET_COST3 = ""; RAW_MET_COST4 = "";
                                RAW_MET_COST7 = ""; RAW_MET_COST8 = "";
                                noc3 = ""; noc4 = ""; noc5 = ""; noc6 = "";


                                string fullAddress = "";
                                string flatNo = "";
                                string stAndLm = "";
                                string vlgAndDist = "";
                                string gstNo = "";

                                //string qry3 = "SELECT *, CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS FROM PLANT_MASTER;";
                                string qry3 = $@"SELECT TOP 1 *, CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS
                                    FROM PLANT_MASTER
                                    ORDER BY
                                        CASE
                                            WHEN CREATED_ON <= '{cndnCreatedDate}' THEN 0
                                            ELSE 1
                                        END,
                                        CASE
                                            WHEN CREATED_ON <= '{cndnCreatedDate}' THEN CREATED_ON
                                        END DESC,
                                        CASE
                                            WHEN CREATED_ON > '{cndnCreatedDate}' THEN CREATED_ON
                                        END ASC;";
                                SqlDataReader rdr3 = Utilities.executeQuery(qry3);
                                while (rdr3.Read())
                                {
                                    fullAddress = rdr3["ADDRESS"].ToString().Trim();
                                    flatNo = $"Flat No: {rdr3["FLAT_NO"].ToString().Trim()}";
                                    stAndLm = $"Street: {rdr3["STREET"].ToString().Trim()}, Landmark: {rdr3["LANDMARK"].ToString().Trim()}";
                                    vlgAndDist = $"Village: {rdr3["VILLAGE"].ToString().Trim()}, District: {rdr3["DISTRICT"].ToString().Trim()}, PIN Code: {rdr3["PIN_CODE"].ToString().Trim()}";
                                    gstNo = $"GST: {rdr3["GST_NO"].ToString().Trim()}";
                                }
                                rdr3.Close();

                                // Add row to InvoiceTable (adjust column order as per your Add call)
                                InvoiceTable.Rows.Add(
                                    VendorCode, Address1, Address2, Address3,
                                    PoNo, PoDate, Quot, DepartmentName,
                                    Range, Division, Commissionerate, Gstin,
                                    serialno.ToString().Trim(), MaterialCode, Description, HSNCode, UOM,
                                    Quantity, Rate, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate,
                                    discount, amount, subTotal, TotalTaxAmt, GrandTotal, AmountInwords, "", noc1, noc2,
                                    STUFF_QTY1, STUFF_QTY2, STUFF_QTY3, STUFF_QTY4, STUFF_QTY5,
                                    STUFF_QTY6, STUFF_QTY7, STUFF_QTY8, STUFF_QTY9, STUFF_QTY10,
                                    RAW_MET_COST1, RAW_MET_COST2, RAW_MET_COST3, RAW_MET_COST4,
                                    RAW_MET_COST5, RAW_MET_COST6, RAW_MET_COST7, RAW_MET_COST8,
                                    noc3, noc4, noc5, noc6, Gstin, validityDate, InvoiceNo,
                                    MainHeading, subHeading, subHeadingDate, fullAddress, flatNo, stAndLm, vlgAndDist, gstNo
                                );
                            }
                        }
                    }
                } // connection closed

                // Continue with PDF generation (unchanged)
                List<DataTable> tables = new List<DataTable>();
                for (int i = 0; i < InvoiceTable.Rows.Count; i += 8)
                {
                    DataTable chunkTable = InvoiceTable.Clone();
                    int upperBound = Math.Min(i + 8, InvoiceTable.Rows.Count);
                    for (int j = i; j < upperBound; j++)
                        chunkTable.ImportRow(InvoiceTable.Rows[j]);
                    tables.Add(chunkTable);
                }

                List<byte[]> pdfPages = new List<byte[]>();
                foreach (DataTable table in tables)
                {
                    ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", table.Copy());
                    ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/PO - Copy.rdlc");
                    ReportViewer1.LocalReport.DataSources.Clear();
                    ReportViewer1.LocalReport.DataSources.Add(datasource1);
                    bool isLastPage = (tables.IndexOf(table) == tables.Count - 1);
                    ReportParameter param = new ReportParameter("IsLastPoPage", isLastPage.ToString());
                    ReportViewer1.LocalReport.SetParameters(param);
                    ReportViewer1.LocalReport.Refresh();
                    string mimeType, encoding, extension;
                    string[] streamids;
                    Microsoft.Reporting.WebForms.Warning[] warnings;
                    byte[] singlePdf = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);
                    pdfPages.Add(singlePdf);
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    Document document = new Document();
                    PdfCopy copy = new PdfCopy(document, ms);
                    document.Open();

                    for (int copyCount = 0; copyCount < 1; copyCount++)
                    {
                        foreach (byte[] pdf in pdfPages)
                        {
                            PdfReader reader = new PdfReader(pdf);
                            for (int j = 1; j <= reader.NumberOfPages; j++)
                                copy.AddPage(copy.GetImportedPage(reader, j));
                            reader.Close();
                        }
                    }
                    document.Close();
                    byte[] finalPdf = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=CREDIT&DEBIT MANUAL.pdf");
                    Response.BinaryWrite(finalPdf);
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        public void budget()
        {
            string currentmonth = DateTime.Now.ToString("MMM");

            if (currentmonth == "Jan")
            {
                string totalbudget_qry = "SELECT JAN_PLAN,JAN_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["JAN_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Feb")
            {
                string totalbudget_qry = "SELECT FEB_PLAN,FEB_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["FEB_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Mar")
            {
                string totalbudget_qry = "SELECT MAR_PLAN,MAR_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["MAR_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Apr")
            {
                string totalbudget_qry = "SELECT APRIL_PLAN,APRIL_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["APRIL_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "May")
            {
                string totalbudget_qry = "SELECT MAY_PLAN,MAY_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["MAY_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Jun")
            {
                string totalbudget_qry = "SELECT JUNE_PLAN,JUNE_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["JUNE_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Jul")
            {
                string totalbudget_qry = "SELECT JULY_PLAN,JULY_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["JULY_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Aug")
            {
                string totalbudget_qry = "SELECT AUG_PLAN,AUG_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["AUG_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Sep")
            {
                string totalbudget_qry = "SELECT SEP_PLAN,SEP_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["SEP_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Oct")
            {
                string totalbudget_qry = "SELECT OCT_PLAN,OCT_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["OCT_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Nov")
            {
                string totalbudget_qry = "SELECT NOV_PLAN,NOV_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["NOV_ACTUAL"].ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Dec")
            {
                string totalbudget_qry = "SELECT DEC_PLAN,DEC_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + lbldiv.Text + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lbusedbudget.Text = reader["DEC_ACTUAL"].ToString();

                        }
                        sqlcon.Close();
                    }
                }
            }
        }

        protected void clear_Click(object sender, EventArgs e)
        {
            clears();
        }

        protected void btn_clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("CREDIT_DEBIT_MANUAL.aspx");
        }

        private DataTable CreateGridTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PART_NO");
            dt.Columns.Add("PART_NAME");
            dt.Columns.Add("UOM");
            dt.Columns.Add("CHAPTER_HEADING");
            dt.Columns.Add("RATE");
            dt.Columns.Add("STUFF_QTY");
            dt.Columns.Add("INVOICE_NO");
            dt.Columns.Add("INVOICE_DATE");
            return dt;
        }

        protected void Add_Click(object sender, EventArgs e)
        {
            // Get selected Part ID
            //int selectedId = Convert.ToInt32(ddlpartno.SelectedValue);
            Validationtextox();
            if (ddlcomid.SelectedItem.Text.Trim() == "Select Company Id/Name")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Company Name/Id";
                ddlcomid.Focus();
                return;
            }
            else if (ddlpotype.SelectedItem.Text.Trim() == "Select Manual Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Credir or Debit Type";
                ddlpotype.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtInvoiceNo.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice Number ";
                txtInvoiceNo.Focus();  // Corrected from txtprno.Focus()
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtInvoiceDate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice Date ";
                txtInvoiceDate.Focus();
                return;
            }
            // Validate tax type
            if (ddltax.SelectedItem.Text.Trim() == "Tax Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Tax Type";
                ddltax.Focus();
                return;
            }
            string selectedId = ddlpartno.SelectedValue;
            string enteredRate = txtrate.Text.Trim();
            if (string.IsNullOrEmpty(enteredRate))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please enter Rate";
                txtrate.Focus();
                return;
            }
            // Fetch part data
            DataTable partData = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT PART_NO, PART_NAME, UOM, CHAPTER_HEADING, BASIC FROM PART_MASTER WHERE PART_NO = @ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", selectedId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(partData);
            }
            if (partData.Rows.Count == 0)
            {
                lbalert.Visible = true;
                lbalert.Text = Alerts.Notfound;
                gvDetails.Visible = false;
                return;
            }
            decimal rate = Convert.ToDecimal(enteredRate);
            // Get part details
            DataRow partRow = partData.Rows[0];
            string partNo = partRow["PART_NO"].ToString();
            string partName = partRow["PART_NAME"].ToString();
            string uom = partRow["UOM"].ToString();
            string chapterHeading = partRow["CHAPTER_HEADING"].ToString();
            // Check for duplicates in the existing GridView data
            DataTable gvData = ViewState["PartList"] as DataTable;
            if (gvData != null)
            {
                foreach (DataRow row in gvData.Rows)
                {
                    if (row["PART_NO"].ToString() == partNo && row["PART_NAME"].ToString() == partName)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "This Part Number and Part Name combination is already added.";
                        return; // Exit if duplicate is found
                    }
                }
            }
            // Add quantity to row
            string qty = txtqty.Text.Trim();
            if (string.IsNullOrEmpty(qty))
                qty = "0";
            if (qty == "0")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Qty > 0";
                return;
            }
            // Save or append to ViewState
            if (gvData == null)
            {
                gvData = CreateGridTable();
            }
            // Create new row with the defined structure
            DataRow newRow = gvData.NewRow();
            newRow["PART_NO"] = partNo;
            newRow["PART_NAME"] = partName;
            newRow["UOM"] = uom;
            newRow["CHAPTER_HEADING"] = chapterHeading;
            newRow["RATE"] = rate;
            newRow["STUFF_QTY"] = qty;
            newRow["INVOICE_NO"] = txtInvoiceNo.Text.Trim();
            newRow["INVOICE_DATE"] = txtInvoiceDate.Text.Trim();
            gvData.Rows.Add(newRow);
            ViewState["PartList"] = gvData;
            // Bind to GridView
            gvDetails.DataSource = gvData;
            gvDetails.DataBind();
            gvDetails.Visible = true;
            savePrint.Visible = true;
            ddlcomid.Enabled = false;
            // Clear inputs
            txtqty.Text = "";
        }


        private string GetPartNameById(int id)
        {
            using (SqlConnection con = new SqlConnection("your_connection_string"))
            using (SqlCommand cmd = new SqlCommand("SELECT PART_NAME FROM PartMaster WHERE ID = @ID", con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                return cmd.ExecuteScalar()?.ToString() ?? "";
            }
        }

    }
}

