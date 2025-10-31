using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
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
using OnBarcode.Barcode;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using static IERP.PURCHASEREQ;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Windows.Controls.Primitives;
using static iTextSharp.text.pdf.AcroFields;
using System.Web.Services.Description;
using System.Collections;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using Newtonsoft.Json.Linq;

namespace IERP.PURCHASE
{
    public partial class RM : System.Web.UI.Page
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
                //Add.Visible = false;
                clear.Visible = false;
                ddlStore.Visible = false;
                Save.Visible = false;
                StoreSection.Visible = false;
                qualitySection.Visible = false;
                company();
                BindGrid(ViewState["GridData"] as DataTable);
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

            if (adddetails.Rows.Count == 0)
            {
                ddlStore.Visible = false;
                qualitySection.Visible = false;
                StoreSection.Visible = false;
                Save.Visible = false;
                cbqtychk.Visible = false;
            }
            else
            {
                ddlStore.Visible = true;
                qualitySection.Visible = true;
                StoreSection.Visible = true;
                Save.Visible = true;
                cbqtychk.Visible = true;
            }

        }

        private void DetailGrid()
        {
            string TYPE = "RM";
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT TOP 20 * FROM GOODS_RECEIPT WHERE TYPE = '" + TYPE + "' AND (STATUS != 'CANCEL' or STATUS IS NULL)   ORDER BY ID DESC; ", con);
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

        public class SHOWGRID
        {

        }
                 
        public class RowData
        {
            public string PONO { get; set; }
            public string INPARTNO { get; set; }
            public string INPARTNAME { get; set; }
            public string INV_DC_QTY { get; set; }
            public string ACTUAL_QTY { get; set; }
            public string RATE { get; set; }
            public string TOTAL_AMOUNT { get; set; }
        }

        protected void btn_Search_Click(object sender, EventArgs e)
        {
            string ponumber = txtponumber.Text;
            string type = "VENDOR";

            //string query = "SELECT PO_NO, PO_PART_NO, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber and PO_TYPE= '" + type + "";

            string query = "SELECT PO_NO, PO_PART_NO, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND(PO_TYPE = 'RM' ) AND EXISTS(SELECT 1 FROM PR WHERE PR.PR_NO = PURCHASE_ORDERDETAILS.PR_NO AND PR.PR_NO IS NOT NULL AND(PR.PR_TYPE = 'REGULAR' ))";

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
                        GridView1.DataSource = dt;
                        GridView1.DataBind();

                        Add.Visible = true;
                        clear.Visible = true;
                    }
                }
            }

        }

        //protected void txtinvdcqty_TextChanged(object sender, EventArgs e)
        //{
        //    TextBox txtinvdcqty = (TextBox)sender;
        //    GridViewRow row = (GridViewRow)txtinvdcqty.NamingContainer;
        //    TextBox txtactqty = (TextBox)row.FindControl("txtactqty");
        //    Label lblError = (Label)row.FindControl("lblError");

        //    if (txtactqty != null && decimal.TryParse(txtinvdcqty.Text, out decimal invDcQty) &&
        //        decimal.TryParse(txtactqty.Text, out decimal actQty))
        //    {
        //        if (invDcQty > actQty)
        //        {
        //            lblError.Text = "Invoice/DC Qty cannot be greater than Actual Qty.";
        //            txtinvdcqty.Text = ""; // Clear the invalid input
        //        }
        //        else
        //        {
        //            lblError.Text = ""; // Clear any existing error message
        //        }

        //    }
        //}
        protected void Clear_Click(object sender, EventArgs e)
        {
            txtvechicleno.Text = "";
            txtdcinvoiceno.Text = "";
            txtinvdcdate.Text = "";

            if (ddlPartno_name.Items.Count > 0)
                ddlPartno_name.SelectedIndex = 0;

            if (DropDownList1.Items.Count > 0)
                DropDownList1.SelectedIndex = 0;

            // Clear only specific TextBoxes in GridView1
            foreach (GridViewRow row in GridView1.Rows)
            {
                TextBox txtinvdcqty = (TextBox)row.FindControl("txtinvdcqty");
                TextBox txtactqty = (TextBox)row.FindControl("txtactqty");
                TextBox txtinputqty = (TextBox)row.FindControl("txtinputqty");
                TextBox txtinputqtychange = (TextBox)row.FindControl("txtinputqtychange");
                TextBox txtbatchno = (TextBox)row.FindControl("txtbatchno");
                if (txtinvdcqty != null) txtinvdcqty.Text = "";
                if (txtactqty != null) txtactqty.Text = "";
                if (txtinputqty != null) txtinputqty.Text = "";
                if (txtinputqtychange != null) txtinputqtychange.Text = "";
                if (txtbatchno != null) txtbatchno.Text = "";
            }

            Add.Visible = true; // Show the Add button again if it was hidden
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
                    txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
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
                LoadCompanyName(compId);
            }
            else
            {
                txtponumber.Items.Clear();
                txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                LoadCompanyName(compId);
            }
        }
        public void LoadPONumbers(string compId)
        {
            string query = "SELECT DISTINCT PO_NO FROM [PURCHASE_ORDER] WHERE [PO_COMPANYID] = @COMP_ID AND PO_NO IS NOT NULL";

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


                        DC.Items.Clear();
                        DC.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC", ""));
                        ddlPartno_name.Items.Clear();
                        ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
                        DropDownList1.Items.Clear();
                        DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
                        lbalert.Visible = false; // Hide alert if shown previously
                    }
                    else
                    {
                        //txtponumber.Items.Clear(); // Clear any previous data


                        lbalert.Visible = true;
                        lbalert.Text = "No Records Found";
                        txtponumber.Items.Clear();
                        txtponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
                        DC.Items.Clear();
                        DC.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC", ""));
                        ddlPartno_name.Items.Clear();
                        ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
                        DropDownList1.Items.Clear();
                        DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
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
        protected void txtponumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedPONumber = txtponumber.SelectedValue;

            if (!string.IsNullOrEmpty(selectedPONumber))
            {
                LoadPartNumbers(selectedPONumber);
            }
            else
            {
                DC.Items.Clear();
                DC.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC", ""));
                ddlPartno_name.Items.Clear();
                ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
                DropDownList1.Items.Clear();
                DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
            }
        }
        public void LoadPartNumbers(string poNumber)
        {
            //string query = @"SELECT PO_PART_NO, PO_PART_NAME 
            //         FROM PURCHASE_ORDERDETAILS 
            //         WHERE PO_NO = @PONumber 
            //           AND (PO_TYPE = 'GENERAL' OR PO_TYPE = 'CKD') 
            //           AND EXISTS (
            //               SELECT 1 FROM PR 
            //               WHERE PR.PR_NO = PURCHASE_ORDERDETAILS.PR_NO 
            //                 AND PR.PR_NO IS NOT NULL 
            //                 AND (PR.PR_TYPE = 'REGULAR' OR PR.PR_TYPE = 'SERVICE')
            //           )";


            //----------------------OlD UPDATE STARTS-----------------------

            //string query = "SELECT DC_NO  FROM [DC] WHERE PO_NO = @PONumber AND PO_TYPE = 'RM' AND PR_TYPE = 'JOBWORK'";

            //string query = "SELECT (PO_PART_NO  + ' | ' + PO_PART_NAME) as Part_No_Name  FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND(PO_TYPE = 'RM') AND EXISTS(SELECT 1 FROM PR WHERE PR.PR_NO = PURCHASE_ORDERDETAILS.PR_NO AND PR.PR_NO IS NOT NULL AND(PR.PR_TYPE = 'JOBWORK'))";


            //using (SqlConnection conn = new SqlConnection(connectionString))
            //{
            //    using (SqlCommand cmd = new SqlCommand(query, conn))
            //    {
            //        cmd.Parameters.AddWithValue("@PONumber", poNumber);
            //        conn.Open();

            //        using (SqlDataReader reader = cmd.ExecuteReader())
            //        {
            //            DataTable dt = new DataTable();
            //            dt.Load(reader);

            //            if (dt.Rows.Count > 0)
            //            {
            //                DC.Visible = true;
            //                DC.DataSource = dt;
            //                DC.DataTextField = "DC_NO"; // Display Name
            //                DC.DataValueField = "DC_NO";  // Hidden Value
            //                DC.DataBind();

            //                DC.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC", "0"));
            //                ddlPartno_name.Items.Clear();
            //                ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
            //                DropDownList1.Items.Clear();
            //                DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));

            //                Add.Visible = true;
            //                clear.Visible = true;
            //                cbqtychk.Visible = true;
            //            }
            //            else
            //            {

            //                lbalert.Visible = true;
            //                lbalert.Text = "No Record Found";
            //                DC.Items.Clear();
            //                DC.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC", ""));
            //                ddlPartno_name.Items.Clear();
            //                ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
            //                DropDownList1.Items.Clear();
            //                DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PartNo", ""));
            //            }



            //----------------------OlD UPDATE END-----------------------


            string query = "SELECT (INPART_NO + ' | ' + (select PART_NAME  from PART_MASTER where part_no=INPART_NO)) as Part_No_Name  FROM DC_DETAILS where PONO=@PONumber ";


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

                            ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Part", "0"));

                            Add.Visible = true;
                            clear.Visible = true;
                            cbqtychk.Visible = true;
                        }
                        else
                        {

                            lbalert.Visible = true;
                            lbalert.Text = "No Record Found";
                        }

                    }
                }
            }






            //Add.Visible = true;
            //clear.Visible = true;
            //ddlStore.Visible = true;
            //StoreSection.Visible = true;
            //Save.Visible = true;
            //qualitySection.Visible = true;
        
                

            
        }
        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPartno_name.SelectedItem.ToString() == "Select Part")
            {

            }
            else
            {
                string[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
                string PartNo = str[0].Trim();
                string PartName = str[1].Trim();

                string ponumber = txtponumber.Text;

                DataTable dt = new DataTable();

                //string query = "SELECT PO_NO, PO_PART_NO, PO_TYPE, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND PO_PART_NO=@Partno";

                //string query = " SELECT POD.PO_NO, POD.PO_PART_NO, POD.PO_TYPE,PG.OPPARTNO,PG.OPPARTNAME,POD.PO_QTY, POD.PO_BALQTY,POD.PO_RATE, POD.PO_SGST_PER, POD.PO_CGST_PER,POD.PO_IGST_PER FROM PURCHASE_ORDERDETAILS POD LEFT JOIN PARTGROUPING PG ON POD.PO_PART_NO = PG.INPARTNO WHERE POD.PO_NO = @PONumber AND POD.PO_PART_NO = @Partno";

                //string query = "SELECT (OPPARTNO  + ' | ' + OPPARTNAME) as Part_No_Name from PARTGROUPING where INPARTNO=@PartNo";

                string query = "SELECT (INPARTNO  + ' | ' + INPARTNAME) as Part_No_Name from PARTGROUPING where OPPARTNO=@PartNo";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", PartNo);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {

                            dt.Load(reader);
                        }

                        // Always make the dropdown visible
                        DropDownList1.Visible = true;
                        DropDownList1.Items.Clear();  // Clear previous items

                        if (dt.Rows.Count > 0)
                        {
                            DropDownList1.DataSource = dt;
                            DropDownList1.DataTextField = "Part_No_Name"; // Display Name
                            DropDownList1.DataValueField = "Part_No_Name";  // Hidden Value
                            DropDownList1.DataBind();
                        }

                        // Add default option (always)
                        DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Part", "0"));

                        // Make buttons visible only if there is data
                        Add.Visible = (dt.Rows.Count > 0);
                        clear.Visible = (dt.Rows.Count > 0);
                        cbqtychk.Visible = (dt.Rows.Count > 0);
                    }

                }
            }

            //using (SqlConnection conn = new SqlConnection(connectionString))
            //{
            //    using (SqlCommand cmd = new SqlCommand(query, conn))
            //    {
            //        cmd.Parameters.AddWithValue("@PartNo", PartNo);
            //        conn.Open();
            //        using (SqlDataReader reader = cmd.ExecuteReader())
            //        {
            //            DataTable dt = new DataTable();
            //            dt.Load(reader);

            //            if (dt.Rows.Count > 0)
            //            {
            //                DropDownList1.Visible = true;
            //                DropDownList1.DataSource = dt;
            //                DropDownList1.DataTextField = "Part_No_Name"; // Display Name
            //                DropDownList1.DataValueField = "Part_No_Name";  // Hidden Value
            //                DropDownList1.DataBind();
            //                DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Part --", "0"));
            //                Add.Visible = true;
            //                clear.Visible = true;
            //                cbqtychk.Visible = true;
            //            }
            //        }
            //    }
            //}
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string PartNo1 = "", PartName1 = "";
            if (ddlPartno_name.SelectedItem.ToString() == "Select Part")
            {
                return;
            }
            else
            {
                string[] str1 = ddlPartno_name.SelectedItem.ToString().Split('|');
                PartNo1 = str1[0].Trim();
                PartName1 = str1[1].Trim();
            }


            if (DropDownList1.SelectedItem.ToString() == "Select Part")
            {
                return;
            }
            else
            {

                string[] str = DropDownList1.SelectedItem.ToString().Split('|');
                string PartNo = str[0].Trim();
                string PartName = str[1].Trim();
                string ponumber = txtponumber.Text;
                //string query = "SELECT PO_NO, PO_PART_NO, PO_TYPE, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND PO_PART_NO=@Partno";

                //string query = "SELECT POD.PO_NO, POD.PO_PART_NO,POD.PO_PART_NAME, POD.PO_TYPE,PG.INPARTNO,PG.INPARTNAME,POD.PO_QTY, POD.PO_BALQTY,POD.PO_RATE, POD.PO_SGST_PER, POD.PO_CGST_PER,POD.PO_IGST_PER FROM PURCHASE_ORDERDETAILS POD LEFT JOIN PARTGROUPING PG ON POD.PO_PART_NO = PG.OPPARTNO WHERE POD.PO_NO = @PONumber AND POD.PO_PART_NO = @Partno1 AND PG.OPPARTNO = @Partno ";

                //String query = "SELECT POD.PO_NO, POD.PO_PART_NO,POD.PO_PART_NAME, POD.PO_TYPE,PG.INPARTNO,PG.INPARTNAME,POD.PO_QTY, POD.PO_BALQTY,POD.PO_RATE, POD.PO_SGST_PER, POD.PO_CGST_PER,POD.PO_IGST_PER FROM PURCHASE_ORDERDETAILS POD LEFT JOIN PARTGROUPING PG ON POD.PO_PART_NO = PG.OPPARTNO WHERE POD.PO_NO = @PONumber AND POD.PO_PART_NO = @PartNo1 AND PG.INPARTNO = @PartNo";


                //String query = " SELECT DCD.PONO,DCD.[DC_NO],DCD.PART_NO,DCD.INPART_NO,DCD.PART_NAME,DCD.QTY,PG.INPARTNO,PG.INPARTNAME,DCD.DELIVERED_QTY, DCD.BAL_QTY,(select PO_RATE from PURCHASE_ORDERDETAILS where PO_NO=DCD.PONO and PO_PART_NO=DCD.PART_NO) as  RATE, DCD.SGST_PER, DCD.CGST_PER,DCD.IGST_PER FROM DC_DETAILS DCD LEFT JOIN PARTGROUPING PG ON DCD.INPART_NO = PG.OPPARTNO WHERE DCD.PONO = @PONumber AND DCD.INPART_NO = @Partno1 AND PG.INPARTNO = @Partno AND DCD.[DC_NO]='"+ DC.SelectedItem.ToString() + "' ";

                String query = " SELECT DCD.PONO,DCD.[DC_NO],DCD.PART_NO,DCD.INPART_NO,DCD.PART_NAME,DCD.QTY,PG.INPARTNO,PG.INPARTNAME,DCD.DELIVERED_QTY, DCD.BAL_QTY,(select PO_RATE from PURCHASE_ORDERDETAILS where PO_NO=DCD.PONO and PO_PART_NO=DCD.PART_NO) as  RATE, DCD.SGST_PER, DCD.CGST_PER,DCD.IGST_PER FROM DC_DETAILS DCD LEFT JOIN PARTGROUPING PG ON DCD.INPART_NO = PG.OPPARTNO WHERE DCD.PONO = @PONumber AND DCD.INPART_NO = @Partno1 AND PG.INPARTNO = @Partno  ";



                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PONumber", ponumber);
                        cmd.Parameters.AddWithValue("@Partno", PartNo);
                        cmd.Parameters.AddWithValue("@Partno1", PartNo1);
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
        }

        protected void DC_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = "SELECT (INPART_NO + ' | ' + (select PART_NAME  from PART_MASTER where part_no=INPART_NO)) as Part_No_Name  FROM DC_DETAILS where DC_NO=@dcnum ";


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@dcnum", DC.SelectedItem.ToString());//DC.SelectedValue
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

                            ddlPartno_name.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Part", "0"));

                            Add.Visible = true;
                            clear.Visible = true;
                            cbqtychk.Visible = true;
                        }
                        else
                        {
                         
                            lbalert.Visible = true;
                            lbalert.Text = "No Record Found";
                        }

                    }
                }
            }
        }
        protected void Add_Click(object sender, EventArgs e)
        {
            // Input validation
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

            // Initialize connection using web.config
            // Step 1: Compare PO QTY (Column 6) and PO BAL QTY (Column 7) and calculate if different
            decimal totalPoQty = 0;
            decimal totalPoBalQty = 0;
            bool isDifferent = false;
            decimal shi = decimal.MinValue; // Max value ni store cheyyadaniki
            foreach (GridViewRow gvrow in GridView1.Rows)
            {
                if (gvrow.RowType == DataControlRowType.DataRow)
                {
                    // Get PO QTY (Column 6) and PO BAL QTY (Column 7)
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
            if (isDifferent)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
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

                    // Track cumulative actual quantities per part in dt
                    Dictionary<string, decimal> dtCumulativeQty = new Dictionary<string, decimal>();
                    foreach (DataRow row in dt.Rows)
                    {
                        string partId = row["INPARTNO"].ToString();
                        decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;
                        if (dtCumulativeQty.ContainsKey(partId))
                            dtCumulativeQty[partId] += qty;
                        else
                            dtCumulativeQty[partId] = qty;
                    }

                    // Process GridView1 rows to add data
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        // Access TextBox controls in the current row
                        string poNo = rowS.Cells[0].Text.Trim();
               
                        string POPartNo = rowS.Cells[1].Text.Trim();
                        string POPartName = rowS.Cells[2].Text.Trim();
                        string DCINPARTNO = rowS.Cells[3].Text.Trim();
                        string oppartId = rowS.Cells[4].Text.Trim();
                        string oppartName = rowS.Cells[5].Text.Trim();
                        string dcNo = rowS.Cells[18].Text.Trim();
                        // Retrieve values from the TextBoxes in TemplateFields
                        TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                        TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                        TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                        TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                        TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                        TextBox txtinputqty = (TextBox)rowS.FindControl("txtinputqty");
                        TextBox txtinputqtychange = (TextBox)rowS.FindControl("txtinputqtychange");
                        TextBox txtbatchno = (TextBox)rowS.FindControl("txtbatchno");
                        TextBox txtpoqtys = (TextBox)rowS.FindControl("txtpoqtys");

                        // Validate invoice number
                        string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @batchno AND (STATUS != 'CANCEL' or STATUS IS NULL)";
                       
                        using (SqlCommand cmd4 = new SqlCommand(query5, con))
                        {
                            cmd4.Parameters.AddWithValue("@compname", compname.Text);
                            cmd4.Parameters.AddWithValue("@batchno", txtdcinvoiceno.Text);

                            con.Open();
                            int count = (int)cmd4.ExecuteScalar();
                            con.Close();

                            if (count > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Invoice number already exists for this customer."; 
                                goto UpdateUI; // Keep UI visible
                                //return;
                            }
                        }
                        // Validate batch number in database
                        string query4 = "SELECT COUNT(*) FROM GOODS_RECEIPT_DETAILS WHERE BATCH_NO = @batchno AND (STATUS != 'CANCEL' or STATUS IS NULL)";
                        using (SqlCommand cmd4 = new SqlCommand(query4, con))
                        {
                            cmd4.Parameters.AddWithValue("@compname", compname.Text);
                            cmd4.Parameters.AddWithValue("@batchno", txtbatchno.Text);

                            con.Open();
                            int count = (int)cmd4.ExecuteScalar();
                            con.Close();

                            if (count > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Batch number already exists for this customer.";
                                goto UpdateUI; // Keep UI visible
                                //return;
                            }
                        }

                        // Validate batch number in dt
                            bool isDuplicateBatch = dt.AsEnumerable().Any(row => row["BATCH NO"].ToString() == txtbatchno.Text.ToUpper());
                            if (isDuplicateBatch)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Batch No is already found.";
                                goto UpdateUI; // Keep UI visible
                                //return;
                            }
                        bool isInvDcQtyFilled = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out decimal invDcQtyValue) && invDcQtyValue > 0;
                        bool isActQtyFilled = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out decimal actQtyValue) && actQtyValue > 0;
                        if ((isInvDcQtyFilled || isActQtyFilled) && string.IsNullOrEmpty(txtbatchno.Text))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Batch number Can't Be Empty.";
                            goto UpdateUI; // Keep UI visible
                        }
                        string sgst = rowS.Cells[14].Text.Trim();
                        string cgst = rowS.Cells[15].Text.Trim();
                        string igst = rowS.Cells[16].Text.Trim();

                        //decimal invDcQty = decimal.TryParse(txtinvdcqty?.Text, out decimal dcQty) ? dcQty : 0;
                        //decimal actQty = decimal.TryParse(txtactqty?.Text, out decimal qty) ? qty : 0;
                        //decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                        //decimal rate = actQty1;
                        //decimal totalAmount = actQty * actQty1;

                        //decimal balQtys = decimal.TryParse(txtpoqtys?.Text, out decimal bQtys) ? bQtys : 0; // PO qty
                        //decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0; // Balance qty





                        //----- Comment ON START 06-06-2025-----

                        decimal invDcQty = 0;
                        decimal actQty = 0;
                        bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                        bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;

                        decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                        decimal rate = actQty1;
                        decimal totalAmount = actQty * actQty1; // From Code B
                        decimal balQtys = decimal.TryParse(txtpoqtys?.Text, out decimal bQtys) ? bQtys : 0; // PO qty

                        decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;

                        //// Fetch material type
                        string MATTYPE = "";
                        string GRD_qry = "SELECT TOP 1 MATERIAL_TYPE FROM PART_MASTER WHERE PART_NO = @Partno";
                        using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@Partno", oppartId);

                            con.Open();
                            MATTYPE = cmd.ExecuteScalar()?.ToString() ?? "";
                            con.Close();
                        }

                        // Calculate cumulative PO and balance quantities per part
                        Dictionary<string, decimal> poCumulativeQty = new Dictionary<string, decimal>();
                        Dictionary<string, decimal> poCumulativeQty1 = new Dictionary<string, decimal>();

                        foreach (GridViewRow gvrow in GridView1.Rows)
                        {
                            if (gvrow.RowType == DataControlRowType.DataRow)
                            {
                                string poNumber = gvrow.Cells[0].Text.Trim();
                                string partNumber = gvrow.Cells[4].Text.Trim(); // Use INPART NO (oppartId)
                                string key = poNumber + "_" + partNumber;

                                TextBox txtindcqty2 = gvrow.FindControl("txtPOQty") as TextBox;
                                if (txtindcqty2 != null && decimal.TryParse(txtindcqty2.Text.Trim(), out decimal qty11))
                                {
                                    if (poCumulativeQty.ContainsKey(key))
                                        poCumulativeQty[key] += qty11;
                                    else
                                        poCumulativeQty[key] = qty11;
                                }

                                TextBox txtindcqty1 = gvrow.FindControl("txtBalQty") as TextBox;
                                if (txtindcqty1 != null && decimal.TryParse(txtindcqty1.Text.Trim(), out decimal qty111))
                                {
                                    if (poCumulativeQty1.ContainsKey(key))
                                        poCumulativeQty1[key] += qty111;
                                    else
                                        poCumulativeQty1[key] = qty111;
                                }
                            }
                        }

                        // Get cumulative quantities for the current part
                        string currentKey = poNo + "_" + oppartId;
                        decimal totalQty1 = poCumulativeQty.ContainsKey(currentKey) ? poCumulativeQty[currentKey] : 0;
                        decimal totalQty11 = poCumulativeQty1.ContainsKey(currentKey) ? poCumulativeQty1[currentKey] : 0;

                        // Validate total actual quantity using dt only
                        decimal existingQtyInDt = dtCumulativeQty.ContainsKey(oppartId) ? dtCumulativeQty[oppartId] : 0;
                        decimal totalActualQty = existingQtyInDt + actQty;




                        //// Debugging: Log quantities for analysis
                        //System.Diagnostics.Debug.WriteLine($"Part: {oppartId}, ExistingQtyInDt: {existingQtyInDt}, ActQty: {actQty}, TotalActualQty: {totalActualQty}, TotalQty11: {shi}");

                        //if (totalActualQty > shi)
                        //{
                        //    lbalert.Visible = true;
                        //    lbalert.Text = $"Actual Quantity for Part No: {oppartId} exceeds Balance Quantity ({shi})!";
                        //    txtactqty.Text = "";
                        //    txtactqty.BorderColor = System.Drawing.Color.Red;
                        //    goto UpdateUI; // Keep UI visible
                        //    //return;
                        //}
                        //// Validate input quantities (from Code B)
                        //decimal invDcQtyParsed = 0;
                        //decimal actQtyParsed = 0;

                        //bool isInvDcQtyValid = !string.IsNullOrEmpty(txtinvdcqty?.Text) &&
                        //                       decimal.TryParse(txtinvdcqty.Text, out invDcQtyParsed) &&
                        //                       invDcQtyParsed > 0;

                        //bool isActQtyValid = !string.IsNullOrEmpty(txtactqty?.Text) &&
                        //                     decimal.TryParse(txtactqty.Text, out actQtyParsed) &&
                        //                     actQtyParsed > 0;


                        //----- Comment ON END 06-06-2025-----


                        //if ((isInvDcQtyValid || isActQtyValid) && string.IsNullOrEmpty(txtinputqty.Text))
                        //{
                        //    lbalert.Visible = true;
                        //    lbalert.Text = "Theoretical QTY is Missing";
                        //    goto UpdateUI;
                        //}

                        //if ((isInvDcQtyValid || isActQtyValid) && string.IsNullOrEmpty(txtinputqtychange.Text))
                        //{
                        //    lbalert.Visible = true;
                        //    lbalert.Text = "Theoretical QTY is Missing";
                        //    goto UpdateUI;
                        //}


                        decimal TOT = 0;
                        bool allBalQtySame = true;
                        decimal? firstBalQty = null;

                        foreach (GridViewRow gvrow in GridView1.Rows)
                        {
                            if (gvrow.RowType == DataControlRowType.DataRow)
                            {
                                TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                                decimal balQty1 = decimal.TryParse(txtBalQty?.Text, out decimal bQty1) ? bQty1 : 0;

                                // Check if all balQty values are the same
                                if (firstBalQty == null)
                                {
                                    firstBalQty = balQty1;
                                }
                                else if (balQty1 != firstBalQty.Value)
                                {
                                    allBalQtySame = false;
                                    break; // no need to check further
                                }
                            }
                        }

                        // Required values
                        //decimal actQty = Convert.ToDecimal(lblActQty.Text); // Or however you retrieve actQty
                        //decimal totalQty11 = Convert.ToDecimal(lblTotalQty11.Text); // Adjust as needed
                        //decimal txtPoBalQtyVal = decimal.TryParse(txtpobalqty.Text, out decimal pBal) ? pBal : 0;

                        if (allBalQtySame)
                        {

                            totalQty11 = Convert.ToDecimal(txtpobalqty.Text);
                            TOT = Convert.ToDecimal(txtpobalqty.Text) - actQty;
                            //Console.WriteLine("✅ All balQty values are the same.");
                        }
                        else
                        {
                            HashSet<decimal> uniqueQuantities = new HashSet<decimal>();

                            foreach (GridViewRow gvrow in GridView1.Rows)
                            {
                                if (gvrow.RowType == DataControlRowType.DataRow)
                                {
                                    TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                                    if (decimal.TryParse(txtBalQty?.Text, out decimal balQty1))
                                    {
                                        uniqueQuantities.Add(balQty1);
                                    }
                                }
                            }

                            decimal totalUniqueQty = uniqueQuantities.Sum();

                            totalQty11 = totalUniqueQty;


                            TOT = totalQty11 - actQty;
                            //Console.WriteLine("❌ balQty values differ across rows.");
                        }

                        string targetPartNo = oppartId;

                        decimal totalQtyss = 0;

                        foreach (GridViewRow row in adddetails.Rows)
                        {
                            TextBox TOTQAC = row.FindControl("txtactualqty") as TextBox;
                            TextBox partnoss = row.FindControl("txtoppartno") as TextBox;

                            if (TOTQAC != null && partnoss != null)
                            {
                                string partNo = partnoss.Text.Trim();

                                if (partNo.Equals(targetPartNo, StringComparison.OrdinalIgnoreCase))
                                {
                                    if (decimal.TryParse(TOTQAC.Text.Trim(), out decimal parsedValue))
                                    {
                                        totalQtyss += parsedValue;
                                    }
                                }
                            }
                        }

                        decimal balqtyss = totalQtyss + actQty;

                        if (balqtyss > totalQty11)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Actual Quantity for Part No: {oppartId} exceeds Balance Quantity ({totalQty11})!";
                            return;
                        }


                        // Add data to dt if batch number is provided
                        if (isInvDcQtyEntered && isActQtyEntered)
                        {
                            DataRow dr = dt.NewRow();
                            dr["PONO"] = poNo;
                            dr["PART_NO"] = POPartNo;
                            dr["PART_NAME"] = POPartName;
                            dr["INPART_NO"] = DCINPARTNO;
                            dr["INPARTNO"] = oppartId;
                            dr["INPARTNAME"] = oppartName;
                            dr["INV_DC_QTY"] = invDcQty;
                            dr["ACTUAL_QTY"] = actQty;
                            dr["DELIVERED_QTY"] = txtpoqty.Text;
                            dr["BAL_QTY"] = txtpobalqty.Text;
                            dr["RATE"] = rate;
                            dr["INPUT_QTY"] = txtinputqty.Text;
                            dr["CHANGEINPUT_QTY"] = txtinputqtychange.Text;
                            dr["BATCH NO"] = txtbatchno.Text.ToUpper();
                            dr["SGST_PER"] = sgst;
                            dr["CGST_PER"] = cgst;
                            dr["IGST_PER"] = igst;
                            dr["TOTAL_AMOUNT"] = totalAmount;
                            dr["QTY"] = txtpoqtys.Text;
                            dr["TOTBALQTY"] = totalQty1;
                            dr["TOTPOBALQTY"] = totalQty11;
                            dr["DCNOO"] = dcNo;
                            dr["TOTBALQTYY"] = TOT;
                            dt.Rows.Add(dr);

                            // Update dtCumulativeQty
                            if (dtCumulativeQty.ContainsKey(oppartId))
                                dtCumulativeQty[oppartId] += actQty;
                            else
                                dtCumulativeQty[oppartId] = actQty;
                        }

                        // Add data to dt1
                            if (isInvDcQtyEntered && isActQtyEntered)
                            {
                            DataRow dr1 = dt1.NewRow();
                            dr1["PONO"] = poNo;
                            dr1["INPARTNO"] = oppartId;
                            dr1["INPARTNAME"] = oppartName;
                            dr1["ACTUAL_QTY"] = actQty;
                            dr1["REJECTED_QTY"] = 0;
                            dr1["REMARKS"] = "";
                            dt1.Rows.Add(dr1);
                        }
                    }
                UpdateUI:
                    // Save DataTables to ViewState
                    ViewState["GridData"] = dt;
                    ViewState["GridData1"] = dt1;

                    // Rebind GridViews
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
                }
            }
            else
            {
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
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

                    // Track cumulative actual quantities per part in dt
                    Dictionary<string, decimal> dtCumulativeQty = new Dictionary<string, decimal>();
                    foreach (DataRow row in dt.Rows)
                    {
                        string partId = row["INPARTNO"].ToString();
                        decimal qty = decimal.TryParse(row["ACTUAL_QTY"].ToString(), out decimal q) ? q : 0;
                        if (dtCumulativeQty.ContainsKey(partId))
                            dtCumulativeQty[partId] += qty;
                        else
                            dtCumulativeQty[partId] = qty;
                    }

                    // Process GridView1 rows to add data
                    foreach (GridViewRow rowS in GridView1.Rows)
                    {
                        // Access TextBox controls in the current row
                        string poNo = rowS.Cells[0].Text.Trim();
                        string POPartNo = rowS.Cells[1].Text.Trim();
                        string POPartName = rowS.Cells[2].Text.Trim();
                        string DCINPARTNO = rowS.Cells[3].Text.Trim();
                        string oppartId = rowS.Cells[4].Text.Trim();
                        string oppartName = rowS.Cells[5].Text.Trim();
                        string dcNo = rowS.Cells[18].Text.Trim();
                        // Retrieve values from the TextBoxes in TemplateFields
                        TextBox txtinvdcqty = (TextBox)rowS.FindControl("txtinvdcqty");
                        TextBox txtactqty = (TextBox)rowS.FindControl("txtactqty");
                        TextBox txtactqty1 = (TextBox)rowS.FindControl("txtPoRate");
                        TextBox txtpoqty = (TextBox)rowS.FindControl("txtPOQty");
                        TextBox txtpobalqty = (TextBox)rowS.FindControl("txtBalQty");
                        TextBox txtinputqty = (TextBox)rowS.FindControl("txtinputqty");
                        TextBox txtinputqtychange = (TextBox)rowS.FindControl("txtinputqtychange");
                        TextBox txtbatchno = (TextBox)rowS.FindControl("txtbatchno");
                        TextBox txtpoqtys = (TextBox)rowS.FindControl("txtpoqtys");

                        // Validate invoice number
                        string query5 = "SELECT COUNT(*) FROM GOODS_RECEIPT WHERE COMPANY_NAME = @compname AND INV_DC_NO = @batchno AND (STATUS != 'CANCEL' or STATUS IS NULL)";
                        using (SqlCommand cmd4 = new SqlCommand(query5, con))
                        {
                            cmd4.Parameters.AddWithValue("@compname", compname.Text);
                            cmd4.Parameters.AddWithValue("@batchno", txtdcinvoiceno.Text);

                            con.Open();
                            int count = (int)cmd4.ExecuteScalar();
                            con.Close();

                            if (count > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Invoice number already exists for this customer.";
                                return;
                            }
                        }
                        // Validate batch number in database
                        string query4 = "SELECT COUNT(*) FROM GOODS_RECEIPT_DETAILS WHERE BATCH_NO = @batchno AND (STATUS != 'CANCEL' or STATUS IS NULL)";
                        using (SqlCommand cmd4 = new SqlCommand(query4, con))
                        {
                            cmd4.Parameters.AddWithValue("@compname", compname.Text);
                            cmd4.Parameters.AddWithValue("@batchno", txtbatchno.Text);

                            con.Open();
                            int count = (int)cmd4.ExecuteScalar();
                            con.Close();

                            if (count > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Batch number already exists for this customer.";
                                goto UpdateUI; // Keep UI visible
                                //return;
                            }
                        }

                        // Validate batch number in dt
                        if (!string.IsNullOrEmpty(txtbatchno.Text))
                        {
                            bool isDuplicate3 = dt.AsEnumerable().Any(row => row["BATCH NO"].ToString() == txtbatchno.Text.ToUpper());
                            if (isDuplicate3)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Batch No is already Found";
                                     goto UpdateUI; // Keep UI visible
                                //return;
                            }
                        }

                        string sgst = rowS.Cells[14].Text.Trim();
                        string cgst = rowS.Cells[15].Text.Trim();
                        string igst = rowS.Cells[16].Text.Trim();

                        //decimal invDcQty = decimal.TryParse(txtinvdcqty?.Text, out decimal dcQty) ? dcQty : 0;
                        //decimal actQty = decimal.TryParse(txtactqty?.Text, out decimal qty) ? qty : 0;
                        //decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                        //decimal rate = actQty1;
                        //decimal totalAmount = actQty * actQty1;

                        //decimal balQtys = decimal.TryParse(txtpoqtys?.Text, out decimal bQtys) ? bQtys : 0; // PO qty
                        //decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0; // Balance qty

                        decimal invDcQty = 0;
                        decimal actQty = 0;
                        bool isInvDcQtyEntered = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out invDcQty) && invDcQty > 0;
                        bool isActQtyEntered = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out actQty) && actQty > 0;

                        decimal actQty1 = decimal.TryParse(txtactqty1?.Text, out decimal qty1) ? qty1 : 0;
                        decimal rate = actQty1;
                        decimal totalAmount = actQty * actQty1; // From Code B
                        decimal balQtys = decimal.TryParse(txtpoqtys?.Text, out decimal bQtys) ? bQtys : 0; // PO qty

                        decimal balQty = decimal.TryParse(txtpobalqty?.Text, out decimal bQty) ? bQty : 0;




                        bool isInvDcQtyFilled = !string.IsNullOrEmpty(txtinvdcqty?.Text) && decimal.TryParse(txtinvdcqty.Text, out decimal invDcQtyValue) && invDcQtyValue > 0;
                        bool isActQtyFilled = !string.IsNullOrEmpty(txtactqty?.Text) && decimal.TryParse(txtactqty.Text, out decimal actQtyValue) && actQtyValue > 0;
                        if ((isInvDcQtyFilled || isActQtyFilled) && string.IsNullOrEmpty(txtbatchno.Text))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Batch number Can't Be Empty.";
                            goto UpdateUI; // Keep UI visible
                        }
                        // Fetch material type
                        string MATTYPE = "";
                        string GRD_qry = "SELECT TOP 1 MATERIAL_TYPE FROM PART_MASTER WHERE PART_NO = @Partno";
                        using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@Partno", oppartId);

                            con.Open();
                            MATTYPE = cmd.ExecuteScalar()?.ToString() ?? "";
                            con.Close();
                        }

                        // Calculate cumulative PO and balance quantities per part
                        Dictionary<string, decimal> poCumulativeQty = new Dictionary<string, decimal>();
                        Dictionary<string, decimal> poCumulativeQty1 = new Dictionary<string, decimal>();

                        foreach (GridViewRow gvrow in GridView1.Rows)
                        {
                            if (gvrow.RowType == DataControlRowType.DataRow)
                            {
                                string poNumber = gvrow.Cells[0].Text.Trim();
                                string partNumber = gvrow.Cells[4].Text.Trim(); // Use INPART NO (oppartId)
                                string key = poNumber + "_" + partNumber;

                                TextBox txtindcqty2 = gvrow.FindControl("txtPOQty") as TextBox;
                                if (txtindcqty2 != null && decimal.TryParse(txtindcqty2.Text.Trim(), out decimal qty11))
                                {
                                    if (poCumulativeQty.ContainsKey(key))
                                        poCumulativeQty[key] += qty11;
                                    else
                                        poCumulativeQty[key] = qty11;
                                }

                                TextBox txtindcqty1 = gvrow.FindControl("txtBalQty") as TextBox;
                                if (txtindcqty1 != null && decimal.TryParse(txtindcqty1.Text.Trim(), out decimal qty111))
                                {
                                    if (poCumulativeQty1.ContainsKey(key))
                                        poCumulativeQty1[key] += qty111;
                                    else
                                        poCumulativeQty1[key] = qty111;
                                }
                            }
                        }

                        // Get cumulative quantities for the current part
                        string currentKey = poNo + "_" + oppartId;
                        decimal totalQty1 = poCumulativeQty.ContainsKey(currentKey) ? poCumulativeQty[currentKey] : 0;
                        decimal totalQty11 = poCumulativeQty1.ContainsKey(currentKey) ? poCumulativeQty1[currentKey] : 0;

                        // Validate total actual quantity using dt only
                        decimal existingQtyInDt = dtCumulativeQty.ContainsKey(oppartId) ? dtCumulativeQty[oppartId] : 0;
                        decimal totalActualQty = existingQtyInDt + actQty;

                        // Debugging: Log quantities for analysis
                        System.Diagnostics.Debug.WriteLine($"Part: {oppartId}, ExistingQtyInDt: {existingQtyInDt}, ActQty: {actQty}, TotalActualQty: {totalActualQty}, TotalQty11: {totalQty1}");

                        if (totalActualQty > totalQty1)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Actual Quantity for Part No: {oppartId} exceeds Balance Quantity ({totalQty1})!";
                            txtactqty.Text = "";
                            txtactqty.BorderColor = System.Drawing.Color.Red;
                            goto UpdateUI; // Keep UI visible
                            //return;
                        }
                        decimal invDcQtyParsed = 0;
                        decimal actQtyParsed = 0;

                        bool isInvDcQtyValid = !string.IsNullOrEmpty(txtinvdcqty?.Text) &&
                                               decimal.TryParse(txtinvdcqty.Text, out invDcQtyParsed) &&
                                               invDcQtyParsed > 0;

                        bool isActQtyValid = !string.IsNullOrEmpty(txtactqty?.Text) &&
                                             decimal.TryParse(txtactqty.Text, out actQtyParsed) &&
                                             actQtyParsed > 0;

                        if ((isInvDcQtyValid || isActQtyValid) && string.IsNullOrEmpty(txtinputqty.Text))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Theoretical QTY is Missing";
                            goto UpdateUI;
                        }

                        if ((isInvDcQtyValid || isActQtyValid) && string.IsNullOrEmpty(txtinputqtychange.Text))
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Theoretical QTY is Missing";
                            goto UpdateUI;
                        }
                        decimal TOT = 0;

                        
                        //totalQty11 = Convert.ToDecimal(txtpobalqty.Text);
                        //TOT = totalQty11 - actQty;



                        
                        bool allBalQtySame = true;
                        decimal? firstBalQty = null;

                        foreach (GridViewRow gvrow in GridView1.Rows)
                        {
                            if (gvrow.RowType == DataControlRowType.DataRow)
                            {
                                TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                                decimal balQty1 = decimal.TryParse(txtBalQty?.Text, out decimal bQty1) ? bQty1 : 0;

                                // Check if all balQty values are the same
                                if (firstBalQty == null)
                                {
                                    firstBalQty = balQty1;
                                }
                                else if (balQty1 != firstBalQty.Value)
                                {
                                    allBalQtySame = false;
                                    break; // no need to check further
                                }
                            }
                        }

                        // Required values
                        //decimal actQty = Convert.ToDecimal(lblActQty.Text); // Or however you retrieve actQty
                        //decimal totalQty11 = Convert.ToDecimal(lblTotalQty11.Text); // Adjust as needed
                        //decimal txtPoBalQtyVal = decimal.TryParse(txtpobalqty.Text, out decimal pBal) ? pBal : 0;

                        if (allBalQtySame)
                        {

                            totalQty11 = Convert.ToDecimal(txtpobalqty.Text);
                            TOT = Convert.ToDecimal(txtpobalqty.Text) - actQty;
                            //Console.WriteLine("✅ All balQty values are the same.");
                        }
                        else
                        {
                            HashSet<decimal> uniqueQuantities = new HashSet<decimal>();

                            foreach (GridViewRow gvrow in GridView1.Rows)
                            {
                                if (gvrow.RowType == DataControlRowType.DataRow)
                                {
                                    TextBox txtBalQty = gvrow.FindControl("txtBalQty") as TextBox;
                                    if (decimal.TryParse(txtBalQty?.Text, out decimal balQty1))
                                    {
                                        uniqueQuantities.Add(balQty1);
                                    }
                                }
                            }

                            decimal totalUniqueQty = uniqueQuantities.Sum();

                            totalQty11 = totalUniqueQty;


                            TOT = totalQty11 - actQty;
                            //Console.WriteLine("❌ balQty values differ across rows.");
                        }

                        string targetPartNo = oppartId;

                        decimal totalQtyss = 0;

                        foreach (GridViewRow row in adddetails.Rows)
                        {
                            TextBox TOTQAC = row.FindControl("txtactualqty") as TextBox;
                            TextBox partnoss = row.FindControl("txtoppartno") as TextBox;

                            if (TOTQAC != null && partnoss != null)
                            {
                                string partNo = partnoss.Text.Trim();

                                if (partNo.Equals(targetPartNo, StringComparison.OrdinalIgnoreCase))
                                {
                                    if (decimal.TryParse(TOTQAC.Text.Trim(), out decimal parsedValue))
                                    {
                                        totalQtyss += parsedValue;
                                    }
                                }
                            }
                        }

                        decimal balqtyss = totalQtyss + actQty;

                        if (balqtyss > totalQty11)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = $"Actual Quantity for Part No: {oppartId} exceeds Balance Quantity ({totalQty11})!";
                            return;
                        }


                        // Add data to dt if batch number is provided
                        if (isInvDcQtyEntered && isActQtyEntered)
                        {
                            DataRow dr = dt.NewRow();
                            dr["PONO"] = poNo;
                            dr["PART_NO"] = POPartNo;
                            dr["PART_NAME"] = POPartName;
                            dr["INPART_NO"] = DCINPARTNO;
                            dr["INPARTNO"] = oppartId;
                            dr["INPARTNAME"] = oppartName;
                            dr["INV_DC_QTY"] = invDcQty;
                            dr["ACTUAL_QTY"] = actQty;
                            dr["DELIVERED_QTY"] = txtpoqty.Text;
                            dr["BAL_QTY"] = txtpobalqty.Text;
                            dr["RATE"] = rate;
                            dr["INPUT_QTY"] = txtinputqty.Text;
                            dr["CHANGEINPUT_QTY"] = txtinputqtychange.Text;
                            dr["BATCH NO"] = txtbatchno.Text.ToUpper();
                            dr["SGST_PER"] = sgst;
                            dr["CGST_PER"] = cgst;
                            dr["IGST_PER"] = igst;
                            dr["TOTAL_AMOUNT"] = totalAmount;
                            dr["QTY"] = txtpoqtys.Text;
                            dr["TOTBALQTY"] = totalQty1;
                            dr["TOTPOBALQTY"] = totalQty11;
                            dr["DCNOO"] = dcNo;
                            dr["TOTBALQTYY"] = TOT;
                            dt.Rows.Add(dr);

                            // Update dtCumulativeQty
                            if (dtCumulativeQty.ContainsKey(oppartId))
                                dtCumulativeQty[oppartId] += actQty;
                            else
                                dtCumulativeQty[oppartId] = actQty;
                        }

                        // Add data to dt1
                        if (isInvDcQtyEntered && isActQtyEntered)
                        {
                            DataRow dr1 = dt1.NewRow();
                            dr1["PONO"] = poNo;
                            dr1["INPARTNO"] = oppartId;
                            dr1["INPARTNAME"] = oppartName;
                            dr1["ACTUAL_QTY"] = actQty;
                            dr1["REJECTED_QTY"] = 0;
                            dr1["REMARKS"] = "";
                            dt1.Rows.Add(dr1);
                        }
                    }
                UpdateUI:
                    // Save DataTables to ViewState
                    ViewState["GridData"] = dt;
                    ViewState["GridData1"] = dt1;

                    // Rebind GridViews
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
                }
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
            dt.Columns.Add("PONO", typeof(string));
            dt.Columns.Add("PART_NO", typeof(string));
            dt.Columns.Add("PART_NAME", typeof(string));
            dt.Columns.Add("INPART_NO", typeof(string));
            dt.Columns.Add("INPARTNO", typeof(string));
            dt.Columns.Add("INPARTNAME", typeof(string));
            dt.Columns.Add("INV_DC_QTY", typeof(decimal));
            dt.Columns.Add("ACTUAL_QTY", typeof(decimal));
            dt.Columns.Add("DELIVERED_QTY", typeof(string));
            dt.Columns.Add("BAL_QTY", typeof(string));
            dt.Columns.Add("RATE", typeof(decimal));
            dt.Columns.Add("INPUT_QTY", typeof(string));

            dt.Columns.Add("CHANGEINPUT_QTY", typeof(string));

         
            dt.Columns.Add("BATCH NO", typeof(string));
            dt.Columns.Add("SGST_PER", typeof(decimal));
            dt.Columns.Add("CGST_PER", typeof(decimal));
            dt.Columns.Add("IGST_PER", typeof(decimal));
            dt.Columns.Add("TOTAL_AMOUNT", typeof(decimal));
            dt.Columns.Add("QTY", typeof(decimal));
            dt.Columns.Add("TOTBALQTY", typeof(decimal));
            dt.Columns.Add("TOTPOBALQTY", typeof(decimal));
            dt.Columns.Add("DCNOO", typeof(string));
            dt.Columns.Add("TOTBALQTYY", typeof(string));

            return dt;
        }
        private DataTable CreateDataTable1()
        {
            // Create a new DataTable
            DataTable dt1 = new DataTable();

            // Define the columns in the DataTable to match your GridView
            dt1.Columns.Add("SNo", typeof(int));               // Serial Number
            dt1.Columns.Add("PONO", typeof(string));          // PO Number
            dt1.Columns.Add("INPARTNO", typeof(string));     // Part No
            dt1.Columns.Add("INPARTNAME", typeof(string));   // Part Name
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


            public string Dcpartno { get; set; }
            public string OPPARTNO { get; set; }
            public string OPPARTNAME { get; set; }
           

            public string InvoiceQuantity { get; set; }
            public string ActualQuantity { get; set; }
            public string POQuantity { get; set; }
            public string POBalQuantity { get; set; }
            public string InputQuantity { get; set; }
            public string ChangeInputQuantity { get; set; }
            public string Rate { get; set; }
            //public string MCNumber { get; set; }
            //public string MillCode { get; set; }
            public string BatchNo { get; set; }
            public string SGST { get; set; }
            public string CGST { get; set; }
            public string IGST { get; set; }
            public string TotalAmount { get; set; }
            public string QTY { get; set; }


            public string Totalbalqty { get; set; }

            public string TotalPObalqty { get; set; }

            public string TOTBALQTYY { get; set; }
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

                    PartName = ((TextBox)row.FindControl("txtponame")).Text,
                    Dcpartno = ((TextBox)row.FindControl("txtdcpartno")).Text,
                    OPPARTNO = ((TextBox)row.FindControl("txtoppartno")).Text,
                    OPPARTNAME = ((TextBox)row.FindControl("txtoppartname")).Text,                 



                    InvoiceQuantity = ((TextBox)row.FindControl("txtindcqty")).Text,
                    ActualQuantity = ((TextBox)row.FindControl("txtactualqty")).Text,
                    POQuantity = ((TextBox)row.FindControl("txtpoqty")).Text,
                    POBalQuantity = ((TextBox)row.FindControl("txtpobalqty")).Text,
                    InputQuantity = ((TextBox)row.FindControl("txtinputqtys")).Text,
                    ChangeInputQuantity = ((TextBox)row.FindControl("txtchangeinputqtys")).Text,
                    Rate = ((TextBox)row.FindControl("txtrate")).Text,
                    //MCNumber = ((TextBox)row.FindControl("txtmcno")).Text,
                    //MillCode = ((TextBox)row.FindControl("txtmillcode")).Text,
                    BatchNo = ((TextBox)row.FindControl("txtbatchno")).Text,
                    SGST = ((TextBox)row.FindControl("txtsgst")).Text,
                    CGST = ((TextBox)row.FindControl("txtcgst")).Text,
                    IGST = ((TextBox)row.FindControl("txtigst")).Text,
                    TotalAmount = ((TextBox)row.FindControl("txttotalamt")).Text,
                   QTY = ((TextBox)row.FindControl("txtpoqty")).Text,
                    Totalbalqty = ((TextBox)row.FindControl("txttotalbalqty")).Text,
                         TotalPObalqty = ((TextBox)row.FindControl("txttotbalqty")).Text,
                         TOTBALQTYY = ((TextBox)row.FindControl("txtbaltott")).Text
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


                            decimal sgst = Convert.ToDecimal(item.SGST);
                            decimal cgst = Convert.ToDecimal(item.CGST);
                            decimal igst = Convert.ToDecimal(item.IGST);
                            price = Convert.ToDecimal(item.TotalAmount);

                            sgstamt = (price * sgst / 100).ToString("0.00");
                            cgstamt = (price * cgst / 100).ToString("0.00");
                            igstamt = (price * igst / 100).ToString("0.00");


                            string query1 = "INSERT INTO GOODS_RECEIPT_DETAILS (GE_NO,GE_DATE,GR_NO,GR_DATE,PO_NO,PART_NO,PART_NAME,INV_DCQTY,ACTUAL_QTY,RATE,MC_NO,MILL_CODE,BATCH_NO,SGST_PER,CGST_PER,IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE,TOTAL_AMT,USERSTAMP,TIMESTAMP,INPUTQTY,CHANGEINPUTQTY,COMP_NAME,INPARTNO,INPARTNAME,DC_NO,DCPARTNO) VALUES (@GENumber, @Timestamp, @GRNumber, @Timestamp, @PONumber, @PartNumber, @PartName, @InvoiceQty, @ActualQty, @Rate, @MCNumber, @MillCode, @BatchNo, @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp,@INPUTQTY,@CHANGEINPUTQTY,@compname,@INPARTNO,@INPARTNAME,@dcno,@dcpartno)";

                            using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            {
                                cmd1.Parameters.AddWithValue("@GENumber", nextGENumber);
                                cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                //cmd1.Parameters.AddWithValue("@PONumber", item.PONumber);
                                //cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);

                                cmd1.Parameters.AddWithValue("@PONumber", item.PONumber);
                                cmd1.Parameters.AddWithValue("@PartNumber", item.OPPARTNO);
                                cmd1.Parameters.AddWithValue("@PartName", item.OPPARTNAME);
                                cmd1.Parameters.AddWithValue("@InvoiceQty", item.InvoiceQuantity);
                                cmd1.Parameters.AddWithValue("@ActualQty", item.ActualQuantity);
                                cmd1.Parameters.AddWithValue("@Rate", item.Rate);
                                cmd1.Parameters.AddWithValue("@MCNumber", "0");
                                cmd1.Parameters.AddWithValue("@MillCode", "0");
                                cmd1.Parameters.AddWithValue("@BatchNo", item.BatchNo);
                                cmd1.Parameters.AddWithValue("@SGST", sgst);
                                cmd1.Parameters.AddWithValue("@CGST", cgst);
                                cmd1.Parameters.AddWithValue("@IGST", igst);
                                cmd1.Parameters.AddWithValue("@SGSTAmt", sgstamt);
                                cmd1.Parameters.AddWithValue("@CGSTAmt", cgstamt);
                                cmd1.Parameters.AddWithValue("@IGSTAmt", igstamt);
                                cmd1.Parameters.AddWithValue("@TotalAmt", item.TotalAmount);
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                cmd1.Parameters.AddWithValue("@INPUTQTY", item.InputQuantity);
                                cmd1.Parameters.AddWithValue("@CHANGEINPUTQTY", item.ChangeInputQuantity);
                                cmd1.Parameters.AddWithValue("@compname", compname.Text.Trim());
                                cmd1.Parameters.AddWithValue("@INPARTNO", item.OPPARTNO);
                                cmd1.Parameters.AddWithValue("@INPARTNAME", item.OPPARTNAME);
                                cmd1.Parameters.AddWithValue("@dcno", DC.SelectedItem.ToString());
                                cmd1.Parameters.AddWithValue("@dcpartno", item.Dcpartno);
                                cmd1.ExecuteNonQuery();
                            }

                            decimal stockqty = 0, invqty = 0, actqtys = 0, TheKGS = 0, totqty = 0; decimal qtykg = 0; decimal inputqty = 0; decimal totinputqty = 0; String mattype = "";
                            string part = "SELECT * FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(part, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.OPPARTNO);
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


                            string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(stockpart, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", item.OPPARTNO);
                                    con.Open();
                                    SqlDataReader rdr = cmd.ExecuteReader(); if (rdr.Read())
                                    {

                                        stockqty = rdr["QTY"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY"].ToString())
                          ? Convert.ToDecimal(rdr["QTY"]) : 0;

                                        qtykg = rdr["QTY_KG"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY_KG"].ToString())
                                                ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;


                                        actqtys = Convert.ToDecimal(item.ActualQuantity);  // INV/DC QTY(KG)
                                        invqty = Convert.ToDecimal(item.InvoiceQuantity); //INV / DC QTY(NO)
                                        inputqty = Convert.ToDecimal(item.InputQuantity);  // Theoretical QTY(NOS)
                                        TheKGS = Convert.ToDecimal(item.ChangeInputQuantity); // Theoretical QTY(KGS)



                                        if (mattype == "SHEET")
                                        {
                                            totinputqty = qtykg + TheKGS; //KG
                                            totqty = stockqty + invqty;  //NO
                                        }
                                        else
                                        {
                                            totinputqty = qtykg + actqtys; //KG
                                            totqty = stockqty + invqty;  //NO
                                        }


                                        string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG = @totQty WHERE PART_ID = @PartNo";
                                        using (SqlConnection _con = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                            {
                                                _cmd.Parameters.AddWithValue("@PartNo", item.OPPARTNO);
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
                                        inputqty = Convert.ToDecimal(item.InputQuantity);  // Theoretical QTY(NOS)
                                        TheKGS = Convert.ToDecimal(item.ChangeInputQuantity); // Theoretical QTY(KGS)

                                        if (mattype == "COIL")
                                        {
                                            totinputqty = qtykg + actqtys; //KG
                                            totqty = stockqty + invqty;  //NO

                                        }
                                        else
                                        {
                                            totinputqty = qtykg + TheKGS; //KG
                                            totqty = stockqty + invqty;  //NO
                                        }
                                        string insertqry = "INSERT INTO STOCK (PART_ID,QTY,F_STATUS,F_USER_STAMP,F_TIME_STAMP,QTY_KG) VALUES (@PartNo,@Qty,@Status,@Userstamp,@Timestamp,@totQty)";
                                        using (SqlConnection _con = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd = new SqlCommand(insertqry, _con))
                                            {
                                                _cmd.Parameters.AddWithValue("@PartNo", item.OPPARTNO);
                                                _cmd.Parameters.AddWithValue("@Qty", totqty);
                                                _cmd.Parameters.AddWithValue("@totQty", totinputqty);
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

                            actqtys = Convert.ToDecimal(item.ActualQuantity);  // INV/DC QTY(KG)
                            invqty = Convert.ToDecimal(item.InvoiceQuantity); //INV / DC QTY(NO)
                            inputqty = Convert.ToDecimal(item.InputQuantity);  // Theoretical QTY(NOS)
                            TheKGS = Convert.ToDecimal(item.ChangeInputQuantity); // Theoretical QTY(KGS)

                            if (mattype == "COIL")
                            {
                                totinputqty = actqtys; //KG
                                totqty = invqty;  //NO
                            }
                            else
                            {
                                totinputqty = TheKGS; //KG
                                totqty = invqty;  //NO
                            }
                            string Store_qry = "INSERT INTO STORE_TRANSACTION (GR_NO,STORE_NAME, PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP,BATCH_NO,STATUS,QTYKGS) VALUES (@GRNumber,@Store, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp,@batch,@status,@QtyINKG)";
                            using (SqlConnection _con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd1 = new SqlCommand(Store_qry, _con))
                                {
                                    cmd1.Parameters.AddWithValue("@GRNumber", nextGRNumber);
                                    cmd1.Parameters.AddWithValue("@Store", ddlStore.SelectedValue);
                                    //cmd1.Parameters.AddWithValue("@PartNumber", item.PartNumber);
                                    //cmd1.Parameters.AddWithValue("@PartName", item.PartName);

                                    cmd1.Parameters.AddWithValue("@PartNumber", item.OPPARTNO);
                                    cmd1.Parameters.AddWithValue("@PartName", item.OPPARTNAME);
                                    cmd1.Parameters.AddWithValue("@Qty", totqty);
                                    cmd1.Parameters.AddWithValue("@QtyINKG", totinputqty);
                                    cmd1.Parameters.AddWithValue("@batch", item.BatchNo);
                                    cmd1.Parameters.AddWithValue("@status", "OPEN");
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    _con.Open();
                                    cmd1.ExecuteNonQuery();
                                    _con.Close();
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



                        // Group data by PartNumber and sum the quantities po qty 
                        var groupedData = firstGridData
                            .GroupBy(x => x.PartNumber)
                            .Select(g => new
                            {
                                PartNumber = g.Key,
                                PONumber = g.First().PONumber, // Assuming PONumber is same for the group
                                POQTY = g.First().QTY,
                                //POBalQuantity = g.First().POBalQuantity, // Assuming same PO balance
                                //POBalQuantity1 = g.Sum(x => Convert.ToDecimal(x.POBalQuantity)),
                                POBalQuantity1 = g.First().POBalQuantity, // Assuming same PO balance   
                                POBalQuantity2 = g.First().Totalbalqty, // Assuming same PO balance
                                POBalQuantity3 = g.First().TotalPObalqty, // Assuming same PO balance    
                                TotalInvoiceQty = g.Sum(x => Convert.ToDecimal(x.InvoiceQuantity)),
                                TotalCoilQty = g.Sum(x => Convert.ToDecimal(x.ActualQuantity)),
                                Totalipqty = g.Sum(x => Convert.ToDecimal(x.InputQuantity))
                            }).ToList();

                        // 
                        
                        //foreach (var item in groupedData)
                        //{
                        //    decimal balcoil = 0;
                        //    if (item.POBalQuantity2 == item.POBalQuantity3)
                        //    {
                        //        //decimal balsheet = Convert.ToDecimal(item.POBalQuantity2) - item.TotalInvoiceQty;
                        //        balcoil = Convert.ToDecimal(item.POBalQuantity2) - item.TotalCoilQty;
                        //    }
                        //    else
                        //    {
                        //        balcoil = Convert.ToDecimal(item.POBalQuantity1) - item.TotalCoilQty;
                        //    }



                        //    string updqry = "UPDATE PURCHASE_ORDERDETAILS SET PO_BALQTY = @Qty WHERE PO_PART_NO = @PartNo AND PO_NO = @PONumber";

                        //    using (SqlConnection _con = new SqlConnection(connectionString))
                        //    {
                        //        using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                        //        {
                        //            _cmd.Parameters.AddWithValue("@PartNo", item.PartNumber);
                        //            //_cmd.Parameters.AddWithValue("@Qty", mattype == "SHEET" ? balsheet : balcoil);
                        //            _cmd.Parameters.AddWithValue("@Qty", balcoil);
                        //            _cmd.Parameters.AddWithValue("@PONumber", item.PONumber);
                        //            _con.Open();
                        //            _cmd.ExecuteNonQuery();
                        //        }
                        //    }
                        //}




                        // Group data by PartNumber and sum the quantities dc 
                        var groupedData1 = firstGridData
                            .GroupBy(x => x.Dcpartno)
                            .Select(g => new
                            {
                                Dcpartno = g.Key,
                                PONumber = g.First().PONumber, // Assuming PONumber is same for the group
                                POQTY = g.First().QTY,
                                POBalQuantity1 = g.First().POBalQuantity, // Assuming same PO balance   
                                POBalQuantity2 = g.First().Totalbalqty, // Assuming same PO balance
                                POBalQuantity3 = g.First().TotalPObalqty, // Assuming same PO balance    
                                TotalInvoiceQty = g.Sum(x => Convert.ToDecimal(x.InvoiceQuantity)),
                                TotalCoilQty = g.Sum(x => Convert.ToDecimal(x.ActualQuantity)),
                                Totalipqty = g.Sum(x => Convert.ToDecimal(x.InputQuantity))
                            }).ToList();

                        Dictionary<string, string> materialTypeDict1 = new Dictionary<string, string>();

                        // Fetch MATERIAL_TYPE for all PartNumbers in one query
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            string query = "SELECT PART_ID, MATERIAL_TYPE FROM PART_MASTER WHERE PART_ID IN (" +
                                           string.Join(",", groupedData.Select(g => $"'{g.PartNumber}'")) + ")";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                con.Open();
                                using (SqlDataReader rdr = cmd.ExecuteReader())
                                {
                                    while (rdr.Read())
                                    {
                                        materialTypeDict1[rdr["PART_ID"].ToString()] = rdr["MATERIAL_TYPE"].ToString();
                                    }
                                }
                            }
                        }


                        decimal balcoil = 0;
                        foreach (var item in groupedData1)
                        {
                            //if (item.POBalQuantity2 == item.POBalQuantity3)
                            //{
                            //    balsheet = Convert.ToDecimal(item.POBalQuantity2) - item.TotalInvoiceQty;
                            //    balcoil = Convert.ToDecimal(item.POBalQuantity2) - item.TotalCoilQty;
                            //}
                            //else
                            //{
                            //    balcoil = Convert.ToDecimal(item.POBalQuantity1) - item.TotalCoilQty;
                            //}

                          
                                balcoil = Convert.ToDecimal(item.POBalQuantity3) - item.TotalCoilQty;
                           




                            //int rowIndex = 1;

                            //foreach (var item in groupedData1)
                            //{
                            //    decimal balcoil = 0;
                            //    string scenario = "";

                            //    // Scenario 1: All three quantities are equal
                            //    if (item.POBalQuantity1 == item.POBalQuantity2 && item.POBalQuantity2 == item.POBalQuantity3)
                            //    {
                            //        balcoil = Convert.ToDecimal(item.POBalQuantity2) - item.TotalCoilQty;
                            //        scenario = "Scenario 1: All equal";
                            //    }
                            //    // Scenario 2: Only POBalQuantity2 and POBalQuantity3 are equal
                            //    else if (item.POBalQuantity2 == item.POBalQuantity3)
                            //    {
                            //        balcoil = Convert.ToDecimal(item.POBalQuantity2) - item.TotalCoilQty;
                            //        scenario = "Scenario 2: 2 and 3 equal";
                            //    }
                            //    // Scenario 3: None are equal, fallback to POBalQuantity1
                            //    else
                            //    {
                            //        balcoil = Convert.ToDecimal(item.POBalQuantity1) - item.TotalCoilQty;
                            //        scenario = "Scenario 3: Fallback to 1";
                            //    }

                            string mattype = materialTypeDict1.ContainsKey(item.Dcpartno) ? materialTypeDict1[item.Dcpartno] : "";

                            string updqry = "UPDATE DC_DETAILS SET BAL_QTY = @Qty WHERE INPART_NO = @PartNo AND PONO = @PONumber";

                            using (SqlConnection _con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                {
                                    _cmd.Parameters.AddWithValue("@PartNo", item.Dcpartno);
                                    //_cmd.Parameters.AddWithValue("@Qty", mattype == "SHEET" ? balsheet : balcoil);
                                    _cmd.Parameters.AddWithValue("@Qty", balcoil);
                                    _cmd.Parameters.AddWithValue("@PONumber", item.PONumber);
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
                                    cmd2.Parameters.AddWithValue("@type", "RM");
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
                        ddlcomidname.Text = "";
                        txtponumber.Text = "";
                        if (ddlPartno_name.Items.Count > 0)
                            ddlPartno_name.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")
                        if (DropDownList1.Items.Count > 0)
                            DropDownList1.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")
                        if (DC.Items.Count > 0)
                            DC.SelectedIndex = 0; // Reset to first item (like "-- Select Part --")
                        // Clear the checkbox and DC
                        cbqtychk.Checked = false;  // Uncheck the checkbox
                        ddlStore.SelectedIndex = 0;  // Reset dropdown to "Select Store"

                        // Clear/Add button: Disable the Add button after saving
                        Add.Visible = false; // Disable the button
                        clear.Visible = false; // Disable the button
                        ddlStore.Visible = false;
                        Save.Visible = false;
                        StoreSection.Visible = false;
                        qualitySection.Visible = false;
                        ddlcomidname.Enabled = true;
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
                        throw ex;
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

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            //Add.Visible = true;
            //clear.Visible = true;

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
            



            string potype = "VENDOR";
            string potype1 = "VENDOR";
            //string query = "SELECT PO_NO, PO_PART_NO, PO_TYPE, PO_PART_NAME, PO_QTY, PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE=@POtype OR PO_TYPE=@POtype1)";
            //string query = "SELECT  (PO_PART_NO  + ' | ' + PO_PART_NAME) as Part_No_Name  FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND (PO_TYPE=@POtype OR PO_TYPE=@POtype1)";

            string query = "SELECT DC_NO  FROM [DC] WHERE PO_NO = @PONumber AND PO_TYPE = 'RM' AND PR_TYPE = 'JOBWORK'";

            //string query = "SELECT (PO_PART_NO  + ' | ' + PO_PART_NAME) as Part_No_Name  FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PONumber AND(PO_TYPE = 'RM') AND EXISTS(SELECT 1 FROM PR WHERE PR.PR_NO = PURCHASE_ORDERDETAILS.PR_NO AND PR.PR_NO IS NOT NULL AND(PR.PR_TYPE = 'JOBWORK'))";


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
                            DC.Visible = true;
                            DC.DataSource = dt;
                            DC.DataTextField = "DC_NO"; // Display Name
                            DC.DataValueField = "DC_NO";  // Hidden Value
                            DC.DataBind();

                            DC.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select DC", "0"));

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


        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string grno = Convert.ToString(e.CommandArgument);

            Template(grno.ToString().Trim());

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }
        //public void Template(string grno)
        //{
        //    try
        //    {
        //        DataSet dsReport = new DataSet();
        //        DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

        //        // Define columns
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
        //        InvoiceTable.Columns.Add(new DataColumn("TIN_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("CST_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("TNGST_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("bar_code_image1", typeof(System.Byte[])));

        //        dsReport.Tables.Add(InvoiceTable);

        //        // Fetch data from database
        //        string qry = $"SELECT COMPANY_NAME, INV_DC_NO, INV_DC_DATE FROM GOODS_RECEIPT WHERE GR_NO = '{grno}'";
        //        SqlDataReader rdr = executeQuery(qry);
        //        string companyName = "", invDcNo = "", invDcDate = "";

        //        if (rdr.Read())
        //        {
        //            companyName = rdr["COMPANY_NAME"].ToString();
        //            invDcNo = rdr["INV_DC_NO"].ToString();
        //            invDcDate = Convert.ToDateTime(rdr["INV_DC_DATE"]).ToString("dd-MM-yyyy");
        //        }
        //        rdr.Close();

        //        // Fetch multiple part numbers for GR_NO
        //        string qry1 = $"SELECT GR_NO, GR_DATE, PART_NO, PART_NAME, ACTUAL_QTY, MC_NO, MILL_CODE, BATCH_NO, DC_NO, TIMESTAMP FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = '{grno}'";
        //        SqlDataReader rdr1 = executeQuery(qry1);

        //        while (rdr1.Read())
        //        {
        //            DataRow dr = InvoiceTable.NewRow();

        //            dr["INV_NO_1"] = rdr1["GR_NO"].ToString();
        //            dr["INV_NO_2"] = Convert.ToDateTime(rdr1["GR_DATE"]).ToString("dd-MM-yyyy");
        //            dr["INV_NO_3"] = companyName;
        //            dr["INV_NO_4"] = rdr1["PART_NO"].ToString();
        //            dr["INVOICE_DATE"] = rdr1["PART_NAME"].ToString();
        //            dr["COMP_NAME"] = rdr1["ACTUAL_QTY"].ToString();
        //            dr["COMP_ID"] = rdr1["MC_NO"].ToString();
        //            dr["COMP_ADDR"] = rdr1["MILL_CODE"].ToString();
        //            dr["PO_NO"] = rdr1["BATCH_NO"].ToString();
        //            dr["ECC_NO"] = invDcNo;
        //            dr["RANGE_OFF"] = invDcDate;
        //            dr["DIVISION_OFF"] = rdr1["DC_NO"].ToString();
        //            dr["AMORTISATIONCOST10"] = Convert.ToDateTime(rdr1["TIMESTAMP"]).ToString("dd-MM-yyyy");

        //            InvoiceTable.Rows.Add(dr);
        //        }
        //        rdr1.Close();





        //        // Ensure reports folder exists
        //        string reportsPath = Server.MapPath("~/Rep/");
        //        if (!Directory.Exists(reportsPath))
        //        {
        //            Directory.CreateDirectory(reportsPath);
        //        }

        //        List<string> pdfUrls = new List<string>();

        //        // Generate separate RDLC reports for each row in InvoiceTable
        //        foreach (DataRow dr in InvoiceTable.Rows)
        //        {
        //            DataSet dsPrint = new DataSet();
        //            DataTable dtPrint = InvoiceTable.Clone(); // Clone table structure
        //            dtPrint.ImportRow(dr); // Add only the current row
        //            dsPrint.Tables.Add(dtPrint);

        //            using (LocalReport localReport = new LocalReport())
        //            {
        //                string reportPath = Server.MapPath("~/Account/GR.rdlc");
        //                localReport.ReportPath = reportPath;

        //                // Bind only the current record
        //                ReportDataSource datasource = new ReportDataSource("MUL_INV_HMI", dtPrint);
        //                localReport.DataSources.Clear();
        //                localReport.DataSources.Add(datasource);

        //                localReport.Refresh(); // Ensure it processes the new data

        //                // Render as PDF
        //                byte[] bytes = localReport.Render("PDF");
        //                string pdfFilePath = Path.Combine(reportsPath, $"GR_{dr["INV_NO_1"]}_{dr["INV_NO_4"]}.pdf");

        //                File.WriteAllBytes(pdfFilePath, bytes);
        //            }
        //        }


        //        // Generate RDLC Report
        //        //LocalReport localReport = new LocalReport();
        //        //string reportPath = HttpContext.Current.Server.MapPath("~/Account/GR.rdlc");
        //        //localReport.ReportPath = reportPath;

        //        //ReportDataSource datasource = new ReportDataSource("MUL_INV_HMI", dsReport.Tables["MUL_INV_HMI"]);
        //        //localReport.DataSources.Clear();
        //        //localReport.DataSources.Add(datasource);
        //        //localReport.Refresh();

        //        //// Render as PDF
        //        //string mimeType, encoding, fileNameExtension;
        //        //Warning[] warnings;
        //        //string[] streams;
        //        //byte[] pdfBytes = localReport.Render(
        //        //    "PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

        //        //// Send the PDF directly to the browser without saving
        //        //HttpContext.Current.Response.Clear();
        //        //HttpContext.Current.Response.ContentType = "application/pdf";
        //        //HttpContext.Current.Response.AddHeader("Content-Disposition", "inline; filename=GR_Report.pdf");
        //        //HttpContext.Current.Response.BinaryWrite(pdfBytes);
        //        //HttpContext.Current.Response.Flush();
        //        //HttpContext.Current.Response.End();


        //        // Bind the dataset to the RDLC Report
        //        //viewer.ReportPath = "GR.rdlc";
        //        //ReportDataSource datasource = new ReportDataSource("MUL_INV_HMI", this.DsReport.Tables["MUL_INV_HMI"]);

        //        //viewer.DataSources.Clear();
        //        //viewer.DataSources.Add(datasource);

        //        //string path = Server.MapPath("~/Account/GR.rdlc");
        //        //ReportViewer1.ProcessingMode = ProcessingMode.Local;
        //        //ReportViewer1.LocalReport.ReportPath = path;
        //        //ReportViewer1.LocalReport.DataSources.Clear();
        //        //ReportViewer1.LocalReport.DataSources.Add(datasource);


        //    }
        //    catch (Exception ex)
        //    {
        //        LogErrors(ex);
        //    }
        //}

        //public void Template(string grno)
        //{
        //    try
        //    {
        //        DataSet dsReport = new DataSet();
        //        DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

        //        // Define columns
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
        //        InvoiceTable.Columns.Add(new DataColumn("TIN_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("CST_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("TNGST_NO", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
        //        InvoiceTable.Columns.Add(new DataColumn("bar_code_image1", typeof(System.Byte[])));

        //        dsReport.Tables.Add(InvoiceTable);

        //        // Fetch data from database
        //        string qry = $"SELECT COMPANY_NAME, INV_DC_NO, INV_DC_DATE FROM GOODS_RECEIPT WHERE GR_NO = '{grno}'";
        //        SqlDataReader rdr = executeQuery(qry);
        //        string companyName = "", invDcNo = "", invDcDate = "";

        //        if (rdr.Read())
        //        {
        //            companyName = rdr["COMPANY_NAME"].ToString();
        //            invDcNo = rdr["INV_DC_NO"].ToString();
        //            invDcDate = Convert.ToDateTime(rdr["INV_DC_DATE"]).ToString("dd-MM-yyyy");
        //        }
        //        rdr.Close();

        //        // Fetch multiple part numbers for GR_NO
        //        string qry1 = $"SELECT GR_NO, GR_DATE, PART_NO, PART_NAME, ACTUAL_QTY, MC_NO, MILL_CODE, BATCH_NO, DC_NO, TIMESTAMP FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = '{grno}'";
        //        SqlDataReader rdr1 = executeQuery(qry1);

        //        while (rdr1.Read())
        //        {
        //            DataRow dr = InvoiceTable.NewRow();

        //            dr["INV_NO_1"] = rdr1["GR_NO"].ToString();
        //            dr["INV_NO_2"] = Convert.ToDateTime(rdr1["GR_DATE"]).ToString("dd-MM-yyyy");
        //            dr["INV_NO_3"] = companyName;
        //            dr["INV_NO_4"] = rdr1["PART_NO"].ToString();
        //            dr["INVOICE_DATE"] = rdr1["PART_NAME"].ToString();
        //            dr["COMP_NAME"] = rdr1["ACTUAL_QTY"].ToString();
        //            dr["COMP_ID"] = rdr1["MC_NO"].ToString();
        //            dr["COMP_ADDR"] = rdr1["MILL_CODE"].ToString();
        //            dr["PO_NO"] = rdr1["BATCH_NO"].ToString();
        //            dr["ECC_NO"] = invDcNo;
        //            dr["RANGE_OFF"] = invDcDate;
        //            dr["DIVISION_OFF"] = rdr1["DC_NO"].ToString();
        //            dr["AMORTISATIONCOST10"] = Convert.ToDateTime(rdr1["TIMESTAMP"]).ToString("dd-MM-yyyy");

        //            InvoiceTable.Rows.Add(dr);
        //        }
        //        rdr1.Close();

        //        // Ensure reports folder exists
        //        string reportsPath = Server.MapPath("~/Rep/");
        //        if (!Directory.Exists(reportsPath))
        //        {
        //            Directory.CreateDirectory(reportsPath);
        //        }

        //        // Ensure there is data to merge
        //        if (InvoiceTable.Rows.Count == 0)
        //        {
        //            throw new Exception("No data found for merging PDF.");
        //        }


        //        // Create a PDF document for merging
        //        string mergedPdfPath = Path.Combine(reportsPath, "GR_Merged.pdf");

        //        // ✅ Initialize FileStream before using Document
        //        using (FileStream fs = new FileStream(mergedPdfPath, FileMode.Create, FileAccess.Write, FileShare.None))
        //        {
        //            // ✅ Initialize Document before PdfCopy
        //            using (Document document = new Document(PageSize.A4))
        //            {
        //                document.Open();
        //                using (PdfCopy copy = new PdfCopy(document, fs))
        //                {
        //                    document.Open(); // ✅ Ensure document is open before adding pages

        //                    foreach (DataRow dr in InvoiceTable.Rows)
        //                    {
        //                        DataSet dsPrint = new DataSet();
        //                        DataTable dtPrint = InvoiceTable.Clone();
        //                        dtPrint.ImportRow(dr);
        //                        dsPrint.Tables.Add(dtPrint);

        //                        using (LocalReport localReport = new LocalReport())
        //                        {
        //                            string reportPath = Server.MapPath("~/Account/GR.rdlc");

        //                            // ✅ Ensure RDLC file exists
        //                            if (!File.Exists(reportPath))
        //                            {
        //                                throw new FileNotFoundException("RDLC Report file is missing!", reportPath);
        //                            }

        //                            localReport.ReportPath = reportPath;

        //                            ReportDataSource datasource = new ReportDataSource("MUL_INV_HMI", dtPrint);
        //                            localReport.DataSources.Clear();
        //                            localReport.DataSources.Add(datasource);

        //                            localReport.Refresh();

        //                            // Render as PDF
        //                            byte[] bytes = localReport.Render("PDF");

        //                            // ✅ Ensure PDF is generated
        //                            if (bytes == null || bytes.Length == 0)
        //                            {
        //                                throw new Exception("PDF generation failed.");
        //                            }

        //                            using (MemoryStream ms = new MemoryStream(bytes))
        //                            {
        //                                PdfReader reader = new PdfReader(ms);
        //                                for (int i = 1; i <= reader.NumberOfPages; i++)
        //                                {
        //                                    copy.AddPage(copy.GetImportedPage(reader, i));
        //                                }
        //                                reader.Close();
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }


        //        // Send merged PDF to the client for printing
        //        string mergedPdfUrl = ResolveUrl("~/Rep/GR_Merged.pdf");
        //        ClientScript.RegisterStartupScript(this.GetType(), "PrintPDF", $"printPDF('{mergedPdfUrl}');", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogErrors(ex);
        //    }

        //    // List to store PDF URLs for client-side printing
        //    List<string> pdfUrls = new List<string>();

        //    // Generate separate RDLC reports for each row in InvoiceTable
        //    foreach (DataRow dr in InvoiceTable.Rows)
        //    {
        //        DataSet dsPrint = new DataSet();
        //        DataTable dtPrint = InvoiceTable.Clone();
        //        dtPrint.ImportRow(dr);
        //        dsPrint.Tables.Add(dtPrint);

        //        using (LocalReport localReport = new LocalReport())
        //        {
        //            string reportPath = Server.MapPath("~/Account/GR.rdlc");
        //            localReport.ReportPath = reportPath;

        //            ReportDataSource datasource = new ReportDataSource("MUL_INV_HMI", dtPrint);
        //            localReport.DataSources.Clear();
        //            localReport.DataSources.Add(datasource);

        //            localReport.Refresh();

        //            // Render as PDF
        //            byte[] bytes = localReport.Render("PDF");
        //            string pdfFileName = $"GR_{dr["INV_NO_1"]}_{dr["INV_NO_4"]}.pdf";
        //            string pdfFilePath = Path.Combine(reportsPath, pdfFileName);

        //            File.WriteAllBytes(pdfFilePath, bytes);

        //            // Add PDF URL to list
        //            pdfUrls.Add(ResolveUrl("~/Rep/" + pdfFileName));
        //        }
        //    }

        //    // Convert List to JSON and send to JavaScript for printing
        //    string jsonPdfUrls = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(pdfUrls);
        //    ClientScript.RegisterStartupScript(this.GetType(), "PrintAllPDFs", $"printAllPDFs({jsonPdfUrls});", true);
        //}
        //catch (Exception ex)
        //{
        //    LogErrors(ex);
        //}
        //}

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

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox txtPoRate = (TextBox)e.Row.FindControl("txtPoRate");

                // Assuming you store the user role in Session["UserRole"]


                if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
                {
                    txtPoRate.ReadOnly = false;  // Editable for admin
                }
                else
                {
                    txtPoRate.ReadOnly = true;   // Read-only for others
                }
            }
        }
        protected void txtactqty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Identify the row where the event was triggered

                decimal inputqty = 0;
                TextBox txtactqty = (TextBox)sender;
                GridViewRow row = (GridViewRow)txtactqty.NamingContainer;

                // Find the Invoice/DC Qty TextBox within the same row

                string poPartNo = GridView1.DataKeys[row.RowIndex].Value.ToString();

                //TextBox txtinvdcqty = (TextBox)row.FindControl("txtinvdcqty");
                TextBox txtinputqty = (TextBox)row.FindControl("txtinputqty");
                TextBox txtactualqty = (TextBox)row.FindControl("txtactqty");
                //TextBox txtinputqtychange = (TextBox)row.FindControl("txtinputqtychange");
                TextBox txtinputqtychange = (TextBox)row.FindControl("txtinputqtychange");

                String MATTYPE = ""; String RMWEIGHT = ""; String parttype = "";
                string GRD_qry = "SELECT top 1  *   FROM PART_MASTER WHERE  PART_NO = @Partno";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                    {
                        cmd.Parameters.AddWithValue("@Partno", poPartNo);

                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();

                        while (rdr.Read())
                        {
                            MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                            RMWEIGHT = rdr["RM_WEIGHT"].ToString();
                            parttype = rdr["type"].ToString();
                            //SCARBWT = rdr["SCRAP_WEIGHT"].ToString();
                            //YIELD = rdr["YIELD_QUANTITY"].ToString();
                        }
                        rdr.Close();
                    }
                }
                if (!string.IsNullOrEmpty(RMWEIGHT) && decimal.TryParse(txtactualqty.Text, out decimal invQty))
                {
                    if (parttype == "RAW MATERIAL")
                    {
                        if (MATTYPE == "COIL")
                        {
                            //foreach (GridViewRow gvrow in GridView1.Rows)
                            //{
                            //    if ((Convert.ToDecimal((gvrow.Cells[6].FindControl("txtBalQty") as TextBox).Text.ToString()) < Convert.ToDecimal((gvrow.Cells[9].FindControl("txtactqty") as TextBox).Text.ToString())))    // CHECK INVOICE QTY IS MORE THAN PO QTY
                            //    {
                            //        lbalert.Visible = true;
                            //        //lbalert.Text = "Po Quantity is more than  Actual Quantity";
                            //        lbalert.Text = " INV/DC QTY (KGS)  Can't be More Than BAL Qty";

                            //        TextBox qty = gvrow.Cells[9].FindControl("txtactqty") as TextBox;
                            //        qty.Text = "";
                            //        qty.BorderColor = System.Drawing.Color.Red;
                            //        return;
                            //    }
                            //}
                            //txtinputqty.Text = inputqty.ToString();
                            inputqty = (Convert.ToDecimal(invQty));
                            //txtinputqty.Text = Math.Round(inputqty).ToString();

                            //inputqty = (Convert.ToDecimal(RMWEIGHT) * invQty);
                            //txtinputqty.Text = Math.Round(inputqty).ToString();
                            txtinputqtychange.Text = Math.Round(inputqty).ToString();
                        }
                        else
                        {

                            inputqty = (invQty / (Convert.ToDecimal(RMWEIGHT)));
                            txtinputqty.Text = Math.Round(inputqty).ToString();
                            //txtinputqtychange.Text = inputqty.ToString();
                            //txtinputqtychange.Text = Math.Round(inputqty).ToString();
                        }
                    }
                    else
                    {
                        txtinputqty.Text = txtactualqty.Text;
                        //txtinputqtychange.Text = txtactualqty.Text;
                    }
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "RM Weight or Actual Quantity Can't be Empty ";
                }

            }
            catch (Exception ex)

            {
                LogErrors(ex);
            }

        }

        protected void txtinvdcqty_TextChanged(object sender, EventArgs e)
        {

            decimal inputqty = 0;
            TextBox txtactqty = (TextBox)sender;
            GridViewRow row = (GridViewRow)txtactqty.NamingContainer;

            // Find the Invoice/DC Qty TextBox within the same row

            string poPartNo = GridView1.DataKeys[row.RowIndex].Value.ToString();

            //TextBox balqty = (TextBox)row.FindControl("txtqty");
            TextBox txtinvdcqty = (TextBox)row.FindControl("txtinvdcqty");
            TextBox txtinputqty = (TextBox)row.FindControl("txtinputqty");
            //TextBox txtactualqty = (TextBox)row.FindControl("txtactqty");
            TextBox txtinputqtychange = (TextBox)row.FindControl("txtinputqtychange");



            //txtactualqty.Text = txtinvdcqty.Text;

            String MATTYPE = ""; String RMWEIGHT = ""; String parttype = "";
            string GRD_qry = "SELECT top 1  *   FROM PART_MASTER WHERE  PART_NO = @Partno";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                {
                    cmd.Parameters.AddWithValue("@Partno", poPartNo);
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                        RMWEIGHT = rdr["RM_WEIGHT"].ToString();
                        parttype = rdr["type"].ToString();
                        //SCARBWT = rdr["SCRAP_WEIGHT"].ToString();
                        //YIELD = rdr["YIELD_QUANTITY"].ToString();
                    }
                    rdr.Close();
                }
            }
            if (!string.IsNullOrEmpty(RMWEIGHT) && decimal.TryParse(txtinvdcqty.Text, out decimal invQty))
            {
                if (parttype == "RAW MATERIAL")
                {
                    if (MATTYPE == "COIL")
                    {

                        inputqty = (Convert.ToDecimal(invQty));

                        txtinputqty.Text = inputqty.ToString();

                    }
                    else
                    {

                        //foreach (GridViewRow gvrow in GridView1.Rows)
                        //{
                        //    if ((Convert.ToDecimal((gvrow.Cells[6].FindControl("txtBalQty") as TextBox).Text.ToString()) < Convert.ToDecimal((gvrow.Cells[8].FindControl("txtinvdcqty") as TextBox).Text.ToString())))    // CHECK INVOICE QTY IS MORE THAN PO QTY
                        //    {
                        //        lbalert.Visible = true;
                        //        //lbalert.Text = "Po Quantity is more than  Actual Quantity";
                        //        lbalert.Text = " INV/DC QTY (NOS)  Can't be More Than BAL Qty";

                        //        TextBox qty = gvrow.Cells[8].FindControl("txtinvdcqty") as TextBox;
                        //        qty.Text = "";
                        //        qty.BorderColor = System.Drawing.Color.Red;
                        //        return;
                        //    }
                        //}

                        inputqty = (Convert.ToDecimal(RMWEIGHT) * invQty);
                        //txtinputqty.Text = inputqty.ToString();
                        txtinputqtychange.Text = Math.Round(inputqty).ToString();

                    }
                }
                else
                {
                    //txtinputqty.Text = txtactualqty.Text;
                    txtinputqtychange.Text = txtinvdcqty.Text;

                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "RM Weight or Actual Quantity Can't be Empty ";
            }
            //if (txtinputqty != null)
            //{
            //txtinputqty.Text = inputqty.ToString("N2"); // Format to 2 decimal places
            //}
            lbalert.Text = "RM Weight or Actual Quantity Can't be Empty ";
        }


        }
}