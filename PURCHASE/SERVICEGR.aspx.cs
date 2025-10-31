using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using OnBarcode.Barcode;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.PURCHASE
{
    public partial class SERVICEGR : System.Web.UI.Page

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
            cbqtychk.Visible = false;
            //Add.Visible = false;
            clear.Visible = false;
            ddlStore.Visible = false;
            Save.Visible = false;
            StoreSection.Visible = false;
            qualitySection.Visible = false;

            if (!IsPostBack)
            {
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
        private void DetailGrid()
        {
            string TYPE = "SERVICE";
           
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT top 20 * FROM GOODS_RECEIPT WHERE TYPE = '" + TYPE + "'    ORDER BY ID DESC; ", con);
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
            Validationtextox();

            foreach (GridViewRow gvrow in GridView1.Rows)
            {
                TextBox txtindcqty = gvrow.Cells[6].FindControl("txtinvdcqty") as TextBox;
                TextBox txtactualqty = gvrow.Cells[7].FindControl("txtactqty") as TextBox;
                //TextBox txtinputqty = gvrow.Cells[8].FindControl("txtinputqty") as TextBox;             
                TextBox txtbatchno = gvrow.Cells[10].FindControl("txtbatchno") as TextBox;


                if ((string.IsNullOrWhiteSpace(txtindcqty.Text)))  // CHECK INV/DC QTY IS EMPTY
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Invoice/DC Quantity Can't be Empty";
                    TextBox txtindcqtys = gvrow.Cells[6].FindControl("txtinvdcqty") as TextBox;
                    txtindcqtys.Text = "";
                    txtindcqtys.BorderColor = System.Drawing.Color.Red;
                    return;
                }
                if ((string.IsNullOrWhiteSpace(txtactualqty.Text))) // CHECK ACTUAL QTY IS EMPTY
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Actual Quantity Can't be Empty";

                    TextBox txtactualqtys = gvrow.Cells[7].FindControl("txtactqty") as TextBox;
                    txtactualqtys.Text = "";
                    txtactualqtys.BorderColor = System.Drawing.Color.Red;
                    return;
                }
                if ((Convert.ToDecimal((gvrow.Cells[4].FindControl("txtBalQty") as TextBox).Text.ToString()) < Convert.ToDecimal((gvrow.Cells[6].FindControl("txtinvdcqty") as TextBox).Text.ToString())))    // CHECK INVOICE QTY IS MORE THAN PO QTY
                {
                    lbalert.Visible = true;
                    //lbalert.Text = "Po Quantity is more than  Actual Quantity";
                    lbalert.Text = " INV/DC Qty  Can't be More Than BAL Qty";

                    TextBox qty = gvrow.Cells[6].FindControl("txtinvdcqty") as TextBox;
                    qty.Text = "";
                    qty.BorderColor = System.Drawing.Color.Red;
                    return;
                }
            }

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

            foreach (GridViewRow rowS in GridView1.Rows)
            {
                //CheckBox chkSelect = (CheckBox)rowS.FindControl("chkSelect");
                //if (chkSelect != null && chkSelect.Checked)
                //{
                // Access TextBox controls in the current row
                // Retrieve PO_NO, PART_ID, and PART_NAME from BoundFields using Cells
                string poNo = rowS.Cells[0].Text.Trim();
                string partId = rowS.Cells[1].Text.Trim();
                string partName = rowS.Cells[2].Text.Trim();
                //string txtpoqty = rowS.Cells[4].Text.Trim();
                //string txtpobalqty = rowS.Cells[5].Text.Trim();
                string txtPoRate = rowS.Cells[5].Text.Trim();

                // Retrieve values from the TextBoxes in TemplateFields
                TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");

                TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");

                //TextBox txtinputqty = (TextBox)rowS.FindControl("txtinputqty");
                //TextBox txtinputqtychange = (TextBox)rowS.FindControl("txtinputqtychange");
                //TextBox txtrate = (TextBox)rowS.FindControl("txtrate");
                //TextBox txtmcnumber = (TextBox)rowS.FindControl("txtmcnumber");
                //TextBox txtmillcode = (TextBox)rowS.FindControl("txtmillcode");
                //TextBox txtbatchno = (TextBox)rowS.FindControl("txtbatchno");

                string batno = "";
                string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @batchno ";

                using (SqlCommand cmd4 = new SqlCommand(query5, con))
                {
                    cmd4.Parameters.AddWithValue("@compname", compname.Text);
                    cmd4.Parameters.AddWithValue("@batchno", txtdcinvoiceno.Text); // Ensure you generate or pass the new batch number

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


                string sgst = rowS.Cells[8].Text.Trim();
                string cgst = rowS.Cells[9].Text.Trim();
                string igst = rowS.Cells[10].Text.Trim();

                decimal invDcQty = decimal.TryParse(txtinvdcqty?.Text, out decimal dcQty) ? dcQty : 0;
                decimal actQty = decimal.TryParse(txtactqty?.Text, out decimal qty) ? qty : 0;
                decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                //decimal exe = string.IsNullOrEmpty(txtexcise.Text) ? 0 : Convert.ToDecimal(txtexcise.Text);
                decimal rate = actQty1;

                //decimal totalAmount = invDcQty * actQty1;
                  decimal totalAmount = actQty * actQty1 ;   //changes told by rm team kgs * price

                decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;

                decimal existingActQty = dt.AsEnumerable()
                     .Where(row => row["PO_PART_NO"].ToString() == partId)
                     .Sum(row => Convert.ToDecimal(row["ACTUAL_QTY"]));

                decimal totalQty = existingActQty + actQty; // Total after adding new quantity

                // ❌ Check if total exceeds Balance Quantity
                if (totalQty > balQty)
                {
                    lbalert.Visible = true;
                    lbalert.Text = $"Actual Quantity for Part No: {partId} exceeds Balance Quantity!";
                    TextBox txtactualqtys = rowS.Cells[7].FindControl("txtactqty") as TextBox;

                    txtactualqtys.Text = "";
                    txtactualqtys.BorderColor = System.Drawing.Color.Red;
                    return;
                }

                bool isDuplicate = dt.AsEnumerable().Any(row => row["PO_NO"].ToString() == poNo && row["PO_PART_NO"].ToString() == partId && row["PO_PART_NAME"].ToString() == partName);

                //if (!isDuplicate)
                //{
                // Add the data to the DataTable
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
                dt.Rows.Add(dr);
                //}
                //else
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Duplicate Record Found";
                //    return;
                //}

                bool isDuplicate1 = dt1.AsEnumerable().Any(row => row["PO_NO"].ToString() == poNo && row["PO_PART_NO"].ToString() == partId && row["PO_PART_NAME"].ToString() == partName);

                //if (!isDuplicate1)
                //{

                // Add new row (empty or with default values) to DataTable
                DataRow dr1 = dt1.NewRow();
                dr1["PO_NO"] = poNo;
                dr1["PO_PART_NO"] = partId;
                dr1["PO_PART_NAME"] = partName;
                dr1["ACTUAL_QTY"] = actQty;
                dr1["REJECTED_QTY"] = 0;
                dr1["REMARKS"] = "";
                dt1.Rows.Add(dr1);

                // Save the updated DataTable to ViewState
                //}
                //}
            }
            ViewState["GridData1"] = dt1;

            // Rebind the GridView with the updated DataTable
            BindGrid1(dt1);

            // Save the updated DataTable to ViewState
            ViewState["GridData"] = dt;

            // Rebind the GridView
            BindGrid(dt);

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
            }
            Add.Visible = true;
            clear.Visible = true;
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
            SqlCommand com2 = new SqlCommand("select *  from STORE ", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlStore.DataSource = dt2;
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
            clear.Visible = true;
            string dro = ddlStore.SelectedItem.Text;
            if (dro == "Select Store")
            {
                Add.Visible = true;
                clear.Visible = true;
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

                            decimal sgst = Convert.ToDecimal(item.SGST);
                            decimal cgst = Convert.ToDecimal(item.CGST);
                            decimal igst = Convert.ToDecimal(item.IGST);
                            price = Convert.ToDecimal(item.TotalAmount);

                            sgstamt = (price * sgst / 100).ToString("0.00");
                            cgstamt = (price * cgst / 100).ToString("0.00");
                            igstamt = (price * igst / 100).ToString("0.00");


                            string query1 = "INSERT INTO GOODS_RECEIPT_DETAILS (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,PART_NO,PART_NAME,INV_DCQTY,ACTUAL_QTY,RATE,MC_NO,MILL_CODE,SGST_PER,CGST_PER,IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE,TOTAL_AMT,USERSTAMP,TIMESTAMP,COMP_NAME,Duty) VALUES (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @PartNumber, @PartName, @InvoiceQty, @ActualQty, @Rate, @MCNumber, @MillCode,  @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp,@compname,@duty)";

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
                                cmd1.Parameters.AddWithValue("@MCNumber", "0");
                                cmd1.Parameters.AddWithValue("@MillCode", "0");
                                //cmd1.Parameters.AddWithValue("@BatchNo", item.BatchNo);
                                cmd1.Parameters.AddWithValue("@SGST", sgst);
                                cmd1.Parameters.AddWithValue("@CGST", cgst);
                                cmd1.Parameters.AddWithValue("@IGST", igst);
                                cmd1.Parameters.AddWithValue("@SGSTAmt", sgstamt);
                                cmd1.Parameters.AddWithValue("@duty", 0);
                                cmd1.Parameters.AddWithValue("@CGSTAmt", cgstamt);
                                cmd1.Parameters.AddWithValue("@IGSTAmt", igstamt);
                                cmd1.Parameters.AddWithValue("@TotalAmt", item.TotalAmount);
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                //cmd1.Parameters.AddWithValue("@INPUTQTY", item.InputQuantity);
                                //cmd1.Parameters.AddWithValue("@CHANGEINPUTQTY", item.ChangeInputQuantity);
                                cmd1.Parameters.AddWithValue("@compname", compname.Text.Trim());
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

                        if (cbqtychk.Checked)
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
                                    cmd2.Parameters.AddWithValue("@CGST", totalCGST);
                                    cmd2.Parameters.AddWithValue("@SGST", totalSGST);
                                    cmd2.Parameters.AddWithValue("@IGST", totalIGST);
                                    cmd2.Parameters.AddWithValue("@TotalAmt", totalAMT);
                                    cmd2.Parameters.AddWithValue("@TAX_AMT", taxamt);
                                    cmd2.Parameters.AddWithValue("@NET_AMT", netamt);
                                    cmd2.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd2.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                         cmd2.Parameters.AddWithValue("@type", "SERVICE");
                                    // Add other parameters here
                                    cmd2.ExecuteNonQuery();
                                }
                            }
                        }

                        txtponumber.Text = "";
                        txtvechicleno.Text = "";
                        txtdcinvoiceno.Text = "";
                        txtinvdcdate.Text = "";
                        compname.Text = "";

                        // Clear the checkbox and dropdown
                        cbqtychk.Checked = false;  // Uncheck the checkbox
                        ddlStore.SelectedIndex = 0;  // Reset dropdown to "Select Store"

                        // Clear/Add button: Disable the Add button after saving
                        Add.Visible = false; // Disable the button
                        clear.Visible = false; // Disable the button

                        DetailGrid();

                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;

                        ClearGrids();


                        // Print

                        string grno = nextGRNumber;

                        Template(grno.ToString().Trim());

                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);


                    }
                    catch (Exception ex)
                    {
                        //transaction.Rollback();
                        // Check if the transaction is still valid before calling Rollback
                        if (transaction != null)
                        {
                            transaction.Rollback();
                        }

                        // Handle the exception (e.g., logging)
                        //throw ex;
                    }
                }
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



            string TYPE = "SERVICE";
           

            //string query = "SELECT PO_NO, PO_PART_NO, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE = 'GENERAL' OR PO_TYPE = 'CKD')";

            //string query = "SELECT PO_NO, PO_PART_NO, PO_TYPE, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE=@POtype OR PO_TYPE=@POtype1)";
            string query = "SELECT  (PO_PART_NO  + ' | ' + PO_PART_NAME) as Part_No_Name  FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE = 'SERVICE' )";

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
                            clear.Visible = true;
                            cbqtychk.Visible = true;
                        }
                        else
                        {
                            compname.Text = "";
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
                        clear.Visible = true;
                        cbqtychk.Visible = true;
                        ddlPartno_name.Visible = true;

                    }
                }
            }
        }

        protected void Unnamed_Command(object sender, CommandEventArgs e)
        {
            string grno = Convert.ToString(e.CommandArgument);

            Template(grno.ToString().Trim());

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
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
                    //// Hide buttons if no rows are left
                    //bt.Visible = false;
                    //btn_clear.Visible = false;

                    Save.Visible = false;
                    StoreSection.Visible = false;
                    qualitySection.Visible = false;
                }
                else
                {
                    //// Show buttons if there are rows left
                    //btn_SaveTransport.Visible = true;
                    //btn_clear.Visible = true;

                    Save.Visible = true;
                    StoreSection.Visible = true;
                    qualitySection.Visible = true;
                }
            }
        }
    }
}