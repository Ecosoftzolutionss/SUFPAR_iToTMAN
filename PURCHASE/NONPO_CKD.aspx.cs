using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using static IERP.BOM;
using Newtonsoft.Json;
using System.Text;
using System.IO;
using System.Windows.Controls;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using TextBox = System.Web.UI.WebControls.TextBox;

namespace IERP.PURCHASE
{
    public partial class NONPO_CKD : System.Web.UI.Page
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
                taxtype();
                part();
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
                //BindGrid1(dt1); // Bind to GridView
                //cbqtychk.Visible = false;
                //Add.Visible = false;
                //clear.Visible = false;
                ddlStore.Visible = false;
                Save.Visible = false;
                //StoreSection.Visible = false;
                //qualitySection.Visible = false;
            }
            DetailGrid();
            lbalert.Visible = false;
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
            string TYPE = "NONPOCKD";
          
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT top 20 * FROM GOODS_RECEIPT WHERE TYPE = '" + TYPE + "'   ORDER BY ID DESC; ", con);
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
        public void company()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(COMP_ID + ' | ' + COMP_NAME) as COMP_ID   from CUSTOMER_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlcomid.DataSource = dt2;
            ddlcomid.DataBind();
            con.Close();
        }

        public void part()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(PART_ID + ' | ' + PART_NAME) as PART_ID   from PART_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlpart.DataSource = dt2;
            ddlpart.DataBind();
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

        //private void BindGrid1(DataTable dt1)
        //{
        //    // Bind the updated DataTable to the GridView
        //    Qtycheck.DataSource = dt1;
        //    Qtycheck.DataBind();
        //}

        private void BindGrid(DataTable dt)
        {
            adddetails.DataSource = dt;
            adddetails.DataBind();
        }

        protected void Add_Click(object sender, EventArgs e)
        {

            try
            {

                // Input Validation (unchanged)
                if (string.IsNullOrWhiteSpace(txtVehicleno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter Vehicle No";
                    txtVehicleno.Focus();
                    return;
                }
                else if (string.IsNullOrWhiteSpace(txtdcno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter DC/Invoice No";
                    txtdcno.Focus();
                    return;
                }
                else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter DC/Invoice Date";
                    txtinvdcdate.Focus();
                    return;
                }

                String[] str1 = ddlpart.SelectedItem.ToString().Split('|');
                string partid = str1[0].Trim(); //part id
                string partname = str1[1].Trim(); //name    

                decimal price = Convert.ToDecimal(txtprice.Text) * Convert.ToDecimal(txtactqty.Text);


                Dictionary<(string partId, string poNo), decimal> dtCumulativeQty = new Dictionary<(string, string), decimal>();

                // Populating the dictionary

                // Database connection (unchanged)
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Fetch material type (unchanged)


                    // Calculate cumulative PO and balance quantities (unchanged)
                    Dictionary<string, decimal> poCumulativeQty = new Dictionary<string, decimal>();
                    Dictionary<string, decimal> poCumulativeQty1 = new Dictionary<string, decimal>();


                    string basic = "", Freightper = "", Landingper = "", Insuranceper = "", BCDper = "", SWSper = "", IGSTpe = "", Clearanceper = "";

                    basic = txtbasicinr.Text; Freightper = txtfrecharges.Text; Landingper = txtlandcharges.Text; Insuranceper = txtinsurance.Text; BCDper = txtbcd.Text; SWSper = txtsws.Text; IGSTpe = txtigst.Text; Clearanceper = txtclearance.Text;


                    decimal TOTA = 0; decimal FreightamtB = 0; decimal cusdutuyI = 0; decimal LandingamtC = 0; decimal InsuranceamtD = 0; decimal AssvalueE = 0; decimal BCDamtF = 0; decimal SWSamtG = 0; decimal IGSTamtH = 0; decimal ClearanceamtJ = 0; decimal TOTCOST = 0; decimal LANDINGCH = 0;
                    TOTA = Math.Round(Convert.ToDecimal(txtprice.Text) * Convert.ToDecimal(txtactqty.Text) * Convert.ToDecimal(basic), 3);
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

                    DataTable dt = GridData;
                    DataRow dr = dt.NewRow();
                    dr["PO_PART_NO"] = partid;
                    dr["PO_PART_NAME"] = partname;
                    dr["INV_DC_QTY"] = txtdcqty.Text;
                    dr["ACTUAL_QTY"] = txtactqty.Text;
                    dr["RATE"] = txtprice.Text;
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




                    // Add data to dt1 (unchanged)

                    DataTable dt1 = GridData1;

                    DataRow dr1 = dt1.NewRow();
                    dr1["PO_PART_NO"] = partid;
                    dr1["PO_PART_NAME"] = partname;
                    dr1["ACTUAL_QTY"] = txtactqty.Text;
                    dr1["REJECTED_QTY"] = 0;
                    dr1["REMARKS"] = "";
                    dt1.Rows.Add(dr1);

                UpdateUI:
                    // Save DataTables to ViewState and rebind GridViews (unchanged)
                    ViewState["GridData"] = dt;
                    ViewState["GridData1"] = dt1;
                    BindGrid(dt);
                    //BindGrid1(dt1);


                    // Update UI visibility (unchanged)
                    if (dt.Rows.Count == 0)
                    {
                        ddlStore.Visible = false;
                        //qualitySection.Visible = false;
                        StoreSection.Visible = false;
                        Save.Visible = false;
                        //cbqtychk.Visible = false;
                    }
                    else
                    {
                        //cbqtychk.Visible = true;
                        ddlStore.Visible = true;
                        //qualitySection.Visible = true;
                        StoreSection.Visible = true;
                        Save.Visible = true;
                        ddlpart.Visible = true;
                        //ddlcomid.Enabled = false;
                    }
                    Add.Visible = true;
                    //clear.Visible = true;
                }
            }

            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                //Handle the exception(e.g., logging)
                throw ex;
            }




        }
        private DataTable GridData
        {
            get
            {
                if (ViewState["GridData"] == null)
                    ViewState["GridData"] = CreateDataTable();
                return (DataTable)ViewState["GridData"];
            }
            set
            {
                ViewState["GridData"] = value;
            }
        }
        private DataTable GridData1
        {
            get
            {
                if (ViewState["GridData1"] == null)
                    ViewState["GridData1"] = CreateDataTable1();
                return (DataTable)ViewState["GridData1"];
            }
            set
            {
                ViewState["GridData1"] = value;
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {

        }

        protected void Save_Click(object sender, EventArgs e)
        {

            
                //Validationtextox();
                if (string.IsNullOrWhiteSpace(txtVehicleno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter Vehicle No  ";
                    txtVehicleno.Focus();
                    Save.Visible = true;
                    return;
                }

                else if (string.IsNullOrWhiteSpace(txtdcno.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter DC/Invoice No ";
                    txtdcno.Focus();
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


                string[] str = ddlcomid.SelectedItem.ToString().Split('|');
                string compNo = str[0].Trim();
                string compName = str[1].Trim();

                var firstGridData = GetFirstGridData();
               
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
                    

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (var item in firstGridData)
                            {
                                partnumber = item.PartNumber;
                                //decimal poqty = Convert.ToDecimal(item.POBalQuantity);
                                //decimal acqty = Convert.ToDecimal(item.InvoiceQuantity);
                                //decimal coilqty = Convert.ToDecimal(item.ActualQuantity);
                                //decimal balsheet = poqty - acqty;
                                //decimal balcoil = poqty - coilqty;



                                string query1 = "INSERT INTO GOODS_RECEIPT_DETAILS (GE_NO,GE_DATE,GR_NO,GR_DATE,PART_NO,PART_NAME,INV_DCQTY,ACTUAL_QTY,RATE,TOTAL_AMT,USERSTAMP,TIMESTAMP,COMP_NAME,BASICVALUE_INR,FREIGHT_CHARGES,LANDING_CHARGES,INSURANCE,BCD,SWS,IGST_CKD,CLEARANCE,FREIGHT_CHARGESAMT,LANDING_CHARGESAMT,INSURANCEAMT,BCDAMT,SWSAMT,IGST_CKDAMT,CLEARANCEAMT,TOTALCOST,BATCH_NO) VALUES" +
                                    " (@GENumber, @Timestamp, @GRNumber, @Timestamp,  @PartNumber, @PartName, @InvoiceQty, @ActualQty, @Rate, @TotalAmt, @Userstamp, @Timestamp,@compname,@BASICVALUE_INR,@FREIGHT_CHARGES,@LANDING_CHARGES,@INSURANCE,@BCD,@SWS,@IGST_CKD,@CLEARANCE,@FREIGHT_CHARGESAMT,@LANDING_CHARGESAMT,@INSURANCEAMT,@BCDAMT,@SWSAMT,@IGST_CKDAMT,@CLEARANCEAMT,@TOTALCOST,@BatchNo)";

                                using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                                {
                                    cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                                    cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                   
                                    cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                    cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                    cmd1.Parameters.AddWithValue("@InvoiceQty", item.InvoiceQuantity);
                                    cmd1.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                    cmd1.Parameters.AddWithValue("@Rate", item.Rate);

                                    cmd1.Parameters.AddWithValue("@TotalAmt", item.TotalAmount);
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    cmd1.Parameters.AddWithValue("@compname", compName);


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
                            }

                          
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

                                    netamt = totalAMT;

                                    rdr.Close();


                               

                                string query2 = "INSERT INTO GOODS_RECEIPT (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,INV_DC_NO,INV_DC_DATE,COMPANY_ID,COMPANY_NAME,VEHICLE_NO,DEPARTMENT,DIVISION,NET_AMT,USERSTAMP,TIMESTAMP,TYPE) VALUES (@GENumber,@Timestamp,@GRNumber,@Timestamp,@PONumber,@InvDCNo,@InvDate,@CmpId,@CmpName,@VehicleNumber,@Department,@Division,@NET_AMT,@Userstamp,@Timestamp,@type)";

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
                                        cmd2.Parameters.AddWithValue("@CmpId", compNo);
                                        cmd2.Parameters.AddWithValue("@CmpName", compName);
                                        cmd2.Parameters.AddWithValue("@VehicleNumber", vec);
                                        cmd2.Parameters.AddWithValue("@Department", lbldep.Text);
                                        cmd2.Parameters.AddWithValue("@Division", lbldiv.Text);
                                        //cmd2.Parameters.AddWithValue("@TotalAmt", totalAMT);                                   
                                        cmd2.Parameters.AddWithValue("@NET_AMT", netamt);
                                        cmd2.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                        cmd2.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                        cmd2.Parameters.AddWithValue("@type", "NONPOCKD");

                                        cmd2.ExecuteNonQuery();
                                    }
                                }
                            }

                         
                            if (ddlpart.Items.Count > 0)
                                ddlpart.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")

                            if (ddlcomid.Items.Count > 0)
                                ddlcomid.SelectedIndex = 0;

                            txtVehicleno.Text = "";
                            txtdcno.Text = "";
                            txtinvdcdate.Text = "";
                            //cbqtychk.Checked = false;  // Uncheck the checkbox
                            ddlStore.SelectedIndex = 0;  // Reset dropdown to "Select Store"        
                            Add.Visible = false; // Disable the button
                            //cbqtychk.Visible = false;
                            ddlStore.Visible = false;                          
                            //qualitySection.Visible = false;
                            DetailGrid();
                            lbalert.Visible = true;
                            lbalert.Text = Alerts.Saved;
                            string grno = nextGRNumber;
                        ViewState["GridData"] = CreateDataTable();
                        adddetails.DataSource = null;
                        adddetails.DataBind();
                    }
                        catch (Exception ex)
                        {
                            Utilities.LogErrors(ex);
                            //Handle the exception(e.g., logging)
                            throw ex;
                        }
                    }
                
            }
        }

        protected void REPRINT_Command(object sender, CommandEventArgs e)
        {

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

            }
        }

        public class FirstGridData
        {            
            public string PartNumber { get; set; }
            public string PartName { get; set; }
            public string InvoiceQuantity { get; set; }
            public string ActualQuantity { get; set; }
           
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
                    PartNumber = ((TextBox)row.FindControl("txtpartno")).Text,
                    PartName = ((TextBox)row.FindControl("txtpartname")).Text,
                    InvoiceQuantity = ((TextBox)row.FindControl("txtindcqty")).Text,
                    ActualQuantity = ((TextBox)row.FindControl("txtactualqty")).Text,
                    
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

        protected void ddlpart_SelectedIndexChanged(object sender, EventArgs e)
        {
            String[] str1 = ddlpart.SelectedItem.ToString().Split('|');
            string partid = str1[0].Trim(); //part id
            string partname = str1[1].Trim(); //name     

            string query = "SELECT DISTINCT PRICE,UOM,CHAPTER_HEADING,type FROM PART_MASTER part join PRICE_MASTER price on part.PART_NO = price.PART_NO WHERE part.PART_NO= @PartNo AND part.type!='PART' AND EXPIRY_TO >= convert(varchar, getdate(), 23)";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partid);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        //string ty = reader["type"].ToString();
                        txtprice.Text = reader["PRICE"].ToString();
                        //txtuom.Text = reader["UOM"].ToString();
                        //txthsncode.Text = reader["CHAPTER_HEADING"].ToString();

                    }
                }
            }
        }
    }

}