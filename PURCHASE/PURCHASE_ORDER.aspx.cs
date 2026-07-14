using HSMI_E2MS;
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
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Controls.Primitives;
using static IERP.PURCHASEREQ;
using iTextSharp.text;
namespace IERP
{
    public partial class PURCHASE_ORDER : System.Web.UI.Page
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
                potype(); //dropdown po type
                //taxtype();//dropdown tax type
                budget();
                depart(); // department
                currency();
                LoadPartNumbers();
                //part();
                //txtexpirydate.Text = DateTime.Now.AddMonths(3).ToString("dd-MM-yyyy");
                txtexpirydate.Text = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd");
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
            string permission = arr[41];
            if (permission == "2")
            {
                btn_Add.Visible = true;
                savePrint.Visible = true;
            }
            else
            {
                btn_Add.Visible = false;
                savePrint.Visible = false;
            }
        }


        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the PO_STATUS for this row
                string status = DataBinder.Eval(e.Row.DataItem, "PO_STATUS")?.ToString();

                // Get the Reprint button from the Action cell
                var actionCell = e.Row.Cells[e.Row.Cells.Count - 1];
                LinkButton rePrintButton = actionCell.Controls.OfType<LinkButton>()
                    .FirstOrDefault(lb => lb.CommandName == "Reprint");

                if (rePrintButton != null)
                {
                    // Show only for 'Open' or 'Deactivated' status
                    if (status == "Open")
                    {
                        rePrintButton.Visible = true;
                    }
                    else
                    {
                        rePrintButton.Visible = false;
                    }
                }

                string status1 = e.Row.Cells[GetColumnIndexByHeaderText("STATUS")].Text.Trim();

                if (status1.Equals("CANCEL", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.Cells[GetColumnIndexByHeaderText("STATUS")].Text = "Closed";
                }
                else if (status1.Equals("Deactivated", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.Cells[GetColumnIndexByHeaderText("STATUS")].Text = "Rejected";
                }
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


        private void DetailGrid()
        {
            con.Open();
                //SqlCommand cmd = new SqlCommand(" SELECT  * FROM PURCHASE_ORDER  WHERE PO_DEPARTMENT='"+ lbldep.Text + "' AND PO_STATUS='OPEN' ORDER BY ID DESC ; ", con);
            SqlCommand cmd = new SqlCommand(" SELECT  * FROM PURCHASE_ORDER ORDER BY ID DESC ; ", con);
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

        public void clears()
        {
            txtprno.Text = "";
            ddlcomid.SelectedIndex= 0; 
            ddlpotype.SelectedIndex = 0;
            ddltax.SelectedIndex = 0;
            txtexpirydate.Text = "";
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
            txtexpirydate.Text = "";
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

        public void depart()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,DEPT_NAME   from DEPARTMENT_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddldep.DataSource = dt2;
            ddldep.DataBind();
            con.Close();
        }

        public void potype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,PO_TYPE  from TYPES_DETAIL WHERE  PO_TYPE IS NOT NULL ", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlpotype.DataSource = dt2;
            ddlpotype.DataBind();
            con.Close();
        }
        //public void taxtype()
        //{
        //    con.Open();
        //    SqlCommand com2 = new SqlCommand("select  ID,TAX_TYPE  from TAX_MASTER", con);
        //    // table name   
        //    SqlDataAdapter sda2 = new SqlDataAdapter(com2);
        //    DataTable dt2 = new DataTable();
        //    sda2.Fill(dt2);
        //    ddltax.DataSource = dt2;
        //    ddltax.DataBind();
        //    con.Close();
        //}

        //public void part()
        //{
        //    con.Open();
        //    SqlCommand com2 = new SqlCommand("select  ID,(PART_NO + ' | ' + PART_NAME) as PART_NO from PART_MASTER", con);
        //    // table name   
        //    SqlDataAdapter sda2 = new SqlDataAdapter(com2);
        //    DataTable dt2 = new DataTable();
        //    sda2.Fill(dt2);
        //    ddlpartno.DataSource = dt2;
        //    ddlpartno.DataBind();
        //    con.Close();
        //}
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
            ddlcomid7.DataSource = dt2;
            ddlcomid7.DataBind();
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

                        ddlpartno.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Part No", "0"));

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

                        // 🔥 Now safely load TAX TYPE
                        if (!string.IsNullOrEmpty(hsnCode))
                        {
                            LoadTaxTypeByHSN(hsnCode);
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
            else
            {
                txtuom.Text = "";
                txtrate.Text = "";
                txthsncode.Text = "";
                ddltax.Items.Clear();
                ddltax.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
            }
        }

        public void LoadTaxTypeByHSN(string hsnCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT ID, HSN_CODE,TAX_TYPE, sgst, cgst, igst FROM TAX_MASTER WHERE HSN_CODE = @HSN", con);
        

                cmd.Parameters.AddWithValue("@HSN", hsnCode);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Clear old items
                ddltax.Items.Clear();
                ddltax.Items.Add(new System.Web.UI.WebControls.ListItem("Tax Type", "0"));

                ddltax.DataSource = dt;
                ddltax.DataTextField = "TAX_TYPE";
                ddltax.DataValueField = "ID";
                ddltax.DataBind();

                if (dt.Rows.Count > 0)
                {
                    // Auto-select first tax type
                    ddltax.SelectedValue = dt.Rows[0]["ID"].ToString();

                    // 🔥 DIRECTLY STORE SGST/CGST/IGST HERE itself
                    ViewState["sgst"] = dt.Rows[0]["sgst"].ToString();
                    ViewState["cgst"] = dt.Rows[0]["cgst"].ToString();
                    ViewState["igst"] = dt.Rows[0]["igst"].ToString();
                }

                // Read-only
                if (dt.Rows.Count > 1)
                {
                    // More than one tax type → user should select
                    ddltax.Enabled = true;
                }
                else
                {
                    // Only one tax type → lock dropdown
                    //ddltax.Enabled = false;
                    ddltax.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }






        protected void ddltax_SelectedIndexChanged(object sender, EventArgs e)
        {
            string taxtype = ddltax.SelectedItem.Text;
            string hsncode = txthsncode.Text;
            if (taxtype != "0")
            {
                string query = "SELECT [sgst],[cgst],[igst] FROM [TAX_MASTER] WHERE [TAX_TYPE]='"
                 + taxtype + "' AND [HSN_CODE]='" + hsncode + "'";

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
            else if (ddlpotype.SelectedItem.Text.Trim() == "Select PO Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select PO Type";
                ddlpotype.Focus();
                // Uncheck the last checked checkbox
                if (lastCheckedCheckbox != null)
                {
                    lastCheckedCheckbox.Checked = false; // Uncheck the last checked checkbox
                }
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtexpirydate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Expiry Date ";
                txtexpirydate.Focus();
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



        //private string GenerateNextPRNumber(SqlConnection con )
        //{
        //    string lastPONumber = null;
        //    //string query = "SELECT TOP 1 PO_NO FROM PURCHASE_ORDER WHERE PR_TYPE = @Type ORDER BY PO_NO DESC";
        //    string query = "SELECT TOP 1 PO_NO FROM PURCHASE_ORDER ORDER BY PO_NO DESC";

        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        cmd.Parameters.AddWithValue("@Type", prnoser.Text);
        //        object result = cmd.ExecuteScalar();
        //        lastPONumber = result != null ? result.ToString() : null;
        //    }
        //    //string ddlpotype1 = ddlpotype.SelectedValue;

        //    // Determine starting number based on PO type
        //    long startNumber;
        //    switch (prnoser.Text.ToUpper())
        //    {
        //        case "RM":
        //              startNumber = 3300000001;
        //            break;
        //        case "JOB WORK":
        //              startNumber = 3200000001;
        //            break;
        //        case "SERVICE":
        //              startNumber = 3400000001;
        //            break;
        //        default: // REGULAR (or any other type)
        //              startNumber = 3100000001;
        //            break;
        //    }

        //    // Generate the next PO number
        //    if (!string.IsNullOrEmpty(lastPONumber))
        //    {
        //        long lastNumber = long.Parse(lastPONumber);
        //        return (lastNumber + 1).ToString();
        //    }
        //    else
        //    {
        //        return startNumber.ToString(); // Default for the first entry
        //    }
        //}


        private string GenerateNextPRNumber(SqlConnection con)
        {
            string lastPONumber = null;
            string financialYear = GetCurrentFinancialYear(); // e.g., "2526"
            string prefix = "MTRIND-" + financialYear + "-";

            // Get the last PO_NO for this financial year
            string query = "SELECT TOP 1 PO_NO FROM PURCHASE_ORDER WHERE PO_NO LIKE @prefix + '%' ORDER BY PO_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix);
                object result = cmd.ExecuteScalar();
                lastPONumber = result != null ? result.ToString() : null;
            }

            long startNumber = 1; // first sequence starts from 00000001
            long nextNumber = startNumber;

            if (!string.IsNullOrEmpty(lastPONumber))
            {
                // Extract the last 8 digits after the last dash
                string[] parts = lastPONumber.Split('-');
                if (parts.Length == 3 && long.TryParse(parts[2], out long lastSeq))
                {
                    nextNumber = lastSeq + 1;
                }
            }

            // Format the sequence number to 8 digits padded with zeros
            string newNumber = nextNumber.ToString("D8");

            // Combine everything
            return prefix + newNumber;
        }

        // Helper method to calculate the current financial year
        private string GetCurrentFinancialYear()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            int endYear = startYear + 1;
            return (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
        }



        protected void savePrint_Click(object sender, EventArgs e)
        {
            Validationtextox();

            if(ddldep.SelectedItem.Text == "Select Department")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Departmet";
                return;
            }
            if (ddlcomid7.SelectedItem.Text == "Select Supplier Id/Name")
            {
                lbalert.Visible = true;
                lbalert.Text = "Select Delivery Supplier Id/Name";
                return;
            }


            if (lbalert.Visible)
            {
                return;
            }
            decimal sgsttotal = 0;
            decimal cgsttotal = 0;
            decimal igsttotal = 0;
            decimal total = 0;
            decimal frightamt = 0;
            decimal pkgamt = 0;
            decimal dynvalue = 0;

            bool isAnyCheckboxChecked = false;
            if (gvDetails.Rows.Count == 0)
            {
                lbalert.Visible = true;
                //lbalert.Text = "Please Click the Search Button To Show Details";
                lbalert.Text = "Please Click the Add Button To Show Details";
                return;
            }
            string compName = "";
            string compId = "";

            string delivery = ddlcomid7.SelectedItem.Text;

            if (delivery.Contains("|"))
            {
                string[] str7 = delivery.Split('|');

                compName = str7[0].Trim();   // company name
                compId = str7[1].Trim();     // company id

            }
            else
            {
                compName = delivery.Trim();
                compId = "";
            }
            foreach (GridViewRow gvrow in gvDetails.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chkSelect");
                if (chk != null && chk.Checked)
                {
                    isAnyCheckboxChecked = true;
                    // Access the specific cell value for the current row
                    //TextBox txtamt = gvrow.Cells[10].FindControl("txtamt") as TextBox;
                    //TextBox sgsttxtamt = gvrow.Cells[12].FindControl("txtsgstamt") as TextBox;
                    //TextBox cgsttxtamt = gvrow.Cells[14].FindControl("txtcgstamt") as TextBox;
                    //TextBox igsttxtamt = gvrow.Cells[16].FindControl("txtigstamt") as TextBox;
                    //TextBox prtype = gvrow.Cells[5].FindControl("txtprtype") as TextBox;

                    TextBox txtamt = gvrow.FindControl("txtamt") as TextBox;
                    TextBox sgsttxtamt = gvrow.FindControl("txtsgstamt") as TextBox;
                    TextBox cgsttxtamt = gvrow.FindControl("txtcgstamt") as TextBox;
                    TextBox igsttxtamt = gvrow.FindControl("txtigstamt") as TextBox;

                    //Commented no PR
                    //TextBox prtype = gvrow.FindControl("txtprtype") as TextBox;

                    //prnoser.Text = prtype.Text;


                    //if (prtype != null)
                    //{
                    //    prtypes = prtype.Text; // Assign the TextBox value to the static variable
                    //}
                    //else
                    //{
                    //    // Handle the case where the TextBox is not found
                    //    prtypes = string.Empty; // Or any default value you want
                    //}

                    total += Convert.ToDecimal(txtamt.Text);
                    sgsttotal += Convert.ToDecimal(sgsttxtamt.Text);
                    cgsttotal += Convert.ToDecimal(cgsttxtamt.Text);
                    igsttotal += Convert.ToDecimal(igsttxtamt.Text);
                }
            }
            if (!isAnyCheckboxChecked)
            {
                // Show an alert if no checkbox is selected
                lbalert.Visible = true; // Assuming you have a label for alerts
                lbalert.Text = "Please select at least one checkbox.";
                return;
            }
            frightamt = Convert.ToDecimal(txtfreamt.Text);pkgamt = Convert.ToDecimal(txtpkgamt.Text);dynvalue = Convert.ToDecimal(txtdynvalue.Text);

            total = frightamt + pkgamt + dynvalue + total;
            decimal tot = Convert.ToDecimal(total.ToString());
            decimal sgsttot = Convert.ToDecimal(sgsttotal.ToString());
            decimal cgsttot = Convert.ToDecimal(cgsttotal.ToString());
            decimal igsttot = Convert.ToDecimal(igsttotal.ToString());
            decimal totaltax = sgsttotal + cgsttotal + igsttotal;
            decimal net_amt = totaltax + tot;

            // Convert to strings with 2 decimal places for display
            decimal totals = Convert.ToDecimal(total.ToString());
            string totaltaxStr = totaltax.ToString("F8");
            string net_amtStr1 = net_amt.ToString("F8");
            string net_amtStr = net_amt.ToString("F8");

            string invoicewords = ConvertAmountToWords(net_amt);
            con.Open();
            string autopo = GenerateNextPRNumber(con);
            con.Close();
            //string statuss = "open";
            string statuss = "WFA";


            string curcoun = ""; string cursym = "";

                 String[] str = ddlcur.SelectedItem.ToString().Split('|');
            curcoun = str[0].Trim(); //COUNTRY
            cursym = str[1].Trim(); //SYMBOL 

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                //string query = "INSERT INTO PURCHASE_ORDER (PO_NO,PO_DATE,PR_NO,PR_TYPE,PO_TYPE,PO_COMPANYID,PO_COMPANYNAME,PO_EXPIRYDATE,PO_DEPARTMENT,PO_DIVISION,PO_TAXTYPE,PO_CGST_AMT,PO_SGST_AMT,PO_IGST_AMT,PO_TAX_AMT,PO_TOTAL_AMT,PO_NET_AMT,PO_TOTAL_AMOUNT_WORDS,PO_STATUS,PO_USERSTAMP,PO_TIMESTAMP,PO_CREATEDBY,PO_REMARKS,PRICE_BASIC,PLACE_DELIVERY,CGST,SGST,IGST,INSURANCE,WARRANTY,MAT_CERTIFICATE,DELIVERY,DISPATCH_MODE,PAYMENT_TERMS,INSPECTION,LOADING_CHARGES,QTY_VAR,PKG_FORWARDING,FREIGHT,REFERENCE_NO,DEP_BRIEF,CURSYM,CURVALUE,FREIGHT_VALUE,PACKAGE_VALUE,DYN_NAME,DYN_VALUE) " +
                //               "VALUES (@PONO, @PO_DATE,@PR_NO,@PR_TYPE,@PO_TYPE, @COMPANYID,@COMPANYNAME,@EXPIRYDATE,@DEPARTMENT,@DIVISION,@TAXTYPE,@CGST_AMT,@SGST_AMT,@IGST_AMT,@TAX_AMT,@TOTAL_AMT,@NET_AMT,@WORDS,@STATUS,@USERSTAMP,@TIMESTAMP,@CREATEDBY,@remark,@PRICE_BASIC,@PLACE_DELIVERY,@CGST,@SGST,@IGST,@INSURANCE,@WARRANTY,@MAT_CERTIFICATE,@DELIVERY,@DISPATCH_MODE,@PAYMENT_TERMS,@INSPECTION,@LOADING_CHARGES,@QTY_VAR,@PKG_FORWARDING,@FREIGHT,@REFERENCE_NO,@DEP_BRIEF,@CURSYM,@CURVALUE,@FREIGHT_AMT,@PKG_AMT,@DYN_NAME,@DYN_AMT)";

                string query = "INSERT INTO PURCHASE_ORDER (PO_NO,PO_DATE,PO_TYPE,PO_COMPANYID,PO_COMPANYNAME,PO_EXPIRYDATE,PO_DEPARTMENT,PO_DIVISION,PO_TAXTYPE,PO_CGST_AMT,PO_SGST_AMT,PO_IGST_AMT,PO_TAX_AMT,PO_TOTAL_AMT,PO_NET_AMT,PO_TOTAL_AMOUNT_WORDS,PO_STATUS,PO_USERSTAMP,PO_TIMESTAMP,PO_CREATEDBY,PO_REMARKS,PRICE_BASIC,PLACE_DELIVERY,CGST,SGST,IGST,INSURANCE,WARRANTY,MAT_CERTIFICATE,DELIVERY,DISPATCH_MODE,PAYMENT_TERMS,INSPECTION,LOADING_CHARGES,QTY_VAR,PKG_FORWARDING,FREIGHT,REFERENCE_NO,DEP_BRIEF,CURSYM,CURVALUE,FREIGHT_VALUE,PACKAGE_VALUE,DYN_NAME,DYN_VALUE,PO_DEL_COMPANYID,PO_DEL_COMPANYNAME,PO_TERMS_COND) " +
                               "VALUES (@PONO, @PO_DATE,@PO_TYPE, @COMPANYID,@COMPANYNAME,@EXPIRYDATE,@DEPARTMENT,@DIVISION,@TAXTYPE,@CGST_AMT,@SGST_AMT,@IGST_AMT,@TAX_AMT,@TOTAL_AMT,@NET_AMT,@WORDS,@STATUS,@USERSTAMP,@TIMESTAMP,@CREATEDBY,@remark,@PRICE_BASIC,@PLACE_DELIVERY,@CGST,@SGST,@IGST,@INSURANCE,@WARRANTY,@MAT_CERTIFICATE,@DELIVERY,@DISPATCH_MODE,@PAYMENT_TERMS,@INSPECTION,@LOADING_CHARGES,@QTY_VAR,@PKG_FORWARDING,@FREIGHT,@REFERENCE_NO,@DEP_BRIEF,@CURSYM,@CURVALUE,@FREIGHT_AMT,@PKG_AMT,@DYN_NAME,@DYN_AMT,@PO_DEL_COMPANYID,@PO_DEL_COMPANYNAME,@PO_TERMS_COND)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PONO", autopo);
                    cmd.Parameters.AddWithValue("@PO_DATE", DateTime.Now.ToString("yyyy-MM-dd H:mm:ss:fff"));
                    //cmd.Parameters.AddWithValue("@PR_NO", txtprno.Text);
                    //cmd.Parameters.AddWithValue("@PR_TYPE", prtypes);
                    cmd.Parameters.AddWithValue("@PO_TYPE", ddlpotype.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@COMPANYID", lblcomid.Text);
                    cmd.Parameters.AddWithValue("@COMPANYNAME", lblcomname.Text);


                    DateTime expiryDate;
                    string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" };

                    if (DateTime.TryParseExact(txtexpirydate.Text, formats,
                                               System.Globalization.CultureInfo.InvariantCulture,
                                               System.Globalization.DateTimeStyles.None,
                                               out expiryDate))
                    {
                        cmd.Parameters.AddWithValue("@EXPIRYDATE", expiryDate);  // Pass DateTime directly
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EXPIRYDATE", DBNull.Value);
                    }



                    cmd.Parameters.AddWithValue("@DEPARTMENT", lbldep.Text);
                    cmd.Parameters.AddWithValue("@DIVISION", lbldiv.Text);
                    cmd.Parameters.AddWithValue("@TAXTYPE", ddltax.SelectedItem.Text);
                    //cmd.Parameters.AddWithValue("@CGST_AMT", cgsttot);
                    //cmd.Parameters.AddWithValue("@SGST_AMT", sgsttot);
                    //cmd.Parameters.AddWithValue("@IGST_AMT", igsttot);
                    //cmd.Parameters.AddWithValue("@TAX_AMT", totaltaxStr);
                    //cmd.Parameters.AddWithValue("@TOTAL_AMT", totals);
                    //cmd.Parameters.AddWithValue("@NET_AMT", net_amtStr);
                    cmd.Parameters.Add("@CGST_AMT", SqlDbType.Decimal).Value = SafeDecimal(cgsttot);
                    cmd.Parameters.Add("@SGST_AMT", SqlDbType.Decimal).Value = SafeDecimal(sgsttot);
                    cmd.Parameters.Add("@IGST_AMT", SqlDbType.Decimal).Value = SafeDecimal(igsttot);
                    cmd.Parameters.Add("@TAX_AMT", SqlDbType.Decimal).Value = SafeDecimal(totaltaxStr);
                    cmd.Parameters.Add("@TOTAL_AMT", SqlDbType.Decimal).Value = SafeDecimal(totals);
                    cmd.Parameters.Add("@NET_AMT", SqlDbType.Decimal).Value = SafeDecimal(net_amtStr);


                    cmd.Parameters.AddWithValue("@WORDS", invoicewords);
                    cmd.Parameters.AddWithValue("@STATUS", statuss);
                    cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                    cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now.ToString("yyyy-MM-dd H:mm:ss:fff"));
                    cmd.Parameters.AddWithValue("@CREATEDBY", lbusername.Text); 
                    cmd.Parameters.AddWithValue("@remark", txtrem.Text);
                    cmd.Parameters.AddWithValue("@PRICE_BASIC", txtpricebasis.Text);
                    cmd.Parameters.AddWithValue("@PLACE_DELIVERY", txtpldeli.Text);
                    cmd.Parameters.AddWithValue("@CGST", txtcgst.Text);
                    cmd.Parameters.AddWithValue("@SGST", txtsgst.Text);
                    cmd.Parameters.AddWithValue("@IGST", txtigst.Text);
                    cmd.Parameters.AddWithValue("@INSURANCE", txtdelivery.Text);
                    cmd.Parameters.AddWithValue("@WARRANTY", txtwarranty.Text);
                    cmd.Parameters.AddWithValue("@MAT_CERTIFICATE", txtmatcertificate.Text);
                    cmd.Parameters.AddWithValue("@DELIVERY", txtdelivery.Text);
                    cmd.Parameters.AddWithValue("@DISPATCH_MODE", txtdesmode.Text);
                    cmd.Parameters.AddWithValue("@PAYMENT_TERMS", txtpayterms.Text);
                    cmd.Parameters.AddWithValue("@INSPECTION", txtinspection.Text);
                    cmd.Parameters.AddWithValue("@LOADING_CHARGES", txtloadingcharge.Text);
                    cmd.Parameters.AddWithValue("@QTY_VAR", txtvariation.Text);

                    cmd.Parameters.AddWithValue("@PKG_FORWARDING", txtpkg.Text);
                    cmd.Parameters.AddWithValue("@FREIGHT", txtfreight.Text);
                    cmd.Parameters.AddWithValue("@REFERENCE_NO", txtrefno.Text);
                    cmd.Parameters.AddWithValue("@DEP_BRIEF", ddldep.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@CURSYM", curcoun);
                    cmd.Parameters.AddWithValue("@CURVALUE", txtcurvalue.Text);


                    cmd.Parameters.AddWithValue("@FREIGHT_AMT", txtfreamt.Text);
                    cmd.Parameters.AddWithValue("@PKG_AMT", txtpkgamt.Text);                   
                    cmd.Parameters.AddWithValue("@DYN_NAME", txtdynname.Text);
                    cmd.Parameters.AddWithValue("@DYN_AMT", txtdynvalue.Text);

                    cmd.Parameters.AddWithValue("@PO_DEL_COMPANYID", compName);
                    cmd.Parameters.AddWithValue("@PO_DEL_COMPANYNAME", compId);
                    cmd.Parameters.AddWithValue("@PO_TERMS_COND", txtTermsConditions.Text);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                foreach (GridViewRow gvrow in gvDetails.Rows)
                {
                    CheckBox chk = (CheckBox)gvrow.FindControl("chkSelect");
                    if (chk != null && chk.Checked)
                    {
                        //string podetails = "INSERT INTO PURCHASE_ORDERDETAILS (PO_NO, PO_DATE, PR_NO, PR_TYPE, PO_TYPE, PO_COMPANYID, PO_COMPANYNAME, PO_DEPARTMENT, PO_DIVISION, PO_PART_NO, PO_PART_NAME, PO_UOM, PO_RATE, PO_QTY, PO_ASS_VALUE, PO_SGST_RATE, PO_CGST_RATE, PO_IGST_RATE, PO_STATUS, PO_USERSTAMP, PO_TIMESTAMP, PO_CREATEDBY,PO_HSNCODE,PO_BALQTY,PO_SGST_PER,PO_CGST_PER,PO_IGST_PER) " +
                        //                   "VALUES (@PONO, @PO_DATE, @PR_NO, @PR_TYPE, @PO_TYPE, @COMPANYID, @COMPANYNAME, @DEPARTMENT, @DIVISION, @PART_NO, @PART_NAME, @UOM, @RATE, @QTY, @ASS_VALUE, @SGST_RATE, @CGST_RATE, @IGST_RATE, @STATUS, @USERSTAMP, @TIMESTAMP, @CREATEDBY,@HSNCODE,@BalQTY,@SGST_PER,@CGST_PER,@IGST_PER)";
                        
                        string podetails = "INSERT INTO PURCHASE_ORDERDETAILS (PO_NO, PO_DATE, PO_TYPE, PO_COMPANYID, PO_COMPANYNAME, PO_DEPARTMENT, PO_DIVISION, PO_PART_NO, PO_PART_NAME, PO_UOM, PO_RATE, PO_QTY, PO_ASS_VALUE, PO_SGST_RATE, PO_CGST_RATE, PO_IGST_RATE, PO_STATUS, PO_USERSTAMP, PO_TIMESTAMP, PO_CREATEDBY,PO_HSNCODE,PO_BALQTY,PO_SGST_PER,PO_CGST_PER,PO_IGST_PER) " +
                                         "VALUES (@PONO, @PO_DATE,  @PO_TYPE, @COMPANYID, @COMPANYNAME, @DEPARTMENT, @DIVISION, @PART_NO, @PART_NAME, @UOM, @RATE, @QTY, @ASS_VALUE, @SGST_RATE, @CGST_RATE, @IGST_RATE, @STATUS, @USERSTAMP, @TIMESTAMP, @CREATEDBY,@HSNCODE,@BalQTY,@SGST_PER,@CGST_PER,@IGST_PER)";

                        SqlCommand cmd = new SqlCommand(podetails, con);

                        cmd.Parameters.AddWithValue("@PONO", autopo);
                        cmd.Parameters.AddWithValue("@PO_DATE", DateTime.Now);
                        //cmd.Parameters.AddWithValue("@PR_NO", txtprno.Text);
                        //cmd.Parameters.AddWithValue("@PR_TYPE", prtypes);
                        cmd.Parameters.AddWithValue("@PO_TYPE", ddlpotype.SelectedItem.Text);
                        cmd.Parameters.AddWithValue("@COMPANYID", lblcomid.Text);
                        cmd.Parameters.AddWithValue("@COMPANYNAME", lblcomname.Text);
                        cmd.Parameters.AddWithValue("@DEPARTMENT", lbldep.Text);
                        cmd.Parameters.AddWithValue("@DIVISION", lbldiv.Text);

                        // Retrieve values from the GridView
                        //string partNo = (gvrow.Cells[2].FindControl("txtPartNo") as TextBox)?.Text.Trim();
                        //string partName = (gvrow.Cells[3].FindControl("txtPartName") as TextBox)?.Text.Trim();
                        //string uom = (gvrow.Cells[5].FindControl("txtUOM") as TextBox)?.Text.Trim();
                        //string hsncode = (gvrow.Cells[6].FindControl("txthsn") as TextBox)?.Text.Trim();
                        //decimal rate = Convert.ToDecimal((gvrow.Cells[8].FindControl("txtRate") as TextBox)?.Text.Trim() ?? "0");
                        //decimal prqty = Convert.ToDecimal((gvrow.Cells[7].FindControl("txtqty") as TextBox)?.Text.Trim() ?? "0");
                        //decimal qty = Convert.ToDecimal((gvrow.Cells[9].FindControl("txtpoqty") as TextBox)?.Text.Trim() ?? "0");
                        //decimal assValue = Convert.ToDecimal((gvrow.Cells[10].FindControl("txtamt") as TextBox)?.Text.Trim() ?? "0");
                        //decimal sgstper = Convert.ToDecimal((gvrow.Cells[11].FindControl("txtsgst") as TextBox)?.Text.Trim() ?? "0");
                        //decimal cgstper = Convert.ToDecimal((gvrow.Cells[13].FindControl("txtcgst") as TextBox)?.Text.Trim() ?? "0");
                        //decimal igstper = Convert.ToDecimal((gvrow.Cells[15].FindControl("txtigst") as TextBox)?.Text.Trim() ?? "0");
                        //decimal sgstRate = Convert.ToDecimal((gvrow.Cells[12].FindControl("txtsgstamt") as TextBox)?.Text.Trim() ?? "0");
                        //decimal cgstRate = Convert.ToDecimal((gvrow.Cells[14].FindControl("txtcgstamt") as TextBox)?.Text.Trim() ?? "0");
                        //decimal igstRate = Convert.ToDecimal((gvrow.Cells[16].FindControl("txtigstamt") as TextBox)?.Text.Trim() ?? "0");

                        string partNo = (gvrow.FindControl("txtPartNo") as TextBox)?.Text.Trim();
                        string partName = (gvrow.FindControl("txtPartName") as TextBox)?.Text.Trim();
                        string uom = (gvrow.FindControl("txtUOM") as TextBox)?.Text.Trim();
                        string hsncode = (gvrow.FindControl("txthsn") as TextBox)?.Text.Trim();
                        decimal rate = Convert.ToDecimal((gvrow.FindControl("txtRate") as TextBox)?.Text.Trim() ?? "0");
                        decimal prqty = Convert.ToDecimal((gvrow.FindControl("txtqty") as TextBox)?.Text.Trim() ?? "0");
                        decimal qty = Convert.ToDecimal((gvrow.FindControl("txtpoqty") as TextBox)?.Text.Trim() ?? "0");
                        decimal assValue = Convert.ToDecimal((gvrow.FindControl("txtamt") as TextBox)?.Text.Trim() ?? "0");
                        decimal sgstper = Convert.ToDecimal((gvrow.FindControl("txtsgst") as TextBox)?.Text.Trim() ?? "0");
                        decimal cgstper = Convert.ToDecimal((gvrow.FindControl("txtcgst") as TextBox)?.Text.Trim() ?? "0");
                        decimal igstper = Convert.ToDecimal((gvrow.FindControl("txtigst") as TextBox)?.Text.Trim() ?? "0");
                        decimal sgstRate = Convert.ToDecimal((gvrow.FindControl("txtsgstamt") as TextBox)?.Text.Trim() ?? "0");
                        decimal cgstRate = Convert.ToDecimal((gvrow.FindControl("txtcgstamt") as TextBox)?.Text.Trim() ?? "0");
                        decimal igstRate = Convert.ToDecimal((gvrow.FindControl("txtigstamt") as TextBox)?.Text.Trim() ?? "0");


                        // Add parameters
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        cmd.Parameters.AddWithValue("@PART_NAME", partName);
                        cmd.Parameters.AddWithValue("@UOM", uom);
                        cmd.Parameters.AddWithValue("@RATE", rate);
                        cmd.Parameters.AddWithValue("@HSNCODE", hsncode);
                        cmd.Parameters.AddWithValue("@QTY", qty);
                        cmd.Parameters.AddWithValue("@BalQTY", qty);
                        cmd.Parameters.AddWithValue("@ASS_VALUE", assValue);
                        cmd.Parameters.AddWithValue("@SGST_PER", sgstper);
                        cmd.Parameters.AddWithValue("@CGST_PER", cgstper);
                        cmd.Parameters.AddWithValue("@IGST_PER", igstper);
                        cmd.Parameters.AddWithValue("@SGST_RATE", sgstRate);
                        cmd.Parameters.AddWithValue("@CGST_RATE", cgstRate);
                        cmd.Parameters.AddWithValue("@IGST_RATE", igstRate);
                        cmd.Parameters.AddWithValue("@STATUS", statuss);
                        cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                        cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now.ToString("yyyy-MM-dd H:mm:ss:fff"));
                        cmd.Parameters.AddWithValue("@CREATEDBY", lbusername.Text);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        string b_qty = (Convert.ToDecimal(prqty) - Convert.ToDecimal(qty)).ToString();

                        string sta = "";
                        if(b_qty == "0.00" || b_qty == "0")
                        {
                            sta = "CLOSE";
                        }
                        else
                        {
                            sta = "OPEN";
                        }


                        //Commented no PR
                        //con.Open();
                        //SqlCommand cmd1 = new SqlCommand("update PR set PR_BALQTY='" + b_qty + "',PR_STATUS= '"+ sta + "'  where  PR_PART_NO = '" + partNo + "' and PR_NO = '" + txtprno.Text + "' ", con);
                        //cmd1.ExecuteNonQuery();
                        //con.Close();
                    }
                }

              
                //Template(autopo.ToString().Trim());
                //ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
            }
            lbalert.Visible = true;
            lbalert.Text = Alerts.Saved;
            DetailGrid();
            clears();
            ddlcomid.Enabled = true;
            //Response.Redirect("PURCHASE_ORDER.aspx");
            Response.Redirect("PURCHASE_ORDER.aspx");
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

            return words.Trim() ;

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
            else if (ddlpotype.SelectedItem.Text.Trim() == "Select PO Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select PO Type";
                ddlpotype.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtexpirydate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Expiry Date ";
                txtexpirydate.Focus();
                return;
            }
            else
            {
                // ---------- NEW: Expiry date ≥ today ----------
                string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" };
                if (!DateTime.TryParseExact(txtexpirydate.Text.Trim(),
                                            formats,
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out DateTime expiryDate))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Invalid Expiry Date format. Use dd-MM-yyyy, dd/MM/yyyy, MM/dd/yyyy or yyyy-MM-dd.";
                    txtexpirydate.Focus();
                    return;
                }

                // Today without time part (midnight)
                DateTime today = DateTime.Today;

                if (expiryDate.Date < today)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "PO Expiry Date cannot be earlier than today.";
                    txtexpirydate.Focus();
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

        //protected void Reprint_Command(object sender, CommandEventArgs e)
        //{
        //    string pono = Convert.ToString(e.CommandArgument);

        //    Template(pono.ToString().Trim());

        //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        //}

        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string pono = Convert.ToString(e.CommandArgument);
            Template(pono.Trim());

            ScriptManager.RegisterStartupScript(
                this, GetType(), "showModal", "showModal1();", true
            );
        }

        //protected void Reprint_Command(object sender, CommandEventArgs e)
        //{
        //    string arg = Convert.ToString(e.CommandArgument ?? "");
        //    string pono = arg;
        //    string supplierId = "";

        //    if (!string.IsNullOrEmpty(arg) && arg.Contains("|"))
        //    {
        //        var parts = arg.Split(new char[] { '|' }, 2);
        //        pono = parts[0].Trim();
        //        supplierId = parts[1].Trim();
        //    }

        //    // Call overload that accepts supplier id
        //    Template(pono, supplierId);

        //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        //}
        //public void Template(string pono)
        //{
        //    try
        //    {
        //        this.DsReport = new System.Data.DataSet();
        //        //// create a new table with two columns and add the table to the dataset
        //        DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_4", typeof(string)));


        //        InvoiceTable.Columns.Add(new DataColumn("INVOICE_DATE", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("COMP_NAME", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("COMP_ID", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("COMP_ADDR", typeof(string)));

        //        InvoiceTable.Columns.Add(new DataColumn("PO_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("ECC_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RANGE_OFF", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("DIVISION_OFF", typeof(string)));


        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST9", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST8", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST7", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST6", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST5", typeof(string)));

        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST", typeof(string)));

        //        InvoiceTable.Columns.Add(new DataColumn("VAT", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("TCS", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("TOTAL_INVOICE", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("DATE_PREPARATION", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX26", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX27", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX28", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX29", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc2", typeof(string)));




        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY5", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY6", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY7", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY8", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY9", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY10", typeof(string)));


        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST5", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST6", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST7", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST8", typeof(string)));
        //        //InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST9", typeof(string)));
        //        //InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST10", typeof(string)));




        //        InvoiceTable.Columns.Add(new DataColumn("noc3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc5", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc6", typeof(string)));


        //        string CONTAINER1 = "";
        //        string VendorCode = "";
        //        string Address1 = "";
        //        string Address2 = "";
        //        string Address3 = "";

        //        string noc1 = "";
        //        string noc2 = "";

        //        string PoNo = "";
        //        string PoDate = "";
        //        string Quot = "";
        //        string DepartmentName = "";

        //        string Range = "";
        //        string Division = "";
        //        string Commissionerate = "";
        //        string Gstin = "";

        //        string MaterialCode = "";
        //        string Description = "";
        //        string HSNCode = "";
        //        string UOM = "";
        //        string Quantity = "";
        //        string Rate = "";
        //        decimal Sgstper;
        //        decimal SgstRate;
        //        decimal Cgstper;
        //        decimal CgstRate;
        //        decimal Igstper;
        //        decimal IgstRate;
        //        string discount = "";
        //        string amount = "";
        //        string subTotal = "";
        //        decimal TaxAmount;
        //        string GrandTotal = "";

        //        string AmountInwords = "";


        //        string noc3 = ""; String noc4 = ""; String noc5 = ""; String noc6 = "";

        //        string STUFF_QTY1 = ""; string STUFF_QTY2 = ""; string STUFF_QTY3 = ""; string STUFF_QTY4 = ""; string STUFF_QTY5 = ""; string STUFF_QTY6 = ""; string STUFF_QTY7 = ""; string STUFF_QTY8 = ""; string STUFF_QTY9 = ""; string STUFF_QTY10 = "";
        //        String RAW_MET_COST1 = ""; String RAW_MET_COST2 = ""; String RAW_MET_COST3 = ""; String RAW_MET_COST4 = ""; String RAW_MET_COST5 = ""; String RAW_MET_COST6 = ""; String RAW_MET_COST7 = ""; String RAW_MET_COST8 = ""; String RAW_MET_COST9 = ""; String RAW_MET_COST10 = "";


        //        this.DsReport.Tables.Add(InvoiceTable);

        //        string qry = "Select [PO_COMPANYID],[PO_NO], [PO_DATE],[PO_DEPARTMENT],PO_REMARKS From [PURCHASE_ORDER] Where [PO_NO] = '" + pono + "' ";
        //        SqlDataReader rdr = Utilities.executeQuery(qry);
        //        if (rdr.Read())
        //        {
        //            VendorCode = rdr["PO_COMPANYID"].ToString();

        //            PoNo = rdr["PO_NO"].ToString();
        //            PoDate = Convert.ToDateTime(rdr["PO_DATE"]).ToString("dd-MM-yyyy");

        //            DepartmentName = rdr["PO_DEPARTMENT"].ToString();
        //            noc2 = rdr["PO_REMARKS"].ToString();


        //        }


        //        string qry1 = "Select     COMP_NAME, [ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO]  From [CUSTOMER_MASTER] Where [COMP_ID] ='" + VendorCode + "' ";
        //        SqlDataReader rdr1 = Utilities.executeQuery(qry1);
        //        if (rdr1.Read())
        //        {
        //            noc1 = rdr1["COMP_NAME"].ToString();
        //            Address1 = rdr1["ADDRESS_1"].ToString();
        //            Address2 = rdr1["ADDRESS_2"].ToString();
        //            Address3 = rdr1["ADDRESS_3"].ToString() + "" + rdr1["ADDRESS_4"].ToString();

        //            Range = rdr1["RANGE"] != DBNull.Value ? rdr1["RANGE"].ToString() : string.Empty;
        //            Division = rdr1["DIVISION"] != DBNull.Value ? rdr1["DIVISION"].ToString() : string.Empty;
        //            Commissionerate = rdr1["COMMISSIONARATE"] != DBNull.Value ? rdr1["COMMISSIONARATE"].ToString() : string.Empty;
        //            Gstin = rdr1["TNGST_NO"] != DBNull.Value ? rdr1["TNGST_NO"].ToString() : string.Empty;

        //        }

        //        string qry2 = " SELECT  dc.[PO_PART_NO], dc.[PO_PART_NAME], dc.[PO_HSNCODE], dc.[PO_UOM],  dc.[PO_QTY], dc.[PO_RATE], dc.[PO_ASS_VALUE], dc.[PO_SGST_PER],  dc.[PO_SGST_RATE], dc.[PO_CGST_PER], dc.[PO_CGST_RATE],  dc.[PO_IGST_RATE], dc.[PO_IGST_PER], d.PO_TOTAL_AMT, d.PO_TAX_AMT, d.PO_NET_AMT, d.PO_TOTAL_AMOUNT_WORDS,d.PRICE_BASIC,d.PLACE_DELIVERY,d.CGST,d.SGST,d.IGST,d.INSURANCE,d.WARRANTY,d.MAT_CERTIFICATE,d.DELIVERY,d.DISPATCH_MODE,d.CURSYM,d.PAYMENT_TERMS,d.INSPECTION,d.LOADING_CHARGES,d.QTY_VAR,d.PKG_FORWARDING,d.FREIGHT,d.REFERENCE_NO,d.DEP_BRIEF,d.FREIGHT_VALUE,d.PACKAGE_VALUE,d.DYN_NAME,d.DYN_VALUE  FROM [PURCHASE_ORDERDETAILS] as dc INNER JOIN [PURCHASE_ORDER] as d ON d.[PO_NO] = dc.[PO_NO]  WHERE dc.[PO_NO] = '" + pono + "' ";

        //        //string qry2 = " SELECT DISTINCT dc.[PO_PART_NO], dc.[PO_PART_NAME], dc.[PO_HSNCODE], dc.[PO_UOM],  dc.[PO_QTY], dc.[PO_RATE], dc.[PO_ASS_VALUE], dc.[PO_SGST_PER],  dc.[PO_SGST_RATE], dc.[PO_CGST_PER], dc.[PO_CGST_RATE],  dc.[PO_IGST_RATE], dc.[PO_IGST_PER], d.PO_TOTAL_AMT, d.PO_TAX_AMT, d.PO_NET_AMT, d.PO_TOTAL_AMOUNT_WORDS  FROM [PURCHASE_ORDERDETAILS] as dc INNER JOIN [PURCHASE_ORDER] as d ON d.[PO_NO] = dc.[PO_NO]  WHERE dc.[PO_NO] = '" + pono + "' ";

        //        SqlDataReader rdr2 = Utilities.executeQuery(qry2);
        //        int serialNumber = 1;
        //        while (rdr2.Read())
        //        {
        //            int serialno = serialNumber++;

        //            MaterialCode = rdr2["PO_PART_NO"].ToString();
        //            Description = rdr2["PO_PART_NAME"].ToString();
        //            HSNCode = rdr2["PO_HSNCODE"].ToString();
        //            UOM = rdr2["PO_UOM"].ToString();
        //            Quantity = rdr2["PO_QTY"].ToString();
        //            RAW_MET_COST9 = rdr2["CURSYM"].ToString();

        //            Sgstper = Convert.ToDecimal(rdr2["PO_SGST_PER"]);
        //            SgstRate = Convert.ToDecimal(rdr2["PO_SGST_RATE"]);
        //            Cgstper = Convert.ToDecimal(rdr2["PO_CGST_PER"]);
        //            CgstRate = Convert.ToDecimal(rdr2["PO_CGST_RATE"]);
        //            Igstper = Convert.ToDecimal(rdr2["PO_IGST_PER"]);
        //            IgstRate = Convert.ToDecimal(rdr2["PO_IGST_RATE"]);



        //            //subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
        //            TaxAmount = rdr2["PO_TAX_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TAX_AMT"]) : 0;
        //            //GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;


        //            if (RAW_MET_COST9 == "IND")
        //            {
        //                Rate = rdr2["PO_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_RATE"]).ToString("F8") : "0.00000000";
        //                amount = rdr2["PO_ASS_VALUE"].ToString();
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
        //                AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] != DBNull.Value ? rdr2["PO_TOTAL_AMOUNT_WORDS"].ToString() + " Rupees only " : string.Empty;
        //            }
        //            if (RAW_MET_COST9 == "USD")
        //            {
        //                Rate = "$ " + rdr2["PO_RATE"].ToString();
        //                amount = "$ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "$ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "$ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
        //                AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] != DBNull.Value ? rdr2["PO_TOTAL_AMOUNT_WORDS"].ToString() + " Dollar only " : "$ ";
        //            }
        //            if (RAW_MET_COST9 == "EUR")
        //            {
        //                Rate = "€ " + rdr2["PO_RATE"].ToString();
        //                amount = "€ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "€ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "€ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
        //            }

        //            if (RAW_MET_COST9 == "KOR")
        //            {
        //                Rate = "₩ " + rdr2["PO_RATE"].ToString();
        //                amount = "₩ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "₩ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "₩ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("0.00") : "0.00";

        //            }
        //            if (RAW_MET_COST9 == "GBP")
        //            {
        //                Rate = "£ " + rdr2["PO_RATE"].ToString();
        //                amount = "£ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "£ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "£ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("0.00") : "0.00";
        //            }


        //            STUFF_QTY1 = rdr2["PRICE_BASIC"].ToString();
        //            STUFF_QTY2 = rdr2["PLACE_DELIVERY"].ToString();
        //            STUFF_QTY3 = rdr2["CGST"].ToString();
        //            STUFF_QTY4 = rdr2["SGST"].ToString();
        //            STUFF_QTY5 = rdr2["IGST"].ToString();
        //            STUFF_QTY6 = rdr2["INSURANCE"].ToString();
        //            STUFF_QTY7 = rdr2["WARRANTY"].ToString();
        //            STUFF_QTY8 = rdr2["MAT_CERTIFICATE"].ToString();
        //            STUFF_QTY9 = rdr2["DELIVERY"].ToString();
        //            STUFF_QTY10 = rdr2["DISPATCH_MODE"].ToString();

        //            RAW_MET_COST1 = rdr2["PAYMENT_TERMS"].ToString();
        //            RAW_MET_COST2 = rdr2["INSPECTION"].ToString();
        //            RAW_MET_COST3 = rdr2["LOADING_CHARGES"].ToString();
        //            RAW_MET_COST4 = rdr2["QTY_VAR"].ToString();
        //            RAW_MET_COST5 = rdr2["PKG_FORWARDING"].ToString();
        //            RAW_MET_COST6 = rdr2["FREIGHT"].ToString();
        //            RAW_MET_COST7 = rdr2["REFERENCE_NO"].ToString();
        //            RAW_MET_COST8 = rdr2["DEP_BRIEF"].ToString();

        //            noc3 = rdr2["FREIGHT_VALUE"].ToString();
        //            noc4 = rdr2["PACKAGE_VALUE"].ToString();
        //            noc5 = rdr2["DYN_NAME"].ToString();
        //            noc6 = rdr2["DYN_VALUE"].ToString();

        //            InvoiceTable.Rows.Add(VendorCode.ToString(), Address1.ToString(), Address2.ToString(), Address3.ToString(), PoNo.ToString(), PoDate, Quot.ToString(), DepartmentName.ToString(), Range.ToString(), Division.ToString(), Commissionerate.ToString(), Gstin.ToString(), serialno.ToString().Trim(), MaterialCode, Description, HSNCode, UOM.ToString(), Quantity, Rate, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate, discount.ToString(), amount, subTotal, TaxAmount, GrandTotal, AmountInwords, noc1, noc2, STUFF_QTY1, STUFF_QTY2, STUFF_QTY3, STUFF_QTY4, STUFF_QTY5, STUFF_QTY6, STUFF_QTY7, STUFF_QTY8, STUFF_QTY9, STUFF_QTY10, RAW_MET_COST1, RAW_MET_COST2, RAW_MET_COST3, RAW_MET_COST4, RAW_MET_COST5, RAW_MET_COST6, RAW_MET_COST7, RAW_MET_COST8, noc3, noc4, noc5, noc6);
        //        }
        //        rdr2.Close();
        //        List<DataTable> tables = new List<DataTable>();
        //        for (int i = 0; i < InvoiceTable.Rows.Count; i += 8) // Changed from 5 to 8
        //        {
        //            DataTable chunkTable = InvoiceTable.Clone();
        //            int upperBound = Math.Min(i + 8, InvoiceTable.Rows.Count); // Changed from 5 to 8
        //            for (int j = i; j < upperBound; j++)
        //            {
        //                chunkTable.ImportRow(InvoiceTable.Rows[j]);
        //            }
        //            tables.Add(chunkTable);
        //        }
        //        // Generate PDF for each chunk
        //        List<byte[]> pdfPages = new List<byte[]>();
        //        foreach (DataTable table in tables)
        //        {
        //            ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", table.Copy());
        //            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/PO.rdlc");
        //            ReportViewer1.LocalReport.DataSources.Clear();
        //            ReportViewer1.LocalReport.DataSources.Add(datasource1);
        //            bool isLastPage = (tables.IndexOf(table) == tables.Count - 1); // true if last page
        //            ReportParameter param = new ReportParameter("IsLastPoPage", isLastPage.ToString());
        //            ReportViewer1.LocalReport.SetParameters(param);
        //            ReportViewer1.LocalReport.Refresh();
        //            string mimeType, encoding, extension;
        //            string[] streamids;
        //            Microsoft.Reporting.WebForms.Warning[] warnings;
        //            byte[] singlePdf = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);
        //            pdfPages.Add(singlePdf);
        //        }
        //        // Merge all PDFs into a single file
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            Document document = new Document();
        //            PdfCopy copy = new PdfCopy(document, ms);
        //            document.Open();

        //            for (int copyCount = 0; copyCount < 1; copyCount++) // Add pages 4 times
        //            {
        //                foreach (byte[] pdf in pdfPages)
        //                {
        //                    PdfReader reader = new PdfReader(pdf);
        //                    for (int j = 1; j <= reader.NumberOfPages; j++)
        //                    {
        //                        copy.AddPage(copy.GetImportedPage(reader, j));
        //                    }
        //                    reader.Close();
        //                }
        //            }

        //            document.Close();
        //            byte[] finalPdf = ms.ToArray();

        //            Response.Clear();
        //            Response.ContentType = "application/pdf";
        //            Response.AddHeader("content-disposition", "attachment;filename=PO.pdf");
        //            Response.BinaryWrite(finalPdf);
        //            Response.End();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.LogErrors(ex);
        //    }
        //}

        //public void Template(string pono,string supplierId)
        //{
        //    try
        //    {
        //        this.DsReport = new System.Data.DataSet();
        //        //// create a new table with two columns and add the table to the dataset
        //        DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("INV_NO_4", typeof(string)));


        //        InvoiceTable.Columns.Add(new DataColumn("INVOICE_DATE", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("COMP_NAME", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("COMP_ID", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("COMP_ADDR", typeof(string)));

        //        InvoiceTable.Columns.Add(new DataColumn("PO_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("ECC_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RANGE_OFF", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("DIVISION_OFF", typeof(string)));


        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST9", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST8", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST7", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST6", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST5", typeof(string)));

        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST", typeof(string)));

        //        InvoiceTable.Columns.Add(new DataColumn("VAT", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("TCS", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("TOTAL_INVOICE", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("DATE_PREPARATION", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX26", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX27", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX28", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("EX29", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc2", typeof(string)));




        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY5", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY6", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY7", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY8", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY9", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("STUFF_QTY10", typeof(string)));


        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST1", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST2", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST5", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST6", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST7", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST8", typeof(string)));
        //        //InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST9", typeof(string)));
        //        //InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST10", typeof(string)));




        //        InvoiceTable.Columns.Add(new DataColumn("noc3", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc4", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc5", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("noc6", typeof(string)));


        //        string CONTAINER1 = "";
        //        string VendorCode = "";
        //        string Address1 = "";
        //        string Address2 = "";
        //        string Address3 = "";

        //        string noc1 = "";
        //        string noc2 = "";

        //        string PoNo = "";
        //        string PoDate = "";
        //        string Quot = "";
        //        string DepartmentName = "";

        //        string Range = "";
        //        string Division = "";
        //        string Commissionerate = "";
        //        string Gstin = "";

        //        string MaterialCode = "";
        //        string Description = "";
        //        string HSNCode = "";
        //        string UOM = "";
        //        string Quantity = "";
        //        string Rate = "";
        //        decimal Sgstper;
        //        decimal SgstRate;
        //        decimal Cgstper;
        //        decimal CgstRate;
        //        decimal Igstper;
        //        decimal IgstRate;
        //        string discount = "";
        //        string amount = "";
        //        string subTotal = "";
        //        decimal TaxAmount;
        //        string GrandTotal = "";

        //        string AmountInwords = "";


        //        string noc3 = ""; String noc4 = ""; String noc5 = ""; String noc6 = "";

        //        string STUFF_QTY1 = ""; string STUFF_QTY2 = ""; string STUFF_QTY3 = ""; string STUFF_QTY4 = ""; string STUFF_QTY5 = ""; string STUFF_QTY6 = ""; string STUFF_QTY7 = ""; string STUFF_QTY8 = ""; string STUFF_QTY9 = ""; string STUFF_QTY10 = "";
        //        String RAW_MET_COST1 = ""; String RAW_MET_COST2 = ""; String RAW_MET_COST3 = ""; String RAW_MET_COST4 = ""; String RAW_MET_COST5 = ""; String RAW_MET_COST6 = ""; String RAW_MET_COST7 = ""; String RAW_MET_COST8 = ""; String RAW_MET_COST9 = ""; String RAW_MET_COST10 = "";


        //        this.DsReport.Tables.Add(InvoiceTable);

        //        string qry = "Select [PO_COMPANYID],[PO_NO], [PO_DATE],[PO_DEPARTMENT],PO_REMARKS From [PURCHASE_ORDER] Where [PO_NO] = '" + pono + "' ";
        //        SqlDataReader rdr = Utilities.executeQuery(qry);
        //        if (rdr.Read())
        //        {
        //            VendorCode = rdr["PO_COMPANYID"].ToString();

        //            PoNo = rdr["PO_NO"].ToString();
        //            PoDate = Convert.ToDateTime(rdr["PO_DATE"]).ToString("dd-MM-yyyy");

        //            DepartmentName = rdr["PO_DEPARTMENT"].ToString();
        //            noc2 = rdr["PO_REMARKS"].ToString();


        //        }


        //        //string qry1 = "Select     COMP_NAME, [ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO]  From [CUSTOMER_MASTER] Where [COMP_ID] ='" + VendorCode + "' ";
        //        //SqlDataReader rdr1 = Utilities.executeQuery(qry1);
        //        //if (rdr1.Read())
        //        //{
        //        //    noc1 = rdr1["COMP_NAME"].ToString();
        //        //    Address1 = rdr1["ADDRESS_1"].ToString();
        //        //    Address2 = rdr1["ADDRESS_2"].ToString();
        //        //    Address3 = rdr1["ADDRESS_3"].ToString() + "" + rdr1["ADDRESS_4"].ToString();

        //        //    Range = rdr1["RANGE"] != DBNull.Value ? rdr1["RANGE"].ToString() : string.Empty;
        //        //    Division = rdr1["DIVISION"] != DBNull.Value ? rdr1["DIVISION"].ToString() : string.Empty;
        //        //    Commissionerate = rdr1["COMMISSIONARATE"] != DBNull.Value ? rdr1["COMMISSIONARATE"].ToString() : string.Empty;
        //        //    Gstin = rdr1["TNGST_NO"] != DBNull.Value ? rdr1["TNGST_NO"].ToString() : string.Empty;

        //        //}
        //           // *** MODIFICATION START ***
        //        string TermsConditions = "";
        //        string qry1 = "Select COMP_NAME, [ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO],[TERMS_CONDITIONS] From [CUSTOMER_MASTER] Where [COMP_ID] ='" + VendorCode + "' ";
        //        SqlDataReader rdr1 = Utilities.executeQuery(qry1);
        //        if (rdr1.Read())
        //        {
        //            noc1 = rdr1["COMP_NAME"].ToString();
        //            Address1 = rdr1["ADDRESS_1"].ToString();
        //            Address2 = rdr1["ADDRESS_2"].ToString();
        //            Address3 = rdr1["ADDRESS_3"].ToString() + "" + rdr1["ADDRESS_4"].ToString();

        //            Range = rdr1["RANGE"] != DBNull.Value ? rdr1["RANGE"].ToString() : string.Empty;
        //            Division = rdr1["DIVISION"] != DBNull.Value ? rdr1["DIVISION"].ToString() : string.Empty;
        //            Commissionerate = rdr1["COMMISSIONARATE"] != DBNull.Value ? rdr1["COMMISSIONARATE"].ToString() : string.Empty;
        //            Gstin = rdr1["TNGST_NO"] != DBNull.Value ? rdr1["TNGST_NO"].ToString() : string.Empty;

        //            TermsConditions = rdr1["TERMS_CONDITIONS"] != DBNull.Value ? rdr1["TERMS_CONDITIONS"].ToString() : string.Empty;
        //        }
        //        // *** MODIFICATION END ***

        //        string qry2 = " SELECT  dc.[PO_PART_NO], dc.[PO_PART_NAME], dc.[PO_HSNCODE], dc.[PO_UOM],  dc.[PO_QTY], dc.[PO_RATE], dc.[PO_ASS_VALUE], dc.[PO_SGST_PER],  dc.[PO_SGST_RATE], dc.[PO_CGST_PER], dc.[PO_CGST_RATE],  dc.[PO_IGST_RATE], dc.[PO_IGST_PER], d.PO_TOTAL_AMT, d.PO_TAX_AMT, d.PO_NET_AMT, d.PO_TOTAL_AMOUNT_WORDS,d.PRICE_BASIC,d.PLACE_DELIVERY,d.CGST,d.SGST,d.IGST,d.INSURANCE,d.WARRANTY,d.MAT_CERTIFICATE,d.DELIVERY,d.DISPATCH_MODE,d.CURSYM,d.PAYMENT_TERMS,d.INSPECTION,d.LOADING_CHARGES,d.QTY_VAR,d.PKG_FORWARDING,d.FREIGHT,d.REFERENCE_NO,d.DEP_BRIEF,d.FREIGHT_VALUE,d.PACKAGE_VALUE,d.DYN_NAME,d.DYN_VALUE  FROM [PURCHASE_ORDERDETAILS] as dc INNER JOIN [PURCHASE_ORDER] as d ON d.[PO_NO] = dc.[PO_NO]  WHERE dc.[PO_NO] = '" + pono + "' ";

        //        //string qry2 = " SELECT DISTINCT dc.[PO_PART_NO], dc.[PO_PART_NAME], dc.[PO_HSNCODE], dc.[PO_UOM],  dc.[PO_QTY], dc.[PO_RATE], dc.[PO_ASS_VALUE], dc.[PO_SGST_PER],  dc.[PO_SGST_RATE], dc.[PO_CGST_PER], dc.[PO_CGST_RATE],  dc.[PO_IGST_RATE], dc.[PO_IGST_PER], d.PO_TOTAL_AMT, d.PO_TAX_AMT, d.PO_NET_AMT, d.PO_TOTAL_AMOUNT_WORDS  FROM [PURCHASE_ORDERDETAILS] as dc INNER JOIN [PURCHASE_ORDER] as d ON d.[PO_NO] = dc.[PO_NO]  WHERE dc.[PO_NO] = '" + pono + "' ";

        //        SqlDataReader rdr2 = Utilities.executeQuery(qry2);
        //        int serialNumber = 1;
        //        while (rdr2.Read())
        //        {
        //            int serialno = serialNumber++;

        //            MaterialCode = rdr2["PO_PART_NO"].ToString();
        //            Description = rdr2["PO_PART_NAME"].ToString();
        //            HSNCode = rdr2["PO_HSNCODE"].ToString();
        //            UOM = rdr2["PO_UOM"].ToString();
        //            Quantity = rdr2["PO_QTY"].ToString();
        //            RAW_MET_COST9 = rdr2["CURSYM"].ToString();

        //            Sgstper = Convert.ToDecimal(rdr2["PO_SGST_PER"]);
        //            SgstRate = Convert.ToDecimal(rdr2["PO_SGST_RATE"]);
        //            Cgstper = Convert.ToDecimal(rdr2["PO_CGST_PER"]);
        //            CgstRate = Convert.ToDecimal(rdr2["PO_CGST_RATE"]);
        //            Igstper = Convert.ToDecimal(rdr2["PO_IGST_PER"]);
        //            IgstRate = Convert.ToDecimal(rdr2["PO_IGST_RATE"]);



        //            //subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
        //            TaxAmount = rdr2["PO_TAX_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TAX_AMT"]) : 0;
        //            //GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;


        //            if (RAW_MET_COST9 == "IND")
        //            {
        //                Rate = rdr2["PO_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_RATE"]).ToString("F8") : "0.00000000";
        //                amount = rdr2["PO_ASS_VALUE"].ToString();
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
        //                AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] != DBNull.Value ? rdr2["PO_TOTAL_AMOUNT_WORDS"].ToString() + " Rupees only " : string.Empty;
        //            }
        //            if (RAW_MET_COST9 == "USD")
        //            {
        //                Rate = "$ " + rdr2["PO_RATE"].ToString();
        //                amount = "$ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "$ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "$ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
        //                AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] != DBNull.Value ? rdr2["PO_TOTAL_AMOUNT_WORDS"].ToString() + " Dollar only " : "$ ";
        //            }
        //            if (RAW_MET_COST9 == "EUR")
        //            {
        //                Rate = "€ " + rdr2["PO_RATE"].ToString();
        //                amount = "€ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "€ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "€ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
        //            }

        //            if (RAW_MET_COST9 == "KOR")
        //            {
        //                Rate = "₩ " + rdr2["PO_RATE"].ToString();
        //                amount = "₩ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "₩ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "₩ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("0.00") : "0.00";

        //            }
        //            if (RAW_MET_COST9 == "GBP")
        //            {
        //                Rate = "£ " + rdr2["PO_RATE"].ToString();
        //                amount = "£ " + rdr2["PO_ASS_VALUE"].ToString();
        //                //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "£ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
        //                GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "£ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("0.00") : "0.00";
        //            }


        //            STUFF_QTY1 = rdr2["PRICE_BASIC"].ToString();
        //            STUFF_QTY2 = rdr2["PLACE_DELIVERY"].ToString();
        //            STUFF_QTY3 = rdr2["CGST"].ToString();
        //            STUFF_QTY4 = rdr2["SGST"].ToString();
        //            STUFF_QTY5 = rdr2["IGST"].ToString();
        //            STUFF_QTY6 = rdr2["INSURANCE"].ToString();
        //            STUFF_QTY7 = rdr2["WARRANTY"].ToString();
        //            STUFF_QTY8 = rdr2["MAT_CERTIFICATE"].ToString();
        //            STUFF_QTY9 = rdr2["DELIVERY"].ToString();
        //            STUFF_QTY10 = rdr2["DISPATCH_MODE"].ToString();

        //            RAW_MET_COST1 = rdr2["PAYMENT_TERMS"].ToString();
        //            RAW_MET_COST2 = rdr2["INSPECTION"].ToString();
        //            RAW_MET_COST3 = rdr2["LOADING_CHARGES"].ToString();
        //            RAW_MET_COST4 = rdr2["QTY_VAR"].ToString();
        //            RAW_MET_COST5 = rdr2["PKG_FORWARDING"].ToString();
        //            RAW_MET_COST6 = rdr2["FREIGHT"].ToString();
        //            RAW_MET_COST7 = rdr2["REFERENCE_NO"].ToString();
        //            RAW_MET_COST8 = rdr2["DEP_BRIEF"].ToString();

        //            noc3 = rdr2["FREIGHT_VALUE"].ToString();
        //            noc4 = rdr2["PACKAGE_VALUE"].ToString();
        //            noc5 = rdr2["DYN_NAME"].ToString();
        //            noc6 = rdr2["DYN_VALUE"].ToString();

        //            // *** MODIFICATION START ***
        //            // use DataRow and set fields by column name - safer and ensures EX26 is set
        //            DataRow dr = InvoiceTable.NewRow();

        //            // header / common fields
        //            dr["COMP_ID"] = VendorCode ?? "";
        //            dr["COMP_NAME"] = noc1 ?? "";
        //            dr["COMP_ADDR"] = (Address1 ?? "") + " " + (Address2 ?? "") + " " + (Address3 ?? "");
        //            dr["PO_NO"] = PoNo ?? "";
        //            dr["INVOICE_DATE"] = PoDate ?? "";
        //            dr["RANGE_OFF"] = Range ?? "";
        //            dr["DIVISION_OFF"] = Division ?? "";

        //            // put terms & conditions into EX26 so RDLC can bind =Fields!EX26.Value
        //            dr["EX26"] = TermsConditions ?? "";

        //            // PO level / remarks
        //            dr["noc2"] = noc2 ?? "";

        //            // line item / material fields (map to columns expected by rdlc)
        //            // Please adjust column names if your report uses different fields.
        //            dr["AMORTISATIONCOST1"] = MaterialCode ?? "";
        //            dr["AMORTISATIONCOST2"] = Description ?? "";
        //            dr["AMORTISATIONCOST3"] = HSNCode ?? "";
        //            dr["AMORTISATIONCOST4"] = UOM ?? "";
        //            dr["AMORTISATIONCOST5"] = Quantity ?? "";
        //            dr["AMORTISATIONCOST6"] = Rate ?? "";

        //            // tax/amount numeric fields as strings to match InvoiceTable column types
        //            dr["VAT"] = TaxAmount.ToString();
        //            dr["TOTAL_INVOICE"] = GrandTotal ?? "";
        //            dr["TCS"] = ""; // set if you have a value

        //            // STUFF / RAW_MET_COST mapping
        //            dr["STUFF_QTY1"] = STUFF_QTY1 ?? "";
        //            dr["STUFF_QTY2"] = STUFF_QTY2 ?? "";
        //            dr["STUFF_QTY3"] = STUFF_QTY3 ?? "";
        //            dr["STUFF_QTY4"] = STUFF_QTY4 ?? "";
        //            dr["STUFF_QTY5"] = STUFF_QTY5 ?? "";
        //            dr["STUFF_QTY6"] = STUFF_QTY6 ?? "";
        //            dr["STUFF_QTY7"] = STUFF_QTY7 ?? "";
        //            dr["STUFF_QTY8"] = STUFF_QTY8 ?? "";
        //            dr["STUFF_QTY9"] = STUFF_QTY9 ?? "";
        //            dr["STUFF_QTY10"] = STUFF_QTY10 ?? "";

        //            dr["RAW_MET_COST1"] = RAW_MET_COST1 ?? "";
        //            dr["RAW_MET_COST2"] = RAW_MET_COST2 ?? "";
        //            dr["RAW_MET_COST3"] = RAW_MET_COST3 ?? "";
        //            dr["RAW_MET_COST4"] = RAW_MET_COST4 ?? "";
        //            dr["RAW_MET_COST5"] = RAW_MET_COST5 ?? "";
        //            dr["RAW_MET_COST6"] = RAW_MET_COST6 ?? "";
        //            dr["RAW_MET_COST7"] = RAW_MET_COST7 ?? "";
        //            dr["RAW_MET_COST8"] = RAW_MET_COST8 ?? "";

        //            dr["noc3"] = noc3 ?? "";
        //            dr["noc4"] = noc4 ?? "";
        //            dr["noc5"] = noc5 ?? "";
        //            dr["noc6"] = noc6 ?? "";

        //            // Any other fields you rely on in RDLC set here as needed:
        //            // e.g. dr["noc1"] = supplier short name or label
        //            dr["noc1"] = noc1 ?? "";
        //            dr["DATE_PREPARATION"] = DateTime.Now.ToString("dd-MM-yyyy");

        //            InvoiceTable.Rows.Add(dr);
        //            // *** MODIFICATION END ***


        //           // InvoiceTable.Rows.Add(VendorCode.ToString(), Address1.ToString(), Address2.ToString(), Address3.ToString(), PoNo.ToString(), PoDate, Quot.ToString(), DepartmentName.ToString(), Range.ToString(), Division.ToString(), Commissionerate.ToString(), Gstin.ToString(), serialno.ToString().Trim(), MaterialCode, Description, HSNCode, UOM.ToString(), Quantity, Rate, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate, discount.ToString(), amount, subTotal, TaxAmount, GrandTotal, AmountInwords, noc1, noc2, STUFF_QTY1, STUFF_QTY2, STUFF_QTY3, STUFF_QTY4, STUFF_QTY5, STUFF_QTY6, STUFF_QTY7, STUFF_QTY8, STUFF_QTY9, STUFF_QTY10, RAW_MET_COST1, RAW_MET_COST2, RAW_MET_COST3, RAW_MET_COST4, RAW_MET_COST5, RAW_MET_COST6, RAW_MET_COST7, RAW_MET_COST8, noc3, noc4, noc5, noc6);
        //        //end
        //        }
        //        rdr2.Close();
        //        List<DataTable> tables = new List<DataTable>();
        //        for (int i = 0; i < InvoiceTable.Rows.Count; i += 8) // Changed from 5 to 8
        //        {
        //            DataTable chunkTable = InvoiceTable.Clone();
        //            int upperBound = Math.Min(i + 8, InvoiceTable.Rows.Count); // Changed from 5 to 8
        //            for (int j = i; j < upperBound; j++)
        //            {
        //                chunkTable.ImportRow(InvoiceTable.Rows[j]);
        //            }
        //            tables.Add(chunkTable);
        //        }
        //        // Generate PDF for each chunk
        //        List<byte[]> pdfPages = new List<byte[]>();
        //        foreach (DataTable table in tables)
        //        {
        //            ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", table.Copy());
        //            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/PO.rdlc");
        //            ReportViewer1.LocalReport.DataSources.Clear();
        //            ReportViewer1.LocalReport.DataSources.Add(datasource1);
        //            bool isLastPage = (tables.IndexOf(table) == tables.Count - 1); // true if last page
        //            ReportParameter param = new ReportParameter("IsLastPoPage", isLastPage.ToString());
        //            ReportViewer1.LocalReport.SetParameters(param);
        //            ReportViewer1.LocalReport.Refresh();
        //            string mimeType, encoding, extension;
        //            string[] streamids;
        //            Microsoft.Reporting.WebForms.Warning[] warnings;
        //            byte[] singlePdf = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);
        //            pdfPages.Add(singlePdf);
        //        }
        //        // Merge all PDFs into a single file
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            Document document = new Document();
        //            PdfCopy copy = new PdfCopy(document, ms);
        //            document.Open();

        //            for (int copyCount = 0; copyCount < 1; copyCount++) // Add pages 4 times
        //            {
        //                foreach (byte[] pdf in pdfPages)
        //                {
        //                    PdfReader reader = new PdfReader(pdf);
        //                    for (int j = 1; j <= reader.NumberOfPages; j++)
        //                    {
        //                        copy.AddPage(copy.GetImportedPage(reader, j));
        //                    }
        //                    reader.Close();
        //                }
        //            }

        //            document.Close();
        //            byte[] finalPdf = ms.ToArray();

        //            Response.Clear();
        //            Response.ContentType = "application/pdf";
        //            Response.AddHeader("content-disposition", "attachment;filename=PO.pdf");
        //            Response.BinaryWrite(finalPdf);
        //            Response.End();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.LogErrors(ex);
        //    }
        //}


        public void Template(string pono)
        {
            try
            {
                this.DsReport = new System.Data.DataSet();
                //// create a new table with two columns and add the table to the dataset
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
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST9", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST8", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST7", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST6", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST5", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST4", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST3", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST2", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST1", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST", typeof(decimal)));

                InvoiceTable.Columns.Add(new DataColumn("VAT", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("TCS", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("TOTAL_INVOICE", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("DATE_PREPARATION", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX26", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX27", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX28", typeof(decimal)));
                InvoiceTable.Columns.Add(new DataColumn("EX29", typeof(string)));
                //// ===== MODIFICATION START ===== 
                InvoiceTable.Columns.Add(new DataColumn("EX30", typeof(string))); // Terms & Conditions
                                                                                  //// ===== MODIFICATION END =====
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
                //InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST9", typeof(string)));
                //InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST10", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("noc3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc5", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc6", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST9", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RAW_MET_COST10", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX11", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX13", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX14", typeof(string))); 
                InvoiceTable.Columns.Add(new DataColumn("EX15", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX16", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX12", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("EX", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX4", typeof(string)));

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
                //string discount = "";
                decimal discount = 0;
                //string amount = "";
                //string subTotal = "";
                decimal TaxAmount;
                //string GrandTotal = "";
                decimal amount = 0;
                decimal subTotal = 0;
                decimal GrandTotal = 0;
                string ex11 = "";
                string ex12 = "";
                string ex13 = "";
                string ex14 = "";
                string ex15 = "";
                string ex16 = "";
                string AmountInwords = "";


                string noc3 = ""; String noc4 = ""; String noc5 = ""; String noc6 = "";

                string STUFF_QTY1 = ""; string STUFF_QTY2 = ""; string STUFF_QTY3 = ""; string STUFF_QTY4 = ""; string STUFF_QTY5 = ""; string STUFF_QTY6 = ""; string STUFF_QTY7 = ""; string STUFF_QTY8 = ""; string STUFF_QTY9 = ""; string STUFF_QTY10 = "";
                String RAW_MET_COST1 = ""; String RAW_MET_COST2 = ""; String RAW_MET_COST3 = ""; String RAW_MET_COST4 = ""; String RAW_MET_COST5 = ""; String RAW_MET_COST6 = ""; String RAW_MET_COST7 = ""; String RAW_MET_COST8 = ""; String RAW_MET_COST9 = ""; String RAW_MET_COST10 = "";

                string validityDate = "";
                string delcompanyName = "";
                string TermsConditions = "";
                DateTime poCreatedDate;
                string formattedPOCreatedDate = "";
                this.DsReport.Tables.Add(InvoiceTable);

                string qry = "Select PO_EXPIRYDATE, [PO_COMPANYID],[PO_NO], [PO_DATE],[PO_DEPARTMENT],PO_REMARKS,PO_DEL_COMPANYNAME,PO_TERMS_COND, PO_TIMESTAMP From [PURCHASE_ORDER] Where [PO_NO] = '" + pono + "' ";
                SqlDataReader rdr = Utilities.executeQuery(qry);
                if (rdr.Read())
                {
                    VendorCode = rdr["PO_COMPANYID"].ToString();

                    PoNo = rdr["PO_NO"].ToString();
                    PoDate = Convert.ToDateTime(rdr["PO_DATE"]).ToString("dd-MM-yyyy");

                    DepartmentName = rdr["PO_DEPARTMENT"].ToString();
                    noc2 = rdr["PO_REMARKS"].ToString();
                    validityDate = Convert.ToDateTime(rdr["PO_EXPIRYDATE"]).ToString("dd-MM-yyyy");
                    delcompanyName = rdr["PO_DEL_COMPANYNAME"].ToString();
                    TermsConditions = rdr["PO_TERMS_COND"] != DBNull.Value
                  ? rdr["PO_TERMS_COND"].ToString()
                  : "";

                    poCreatedDate = Convert.ToDateTime(rdr["PO_TIMESTAMP"]);
                    formattedPOCreatedDate = poCreatedDate.ToString("yyyy-MM-dd HH:mm:ss.fff");
                }


                //string qry1 = "Select     COMP_NAME, [ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO]  From [CUSTOMER_MASTER] Where [COMP_ID] ='" + VendorCode + "' ";
                //// ===== MODIFICATION START =====

                string qry7 = "Select COMP_NAME, [ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4]," +
                             "[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO],[TERMS_CONDITIONS],COMP_ID " +
                             "From [CUSTOMER_MASTER] Where [COMP_NAME] ='" + delcompanyName + "' ";
                //// ===== MODIFICATION END =====

                SqlDataReader rdr7 = Utilities.executeQuery(qry7);
                if (rdr7.Read())
                {

                    //// ===== MODIFICATION START =====

                    //// ===== MODIFICATION END =====
                    ex11 = rdr7["COMP_NAME"].ToString();
                    ex12 = rdr7["ADDRESS_1"].ToString();
                    ex13 = rdr7["ADDRESS_2"].ToString();
                    ex14 = rdr7["ADDRESS_3"].ToString() + "" + rdr7["ADDRESS_4"].ToString();
                    ex15 = rdr7["TNGST_NO"] != DBNull.Value ? rdr7["TNGST_NO"].ToString() : string.Empty;
                    ex16 = rdr7["COMP_ID"].ToString();
                }


                /////////////--------------------------


                string qry1 = "Select COMP_NAME, [ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4]," +
                              "[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO],[TERMS_CONDITIONS],del_add1,del_add2,del_add3,del_add4,D_GST,Del_COMP_NAME " +
                              "From [CUSTOMER_MASTER] Where [COMP_ID] ='" + VendorCode + "' ";
                //// ===== MODIFICATION END =====

                SqlDataReader rdr1 = Utilities.executeQuery(qry1);
                if (rdr1.Read())
                {
                    noc1 = rdr1["COMP_NAME"].ToString();
                    Address1 = rdr1["ADDRESS_1"].ToString();
                    Address2 = rdr1["ADDRESS_2"].ToString();
                    Address3 = rdr1["ADDRESS_3"].ToString() + "" + rdr1["ADDRESS_4"].ToString();

                    Range = rdr1["RANGE"] != DBNull.Value ? rdr1["RANGE"].ToString() : string.Empty;
                    Division = rdr1["DIVISION"] != DBNull.Value ? rdr1["DIVISION"].ToString() : string.Empty;
                    Commissionerate = rdr1["COMMISSIONARATE"] != DBNull.Value ? rdr1["COMMISSIONARATE"].ToString() : string.Empty;
                    Gstin = rdr1["TNGST_NO"] != DBNull.Value ? rdr1["TNGST_NO"].ToString() : string.Empty;
                    //// ===== MODIFICATION START =====


                }

                string qry2 = " SELECT  dc.[PO_PART_NO], dc.[PO_PART_NAME], dc.[PO_HSNCODE], dc.[PO_UOM],  dc.[PO_QTY], dc.[PO_RATE], dc.[PO_ASS_VALUE], dc.[PO_SGST_PER],  dc.[PO_SGST_RATE], dc.[PO_CGST_PER], dc.[PO_CGST_RATE],  dc.[PO_IGST_RATE], dc.[PO_IGST_PER], d.PO_TOTAL_AMT, d.PO_TAX_AMT, d.PO_NET_AMT, d.PO_TOTAL_AMOUNT_WORDS,d.PRICE_BASIC,d.PLACE_DELIVERY,d.CGST,d.SGST,d.IGST,d.INSURANCE,d.WARRANTY,d.MAT_CERTIFICATE,d.DELIVERY,d.DISPATCH_MODE,d.CURSYM,d.PAYMENT_TERMS,d.INSPECTION,d.LOADING_CHARGES,d.QTY_VAR,d.PKG_FORWARDING,d.FREIGHT,d.REFERENCE_NO,d.DEP_BRIEF,d.FREIGHT_VALUE,d.PACKAGE_VALUE,d.DYN_NAME,d.DYN_VALUE  FROM [PURCHASE_ORDERDETAILS] as dc INNER JOIN [PURCHASE_ORDER] as d ON d.[PO_NO] = dc.[PO_NO]  WHERE dc.[PO_NO] = '" + pono + "' ";

                //string qry2 = " SELECT DISTINCT dc.[PO_PART_NO], dc.[PO_PART_NAME], dc.[PO_HSNCODE], dc.[PO_UOM],  dc.[PO_QTY], dc.[PO_RATE], dc.[PO_ASS_VALUE], dc.[PO_SGST_PER],  dc.[PO_SGST_RATE], dc.[PO_CGST_PER], dc.[PO_CGST_RATE],  dc.[PO_IGST_RATE], dc.[PO_IGST_PER], d.PO_TOTAL_AMT, d.PO_TAX_AMT, d.PO_NET_AMT, d.PO_TOTAL_AMOUNT_WORDS  FROM [PURCHASE_ORDERDETAILS] as dc INNER JOIN [PURCHASE_ORDER] as d ON d.[PO_NO] = dc.[PO_NO]  WHERE dc.[PO_NO] = '" + pono + "' ";

                SqlDataReader rdr2 = Utilities.executeQuery(qry2);
                int serialNumber = 1;
                while (rdr2.Read())
                {
                    int serialno = serialNumber++;

                    MaterialCode = rdr2["PO_PART_NO"].ToString();
                    Description = rdr2["PO_PART_NAME"].ToString();
                    HSNCode = rdr2["PO_HSNCODE"].ToString();
                    UOM = rdr2["PO_UOM"].ToString();
                    Quantity = rdr2["PO_QTY"].ToString();
                    RAW_MET_COST9 = rdr2["CURSYM"].ToString();

                    Sgstper = Convert.ToDecimal(rdr2["PO_SGST_PER"]);
                    SgstRate = Convert.ToDecimal(rdr2["PO_SGST_RATE"]);
                    Cgstper = Convert.ToDecimal(rdr2["PO_CGST_PER"]);
                    CgstRate = Convert.ToDecimal(rdr2["PO_CGST_RATE"]);
                    Igstper = Convert.ToDecimal(rdr2["PO_IGST_PER"]);
                    IgstRate = Convert.ToDecimal(rdr2["PO_IGST_RATE"]);



                    //subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
                    TaxAmount = rdr2["PO_TAX_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TAX_AMT"]) : 0;
                    //GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;


                    //if (RAW_MET_COST9 == "IND")
                    //{
                    //    Rate = rdr2["PO_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_RATE"]).ToString("F8") : "0.00000000";
                    //    amount = rdr2["PO_ASS_VALUE"].ToString();
                    //    subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
                    //    GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
                    //    AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] != DBNull.Value ? rdr2["PO_TOTAL_AMOUNT_WORDS"].ToString() + " Rupees only " : string.Empty;
                    //}
                    if (RAW_MET_COST9 == "IND")
                    {
                        Rate = Convert.ToDecimal(rdr2["PO_RATE"]).ToString("F2");

                        amount = rdr2["PO_ASS_VALUE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_ASS_VALUE"]) : 0;
                        subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
                        GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;

                        AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] + " Rupees only";
                    }

                    //if (RAW_MET_COST9 == "USD")
                    //{
                    //    Rate = "$ " + rdr2["PO_RATE"].ToString();
                    //    amount = "$ " + rdr2["PO_ASS_VALUE"].ToString();
                    //    //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
                    //    subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "$ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
                    //    GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "$ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
                    //    AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] != DBNull.Value ? rdr2["PO_TOTAL_AMOUNT_WORDS"].ToString() + " Dollar only " : "$ ";
                    //}
                    if (RAW_MET_COST9 == "USD")
                    {
                        Rate = Convert.ToDecimal(rdr2["PO_RATE"]).ToString("F2");
                        amount = rdr2["PO_ASS_VALUE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_ASS_VALUE"]) : 0;
                        subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
                        GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;

                        AmountInwords = rdr2["PO_TOTAL_AMOUNT_WORDS"] + " Dollar only";
                    }

                    //if (RAW_MET_COST9 == "EUR")
                    //{
                    //    Rate = "€ " + rdr2["PO_RATE"].ToString();
                    //    amount = "€ " + rdr2["PO_ASS_VALUE"].ToString();
                    //    //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
                    //    subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "€ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("F8") : "0.00000000";
                    //    GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "€ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("F8") : "0.00000000";
                    //}
                    if (RAW_MET_COST9 == "EUR")
                    {
                        Rate = Convert.ToDecimal(rdr2["PO_RATE"]).ToString("F2");
                        amount = rdr2["PO_ASS_VALUE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_ASS_VALUE"]) : 0;
                        subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
                        GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;
                    }


                    //if (RAW_MET_COST9 == "KOR")
                    //{
                    //    Rate = "₩ " + rdr2["PO_RATE"].ToString();
                    //    amount = "₩ " + rdr2["PO_ASS_VALUE"].ToString();
                    //    //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
                    //    subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "₩ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
                    //    GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "₩ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("0.00") : "0.00";

                    //}
                    if (RAW_MET_COST9 == "KOR")
                    {
                        Rate = Convert.ToDecimal(rdr2["PO_RATE"]).ToString("0");
                        amount = rdr2["PO_ASS_VALUE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_ASS_VALUE"]) : 0;
                        subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
                        GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;
                    }

                    //if (RAW_MET_COST9 == "GBP")
                    //{
                    //    Rate = "£ " + rdr2["PO_RATE"].ToString();
                    //    amount = "£ " + rdr2["PO_ASS_VALUE"].ToString();
                    //    //subTotal = "$ " + rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
                    //    subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? "£ " + Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]).ToString("0.00") : "0.00";
                    //    GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? "£ " + Convert.ToDecimal(rdr2["PO_NET_AMT"]).ToString("0.00") : "0.00";
                    //}
                    if (RAW_MET_COST9 == "GBP")
                    {
                        Rate = Convert.ToDecimal(rdr2["PO_RATE"]).ToString("F2");
                        amount = rdr2["PO_ASS_VALUE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_ASS_VALUE"]) : 0;
                        subTotal = rdr2["PO_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_TOTAL_AMT"]) : 0;
                        GrandTotal = rdr2["PO_NET_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr2["PO_NET_AMT"]) : 0;
                    }


                    STUFF_QTY1 = rdr2["PRICE_BASIC"].ToString();
                    STUFF_QTY2 = rdr2["PLACE_DELIVERY"].ToString();
                    STUFF_QTY3 = rdr2["CGST"].ToString();
                    STUFF_QTY4 = rdr2["SGST"].ToString();
                    STUFF_QTY5 = rdr2["IGST"].ToString();
                    STUFF_QTY6 = rdr2["INSURANCE"].ToString();
                    STUFF_QTY7 = rdr2["WARRANTY"].ToString();
                    STUFF_QTY8 = rdr2["MAT_CERTIFICATE"].ToString();
                    STUFF_QTY9 = rdr2["DELIVERY"].ToString();
                    STUFF_QTY10 = rdr2["DISPATCH_MODE"].ToString();

                    RAW_MET_COST1 = rdr2["PAYMENT_TERMS"].ToString();
                    RAW_MET_COST2 = rdr2["INSPECTION"].ToString();
                    RAW_MET_COST3 = rdr2["LOADING_CHARGES"].ToString();
                    RAW_MET_COST4 = rdr2["QTY_VAR"].ToString();
                    RAW_MET_COST5 = rdr2["PKG_FORWARDING"].ToString();
                    RAW_MET_COST6 = rdr2["FREIGHT"].ToString();
                    RAW_MET_COST7 = rdr2["REFERENCE_NO"].ToString();
                    RAW_MET_COST8 = rdr2["DEP_BRIEF"].ToString();

                    noc3 = rdr2["FREIGHT_VALUE"].ToString();
                    noc4 = rdr2["PACKAGE_VALUE"].ToString();
                    noc5 = rdr2["DYN_NAME"].ToString();
                    noc6 = rdr2["DYN_VALUE"].ToString();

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
                                WHEN CREATED_ON <= '{formattedPOCreatedDate}' THEN 0
                                ELSE 1
                            END,
                            CASE
                                WHEN CREATED_ON <= '{formattedPOCreatedDate}' THEN CREATED_ON
                            END DESC,
                            CASE
                                WHEN CREATED_ON > '{formattedPOCreatedDate}' THEN CREATED_ON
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

                    //InvoiceTable.Rows.Add(VendorCode.ToString(), Address1.ToString(), Address2.ToString(), Address3.ToString(), PoNo.ToString(), PoDate, Quot.ToString(), DepartmentName.ToString(), Range.ToString(), Division.ToString(), Commissionerate.ToString(), Gstin.ToString(), serialno.ToString().Trim(), MaterialCode, Description, HSNCode, UOM.ToString(), Quantity, Rate, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate, discount.ToString(), amount, subTotal, TaxAmount, GrandTotal, AmountInwords, TermsConditions, noc1, noc2, STUFF_QTY1, STUFF_QTY2, STUFF_QTY3, STUFF_QTY4, STUFF_QTY5, STUFF_QTY6, STUFF_QTY7, STUFF_QTY8, STUFF_QTY9, STUFF_QTY10, RAW_MET_COST1, RAW_MET_COST2, RAW_MET_COST3, RAW_MET_COST4, RAW_MET_COST5, RAW_MET_COST6, RAW_MET_COST7, RAW_MET_COST8, noc3, noc4, noc5, noc6);
                    //InvoiceTable.Rows.Add(VendorCode.ToString(), Address1.ToString(), Address2.ToString(), Address3.ToString(), PoNo.ToString(), PoDate, Quot.ToString(), DepartmentName.ToString(), Range.ToString(), Division.ToString(), Commissionerate.ToString(), Gstin.ToString(), serialno.ToString().Trim(), MaterialCode, Description, HSNCode, UOM.ToString(), Quantity, Rate, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate, discount, amount, subTotal, TaxAmount, GrandTotal, AmountInwords, TermsConditions, noc1, noc2, STUFF_QTY1, STUFF_QTY2, STUFF_QTY3, STUFF_QTY4, STUFF_QTY5, STUFF_QTY6, STUFF_QTY7, STUFF_QTY8, STUFF_QTY9, STUFF_QTY10, RAW_MET_COST1, RAW_MET_COST2, RAW_MET_COST3, RAW_MET_COST4, RAW_MET_COST5, RAW_MET_COST6, RAW_MET_COST7, RAW_MET_COST8, noc3, noc4, noc5, noc6);
                    //InvoiceTable.Rows.Add(VendorCode.ToString(), Address1.ToString(), Address2.ToString(), Address3.ToString(), PoNo.ToString(), PoDate, Quot.ToString(), DepartmentName.ToString(), Range.ToString(), Division.ToString(), Commissionerate.ToString(), Gstin.ToString(), serialno.ToString().Trim(), MaterialCode, Description, HSNCode, UOM.ToString(), Quantity, Rate, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate, discount, amount, subTotal, TaxAmount, GrandTotal, AmountInwords, TermsConditions, noc1, noc2, STUFF_QTY1, STUFF_QTY2, STUFF_QTY3, STUFF_QTY4, STUFF_QTY5, STUFF_QTY6, STUFF_QTY7, STUFF_QTY8, STUFF_QTY9, STUFF_QTY10, RAW_MET_COST1, RAW_MET_COST2, RAW_MET_COST3, RAW_MET_COST4, RAW_MET_COST5, RAW_MET_COST6, RAW_MET_COST7, RAW_MET_COST8, noc3, noc4, noc5, noc6, Gstin, validityDate,ex11,ex12,ex13,ex14,ex15, ex16);
                    InvoiceTable.Rows.Add(VendorCode.ToString(), Address1.ToString(), Address2.ToString(), Address3.ToString(), PoNo.ToString(), PoDate, Quot.ToString(), DepartmentName.ToString(), Range.ToString(), Division.ToString(), Commissionerate.ToString(), Gstin.ToString(), serialno.ToString().Trim(), MaterialCode, Description, HSNCode, UOM.ToString(), Quantity, Rate, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate, discount, amount, subTotal, TaxAmount, GrandTotal, AmountInwords, TermsConditions, noc1, noc2, STUFF_QTY1, STUFF_QTY2, STUFF_QTY3, STUFF_QTY4, STUFF_QTY5, STUFF_QTY6, STUFF_QTY7, STUFF_QTY8, STUFF_QTY9, STUFF_QTY10, RAW_MET_COST1, RAW_MET_COST2, RAW_MET_COST3, RAW_MET_COST4, RAW_MET_COST5, RAW_MET_COST6, RAW_MET_COST7, RAW_MET_COST8, noc3, noc4, noc5, noc6, Gstin, validityDate, ex11, ex12, ex13, ex14, ex15, ex16, fullAddress, flatNo, stAndLm, vlgAndDist, gstNo);

                }
                rdr2.Close();

                List<DataTable> tables = new List<DataTable>();
                for (int i = 0; i < InvoiceTable.Rows.Count; i += 8)
                {
                    DataTable chunkTable = InvoiceTable.Clone();
                    int upperBound = Math.Min(i + 8, InvoiceTable.Rows.Count);
                    for (int j = i; j < upperBound; j++)
                    {
                        chunkTable.ImportRow(InvoiceTable.Rows[j]);
                    }
                    // Add dummy rows if less than 8
                    if (chunkTable.Rows.Count < 8)
                    {
                        for (int k = chunkTable.Rows.Count; k < 8; k++)
                        {
                            DataRow dummyRow = chunkTable.NewRow();
                            for (int col = 0; col < chunkTable.Columns.Count; col++)
                            {
                                if (chunkTable.Columns[col].DataType == typeof(decimal))
                                {
                                    dummyRow[col] = DBNull.Value;
                                }
                                else
                                {
                                    dummyRow[col] = string.Empty;
                                }
                            }
                            chunkTable.Rows.Add(dummyRow);
                        }
                    }
                    tables.Add(chunkTable);
                }
                // Generate PDF for each chunk
                List<byte[]> pdfPages = new List<byte[]>();
                foreach (DataTable table in tables)
                {
                    ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", table);
                    ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/PO.rdlc");
                    ReportViewer1.LocalReport.DataSources.Clear();
                    ReportViewer1.LocalReport.DataSources.Add(datasource1);
                    bool isLastPage = (tables.IndexOf(table) == tables.Count - 1); // true if last page
                    ReportParameter param = new ReportParameter("IsLastPoPage", isLastPage.ToString());
                    ReportViewer1.LocalReport.SetParameters(param);
                    ReportViewer1.LocalReport.Refresh();
                    string mimeType, encoding, extension;
                    string[] streamids;
                    Microsoft.Reporting.WebForms.Warning[] warnings;
                    byte[] singlePdf = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);
                    pdfPages.Add(singlePdf);
                }
                // Merge all PDFs into a single file
                using (MemoryStream ms = new MemoryStream())
                {
                    Document document = new Document();
                    PdfCopy copy = new PdfCopy(document, ms);
                    document.Open();

                    for (int copyCount = 0; copyCount < 1; copyCount++) // Add pages 4 times
                    {
                        foreach (byte[] pdf in pdfPages)
                        {
                            PdfReader reader = new PdfReader(pdf);
                            for (int j = 1; j <= reader.NumberOfPages; j++)
                            {
                                copy.AddPage(copy.GetImportedPage(reader, j));
                            }
                            reader.Close();
                        }
                    }

                    document.Close();
                    byte[] finalPdf = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=PO.pdf");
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
            Response.Redirect("PURCHASE_ORDER.aspx");
        }

        private DataTable CreateGridTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PartNo");
            dt.Columns.Add("PartName");
            dt.Columns.Add("UOM");
            dt.Columns.Add("HSNCode");
            dt.Columns.Add("Rate");
            dt.Columns.Add("Qty");
            return dt;
        }

        //protected void Add_Click(object sender, EventArgs e)
        //{
        //    int selectedId = Convert.ToInt32(ddlpartno.SelectedValue);

        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("select * from PART_MASTER where ID = '" + selectedId + "'  ", con);
        //    SqlDataAdapter da = new SqlDataAdapter(cmd);
        //    DataSet ds = new DataSet();
        //    da.Fill(ds);
        //    con.Close();
        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        gvDetails.DataSource = ds;
        //        gvDetails.DataBind();
        //        gvDetails.Visible = true;
        //        savePrint.Visible = true;
        //        clear.Visible = true;
        //    }
        //    else
        //    {
        //        lbalert.Visible = true;
        //        lbalert.Text = Alerts.Notfound;
        //        gvDetails.Visible = false;
        //    }

        //    return;
        //}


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
            else if (ddlpotype.SelectedItem.Text.Trim() == "Select PO Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select PO Type";
                ddlpotype.Focus();

                return;
            }
            else if (string.IsNullOrWhiteSpace(txtexpirydate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Expiry Date ";
                txtexpirydate.Focus();

                return;
            }
            else if (string.IsNullOrWhiteSpace(txtTermsConditions.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Terms and Conditions";
                txtTermsConditions.Focus();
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
            if (ddldep.SelectedItem.Text == "Select Department")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Departmet";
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
            //string enteredRate = txtrate.Text.Trim();

            if (!partData.Columns.Contains("RATE"))
                partData.Columns.Add("RATE", typeof(decimal));

            partData.Rows[0]["RATE"] = Convert.ToDecimal(enteredRate);


            // Get part details
            string partNo = partData.Rows[0]["PART_NO"].ToString();
            string partName = partData.Rows[0]["PART_NAME"].ToString();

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
            //if(qty == "0")
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Enter Qty > 0";
            //     return;
            //}
            partData.Columns.Add("STUFF_QTY"); // For Qty and PO Qty
            partData.Rows[0]["STUFF_QTY"] = qty;

            // Save or append to ViewState
            if (gvData == null)
            {
                gvData = partData.Clone(); // Copy structure
            }
            gvData.ImportRow(partData.Rows[0]);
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

