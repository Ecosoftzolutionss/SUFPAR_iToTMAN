using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Diagnostics;
using System.Web.UI.WebControls.WebParts;
using HSMI_E2MS;
using Microsoft.Reporting.WebForms;
using OnBarcode.Barcode;
using System.IO;
using static IERP.BOM;
using System.Transactions;

namespace IERP.PURCHASE
{
    public partial class SCRAP_GRN : System.Web.UI.Page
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

                company(); //dropdown company id/name
                part();  //dropdown part id/name
                taxtype();//dropdown tax id/name

                gvDetails.DataSource = GridData;
                gvDetails.DataBind();

                store();
            }
            DetailGrid();
            lbalert.Visible = false;

        }
        private void DetailGrid()
        {
            
            con.Open();
            SqlCommand cmd = new SqlCommand(" SELECT top 20 * FROM SCARP_GRN  ORDER BY ID DESC; ", con);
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

        protected void Add_Click(object sender, EventArgs e)
        {
            Validationtextox();
            String[] str1 = ddlcomid.SelectedItem.ToString().Split('|');
            string cmpid = str1[0].Trim(); //company id
            string cmpname = str1[1].Trim(); //name     
            string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @batchno ";

            using (SqlCommand cmd4 = new SqlCommand(query5, con))
            {
                cmd4.Parameters.AddWithValue("@compname", cmpname);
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


            if (lbalert.Visible)
            {
                return;
            }
            string hsncode = "";
            string uom = "";
            string price = "";
            //string name = "";
            string sgst = "";
            string cgst = "";
            string igst = "";
            string partid = ddlpart.SelectedValue;
            String[] str = ddlpart.SelectedItem.ToString().Split('|');
            string partid1 = str[0].Trim(); //part id
            string partname1 = str[1].Trim(); //name      
            if (partid != "0")
            {
                string query = " SELECT p.[CHAPTER_HEADING],p.[UOM], p.[PART_NAME],r.[PRICE] FROM [PART_MASTER] as p INNER JOIN [PRICE_MASTER] as r ON p.[PART_NO] = r.[PART_NO]  WHERE p.[PART_ID] ='" + partid1 + "' ";

                SqlDataReader rdr = Utilities.executeQuery(query);
                if (rdr.Read())
                {
                    hsncode = rdr["CHAPTER_HEADING"].ToString();
                    uom = rdr["UOM"].ToString();
                    price = rdr["PRICE"].ToString();
                    //name = rdr["PRICE"].ToString();

                }
            }
            string taxtype = ddltax.SelectedItem.Text;
            if (taxtype != "0")
            {
                string query = " SELECT [sgst],[cgst],[igst] FROM [TAX_MASTER] WHERE [TAX_TYPE] ='" + taxtype + "' ";
                SqlDataReader rdr = Utilities.executeQuery(query);
                if (rdr.Read())
                {
                    // Fetch tax values
                    sgst = rdr["sgst"].ToString();
                    cgst = rdr["cgst"].ToString();
                    igst = rdr["igst"].ToString();

                }
            }


            DataTable dt = GridData;

            // Create a new row
            DataRow row = dt.NewRow();
            row["SNo"] = dt.Rows.Count + 1;
            row["PartNo"] = partid1;
            row["PartName"] = partname1; // Fetch or set the Part Name if available
            row["UOM"] = uom;      // Fetch UOM based on selected part
            row["HSNCODE"] = hsncode;  // Fetch HSNCODE based on selected part
            row["Rate"] = price;     // Fetch Rate based on selected part
            row["InvoiceQty"] = txtdcqty.Text;
            row["ActualQty"] = txtactqty.Text;
            row["SGST"] = sgst;     // Fetch SGST if applicable
            row["CGST"] = cgst;     // Fetch CGST if applicable
            row["IGST"] = igst;     // Fetch IGST if applicable




            // Add the row to the DataTable
            dt.Rows.Add(row);

            // Save DataTable to ViewState
            GridData = dt;



            DataTable dt1 = GridData1;

            DataRow dr1 = dt1.NewRow();
            dr1["SNo"] = dt1.Rows.Count + 1;
            //dr1["INVDCNO"] = txtdcno.Text;         // DC/Invoice No (default blank for new row)
            dr1["PO_PART_NO"] = partid1;           // Part No (default blank for new row)
            dr1["PO_PART_NAME"] = partname1;         // Part Name (default blank for new row)
            dr1["ActualQty"] = txtactqty.Text;             // Actual Quantity (default 0)
            dr1["REJECTED_QTY"] = 0;         // Rejected Quantity (default 0)
            dr1["REMARKS"] = "";              // Remarks (default blank for new row)

            dt1.Rows.Add(dr1);

            GridData1 = dt1;

            Qtycheck.DataSource = dt1;
            Qtycheck.DataBind();

            // Rebind the GridView
            gvDetails.DataSource = dt;
            gvDetails.DataBind();

            // Optionally clear inputs
            ddlpart.SelectedIndex = 0;
            txtdcqty.Text = string.Empty;
            txtactqty.Text = string.Empty;
        }
        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SNo");
            dt.Columns.Add("PartNo");
            dt.Columns.Add("PartName");
            dt.Columns.Add("UOM");
            dt.Columns.Add("HSNCODE");
            dt.Columns.Add("Rate");
            dt.Columns.Add("InvoiceQty");
            dt.Columns.Add("ActualQty");
            dt.Columns.Add("SGST");
            dt.Columns.Add("CGST");
            dt.Columns.Add("IGST");
            return dt;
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
        private DataTable CreateDataTable1()
        {
            // Create a new DataTable
            DataTable dt1 = new DataTable();

            // Define the columns in the DataTable to match your GridView
            dt1.Columns.Add("SNo", typeof(int));               // Serial Number
            dt1.Columns.Add("PO_NO", typeof(string));          // PO Number
            dt1.Columns.Add("PR_NO", typeof(string));          // PR Number
            //dt1.Columns.Add("INVDCNO", typeof(string));
            dt1.Columns.Add("PO_PART_NO", typeof(string));     // Part No
            dt1.Columns.Add("PO_PART_NAME", typeof(string));   // Part Name
            dt1.Columns.Add("ActualQty", typeof(decimal));     // Actual Quantity
            dt1.Columns.Add("REJECTED_QTY", typeof(decimal));  // Rejected Quantity
            dt1.Columns.Add("REMARKS", typeof(string));        // Remarks

            return dt1;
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
            else if (ddlpart.SelectedItem.Text.Trim() == "Select Part No/Name")
            {
                lbalert.Visible = true;
                lbalert.Text = "Select Part No/Name";
                ddlpart.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtdcno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter INV/DC No ";
                txtdcno.Focus();
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtVehicleno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vehicle Number ";
                txtVehicleno.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtinvdcdate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice Date ";
                txtinvdcdate.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtdcqty.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Invoice/DC Qty  ";
                txtdcqty.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtactqty.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Actual Qty ";
                txtactqty.Focus();
                return;
            }
        }
        public void store()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("SELECT STORE_NAME FROM STORE", con);
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlStore.DataSource = dt2;
            ddlStore.DataTextField = "STORE_NAME";
            ddlStore.DataValueField = "STORE_NAME";
            ddlStore.DataBind();
            con.Close();
        }

        public class FirstGridData
        {
            public string PartNumber { get; set; }
            public string PartName { get; set; }
            public string UOM { get; set; }
            public string ActualQuantity { get; set; }
            public string InvDCQuantity { get; set; }
            public string HSN { get; set; }
            public string Rate { get; set; }
            public string SGST { get; set; }
            public string CGST { get; set; }
            public string IGST { get; set; }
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
            foreach (GridViewRow row in gvDetails.Rows)
            {
                var data = new FirstGridData
                {
                    PartNumber = ((TextBox)row.FindControl("txtpartno")).Text,
                    PartName = ((TextBox)row.FindControl("txtpartname")).Text,
                    UOM = ((TextBox)row.FindControl("txtuom")).Text,
                    HSN = ((TextBox)row.FindControl("txthsn")).Text,
                    Rate = ((TextBox)row.FindControl("txtrate")).Text,
                    InvDCQuantity = ((TextBox)row.FindControl("txtindcqty")).Text,
                    ActualQuantity = ((TextBox)row.FindControl("txtactualqty")).Text,
                    SGST = ((TextBox)row.FindControl("txtsgst")).Text,
                    CGST = ((TextBox)row.FindControl("txtcgst")).Text,
                    IGST = ((TextBox)row.FindControl("txtigst")).Text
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
                if (row.RowType == DataControlRowType.DataRow)
                {
                    var rejectedQtyTextBox = row.FindControl("txtrejqty") as TextBox;
                    var remarksTextBox = row.FindControl("txtremarks") as TextBox;

                    var data = new SecondGridData
                    {
                        PartNumber = ((TextBox)row.FindControl("txtpart_no")).Text,
                        PartName = ((TextBox)row.FindControl("txtpart_name")).Text,
                        ActualQuantity = ((TextBox)row.FindControl("txtact_qty")).Text,
                        RejectedQuantity = rejectedQtyTextBox?.Text,
                        Remarks = remarksTextBox?.Text
                    };
                    secondGridDataList.Add(data);
                }
            }
            return secondGridDataList;
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            try
            {


                string nextGENumber = "";
                string nextGRNumber = "";
                var firstGridData = GetFirstGridData();
                var secondGridData = GetSecondGridData();
                string sgstamt = "";
                string cgstamt = "";
                string igstamt = "";
                string store = ddlStore.SelectedValue;

                string ponumber = "";
                string partnumber = ""; decimal price = 0; decimal totalamt = 0;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    nextGENumber = GenerateNextGENumber(conn);
                    nextGRNumber = GenerateNextGRNumber(conn);

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (var item in firstGridData)
                            {
                                partnumber = item.PartNumber;

                                decimal actqty = Convert.ToDecimal(item.ActualQuantity);
                                decimal rate = Convert.ToDecimal(item.Rate);
                                totalamt = (actqty * rate);

                                decimal sgst = Convert.ToDecimal(item.SGST);
                                decimal cgst = Convert.ToDecimal(item.CGST);
                                decimal igst = Convert.ToDecimal(item.IGST);
                                //price = Convert.ToDecimal(item.TotalAmount);

                                sgstamt = (totalamt * sgst / 100).ToString("0.00");
                                cgstamt = (totalamt * cgst / 100).ToString("0.00");
                                igstamt = (totalamt * igst / 100).ToString("0.00");


                                string query1 = "INSERT INTO SCARP_GRNDETAILS (SGR_NO,SGR_DATE,PART_NO,PART_NAME,INV_DCQTY,ACTUAL_QTY,RATE,SGST_PER,CGST_PER,IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE,TOTAL_AMT,USERSTAMP,TIMESTAMP) VALUES ( @GRNumber, @Timestamp, @PartNumber, @PartName, @InvoiceQty, @ActualQty, @Rate, @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp)";

                                using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                                {
                                   
                                    cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                    cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                    cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                    cmd1.Parameters.AddWithValue("@InvoiceQty", item.InvDCQuantity);
                                    cmd1.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                    cmd1.Parameters.AddWithValue("@Rate", item.Rate);
                                    cmd1.Parameters.AddWithValue("@SGST", sgst);
                                    cmd1.Parameters.AddWithValue("@CGST", cgst);
                                    cmd1.Parameters.AddWithValue("@IGST", igst);
                                    cmd1.Parameters.AddWithValue("@SGSTAmt", sgstamt);
                                    cmd1.Parameters.AddWithValue("@CGSTAmt", cgstamt);
                                    cmd1.Parameters.AddWithValue("@IGSTAmt", igstamt);
                                    cmd1.Parameters.AddWithValue("@TotalAmt", totalamt);
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    cmd1.ExecuteNonQuery();
                                }

                                decimal stockqty = 0, stockqty1 = 0, actqtys = 0, totqty = 0, totqty1 = 0;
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
                                            totqty1 = stockqty1 + actqtys;

                                            string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG=@Qty1  WHERE PART_ID = @PartNo";
                                            using (SqlConnection _con = new SqlConnection(connectionString))
                                            {
                                                using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                                {
                                                    _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                                                    _cmd.Parameters.AddWithValue("@Qty", totqty);
                                                    _cmd.Parameters.AddWithValue("@Qty1", totqty1);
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
                                                    _cmd.Parameters.AddWithValue("@Qty1", item.ActualQuantity);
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

                                string Store_qry = "INSERT INTO STORE_TRANSACTION (GR_NO,STORE_NAME, PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP,QTYKGS) VALUES (@GRNumber,@Store, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp,@Qty1)";
                                using (SqlConnection _con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand cmd1 = new SqlCommand(Store_qry, _con))
                                    {
                                        cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                        cmd1.Parameters.AddWithValue("@Store", ddlStore.SelectedValue);
                                        cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                        cmd1.Parameters.AddWithValue("@PartName", item.PartName);
                                        cmd1.Parameters.AddWithValue("@Qty", item.ActualQuantity);
                                        cmd1.Parameters.AddWithValue("@Qty1", item.ActualQuantity);
                                        cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                        cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                        _con.Open();
                                        cmd1.ExecuteNonQuery();
                                        _con.Close();
                                    }
                                }
                            }
                            transaction.Commit();


                            if (quality.Checked)
                            {
                                string nextQCNumber = GenerateNextQCNumber(conn);
                                foreach (var item in secondGridData)
                                {
                                    string query3 = "INSERT INTO QUALITY_TRANSACTION (QC_NO,GE_NO, GR_NO, PART_NO, PART_NAME, ACTUAL_QTY, REJECTED_QTY, REMARKS, USERSTAMP, TIMESTAMP) VALUES (@QCNumber, @GENumber, @GRNumber, @PartNumber, @PartName, @ActualQty, @RejectedQty, @Remarks, @Userstamp, @Timestamp)";
                                    using (SqlConnection _conn = new SqlConnection(connectionString))
                                    {
                                        using (SqlCommand cmd3 = new SqlCommand(query3, _conn))
                                        {
                                            cmd3.Parameters.AddWithValue("@QCNumber", nextQCNumber);
                                            cmd3.Parameters.AddWithValue("@GENumber", nextGENumber);
                                            cmd3.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                            cmd3.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                            cmd3.Parameters.AddWithValue("@PartName", item.PartName);
                                            cmd3.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                            cmd3.Parameters.AddWithValue("@RejectedQty", item.RejectedQuantity);
                                            cmd3.Parameters.AddWithValue("@Remarks", item.Remarks);
                                            cmd3.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                            cmd3.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                            _conn.Open();
                                            cmd3.ExecuteNonQuery();
                                            _conn.Close();
                                        }
                                    }
                                }
                            }

                            string GRD_qry = "SELECT sum(SGST_RATE) as SGST_RATE, sum(CGST_RATE) as CGST_RATE, sum(IGST_RATE) as IGST_RATE, sum(TOTAL_AMT) as TOTAL_AMT FROM SCARP_GRNDETAILS WHERE  SGR_NO = @GENumber";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                                {
                                    cmd.Parameters.AddWithValue("@PONo", ponumber);
                                    cmd.Parameters.AddWithValue("@PartNo", partnumber);
                                    cmd.Parameters.AddWithValue("@GENumber", nextGRNumber);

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
                                    String[] str = ddlcomid.SelectedItem.ToString().Split('|');
                                    cmpid = str[0].Trim(); //company id
                                    cmpname = str[1].Trim(); //name     

                                    string invdate = txtinvdcdate.Text;

                                    //string query2 = "INSERT INTO GOODS_RECEIPT (GE_NO,GE_DATE,GR_NO,GR_DATE,INV_DC_NO,VEHICLE_NO,DEPARTMENT,DIVISION,CGST_AMT,SGST_AMT,IGST_AMT,TAX_AMT,TOTAL_AMT,USERSTAMP,TIMESTAMP) VALUES (@GENumber,@Timestamp,@GRNumber,@Timestamp,@InvDCNo,@VehicleNumber,@Department,@Division,@CGST,@SGST,@IGST,@TaxAmt,@TotalAmt,@Userstamp,@Timestamp)";
                                    string query2 = "INSERT INTO SCARP_GRN (SGR_NO,SGR_DATE,INV_DC_NO,INV_DC_DATE,COMPANY_ID,COMPANY_NAME,VEHICLE_NO,DEPARTMENT,DIVISION,CGST_AMT,SGST_AMT,IGST_AMT,TOTAL_AMT,TAX_AMT,NET_AMT,USERSTAMP,TIMESTAMP,TYPE) VALUES (@GRNumber,@Timestamp,@InvDCNo,@InvDate,@CmpId,@CmpName,@VehicleNumber,@Department,@Division,@CGST,@SGST,@IGST,@TotalAmt,@TAX_AMT,@NET_AMT,@Userstamp,@Timestamp,@type)";

                                    using (SqlCommand cmd2 = new SqlCommand(query2, conn, transaction))
                                    {
                                        //cmd2.Parameters.AddWithValue("@GENumber", nextGENumber);
                                        cmd2.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                        cmd2.Parameters.AddWithValue("@InvDCNo", txtdcno.Text);
                                        cmd2.Parameters.AddWithValue("@InvDate", invdate);
                                        cmd2.Parameters.AddWithValue("@CmpId", cmpid);
                                        cmd2.Parameters.AddWithValue("@CmpName", cmpname);
                                        cmd2.Parameters.AddWithValue("@VehicleNumber", txtVehicleno.Text);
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
                                        cmd2.Parameters.AddWithValue("@type", "SCARP");
                                        // Add other parameters here
                                        cmd2.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Utilities.LogErrors(ex);
                            transaction.Rollback();
                        }
                    }
                }

                ClearGrids();
                ddlcomid.SelectedIndex = 0;
                ddltax.SelectedIndex = 0;
                txtVehicleno.Text = "";
                txtdcno.Text = "";
                txtinvdcdate.Text = "";

                // Clear the checkbox and dropdown
                quality.Checked = false;  // Uncheck the checkbox
                ddlStore.SelectedIndex = 0;  // Reset dropdown to "Select Store"

                // Clear/Add button: Disable the Add button after saving
                //Add.Visible = false; // Disable the button

                DetailGrid();

                lbalert.Visible = true;
                lbalert.Text = Alerts.Saved;

                string grno = nextGRNumber;

            //Template(grno.ToString().Trim());

            //ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }
            catch (Exception ex)
            {              
                Utilities.LogErrors(ex);              
                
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

            }

            // Clear second grid
            DataTable dt1 = ViewState["GridData1"] as DataTable;
            if (dt1 != null)
            {
                dt1.Rows.Clear(); // Clear all rows
                ViewState["GridData1"] = dt1; // Update ViewState

            }

            gvDetails.DataSource = null;  // Clear the grid data source
            gvDetails.DataBind();

            Qtycheck.DataSource = null;  // Clear the grid data source
            Qtycheck.DataBind();

            // Rebind the gridview to reflect the empty state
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
            string query = "SELECT TOP 1 SGR_NO FROM SCARP_GRNDETAILS ORDER BY SGR_NO DESC";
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
                return "5500000001"; // Default for first entry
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

        //protected void REPRINT_Command(object sender, CommandEventArgs e)
        //{
        //    string grno = Convert.ToString(e.CommandArgument);

        //    Template(grno.ToString().Trim());

        //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        //}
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
    }

}