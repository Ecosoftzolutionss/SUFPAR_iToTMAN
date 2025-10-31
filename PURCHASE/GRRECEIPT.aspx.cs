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
using System.Windows.Markup;

namespace IERP.PURCHASE
{
    public partial class GRRECEIPT : System.Web.UI.Page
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
            bind();
        }


        public void bind()
        {
            if (txtponumber.Text != "")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = '" + txtponumber.Text + "' ; ", con);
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
        }


        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            
            string[] args = e.CommandArgument.ToString().Split('|');
            string grno = args[0];  // MATREQ_NO
            string id = args[1];    // id
            Template(grno.ToString().Trim(), id.ToString().Trim());
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
            bind();
        }


        public void Template(string grno, string id)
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
                string qry1 = $"SELECT GR_NO, GR_DATE, PART_NO, PART_NAME, ACTUAL_QTY, MC_NO, MILL_CODE, BATCH_NO, DC_NO, TIMESTAMP FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = '{grno}' and ID={id}";
               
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


        protected void btnsearch_Click1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = '" + txtponumber.Text + "' ; ", con);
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
    }
}