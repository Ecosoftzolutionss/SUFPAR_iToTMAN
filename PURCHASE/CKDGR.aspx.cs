using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Newtonsoft.Json;
using System.Drawing;
using System.Diagnostics;
using Microsoft.Reporting.WebForms;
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
using Org.BouncyCastle.Math;
using static iTextSharp.text.pdf.events.IndexEvents;
using static iTextSharp.text.pdf.AcroFields;

using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Windows.Controls.Primitives;
using static IERP.PURCHASEREQ;
namespace IERP.PURCHASE
{
    public partial class CKDGR : System.Web.UI.Page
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
                company();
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
                cbqtychk.Visible = false;
                //Add.Visible = false;
                //clear.Visible = false;
                ddlStore.Visible = false;
                Save.Visible = false;
                StoreSection.Visible = false;
                qualitySection.Visible = false;

            }
            DetailGrid();
            lbalert.Visible = false;

            if (compname.Text == "")
            {
                ddlPartno_name.Visible = false;
            }
            else
            {
                ddlPartno_name.Visible = false;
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
        public void store()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select *  from STORE ", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlStore.DataSource = dt2;
            ddlStore.DataBind();
            con.Close();
        }

        private void DetailGrid()
        {
            string TYPE = "ASSET";
            string TYPE1 = "CKD";
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT top 20 * FROM GOODS_RECEIPT WHERE TYPE = '" + TYPE + "' OR TYPE = '" + TYPE1 + "'   ORDER BY ID DESC; ", con);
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
                    ddlcomidname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Company", ""));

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
                LoadPONumbers(compId);

            }
            else
            {
                txtponumber.Items.Clear();
                txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
            }
        }
        public void LoadPONumbers(string compId)
        {
            string query = "SELECT DISTINCT PO_NO FROM [PURCHASE_ORDER] WHERE [PO_COMPANYID] = @COMP_ID AND PO_NO IS NOT NULL AND (PO_TYPE = 'ASSET' OR PO_TYPE = 'CKD' )";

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
                        txtponumber.Visible = true;
                        txtponumber.DataSource = dt;
                        txtponumber.DataTextField = "PO_NO";
                        txtponumber.DataValueField = "PO_NO";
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
                        txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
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
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                {
                    cmd4.Parameters.AddWithValue("@PONo", poNumber);
                    //con.Open();
                    SqlDataReader rdr4 = cmd4.ExecuteReader();

                    while (rdr4.Read())
                    {
                        compname.Text = rdr4["PO_COMPANYNAME"].ToString();
                        //compname.Text = comname;
                    }
                    rdr4.Close();
                }
                con.Close();
            }
            string query = "SELECT  (PO_PART_NO  + ' | ' + PO_PART_NAME) as Part_No_Name  FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE = 'ASSET' OR PO_TYPE = 'CKD' )";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PONumber", poNumber);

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
                            Add.Visible = true;
                            //clear.Visible = true;
                            cbqtychk.Visible = true;
                        }
                        else
                        {
                          
                            lbalert.Visible = true;
                            lbalert.Text = "No Record Found";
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
        protected void btnsearch_Click(object sender, EventArgs e)
        {
            string ponumber = txtponumber.Text;


            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                {
                    cmd4.Parameters.AddWithValue("@PONo", ponumber);
                    //con.Open();
                    SqlDataReader rdr4 = cmd4.ExecuteReader();

                    while (rdr4.Read())
                    {
                        compname.Text = rdr4["PO_COMPANYNAME"].ToString();
                        //compname.Text = comname;
                    }
                    rdr4.Close();
                }
                con.Close();
            }



            string TYPE = "ASSET";
            string TYPE1 = "CKD";

            //string query = "SELECT PO_NO, PO_PART_NO, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE = 'GENERAL' OR PO_TYPE = 'CKD')";

            //string query = "SELECT PO_NO, PO_PART_NO, PO_TYPE, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE=@POtype OR PO_TYPE=@POtype1)";
            string query = "SELECT  (PO_PART_NO  + ' | ' + PO_PART_NAME) as Part_No_Name  FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE = 'ASSET' OR PO_TYPE = 'CKD' )";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PONumber", ponumber);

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
                            Add.Visible = true;
                            //clear.Visible = true;
                            cbqtychk.Visible = true;
                        }
                        else
                        {
                    
                            lbalert.Visible = true;
                            lbalert.Text = "No Record Found";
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


            dt.Columns.Add("Batch", typeof(string));

            dt.Columns.Add("excry", typeof(string));
            dt.Columns.Add("Freightper", typeof(string));
            dt.Columns.Add("Freightamt", typeof(string));
            dt.Columns.Add("Landingper", typeof(string));
            dt.Columns.Add("Landingamt", typeof(string));
            dt.Columns.Add("Insuranceper", typeof(string));
            dt.Columns.Add("Insuranceamt", typeof(string));
            dt.Columns.Add("BCDper", typeof(string));
            dt.Columns.Add("BCDamt", typeof(string));
            dt.Columns.Add("SWSper", typeof(string));
            dt.Columns.Add("SWSamt", typeof(string));
            dt.Columns.Add("IGSTper", typeof(string));
            dt.Columns.Add("IGSTamt", typeof(string));
            dt.Columns.Add("Clearanceper", typeof(string));
            dt.Columns.Add("Clearanceamt", typeof(string)); 
                  dt.Columns.Add("totcost", typeof(string));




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

        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
            string PartNo = str[0].Trim();
            string PartName = str[1].Trim();

            string ponumber = txtponumber.Text;

            string query = "SELECT PO_NO, PO_PART_NO, PO_TYPE, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND PO_PART_NO=@Partno";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PONumber", ponumber);
                    cmd.Parameters.AddWithValue("@Partno", PartNo);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();

                        Add.Visible = true;
                        //clear.Visible = true;
                        cbqtychk.Visible = true;
                        ddlPartno_name.Visible = true;

                    }
                }
            }
        }

        protected void Add_Click(object sender, EventArgs e)
        {
            // Input Validation (unchanged)
            if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vehicle No";
                txtvechicleno.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtdcinvoiceno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice No";
                txtdcinvoiceno.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter DC/Invoice Date";
                txtinvdcdate.Focus();
                return;
            }

            // Check if at least one row has data (unchanged)
            bool dataExists = false;
            foreach (GridViewRow gvrow in GridView1.Rows)
            {
                if (gvrow.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtindcqty = gvrow.Cells[6].FindControl("txtinvdcqty") as TextBox;
                    TextBox txtactualqty = gvrow.Cells[7].FindControl("txtactqty") as TextBox;
                    TextBox txtbatchno = gvrow.Cells[8].FindControl("txtbatchno") as TextBox;

                    string indcQty = txtindcqty?.Text.Trim();
                    string actualQty = txtactualqty?.Text.Trim();
                    string batchNo = txtbatchno?.Text.Trim();

                    if (!string.IsNullOrEmpty(indcQty) || !string.IsNullOrEmpty(actualQty) || !string.IsNullOrEmpty(batchNo))
                    {
                        dataExists = true;
                        break;
                    }
                }
            }

            if (!dataExists)
            {
                lbalert.Visible = true;
                lbalert.Text = "No data to process. Please enter values before submitting.";
                return;
            }

            // Step 1: Compare PO QTY and PO BAL QTY (unchanged)
            decimal totalPoQty = 0;
            decimal totalPoBalQty = 0;
            bool isDifferent = false;
            decimal shi = decimal.MinValue;
            foreach (GridViewRow gvrow in GridView1.Rows)
            {
                if (gvrow.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtPoQty = gvrow.FindControl("txtPOQty") as TextBox;
                    TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;

                    decimal poQty = decimal.TryParse(txtPoQty?.Text, out decimal qty) ? qty : 0;
                    decimal balQty = decimal.TryParse(txtBalQty?.Text, out decimal bQty) ? bQty : 0;

                    totalPoQty += poQty;
                    totalPoBalQty += balQty;

                    if (poQty != balQty)
                    {
                        isDifferent = true;
                    }
                    if (balQty > shi)
                    {
                        shi = balQty;
                    }
                }
            }

            if (isDifferent)
            {
                // Initialize DataTables (unchanged)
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

                // Track cumulative actual quantities per part (unchanged)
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
                // Database connection (unchanged)
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Validate invoice number in database (unchanged)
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
                            return;
                        }
                    }

                    // Process GridView rows
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        if (rowS.RowType == DataControlRowType.DataRow)
                        {
                            // Extract data from cells (unchanged)
                            string poNo = rowS.Cells[0].Text.Trim();
                            string partId = rowS.Cells[1].Text.Trim();
                            string partName = rowS.Cells[2].Text.Trim();

                            // Extract data from TextBox controls (unchanged)
                            TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                            TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                            TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                            TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                            TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                            TextBox txtbatchno = (TextBox)rowS.FindControl("txtbatchno");

                            // Parse quantities
                            decimal invDcQty = 0;
                            decimal actQty = 0;
                            bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                            bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;

                            decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            decimal rate = actQty1;
                            decimal totalAmount = actQty * actQty1;
                            decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;

                            // **New Validation: Check if actQty exceeds balQty for this row**
                            if (isActQtyEntered && actQty > balQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Actual Quantity ({actQty}) for Part No: {partId} exceeds PO Balance Quantity ({balQty})!";
                                txtactqty.Text = "";
                                txtactqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }

                            if (txtpobalqty != null && txtinvdcqty != null)
                            {
                                decimal balQty11, invdcQty11;

                                if (decimal.TryParse(txtpobalqty.Text.Trim(), out balQty11) && decimal.TryParse(txtinvdcqty.Text.Trim(), out invdcQty11))
                                {
                                    if (invdcQty11 > balQty11) // CHECK INVOICE QTY IS MORE THAN BAL QTY
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = "INV/DC Qty Can't be More Than BAL Qty";

                                        txtinvdcqty.Text = "";
                                        txtinvdcqty.BorderColor = System.Drawing.Color.Red;
                                        goto UpdateUI;
                                    }
                                }
                            }
                            if (txtactqty != null && txtinvdcqty != null)
                            {
                                decimal balQty111, invdcQty111;

                                if (decimal.TryParse(txtactqty.Text.Trim(), out balQty111) && decimal.TryParse(txtinvdcqty.Text.Trim(), out invdcQty111))
                                {
                                    if (balQty111 > invdcQty111) // CHECK INVOICE QTY IS MORE THAN BAL QTY
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = "INV/DC QtyKg Can't be More Than BAL Qty";

                                        txtactqty.Text = "";
                                        txtactqty.BorderColor = System.Drawing.Color.Red;
                                        goto UpdateUI;
                                    }
                                }
                            }
                            // Validate batch number (unchanged)
                            //if (!string.IsNullOrEmpty(txtbatchno.Text))
                            //{
                            //    bool isDuplicate3 = dt.AsEnumerable().Any(row => row["Batch"].ToString() == txtbatchno.Text.ToUpper());
                            //    if (isDuplicate3)
                            //    {
                            //        lbalert.Visible = true;
                            //        lbalert.Text = "Batch No is already Found";
                            //        goto UpdateUI;
                            //    }
                            //}
                            bool isInvDcQtyFilled = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out decimal invDcQtyValue) && invDcQtyValue > 0;
                            bool isActQtyFilled = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out decimal actQtyValue) && actQtyValue > 0;
                            if ((isInvDcQtyFilled || isActQtyFilled) && string.IsNullOrEmpty(txtbatchno.Text))
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Batch number Can't Be Empty.";
                                goto UpdateUI;
                            }

                            // Validate batch number in database (unchanged)
                            //string query4 = "SELECT COUNT(*) FROM GOODS_RECEIPT_DETAILS WHERE BATCH_NO = @batchno";
                            //using (SqlCommand cmd4 = new SqlCommand(query4, con))
                            //{
                            //    cmd4.Parameters.AddWithValue("@batchno", txtbatchno.Text);
                            //    int count = (int)cmd4.ExecuteScalar();
                            //    if (count > 0)
                            //    {
                            //        lbalert.Visible = true;
                            //        lbalert.Text = "Batch number already exists.";
                            //        goto UpdateUI;
                            //    }
                            //}

                            // Fetch material type (unchanged)
                            string MATTYPE = "";
                            string GRD_qry = "SELECT TOP 1 MATERIAL_TYPE FROM PART_MASTER WHERE PART_NO = @Partno";
                            using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                            {
                                cmd.Parameters.AddWithValue("@Partno", partId);
                                MATTYPE = cmd.ExecuteScalar()?.ToString() ?? "";
                            }

                            // Calculate cumulative PO and balance quantities (unchanged)
                            Dictionary<string, decimal> poCumulativeQty = new Dictionary<string, decimal>();
                            Dictionary<string, decimal> poCumulativeQty1 = new Dictionary<string, decimal>();

                            foreach (GridViewRow gvrow in GridView1.Rows)
                            {
                                if (gvrow.RowType == DataControlRowType.DataRow)
                                {
                                    string poNumber = gvrow.Cells[0].Text.Trim();
                                    string partNumber = gvrow.Cells[1].Text.Trim();
                                    string key = poNumber + "_" + partNumber;

                                    TextBox txtPoQty = gvrow.FindControl("txtPOQty") as TextBox;
                                    if (txtPoQty != null && decimal.TryParse(txtPoQty.Text.Trim(), out decimal qty11))
                                    {
                                        if (poCumulativeQty.ContainsKey(key))
                                            poCumulativeQty[key] += qty11;
                                        else
                                            poCumulativeQty[key] = qty11;
                                    }

                                    TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                                    if (txtBalQty != null && decimal.TryParse(txtBalQty.Text.Trim(), out decimal qty111))
                                    {
                                        if (poCumulativeQty1.ContainsKey(key))
                                            poCumulativeQty1[key] += qty111;
                                        else
                                            poCumulativeQty1[key] = qty111;
                                    }
                                }
                            }

                            string currentKey = poNo + "_" + partId;
                            decimal totalQty1 = poCumulativeQty.ContainsKey(currentKey) ? poCumulativeQty[currentKey] : 0;
                            decimal totalQty11 = poCumulativeQty1.ContainsKey(currentKey) ? poCumulativeQty1[currentKey] : 0;

                            // Existing validation for cumulative actual quantity (unchanged)
                            //decimal existingQtyInDt = dtCumulativeQty.ContainsKey(partId) ? dtCumulativeQty[partId] : 0;
                            var lookupKey = (partId, poNo);
                            decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                            decimal totalActualQty = existingQtyInDt + actQty;

                            //if (totalActualQty > shi)
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = $"Actual Quantity for Part No: {partId} exceeds Balance Quantity ({shi})!";
                            //    txtactqty.Text = "";
                  
                            //    txtactqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI;
                            //}

                            // Validate input quantities (unchanged)
                            decimal invDcQtyParsed = 0;
                            decimal actQtyParsed = 0;

                            bool isInvDcQtyValid = !string.IsNullOrEmpty(txtinvdcqty?.Text) &&
                                                   decimal.TryParse(txtinvdcqty.Text, out invDcQtyParsed) &&
                                                   invDcQtyParsed > 0;

                            bool isActQtyValid = !string.IsNullOrEmpty(txtactqty?.Text) &&
                                                 decimal.TryParse(txtactqty.Text, out actQtyParsed) &&
                                                 actQtyParsed > 0;
                            string basic = "", Freightper = "", Landingper = "", Insuranceper = "", BCDper = "", SWSper = "", IGSTpe = "", Clearanceper = "";

                            basic = txtbasicinr.Text; Freightper = txtfrecharges.Text; Landingper = txtlandcharges.Text; Insuranceper = txtinsurance.Text; BCDper = txtbcd.Text; SWSper = txtsws.Text; IGSTpe = txtigst.Text; Clearanceper = txtclearance.Text;


                            decimal TOTA = 0; decimal FreightamtB = 0; decimal cusdutuyI = 0; decimal LandingamtC = 0; decimal InsuranceamtD = 0; decimal AssvalueE = 0; decimal BCDamtF = 0; decimal SWSamtG = 0; decimal IGSTamtH = 0; decimal ClearanceamtJ = 0; decimal TOTCOST = 0; decimal LANDINGCH = 0;
                            TOTA = Math.Round(Convert.ToDecimal(txtactqty1.Text) * Convert.ToDecimal(txtactqty.Text) * Convert.ToDecimal(basic), 3);
                            FreightamtB = Math.Round((TOTA * Convert.ToDecimal(Freightper) / 100), 3);
                            LandingamtC = Math.Round((TOTA * Convert.ToDecimal(Landingper) / 100), 3);
                            InsuranceamtD = Math.Round((TOTA * Convert.ToDecimal(Insuranceper) / 100), 3);
                            AssvalueE = Math.Round(TOTA + FreightamtB + LandingamtC + InsuranceamtD, 3);
                            BCDamtF = Math.Round((AssvalueE * Convert.ToDecimal(BCDper) / 100), 3);
                            SWSamtG = Math.Round((BCDamtF * Convert.ToDecimal(SWSper) / 100), 3);
                            IGSTamtH = Math.Round(((AssvalueE + BCDamtF + SWSamtG) * Convert.ToDecimal(IGSTpe) / 100), 3);
                            cusdutuyI = Math.Round(BCDamtF + SWSamtG + IGSTamtH, 3);
                            ClearanceamtJ = Math.Round((TOTA * Convert.ToDecimal(Clearanceper) / 100), 3);
                            TOTCOST = Math.Round(AssvalueE + cusdutuyI + ClearanceamtJ, 3);
                            LANDINGCH = Math.Round(TOTCOST - IGSTamtH - InsuranceamtD, 3);

                            // Add data to dt (unchanged)
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                DataRow dr = dt.NewRow();
                                dr["PO_NO"] = poNo;
                                dr["PO_PART_NO"] = partId;
                                dr["PO_PART_NAME"] = partName;
                                dr["INV_DC_QTY"] = invDcQty;
                                dr["ACTUAL_QTY"] = actQty;
                                dr["PO_QTY"] = txtpoqty.Text;
                                dr["PO_BAL_QTY"] = txtpobalqty.Text;
                                dr["RATE"] = rate;
                                dr["Batch"] = txtbatchno.Text.ToUpper();
                                //dr["TOTAL_AMOUNT"] = totalAmount;
                                //dr["TOTBALQTY"] = totalQty1;
                                //dr["TOTPOBALQTY"] = totalQty11;
                                dr["excry"] = txtbasicinr.Text;
                                dr["Freightper"] = Freightper;
                                dr["Freightamt"] = FreightamtB;
                                dr["Landingper"] = Landingper;
                                dr["Landingamt"] = LandingamtC;
                                dr["Insuranceper"] = Insuranceper;
                                dr["Insuranceamt"] = InsuranceamtD;

                                dr["BCDper"] = BCDper;
                                dr["BCDamt"] = BCDamtF;
                                dr["SWSper"] = SWSper;
                                dr["SWSamt"] = SWSamtG;
                                dr["IGSTper"] = IGSTpe;
                                dr["IGSTamt"] = IGSTamtH;
                                dr["Clearanceper"] = Clearanceper;
                                dr["Clearanceamt"] = ClearanceamtJ;
                                dr["totcost"] = TOTCOST;

                                dr["TOTAL_AMOUNT"] = LANDINGCH;
                                dt.Rows.Add(dr);

                                // Update dtCumulativeQty
                                //if (dtCumulativeQty.ContainsKey(partId))
                                //    dtCumulativeQty[partId] += actQty;
                                //else
                                //    dtCumulativeQty[partId] = actQty;
                                var key = (partId, poNo);
                                if (dtCumulativeQty.ContainsKey(key))
                                    dtCumulativeQty[key] += actQty;
                                else
                                    dtCumulativeQty[key] = actQty;
                            }

                            // Add data to dt1 (unchanged)
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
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
                UpdateUI:
                    // Save DataTables to ViewState and rebind GridViews (unchanged)
                    ViewState["GridData"] = dt;
                    ViewState["GridData1"] = dt1;
                    BindGrid(dt);
                    BindGrid1(dt1);
                    ddlcomidname.Enabled = false;

                    // Update UI visibility (unchanged)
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
                    //clear.Visible = true;
                }
            }
            else
            {
                // Initialize DataTables (unchanged)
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

                // Track cumulative actual quantities per part (unchanged)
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
                // Database connection (unchanged)
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Validate invoice number in database (unchanged)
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
                            return;
                        }
                    }

                    // Process GridView rows
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        if (rowS.RowType == DataControlRowType.DataRow)
                        {
                            // Extract data from cells (unchanged)
                            string poNo = rowS.Cells[0].Text.Trim();
                            string partId = rowS.Cells[1].Text.Trim();
                            string partName = rowS.Cells[2].Text.Trim();

                            // Extract data from TextBox controls (unchanged)
                            TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                            TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                            TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                            TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                            TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                            TextBox txtbatchno = (TextBox)rowS.FindControl("txtbatchno");

                            // Parse quantities
                            decimal invDcQty = 0;
                            decimal actQty = 0;
                            bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                            bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;

                            decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                            decimal rate = actQty1;
                            decimal totalAmount = actQty * actQty1;
                            decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;
                            bool isInvDcQtyFilled = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out decimal invDcQtyValue) && invDcQtyValue > 0;
                            bool isActQtyFilled = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out decimal actQtyValue) && actQtyValue > 0;
                            if ((isInvDcQtyFilled || isActQtyFilled) && string.IsNullOrEmpty(txtbatchno.Text))
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Batch number Can't Be Empty.";
                                goto UpdateUI;
                            }
                            // **New Validation: Check if actQty exceeds balQty for this row**
                            if (isActQtyEntered && actQty > balQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Actual Quantity ({actQty}) for Part No: {partId} exceeds PO Balance Quantity ({balQty})!";
                                txtactqty.Text = "";
                                txtactqty.BorderColor = System.Drawing.Color.Red;
                                goto UpdateUI;
                            }
                            if (txtpobalqty != null && txtinvdcqty != null)
                            {
                                decimal balQty11, invdcQty11;

                                if (decimal.TryParse(txtpobalqty.Text.Trim(), out balQty11) && decimal.TryParse(txtinvdcqty.Text.Trim(), out invdcQty11))
                                {
                                    if (invdcQty11 > balQty11) // CHECK INVOICE QTY IS MORE THAN BAL QTY
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = "INV/DC Qty Can't be More Than BAL Qty";

                                        txtinvdcqty.Text = "";
                                        txtinvdcqty.BorderColor = System.Drawing.Color.Red;
                                        return;
                                    }
                                }
                            }
                            if (txtactqty != null && txtinvdcqty != null)
                            {
                                decimal balQty111, invdcQty111;

                                if (decimal.TryParse(txtactqty.Text.Trim(), out balQty111) && decimal.TryParse(txtinvdcqty.Text.Trim(), out invdcQty111))
                                {
                                    if (balQty111 > invdcQty111) // CHECK INVOICE QTY IS MORE THAN BAL QTY
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = "INV/DC QtyKg Can't be More Than BAL Qty";

                                        txtactqty.Text = "";
                                        txtactqty.BorderColor = System.Drawing.Color.Red;
                                        goto UpdateUI;
                                    }
                                }
                            }
                            //// Validate batch number (unchanged)
                            //if (!string.IsNullOrEmpty(txtbatchno.Text))
                            //{
                            //    bool isDuplicate3 = dt.AsEnumerable().Any(row => row["Batch"].ToString() == txtbatchno.Text.ToUpper());
                            //    if (isDuplicate3)
                            //    {
                            //        lbalert.Visible = true;
                            //        lbalert.Text = "Batch No is already Found";
                            //        goto UpdateUI;
                            //    }
                            //}


                            // Validate batch number in database (unchanged)
                            //string query4 = "SELECT COUNT(*) FROM GOODS_RECEIPT_DETAILS WHERE BATCH_NO = @batchno";
                            //using (SqlCommand cmd4 = new SqlCommand(query4, con))
                            //{
                            //    cmd4.Parameters.AddWithValue("@batchno", txtbatchno.Text);
                            //    int count = (int)cmd4.ExecuteScalar();
                            //    if (count > 0)
                            //    {
                            //        lbalert.Visible = true;
                            //        lbalert.Text = "Batch number already exists.";
                            //        goto UpdateUI;
                            //    }
                            //}

                            // Fetch material type (unchanged)
                            string MATTYPE = "";
                            string GRD_qry = "SELECT TOP 1 MATERIAL_TYPE FROM PART_MASTER WHERE PART_NO = @Partno";
                            using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                            {
                                cmd.Parameters.AddWithValue("@Partno", partId);
                                MATTYPE = cmd.ExecuteScalar()?.ToString() ?? "";
                            }

                            // Calculate cumulative PO and balance quantities (unchanged)
                            Dictionary<string, decimal> poCumulativeQty = new Dictionary<string, decimal>();
                            Dictionary<string, decimal> poCumulativeQty1 = new Dictionary<string, decimal>();

                            foreach (GridViewRow gvrow in GridView1.Rows)
                            {
                                if (gvrow.RowType == DataControlRowType.DataRow)
                                {
                                    string poNumber = gvrow.Cells[0].Text.Trim();
                                    string partNumber = gvrow.Cells[1].Text.Trim();
                                    string key = poNumber + "_" + partNumber;

                                    TextBox txtPoQty = gvrow.FindControl("txtPOQty") as TextBox;
                                    if (txtPoQty != null && decimal.TryParse(txtPoQty.Text.Trim(), out decimal qty11))
                                    {
                                        if (poCumulativeQty.ContainsKey(key))
                                            poCumulativeQty[key] += qty11;
                                        else
                                            poCumulativeQty[key] = qty11;
                                    }

                                    TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                                    if (txtBalQty != null && decimal.TryParse(txtBalQty.Text.Trim(), out decimal qty111))
                                    {
                                        if (poCumulativeQty1.ContainsKey(key))
                                            poCumulativeQty1[key] += qty111;
                                        else
                                            poCumulativeQty1[key] = qty111;
                                    }
                                }
                            }

                            string currentKey = poNo + "_" + partId;
                            decimal totalQty1 = poCumulativeQty.ContainsKey(currentKey) ? poCumulativeQty[currentKey] : 0;
                            decimal totalQty11 = poCumulativeQty1.ContainsKey(currentKey) ? poCumulativeQty1[currentKey] : 0;

                            // Existing validation for cumulative actual quantity (unchanged)
                            //decimal existingQtyInDt = dtCumulativeQty.ContainsKey(partId) ? dtCumulativeQty[partId] : 0;
                            var lookupKey = (partId, poNo);
                            decimal existingQtyInDt = dtCumulativeQty.ContainsKey(lookupKey) ? dtCumulativeQty[lookupKey] : 0;
                            decimal totalActualQty = existingQtyInDt + actQty;

                            //if (totalActualQty > totalQty1)
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = $"Actual Quantity for Part No: {partId} exceeds Balance Quantity ({totalQty1})!";
                            //    txtactqty.Text = "";
                   
                            //    txtactqty.BorderColor = System.Drawing.Color.Red;
                            //    goto UpdateUI;
                            //}

                            // Validate input quantities (unchanged)
                            decimal invDcQtyParsed = 0;
                            decimal actQtyParsed = 0;

                            bool isInvDcQtyValid = !string.IsNullOrEmpty(txtinvdcqty?.Text) &&
                                                   decimal.TryParse(txtinvdcqty.Text, out invDcQtyParsed) &&
                                                   invDcQtyParsed > 0;

                            bool isActQtyValid = !string.IsNullOrEmpty(txtactqty?.Text) &&
                                                 decimal.TryParse(txtactqty.Text, out actQtyParsed) &&
                                                 actQtyParsed > 0;

                            string basic = "", Freightper = "", Landingper = "", Insuranceper = "", BCDper = "", SWSper = "", IGSTpe = "", Clearanceper = "";

                            basic = txtbasicinr.Text; Freightper = txtfrecharges.Text; Landingper = txtlandcharges.Text; Insuranceper = txtinsurance.Text; BCDper = txtbcd.Text; SWSper = txtsws.Text; IGSTpe = txtigst.Text; Clearanceper = txtclearance.Text;


                            decimal TOTA = 0; decimal FreightamtB = 0; decimal cusdutuyI = 0; decimal LandingamtC = 0; decimal InsuranceamtD = 0; decimal AssvalueE = 0; decimal BCDamtF = 0; decimal SWSamtG = 0; decimal IGSTamtH = 0; decimal ClearanceamtJ = 0; decimal TOTCOST = 0; decimal LANDINGCH = 0;
                            TOTA = Math.Round(Convert.ToDecimal(txtactqty1.Text) * Convert.ToDecimal(txtactqty.Text) * Convert.ToDecimal(basic), 3);
                            FreightamtB = Math.Round((TOTA * Convert.ToDecimal(Freightper) / 100), 3);
                            LandingamtC = Math.Round((TOTA * Convert.ToDecimal(Landingper) / 100), 3);
                            InsuranceamtD = Math.Round((TOTA * Convert.ToDecimal(Insuranceper) / 100), 3);
                            AssvalueE = Math.Round(TOTA + FreightamtB + LandingamtC + InsuranceamtD, 3);
                            BCDamtF = Math.Round((AssvalueE * Convert.ToDecimal(BCDper) / 100), 3);
                            SWSamtG = Math.Round((BCDamtF * Convert.ToDecimal(SWSper) / 100), 3);
                            IGSTamtH = Math.Round(((AssvalueE + BCDamtF + SWSamtG) * Convert.ToDecimal(IGSTpe) / 100), 3);
                            cusdutuyI = Math.Round(BCDamtF + SWSamtG + IGSTamtH, 3);
                            ClearanceamtJ = Math.Round((TOTA * Convert.ToDecimal(Clearanceper) / 100), 3);
                            TOTCOST = Math.Round(AssvalueE + cusdutuyI + ClearanceamtJ, 3);
                            LANDINGCH = Math.Round(TOTCOST - IGSTamtH - InsuranceamtD, 3);

                            // Add data to dt (unchanged)
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                                DataRow dr = dt.NewRow();
                                dr["PO_NO"] = poNo;
                                dr["PO_PART_NO"] = partId;
                                dr["PO_PART_NAME"] = partName;
                                dr["INV_DC_QTY"] = invDcQty;
                                dr["ACTUAL_QTY"] = actQty;
                                dr["PO_QTY"] = txtpoqty.Text;
                                dr["PO_BAL_QTY"] = txtpobalqty.Text;
                                dr["RATE"] = rate;
                                dr["Batch"] = txtbatchno.Text.ToUpper();
                                //dr["TOTAL_AMOUNT"] = totalAmount;
                                //dr["TOTBALQTY"] = totalQty1;
                                //dr["TOTPOBALQTY"] = totalQty11;
                                dr["excry"] = txtbasicinr.Text;
                                dr["Freightper"] = Freightper;
                                dr["Freightamt"] = FreightamtB;
                                dr["Landingper"] = Landingper;
                                dr["Landingamt"] = LandingamtC;
                                dr["Insuranceper"] = Insuranceper;
                                dr["Insuranceamt"] = InsuranceamtD;

                                dr["BCDper"] = BCDper;
                                dr["BCDamt"] = BCDamtF;
                                dr["SWSper"] = SWSper;
                                dr["SWSamt"] = SWSamtG;
                                dr["IGSTper"] = IGSTpe;
                                dr["IGSTamt"] = IGSTamtH;
                                dr["Clearanceper"] = Clearanceper;
                                dr["Clearanceamt"] = ClearanceamtJ;
                                dr["totcost"] = TOTCOST;

                                dr["TOTAL_AMOUNT"] = LANDINGCH;
                                dt.Rows.Add(dr);

                                // Update dtCumulativeQty
                                //if (dtCumulativeQty.ContainsKey(partId))
                                //    dtCumulativeQty[partId] += actQty;
                                //else
                                //    dtCumulativeQty[partId] = actQty;
                                var key = (partId, poNo);
                                if (dtCumulativeQty.ContainsKey(key))
                                    dtCumulativeQty[key] += actQty;
                                else
                                    dtCumulativeQty[key] = actQty;
                            }

                            // Add data to dt1 (unchanged)
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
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
                UpdateUI:
                    // Save DataTables to ViewState and rebind GridViews (unchanged)
                    ViewState["GridData"] = dt;
                    ViewState["GridData1"] = dt1;
                    BindGrid(dt);
                    BindGrid1(dt1);
                    ddlcomidname.Enabled = false;

                    // Update UI visibility (unchanged)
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
          
                }
            }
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
                //dt1.Rows.RemoveAt(rowIndex);

                // Save the updated DataTable back to ViewState
                ViewState["GridData"] = dt;
                //ViewState["GridData1"] = dt1;

                // Rebind the GridView to reflect the changes
                BindGrid(dt);
                //BindGrid1(dt1);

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
                
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {


            //Validationtextox();
            if (string.IsNullOrWhiteSpace(txtvechicleno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vehicle No  ";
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
            string dro = ddlStore.SelectedItem.Text;
            if (dro == "Select Store")
            {
                Add.Visible = true;
                lbalert.Visible = true;
                Save.Visible = true;
                lbalert.Text = "Please Select Store";
                return;
            }
            var firstGridData = GetFirstGridData();
            var secondGridData = GetSecondGridData();

            string sgstamt = "";
            string cgstamt = "";
            string igstamt = "";
            string store = ddlStore.SelectedItem.ToString();

            string ponumber = "";
            string partnumber = ""; decimal price = 0;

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
                        foreach (var item in firstGridData)
                        {
                            ponumber = item.PONumber;

                            partnumber = item.PartNumber;
                            decimal poqty = Convert.ToDecimal(item.POBalQuantity);
                            decimal acqty = Convert.ToDecimal(item.InvoiceQuantity);
                            decimal coilqty = Convert.ToDecimal(item.ActualQuantity);
                            decimal balsheet = poqty - acqty;
                            decimal balcoil = poqty - coilqty;

                            
                            
                            string query1 = "INSERT INTO GOODS_RECEIPT_DETAILS (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,PART_NO,PART_NAME,INV_DCQTY,ACTUAL_QTY,RATE,TOTAL_AMT,USERSTAMP,TIMESTAMP,COMP_NAME,BASICVALUE_INR,FREIGHT_CHARGES,LANDING_CHARGES,INSURANCE,BCD,SWS,IGST_CKD,CLEARANCE,FREIGHT_CHARGESAMT,LANDING_CHARGESAMT,INSURANCEAMT,BCDAMT,SWSAMT,IGST_CKDAMT,CLEARANCEAMT,TOTALCOST,BATCH_NO) VALUES" +
                                " (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @PartNumber, @PartName, @InvoiceQty, @ActualQty, @Rate, @TotalAmt, @Userstamp, @Timestamp,@compname,@BASICVALUE_INR,@FREIGHT_CHARGES,@LANDING_CHARGES,@INSURANCE,@BCD,@SWS,@IGST_CKD,@CLEARANCE,@FREIGHT_CHARGESAMT,@LANDING_CHARGESAMT,@INSURANCEAMT,@BCDAMT,@SWSAMT,@IGST_CKDAMT,@CLEARANCEAMT,@TOTALCOST,@BatchNo)";

                            using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            {
                                cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                cmd1.Parameters.AddWithValue("@PONumber", item.PONumber);
                                cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                cmd1.Parameters.AddWithValue("@InvoiceQty", item.InvoiceQuantity);
                                cmd1.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                cmd1.Parameters.AddWithValue("@Rate", item.Rate);           
                                                        
                                cmd1.Parameters.AddWithValue("@TotalAmt", item.TotalAmount);
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));                               
                                cmd1.Parameters.AddWithValue("@compname", compname.Text.Trim());


                                cmd1.Parameters.AddWithValue("@BASICVALUE_INR", item.excry);
                                cmd1.Parameters.AddWithValue("@FREIGHT_CHARGES", item.Freightper);
                                cmd1.Parameters.AddWithValue("@LANDING_CHARGES", item.Landingper);
                                cmd1.Parameters.AddWithValue("@INSURANCE", item.Insuranceper);
                                cmd1.Parameters.AddWithValue("@BCD", item.BCDper);
                                cmd1.Parameters.AddWithValue("@SWS", item.SWSper);

                                cmd1.Parameters.AddWithValue("@IGST_CKD", item.IGSTper);
                                cmd1.Parameters.AddWithValue("@CLEARANCE", item.Clearanceper);
                                cmd1.Parameters.AddWithValue("@FREIGHT_CHARGESAMT", item.Freightamt);
                                cmd1.Parameters.AddWithValue("@LANDING_CHARGESAMT", item.Landingamt);
                                cmd1.Parameters.AddWithValue("@INSURANCEAMT", item.Insuranceamt);
                                cmd1.Parameters.AddWithValue("@BCDAMT", item.BCDamt);

                                cmd1.Parameters.AddWithValue("@SWSAMT", item.SWSamt);
                                cmd1.Parameters.AddWithValue("@IGST_CKDAMT", item.IGSTamt);
                                cmd1.Parameters.AddWithValue("@CLEARANCEAMT", item.Clearanceamt);
                                cmd1.Parameters.AddWithValue("@TOTALCOST", item.totcost);
                                cmd1.Parameters.AddWithValue("@BatchNo", item.Batch);


                                cmd1.ExecuteNonQuery();
                            }

                            decimal stockqty1 = 0, invqty1 = 0, actqtys1 = 0, TheKGS1 = 0, totqty1 = 0; decimal qtykg1 = 0; decimal inputqty1 = 0; decimal totinputqty1 = 0; String mattype1 = "";

                            decimal stockqty = 0, invqty = 0, actqtys = 0, TheKGS = 0, totqty = 0; decimal qtykg = 0; decimal inputqty = 0; decimal totinputqty = 0; String mattype = "";


                            string part = "SELECT * FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(part, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    con.Open();
                                    SqlDataReader rdr1 = cmd.ExecuteReader();
                                    if (rdr1.Read())
                                    {
                                        //stockqty = Convert.ToDecimal(rdr["QTY"]);
                                        mattype = rdr1["MATERIAL_TYPE"].ToString();
                                        mattype1 = rdr1["MATERIAL_TYPE"].ToString();
                                    }
                                    rdr1.Close();
                                }
                            }
                            actqtys1 = Convert.ToDecimal(item.ActualQuantity);  // INV/DC QTY(KG)
                            invqty1 = Convert.ToDecimal(item.InvoiceQuantity); //INV / DC QTY(NO)

                            string Store_qry = "INSERT INTO STORE_TRANSACTION (GR_NO,STORE_NAME, PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP,STATUS,QTYKGS,BATCH_NO) VALUES (@GRNumber,@Store, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp,@status,@QtyINKG,@batch)";
                            using (SqlConnection _con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd1 = new SqlCommand(Store_qry, _con))
                                {
                                    cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                    cmd1.Parameters.AddWithValue("@Store", ddlStore.SelectedValue);
                                    cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                    cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                    cmd1.Parameters.AddWithValue("@Qty", actqtys1);
                                    cmd1.Parameters.AddWithValue("@QtyINKG", actqtys1);
                                    cmd1.Parameters.AddWithValue("@batch", item.Batch);
                                    cmd1.Parameters.AddWithValue("@status", "OPEN");
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    _con.Open();
                                    cmd1.ExecuteNonQuery();
                                    _con.Close();
                                }
                            }



                            string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(stockpart, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    con.Open();
                                    SqlDataReader rdr = cmd.ExecuteReader(); if (rdr.Read())
                                    {

                                        stockqty = rdr["QTY"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY"].ToString())
                          ? Convert.ToDecimal(rdr["QTY"]) : 0;

                                        qtykg = rdr["QTY_KG"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY_KG"].ToString())
                                                ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;


                                        actqtys = Convert.ToDecimal(item.ActualQuantity);  // INV/DC QTY(KG)
                                        invqty = Convert.ToDecimal(item.InvoiceQuantity); //INV / DC QTY(NO)




                                        if (mattype == "OTHERS")
                                        {
                                            totinputqty = qtykg + actqtys; //KG
                                            totqty = stockqty + actqtys;  //NO
                                        }



                                        string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG = @totQty WHERE PART_ID = @PartNo";
                                        using (SqlConnection _con = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                            {
                                                _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                                _cmd.Parameters.AddWithValue("@Qty", totqty);
                                                _cmd.Parameters.AddWithValue("@totQty", totinputqty);
                                                _con.Open();
                                                _cmd.ExecuteNonQuery();
                                                _con.Close();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        actqtys = Convert.ToDecimal(item.ActualQuantity);  // INV/DC QTY(KG)
                                        invqty = Convert.ToDecimal(item.InvoiceQuantity); //INV / DC QTY(NO)



                                        string insertqry = "INSERT INTO STOCK (PART_ID,QTY,F_STATUS,F_USER_STAMP,F_TIME_STAMP,QTY_KG) VALUES (@PartNo,@Qty,@Status,@Userstamp,@Timestamp,@totQty)";
                                        using (SqlConnection _con = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd = new SqlCommand(insertqry, _con))
                                            {
                                                _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                                _cmd.Parameters.AddWithValue("@Qty", actqtys);
                                                _cmd.Parameters.AddWithValue("@totQty", actqtys);
                                                _cmd.Parameters.AddWithValue("@Status", "NEW");
                                                _cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                                _cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                                _con.Open();
                                                _cmd.ExecuteNonQuery();
                                                _con.Close();
                                            }
                                        }
                                    }
                                }
                            }




                            string part1 = "SELECT * FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(part1, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    con.Open();
                                    SqlDataReader rdr1 = cmd.ExecuteReader();
                                    if (rdr1.Read())
                                    {
                                        //stockqty = Convert.ToDecimal(rdr["QTY"]);
                                        mattype = rdr1["MATERIAL_TYPE"].ToString();
                                    }
                                    rdr1.Close();
                                }

                            }

                            //if (mattype == "SHEET")
                            //{
                            //    string updqry2 = "UPDATE PURCHASE_ORDERDETAILS SET PO_BALQTY = @Qty WHERE PO_PART_NO = @PartNo AND PO_NO = @PONumber";
                            //    using (SqlConnection _con2 = new SqlConnection(connectionString))
                            //    {
                            //        using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
                            //        {
                            //            _cmd2.Parameters.AddWithValue("@PartNo", item.PartNumber);
                            //            _cmd2.Parameters.AddWithValue("@Qty", balsheet);
                            //            _cmd2.Parameters.AddWithValue("@PONumber", item.PONumber);
                            //            _con2.Open();
                            //            _cmd2.ExecuteNonQuery();
                            //            _con2.Close();
                            //        }
                            //    }
                            //}
                            //else
                            //{


                                
                           }

                        var groupedData1 = firstGridData
                           .GroupBy(x => x.PartNumber)
                           .Select(g => new
                           {
                               PartNumber = g.First().PartNumber,
                               PONumber = g.First().PONumber, // Assuming PONumber is same for the group
                               POQTY = g.First().POQuantity,
                               POBalQuantity1 = g.First().POBalQuantity, // Assuming same PO balance   
                              
                               TotalInvoiceQty = g.Sum(x => Convert.ToDecimal(x.InvoiceQuantity)),
                               TotalCoilQty = g.Sum(x => Convert.ToDecimal(x.ActualQuantity)),
                              
                           }).ToList();
                        foreach (var item in groupedData1)
                        {
                        decimal   balcoil = Convert.ToDecimal(item.POBalQuantity1) - item.TotalCoilQty;

                            string updqry2 = "UPDATE PURCHASE_ORDERDETAILS SET PO_BALQTY = @Qty WHERE PO_PART_NO = @PartNo AND PO_NO = @PONumber";
                            using (SqlConnection _con2 = new SqlConnection(connectionString))
                            {
                                using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
                                {
                                    _cmd2.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    _cmd2.Parameters.AddWithValue("@Qty", balcoil);
                                    _cmd2.Parameters.AddWithValue("@PONumber", item.PONumber);
                                    _con2.Open();
                                    _cmd2.ExecuteNonQuery();
                                    _con2.Close();
                                }
                            }
                        }
                        //}

                        //if (cbqtychk.Checked)
                        //{
                        //    foreach (var item in secondGridData)
                        //    {
                        //        string query3 = "INSERT INTO QUALITY_TRANSACTION (QC_NO, GE_NO, GR_NO, PO_NO, PART_NO, PART_NAME, ACTUAL_QTY, REJECTED_QTY, REMARKS, USERSTAMP, TIMESTAMP) VALUES (@QCNumber, @GENumber, @GRNumber, @PONumber, @PartNumber, @PartName, @ActualQty, @RejectedQty, @Remarks, @Userstamp, @Timestamp)";

                        //        using (SqlCommand cmd3 = new SqlCommand(query3, conn, transaction))
                        //        {
                        //            cmd3.Parameters.AddWithValue("@QCNumber", nextQCNumber);
                        //            cmd3.Parameters.AddWithValue("@GENumber", nextGENumber);
                        //            cmd3.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                        //            cmd3.Parameters.AddWithValue("@PONumber", item.PONumber);
                        //            cmd3.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                        //            cmd3.Parameters.AddWithValue("@PartName", item.PartName);
                        //            cmd3.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                        //            cmd3.Parameters.AddWithValue("@RejectedQty", item.RejectedQuantity);
                        //            cmd3.Parameters.AddWithValue("@Remarks", item.Remarks);
                        //            cmd3.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                        //            cmd3.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                        //            cmd3.ExecuteNonQuery();
                        //        }
                        //    }
                        //}
                        transaction.Commit();

                        string GRD_qry = "SELECT  sum(TOTAL_AMT) as TOTAL_AMT FROM GOODS_RECEIPT_DETAILS WHERE  GE_NO = @GENumber";
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                            {
                                cmd.Parameters.AddWithValue("@PONo", ponumber);
                                cmd.Parameters.AddWithValue("@PartNo", partnumber);
                                cmd.Parameters.AddWithValue("@GENumber", nextGENumber);

                                con.Open();
                                SqlDataReader rdr = cmd.ExecuteReader();
                                decimal totalSGST = 0, totalCGST = 0, totalIGST = 0, totalAMT = 0, taxamt = 0, netamt = 0;

                                while (rdr.Read())
                                {
                                    
                                    totalAMT = Convert.ToDecimal(rdr["TOTAL_AMT"]);
                                }

                                netamt =  totalAMT;

                                rdr.Close();


                                string cmpid = "", cmpname = "", typ = "";
                                string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME,PO_TYPE FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                                {
                                    cmd4.Parameters.AddWithValue("@PONo", ponumber);
                                    //con.Open();
                                    SqlDataReader rdr4 = cmd4.ExecuteReader();

                                    while (rdr4.Read())
                                    {
                                        cmpid = Convert.ToString(rdr4["PO_COMPANYID"]);
                                        cmpname = Convert.ToString(rdr4["PO_COMPANYNAME"]);
                                        typ = Convert.ToString(rdr4["PO_TYPE"]);
                                    }
                                    rdr4.Close();
                                }


                                string query2 = "INSERT INTO GOODS_RECEIPT (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,INV_DC_NO,INV_DC_DATE,COMPANY_ID,COMPANY_NAME,VEHICLE_NO,DEPARTMENT,DIVISION,NET_AMT,USERSTAMP,TIMESTAMP,TYPE) VALUES (@GENumber,@Timestamp,@GRNumber,@Timestamp,@PONumber,@InvDCNo,@InvDate,@CmpId,@CmpName,@VehicleNumber,@Department,@Division,@NET_AMT,@Userstamp,@Timestamp,@type)";

                                string dc = txtdcinvoiceno.Text;
                                string vec = txtvechicleno.Text;
                                string invdate = txtinvdcdate.Text;

                                using (SqlCommand cmd2 = new SqlCommand(query2, conn, transaction))
                                {
                                    cmd2.Parameters.AddWithValue("@GENumber", nextGENumber);
                                    cmd2.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                    cmd2.Parameters.AddWithValue("@PONumber", ponumber);
                                    cmd2.Parameters.AddWithValue("@InvDCNo", dc);
                                    cmd2.Parameters.AddWithValue("@InvDate", invdate);
                                    cmd2.Parameters.AddWithValue("@CmpId", cmpid);
                                    cmd2.Parameters.AddWithValue("@CmpName", cmpname);
                                    cmd2.Parameters.AddWithValue("@VehicleNumber", vec);
                                    cmd2.Parameters.AddWithValue("@Department", lbldep.Text);
                                    cmd2.Parameters.AddWithValue("@Division", lbldiv.Text);                                    
                                    //cmd2.Parameters.AddWithValue("@TotalAmt", totalAMT);                                   
                                    cmd2.Parameters.AddWithValue("@NET_AMT", netamt);
                                    cmd2.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd2.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    cmd2.Parameters.AddWithValue("@type", typ);
                                    
                                    cmd2.ExecuteNonQuery();
                                }
                            }
                        }

                        txtponumber.Text = "";
                        if (ddlPartno_name.Items.Count > 0)
                            ddlPartno_name.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")

                        txtvechicleno.Text = "";
                        txtdcinvoiceno.Text = "";
                        txtinvdcdate.Text = "";


                        
                        cbqtychk.Checked = false;  // Uncheck the checkbox
                        ddlStore.SelectedIndex = 0;  // Reset dropdown to "Select Store"
                        compname.Text = "";


                        Add.Visible = false; // Disable the button

                        cbqtychk.Visible = false;

                        ddlStore.Visible = false;
                        //Save.Visible = false;
                        //StoreSection.Visible = false;
                        qualitySection.Visible = false;
                        ddlcomidname.Enabled = true;
                        ddlcomidname.Items.Clear();
                        DetailGrid();

                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;

                        ClearGrids();

                        //Print

                        string grno = nextGRNumber;

                        //Template(grno.ToString().Trim());

                        //ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);


                    }
                    catch (Exception ex)
                    {
                        //transaction.Rollback();
                        //Check if the transaction is still valid before calling Rollback
                        //if (transaction != null)
                        //{
                        //    transaction.Rollback();
                        //}
                        Utilities.LogErrors(ex);
                        //Handle the exception(e.g., logging)
                        throw ex;
                    }
                }
            }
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
            public string Batch { get; set; }

            public string excry { get; set; }
            public string Freightper { get; set; }
            public string Freightamt { get; set; }
            public string Landingper { get; set; }
            public string Landingamt { get; set; }
            public string Insuranceper { get; set; }
            public string Insuranceamt { get; set; }
            public string BCDper { get; set; }
            public string BCDamt { get; set; }
            public string SWSper { get; set; }
            public string SWSamt { get; set; }
            public string IGSTper { get; set; }
            public string IGSTamt { get; set; }
            public string Clearanceper { get; set; }
            public string Clearanceamt { get; set; }
            public string totcost { get; set; }
            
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
                    Batch = ((TextBox)row.FindControl("txtbatch")).Text,
                    excry = ((TextBox)row.FindControl("txtexcry")).Text,

                    Freightper = ((TextBox)row.FindControl("txtfreight")).Text,
                    Freightamt = ((TextBox)row.FindControl("txtxtfreightamt")).Text,
                    Landingper = ((TextBox)row.FindControl("txtlanding")).Text,
                    Landingamt = ((TextBox)row.FindControl("txtlandingamt")).Text,
                    Insuranceper = ((TextBox)row.FindControl("txtinsurance")).Text,
                    Insuranceamt = ((TextBox)row.FindControl("txtinsuranceamt")).Text,
                    BCDper = ((TextBox)row.FindControl("txtbcd")).Text,
                    BCDamt = ((TextBox)row.FindControl("txtbcdamt")).Text,
                    SWSper = ((TextBox)row.FindControl("txtsws")).Text,
                    SWSamt = ((TextBox)row.FindControl("txtswsamt")).Text,
                    IGSTper = ((TextBox)row.FindControl("txtigst")).Text,
                    IGSTamt = ((TextBox)row.FindControl("txtigstamt")).Text,
                    Clearanceper = ((TextBox)row.FindControl("txtclearance")).Text,
                    Clearanceamt = ((TextBox)row.FindControl("txtclearanceamt")).Text,
                    totcost = ((TextBox)row.FindControl("txttotcost")).Text,
                    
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
    }
    }
    
