using HSMI_E2MS;
using iTextSharp.text.pdf;
using Microsoft.Reporting.WebForms;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Web;

namespace IERP
{
    public partial class MANUAL_DC : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        public string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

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
            Save.Visible = false;

            if (!IsPostBack)
            {
                DEPART();
                COMP();
                TAX();
                part();


                DataTable dt = new DataTable();
                dt.Columns.Add("PART_ID");
                dt.Columns.Add("PART_NAME");
                dt.Columns.Add("HSN_CODE");
                dt.Columns.Add("UOM");
                dt.Columns.Add("PRICE");
                dt.Columns.Add("QTY");
                dt.Columns.Add("SGST_RATE");
                dt.Columns.Add("CGST_RATE");
                dt.Columns.Add("IGST_RATE");
                dt.Columns.Add("ASS_VALUE");

                dt.Columns.Add("ISSUE WEIGHT");
                dt.Columns.Add("SCRAP");
                ViewState["Data"] = dt;
                BindGridView();

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }

            }
            GridRefresh();
            //lbl_dcerror.Visible = false;
            part();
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
            string permission = arr[85];
            if (permission == "2")
            {
                Add.Visible = true;
                Clear.Visible = true;
                //Save.Visible = true;
                Update.Visible = true;
            }
            else
            {
                Add.Visible = false;
                Clear.Visible = false;
                //Save.Visible = false;
                Update.Visible = false;
            }
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges(userId);
                if (privileges.Length < 108)
                {
                    return;
                }
                string permission1 = privileges[86]; // Assuming permission is at index 0
                string permission2 = privileges[86];
                TableCell actionCell = e.Row.Cells[7];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "editcmd");

                if (editButton != null && editButton.Text != "0")
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }


        
        public void part()
        {
            string query = "select ID, PART_NO,(ISNULL(PART_NO,'') + ' | ' + ISNULL(PART_NAME,'')) as PART_DATA from PART_MASTER";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    ddlpartno.DataSource = dt;
                    ddlpartno.DataTextField = "PART_DATA"; // Display text
                    ddlpartno.DataValueField = "PART_NO";     // Value
                    ddlpartno.DataBind();

                }
                catch (Exception ex)
                {
                    // Show in page instead of console
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
                }
                finally
                {
                    con.Close();
                }
            }
        }


        public void TAX()
        {
            if (!IsPostBack)
            {
                string taxtype = "Select [TAX_TYPE] From  [TAX_MASTER] ";
                SqlDataReader tax_rdr = Utilities.executeQuery(taxtype);
                if (tax_rdr.HasRows)
                {
                    dd_Taxtype.DataSource = tax_rdr;
                    dd_Taxtype.DataTextField = "TAX_TYPE";
                    dd_Taxtype.DataBind();
                }
            }
        }
        public void COMP()
        {
            if (!IsPostBack)
            {
                string customer = "Select  distinct [COMP_ID], [COMP_NAME] From  [CUSTOMER_MASTER] ";
                SqlDataReader c_rdr = Utilities.executeQuery(customer);
                if (c_rdr.HasRows)
                {
                    DataTable datatable = new DataTable();
                    datatable.Load(c_rdr);

                    // Create a new column to hold the concatenated value
                    datatable.Columns.Add("DisplayValue", typeof(string), "[COMP_ID] + ' || ' + [COMP_NAME]");
                    dd_Customer.DataSource = datatable;
                    dd_Customer.DataTextField = "DisplayValue";
                    dd_Customer.DataValueField = "COMP_ID";
                    dd_Customer.DataBind();
                }
            }
        }

        public void DEPART()
        {
            if (!IsPostBack)
            {
                string query = "SELECT DISTINCT ID, DEPT_NAME AS [DEPARTMENT_WITH_DIVISION] FROM DEPARTMENT_MASTER";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dd_Department.DataSource = dt;
                        dd_Department.DataTextField = "DEPARTMENT_WITH_DIVISION"; // What the user sees
                        dd_Department.DataValueField = "ID";             // The unique value
                        dd_Department.DataBind();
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

                // Add a default "Select" option
                dd_Department.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Department", ""));
                //string depttype = "Select [DEPARTMENT_NAME], [DIVISION_NAME] From [DEPARTMENT_NAME] ";
                //SqlDataReader dept_rdr = Utilities.executeQuery(depttype);
                //if (dept_rdr.HasRows)
                //{
                //    DataTable dtt = new DataTable();
                //    dtt.Load(dept_rdr);

                //    // Create a new column to hold the concatenated value
                //    dtt.Columns.Add("DisplayValue", typeof(string), "[DEPARTMENT_NAME] + ' || ' + [DIVISION_NAME]");

                //    dd_Department.DataSource = dtt;
                //    dd_Department.DataTextField = "DisplayValue";
                //    dd_Department.DataValueField = "DEPARTMENT_NAME";
                //    dd_Department.DataBind();

            }
        }

        private void GridRefresh()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select top 20 *, d.[DC_NO], d.[DC_DATE], d.[COMPANY_ID], d.[DC_TYPE], d.[TAX_TYPE],c.[COMP_NAME]  From [CUSTOMER_MASTER] as c inner join [DC] as d ON c.[COMP_ID] = d.[COMPANY_ID] where d.[STATUS] ='DC' ORDER BY d.[ID] DESC; ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GridViewDisplay.DataSource = ds;
                GridViewDisplay.DataBind();
                GridViewDisplay.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridViewDisplay.DataSource = ds;
                GridViewDisplay.DataBind();
                int columncount = GridViewDisplay.Rows[0].Cells.Count;
                GridViewDisplay.Rows[0].Cells.Clear();
                GridViewDisplay.Rows[0].Cells.Add(new TableCell());
                GridViewDisplay.Rows[0].Cells[0].ColumnSpan = columncount;
                GridViewDisplay.Rows[0].Cells[0].Text = "No Records Found";
            }
            GridViewDisplay.UseAccessibleHeader = true;
            GridViewDisplay.HeaderRow.TableSection = TableRowSection.TableHeader;
            return;
        }

        protected void dd_Customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveVisible();
        }
        protected void dd_Department_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveVisible();
        }

        protected void dd_Taxtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            string taxtype = dd_Taxtype.SelectedValue;
            if (taxtype != "0")
            {
                string query = " SELECT [sgst],[cgst],[igst] FROM [TAX_MASTER] WHERE [TAX_TYPE] ='" + taxtype + "' ";
                SqlDataReader rdr = Utilities.executeQuery(query);
                if (rdr.Read())
                {
                    txtsgst.Text = rdr["sgst"].ToString();
                    txtcgst.Text = rdr["cgst"].ToString();
                    txtigst.Text = rdr["igst"].ToString();
                }
            }

            SaveVisible();
        }

        

        public string driverName = "";
      

        public decimal totalValue;
        public decimal sgstamnt;
        public decimal cgstamnt;
        public decimal igstamnt;
        protected void Add_Click(object sender, EventArgs e)
        {
            lbl_dcerror.Visible = true;

            if (_return.Checked == false && nonreturn.Checked == false)
            {
                lbl_dcerror.Text = "Choose DC Type!";
                return;
            }
            if (dd_Customer.SelectedItem.Text.Trim() == "Select Customer")
            {
                lbl_dcerror.Text = "Select Customer!";
                dd_Customer.Focus();
                return;
            }
            if (txttrans.Text == "")
            {
                lbl_dcerror.Text = "Enter Transport!";
                txttrans.Focus();
                return;
            }
            if (txtveh.Text.Trim() == "")
            {
                lbl_dcerror.Text = "Enter Vehicle Number!";
                txtveh.Focus();
                return;
            }

            if (dd_Department.SelectedItem.Text.Trim() == "Select Department")
            {
                lbl_dcerror.Text = "Select Department!";
                dd_Department.Focus();
                return;
            }
            if (dd_Taxtype.SelectedItem.Text.Trim() == "Select Tax Type")
            {
                lbl_dcerror.Text = "Select Tax Type!";
                dd_Taxtype.Focus();
                return;
            }
            if (ddlpartno.SelectedItem.Text.Trim() == "Select Part No/Name")
            {
                lbl_dcerror.Text = "Select Part No/Name";
                ddlpartno.Focus();
                return;
            }

            //if (ddl_productname.SelectedItem.Text.Trim() == "Select Product Name")
            //{
            //    lbl_dcerror.Text = "Select Product Name!";
            //    ddl_productname.Focus();
            //    return;
            //}
            if (txtquantity.Text == "")
            {
                lbl_dcerror.Text = "Enter the Quantity!";
                txtquantity.Focus();
                return;
            }
            if (txtprice.Text == "")
            {
                lbl_dcerror.Text = "Enter the Price!";
                txtprice.Focus();
                return;
            }

            DataTable dtgridview = ViewState["Data"] as DataTable;
            if (dtgridview != null)
            {
                DataRow dr2 = dtgridview.NewRow();

                //string selectedValue = ddl_productname.SelectedItem.Text;
                // Split the value based on "||"
                //string[] parts = selectedValue.Split(new string[] { "||" }, StringSplitOptions.None);
                //string partNumber = parts[0].Trim();
                //string partName = parts.Length > 1 ? parts[1].Trim() : string.Empty;

                // Assign values
                string selectedValue = ddlpartno.SelectedItem.Text;
                string[] parts = selectedValue.Split('|');
                string partNumber = parts[0].Trim();  // 0th part → Part No
                string partName = parts.Length > 1 ? parts[1].Trim() : ""; // 1st part → Part Name
                //string partNumber = txtproname.Text.Trim();
                //string partName = txtproname.Text.Trim();

                dr2["PART_ID"] = partNumber;
                dr2["PART_NAME"] = partName;
                dr2["HSN_CODE"] = txthsncode.Text;
                dr2["UOM"] = txtuom.Text;
                dr2["PRICE"] = txtprice.Text;
                dr2["QTY"] = txtquantity.Text;

                decimal uomValue;
                decimal priceValue;
                bool _quantity = decimal.TryParse(txtquantity.Text, out uomValue);
                bool _price = decimal.TryParse(txtprice.Text, out priceValue);
                if (_quantity && _price)
                {
                    totalValue = uomValue * priceValue;
                    dr2["ASS_VALUE"] = totalValue.ToString("0.00");
                }

                sgstamnt = Convert.ToDecimal(((totalValue * Convert.ToDecimal(txtsgst.Text)) / 100).ToString("0.00"));
                cgstamnt = Convert.ToDecimal(((totalValue * Convert.ToDecimal(txtcgst.Text)) / 100).ToString("0.00"));
                igstamnt = Convert.ToDecimal(((totalValue * Convert.ToDecimal(txtigst.Text)) / 100).ToString("0.00"));

                dr2["SGST_RATE"] = sgstamnt;
                dr2["CGST_RATE"] = cgstamnt;
                dr2["IGST_RATE"] = igstamnt;



                dr2["ISSUE WEIGHT"] = 0;
                dr2["SCRAP"] = 0;

                // Add the new row to the DataTable
                dtgridview.Rows.Add(dr2);

                // Update ViewState
                ViewState["Data"] = dtgridview;
                ddlpartno.SelectedIndex = 0;
                txthsncode.Text = "";
                txtuom.Text = "";
                txtprice.Text = "";
                txtquantity.Text = "";
                BindGridView();

                if (Grid_View.Rows.Count > 0)
                {
                    Save.Visible = true;
                }
                else
                {
                    Save.Visible = false;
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
        
                            txthsncode.Text = rdr["CHAPTER_HEADING"].ToString();

                            hsnCode = rdr["CHAPTER_HEADING"].ToString();
                        }
                        else
                        {
                            txtuom.Text = "";
 
                            txthsncode.Text = "";
                        }

                        // CLOSE READER BEFORE CALLING ANY OTHER QUERY
                        rdr.Close();

                        // 🔥 Now safely load TAX TYPE
                        if (!string.IsNullOrEmpty(hsnCode))
                        {
                            //LoadTaxTypeByHSN(hsnCode);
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
                txthsncode.Text = "";
                dd_Taxtype.Items.Clear();
                dd_Taxtype.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
            }
        }

        //public void LoadTaxTypeByHSN(string hsnCode)
        //{
        //    try
        //    {
        //        SqlCommand cmd = new SqlCommand("SELECT ID, HSN_CODE,TAX_TYPE, sgst, cgst, igst FROM TAX_MASTER WHERE HSN_CODE = @HSN", con);


        //        cmd.Parameters.AddWithValue("@HSN", hsnCode);

        //        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        DataTable dt = new DataTable();
        //        da.Fill(dt);

        //        // Clear old items
        //        dd_Taxtype.Items.Clear();
        //        dd_Taxtype.Items.Add(new System.Web.UI.WebControls.ListItem("Tax Type", "0"));

        //        dd_Taxtype.DataSource = dt;
        //        dd_Taxtype.DataTextField = "TAX_TYPE";
        //        dd_Taxtype.DataValueField = "TAX_TYPE";
        //        dd_Taxtype.DataBind();

        //        if (dt.Rows.Count > 0)
        //        {
        //            // Auto-select first tax type
        //            dd_Taxtype.SelectedValue = dt.Rows[0]["TAX_TYPE"].ToString();

        //            // 🔥 DIRECTLY STORE SGST/CGST/IGST HERE itself
        //            ViewState["sgst"] = dt.Rows[0]["sgst"].ToString();
        //            ViewState["cgst"] = dt.Rows[0]["cgst"].ToString();
        //            ViewState["igst"] = dt.Rows[0]["igst"].ToString();
        //        }
        //        //dd_Taxtype.Enabled = true;
        //        // Read-only
        //        if (dt.Rows.Count > 1)
        //        {
        //            // More than one tax type → user should select
        //            //dd_Taxtype.Enabled = true;
        //            string taxtype = dd_Taxtype.SelectedValue;
        //            if (taxtype != "0")
        //            {
        //                string query = " SELECT [sgst],[cgst],[igst] FROM [TAX_MASTER] WHERE [TAX_TYPE] ='" + taxtype + "' ";
        //                SqlDataReader rdr = Utilities.executeQuery(query);
        //                if (rdr.Read())
        //                {
        //                    txtsgst.Text = rdr["sgst"].ToString();
        //                    txtcgst.Text = rdr["cgst"].ToString();
        //                    txtigst.Text = rdr["igst"].ToString();
        //                }
        //            }
        //        }
        //        else
        //        {
        //            // Only one tax type → lock dropdown
        //            //dd_Taxtype.Enabled = false;
        //            string taxtype = dd_Taxtype.SelectedValue;
        //            if (taxtype != "0")
        //            {
        //                string query = " SELECT [sgst],[cgst],[igst] FROM [TAX_MASTER] WHERE [TAX_TYPE] ='" + taxtype + "' ";
        //                SqlDataReader rdr = Utilities.executeQuery(query);
        //                if (rdr.Read())
        //                {
        //                    txtsgst.Text = rdr["sgst"].ToString();
        //                    txtcgst.Text = rdr["cgst"].ToString();
        //                    txtigst.Text = rdr["igst"].ToString();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}
        private void BindGridView()
        {
            Grid_View.DataSource = ViewState["Data"] as DataTable;
            Grid_View.DataBind();
        }

        protected void Grid_View_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = ViewState["Data"] as DataTable;
            if (dt != null)
            {
                dt.Rows[e.RowIndex].Delete();
                ViewState["Data"] = dt;
                BindGridView();
            }
            SaveVisible();
        }

        public decimal t_sgst;
        public decimal t_cgst;
        public decimal t_igst;
        public decimal totaltaxamount;
        private string GetCurrentFinancialYear()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            int endYear = startYear + 1;
            return (startYear % 100).ToString("D2") + (endYear % 100).ToString("D2");
        }
        protected void Save_Click(object sender, EventArgs e)
        {
            if ((Grid_View.Rows.Count == 0))
            {
                lbl_dcerror.Text = "No Data Available to Save!";
                return;
            }

            string DC_No = "";
            string DC_Type = string.Empty;
            decimal cgstValue = 0;
            decimal sgstValue = 0;
            decimal igstValue = 0;
            decimal totalamount = 0;
            decimal totalnetamount = 0;

            if (_return.Checked)
            {
                DC_Type = "RETURNABLE";
            }
            else if (nonreturn.Checked)
            {
                DC_Type = "NON-RETURNABLE";
            }

            string financialYear = GetCurrentFinancialYear(); // e.g., "2526"
            DC_No = "DC" + financialYear + "00000001"; // Fallback

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                con.Open();
                SqlTransaction transaction = null;
                try
                {
                    transaction = con.BeginTransaction();

                    // Generate DC_No
                    string countQry = "SELECT COUNT(*) AS count FROM [DC_DETAILS]";
                    using (SqlCommand countCmd = new SqlCommand(countQry, con, transaction))
                    {
                        string row_count_final = countCmd.ExecuteScalar().ToString();
                        if (row_count_final == "0")
                        {
                            DC_No = "DC" + financialYear + "00000001";
                        }
                        else
                        {
                            string qry1 = "SELECT TOP 1 DC_NO FROM [DC_DETAILS] WHERE DC_NO LIKE @prefix + '%' ORDER BY DC_NO DESC";
                            using (SqlCommand cmd = new SqlCommand(qry1, con, transaction))
                            {
                                string prefix = "DC" + financialYear;
                                cmd.Parameters.AddWithValue("@prefix", prefix);
                                using (SqlDataReader rdr1 = cmd.ExecuteReader())
                                {
                                    if (rdr1.Read())
                                    {
                                        string lastDCNo = rdr1["DC_NO"].ToString();
                                        string numberPart = lastDCNo.Substring(lastDCNo.Length - 8);
                                        if (long.TryParse(numberPart, out long lastSeq))
                                        {
                                            long nextSeq = lastSeq + 1;
                                            DC_No = prefix + nextSeq.ToString("D8");
                                        }
                                        else
                                        {
                                            DC_No = prefix + "00000001";
                                        }
                                    }
                                    else
                                    {
                                        DC_No = prefix + "00000001";
                                    }
                                }
                            }
                        }
                    }

                    // Process each row in GridView
                    foreach (GridViewRow row in Grid_View.Rows)
                    {
                        string partID = row.Cells[1].Text;
                        string partName = HttpUtility.HtmlDecode(row.Cells[2].Text);
                        string hsnCode = row.Cells[3].Text;
                        string uom = row.Cells[4].Text;
                        string price = row.Cells[5].Text;
                        string quantity = row.Cells[6].Text;
                        decimal sgst = GetDecimal(row.Cells[7].Text);
                        decimal cgst = GetDecimal(row.Cells[8].Text);
                        decimal igst = GetDecimal(row.Cells[9].Text);
                        decimal assValue = GetDecimal(row.Cells[10].Text);
                        decimal issueWeight = GetDecimal(row.Cells[11].Text);
                        decimal scrap = GetDecimal(row.Cells[12].Text);
                        decimal _netamount = sgst + cgst + igst + assValue;

                        if (!double.TryParse(quantity, out double issueQty) || issueQty <= 0)
                        {
                            lbl_dcerror.Visible = true;
                            lbl_dcerror.Text = "Invalid Quantity for PART_NO: " + partID;
                            transaction.Rollback();
                            Grid_View.DataSource = null;
                            Grid_View.DataBind();
                            return;
                        }

                        // === FIXED: Pass transaction here ===
                        string partType = "";
                        string partQuery = "SELECT type FROM PART_MASTER WHERE PART_NO = @PART_NO";
                        using (SqlCommand cmdPart = new SqlCommand(partQuery, con, transaction))
                        {
                            cmdPart.Parameters.AddWithValue("@PART_NO", partID);
                            object result = cmdPart.ExecuteScalar();
                            partType = result != null ? result.ToString().Trim() : string.Empty;
                        }

                        // Get current stock
                        string stockQuery = "SELECT ISNULL(QTY, 0) FROM STOCK WHERE PART_ID = @PartNo";
                        using (SqlCommand stockCmd = new SqlCommand(stockQuery, con, transaction))
                        {
                            stockCmd.Parameters.AddWithValue("@PartNo", partID);
                            double stockQty = Convert.ToDouble(stockCmd.ExecuteScalar());

                            double availableQty = 0;
                            DataTable dt = new DataTable();
                            List<string> grNos = new List<string>();
                            double totalDeducted = 0;

                            bool isFGorSubFG = (partType == "FINISHED GOODS" || partType == "SUB-FG");

                            if (isFGorSubFG)
                            {
                                // Only STOCK table for FG & Sub-FG
                                availableQty = stockQty;
                                totalDeducted = issueQty;
                            }
                            else
                            {
                                // Full FIFO logic for other parts
                                string storeQuery = @"
                            SELECT GRN.GR_NO, GRN.GR_DATE, GRN.PART_NO, ST.QTY, ST.ID
                            FROM GOODS_RECEIPT_DETAILS GRN
                            JOIN STORE_TRANSACTION ST ON GRN.GR_NO = ST.GR_NO AND GRN.PART_NO = ST.PART_NO
                            WHERE GRN.PART_NO = @PartNo AND ST.QTY > 0
                            ORDER BY GRN.GR_DATE ASC";

                                using (SqlCommand storeCmd = new SqlCommand(storeQuery, con, transaction))
                                {
                                    storeCmd.Parameters.AddWithValue("@PartNo", partID);
                                    using (SqlDataAdapter da = new SqlDataAdapter(storeCmd))
                                    {
                                        da.Fill(dt);
                                    }
                                }

                                double storeQty = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    storeQty += Convert.ToDouble(dr["QTY"]);
                                }

                                availableQty = Math.Min(stockQty, storeQty);

                                double remaining = issueQty;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    if (remaining <= 0) break;

                                    double thisQty = Convert.ToDouble(dr["QTY"]);
                                    double deductThis = Math.Min(thisQty, remaining);

                                    string updateStoreQuery = "UPDATE STORE_TRANSACTION SET QTY = QTY - @Deduct WHERE ID = @ID";
                                    using (SqlCommand updateStoreCmd = new SqlCommand(updateStoreQuery, con, transaction))
                                    {
                                        updateStoreCmd.Parameters.AddWithValue("@Deduct", deductThis);
                                        updateStoreCmd.Parameters.AddWithValue("@ID", dr["ID"]);
                                        updateStoreCmd.ExecuteNonQuery();
                                    }

                                    grNos.Add(dr["GR_NO"].ToString());
                                    remaining -= deductThis;
                                    totalDeducted += deductThis;
                                }
                            }

                            // Availability check
                            if (issueQty > availableQty)
                            {
                                lbl_dcerror.Text = "Insufficient Stock for PART_NO: " + partID;
                                transaction.Rollback();
                                //Grid_View.DataSource = null;
                                //Grid_View.DataBind();
                                return;
                            }

                            // Deduct from STOCK table
                            if (totalDeducted > 0)
                            {
                                string updateStockQuery = "UPDATE STOCK SET QTY = QTY - @Deduct WHERE PART_ID = @PartNo";
                                using (SqlCommand updateStockCmd = new SqlCommand(updateStockQuery, con, transaction))
                                {
                                    updateStockCmd.Parameters.AddWithValue("@Deduct", totalDeducted);
                                    updateStockCmd.Parameters.AddWithValue("@PartNo", partID);
                                    updateStockCmd.ExecuteNonQuery();
                                }

                                // STOCK_LEDGER update (unchanged)
                                if (!string.IsNullOrEmpty(partID))
                                {
                                    DateTime currentDate = DateTime.Today;

                                    string checkLedgerQuery = @"
                                SELECT COUNT(*)
                                FROM STOCK_LEDGER
                                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

                                    bool ledgerRecordExists = false;
                                    using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, con, transaction))
                                    {
                                        checkLedgerCmd.Parameters.AddWithValue("@PartNo", partID);
                                        checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                        ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                                    }

                                    decimal openingStockQty = 0;
                                    decimal openingStockValue = 0;
                                    string previousDayQuery = @"
                                SELECT TOP 1 ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
                                FROM STOCK_LEDGER
                                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
                                GROUP BY CAST([TIMESTAMP] AS DATE)
                                ORDER BY CAST([TIMESTAMP] AS DATE) DESC";

                                    using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, con, transaction))
                                    {
                                        previousDayCmd.Parameters.AddWithValue("@PartNo", partID);
                                        previousDayCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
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
                                        string updateLedgerQuery = @"
                                    UPDATE STOCK_LEDGER
                                    SET ISSUED_QTY = ISNULL(ISSUED_QTY, 0) + @IssuedQty,
                                        [TIMESTAMP] = @Now,
                                        USER_STAMP = @User
                                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";

                                        using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, con, transaction))
                                        {
                                            updateLedgerCmd.Parameters.AddWithValue("@IssuedQty", (decimal)totalDeducted);
                                            updateLedgerCmd.Parameters.AddWithValue("@PartNo", partID);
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
                                     ISSUED_QTY, RETURN_QTY, RETURN_VALUE, [TIMESTAMP], USER_STAMP)
                                    VALUES
                                    (@PartNo, @OpeningStockQty, @OpeningStockValue, 0, 0,
                                     @IssuedQty, 0, 0, @Now, @User)";

                                        using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, con, transaction))
                                        {
                                            insertLedgerCmd.Parameters.AddWithValue("@PartNo", partID);
                                            insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                            insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                            insertLedgerCmd.Parameters.AddWithValue("@IssuedQty", (decimal)totalDeducted);
                                            insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                            insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                            insertLedgerCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            // Insert into DC_DETAILS
                            string selectedDate1 = txtdate.Text;
                            DateTime parsedDate1 = DateTime.Parse(selectedDate1);
                            string formattedDate1 = parsedDate1.ToString("yyyy-MM-dd");

                            string grNo = string.Join(",", grNos);

                            string dcdetails = "INSERT INTO [DC_DETAILS] ([DC_NO],[DC_DATE],[CHALLAN_DATE],[PART_NO],[PART_NAME],[UOM],[RATE],[QTY],[HSN_CODE],[ASS_VALUE],[SGST_RATE],[CGST_RATE],[IGST_RATE],[TOTAL_AMT],[NET_AMT],[DELIVERED_QTY],[BAL_QTY],[STATUS],[USERSTAMP],[TIMESTAMP],[CREATEDBY],[ISSUE_WT],[SCRAP],[GR_NO]) " +
                                "VALUES (@DC_NO, @DC_DATE, @CHALLAN_DATE, @PART_NO, @PART_NAME, @UOM, @RATE, @QTY, @HSN_CODE, @ASS_VALUE, @SGST_RATE, @CGST_RATE, @IGST_RATE, @TOTAL_AMT, @NET_AMT, @DELIVERED_QTY, @BAL_QTY, @STATUS, @USERSTAMP, @TIMESTAMP, @CREATEDBY, @ISSUE_WT, @SCRAP, @GR_NO)";

                            using (SqlCommand dcDetailsCmd = new SqlCommand(dcdetails, con, transaction))
                            {
                                dcDetailsCmd.Parameters.AddWithValue("@DC_NO", DC_No);
                                dcDetailsCmd.Parameters.AddWithValue("@DC_DATE", DateTime.Now);
                                dcDetailsCmd.Parameters.AddWithValue("@CHALLAN_DATE", formattedDate1);
                                dcDetailsCmd.Parameters.AddWithValue("@PART_NO", partID);
                                dcDetailsCmd.Parameters.AddWithValue("@PART_NAME", partName);
                                dcDetailsCmd.Parameters.AddWithValue("@UOM", uom);
                                dcDetailsCmd.Parameters.AddWithValue("@RATE", price);
                                dcDetailsCmd.Parameters.AddWithValue("@QTY", quantity);
                                dcDetailsCmd.Parameters.AddWithValue("@HSN_CODE", hsnCode);
                                dcDetailsCmd.Parameters.AddWithValue("@ASS_VALUE", assValue);
                                dcDetailsCmd.Parameters.AddWithValue("@SGST_RATE", sgst);
                                dcDetailsCmd.Parameters.AddWithValue("@CGST_RATE", cgst);
                                dcDetailsCmd.Parameters.AddWithValue("@IGST_RATE", igst);
                                dcDetailsCmd.Parameters.AddWithValue("@TOTAL_AMT", assValue);
                                dcDetailsCmd.Parameters.AddWithValue("@NET_AMT", _netamount);
                                dcDetailsCmd.Parameters.AddWithValue("@DELIVERED_QTY", quantity);
                                dcDetailsCmd.Parameters.AddWithValue("@BAL_QTY", quantity);
                                dcDetailsCmd.Parameters.AddWithValue("@STATUS", "DC");
                                dcDetailsCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                dcDetailsCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                                dcDetailsCmd.Parameters.AddWithValue("@CREATEDBY", lbusername.Text);
                                dcDetailsCmd.Parameters.AddWithValue("@ISSUE_WT", issueWeight);
                                dcDetailsCmd.Parameters.AddWithValue("@SCRAP", scrap);
                                dcDetailsCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                dcDetailsCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Insert DC Header (unchanged)
                    string selectedValue = dd_Customer.SelectedItem.Text;
                    string[] parts = selectedValue.Split(new string[] { "||" }, StringSplitOptions.None);
                    string compid = parts[0].Trim();

                    string selecteddepartment = dd_Department.SelectedItem.Text;
                    string[] department = selecteddepartment.Split(new string[] { "||" }, StringSplitOptions.None);
                    string departmentname = department[0].Trim();
                    string divisionname = department.Length > 1 ? department[1].Trim() : string.Empty;

                    string assvalue = "SELECT SUM([CGST_RATE]) AS Cgstvalue, SUM([SGST_RATE]) AS Sgstvalue, SUM([IGST_RATE]) AS Igstvalue, SUM([TOTAL_AMT]) AS TotalAmount, SUM([NET_AMT]) AS netamt FROM [DC_DETAILS] WHERE [DC_NO] = @DC_NO";
                    using (SqlCommand assValueCmd = new SqlCommand(assvalue, con, transaction))
                    {
                        assValueCmd.Parameters.AddWithValue("@DC_NO", DC_No);
                        using (SqlDataReader rdr = assValueCmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                cgstValue = rdr["Cgstvalue"] != DBNull.Value ? Convert.ToDecimal(rdr["Cgstvalue"]) : 0;
                                sgstValue = rdr["Sgstvalue"] != DBNull.Value ? Convert.ToDecimal(rdr["Sgstvalue"]) : 0;
                                igstValue = rdr["Igstvalue"] != DBNull.Value ? Convert.ToDecimal(rdr["Igstvalue"]) : 0;
                                totalamount = rdr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalAmount"]) : 0;
                                totalnetamount = rdr["netamt"] != DBNull.Value ? Convert.ToDecimal(rdr["netamt"]) : 0;
                            }
                        }
                    }

                    string selectedDate = txtdate.Text;
                    DateTime parsedDate = DateTime.Parse(selectedDate);
                    string formattedDate = parsedDate.ToString("yyyy-MM-dd");

                    string dcheader = "INSERT INTO [DC] ([DC_TYPE],[DC_NO],[DC_DATE],[CHALLAN_DATE],[COMPANY_ID],[TAX_TYPE],[VEHICLE_NO],[DEPARTMENT],[DIVISION],[DRIVER_NAME],[CGST_PER],[SGST_PER],[IGST_PER],[CGST_AMT],[SGST_AMT],[IGST_AMT],[TOTAL_AMT],[NET_AMT],[STATUS],[USERSTAMP],[TIMESTAMP],[CREATEDBY],ATTR1,REQUEST_PER,RESPONSE_PER,REQ_INVNO) " +
                        "VALUES (@DC_TYPE, @DC_NO, @DC_DATE, @CHALLAN_DATE, @COMPANY_ID, @TAX_TYPE, @VEHICLE_NO, @DEPARTMENT, @DIVISION, @DRIVER_NAME, @CGST_PER, @SGST_PER, @IGST_PER, @CGST_AMT, @SGST_AMT, @IGST_AMT, @TOTAL_AMT, @NET_AMT, @STATUS, @USERSTAMP, @TIMESTAMP, @CREATEDBY, @ATTR1, @REQUEST_PER, @RESPONSE_PER, @REQ_INVNO)";

                    using (SqlCommand dcHeaderCmd = new SqlCommand(dcheader, con, transaction))
                    {
                        dcHeaderCmd.Parameters.AddWithValue("@DC_TYPE", DC_Type);
                        dcHeaderCmd.Parameters.AddWithValue("@DC_NO", DC_No);
                        dcHeaderCmd.Parameters.AddWithValue("@DC_DATE", DateTime.Now);
                        dcHeaderCmd.Parameters.AddWithValue("@CHALLAN_DATE", formattedDate);
                        dcHeaderCmd.Parameters.AddWithValue("@COMPANY_ID", compid);
                        dcHeaderCmd.Parameters.AddWithValue("@TAX_TYPE", dd_Taxtype.SelectedValue);
                        dcHeaderCmd.Parameters.AddWithValue("@VEHICLE_NO", txtveh.Text.Trim());
                        dcHeaderCmd.Parameters.AddWithValue("@DEPARTMENT", departmentname);
                        dcHeaderCmd.Parameters.AddWithValue("@DIVISION", divisionname);
                        dcHeaderCmd.Parameters.AddWithValue("@DRIVER_NAME", driverName ?? "");
                        dcHeaderCmd.Parameters.AddWithValue("@CGST_PER", txtcgst.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@SGST_PER", txtsgst.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@IGST_PER", txtigst.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@CGST_AMT", cgstValue);
                        dcHeaderCmd.Parameters.AddWithValue("@SGST_AMT", sgstValue);
                        dcHeaderCmd.Parameters.AddWithValue("@IGST_AMT", igstValue);
                        dcHeaderCmd.Parameters.AddWithValue("@TOTAL_AMT", totalamount);
                        dcHeaderCmd.Parameters.AddWithValue("@NET_AMT", totalnetamount);
                        dcHeaderCmd.Parameters.AddWithValue("@STATUS", "DC");
                        dcHeaderCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                        dcHeaderCmd.Parameters.AddWithValue("@CREATEDBY", lbusername.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@ATTR1", txtremark.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@REQUEST_PER", txtrequest.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@RESPONSE_PER", txtresponse.Text);
                        dcHeaderCmd.Parameters.AddWithValue("@REQ_INVNO", txtreqno.Text);
                        dcHeaderCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    DataTable dataTable = ViewState["Data"] as DataTable;
                    if (dataTable != null)
                    {
                        dataTable.Rows.Clear();
                        ViewState["Data"] = dataTable;
                    }
                    Grid_View.DataSource = dataTable;
                    Grid_View.DataBind();
                    GridRefresh();
                    Response.Redirect("MANUAL_DC.aspx");
                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();
                    Save.Visible = true;
                    Utilities.LogErrors(ex);
                    lbl_dcerror.Text = "Error saving data: " + ex.Message;
                }
            }
        }
        decimal GetDecimal(string value)
        {
            value = HttpUtility.HtmlDecode(value)
                    .Replace("&nbsp;", "")
                    .Trim();

            return decimal.TryParse(value, out decimal result) ? result : 0;
        }

        // ***************** Dynamic Template - Multiparts ********************* //

        public void Template(string docno, string compid)
        {
            try
            {
                string[] pc = new string[5];
                // Create a new data set
                this.DsReport = new System.Data.DataSet();
                // Create a new table and add columns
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

                InvoiceTable.Columns.Add(new DataColumn("EX", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX1", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX5", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX6", typeof(byte[])));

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
                string dcCreatedDate = "";
                this.DsReport.Tables.Add(InvoiceTable);
                // Fetch company details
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
                from_rdr.Close(); // Close the reader to free resources
                                  // Fetch tax and other details
                string taxCal_qry = "Select [DC_NO],[CHALLAN_DATE],[TIMESTAMP],[VEHICLE_NO],[TOTAL_AMT],[CGST_PER],[SGST_PER],[IGST_PER],[CGST_AMT],[SGST_AMT],[IGST_AMT],[NET_AMT],DC_TYPE,ATTR1,REQUEST_PER,RESPONSE_PER,REQ_INVNO From [DC] where [DC_NO] = '" + docno + "' ";
                SqlDataReader dc_rdr = Utilities.executeQuery(taxCal_qry);
                while (dc_rdr.Read())
                {
                    ex16 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("dd-MM-yyyy HH:mm:ss");
                    ex17 = dc_rdr["DC_NO"].ToString();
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
                    dcCreatedDate = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd HH:mm:ss.fff");
                }
                dc_rdr.Close();
                // Fetch item details
                string calculation = "Select [PART_NO], [PART_NAME], [QTY], [UOM], [HSN_CODE], [RATE], [ASS_VALUE] From [DC_Details] where [DC_NO] = '" + docno + "' ";
                SqlDataReader rdr2 = Utilities.executeQuery(calculation);
                int serialNumber = 1;
                while (rdr2.Read())
                {
                    serialno = serialNumber++;
                    ProductNo = rdr2["PART_NO"].ToString().Trim();
                    Description = rdr2["PART_NAME"].ToString();
                    Qty = rdr2["QTY"].ToString().Trim();
                    Size = rdr2["UOM"].ToString().Trim();
                    HSNCode = rdr2["HSN_CODE"].ToString().Trim();
                    Rate = rdr2["RATE"].ToString().Trim();
                    GrossWgt = rdr2["ASS_VALUE"].ToString().Trim();


                    string fullAddress = "";
                    string rng = "";
                    string div = "";
                    string commissionerate = "";
                    string gstNo = "";
                    string plantName = "";
                    string logo = "";
                    byte[] imageBytes = null;

                    //string qry3 = "SELECT *, CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS FROM PLANT_MASTER;";
                    string qry3 = $@"SELECT TOP 1 *, CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS
                        FROM PLANT_MASTER
                        ORDER BY
                            CASE
                                WHEN CREATED_ON <= '{dcCreatedDate}' THEN 0
                                ELSE 1
                            END,
                            CASE
                                WHEN CREATED_ON <= '{dcCreatedDate}' THEN CREATED_ON
                            END DESC,
                            CASE
                                WHEN CREATED_ON > '{dcCreatedDate}' THEN CREATED_ON
                            END ASC;";
                    SqlDataReader rdr3 = Utilities.executeQuery(qry3);
                    while (rdr3.Read())
                    {
                        fullAddress = rdr3["ADDRESS"].ToString().Trim();
                        rng = rdr3["RANGE"].ToString().Trim();
                        div = rdr3["DIVISION"].ToString().Trim();
                        commissionerate = rdr3["COMMISSIONERATE"].ToString().Trim();
                        gstNo = rdr3["GST_NO"].ToString().Trim();
                        plantName = rdr3["PLANT_NAME"].ToString().Trim();
                        logo = Server.MapPath(rdr3["ATTR1"].ToString().Trim());
                        imageBytes = File.ReadAllBytes(logo);
                    }
                    rdr3.Close();


                    InvoiceTable.Rows.Add(fromcompanyname.ToString().Trim(), range.ToString().Trim(), division.ToString().Trim(), commisionerate.ToString().Trim(), fromgstin.ToString().Trim(), compname.ToString().Trim(), ex11.ToString().Trim(), ex12.ToString().Trim(), ex14.ToString().Trim(), ex15.ToString().Trim(), ex16.ToString().Trim(), ex17.ToString().Trim(), ex18.ToString().Trim(), ex19.ToString().Trim(), ex20.ToString().Trim(), ex21.ToString().Trim(), ex22.ToString().Trim(), ex23.ToString().Trim(), ex24.ToString().Trim(), serialno.ToString().Trim(), ProductNo.ToString().Trim(), Description.ToString().Trim(), Qty.ToString().Trim(), Size.ToString().Trim(), HSNCode.ToString().Trim(), Rate.ToString().Trim(), Specification.ToString().Trim(), netweight.ToString().Trim(), GrossWgt.ToString().Trim(), TotalAmount.ToString().Trim(), CGST_Rate.ToString().Trim(), SGST_Rate.ToString().Trim(), IGST_Rate.ToString().Trim(), TotalCGSTAmout.ToString().Trim(), TotalSGSTAmount.ToString().Trim(), TotalIGSTAmount.ToString().Trim(), TotalNetAmount.ToString().Trim(), CONTAINER.ToString().Trim(), CONTAINER1.ToString().Trim(), CONTAINER2.ToString().Trim(), CONTAINER3.ToString().Trim(), CONTAINER4.ToString().Trim(),
                        fullAddress, rng, div, commissionerate, gstNo, plantName, imageBytes);
                }
                rdr2.Close();
                // Split data into chunks of 8
                List<DataTable> tables = new List<DataTable>();
                for (int i = 0; i < InvoiceTable.Rows.Count; i += 8) // Changed from 5 to 8
                {
                    DataTable chunkTable = InvoiceTable.Clone();
                    int upperBound = Math.Min(i + 8, InvoiceTable.Rows.Count); // Changed from 5 to 8
                    for (int j = i; j < upperBound; j++)
                    {
                        chunkTable.ImportRow(InvoiceTable.Rows[j]);
                    }
                    tables.Add(chunkTable);
                }
                // Generate PDF for each chunk
                List<byte[]> pdfPages = new List<byte[]>();
                foreach (DataTable table in tables)
                {
                    ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", table.Copy());
                    ReportViewer1.LocalReport.EnableExternalImages = true;
                    ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/ManualDC.rdlc");
                    ReportViewer1.LocalReport.DataSources.Clear();
                    ReportViewer1.LocalReport.DataSources.Add(datasource1);
                    // Set the parameter here
                    bool isLastPage = (tables.IndexOf(table) == tables.Count - 1); // true if last page
                    ReportParameter param = new ReportParameter("IsLastPage", isLastPage.ToString());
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
                    Response.AddHeader("content-disposition", "attachment;filename=DC_OUT.pdf");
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
            //Save.Visible = true;

            lbl_dcerror.Visible = false;

            string docno = Convert.ToString(e.CommandArgument);

            string compid_qry = "Select [COMPANY_ID] From [DC] where [DC_NO] = '" + docno + "' ";
            SqlDataReader rdr = Utilities.executeQuery(compid_qry);
            if (rdr.Read())
            {
                companyid = rdr["COMPANY_ID"].ToString();
            }
            rdr.Close();

            Template(docno.ToString().Trim(), companyid.ToString().Trim());


        }

        public string compid = "";
        protected void EditDetails_Command(object sender, CommandEventArgs e)
        {
            //Save.Visible =true;
            lbl_dcerror.Visible = false;

            string docno = Convert.ToString(e.CommandArgument);

            string grd_qry = "Select [DC_NO], [COMPANY_ID],[DEPARTMENT],[TAX_TYPE],[VEHICLE_NO] From [DC] Where [DC_NO] ='" + docno + "' ";
            SqlDataReader dr = Utilities.executeQuery(grd_qry);
            if (dr.Read())
            {
                lbldcno.Text = dr["DC_NO"].ToString();
                compid = dr["COMPANY_ID"].ToString();
                lbldeptname.Text = dr["DEPARTMENT"].ToString();
                lbltaxtype.Text = dr["TAX_TYPE"].ToString();
                lblvehicleno.Text = dr["VEHICLE_NO"].ToString();
            }
            dr.Close();

            string compname = "Select [COMP_NAME]  From [CUSTOMER_MASTER] where [COMP_ID] ='" + compid + "' ";
            SqlDataReader rdr = Utilities.executeQuery(compname);
            if (rdr.Read())
            {
                lblcompname.Text = rdr["COMP_NAME"].ToString().Trim();
            }
            rdr.Close();

            GridViewRefresh(docno.ToString().Trim(), compid.ToString().Trim());

        }

        public void GridViewRefresh(string docno, string compid)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select [DC_NO],[PART_NO], [PART_NAME], [HSN_CODE], [UOM],[RATE],[QTY]  From [DC_DETAILS] where [DC_NO] ='" + docno + "' ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                EditGridView.DataSource = ds;
                EditGridView.DataBind();
                EditGridView.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                EditGridView.DataSource = ds;
                EditGridView.DataBind();
                int columncount = EditGridView.Rows[0].Cells.Count;
                EditGridView.Rows[0].Cells.Clear();
                EditGridView.Rows[0].Cells.Add(new TableCell());
                EditGridView.Rows[0].Cells[0].ColumnSpan = columncount;
                EditGridView.Rows[0].Cells[0].Text = "No Records Found";
            }
            EditGridView.UseAccessibleHeader = true;
            EditGridView.HeaderRow.TableSection = TableRowSection.TableHeader;

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }
        protected void ed_Command(object sender, CommandEventArgs e)
        {
            lbl_dcerror.Visible = false;

            string docno = e.CommandArgument.ToString();

            LinkButton lb = sender as LinkButton;
            GridViewRow row = lb.NamingContainer as GridViewRow;

            string partNo = row.Cells[1].Text.Trim();
            string partName = row.Cells[2].Text.Trim();
            string qty = ((System.Web.UI.WebControls.TextBox)row.FindControl("txtQTY")).Text.Trim();

            System.Web.UI.WebControls.TextBox txtQTY = (System.Web.UI.WebControls.TextBox)row.FindControl("txtQTY");

            if (txtQTY != null)
            {
                txtQTY.ReadOnly = false;
                txtQTY.CssClass += " editable-textbox";

            }
            else
            {
                //Need to add gimmix
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }

        protected void EditGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {

        }
        protected void EditGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                // Get the clicked row and store its index in the HiddenField
                LinkButton lb = (LinkButton)e.CommandSource;
                GridViewRow row = (GridViewRow)lb.NamingContainer;
                SelectedRowIndex.Value = row.RowIndex.ToString();
            }
        }
        protected void Update_Click(object sender, EventArgs e)
        {
            lbl_dcerror.Visible = false;

            string docno = lbldcno.Text;
            string vehicle = lblvehicleno.Text;

            decimal assvalue = 0;
            decimal sgstrate = 0;
            decimal cgstrate = 0;
            decimal igstrate = 0;
            decimal dc_sgst = 0;
            decimal dc_cgst = 0;
            decimal dc_igst = 0;
            decimal netamount = 0;

            string partNo = "";
            string partName = "";

            //************* Update - DC Detail **************
            try
            {
                foreach (GridViewRow row in EditGridView.Rows)
                {
                    // Check if the row is not a header or footer row
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        // Retrieve the cell values
                        partNo = row.Cells[1].Text.Trim();
                        partName = row.Cells[2].Text.Trim();
                        string hsncode = row.Cells[3].Text.Trim();
                        string uom = row.Cells[4].Text.Trim();
                        decimal price = decimal.Parse(row.Cells[5].Text);

                        System.Web.UI.WebControls.TextBox txtQTY = (System.Web.UI.WebControls.TextBox)row.FindControl("txtQTY");
                        string qty = txtQTY != null ? txtQTY.Text.Trim() : string.Empty;

                        assvalue = Convert.ToDecimal(qty) * price;

                        string dcdetails = "Select d.[SGST_PER] ,d.[CGST_PER],d.[IGST_PER],dc.[TOTAL_AMT],dc.[NET_AMT] From [DC] as d INNER JOIN [DC_DETAILS] as dc ON d.[DC_NO] = dc.[DC_NO]  Where d.[DC_NO] ='" + docno + "' and dc.[PART_NO]='" + partNo + "' and dc.[PART_NAME]='" + partName + "'  ";
                        SqlDataReader rdr = Utilities.executeQuery(dcdetails);
                        if (rdr.Read())
                        {
                            sgstrate = rdr["SGST_PER"] != DBNull.Value ? Convert.ToDecimal(rdr["SGST_PER"]) : 0;
                            cgstrate = rdr["CGST_PER"] != DBNull.Value ? Convert.ToDecimal(rdr["CGST_PER"]) : 0;
                            igstrate = rdr["IGST_PER"] != DBNull.Value ? Convert.ToDecimal(rdr["IGST_PER"]) : 0;
                        }
                        rdr.Close();

                        dc_sgst = Convert.ToDecimal(((assvalue * Convert.ToDecimal(sgstrate)) / 100).ToString("0.00"));
                        dc_cgst = Convert.ToDecimal(((assvalue * Convert.ToDecimal(cgstrate)) / 100).ToString("0.00"));
                        dc_igst = Convert.ToDecimal(((assvalue * Convert.ToDecimal(igstrate)) / 100).ToString("0.00"));

                        netamount = assvalue + dc_sgst + dc_cgst + dc_igst;

                        string up_dcdetails = "Update [DC_DETAILS] set [QTY]='" + qty + "', [ASS_VALUE]='" + assvalue + "',[SGST_RATE]='" + dc_sgst + "',[CGST_RATE]='" + dc_cgst + "',[IGST_RATE]='" + dc_igst + "',[TOTAL_AMT]='" + assvalue + "',[NET_AMT]='" + netamount + "',[DELIVERED_QTY]='" + qty + "',[BAL_QTY]='" + qty + "' ,[USERSTAMP]='" + lbusername.Text + "',[TIMESTAMP]='" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "'  Where [PART_NO]='" + partNo + "' and [PART_NAME] ='" + partName + "' ";
                        //string up_dcdetails = "Update [DC_DETAILS] set [QTY]='" + qty + "', [ASS_VALUE]='" + assvalue + "',[SGST_RATE]='" + dc_sgst + "',[CGST_RATE]='" + dc_cgst + "',[IGST_RATE]='" + dc_igst + "',[TOTAL_AMT]='" + assvalue + "',[NET_AMT]='" + netamount + "',[DELIVERED_QTY]='" + qty + "',[BAL_QTY]='" + qty + "' ,[USERSTAMP]='USER',[TIMESTAMP]='" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "', [ISSUE_WT]='"++"' , [SCRAP]='"++"'  Where [PART_NO]='" + partNo + "' and [PART_NAME] ='" + partName + "' ";
                        bool _bResult = Utilities.executeNonQuery(up_dcdetails);
                        if (_bResult == true)
                        {
                            //Need to write gimmix
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

            //************* Update - DC **************

            decimal d_sgst = 0;
            decimal d_cgst = 0;
            decimal d_igst = 0;
            decimal d_totalamount = 0;
            decimal d_netamount = 0;

            try
            {
                string qry = "Select sum([CGST_RATE]) as cgstAmt, sum([SGST_RATE]) as sgstAmt, sum([IGST_RATE]) as igstAmt, sum([TOTAL_AMT]) as totalAmt, sum([NET_AMT]) as netAmt  From [DC_DETAILS] Where [DC_NO] = '" + docno + "' "; // [PART_NO]='" + partNo + "' and [PART_NAME]='" + partName + "' ";
                SqlDataReader rdr = Utilities.executeQuery(qry);
                if (rdr.Read())
                {
                    d_cgst = rdr["cgstAmt"] != DBNull.Value ? Convert.ToDecimal(rdr["cgstAmt"]) : 0;
                    d_sgst = rdr["sgstAmt"] != DBNull.Value ? Convert.ToDecimal(rdr["sgstAmt"]) : 0;
                    d_igst = rdr["igstAmt"] != DBNull.Value ? Convert.ToDecimal(rdr["igstAmt"]) : 0;

                    d_totalamount = rdr["totalAmt"] != DBNull.Value ? Convert.ToDecimal(rdr["totalAmt"]) : 0;
                    d_netamount = rdr["netAmt"] != DBNull.Value ? Convert.ToDecimal(rdr["netAmt"]) : 0;

                }
                rdr.Close();

                string up_dc = "Update [DC] set [VEHICLE_NO]='" + vehicle + "', [CGST_AMT]='" + d_cgst + "', [SGST_AMT]='" + d_sgst + "',[IGST_AMT]='" + d_igst + "' ,[TOTAL_AMT]='" + d_totalamount + "', [NET_AMT]='" + d_netamount + "' where [DC_NO]='" + docno + "' ";

                bool _bResult = Utilities.executeNonQuery(up_dc);
                if (_bResult == true)
                {
                    //Need to write gimmix
                    lblerrorupdate.Text = "Updated Successfully";
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

            GridViewRefresh(docno, compid);

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }

        protected void del_Command(object sender, CommandEventArgs e)
        {
            lbl_dcerror.Visible = false;

            string docno = Convert.ToString(e.CommandArgument);

            string vehicle = lblvehicleno.Text;
            string partNo = "";
            string partName = "";

            try
            {
                LinkButton lb = sender as LinkButton;
                GridViewRow row = lb.NamingContainer as GridViewRow;

                partNo = row.Cells[1].Text.Trim();
                partName = row.Cells[2].Text.Trim();
                string qty = ((System.Web.UI.WebControls.TextBox)row.FindControl("txtQTY")).Text.Trim();

                string del_qry = "Delete From [DC_DETAILS] where [DC_NO] ='" + docno + "' and [PART_NO] ='" + partNo + "' and [PART_NAME] ='" + partName + "'  ";
                SqlDataReader rdr = Utilities.executeQuery(del_qry);
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

            decimal d_sgst = 0;
            decimal d_cgst = 0;
            decimal d_igst = 0;
            decimal d_totalamount = 0;
            decimal d_netamount = 0;

            try
            {
                string qry = "Select sum([CGST_RATE]) as cgstAmt, sum([SGST_RATE]) as sgstAmt, sum([IGST_RATE]) as igstAmt, sum([TOTAL_AMT]) as totalAmt, sum([NET_AMT]) as netAmt  From [DC_DETAILS] Where [DC_NO] = '" + docno + "' "; //[PART_NO]='" + partNo + "' and [PART_NAME]='" + partName + "' ";
                SqlDataReader drdr = Utilities.executeQuery(qry);
                if (drdr.Read())
                {
                    d_cgst = drdr["cgstAmt"] != DBNull.Value ? Convert.ToDecimal(drdr["cgstAmt"]) : 0;
                    d_sgst = drdr["sgstAmt"] != DBNull.Value ? Convert.ToDecimal(drdr["sgstAmt"]) : 0;
                    d_igst = drdr["igstAmt"] != DBNull.Value ? Convert.ToDecimal(drdr["igstAmt"]) : 0;

                    d_totalamount = drdr["totalAmt"] != DBNull.Value ? Convert.ToDecimal(drdr["totalAmt"]) : 0;
                    d_netamount = drdr["netAmt"] != DBNull.Value ? Convert.ToDecimal(drdr["netAmt"]) : 0;

                }
                drdr.Close();

                string up_dc = "Update [DC] set [VEHICLE_NO]='" + vehicle + "', [CGST_AMT]='" + d_cgst + "', [SGST_AMT]='" + d_sgst + "',[IGST_AMT]='" + d_igst + "' ,[TOTAL_AMT]='" + d_totalamount + "', [NET_AMT]='" + d_netamount + "' where [DC_NO]='" + docno + "' ";

                bool _bResult = Utilities.executeNonQuery(up_dc);
                if (_bResult == true)
                {
                    lblerrorupdate.Text = "Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

            GridViewRefresh(docno, compid);

        }
        protected void Clear_Click(object sender, EventArgs e)

        {
            lbl_dcerror.Visible = false;

            ClearData();
        }

        private void SaveVisible()
        {
            if (Grid_View.Rows.Count > 0)
            {
                Save.Visible = true;
            }
            else
            {
                Save.Visible = false;
            }
        }

        private void ClearData()
        {
            _return.Checked = false;
            nonreturn.Checked = false;

            dd_Customer.SelectedIndex = 0;
            //dd_Transport.SelectedIndex = 0;
            //dd_vehicle.SelectedIndex = 0;
            txttrans.Text = "";
            txtveh.Text = ""
; dd_Department.SelectedIndex = 0;
            dd_Taxtype.SelectedIndex = 0;

            txtsgst.Text = "";
            txtcgst.Text = "";
            txtigst.Text = "";


            //ddl_productname.SelectedIndex = 0;
            ddlpartno.SelectedIndex = 0;
            txthsncode.Text = "";
            txtuom.Text = "";
            txtprice.Text = "";
            txtquantity.Text = "";

            txtdate.Text = "";

            DataTable dataTable = ViewState["Data"] as DataTable;

            if (dataTable != null)
            {
                dataTable.Rows.Clear(); // Clear all rows in the DataTable
                ViewState["Data"] = dataTable; // Update ViewState if needed
            }

            Grid_View.DataSource = null;
            Grid_View.DataBind();

            //Save.Visible = true;
        }
    }
}