using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.ComponentModel.Design;
using System.Data;

namespace IERP.PURCHASE
{
    public partial class DC_REPRINT : System.Web.UI.Page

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


        }

        protected void search_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtdcno.Text))
            {

                string PM = "SELECT * FROM DC_DETAILS WHERE DC_NO = @dcno and (DCSTATUS !='CANCEL' or DCSTATUS IS NULL) ";
                using (SqlConnection con1 = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(PM, con1))
                    {
                        cmd.Parameters.AddWithValue("@dcno", txtdcno.Text);
                        con1.Open();
                        SqlDataReader rdr2 = cmd.ExecuteReader();
                        if (rdr2.Read())
                        {
                            con.Open();
                            SqlCommand cmd1 = new SqlCommand("Select  d.[DC_NO], d.[PO_NO], d.[PR_NO], d.[PO_TYPE], d.[PR_TYPE] , d.[COMPANY_ID],d.[NET_AMT], p.[PO_COMPANYNAME]  From [DC] as d INNER JOIN [PURCHASE_ORDER] as p ON p.[PO_NO] =  d.[PO_NO] where  d.[DC_NO]='" + txtdcno.Text + "' ", con);
                            
                            SqlDataAdapter da = new SqlDataAdapter(cmd1);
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
                        else
                        {
                            lbl_dcerror.Visible = true;
                            lbl_dcerror.Text = " DC NO is Already Cancelled or Not Available";
                        }
                        con1.Close();

                    }
                }
            }


            else
            {

                lbl_dcerror.Visible = true;
                lbl_dcerror.Text = "Please Enter DC NO";
            }
        }
        public string companyid = "";
        protected void Unnamed_Command(object sender, CommandEventArgs e)
        {
            string docno = Convert.ToString(e.CommandArgument);

            string compid_qry = "Select [COMPANY_ID] From [DC] where [DC_NO] = '" + docno + "' ";
            SqlDataReader rdr = Utilities.executeQuery(compid_qry);
            if (rdr.Read())
            {
                companyid = rdr["COMPANY_ID"].ToString();
            }
            rdr.Close();

            Template(docno.ToString().Trim(), companyid.ToString().Trim());

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }
        public void Template(string docno, string compid)
        {
            try
            {
                string[] pc = new string[5];
                //// create a new data set.
                this.DsReport = new System.Data.DataSet();
                //// create a new table with two columns and add the table to the dataset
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
                InvoiceTable.Columns.Add(new DataColumn("PO_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("QTY", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Size", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("HSNCode", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("GrossWgt", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Specification", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("NetWgt", typeof(string)));


                InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RATE", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("TotalTaxableValue", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("TotalCGSTAmout", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalSGSTAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalIGSTAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalInvoiceAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TARIFF_HEAD", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("ECC_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TIN_NO", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("noc", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc1", typeof(string)));

                string fromcompanyname = "";
                string range = "";
                string division = "";
                string commisionerate = "";
                string fromgstin = "";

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
                string InpartPoNo = "";
                string Qty = "";
                string Size = "";
                string HSNCode = "";
                string Rate = "";
                string sgstper = "";
                string cgstper = "";
                string igstper = "";
                string Specification = "";
                string netweight = "";
                string GrossWgt = "";

                string TotalAmount = "";
                string TotalCGSTAmout = "";
                string TotalSGSTAmount = "";
                string TotalIGSTAmount = "";
                string TotalNetAmount = "";
                string ECC_NO = "";
                string TIN_NO = "";
                string DIVISION_OFF = "";
                string TARIFF_HEAD = "";

                string noc = "";
                string noc1 = "";


                this.DsReport.Tables.Add(InvoiceTable);

                string from_qry = "Select [COMP_NAME],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO],[Del_COMP_NAME],[del_add1],[del_add2],[del_add3],[del_add4],[Del_Pincode],[D_GST]  From [CUSTOMER_MASTER] where [COMP_ID] = '" + compid + "' ";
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


                //

                //string SCRABB = "SELECT SUM(CAST(ISSUE_WT AS DECIMAL(10,2))) AS ISSUEWT,SUM(CAST(SCRAP AS DECIMAL(10,2))) AS SCRAP FROM DC_DETAILS WHERE DC_NO = '" + docno + "' ";

                //SqlDataReader dc_rdr1 = Utilities.executeQuery(SCRABB);
                //while (dc_rdr1.Read())
                //{

                //    ECC_NO = dc_rdr1["ISSUEWT"].ToString();
                //    TIN_NO = dc_rdr1["SCRAP"].ToString();                  

                //}
                //dc_rdr1.Close();



                //// Tax Calculation 

                string taxCal_qry = "Select [DC_NO],[CHALLAN_DATE],[TIMESTAMP],[VEHICLE_NO],[TOTAL_AMT],CGST_AMT, SGST_AMT, IGST_AMT, [NET_AMT], [PO_NO]  From [DC] where [DC_NO] = '" + docno + "' ";

                SqlDataReader dc_rdr = Utilities.executeQuery(taxCal_qry);

                while (dc_rdr.Read())
                {
                    ex16 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd HH:mm:ss:fff");

                    ex17 = dc_rdr["DC_NO"].ToString();
                    ex18 = dc_rdr["TIMESTAMP"].ToString();
                    ex20 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd");
                    ex21 = dc_rdr["DC_NO"].ToString();
                    ex22 = dc_rdr["TIMESTAMP"].ToString();
                    ex23 = dc_rdr["PO_NO"].ToString();
                    ex24 = dc_rdr["VEHICLE_NO"].ToString();
                    TotalCGSTAmout = dc_rdr["CGST_AMT"].ToString();
                    TotalSGSTAmount = dc_rdr["SGST_AMT"].ToString();
                    TotalIGSTAmount = dc_rdr["IGST_AMT"].ToString();
                    TotalAmount = dc_rdr["TOTAL_AMT"].ToString();
                    TotalNetAmount = dc_rdr["NET_AMT"].ToString();

                }
                dc_rdr.Close();


                //string calculation = "Select [PART_NO], [INPART_NO],(SELECT TOP 1  PART_NAME FROM PART_MASTER  WHERE PART_NO= INPART_NO ) AS [PART_NAME], ISSUE_WT, [QTY], [UOM], [HSN_CODE], [RATE], [ASS_VALUE], [SGST_PER], [CGST_PER],[IGST_PER],ATTR1,SCRAP,ATTR2,ATTR3 From [DC_Details] where [DC_NO] = '" + docno + "' ";
                string calculation = "SELECT PART_NO,INPART_NO,(SELECT TOP 1 PART_NAME FROM PART_MASTER WHERE PART_NO = D.INPART_NO) AS PART_NAME,ISSUE_WT,QTY,UOM,HSN_CODE,RATE,ASS_VALUE,SGST_PER,CGST_PER,IGST_PER,ATTR1,(SELECT TOP 1 GR_NO FROM STORE_TRANSACTION WHERE BATCH_NO = D.ATTR1 ORDER BY GR_NO DESC) AS GR_NO,(SELECT TOP 1 INV_DC_NO FROM GOODS_RECEIPT WHERE GR_NO = (SELECT TOP 1 GR_NO FROM STORE_TRANSACTION WHERE BATCH_NO = D.ATTR1 ORDER BY GR_NO DESC) ORDER BY INV_DC_NO DESC) AS INV_NO,SCRAP,ATTR2,ATTR3 FROM DC_Details D WHERE DC_NO  = '" + docno + "' ";

                SqlDataReader rdr2 = Utilities.executeQuery(calculation);
                int serialNumber = 1;
                while (rdr2.Read())
                {
                    serialno = serialNumber++;
                    ProductNo = rdr2["PART_NO"].ToString().Trim();
                    Description = rdr2["PART_NAME"].ToString();
                    InpartPoNo = rdr2["INPART_NO"].ToString();
                    //Qty = rdr2["QTY"].ToString().Trim();
                    Qty = rdr2["ISSUE_WT"].ToString().Trim();
                    Size = rdr2["UOM"].ToString().Trim();
                    HSNCode = rdr2["HSN_CODE"].ToString().Trim();
                    Rate = rdr2["RATE"].ToString().Trim();
                    GrossWgt = rdr2["ASS_VALUE"].ToString().Trim();
                    Specification = rdr2["ISSUE_WT"].ToString().Trim();
                    sgstper = rdr2["SGST_PER"].ToString().Trim() + "%";
                    cgstper = rdr2["CGST_PER"].ToString().Trim() + "%";
                    igstper = rdr2["IGST_PER"].ToString().Trim() + "%";
                    netweight = rdr2["SCRAP"].ToString().Trim(); // scrap wt
                    ECC_NO = rdr2["ATTR1"].ToString().Trim(); // batch no
                    TIN_NO = rdr2["ATTR2"].ToString().Trim(); // weight in kg
                    TARIFF_HEAD = rdr2["ATTR3"].ToString().Trim(); // yield wt
                    noc = rdr2["GR_NO"].ToString().Trim();
                    noc1 = rdr2["INV_NO"].ToString().Trim();

                    InvoiceTable.Rows.Add(fromcompanyname.ToString().Trim(), range.ToString().Trim(), division.ToString().Trim(), commisionerate.ToString().Trim(), fromgstin.ToString().Trim(), compname.ToString().Trim(), ex11.ToString().Trim(), ex12.ToString().Trim(), ex14.ToString().Trim(), ex15.ToString().Trim(), ex16.ToString().Trim(), ex17.ToString().Trim(), ex18.ToString().Trim(), ex19.ToString().Trim(), ex20.ToString().Trim(), ex21.ToString().Trim(), ex22.ToString().Trim(), ex23.ToString().Trim(), ex24.ToString().Trim(), serialno.ToString().Trim(), ProductNo.ToString().Trim(), Description.ToString().Trim(), InpartPoNo.ToString().Trim(), Qty.ToString().Trim(), Size.ToString().Trim(), HSNCode.ToString().Trim(), Rate.ToString().Trim(), Specification.ToString().Trim(), netweight.ToString().Trim(), sgstper.ToString().Trim(), cgstper.ToString().Trim(), igstper.ToString().Trim(), GrossWgt.ToString().Trim(), TotalAmount.ToString().Trim(), TotalCGSTAmout.ToString().Trim(), TotalSGSTAmount.ToString().Trim(), TotalIGSTAmount.ToString().Trim(), TotalNetAmount.ToString().Trim(), ECC_NO.ToString().Trim(), TIN_NO.ToString().Trim(), TARIFF_HEAD.ToString().Trim(), noc.ToString().Trim(), noc1.ToString().Trim());
                }
                rdr2.Close();

                ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", this.DsReport.Tables[0].Copy());
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/ServiceDC.rdlc");
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource1);
                ReportViewer1.LocalReport.Refresh();
                byte[] bytes1 = ReportViewer1.LocalReport.Render("PDF");

            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
    }
}