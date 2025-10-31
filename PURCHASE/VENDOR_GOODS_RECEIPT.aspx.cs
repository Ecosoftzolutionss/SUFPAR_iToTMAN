using iTextSharp.text.pdf;
using Microsoft.Reporting.WebForms;
using OnBarcode.Barcode;
using SqlServerTypes;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls.Primitives;
//using static IERP.MANUAL_GOODS_RECEIPT;
using static iTextSharp.text.pdf.AcroFields;

namespace IERP
{
    public partial class VENDOR_GOODS_RECEIPT : System.Web.UI.Page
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

            qualitySection.Visible = false;
            StoreSection.Visible = false;

            //if (Session["id"] == null)
            //{
            //    Response.Redirect("~/Login.aspx");
            //}
            //lbusername.Text = Session["disname"].ToString();
            //lbldep.Text = Session["department"].ToString();
            //lbldiv.Text = Session["division"].ToString();
            if (!IsPostBack)
            {

                string value = Request.QueryString["value"];
                if (!string.IsNullOrEmpty(value))
                {
                    // Store in ViewState or Hidden Field for later use
                    ViewState["PassedValue"] = value;
                    lbalert.Text = "Received: " + value; // Show it on UI
                }





                store();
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
            }
            lbalert.Visible = false;
            DetailGrid();
        }
        public void store()
        {
            //con.Open();
            //SqlCommand com2 = new SqlCommand("select *  from STORE  ", con);
            //// table name   
            //SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            //DataTable dt2 = new DataTable();
            //sda2.Fill(dt2);
            //ddlStore.DataSource = dt2;
            //ddlStore.DataBind();
            //con.Close();

            con.Open();
            SqlCommand com2 = new SqlCommand("SELECT * FROM STORE", con); // Fetch required columns
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);

            // Add "Select Store" item manually
            ddlStore.Items.Clear();
            ddlStore.Items.Add(new ListItem("Select Store", "0"));

            // Bind Data to Dropdown
            ddlStore.DataSource = dt2;
            ddlStore.DataTextField = "STORE_NAME"; // Display text
            ddlStore.DataValueField = "ID";  // Value field
            ddlStore.DataBind();

            // Set "VENDOR" as default if it exists in the dataset
            ListItem vendorItem = ddlStore.Items.FindByText("VENDOR");
            if (vendorItem != null)
            {
                ddlStore.SelectedValue = vendorItem.Value;
            }

            con.Close();
        }

        private void DetailGrid()
        {
            string TYPE = "VENDOR";
            con.Open();
            SqlCommand cmd = new SqlCommand(" SELECT * FROM GOODS_RECEIPT WHERE TYPE = '"+ TYPE + "' ORDER BY ID DESC; ", con);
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

        protected void trolley_Command(object sender, CommandEventArgs e)
        {

        }
        public void Validationtextox()
        {
            if (string.IsNullOrWhiteSpace(txtVehicleno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vehicle No  ";
                txtVehicleno.Focus();
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtdcno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice/Dc Number ";
                txtdcno.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice/Dc Date ";
                txtinvdcdate.Focus();
                return;
            }
        }

        protected void Search_Click(object sender, EventArgs e)
        {

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                {
                    cmd4.Parameters.AddWithValue("@PONo", txtPonumber.Text);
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

            con.Open();
            //SqlCommand cmd = new SqlCommand("SELECT DD.DC_NO,DD.PART_NO,DD.INPART_NO,DD.PART_NAME,DD.UOM,DD.RATE,DD.QTY,DD.HSN_CODE,DD.SGST_PER,DD.CGST_PER,DD.IGST_PER,D.PO_NO,D.PO_DATE,D.PR_NO,D.PR_DATE,D.PR_TYPE,D.PO_TYPE FROM DC_DETAILS DD INNER JOIN  DC D ON DD.DC_NO = D.DC_NO WHERE D.PO_NO = '" + txtPonumber.Text + "'", con);
            //SqlCommand cmd = new SqlCommand("SELECT DD.DC_NO,DD.PART_NO,DD.PART_NAME,DD.UOM,DD.RATE,DD.QTY,DD.HSN_CODE,DD.SGST_PER,DD.CGST_PER,DD.IGST_PER,D.PO_NO,D.PO_DATE,D.PR_NO,D.PR_DATE,D.PR_TYPE,D.PO_TYPE FROM DC_DETAILS DD INNER JOIN  DC D ON DD.DC_NO = D.DC_NO WHERE D.PO_NO = '" + txtPonumber.Text + "'", con);
            //SqlCommand cmd = new SqlCommand("WITH CTE AS(SELECT DD.DC_NO, DD.PART_NO as INPART_NO , DD.PART_NAME, DD.UOM, DD.RATE, DD.QTY,DD.BAL_QTY, DD.HSN_CODE,DD.SGST_PER, DD.CGST_PER, DD.IGST_PER, D.PO_NO, D.PO_DATE, D.PR_NO,D.PR_DATE, D.PR_TYPE, D.PO_TYPE, ROW_NUMBER() OVER(PARTITION BY DD.PART_NO ORDER BY D.DC_NO) AS rn FROM DC_DETAILS DD INNER JOIN DC D ON DD.DC_NO = D.DC_NO WHERE D.PO_NO = '" + txtPonumber.Text + "') SELECT* FROM CTE WHERE rn = 1;", con);

            SqlCommand cmd = new SqlCommand("WITH CTE AS(SELECT DD.DC_NO, DD.INPART_NO , DD.PART_NAME, DD.UOM, DD.RATE, DD.QTY,DD.BAL_QTY, DD.HSN_CODE,DD.SGST_PER, DD.CGST_PER, DD.IGST_PER, D.PO_NO, D.PO_DATE, D.PR_NO,D.PR_DATE, D.PR_TYPE, D.PO_TYPE, ROW_NUMBER() OVER(PARTITION BY DD.PART_NO ORDER BY D.DC_NO) AS rn FROM DC_DETAILS DD INNER JOIN DC D ON DD.DC_NO = D.DC_NO WHERE D.PO_NO = '" + txtPonumber.Text + "') SELECT* FROM CTE WHERE rn = 1;", con);


            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvDetails.DataSource = ds;
                gvDetails.DataBind();
                gvDetails.Visible = true;
                Add.Visible = true;

                //qualitySection.Visible = true;
                //StoreSection.Visible = true;

            }
            else
            {
                compname.Text = "";
                lbalert.Visible = true;
                lbalert.Text = Alerts.Notfound;
                gvDetails.Visible = false;
            }

            return;
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            string trolleyname;
            decimal trolleywt=0;
            foreach (GridViewRow gvrow in gvDetails.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chkSelect");
                if (chk != null && chk.Checked)
                {
                    TextBox txtindcqty = gvrow.Cells[11].FindControl("txtindcqty") as TextBox;
                    TextBox txtactualqty = gvrow.Cells[12].FindControl("txtactualqty") as TextBox;
                    TextBox txttrolleyno = gvrow.Cells[13].FindControl("txttrolleyno") as TextBox;

                    TextBox txtpartno = gvrow.Cells[4].FindControl("txtpartno") as TextBox;

                    Validationtextox(); 
                    if (lbalert.Visible)
                    {
                        CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                        chkbox.Checked = false;
                        return;
                    }

                    if ((string.IsNullOrWhiteSpace(txtindcqty.Text)))  // CHECK INV/DC QTY IS EMPTY
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Invoice/DC Quantity Can't be Empty";
                        CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                        chkbox.Checked = false;
                        TextBox txtindcqtys = gvrow.Cells[11].FindControl("txtindcqty") as TextBox;
                        txtindcqtys.Text = "";
                        txtindcqtys.BorderColor = System.Drawing.Color.Red;
                        return;
                    }
                    if ((string.IsNullOrWhiteSpace(txtactualqty.Text))) // CHECK ACTUAL QTY IS EMPTY
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Actual Quantity Can't be Empty";
                        CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                        chkbox.Checked = false;
                        TextBox txtactualqtys = gvrow.Cells[12].FindControl("txtactualqty") as TextBox;
                        txtactualqtys.Text = "";
                        txtactualqtys.BorderColor = System.Drawing.Color.Red;
                        return;

                    }
                    if ((string.IsNullOrWhiteSpace(txttrolleyno.Text))) // CHECK TROLLEY IS EMPTY
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Trolley Can't be Empty";
                        CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                        chkbox.Checked = false;
                        TextBox txttrolleynos = gvrow.Cells[10].FindControl("txttrolleyno") as TextBox;
                        txttrolleynos.Text = "";
                        txttrolleynos.BorderColor = System.Drawing.Color.Red;
                        return;
                    }
                    if ((Convert.ToDecimal((gvrow.Cells[9].FindControl("txtqty") as TextBox).Text.ToString()) < Convert.ToDecimal((gvrow.Cells[11].FindControl("txtindcqty") as TextBox).Text.ToString())))    // CHECK INVOICE QTY IS MORE THAN PO QTY
                    {
                        lbalert.Visible = true;
                        //lbalert.Text = "Po Quantity is more than  Actual Quantity";
                        lbalert.Text = " INV/DC Qty  Can't be More Than PO Qty";
                        CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                        chkbox.Checked = false;
                        TextBox qty = gvrow.Cells[11].FindControl("txtindcqty") as TextBox;
                        qty.Text = "";
                        qty.BorderColor = System.Drawing.Color.Red;
                        return;
                    }

                    if ((gvrow.Cells[12].FindControl("txtactualqty") as TextBox).Text.ToString() != "" && (Convert.ToDecimal((gvrow.Cells[12].FindControl("txtactualqty") as TextBox).Text.ToString()) <= Convert.ToDecimal((gvrow.Cells[11].FindControl("txtindcqty") as TextBox).Text.ToString())))   // CHECK  ACTUAL QTY IS GREATER THAN INVOICE QTY
                    {

                        TextBox txtdevs = gvrow.Cells[17].FindControl("txtdev") as TextBox;
                        TextBox txtrm = gvrow.Cells[18].FindControl("txtrm") as TextBox;
                        TextBox txtscrap = gvrow.Cells[19].FindControl("txtscrap") as TextBox;
                        decimal indcqty = Convert.ToDecimal(txtindcqty.Text);
                        decimal actualqty = Convert.ToDecimal(txtactualqty.Text);
                        //decimal devqty = indcqty - actualqty;
                        //txtdevs.Text = devqty.ToString();

                        string qry = "select *  from TROLLEY_MASTER WHERE  TROLLEY_ID = '" + txttrolleyno.Text + "'  ";
                        SqlDataReader rdr = Utilities.executeQuery(qry);
                        if (rdr.Read())
                        {
                            trolleyname = rdr["TROLLEY_NAME"].ToString();
                            trolleywt = Convert.ToDecimal(rdr["TROLLEY_WEIGHT"].ToString());
                        }
                        con.Close();

                        decimal devqty =  actualqty - trolleywt;
                        txtdevs.Text = Math.Round(devqty, 2).ToString();

                        decimal RMWEIGHT = 0; String parttype = ""; decimal SCARBWT = 0; decimal YIELD = 0; decimal scrab = 0; decimal rm = 0;

                        string GRD_qry1 = "SELECT top 1  *   FROM PART_MASTER WHERE  PART_NO = @Partno";
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(GRD_qry1, con))
                            {
                                cmd.Parameters.AddWithValue("@Partno", txtpartno.Text.Trim());

                                con.Open();
                                SqlDataReader rdr1 = cmd.ExecuteReader();

                                while (rdr1.Read())
                                {
                                    //MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                                    RMWEIGHT = rdr1["RM_WEIGHT"] != DBNull.Value && decimal.TryParse(rdr1["RM_WEIGHT"].ToString(), out decimal rmWeight) ? rmWeight : 1;
                                    SCARBWT = rdr1["SCRAP_WEIGHT"] != DBNull.Value && decimal.TryParse(rdr1["SCRAP_WEIGHT"].ToString(), out decimal scarbWt) ? scarbWt : 1;
                                    YIELD = rdr1["YIELD_QUANTITY"] != DBNull.Value && decimal.TryParse(rdr1["YIELD_QUANTITY"].ToString(), out decimal yieldVal) ? yieldVal : 1; // Default to 1
                                }
                                rdr1.Close();
                            }
                        }
                        decimal rms = RMWEIGHT * devqty;
                        decimal scraps = SCARBWT * devqty;
                        decimal finscrap = rms - scraps;

                        txtrm.Text = Math.Round(rms, 2).ToString();
                        txtscrap.Text = Math.Round(finscrap, 2).ToString();

                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Actual Qty Can't be More Than INV/DC Qty";
                        CheckBox chkbox = gvrow.Cells[1].FindControl("chkSelect") as CheckBox;
                        chkbox.Checked = false;
                        TextBox qty = gvrow.Cells[11].FindControl("txtactualqty") as TextBox;
                        qty.Text = "";
                        qty.BorderColor = System.Drawing.Color.Red;
                    }
                }
            }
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

        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SNo", typeof(int));
            dt.Columns.Add("PO_NO", typeof(string));
            dt.Columns.Add("PR_NO", typeof(string));
            dt.Columns.Add("DC_NO", typeof(string));
            dt.Columns.Add("INPART_NO", typeof(string));
            dt.Columns.Add("PART_NAME", typeof(string));
            dt.Columns.Add("UOM", typeof(string));
            dt.Columns.Add("HSN_CODE", typeof(string));
            dt.Columns.Add("BAL_QTY", typeof(decimal));
            dt.Columns.Add("RATE", typeof(decimal));
            dt.Columns.Add("InvoiceQty", typeof(decimal));
            dt.Columns.Add("ActualQty", typeof(decimal));
            dt.Columns.Add("TrolleyNo", typeof(string));
            dt.Columns.Add("RM", typeof(string));
            dt.Columns.Add("Scrap", typeof(string));
            dt.Columns.Add("Deviation", typeof(decimal));
            dt.Columns.Add("SGST_PER", typeof(decimal));
            dt.Columns.Add("CGST_PER", typeof(decimal));
            dt.Columns.Add("IGST_PER", typeof(decimal));
            return dt;
        }
        private DataTable CreateDataTable1()
        {
            // Create a new DataTable
            DataTable dt1 = new DataTable();

            // Define the columns in the DataTable to match your GridView
            dt1.Columns.Add("SNo", typeof(int));               // Serial Number
            dt1.Columns.Add("PO_NO", typeof(string));          // PO Number
            dt1.Columns.Add("PR_NO", typeof(string));          // PR Number
            dt1.Columns.Add("DC_NO", typeof(string));
            dt1.Columns.Add("INPART_NO", typeof(string));     // Part No
            dt1.Columns.Add("PART_NAME", typeof(string));   // Part Name
            dt1.Columns.Add("ActualQty", typeof(decimal));     // Actual Quantity
            dt1.Columns.Add("REJECTED_QTY", typeof(decimal));  // Rejected Quantity
            dt1.Columns.Add("REMARKS", typeof(string));        // Remarks

            return dt1;
        }

        // Bind data to GridView
        private void BindGrid(DataTable dt)
        {
            gedetails.DataSource = dt;
            gedetails.DataBind();
        }


        protected void Add_Click(object sender, EventArgs e)
        {
            DataTable dt = ViewState["GridData"] as DataTable;
            DataTable dt1 = ViewState["GridData1"] as DataTable;

            if (dt.Rows.Count == 0)
            {
                dt = CreateDataTable();
            }
            if (dt1.Rows.Count == 0)
            {
                dt1 = CreateDataTable1();
            }

            foreach (GridViewRow gvrow in gvDetails.Rows)
            {
                CheckBox chk = gvrow.FindControl("chkSelect") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    // Access TextBox controls in the current row
                    string poNo = ((TextBox)gvrow.FindControl("txtpono")).Text;
                    string dcno = ((TextBox)gvrow.FindControl("txtdcno")).Text;
                    string prNo = ((TextBox)gvrow.FindControl("txtprno")).Text;
                    string partNo = ((TextBox)gvrow.FindControl("txtpartno")).Text;
                    string partName = ((TextBox)gvrow.FindControl("txtpartname")).Text;
                    string uom = ((TextBox)gvrow.FindControl("txtuom")).Text;
                    string hsnCode = ((TextBox)gvrow.FindControl("txthsn")).Text;

                    string poBalQty = ((TextBox)gvrow.FindControl("txtqty"))?.Text ?? string.Empty;

                    //int poBalQty = int.TryParse(((TextBox)gvrow.FindControl("txtqty")).Text, out int qty) ? qty : 0;
                    decimal poRate = decimal.TryParse(((TextBox)gvrow.FindControl("txtrate")).Text, out decimal rate) ? rate : 0;

                    string invoiceQty = ((TextBox)gvrow.FindControl("txtindcqty"))?.Text ?? string.Empty;
                    string actualQty = ((TextBox)gvrow.FindControl("txtactualqty"))?.Text ?? string.Empty;
                    string trolleyNo = ((TextBox)gvrow.FindControl("txttrolleyno"))?.Text ?? string.Empty;
                    string deviation = ((TextBox)gvrow.FindControl("txtdev"))?.Text ?? string.Empty;
                   
                    string rm = ((TextBox)gvrow.FindControl("txtrm"))?.Text ?? string.Empty;
                    string scrap = ((TextBox)gvrow.FindControl("txtscrap"))?.Text ?? string.Empty;

                    decimal sgst = decimal.TryParse(((TextBox)gvrow.FindControl("txtsgst")).Text, out decimal sgstVal) ? sgstVal : 0;
                    decimal cgst = decimal.TryParse(((TextBox)gvrow.FindControl("txtcgst")).Text, out decimal cgstVal) ? cgstVal : 0;
                    decimal igst = decimal.TryParse(((TextBox)gvrow.FindControl("txtigst")).Text, out decimal igstVal) ? igstVal : 0;

                    string batno = "";
                    string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @batchno ";

                    using (SqlCommand cmd4 = new SqlCommand(query5, con))
                    {
                        cmd4.Parameters.AddWithValue("@compname", compname.Text);
                        cmd4.Parameters.AddWithValue("@batchno", txtdcno.Text); // Ensure you generate or pass the new batch number

                        con.Open();
                        int count = (int)cmd4.ExecuteScalar();
                        con.Close();

                        if (count > 0)
                        {
                            // Batch number already exists for this customer
                            //MessageBox.Show("Batch number already exists for this customer. Please use a different batch number.");
                            lbalert.Visible = true;
                            lbalert.Text = "Invoice number already exists for this customer.";
                            return;
                        }
                    }




                    // Check for duplicates in dt
                    bool isDuplicate = dt.AsEnumerable().Any(row =>
                        row["PO_NO"].ToString() == poNo &&
                        row["PR_NO"].ToString() == prNo &&
                        row["INPART_NO"].ToString() == partNo);

                    if (!isDuplicate)
                    {
                        // Add the data to the first DataTable
                        DataRow dr = dt.NewRow();
                        dr["SNo"] = dt.Rows.Count + 1;
                        dr["PO_NO"] = poNo;
                        dr["PR_NO"] = prNo;
                        dr["DC_NO"] = dcno;
                        dr["INPART_NO"] = partNo;
                        dr["PART_NAME"] = partName;
                        dr["UOM"] = uom;
                        dr["HSN_CODE"] = hsnCode;
                        dr["BAL_QTY"] = poBalQty;
                        dr["RATE"] = poRate;
                        dr["InvoiceQty"] = invoiceQty;
                        dr["ActualQty"] = actualQty;
                        dr["TrolleyNo"] = trolleyNo;
                        dr["Deviation"] = deviation;

                        dr["RM"] = rm;
                        dr["Scrap"] = scrap;

                        dr["SGST_PER"] = sgst;
                        dr["CGST_PER"] = cgst;
                        dr["IGST_PER"] = igst;
                        dt.Rows.Add(dr);
                                            }
                    else
                    {
                        // Show alert for duplicate but do not break the loop
                        //lbalert.Visible = true;
                        //lbalert.Text = Alerts.Duplicatepart;
                        continue; // Skip to the next checkbox
                    }

                    // Check for duplicates in dt1
                    bool isDuplicate1 = dt1.AsEnumerable().Any(row =>
                        row["PO_NO"].ToString() == poNo &&
                        row["PR_NO"].ToString() == prNo &&
                        row["INPART_NO"].ToString() == partNo);

                    if (!isDuplicate1)
                    {
                        DataRow dr1 = dt1.NewRow();
                        dr1["SNo"] = dt1.Rows.Count + 1;
                        dr1["PO_NO"] = poNo;
                        dr1["PR_NO"] = prNo;
                        dr1["DC_NO"] = dcno;
                        dr1["INPART_NO"] = partNo;
                        dr1["PART_NAME"] = partName;
                        dr1["ActualQty"] = actualQty;
                        dr1["REJECTED_QTY"] = 0;
                        dr1["REMARKS"] = string.Empty;
                        dt1.Rows.Add(dr1);
                    }
                }
            }

            // Save the updated DataTables and rebind the GridViews
            ViewState["GridData1"] = dt1;
            BindGrid1(dt1);

            ViewState["GridData"] = dt;
            BindGrid(dt);

            if (dt.Rows.Count == 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "Select Checkbox To Add Data ";
                qualitySection.Visible = false;
                StoreSection.Visible = false;
            }
            else
            {
                qualitySection.Visible = true;
                StoreSection.Visible = true;
            }

        }
        private void BindGrid1(DataTable dt1)
        {
            // Bind the updated DataTable to the GridView
            Qtycheck.DataSource = dt1;
            Qtycheck.DataBind();
        }
       
        public class FirstGridData
        {
            public string PONumber { get; set; }
            public string PRNumber { get; set; }
            public string DCNumber { get; set; }
            public string PartNumber { get; set; }
            public string POBalQuantity { get; set; }
            public string PartName { get; set; }
            public string UOM { get; set; }
            public string HSN { get; set; }
            public string Qty { get; set; }
            public string Rate { get; set; }
            public string InvoiceQuantity { get; set; }
            public string ActualQuantity { get; set; }
            public string TrolleyNumber { get; set; }
            public string Deviation { get; set; }

            public string RM { get; set; }
            public string Scrap { get; set; }
            public string SGST { get; set; }
            public string CGST { get; set; }
            public string IGST { get; set; }
            public string TotalAmount { get; set; }
        }

        public class SecondGridData
        {
            public string PONumber { get; set; }
            public string PRNumber { get; set; }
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
            foreach (GridViewRow row in gedetails.Rows)
            {
                var data = new FirstGridData
                {
                    PONumber = ((TextBox)row.FindControl("txtpono")).Text,
                    PRNumber = ((TextBox)row.FindControl("txtprno")).Text,
                    DCNumber = ((TextBox)row.FindControl("txtdcno")).Text,
                    PartNumber = ((TextBox)row.FindControl("txtpartno")).Text,
                    PartName = ((TextBox)row.FindControl("txtpartname")).Text,
                    UOM = ((TextBox)row.FindControl("txtuom")).Text,
                    HSN = ((TextBox)row.FindControl("txthsn")).Text,
                    Qty = ((TextBox)row.FindControl("txtqty")).Text,
                    POBalQuantity = ((TextBox)row.FindControl("txtqty")).Text,
                    Rate = ((TextBox)row.FindControl("txtrate")).Text,
                    InvoiceQuantity = ((TextBox)row.FindControl("txtindcqty")).Text,
                    ActualQuantity = ((TextBox)row.FindControl("txtactualqty")).Text,
                    TrolleyNumber = ((TextBox)row.FindControl("txttrolleyno")).Text,
                    Deviation = ((TextBox)row.FindControl("txtdev")).Text,
                    RM = ((TextBox)row.FindControl("txtrm")).Text,
                    Scrap = ((TextBox)row.FindControl("txtscrap")).Text,
                    SGST = ((TextBox)row.FindControl("txtsgst")).Text,
                    CGST = ((TextBox)row.FindControl("txtcgst")).Text,
                    IGST = ((TextBox)row.FindControl("txtigst")).Text,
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
                    PRNumber = ((TextBox)row.FindControl("txtprno")).Text,
                    DCNumber = ((TextBox)row.FindControl("txtdcno")).Text,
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

        protected void Save_Click(object sender, EventArgs e)
        {
            string dro = ddlStore.SelectedItem.Text;
            Validationtextox();
            var firstGridData = GetFirstGridData();
            var secondGridData = GetSecondGridData();
            string sgstamt = "";
            string cgstamt = "";
            string igstamt = "";
            string store = ddlStore.SelectedItem.ToString();

          
            string ponumber = ""; string dcnumber = "";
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
                            dcnumber = item.DCNumber;
                          decimal  poqty = Convert.ToDecimal(item.Qty);

                            decimal pobalqty = Convert.ToDecimal(item.POBalQuantity);
                            decimal acqty = Convert.ToDecimal(item.ActualQuantity);
                            decimal rate = Convert.ToDecimal(item.Rate);

                            // Calculate TotalAmount
                            decimal TotalAmount = acqty * rate;

                            // Convert to string
                            string totalAmountString = TotalAmount.ToString("F2"); // This ensures 2 decimal places

                            // Alternatively, for currency format:
                            string totalAmountStringCurrency = TotalAmount.ToString("C");

                            decimal balqty = poqty - acqty;

                            decimal sgst = Convert.ToDecimal(item.SGST);
                            decimal cgst = Convert.ToDecimal(item.CGST);
                            decimal igst = Convert.ToDecimal(item.IGST);
                            price = Convert.ToDecimal(TotalAmount);

                            sgstamt = (price * sgst / 100).ToString("0.00");
                            cgstamt = (price * cgst / 100).ToString("0.00");
                            igstamt = (price * igst / 100).ToString("0.00");

                            String MATTYPE = ""; String RMWEIGHT = ""; String parttype = ""; String SCARBWT = ""; String YIELD = ""; decimal scrab = 0; decimal rm = 0;

                            string GRD_qry1 = "SELECT top 1  *   FROM PART_MASTER WHERE  PART_NO = @Partno";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(GRD_qry1, con))
                                {
                                    cmd.Parameters.AddWithValue("@Partno", item.PartNumber);

                                    con.Open();
                                    SqlDataReader rdr = cmd.ExecuteReader();

                                    while (rdr.Read())
                                    {
                                        //MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                                        RMWEIGHT = rdr["RM_WEIGHT"].ToString();
                                        parttype = rdr["type"].ToString();
                                        SCARBWT = rdr["SCRAP_WEIGHT"].ToString();
                                        YIELD = rdr["YIELD_QUANTITY"].ToString();
                                    }
                                    rdr.Close();
                                }
                            }
                            scrab = ((Convert.ToDecimal(SCARBWT) * (Convert.ToDecimal(item.ActualQuantity))));
                            rm = ((Convert.ToDecimal(RMWEIGHT) * (Convert.ToDecimal(item.ActualQuantity))));
                            scrab = rm - scrab;
                            string query1 = "INSERT INTO GOODS_RECEIPT_DETAILS (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,PR_NO,DC_NO,PART_NO,PART_NAME,UOM,HSN_CODE,RATE,INV_DCQTY,BAL_QTY,ACTUAL_QTY,TROLLEY_NO,DEVIATION,SGST_PER,CGST_PER,IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE,TOTAL_AMT,USERSTAMP,TIMESTAMP,ATTR1,ATTR2) VALUES (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @PRNumber, @DCNumber, @PartNumber, @PartName, @UOM, @HSN, @Rate, @InvoiceQty, @ActualQty, @ActualQty, @TrolleyNumber, @Deviation, @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp,@scrab,@rm)";

                            using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            {
                                //@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, PRNumber, DCNumber, @PartNumber, @PartName, @UOM, @HSN, @Rate, @InvoiceQty, @ActualQty, @ActualQty, @TrolleyNumber, @Deviation, @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp
                                cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                cmd1.Parameters.AddWithValue("@PONumber", item.PONumber);
                                cmd1.Parameters.AddWithValue("@PRNumber", item.PRNumber);
                                cmd1.Parameters.AddWithValue("@DCNumber", item.DCNumber);
                                cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                cmd1.Parameters.AddWithValue("@UOM", item.UOM);
                                cmd1.Parameters.AddWithValue("@HSN", item.HSN);
                                cmd1.Parameters.AddWithValue("@Rate", item.Rate);
                                cmd1.Parameters.AddWithValue("@InvoiceQty", item.InvoiceQuantity);
                                cmd1.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                cmd1.Parameters.AddWithValue("@TrolleyNumber", item.TrolleyNumber);
                                cmd1.Parameters.AddWithValue("@Deviation", item.Deviation);
                                cmd1.Parameters.AddWithValue("@SGST", sgst);
                                cmd1.Parameters.AddWithValue("@CGST", cgst);
                                cmd1.Parameters.AddWithValue("@IGST", igst);
                                cmd1.Parameters.AddWithValue("@SGSTAmt", sgstamt);
                                cmd1.Parameters.AddWithValue("@CGSTAmt", cgstamt);
                                cmd1.Parameters.AddWithValue("@IGSTAmt", igstamt);
                                cmd1.Parameters.AddWithValue("@TotalAmt", price);
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                cmd1.Parameters.AddWithValue("@scrab", scrab);
                                cmd1.Parameters.AddWithValue("@rm", rm);
                                cmd1.ExecuteNonQuery();
                            }

                            decimal stockqty = 0, actqtys = 0, totqty = 0,sscrabwt = 0,stockqty1 = 0, stockqty2 = 0;

                            sscrabwt = rm - scrab;
                            string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(stockpart, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    con.Open();
                                    SqlDataReader rdr = cmd.ExecuteReader();
                                    if (rdr.Read())
                                    {
                                        stockqty = Convert.ToDecimal(rdr["QTY"]);
                                        stockqty1 = Convert.ToDecimal(rdr["QTY_KG"]);
                                        actqtys = Convert.ToDecimal(item.ActualQuantity);
                                        totqty = stockqty + actqtys;
                                        stockqty2 = sscrabwt + stockqty1;

                                        string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG=@Qty1 WHERE PART_ID = @PartNo";
                                        using (SqlConnection _con = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                            {
                                                _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                                _cmd.Parameters.AddWithValue("@Qty", totqty);
                                                _cmd.Parameters.AddWithValue("@Qty1", stockqty2);
                                                _con.Open();
                                                _cmd.ExecuteNonQuery();
                                                _con.Close();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        string insertqry = "INSERT INTO STOCK (PART_ID,QTY,F_STATUS,F_USER_STAMP,F_TIME_STAMP,QTY_KG) VALUES (@PartNo,@Qty,@Status,@Userstamp,@Timestamp,@Qty1)";
                                        using (SqlConnection _con = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd = new SqlCommand(insertqry, _con))
                                            {
                                                _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                                _cmd.Parameters.AddWithValue("@Qty", item.ActualQuantity);
                                                _cmd.Parameters.AddWithValue("@Qty1", sscrabwt);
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

                            string Store_qry = "INSERT INTO STORE_TRANSACTION (GR_NO,STORE_NAME, PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP) VALUES (@GRNumber,@Store, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp)";
                            using (SqlConnection _con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd1 = new SqlCommand(Store_qry, _con))
                                {
                                    cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                    cmd1.Parameters.AddWithValue("@Store", "VENDOR");
                                    cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                    cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                    cmd1.Parameters.AddWithValue("@Qty", item.ActualQuantity);
                                    cmd1.Parameters.AddWithValue("@status", "OPEN");
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    _con.Open();
                                    cmd1.ExecuteNonQuery();
                                    _con.Close();
                                }
                            }

                            //string updqry2 = "UPDATE DC_DETAILS SET QTY = @Qty WHERE INPART_NO = @PartNo AND DC_NO = @DCNumber";
                            //using (SqlConnection _con2 = new SqlConnection(connectionString))
                            //{
                            //    using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
                            //    {
                            //        _cmd2.Parameters.AddWithValue("@PartNo", item.PartNumber);
                            //        _cmd2.Parameters.AddWithValue("@Qty", balqty);
                            //        _cmd2.Parameters.AddWithValue("@DCNumber", item.DCNumber);
                            //        _con2.Open();
                            //        _cmd2.ExecuteNonQuery();
                            //        _con2.Close();
                            //    }
                            //}

                        }

                        if (quality.Checked)
                        {
                            foreach (var item in secondGridData)
                            {
                                string query3 = "INSERT INTO QUALITY_TRANSACTION (QC_NO, GE_NO, GR_NO, PO_NO, PART_NO, PART_NAME, ACTUAL_QTY, REJECTED_QTY, REMARKS, USERSTAMP, TIMESTAMP) VALUES (@QCNumber, @GENumber, @GRNumber, @PONumber, @PartNumber, @PartName, @ActualQty, @RejectedQty, @Remarks, @Userstamp, @Timestamp)";

                                using (SqlCommand cmd3 = new SqlCommand(query3, conn, transaction))
                                {
                                    cmd3.Parameters.AddWithValue("@QCNumber", nextQCNumber);
                                    cmd3.Parameters.AddWithValue("@GENumber", nextGENumber);
                                    cmd3.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                    cmd3.Parameters.AddWithValue("@PONumber", item.PONumber);
                                    cmd3.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                    cmd3.Parameters.AddWithValue("@PartName", item.PartName);
                                    cmd3.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                    cmd3.Parameters.AddWithValue("@RejectedQty", item.RejectedQuantity);
                                    cmd3.Parameters.AddWithValue("@Remarks", item.Remarks);
                                    cmd3.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd3.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    cmd3.ExecuteNonQuery();
                                }
                            }

                        }
                        transaction.Commit();



                        // Group data by PartNumber and sum the quantities
                        var groupedData = firstGridData
                            .GroupBy(x => x.PartNumber)
                            .Select(g => new
                            {
                                PartNumber = g.Key,
                                PONumber = g.First().PONumber, // Assuming PONumber is same for the group
                                POBalQuantity = g.First().POBalQuantity, // Assuming same PO balance
                                //TotalInvoiceQty = g.Sum(x => Convert.ToDecimal(x.InvoiceQuantity)),
                                TotalCoilQty = g.Sum(x => Convert.ToDecimal(x.ActualQuantity))
                            }).ToList();

                        //Dictionary<string, string> materialTypeDict = new Dictionary<string, string>();

                        //// Fetch MATERIAL_TYPE for all PartNumbers in one query
                        //using (SqlConnection con = new SqlConnection(connectionString))
                        //{
                        //    string query = "SELECT PART_ID, MATERIAL_TYPE FROM PART_MASTER WHERE PART_ID IN (" +
                        //                   string.Join(",", groupedData.Select(g => $"'{g.PartNumber}'")) + ")";
                        //    using (SqlCommand cmd = new SqlCommand(query, con))
                        //    {
                        //        con.Open();
                        //        using (SqlDataReader rdr = cmd.ExecuteReader())
                        //        {
                        //            while (rdr.Read())
                        //            {
                        //                materialTypeDict[rdr["PART_ID"].ToString()] = rdr["MATERIAL_TYPE"].ToString();
                        //            }
                        //        }
                        //    }
                        //}

                        foreach (var item in groupedData)
                        {
                          
                            decimal balcoil = Convert.ToDecimal(item.POBalQuantity) - item.TotalCoilQty;

                            string updqry = "UPDATE DC_DETAILS SET BAL_QTY = @Qty WHERE INPART_NO = @PartNo AND PONO = @PONumber and DC_NO = @DCNumber";

                            using (SqlConnection _con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                {
                                    _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                    _cmd.Parameters.AddWithValue("@Qty",balcoil);
                                    _cmd.Parameters.AddWithValue("@PONumber", item.PONumber);
                                         _cmd.Parameters.AddWithValue("@DCNumber", dcnumber);
                                    _con.Open();
                                    _cmd.ExecuteNonQuery();
                                }
                            }
                        }






                        string GRD_qry = "SELECT sum(SGST_RATE) as SGST_RATE, sum(CGST_RATE) as CGST_RATE, sum(IGST_RATE) as IGST_RATE, sum(TOTAL_AMT) as TOTAL_AMT FROM GOODS_RECEIPT_DETAILS WHERE  GE_NO = @GENumber";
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
                                    totalSGST = Convert.ToDecimal(rdr["SGST_RATE"]);
                                    totalCGST = Convert.ToDecimal(rdr["CGST_RATE"]);
                                    totalIGST = Convert.ToDecimal(rdr["IGST_RATE"]);
                                    totalAMT = Convert.ToDecimal(rdr["TOTAL_AMT"]);
                                }

                                taxamt = totalSGST + totalCGST + totalIGST;
                                netamt = taxamt + totalAMT;

                                rdr.Close();


                                string cmpid = "", cmpname = "";
                                string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                                {
                                    cmd4.Parameters.AddWithValue("@PONo", ponumber);
                                    //con.Open();
                                    SqlDataReader rdr4 = cmd4.ExecuteReader();

                                    while (rdr4.Read())
                                    {
                                        cmpid = Convert.ToString(rdr4["PO_COMPANYID"]);
                                        cmpname = Convert.ToString(rdr4["PO_COMPANYNAME"]);
                                    }
                                    rdr4.Close();
                                }


                                string query2 = "INSERT INTO GOODS_RECEIPT (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,INV_DC_NO,INV_DC_DATE,COMPANY_ID,COMPANY_NAME,VEHICLE_NO,DEPARTMENT,DIVISION,CGST_AMT,SGST_AMT,IGST_AMT,TOTAL_AMT,TAX_AMT,NET_AMT,USERSTAMP,TIMESTAMP,TYPE) VALUES (@GENumber,@Timestamp,@GRNumber,@Timestamp,@PONumber,@InvDCNo,@InvDate,@CmpId,@CmpName,@VehicleNumber,@Department,@Division,@CGST,@SGST,@IGST,@TotalAmt,@TAX_AMT,@NET_AMT,@Userstamp,@Timestamp,@type)";

                                string dc = txtdcno.Text;
                                string vec = txtVehicleno.Text;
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
                                    cmd2.Parameters.AddWithValue("@VehicleNumber", vec.ToUpper());
                                    cmd2.Parameters.AddWithValue("@Department", lbldep.Text);
                                    cmd2.Parameters.AddWithValue("@Division", lbldiv.Text);
                                    cmd2.Parameters.AddWithValue("@CGST", totalCGST);
                                    cmd2.Parameters.AddWithValue("@SGST", totalSGST);
                                    cmd2.Parameters.AddWithValue("@IGST", totalIGST); 
                                    cmd2.Parameters.AddWithValue("@TotalAmt", totalAMT);
                                    cmd2.Parameters.AddWithValue("@TAX_AMT", taxamt);
                                    cmd2.Parameters.AddWithValue("@NET_AMT", netamt);
                                    cmd2.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd2.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    cmd2.Parameters.AddWithValue("@type", "VENDOR");
                                    // Add other parameters here
                                    cmd2.ExecuteNonQuery();
                                }
                            }
                        }
                      

                        ClearGrids();

                     
                        // Clear the text fields
                        txtPonumber.Text = "";
                        txtVehicleno.Text = "";
                        txtdcno.Text = "";
                        txtinvdcdate.Text = "";
                        compname.Text = "";

                        // Clear the checkbox and dropdown
                        quality.Checked = false;  // Uncheck the checkbox
                        ddlStore.SelectedIndex = 0;  // Reset dropdown to "Select Store"

                        // Clear/Add button: Disable the Add button after saving
                        Add.Visible = false; // Disable the button

                        DetailGrid();

                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;


                        // Print

                        string grno = nextGRNumber;

                        Template(grno.ToString().Trim());

                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);

                    }

                    catch (Exception ex)
                    {
                        Utilities.LogErrors(ex);
                        transaction.Rollback();
                    }
                }
            }

        }
        public void refresh()
        {
            Response.Redirect("VENDOR_GOODS_RECEIPT.aspx");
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

            gvDetails.DataSource = null;  // Clear the grid data source
            gvDetails.DataBind();         // Rebind the gridview to reflect the empty state
        }

        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string grno = Convert.ToString(e.CommandArgument);

            Template(grno.ToString().Trim());

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }

        public void Template(string grno)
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
                InvoiceTable.Columns.Add(new DataColumn("TIN_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CST_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TNGST_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("bar_code_image1", typeof(System.Byte[])));

                this.DsReport.Tables.Add(InvoiceTable);

                DataRow dr = this.DsReport.Tables["MUL_INV_HMI"].NewRow();

                string b_code = "";

                string qry = "Select [COMPANY_NAME],[INV_DC_NO], [INV_DC_DATE]  From [GOODS_RECEIPT]  Where [GR_NO]='" + grno + "' ";
                SqlDataReader rdr = Utilities.executeQuery(qry);
                if (rdr.Read())
                {
                    dr["INV_NO_3"] = rdr["COMPANY_NAME"].ToString();
                    dr["ECC_NO"] = rdr["INV_DC_NO"].ToString();
                    dr["RANGE_OFF"] = Convert.ToDateTime(rdr["INV_DC_DATE"]).ToString("dd-MM-yyyy");
                }

                string qry1 = "Select [GR_NO], [GR_DATE], [PART_NO], [PART_NAME], [ACTUAL_QTY], [MC_NO], [MILL_CODE], [BATCH_NO], [DC_NO],[TIMESTAMP] From [GOODS_RECEIPT_DETAILS] Where [GR_NO] ='" + grno + "' ";
                SqlDataReader rdr1 = Utilities.executeQuery(qry1);
                if (rdr1.Read())
                {
                    dr["INV_NO_1"] = rdr1["GR_NO"].ToString();

                    b_code = rdr1["GR_NO"].ToString();

                    dr["INV_NO_2"] = rdr1["GR_DATE"].ToString();
                    dr["INV_NO_4"] = rdr1["PART_NO"].ToString();
                    dr["INVOICE_DATE"] = rdr1["PART_NAME"].ToString();

                    dr["COMP_NAME"] = rdr1["ACTUAL_QTY"].ToString();
                    dr["COMP_ID"] = rdr1["MC_NO"].ToString();
                    dr["COMP_ADDR"] = rdr1["MILL_CODE"].ToString();
                    dr["PO_NO"] = rdr1["BATCH_NO"].ToString();

                    dr["DIVISION_OFF"] = rdr1["DC_NO"].ToString();
                    //dr["TIN_NO"] = rdr["DC_NO"].ToString();    // Dc Date

                    dr["AMORTISATIONCOST10"] = Convert.ToDateTime(rdr1["TIMESTAMP"]).ToString("dd-MM-yyyy");

                    //dr["CST_NO"] = rdr["DC_NO"].ToString();    // Store Incharge
                    //dr["AMORTISATIONCOST10"] = rdr["DC_NO"].ToString();  // Quality Incharge

                }
                rdr1.Close();

                bool _bBarcode_IRP = true;
                if (_bBarcode_IRP)
                {
                    OnBarcode.Barcode.QRCode qrcode_IRP = new OnBarcode.Barcode.QRCode();
                    qrcode_IRP.Data = b_code; // Barcode data to encode
                    qrcode_IRP.ProcessTilde = false;
                    qrcode_IRP.FNC1 = FNC1.FNC1_NONE; // GS1 compatible QR-Code
                    qrcode_IRP.ECL = QRCodeECL.L; // Error Correction Level.
                    qrcode_IRP.DataMode = QRCodeDataMode.Auto; // QR-Code data mode
                    qrcode_IRP.Version = QRCodeVersion.V1; // QR-Code format mode

                    /*
                     * Barcode Image Related Settings
                     */
                    // Unit of measure for all size-related settings in the library.
                    qrcode_IRP.UOM = UnitOfMeasure.PIXEL;

                    // Bar module size (X), default is 3 pixels.
                    qrcode_IRP.X = 3;

                    // Barcode image left, right, top, bottom margins. Defaults are 0.
                    qrcode_IRP.LeftMargin = 0;
                    qrcode_IRP.RightMargin = 0;
                    qrcode_IRP.TopMargin = 0;
                    qrcode_IRP.BottomMargin = 0;

                    // Image resolution in dpi, default is 72 dpi.
                    qrcode_IRP.Resolution = 72;

                    // Created barcode orientation.
                    // 4 options are: facing left, facing right, facing bottom, and facing top
                    qrcode_IRP.Rotate = Rotate.Rotate0;

                    // Generate QR-Code and encode barcode to a byte array directly
                    using (MemoryStream ms = new MemoryStream())
                    {
                        qrcode_IRP.ImageFormat = System.Drawing.Imaging.ImageFormat.Bmp;
                        qrcode_IRP.drawBarcode(ms);

                        // Convert the MemoryStream to a byte array
                        byte[] barcodeInBytes = ms.ToArray();
                        dr["bar_code_image1"] = barcodeInBytes;
                        // Now you can use the 'barcodeInBytes' array as needed, e.g., store it in a database.

                        // If you need to display the barcode image in a UI, you can convert it to a Bitmap
                        // Bitmap barcodeBitmap = new Bitmap(ms);
                    }
                }

                this.DsReport.Tables["MUL_INV_HMI"].Rows.Add(dr);
                viewer.ReportPath = "GR.rdlc";

                ReportDataSource datasource = new ReportDataSource("MUL_INV_HMI", this.DsReport.Tables[0]);
                viewer.DataSources.Clear();
                viewer.DataSources.Add(datasource);
                //Byte[] bytes = viewer.Render("PDF");

                string path = Server.MapPath("~/Account/GR.rdlc");
                ReportViewer1.ProcessingMode = ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = path;
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource);


            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        protected void gedetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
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
                    qualitySection.Visible = false;
                    StoreSection.Visible = false;
                }
                else
                {
                    qualitySection.Visible = true;
                    StoreSection.Visible = true;
                }
            }
        }
    }
}



