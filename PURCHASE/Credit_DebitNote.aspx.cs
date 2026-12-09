using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HnsInfoLib;
using Microsoft.Reporting.WebForms;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using Label = System.Web.UI.WebControls.Label;
using System.Text.RegularExpressions;
using System.IO;


namespace IERP.PURCHASE
{
    public partial class Credit_DebitNote : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        SqlConnection con_SOMS = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString);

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

            if (!IsPostBack)
            {
                BindReasonDropdown();
                Save.Visible = false;
                HideAllGrids();
                BindHistory();

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }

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
            string permission = arr[81];
            if (permission == "2")
            {

                Save.Visible = true;
          
            }
            else
            {

                Save.Visible = false;
           
            }
        }
        private void BindReasonDropdown()
        {
            ddlPartNoName.Items.Clear();
            ddlPartNoName.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Reason --", ""));
            ddlPartNoName.Items.Add(new System.Web.UI.WebControls.ListItem("Price Difference", "PRICE_DIFF"));
            ddlPartNoName.Items.Add(new System.Web.UI.WebControls.ListItem("Part Rejection", "PART_REJECT"));
        }

        protected void ddlPartNoName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPartNoName.SelectedValue == "PRICE_DIFF")
            {
                // Price Difference logic
            }
            else if (ddlPartNoName.SelectedValue == "PART_REJECT")
            {
                // Part Rejection logic
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            HideAllGrids();
            Label1.Visible = false;   // reset message
            if (!rbSales.Checked && !rbPurchase.Checked)
            {
                Label1.Visible = true;
                Label1.Text = "⚠ Please select Sales or Purchase Invoice";

                return;
            }
            // -------- Invoice Type --------
            if (!rbSales.Checked && !rbPurchase.Checked)
            {
                Label1.Visible = true;
                Label1.Text = "⚠ Please select Sales or Purchase Invoice";

                return;
            }
            // -------- Credit / Debit --------
            else if (!rbCreditNote.Checked && !rbDebitNote.Checked)
            {
                Label1.Visible = true;
                Label1.Text = "⚠ Please select Credit Note or Debit Note";

                return;
            }
            // -------- GRN / Invoice No --------
            else if (string.IsNullOrWhiteSpace(txtGRNINVNO.Text))
            {
                Label1.Visible = true;
                Label1.Text = "⚠ Please enter GRN / Invoice Number";

                return;
            }

            // -------- Reason --------
            else if (ddlPartNoName.SelectedIndex == 0)
            {
                Label1.Visible = true;
                Label1.Text = "⚠ Please select Reason";

                return;
            }

            // ✅ VALID → continue
            Label1.Visible = false;

            string grnno = txtGRNINVNO.Text.Trim();
            string reason = ddlPartNoName.SelectedValue;

            if (rbPurchase.Checked)                        // Purchase Invoice
            {
                bool isGRN = grnno.StartsWith("SUFGRN");

                if (reason == "PRICE_DIFF")
                {
                    pnlPurchasePriceDiff.Visible = true;
                    if (isGRN)
                    {
                        PurchasePriceDifferenceGrid_GrnNo(grnno);
                    }
                    else
                    {
                        PurchasePriceDifferenceGrid_InvoiceNo(grnno);
                    }
                    pnlPurchasePartReject.Visible = false;
                    pnlSalesPriceDiff.Visible = false;
                    pnlSalesPartReject.Visible = false;
                }
                else
                {
                    pnlPurchasePartReject.Visible = true;
                    if (isGRN)
                    {
                        PurchasePartRejectionGrid_GrnNo(grnno);
                    }
                    else
                    {
                        PurchasePartRejectionGrid_InvoiceNo(grnno);
                    }
                    pnlPurchasePriceDiff.Visible = false;
                    pnlSalesPriceDiff.Visible = false;
                    pnlSalesPartReject.Visible = false;
                }
            }
            else                                        // Sales Invoice
            {
                if (reason == "PRICE_DIFF")
                {
                    pnlSalesPriceDiff.Visible = true;
                    SalesBindPriceDiffGrid(grnno);
                    pnlPurchasePriceDiff.Visible = false;
                    pnlPurchasePartReject.Visible = false;
                    pnlSalesPartReject.Visible = false;
                }
                else
                {
                    pnlSalesPartReject.Visible = true;
                    SalesBindPartRejectionGrid(grnno);
                    pnlPurchasePriceDiff.Visible = false;
                    pnlPurchasePartReject.Visible = false;
                    pnlSalesPriceDiff.Visible = false;
                }
            }

            ToggleSaveButton();
            BindHistory();
        }
        private void PurchasePriceDifferenceGrid_GrnNo(string grnno)
        {
            try
            {
                string qry = @"
                    SELECT 
                        GRD.ID,
                        GRD.GR_NO,
                        GD.INV_DC_NO,
                        GRD.PART_NO,
                        GRD.PART_NAME,
                        GRD.INV_DCQTY,
                        GRD.ACTUAL_QTY,
                        GRD.RATE AS OLD_RATE,
                        GRD.RATE AS NEW_RATE
                    FROM GOODS_RECEIPT_DETAILS GRD
                    INNER JOIN GOODS_RECEIPT GD ON GRD.GR_NO = GD.GR_NO                                    
                    WHERE GRD.GR_NO = @GR_NO";

                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.Parameters.AddWithValue("@GR_NO", grnno);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // ✅ Add calculated columns
                dt.Columns.Add("RATE_DIFF", typeof(decimal));
                dt.Columns.Add("TOTAL_AMOUNT", typeof(decimal));

                foreach (DataRow dr in dt.Rows)
                {
                    dr["RATE_DIFF"] = 0;
                    dr["TOTAL_AMOUNT"] = 0;
                }

                // ✅ Store in ViewState to persist on postback
                ViewState["PriceDiffDT"] = dt;

                Gridview1.DataSource = dt;
                Gridview1.DataBind();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        private void PurchasePriceDifferenceGrid_InvoiceNo(string invno)
        {
            try
            {
                string qry = @"
                    SELECT 
                        GRD.ID,
                        GRD.GR_NO,
                        GD.INV_DC_NO,
                        GRD.PART_NO,
                        GRD.PART_NAME,
                        GRD.INV_DCQTY,
                        GRD.ACTUAL_QTY,
                        GRD.RATE AS OLD_RATE,
                        GRD.RATE AS NEW_RATE
                    FROM GOODS_RECEIPT_DETAILS GRD
                    INNER JOIN GOODS_RECEIPT GD ON GRD.GR_NO = GD.GR_NO                     
                    WHERE GD.[INV_DC_NO] = @INVNO";

                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.Parameters.AddWithValue("@INVNO", invno);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // ✅ Add calculated columns
                dt.Columns.Add("RATE_DIFF", typeof(decimal));
                dt.Columns.Add("TOTAL_AMOUNT", typeof(decimal));

                foreach (DataRow dr in dt.Rows)
                {
                    dr["RATE_DIFF"] = 0;
                    dr["TOTAL_AMOUNT"] = 0;
                }

                // ✅ Store in ViewState to persist on postback
                ViewState["PriceDiffDT"] = dt;

                Gridview1.DataSource = dt;
                Gridview1.DataBind();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        private void PurchasePartRejectionGrid_GrnNo(string grnno)
        {
            try
            {
                string qry = @"
                    SELECT  
                        GRD.GR_NO,
                        GD.INV_DC_NO,
                        GRD.PART_NO,
                        GRD.PART_NAME,
                        GRD.INV_DCQTY,
                        GRD.ACTUAL_QTY,
                        GRD.RATE,
                        QC.REJECTED_QTY
                    FROM GOODS_RECEIPT_DETAILS GRD
                    INNER JOIN GOODS_RECEIPT GD 
                        ON GRD.GR_NO = GD.GR_NO
                    LEFT JOIN QUALITY_TRANSACTION QC 
                        ON QC.GR_NO = GRD.GR_NO 
                        AND QC.PART_NO = GRD.PART_NO
                    WHERE GRD.GR_NO = @GR_NO";

                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@GR_NO", grnno);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        Gridview2.DataSource = dt;
                        Gridview2.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        private void PurchasePartRejectionGrid_InvoiceNo(string invno)
        {
            try
            {
                string qry = @"
                    SELECT  
                        GRD.GR_NO,
                        GD.INV_DC_NO,
                        GRD.PART_NO,
                        GRD.PART_NAME,
                        GRD.INV_DCQTY,
                        GRD.ACTUAL_QTY,
                        GRD.RATE,
                        QC.REJECTED_QTY
                    FROM GOODS_RECEIPT_DETAILS GRD
                    INNER JOIN GOODS_RECEIPT GD 
                        ON GRD.GR_NO = GD.GR_NO
                    LEFT JOIN QUALITY_TRANSACTION QC 
                        ON QC.GR_NO = GRD.GR_NO 
                        AND QC.PART_NO = GRD.PART_NO
                    WHERE GD.[INV_DC_NO] = @INVNO";

                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@INVNO", invno);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        Gridview2.DataSource = dt;
                        Gridview2.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        protected void txtNewRate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.Web.UI.WebControls.TextBox txtNewRate = (System.Web.UI.WebControls.TextBox)sender;
                GridViewRow row = (GridViewRow)txtNewRate.NamingContainer;

                decimal oldRate = 0;
                decimal newRate = 0;
                decimal actualQty = 0;

                // OLD RATE (BoundField)
                decimal.TryParse(row.Cells[7].Text.Trim(), out oldRate);

                // NEW RATE (Textbox)
                decimal.TryParse(txtNewRate.Text.Trim(), out newRate);

                // ACTUAL QTY (BoundField)
                decimal.TryParse(row.Cells[11].Text.Trim(), out actualQty);

                // 🔥 SAME LOGIC AS BEFORE (always positive)
                decimal rateDiff = Math.Abs(newRate - oldRate);
                decimal totalAmt = rateDiff * actualQty;

                // Set values
                Label lblDiff = (Label)row.FindControl("lblRateDiff");
                Label lblTotal = (Label)row.FindControl("lblTotalAmt");

                if (lblDiff != null)
                    lblDiff.Text = rateDiff.ToString("0.00");

                if (lblTotal != null)
                    lblTotal.Text = totalAmt.ToString("0.00");

                // Update ViewState DataTable
                DataTable dt = (DataTable)ViewState["PriceDiffDT"];
                if (dt != null)
                {
                    dt.Rows[row.RowIndex]["RATE_DIFF"] = rateDiff;
                    dt.Rows[row.RowIndex]["TOTAL_AMOUNT"] = totalAmt;
                    ViewState["PriceDiffDT"] = dt;
                }

                BindHistory();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }


        protected void Gridview2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                decimal rejectedQty = 0;
                decimal rate = 0;

                // Get values using DataField names
                object rejObj = DataBinder.Eval(e.Row.DataItem, "REJECTED_QTY");
                object rateObj = DataBinder.Eval(e.Row.DataItem, "RATE");

                if (rejObj != DBNull.Value)
                    decimal.TryParse(rejObj.ToString(), out rejectedQty);

                if (rateObj != DBNull.Value)
                    decimal.TryParse(rateObj.ToString(), out rate);

                // Calculate rejected amount
                decimal rejectedAmount = rejectedQty * rate;

                // Set value to label
                Label lblRejectedAmount = (Label)e.Row.FindControl("rejectedAmount");
                if (lblRejectedAmount != null)
                {
                    lblRejectedAmount.Text = rejectedAmount.ToString("0.00");
                }
            }
        }

        private void SalesBindPriceDiffGrid(string invNo)
        {
            try
            {
                string qry = @"
                    SELECT
                       (I.PREFIX_INVOICE_NO +
                         RIGHT('0000' + CAST(I.S_INVOICE_NO AS VARCHAR), 4)) AS INV_DC_NO,
                        MPD.PART_NO,
                        MPD.PART_NAME,
                        MPD.QTY,
                        MPD.RATE AS OLD_RATE
                    FROM MULTI_PART_DETAILS MPD
                    INNER JOIN INVOICE I 
                        ON MPD.INVOICE_NO = I.S_INVOICE_NO
                    WHERE MPD.INVOICE_NO = @INVNO";

                SqlDataAdapter da = new SqlDataAdapter(qry, con_SOMS);
                da.SelectCommand.Parameters.AddWithValue("@INVNO", invNo);

                DataTable dt = new DataTable();
                da.Fill(dt);

                // Required columns for GridView & calculations
                dt.Columns.Add("REJECTED_QTY", typeof(decimal));
                dt.Columns.Add("NEW_RATE", typeof(decimal));
                dt.Columns.Add("RATE_DIFF", typeof(decimal));
                dt.Columns.Add("TOTAL_AMOUNT", typeof(decimal));

                ViewState["PartRejectionDT"] = dt;

                Gridview3.DataSource = dt;
                Gridview3.DataBind();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        private void SalesBindPartRejectionGrid(string invNo)
        {
            try
            {
                string qry = @"
                    SELECT
                       (I.PREFIX_INVOICE_NO +
                         RIGHT('0000' + CAST(I.S_INVOICE_NO AS VARCHAR), 4)) AS INV_DC_NO,
                        MPD.PART_NO,
                        MPD.PART_NAME,
                        MPD.QTY,
                        MPD.RATE 
                    FROM MULTI_PART_DETAILS MPD
                    INNER JOIN INVOICE I 
                        ON MPD.INVOICE_NO = I.S_INVOICE_NO
                    WHERE MPD.INVOICE_NO = @INVNO";

                SqlDataAdapter da = new SqlDataAdapter(qry, con_SOMS);
                da.SelectCommand.Parameters.AddWithValue("@INVNO", invNo);

                DataTable dt = new DataTable();
                da.Fill(dt);

                // Required columns for GridView & calculations
                dt.Columns.Add("REJECTED_QTY", typeof(decimal));
                dt.Columns.Add("TOTAL_AMOUNT", typeof(decimal));

                foreach (DataRow dr in dt.Rows)
                {
                    dr["REJECTED_QTY"] = 0;
                    dr["TOTAL_AMOUNT"] = 0;
                }
                ViewState["PartRejectionDT"] = dt;

                Gridview4.DataSource = dt;
                Gridview4.DataBind();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        protected void QtyOrRate_TextChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.TextBox txtRate = (System.Web.UI.WebControls.TextBox)sender;
            GridViewRow row = (GridViewRow)txtRate.NamingContainer;

            decimal qty = 0, newRate = 0, oldRate = 0;

            // ✅ INV QTY from BoundField
            decimal.TryParse(row.Cells[5].Text.Trim(), out qty);

            // ✅ NEW RATE from TextBox
            decimal.TryParse(txtRate.Text.Trim(), out newRate);

            // ✅ OLD RATE from BoundField
            decimal.TryParse(row.Cells[6].Text.Trim(), out oldRate);

            // 🔥 Rate Difference (always positive)
            decimal rateDiff = Math.Abs(newRate - oldRate);

            decimal total = qty * rateDiff;

            ((Label)row.FindControl("lblRateDiffgrid3")).Text = rateDiff.ToString("0.00");
            ((Label)row.FindControl("lblTotalAmtgrid3")).Text = total.ToString("0.00");
        }


        protected void txtRecQtygrid4_TextChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.TextBox txtQty = (System.Web.UI.WebControls.TextBox)sender;
            GridViewRow row = (GridViewRow)txtQty.NamingContainer;

            decimal rejectedQty = 0;
            decimal.TryParse(txtQty.Text.Trim(), out rejectedQty);

            DataTable dt = (DataTable)ViewState["PartRejectionDT"];

            decimal invQty = 0;
            decimal.TryParse(row.Cells[5].Text, out invQty); // INV QTY

            // 🔴 VALIDATION
            if (rejectedQty > invQty)
            {
                txtQty.Text = "";   // clear textbox

                lbalert.Visible = true;
                lbalert.Text = "Rejected Qty should not be greater than Invoice Qty (" + invQty + ")";

                // rejected amount reset
                Label lblRejectedAmt = row.FindControl("rejectedAmountgrid4") as Label;
                if (lblRejectedAmt != null)
                    lblRejectedAmt.Text = "0.00";

                return; // 🚫 STOP further execution
            }
            else
            {
                lbalert.Visible = false;
                lbalert.Text = "";
            }

            decimal rate = 0;
            decimal.TryParse(row.Cells[7].Text, out rate); // RATE

            decimal rejectedAmount = rate * rejectedQty;

            Label lblRejectedAmount = row.FindControl("rejectedAmountgrid4") as Label;
            if (lblRejectedAmount != null)
                lblRejectedAmount.Text = rejectedAmount.ToString("0.00");

            if (dt != null)
            {
                dt.Rows[row.RowIndex]["REJECTED_QTY"] = rejectedQty;
                dt.Rows[row.RowIndex]["TOTAL_AMOUNT"] = rejectedAmount;
                ViewState["PartRejectionDT"] = dt;
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            string reason = ddlPartNoName.SelectedValue;

            #region
            string grnno7 = txtGRNINVNO.Text.Trim();
            string reason7 = ddlPartNoName.SelectedValue;
            string grNo = "";
            string invNo = "";
            string partNo = "";
            string partName = "";
            string invQty = "";
            string rejectedQty = "";

            string oldRate = "";
            int serialno = 0;
            decimal GrandTotal = 0; string Quantity = ""; decimal Rate = 0; decimal Amount = 0;
            decimal qty = 0;

            decimal totalAmount = 0;

            string compname = "";
            string Address2 = "";
            string Address3 = "";
            string Address4 = "";
            string GST = ""; string State = ""; string stateCode = "";

            string delcompname = "";
            string delAddress2 = "";
            string delAddress3 = "";
            string delAddress4 = "";
            string delGST = ""; string delState = ""; string delStateCode = "";

            string PoNo = "";
            string HSNCode = "";
            string UOM = "";
            decimal Sgstper = 0;
            decimal SgstRate = 0;
            decimal Cgstper = 0;
            decimal CgstRate = 0;
            decimal Igstper = 0;
            decimal IgstRate = 0;
            decimal TaxAmount = 0;
            decimal totalInvoiceAmount = 0;
            string comiId = "";

            string compAddress = "";

            string vehicleNo = "";

            decimal totalqty = 0;
            decimal sgstamount = 0;
            decimal cgstamount = 0;
            decimal igstamount = 0;
            decimal totalamount = 0;
            decimal totaltaxamount = 0;
            decimal totalprice = 0;
            decimal totalinvoiceNetamount = 0;
            string crdrNo = "";
            DateTime creditDate;
            string crDRNoteNo = "";
            string crdrPrefix = "";
            string doctype = "";
            string actualQTY = "";

            #endregion
            bool anySelected = false;
            string alertText = "";
            if (rbPurchase.Checked == true)
            {
                try
                {
                    string invtype = "PURCHASEINVOICE";
                    if (reason == "PRICE_DIFF") // Price Difference Grid
                    {
                        if (rbCreditNote.Checked == true)
                        {
                            crDRNoteNo = GetNextCNNo();
                            //OUTPUT: 25 / 26 - CN001
                            crdrPrefix = "CNP";
                            doctype = "CREDITNOTE";
                        }
                        else
                        {
                            crDRNoteNo = GetNextDNNo();
                            //OUTPUT: 25 / 26 - DN001
                            crdrPrefix = "DNP";
                            doctype = "DEBITNOTE";
                        }
                        crdrNo = crDRNoteNo.ToString();
                        creditDate = DateTime.Now;

                        bool first = true;
                        string headerPoNo = string.Empty;
                        string headerGrNo = string.Empty;
                        string headerInvNo = string.Empty;
                        string headerComiId = string.Empty;
                        string headerVehicleNo = string.Empty;
                        string headerCompname = string.Empty;
                        string headerCompAddress = string.Empty;
                        string headerGST = string.Empty;
                        string headerState = string.Empty;
                        string headerStateCode = string.Empty;
                        // Note: delcompname, delAddress etc. not used in insert, but fetched; assuming not needed for master

                        foreach (GridViewRow row in Gridview1.Rows)
                        {
                            System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect");
                            if (chk != null && chk.Checked)
                            {
                                anySelected = true;
                                //BoundField values
                                grNo = row.Cells[2].Text;
                                invNo = row.Cells[3].Text;
                                partNo = row.Cells[4].Text;
                                partName = row.Cells[5].Text;
                                invQty = row.Cells[6].Text;
                                //rejectedQty = row.Cells[7].Text;
                                oldRate = row.Cells[7].Text;
                                actualQTY = row.Cells[11].Text;
                                //TemplateField values
                                System.Web.UI.WebControls.TextBox txtNewRate = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNewRate");
                                System.Web.UI.WebControls.Label lblRateDiff = (System.Web.UI.WebControls.Label)row.FindControl("lblRateDiff");
                                Label lblTotalAmt = (Label)row.FindControl("lblTotalAmt");
                                decimal newRate = txtNewRate != null ? Convert.ToDecimal(txtNewRate.Text) : 0;
                                decimal rateDiff = lblRateDiff != null ? Convert.ToDecimal(lblRateDiff.Text) : 0;
                                totalAmount = lblTotalAmt != null ? Convert.ToDecimal(lblTotalAmt.Text) : 0;
                                //🔥 Use directly(example)
                                GrandTotal += totalAmount;
                                //Example: assign values
                                Quantity = actualQTY;
                                Rate = txtNewRate != null && txtNewRate.Text != "" ? Convert.ToDecimal(txtNewRate.Text) : 0;
                                Amount = totalAmount;

                                try
                                {
                                    int serialNumber = 1;
                                    //string qry = "SELECT PO_NO, UOM,HSN_CODE,SGST_PER, CGST_PER, IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE FROM GOODS_RECEIPT_DETAILS Where [PART_NO] = '" + partNo + "' ";
                                    string qry = @"
SELECT
    GR.PO_NO,
    POD.PO_UOM AS UOM,
    POD.PO_HSNCODE AS HSN_CODE,
    GR.SGST_PER,
    GR.CGST_PER,
    GR.IGST_PER,
    GR.SGST_RATE,
    GR.CGST_RATE,
    GR.IGST_RATE
FROM GOODS_RECEIPT_DETAILS GR
INNER JOIN PURCHASE_ORDERDETAILS POD
    ON GR.PART_NO = POD.PO_PART_NO
WHERE GR.PART_NO = '" + partNo + @"'
  AND GR.GR_NO = '" + grNo + "'";
                                    SqlDataReader rdr = Utilities.executeQuery(qry);
                                    while (rdr.Read())
                                    {
                                        serialno = serialNumber++;
                                        PoNo = rdr["PO_NO"].ToString();
                                        HSNCode = rdr["HSN_CODE"].ToString();
                                        UOM = rdr["UOM"].ToString();
                                        Sgstper = Convert.ToDecimal(rdr["SGST_PER"]);
                                        //SgstRate = Convert.ToDecimal(rdr["SGST_RATE"]);
                                        Cgstper = Convert.ToDecimal(rdr["CGST_PER"]);
                                        //CgstRate = Convert.ToDecimal(rdr["CGST_RATE"]);
                                        Igstper = Convert.ToDecimal(rdr["IGST_PER"]);
                                        //IgstRate = Convert.ToDecimal(rdr["IGST_RATE"]);
                                        if (Igstper > 0)
                                        {
                                            // Only IGST
                                            IgstRate = (Amount * Igstper) / 100;
                                        }
                                        else
                                        {
                                            // SGST + CGST
                                            SgstRate = (Amount * Sgstper) / 100;
                                            CgstRate = (Amount * Cgstper) / 100;
                                        }
                                        TaxAmount = SgstRate + CgstRate + IgstRate;
                                        totalInvoiceAmount = TaxAmount + Amount;
                                    }

                                    string v_qry = "Select COMPANY_ID,VEHICLE_NO From [GOODS_RECEIPT] Where [GR_NO]='" + grNo + "' ";
                                    SqlDataReader vrdr = Utilities.executeQuery(v_qry);
                                    if (vrdr.Read())
                                    {
                                        comiId = vrdr["COMPANY_ID"].ToString();
                                        vehicleNo = vrdr["VEHICLE_NO"].ToString();
                                    }

                                    string query = "SELECT [COMP_NAME],[ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4]," +
                                                    "[TNGST_NO],[RANGE],[DIVISION]," + // 👈 comma added here
                                                    "[Del_COMP_NAME],[del_add1],[del_add2],[del_add3],[del_add4]," +
                                                    "[D_GST],[Location] " +
                                                    "FROM [CUSTOMER_MASTER] " +
                                                    "WHERE [COMP_ID] = '" + comiId + "'";
                                    SqlDataReader rdr1 = Utilities.executeQuery(query);
                                    if (rdr1.Read())
                                    {
                                        compname = rdr1["COMP_NAME"].ToString();
                                        Address2 = rdr1["ADDRESS_1"].ToString();
                                        Address3 = rdr1["ADDRESS_2"].ToString();
                                        Address4 = rdr1["ADDRESS_3"].ToString() + "" + rdr1["ADDRESS_4"].ToString();
                                        GST = rdr1["TNGST_NO"].ToString();
                                        State = rdr1["RANGE"].ToString();
                                        stateCode = rdr1["DIVISION"].ToString();
                                        compAddress = Address2 + "" + Address3 + " " + Address4;
                                        delcompname = rdr1["Del_COMP_NAME"].ToString();
                                        delAddress2 = rdr1["del_add1"].ToString();
                                        delAddress3 = rdr1["del_add2"].ToString();
                                        delAddress4 = rdr1["del_add3"].ToString() + "" + rdr1["del_add4"].ToString();
                                        delState = rdr1["Location"].ToString();
                                        delGST = rdr1["D_GST"].ToString();
                                        if (!string.IsNullOrEmpty(delGST) && delGST.Length >= 2)
                                        {
                                            delStateCode = delGST.Substring(0, 2);
                                        }
                                    }

                                    if (first)
                                    {
                                        headerPoNo = PoNo;
                                        headerGrNo = grNo;
                                        headerInvNo = invNo;
                                        headerComiId = comiId;
                                        headerVehicleNo = vehicleNo;
                                        headerCompname = compname;
                                        headerCompAddress = compAddress;
                                        headerGST = GST;
                                        headerState = State;
                                        headerStateCode = stateCode;
                                        first = false;
                                    }

                                    //Insertion for DB_CR_NOTE_DETAILS
                                    try
                                    {
                                        string crdr_qry = @"
                                    INSERT INTO DB_CR_NOTE_DETAILS
                                        ([PO_NO],GR_NO,[INV_DC_NO], DB_CR_NO, DB_CR_DATE, PART_NO, PART_NAME, HSN_CODE, UOM,
                                        ACTUAL_QTY, QTY, [OLD_RATE],[NEW_RATE],[RATE_DIFFERENCE],SGST_PER, CGST_PER, IGST_PER,
                                        SGST_RATE, CGST_RATE, IGST_RATE ,[TOTAL_PRICE],[TOTAL_TAX_AMOUNT],[TOTAL_AMOUNT], [DOC_TYPE],[INV_QTY], INVOICE_TYPE)
                                    VALUES
                                        (@PO_NO, @GR_NO, @INV_DC_NO,@DB_CR_NO, @DB_CR_DATE, @PART_NO, @PART_NAME, @HSN_CODE, @UOM,
                                         @ACTUAL_QTY, @QTY, @OLDRATE, @NEWRATE,@RATEDIFFERENCE,@SGST_PER, @CGST_PER, @IGST_PER,
                                         @SGST_RATE, @CGST_RATE, @IGST_RATE,@TOTAL_PRICE,@TOTAL_TAX_AMOUNT, @TOTAL_AMOUNT,@DOC_TYPE ,@INV_QTY, @INVOICE_TYPE)";
                                        using (SqlCommand cmd = new SqlCommand(crdr_qry, con))
                                        {
                                            cmd.Parameters.AddWithValue("@PO_NO", PoNo);
                                            cmd.Parameters.AddWithValue("@GR_NO", grNo);
                                            cmd.Parameters.AddWithValue("@INV_DC_NO", invNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now); // ✅ SAFE
                                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                                            cmd.Parameters.AddWithValue("@PART_NAME", partName);
                                            cmd.Parameters.AddWithValue("@HSN_CODE", HSNCode);
                                            cmd.Parameters.AddWithValue("@UOM", UOM);
                                            cmd.Parameters.AddWithValue("@INV_QTY", Convert.ToDecimal(invQty));
                                            cmd.Parameters.AddWithValue("@ACTUAL_QTY", Convert.ToDecimal(actualQTY));
                                            cmd.Parameters.AddWithValue("@QTY", Convert.ToDecimal(actualQTY));
                                            cmd.Parameters.AddWithValue("@OLDRATE", oldRate);
                                            cmd.Parameters.AddWithValue("@NEWRATE", newRate);
                                            cmd.Parameters.AddWithValue("@RATEDIFFERENCE", rateDiff);
                                            cmd.Parameters.AddWithValue("@SGST_PER", Sgstper);
                                            cmd.Parameters.AddWithValue("@CGST_PER", Cgstper);
                                            cmd.Parameters.AddWithValue("@IGST_PER", Igstper);
                                            cmd.Parameters.AddWithValue("@SGST_RATE", SgstRate);
                                            cmd.Parameters.AddWithValue("@CGST_RATE", CgstRate);
                                            cmd.Parameters.AddWithValue("@IGST_RATE", IgstRate);
                                            cmd.Parameters.AddWithValue("@TOTAL_PRICE", totalAmount); // qty * rate differendce
                                            cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", TaxAmount); // sgst + cgst + igst
                                            cmd.Parameters.AddWithValue("@TOTAL_AMOUNT", totalInvoiceAmount); // totalamount + totaltaxamount
                                            cmd.Parameters.AddWithValue("@DOC_TYPE", doctype.ToString().Trim());
                                            cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype.ToString().Trim());
                                            con.Open();
                                            cmd.ExecuteNonQuery();
                                            con.Close();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Utilities.LogErrors(ex);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Utilities.LogErrors(ex);
                                }
                            }
                        }

                        if (!anySelected)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Please Select Atleast One Item Before Save";
                            return;
                        }

                        // Now calculate totals and upsert master outside the loop
                        string tot_qry = @"
                                    SELECT
                                        ISNULL(SUM(QTY), 0) AS TotalQty,
                                        ISNULL(SUM(SGST_RATE), 0) AS SGSTAmount,
                                        ISNULL(SUM(CGST_RATE), 0) AS CGSTAmount,
                                        ISNULL(SUM(IGST_RATE), 0) AS IGSTAmount,
                                        ISNULL(SUM(TOTAL_PRICE), 0) AS TotalPrice,
                                        ISNULL(SUM(TOTAL_TAX_AMOUNT), 0) AS TotalTaxAmount,
                                        ISNULL(SUM(TOTAL_AMOUNT), 0) AS TotalAmount
                                    FROM DB_CR_NOTE_DETAILS
                                    WHERE DB_CR_NO = @DB_CR_NO";
                        using (SqlCommand cmd = new SqlCommand(tot_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                            con.Open();
                            using (SqlDataReader totrdr = cmd.ExecuteReader())
                            {
                                if (totrdr.Read())
                                {
                                    totalqty = Convert.ToDecimal(totrdr["TotalQty"]);
                                    sgstamount = Convert.ToDecimal(totrdr["SGSTAmount"]);
                                    cgstamount = Convert.ToDecimal(totrdr["CGSTAmount"]);
                                    igstamount = Convert.ToDecimal(totrdr["IGSTAmount"]);
                                    totalprice = Convert.ToDecimal(totrdr["TotalPrice"]);
                                    totaltaxamount = Convert.ToDecimal(totrdr["TotalTaxAmount"]);
                                    totalamount = Convert.ToDecimal(totrdr["TotalAmount"]);
                                    totalinvoiceNetamount = totalamount;
                                }
                            }
                            con.Close();
                        }

                        string upsert_qry = @"
                                    IF EXISTS (SELECT 1 FROM DB_CR_NOTE WHERE DB_CR_NO = @DB_CR_NO)
                                    BEGIN
                                        UPDATE DB_CR_NOTE
                                        SET
                                            TOTAL_QTY = @TOTAL_QTY,
                                            TOTAL_PRICE_AMT = @TOTAL_PRICE_AMT,
                                            SGST_RATE = @SGST_RATE,
                                            CGST_RATE = @CGST_RATE,
                                            IGST_RATE = @IGST_RATE,
                                            TOTAL_TAX_AMOUNT = @TOTAL_TAX_AMOUNT,
                                            TOTAL_NET_AMOUNT = @TOTAL_NET_AMOUNT,
                                            TIME_STAMP = @TIME_STAMP
                                        WHERE DB_CR_NO = @DB_CR_NO
                                    END
                                    ELSE
                                    BEGIN
                                        INSERT INTO DB_CR_NOTE
                                        (
                                            PO_NO, INV_NO, GR_NO, DB_CR_NO, DB_CR_DATE, DB_CR_PREFIX,
                                            COMP_NAME, COMP_ID, COMP_ADDR, STATE, CODE, GST_NO,
                                            TOTAL_QTY, TOTAL_PRICE_AMT,
                                            SGST_RATE, CGST_RATE, IGST_RATE,
                                            TOTAL_TAX_AMOUNT, TOTAL_NET_AMOUNT,
                                            USER_STAMP, TIME_STAMP, VEHICLE_NO, DOC_TYPE, INVOICE_TYPE,NOTE_TYPE,REASON
                                        )
                                        VALUES
                                        (
                                            @PO_NO, @INV_NO, @GR_NO, @DB_CR_NO, @DB_CR_DATE, @DB_CR_PREFIX,
                                            @COMP_NAME, @COMP_ID, @COMP_ADDR, @STATE, @CODE, @GST_NO,
                                            @TOTAL_QTY, @TOTAL_PRICE_AMT,
                                            @SGST_RATE, @CGST_RATE, @IGST_RATE,
                                            @TOTAL_TAX_AMOUNT, @TOTAL_NET_AMOUNT,
                                            @USER_STAMP, @TIME_STAMP, @VEHICLE_NO, @DOC_TYPE, @INVOICE_TYPE,@NOTE_TYPE,@REASON
                                        )
                                    END";
                        using (SqlCommand cmd = new SqlCommand(upsert_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@PO_NO", headerPoNo);
                            cmd.Parameters.AddWithValue("@INV_NO", headerInvNo);
                            cmd.Parameters.AddWithValue("@GR_NO", headerGrNo);
                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                            cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);
                            cmd.Parameters.AddWithValue("@DB_CR_PREFIX", crdrPrefix);
                            cmd.Parameters.AddWithValue("@COMP_NAME", headerCompname);
                            cmd.Parameters.AddWithValue("@COMP_ID", headerComiId);
                            cmd.Parameters.AddWithValue("@COMP_ADDR", headerCompAddress);
                            cmd.Parameters.AddWithValue("@STATE", headerState);
                            cmd.Parameters.AddWithValue("@CODE", headerStateCode);
                            cmd.Parameters.AddWithValue("@GST_NO", headerGST);
                            // ✅ THESE VALUES ARE 100% CORRECT
                            cmd.Parameters.AddWithValue("@TOTAL_QTY", totalqty);
                            cmd.Parameters.AddWithValue("@TOTAL_PRICE_AMT", totalprice);
                            cmd.Parameters.AddWithValue("@SGST_RATE", sgstamount);
                            cmd.Parameters.AddWithValue("@CGST_RATE", cgstamount);
                            cmd.Parameters.AddWithValue("@IGST_RATE", igstamount);
                            cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", totaltaxamount);
                            cmd.Parameters.AddWithValue("@TOTAL_NET_AMOUNT", totalinvoiceNetamount);
                            cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@VEHICLE_NO", headerVehicleNo);
                            cmd.Parameters.AddWithValue("@DOC_TYPE", doctype.Trim());
                            cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype.Trim());
                            cmd.Parameters.AddWithValue("@NOTE_TYPE", grnno7);
                            cmd.Parameters.AddWithValue("@REASON", reason7);
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }

                        ClearAllGrids();
                        //Template(headerComiId.ToString(), crdrNo);
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
                        string successMsg = "Data saved successfully!";
                        ScriptManager.RegisterStartupScript(this, GetType(), "saveSuccess",
                            $"alert('{successMsg}');", true);
                        // OR better looking (if you use bootstrap/sweetalert)
                        // ScriptManager.RegisterStartupScript(this, GetType(), "saveSuccess",
                        // $"Swal.fire('Success!', 'Data saved successfully!', 'success');", true);
                        // 2. Clear ALL grids immediately after save
                        Response.Redirect(Request.RawUrl); // ← important
                    }
                    else // Part Rejection Grid
                    {
                        if (rbCreditNote.Checked == true)
                        {
                            crDRNoteNo = GetNextCNNo();
                            //OUTPUT: 25 / 26 - CN001
                            crdrPrefix = "CNP";
                            doctype = "CREDITNOTE";
                        }
                        else
                        {
                            crDRNoteNo = GetNextDNNo();
                            //OUTPUT: 25 / 26 - DN001
                            crdrPrefix = "DNP";
                            doctype = "DEBITNOTE";
                        }
                        crdrNo = crDRNoteNo.ToString();
                        creditDate = DateTime.Now;

                        bool first = true;
                        string headerPoNo = string.Empty;
                        string headerGrNo = string.Empty;
                        string headerInvNo = string.Empty;
                        string headerComiId = string.Empty;
                        string headerVehicleNo = string.Empty;
                        string headerCompname = string.Empty;
                        string headerCompAddress = string.Empty;
                        string headerGST = string.Empty;
                        string headerState = string.Empty;
                        string headerStateCode = string.Empty;

                        anySelected = false; // Reset to false

                        foreach (GridViewRow row in Gridview2.Rows)
                        {
                            System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect");
                            if (chk != null && chk.Checked)
                            {
                                anySelected = true;
                                grNo = row.Cells[2].Text.Trim();
                                invNo = row.Cells[3].Text.Trim();
                                partNo = row.Cells[4].Text.Trim();
                                partName = row.Cells[5].Text.Trim();
                                // Decimals
                                decimal invQty1 = 0;
                                decimal actualQty = 0;
                                decimal rate = 0;
                                decimal rejectedQty1 = 0;
                                decimal rejectedAmount = 0;
                                decimal.TryParse(row.Cells[6].Text, out invQty1);
                                decimal.TryParse(row.Cells[7].Text, out actualQty);
                                decimal.TryParse(row.Cells[9].Text, out rate);
                                // ✅ REJECTED_QTY from BoundField
                                decimal.TryParse(
                                    row.Cells[8].Text.Replace("&nbsp;", "").Trim(),
                                    out rejectedQty1
                                );
                                // Rejected Amount (Label)
                                Label lblRejectedAmount = row.FindControl("rejectedAmount") as Label;
                                if (lblRejectedAmount != null && !string.IsNullOrWhiteSpace(lblRejectedAmount.Text))
                                {
                                    decimal.TryParse(lblRejectedAmount.Text.Trim(), out rejectedAmount);
                                }

                                try
                                {
                                    int serialNumber = 1;
                                    //string qry = "SELECT PO_NO, UOM,HSN_CODE,SGST_PER, CGST_PER, IGST_PER,SGST_RATE,CGST_RATE,IGST_RATE FROM GOODS_RECEIPT_DETAILS Where [PART_NO] = '" + partNo + "' ";
                                    string qry = @"
SELECT
    GR.PO_NO,
    POD.PO_UOM AS UOM,
    POD.PO_HSNCODE AS HSN_CODE,
    GR.SGST_PER,
    GR.CGST_PER,
    GR.IGST_PER,
    GR.SGST_RATE,
    GR.CGST_RATE,
    GR.IGST_RATE
FROM GOODS_RECEIPT_DETAILS GR
INNER JOIN PURCHASE_ORDERDETAILS POD
    ON GR.PART_NO = POD.PO_PART_NO
WHERE GR.PART_NO = '" + partNo + @"'
  AND GR.GR_NO = '" + grNo + "'";
                                    SqlDataReader rdr = Utilities.executeQuery(qry);
                                    while (rdr.Read())
                                    {
                                        serialno = serialNumber++;
                                        PoNo = rdr["PO_NO"].ToString();
                                        HSNCode = rdr["HSN_CODE"].ToString();
                                        UOM = rdr["UOM"].ToString();
                                        Sgstper = Convert.ToDecimal(rdr["SGST_PER"]);
                                        //SgstRate = Convert.ToDecimal(rdr["SGST_RATE"]);
                                        Cgstper = Convert.ToDecimal(rdr["CGST_PER"]);
                                        //CgstRate = Convert.ToDecimal(rdr["CGST_RATE"]);
                                        Igstper = Convert.ToDecimal(rdr["IGST_PER"]);
                                        //IgstRate = Convert.ToDecimal(rdr["IGST_RATE"]);
                                        if (Igstper > 0)
                                        {
                                            // Only IGST
                                            IgstRate = (rejectedAmount * Igstper) / 100;
                                        }
                                        else
                                        {
                                            // SGST + CGST
                                            SgstRate = (rejectedAmount * Sgstper) / 100;
                                            CgstRate = (rejectedAmount * Cgstper) / 100;
                                        }
                                        TaxAmount = SgstRate + CgstRate + IgstRate;
                                        totalInvoiceAmount = TaxAmount + rejectedAmount;
                                    }

                                    string v_qry = "Select COMPANY_ID,VEHICLE_NO From [GOODS_RECEIPT] Where [GR_NO]='" + grNo + "' ";
                                    SqlDataReader vrdr = Utilities.executeQuery(v_qry);
                                    if (vrdr.Read())
                                    {
                                        comiId = vrdr["COMPANY_ID"].ToString();
                                        vehicleNo = vrdr["VEHICLE_NO"].ToString();
                                    }

                                    string query = "SELECT [COMP_NAME],[ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4]," +
                                                    "[TNGST_NO],[RANGE],[DIVISION]," + // 👈 comma added here
                                                    "[Del_COMP_NAME],[del_add1],[del_add2],[del_add3],[del_add4]," +
                                                    "[D_GST],[Location] " +
                                                    "FROM [CUSTOMER_MASTER] " +
                                                    "WHERE [COMP_ID] = '" + comiId + "'";
                                    SqlDataReader rdr1 = Utilities.executeQuery(query);
                                    if (rdr1.Read())
                                    {
                                        compname = rdr1["COMP_NAME"].ToString();
                                        Address2 = rdr1["ADDRESS_1"].ToString();
                                        Address3 = rdr1["ADDRESS_2"].ToString();
                                        Address4 = rdr1["ADDRESS_3"].ToString() + "" + rdr1["ADDRESS_4"].ToString();
                                        GST = rdr1["TNGST_NO"].ToString();
                                        State = rdr1["RANGE"].ToString();
                                        stateCode = rdr1["DIVISION"].ToString();
                                        compAddress = Address2 + "" + Address3 + " " + Address4;
                                        delcompname = rdr1["Del_COMP_NAME"].ToString();
                                        delAddress2 = rdr1["del_add1"].ToString();
                                        delAddress3 = rdr1["del_add2"].ToString();
                                        delAddress4 = rdr1["del_add3"].ToString() + "" + rdr1["del_add4"].ToString();
                                        delState = rdr1["Location"].ToString();
                                        delGST = rdr1["D_GST"].ToString();
                                        if (!string.IsNullOrEmpty(delGST) && delGST.Length >= 2)
                                        {
                                            delStateCode = delGST.Substring(0, 2);
                                        }
                                    }

                                    if (first)
                                    {
                                        headerPoNo = PoNo;
                                        headerGrNo = grNo;
                                        headerInvNo = invNo;
                                        headerComiId = comiId;
                                        headerVehicleNo = vehicleNo;
                                        headerCompname = compname;
                                        headerCompAddress = compAddress;
                                        headerGST = GST;
                                        headerState = State;
                                        headerStateCode = stateCode;
                                        first = false;
                                    }

                                    // Insertion for DB_CR_NOTE_DETAILS
                                    try
                                    {
                                        string crdr_qry = @"
                                    INSERT INTO DB_CR_NOTE_DETAILS
                                        ([PO_NO],GR_NO,[INV_DC_NO], DB_CR_NO, DB_CR_DATE, PART_NO, PART_NAME, HSN_CODE, UOM,
                                        ACTUAL_QTY, QTY,[RATE_DIFFERENCE],[REJECTED_AMOUNT],SGST_PER, CGST_PER, IGST_PER,
                                        SGST_RATE, CGST_RATE, IGST_RATE ,[TOTAL_PRICE],[TOTAL_TAX_AMOUNT],[TOTAL_AMOUNT], [DOC_TYPE], [INV_QTY], INVOICE_TYPE)
                                    VALUES
                                        (@PO_NO, @GR_NO, @INV_DC_NO,@DB_CR_NO, @DB_CR_DATE, @PART_NO, @PART_NAME, @HSN_CODE, @UOM,
                                         @ACTUAL_QTY, @QTY,@RATEDIFFERENCE,@REJECTED_AMOUNT,@SGST_PER, @CGST_PER, @IGST_PER,
                                         @SGST_RATE, @CGST_RATE, @IGST_RATE,@TOTAL_PRICE,@TOTAL_TAX_AMOUNT, @TOTAL_AMOUNT, @DOC_TYPE, @INV_QTY , @INVOICE_TYPE)";
                                        using (SqlCommand cmd = new SqlCommand(crdr_qry, con))
                                        {
                                            cmd.Parameters.AddWithValue("@PO_NO", PoNo);
                                            cmd.Parameters.AddWithValue("@GR_NO", grNo);
                                            cmd.Parameters.AddWithValue("@INV_DC_NO", invNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now); // ✅ SAFE
                                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                                            cmd.Parameters.AddWithValue("@PART_NAME", partName);
                                            cmd.Parameters.AddWithValue("@HSN_CODE", HSNCode);
                                            cmd.Parameters.AddWithValue("@UOM", UOM);
                                            cmd.Parameters.AddWithValue("@INV_QTY", Convert.ToDecimal(invQty1));
                                            cmd.Parameters.AddWithValue("@ACTUAL_QTY", Convert.ToDecimal(actualQty));
                                            cmd.Parameters.AddWithValue("@QTY", Convert.ToDecimal(rejectedQty1));
                                            //cmd.Parameters.Add("@REJECTED_QTY", SqlDbType.Decimal).Value = rejectedQty1;
                                            cmd.Parameters.AddWithValue("@RATEDIFFERENCE", rate);
                                            cmd.Parameters.AddWithValue("@REJECTED_AMOUNT", rejectedAmount);
                                            cmd.Parameters.AddWithValue("@SGST_PER", Sgstper);
                                            cmd.Parameters.AddWithValue("@CGST_PER", Cgstper);
                                            cmd.Parameters.AddWithValue("@IGST_PER", Igstper);
                                            cmd.Parameters.AddWithValue("@SGST_RATE", SgstRate);
                                            cmd.Parameters.AddWithValue("@CGST_RATE", CgstRate);
                                            cmd.Parameters.AddWithValue("@IGST_RATE", IgstRate);
                                            cmd.Parameters.AddWithValue("@TOTAL_PRICE", rejectedAmount); // qty * rate differendce
                                            cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", TaxAmount); // sgst + cgst + igst
                                            cmd.Parameters.AddWithValue("@TOTAL_AMOUNT", totalInvoiceAmount); // totalamount + totaltaxamount
                                            cmd.Parameters.AddWithValue("@DOC_TYPE", doctype.ToString().Trim());
                                            cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype.ToString().Trim());
                                            con.Open();
                                            cmd.ExecuteNonQuery();
                                            con.Close();
                                        }

                                        string cancelQry = @"UPDATE QUALITY_TRANSACTION 
                         SET CREATEDBY = 'CANCEL'
                         WHERE GR_NO = @GR_NO";

                                        using (SqlCommand cmdCancel = new SqlCommand(cancelQry, con))
                                        {
                                            cmdCancel.Parameters.AddWithValue("@GR_NO", grNo);

                                            con.Open();
                                            cmdCancel.ExecuteNonQuery();
                                            con.Close();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Utilities.LogErrors(ex);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Utilities.LogErrors(ex);
                                }
                            }
                        }

                        if (!anySelected)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Please Select Atleast One Item Before Save";
                            return;
                        }

                        // Now calculate totals and upsert master outside the loop
                        string tot_qry = @"
                                    SELECT
                                        ISNULL(SUM(QTY), 0) AS TotalQty,
                                        ISNULL(SUM(SGST_RATE), 0) AS SGSTAmount,
                                        ISNULL(SUM(CGST_RATE), 0) AS CGSTAmount,
                                        ISNULL(SUM(IGST_RATE), 0) AS IGSTAmount,
                                        ISNULL(SUM(TOTAL_PRICE), 0) AS TotalPrice,
                                        ISNULL(SUM(TOTAL_TAX_AMOUNT), 0) AS TotalTaxAmount,
                                        ISNULL(SUM(TOTAL_AMOUNT), 0) AS TotalAmount
                                    FROM DB_CR_NOTE_DETAILS
                                    WHERE DB_CR_NO = @DB_CR_NO";
                        using (SqlCommand cmd = new SqlCommand(tot_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                            con.Open();
                            using (SqlDataReader totrdr = cmd.ExecuteReader())
                            {
                                if (totrdr.Read())
                                {
                                    totalqty = Convert.ToDecimal(totrdr["TotalQty"]);
                                    sgstamount = Convert.ToDecimal(totrdr["SGSTAmount"]);
                                    cgstamount = Convert.ToDecimal(totrdr["CGSTAmount"]);
                                    igstamount = Convert.ToDecimal(totrdr["IGSTAmount"]);
                                    totalprice = Convert.ToDecimal(totrdr["TotalPrice"]);
                                    totaltaxamount = Convert.ToDecimal(totrdr["TotalTaxAmount"]);
                                    totalamount = Convert.ToDecimal(totrdr["TotalAmount"]);
                                    totalinvoiceNetamount = totalamount;
                                }
                            }
                            con.Close();
                        }

                        // ***************** Insertion for DB_CR_NOTE ************************//
                        string upsert_qry = @"
                                    IF EXISTS (SELECT 1 FROM DB_CR_NOTE WHERE DB_CR_NO = @DB_CR_NO)
                                    BEGIN
                                        -- Update totals only
                                        UPDATE DB_CR_NOTE
                                        SET
                                            TOTAL_QTY = @TOTAL_QTY,
                                            TOTAL_PRICE_AMT = @TOTAL_PRICE_AMT,
                                            SGST_RATE = @SGST_RATE,
                                            CGST_RATE = @CGST_RATE,
                                            IGST_RATE = @IGST_RATE,
                                            TOTAL_TAX_AMOUNT = @TOTAL_TAX_AMOUNT,
                                            TOTAL_NET_AMOUNT = @TOTAL_NET_AMOUNT,
                                            TIME_STAMP = @TIME_STAMP
                                        WHERE DB_CR_NO = @DB_CR_NO
                                    END
                                    ELSE
                                    BEGIN
                                        -- Insert all details
                                        INSERT INTO DB_CR_NOTE
                                            ([PO_NO],[INV_NO], GR_NO, DB_CR_NO, DB_CR_DATE, DB_CR_PREFIX,
                                             COMP_NAME, COMP_ID, COMP_ADDR, STATE, CODE, GST_NO,
                                             TOTAL_QTY, TOTAL_PRICE_AMT,
                                             SGST_RATE, CGST_RATE, IGST_RATE,
                                             TOTAL_TAX_AMOUNT, TOTAL_NET_AMOUNT, USER_STAMP, TIME_STAMP, VEHICLE_NO, DOC_TYPE, INVOICE_TYPE,NOTE_TYPE,REASON)
                                        VALUES
                                            (@PO_NO,@INV_NO, @GR_NO, @DB_CR_NO, @DB_CR_DATE, @DB_CR_PREFIX,
                                             @COMP_NAME, @COMP_ID, @COMP_ADDR, @STATE, @CODE, @GST_NO,
                                             @TOTAL_QTY,@TOTAL_PRICE_AMT,
                                             @SGST_RATE, @CGST_RATE, @IGST_RATE,
                                             @TOTAL_TAX_AMOUNT, @TOTAL_NET_AMOUNT, @USER_STAMP, @TIME_STAMP, @VEHICLE_NO, @DOC_TYPE, @INVOICE_TYPE,@NOTE_TYPE,@REASON)
                                    END";
                        using (SqlCommand cmd = new SqlCommand(upsert_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@PO_NO", headerPoNo);
                            cmd.Parameters.AddWithValue("@INV_NO", headerInvNo);
                            cmd.Parameters.AddWithValue("@GR_NO", headerGrNo);
                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                            cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);
                            cmd.Parameters.AddWithValue("@DB_CR_PREFIX", crdrPrefix);
                            cmd.Parameters.AddWithValue("@COMP_NAME", headerCompname);
                            cmd.Parameters.AddWithValue("@COMP_ID", headerComiId);
                            cmd.Parameters.AddWithValue("@COMP_ADDR", headerCompAddress);
                            cmd.Parameters.AddWithValue("@STATE", headerState);
                            cmd.Parameters.AddWithValue("@CODE", headerStateCode);
                            cmd.Parameters.AddWithValue("@GST_NO", headerGST);
                            // Total values (always updated or inserted)
                            cmd.Parameters.AddWithValue("@TOTAL_QTY", totalqty);
                            cmd.Parameters.AddWithValue("@TOTAL_PRICE_AMT", totalprice);
                            cmd.Parameters.AddWithValue("@SGST_RATE", sgstamount);
                            cmd.Parameters.AddWithValue("@CGST_RATE", cgstamount);
                            cmd.Parameters.AddWithValue("@IGST_RATE", igstamount);
                            cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", totaltaxamount);
                            cmd.Parameters.AddWithValue("@TOTAL_NET_AMOUNT", totalinvoiceNetamount);
                            cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@VEHICLE_NO", headerVehicleNo);
                            cmd.Parameters.AddWithValue("@DOC_TYPE", doctype.Trim());
                            cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype.Trim());
                            cmd.Parameters.AddWithValue("@NOTE_TYPE", grnno7);
                            cmd.Parameters.AddWithValue("@REASON", reason7);
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }

                        ClearAllGrids();
                        Template(headerComiId.ToString(), crdrNo);
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
                        string successMsg = "Data saved successfully!";
                        ScriptManager.RegisterStartupScript(this, GetType(), "saveSuccess",
                            $"alert('{successMsg}');", true);
                        // OR better looking (if you use bootstrap/sweetalert)
                        // ScriptManager.RegisterStartupScript(this, GetType(), "saveSuccess",
                        // $"Swal.fire('Success!', 'Data saved successfully!', 'success');", true);
                        // 2. Clear ALL grids immediately after save
                        Response.Redirect(Request.RawUrl); // ← important
                    }
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
            }
            else
            {
                try
                {
                    string invtype = "SALESINVOICE";

                    if (reason == "PRICE_DIFF")
                    {
                        if (rbCreditNote.Checked == true)
                        {
                            crDRNoteNo = SalesGetNextCNNo();
                            //OUTPUT: 25 / 26 - CN001
                            crdrPrefix = "CNS";
                            doctype = "CREDITNOTE";
                        }
                        else
                        {
                            crDRNoteNo = SalesGetNextDNNo();
                            //OUTPUT: 25 / 26 - DN001
                            crdrPrefix = "DNS";
                            doctype = "DEBITNOTE";
                        }

                        crdrNo = crDRNoteNo.ToString();
                        creditDate = DateTime.Now;

                        foreach (GridViewRow row in Gridview3.Rows)
                        {
                            System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect");

                            if (chk != null && chk.Checked)
                            {
                                anySelected = true;
                                // BoundField values
                                invNo = row.Cells[2].Text.Trim();
                                partNo = row.Cells[3].Text.Trim();
                                partName = row.Cells[4].Text.Trim();
                                invQty = row.Cells[5].Text.Trim();
                                oldRate = row.Cells[6].Text.Trim();

                                // Rejected Qty (TextBox)
                                string uomQry = @"SELECT UOM FROM PART_MASTER WHERE PART_NO = @PARTNO";

                                using (SqlCommand cmdUom = new SqlCommand(uomQry, con_SOMS))
                                {
                                    cmdUom.Parameters.Add("@PARTNO", SqlDbType.VarChar).Value = partNo;

                                    if (con_SOMS.State != ConnectionState.Open)
                                        con_SOMS.Open();

                                    object result = cmdUom.ExecuteScalar();
                                    if (result != null)
                                    {
                                        UOM = result.ToString();
                                    }
                                }

                                // NEW RATE (TextBox)
                                System.Web.UI.WebControls.TextBox txtNewRate = row.FindControl("txtNewRategrid3") as System.Web.UI.WebControls.TextBox;
                                decimal newRate = 0;
                                if (txtNewRate != null)
                                {
                                    decimal.TryParse(txtNewRate.Text.Trim(), out newRate);
                                }

                                // RATE DIFFERENCE (Label)
                                Label lblRateDiff = row.FindControl("lblRateDiffgrid3") as Label;
                                decimal rateDiff = 0;
                                if (lblRateDiff != null)
                                {
                                    decimal.TryParse(lblRateDiff.Text.Trim(), out rateDiff);
                                }

                                // TOTAL AMOUNT (Label)
                                Label lblTotalAmt = row.FindControl("lblTotalAmtgrid3") as Label;
                                totalAmount = 0;
                                if (lblTotalAmt != null)
                                {
                                    decimal.TryParse(lblTotalAmt.Text.Trim(), out totalAmount);
                                }

                                // 🔥 Calculations
                                GrandTotal += totalAmount;

                                // Assign final values
                                qty = Convert.ToDecimal(invQty);
                                Rate = newRate;
                                Amount = totalAmount;

                                try
                                {
                                    try
                                    {
                                        int invoiceNo = Convert.ToInt32(invNo.Split('-')[1]);

                                        string qry = @"
                                            SELECT 
                                                I.PO_NO, 
                                                I.COMP_ID, 
                                                I.CHAPTER, 
                                                I.VEHICLE_NO, 
                                                MPD.SGST_PER, 
                                                MPD.CGST_PER, 
                                                MPD.IGST_PER, 
                                                MPD.SGST_AMOUNT, 
                                                MPD.CGST_AMOUNT, 
                                                MPD.IGST_AMOUNT
                                            FROM INVOICE I
                                            INNER JOIN MULTI_PART_DETAILS MPD
                                                ON MPD.INVOICE_NO = I.S_INVOICE_NO
                                            WHERE I.S_INVOICE_NO = @INVNO";


                                        using (SqlCommand cmd1 = new SqlCommand(qry, con_SOMS))
                                        {
                                            cmd1.Parameters.Add("@INVNO", SqlDbType.Int).Value = invoiceNo;

                                            if (con_SOMS.State != ConnectionState.Open)
                                                con_SOMS.Open();

                                            using (SqlDataReader rdr = cmd1.ExecuteReader())
                                            {
                                                while (rdr.Read())
                                                {
                                                    PoNo = rdr["PO_NO"].ToString();
                                                    comiId = rdr["COMP_ID"].ToString();
                                                    HSNCode = rdr["CHAPTER"].ToString();
                                                    vehicleNo = rdr["VEHICLE_NO"].ToString();

                                                    Sgstper = rdr["SGST_PER"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["SGST_PER"]);
                                                    Cgstper = rdr["CGST_PER"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["CGST_PER"]);
                                                    Igstper = rdr["IGST_PER"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["IGST_PER"]);

                                                    //SgstRate = rdr["SGST_AMOUNT"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["SGST_AMOUNT"]);
                                                    //CgstRate = rdr["CGST_AMOUNT"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["CGST_AMOUNT"]);
                                                    //IgstRate = rdr["IGST_AMOUNT"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["IGST_AMOUNT"]);
                                                    if (Igstper > 0)
                                                    {
                                                        // Only IGST
                                                        IgstRate = (Amount * Igstper) / 100;
                                                    }
                                                    else
                                                    {
                                                        // SGST + CGST
                                                        SgstRate = (Amount * Sgstper) / 100;
                                                        CgstRate = (Amount * Cgstper) / 100;
                                                    }

                                                    TaxAmount = SgstRate + CgstRate + IgstRate;
                                                    totalInvoiceAmount = Amount + TaxAmount;
                                                }
                                            }

                                            con_SOMS.Close();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Utilities.LogErrors(ex);
                                    }

                                    string query = @"
                                        SELECT CLIENT_NAME, ADDRESS_1, ADDRESS_2, ADDRESS_3, ADDRESS_4,
                                               TNGST_NO, RANGE, DIVISION,
                                               DEL_COMPANY, DEL_ADD1, DEL_ADD2, DEL_ADD3, DEL_ADD4,
                                               DEL_GST, LOCATION
                                        FROM CLIENT_MASTER
                                        WHERE CLIENT_ID = @ClientID";
                                    using (SqlConnection con_SOMS = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
                                    {
                                        using (SqlCommand cmd = new SqlCommand(query, con_SOMS))
                                        {
                                            cmd.Parameters.AddWithValue("@ClientID", comiId);

                                            con_SOMS.Open();
                                            using (SqlDataReader rdr1 = cmd.ExecuteReader())
                                            {
                                                if (rdr1.Read())
                                                {
                                                    compname = rdr1["CLIENT_NAME"].ToString();
                                                    Address2 = rdr1["ADDRESS_1"].ToString();
                                                    Address3 = rdr1["ADDRESS_2"].ToString();
                                                    Address4 = rdr1["ADDRESS_3"].ToString() + " " + rdr1["ADDRESS_4"].ToString();
                                                    GST = rdr1["TNGST_NO"].ToString();
                                                    State = rdr1["RANGE"].ToString();
                                                    stateCode = rdr1["DIVISION"].ToString();

                                                    compAddress = Address2 + " " + Address3 + " " + Address4;

                                                    delcompname = rdr1["DEL_COMPANY"].ToString();
                                                    delAddress2 = rdr1["DEL_ADD1"].ToString();
                                                    delAddress3 = rdr1["DEL_ADD2"].ToString();
                                                    delAddress4 = rdr1["DEL_ADD3"].ToString() + " " + rdr1["DEL_ADD4"].ToString();
                                                    delState = rdr1["LOCATION"].ToString();

                                                    delGST = rdr1["DEL_GST"].ToString();
                                                    if (!string.IsNullOrEmpty(delGST) && delGST.Length >= 2)
                                                    {
                                                        delStateCode = delGST.Substring(0, 2);
                                                    }
                                                }
                                            }
                                            con_SOMS.Close();
                                        }
                                    }

                                    try
                                    {
                                        // 1️⃣ Insertion into DB_CR_NOTE_DETAILS
                                        string crdr_qry = @"
                                        INSERT INTO DB_CR_NOTE_DETAILS
                                            ([PO_NO],[INV_DC_NO],[DB_CR_NO],[DB_CR_DATE],
                                             [PART_NO],[PART_NAME],[HSN_CODE],[UOM],
                                             [INV_QTY],[ACTUAL_QTY],[QTY],
                                             [OLD_RATE],[NEW_RATE],[RATE_DIFFERENCE],
                                             [SGST_PER],[CGST_PER],[IGST_PER],
                                             [SGST_RATE],[CGST_RATE],[IGST_RATE],
                                             [TOTAL_PRICE],[TOTAL_TAX_AMOUNT],[TOTAL_AMOUNT],
                                             [INVOICE_TYPE],[DOC_TYPE])
                                        VALUES
                                            (@PO_NO,@INV_DC_NO,@DB_CR_NO,@DB_CR_DATE,
                                             @PART_NO,@PART_NAME,@HSN_CODE,@UOM,
                                             @INV_QTY,@ACTUAL_QTY,@QTY,
                                             @OLDRATE,@NEWRATE,@RATEDIFFERENCE,
                                             @SGST_PER,@CGST_PER,@IGST_PER,
                                             @SGST_RATE,@CGST_RATE,@IGST_RATE,
                                             @TOTAL_PRICE,@TOTAL_TAX_AMOUNT,@TOTAL_AMOUNT,
                                             @INVOICE_TYPE,@DOC_TYPE)";

                                        using (SqlCommand cmd = new SqlCommand(crdr_qry, con_SOMS))
                                        {
                                            if (con_SOMS.State != ConnectionState.Open)
                                                con_SOMS.Open();

                                            // Parameters
                                            cmd.Parameters.AddWithValue("@PO_NO", PoNo);
                                            cmd.Parameters.AddWithValue("@INV_DC_NO", invNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);
                                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                                            cmd.Parameters.AddWithValue("@PART_NAME", partName);
                                            cmd.Parameters.AddWithValue("@HSN_CODE", HSNCode);
                                            cmd.Parameters.AddWithValue("@UOM", UOM);
                                            cmd.Parameters.AddWithValue("@INV_QTY", Convert.ToDecimal(invQty));
                                            cmd.Parameters.AddWithValue("@ACTUAL_QTY", Convert.ToDecimal(invQty));
                                            cmd.Parameters.AddWithValue("@QTY", Convert.ToDecimal(invQty));
                                            cmd.Parameters.AddWithValue("@OLDRATE", oldRate);
                                            cmd.Parameters.AddWithValue("@NEWRATE", newRate);
                                            cmd.Parameters.AddWithValue("@RATEDIFFERENCE", rateDiff);
                                            cmd.Parameters.AddWithValue("@SGST_PER", Sgstper);
                                            cmd.Parameters.AddWithValue("@CGST_PER", Cgstper);
                                            cmd.Parameters.AddWithValue("@IGST_PER", Igstper);
                                            cmd.Parameters.AddWithValue("@SGST_RATE", SgstRate);
                                            cmd.Parameters.AddWithValue("@CGST_RATE", CgstRate);
                                            cmd.Parameters.AddWithValue("@IGST_RATE", IgstRate);
                                            cmd.Parameters.AddWithValue("@TOTAL_PRICE", totalAmount);
                                            cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", TaxAmount);
                                            cmd.Parameters.AddWithValue("@TOTAL_AMOUNT", totalInvoiceAmount);
                                            cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype);
                                            cmd.Parameters.AddWithValue("@DOC_TYPE", doctype);

                                            cmd.ExecuteNonQuery();
                                            con_SOMS.Close();
                                        }
                                        // 2️⃣ Compute Totals from DB_CR_NOTE_DETAILS
                                        string tot_qry = @"
                                        SELECT  
                                            SUM(QTY) AS TotalQty,
                                            SUM(SGST_RATE) AS SGSTAmount,
                                            SUM(CGST_RATE) AS CGSTAmount,
                                            SUM(IGST_RATE) AS IGSTAmount,
                                            SUM(TOTAL_PRICE) AS TotalPrice,
                                            SUM(TOTAL_TAX_AMOUNT) AS TotalTaxAmount,
                                            SUM(TOTAL_AMOUNT) AS TotalAmount
                                        FROM DB_CR_NOTE_DETAILS
                                        WHERE [DB_CR_NO] = @CRDR_NO";

                                        using (SqlCommand totCmd = new SqlCommand(tot_qry, con_SOMS))
                                        {
                                            totCmd.Parameters.AddWithValue("@CRDR_NO", crdrNo);

                                            if (con_SOMS.State != ConnectionState.Open)
                                                con_SOMS.Open();

                                            using (SqlDataReader totrdr = totCmd.ExecuteReader())
                                            {
                                                if (totrdr.Read())
                                                {
                                                    totalqty = totrdr["TotalQty"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalQty"]) : 0;
                                                    sgstamount = totrdr["SGSTAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["SGSTAmount"]) : 0;
                                                    cgstamount = totrdr["CGSTAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["CGSTAmount"]) : 0;
                                                    igstamount = totrdr["IGSTAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["IGSTAmount"]) : 0;
                                                    totalprice = totrdr["TotalPrice"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalPrice"]) : 0;
                                                    totaltaxamount = totrdr["TotalTaxAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalTaxAmount"]) : 0;
                                                    totalamount = totrdr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalAmount"]) : 0;

                                                    totalinvoiceNetamount = totalamount;
                                                }
                                            }
                                            con_SOMS.Close();
                                        }

                                        // 3️⃣ Upsert into DB_CR_NOTE
                                        string upsert_qry = @"
                                            IF EXISTS (SELECT 1 FROM DB_CR_NOTE WHERE DB_CR_NO = @DB_CR_NO)
                                            BEGIN
                                                -- Update totals only
                                                UPDATE DB_CR_NOTE
                                                SET
                                                    TOTAL_QTY = @TOTAL_QTY,
                                                    TOTAL_PRICE_AMT = @TOTAL_PRICE_AMT,
                                                    SGST_RATE = @SGST_RATE,
                                                    CGST_RATE = @CGST_RATE,
                                                    IGST_RATE = @IGST_RATE,
                                                    TOTAL_TAX_AMOUNT = @TOTAL_TAX_AMOUNT,
                                                    TOTAL_NET_AMOUNT = @TOTAL_NET_AMOUNT,
                                                    TIME_STAMP = @TIME_STAMP
                                                WHERE DB_CR_NO = @DB_CR_NO
                                            END
                                            ELSE
                                            BEGIN
                                                -- Insert all details
                                                INSERT INTO DB_CR_NOTE
                                                    ([PO_NO],[INV_NO],[DB_CR_NO],[DB_CR_DATE],[DB_CR_PREFIX],
                                                     COMP_NAME, COMP_ID, COMP_ADDR, STATE, CODE, GST_NO,
                                                     [TOTAL_QTY],[TOTAL_PRICE_AMT],
                                                     SGST_RATE, CGST_RATE, IGST_RATE,
                                                     TOTAL_TAX_AMOUNT,[TOTAL_NET_AMOUNT],USER_STAMP,TIME_STAMP,VEHICLE_NO,DOC_TYPE,INVOICE_TYPE,NOTE_TYPE,REASON)
                                                VALUES
                                                    (@PO_NO,@INV_NO,@DB_CR_NO,@DB_CR_DATE,@DB_CR_PREFIX,
                                                     @COMP_NAME,@COMP_ID,@COMP_ADDR,@STATE,@CODE,@GST_NO,
                                                     @TOTAL_QTY,@TOTAL_PRICE_AMT,
                                                     @SGST_RATE,@CGST_RATE,@IGST_RATE,
                                                     @TOTAL_TAX_AMOUNT,@TOTAL_NET_AMOUNT,@USER_STAMP,@TIME_STAMP,@VEHICLE_NO,@DOC_TYPE,@INVOICE_TYPE,@NOTE_TYPE,@REASON)
                                            END";

                                        using (SqlCommand cmd = new SqlCommand(upsert_qry, con_SOMS))
                                        {
                                            cmd.Parameters.AddWithValue("@PO_NO", PoNo);
                                            cmd.Parameters.AddWithValue("@INV_NO", invNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                                            cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);
                                            cmd.Parameters.AddWithValue("@DB_CR_PREFIX", crdrPrefix);
                                            cmd.Parameters.AddWithValue("@COMP_NAME", compname);
                                            cmd.Parameters.AddWithValue("@COMP_ID", comiId);
                                            cmd.Parameters.AddWithValue("@COMP_ADDR", compAddress);
                                            cmd.Parameters.AddWithValue("@STATE", State);
                                            cmd.Parameters.AddWithValue("@CODE", stateCode);
                                            cmd.Parameters.AddWithValue("@GST_NO", GST);

                                            // Totals (updated or inserted)
                                            cmd.Parameters.AddWithValue("@TOTAL_QTY", totalqty);
                                            cmd.Parameters.AddWithValue("@TOTAL_PRICE_AMT", totalprice);
                                            cmd.Parameters.AddWithValue("@SGST_RATE", sgstamount);
                                            cmd.Parameters.AddWithValue("@CGST_RATE", cgstamount);
                                            cmd.Parameters.AddWithValue("@IGST_RATE", igstamount);
                                            cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", totaltaxamount);
                                            cmd.Parameters.AddWithValue("@TOTAL_NET_AMOUNT", totalinvoiceNetamount);

                                            cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                            cmd.Parameters.AddWithValue("@VEHICLE_NO", vehicleNo);
                                            cmd.Parameters.AddWithValue("@DOC_TYPE", doctype.Trim());
                                            cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype);
                                            cmd.Parameters.AddWithValue("@NOTE_TYPE", grnno7);
                                            cmd.Parameters.AddWithValue("@REASON", reason7);
                                            if (con_SOMS.State != ConnectionState.Open)
                                                con_SOMS.Open();

                                            cmd.ExecuteNonQuery();
                                            con_SOMS.Close();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Utilities.LogErrors(ex);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Utilities.LogErrors(ex);
                                }
                            }

                        }
                        if (!anySelected)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Please Select Atleast One Item Before Save";
                            return;
                        }
                        else
                        {
                            ClearAllGrids();
                            //SalesTemplate(comiId.ToString(), crdrNo);

                            Response.Redirect(Request.RawUrl);   // ← important


                        }

                    }
                    else                              // Part Rejection Gird
                    {

                        if (rbCreditNote.Checked == true)
                        {
                            crDRNoteNo = SalesGetNextCNNo();
                            //OUTPUT: 25 / 26 - CN001
                            crdrPrefix = "CNS";
                            doctype = "CREDITNOTE";
                        }
                        else
                        {
                            crDRNoteNo = SalesGetNextDNNo();
                            //OUTPUT: 25 / 26 - DN001
                            crdrPrefix = "DNS";
                            doctype = "DEBITNOTE";
                        }

                        crdrNo = crDRNoteNo.ToString();
                        creditDate = DateTime.Now;
                        foreach (GridViewRow row in Gridview4.Rows)
                        {
                            System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect");

                            if (chk != null && chk.Checked)
                            {
                                anySelected = true;
                                invNo = row.Cells[2].Text.Trim();
                                partNo = row.Cells[3].Text.Trim();
                                partName = row.Cells[4].Text.Trim();
  

                                string uomQry = @"SELECT UOM FROM PART_MASTER WHERE PART_NO = @PARTNO";

                                using (SqlCommand cmdUom = new SqlCommand(uomQry, con_SOMS))
                                {
                                    cmdUom.Parameters.Add("@PARTNO", SqlDbType.VarChar).Value = partNo;

                                    if (con_SOMS.State != ConnectionState.Open)
                                        con_SOMS.Open();

                                    object result = cmdUom.ExecuteScalar();
                                    if (result != null)
                                    {
                                        UOM = result.ToString();
                                    }
                                }
                                // Decimals
                                decimal invQty1 = 0;
                                decimal actualQty1 = 0;
                                decimal rate1 = 0;
                                decimal rejectedQty1 = 0;
                                decimal rejectedAmount = 0;

                                decimal.TryParse(row.Cells[5].Text, out invQty1);
                                decimal.TryParse(row.Cells[6].Text, out actualQty1);
                                decimal.TryParse(row.Cells[7].Text, out rate1);

                                System.Web.UI.WebControls.TextBox txtRejectedQty = row.FindControl("txtRecQtygrid4") as System.Web.UI.WebControls.TextBox;
                                if (txtRejectedQty != null)
                                {
                                    decimal.TryParse(txtRejectedQty.Text.Trim(), out rejectedQty1);
                                }

                                Label lblRejectedAmount = row.FindControl("rejectedAmountgrid4") as Label;
                                if (lblRejectedAmount != null)
                                {
                                    decimal.TryParse(lblRejectedAmount.Text.Trim(), out rejectedAmount);
                                }

                                try
                                {
                                    int invoiceNo = Convert.ToInt32(invNo.Split('-')[1]);

                                    string qry = @"
                                            SELECT 
                                                I.PO_NO, 
                                                I.COMP_ID, 
                                                I.CHAPTER, 
                                                I.VEHICLE_NO, 
                                                MPD.SGST_PER, 
                                                MPD.CGST_PER, 
                                                MPD.IGST_PER, 
                                                MPD.SGST_AMOUNT, 
                                                MPD.CGST_AMOUNT, 
                                                MPD.IGST_AMOUNT
                                            FROM INVOICE I
                                            INNER JOIN MULTI_PART_DETAILS MPD
                                                ON MPD.INVOICE_NO = I.S_INVOICE_NO
                                            WHERE I.S_INVOICE_NO = @INVNO";

                                    using (SqlCommand cmd1 = new SqlCommand(qry, con_SOMS))
                                    {
                                        cmd1.Parameters.Add("@INVNO", SqlDbType.Int).Value = invoiceNo;

                                        if (con_SOMS.State != ConnectionState.Open)
                                            con_SOMS.Open();

                                        using (SqlDataReader rdr = cmd1.ExecuteReader())
                                        {
                                            while (rdr.Read())
                                            {
                                                PoNo = rdr["PO_NO"].ToString();
                                                comiId = rdr["COMP_ID"].ToString();
                                                HSNCode = rdr["CHAPTER"].ToString();
                                                vehicleNo = rdr["VEHICLE_NO"].ToString();

                                                Sgstper = rdr["SGST_PER"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["SGST_PER"]);
                                                Cgstper = rdr["CGST_PER"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["CGST_PER"]);
                                                Igstper = rdr["IGST_PER"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["IGST_PER"]);

                                                //SgstRate = rdr["SGST_AMOUNT"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["SGST_AMOUNT"]);
                                                //CgstRate = rdr["CGST_AMOUNT"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["CGST_AMOUNT"]);
                                                //IgstRate = rdr["IGST_AMOUNT"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["IGST_AMOUNT"]);
                                                if (Igstper > 0)
                                                {
                                                    // Only IGST
                                                    IgstRate = (rejectedAmount * Igstper) / 100;
                                                }
                                                else
                                                {
                                                    // SGST + CGST
                                                    SgstRate = (rejectedAmount * Sgstper) / 100;
                                                    CgstRate = (rejectedAmount * Cgstper) / 100;
                                                }

                                                TaxAmount = SgstRate + CgstRate + IgstRate;
                                                totalInvoiceAmount = rejectedAmount + TaxAmount;
                                            }
                                        }

                                        con_SOMS.Close();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Utilities.LogErrors(ex);
                                }

                                string query = @"
                                        SELECT CLIENT_NAME, ADDRESS_1, ADDRESS_2, ADDRESS_3, ADDRESS_4,
                                               TNGST_NO, RANGE, DIVISION,
                                               DEL_COMPANY, DEL_ADD1, DEL_ADD2, DEL_ADD3, DEL_ADD4,
                                               DEL_GST, LOCATION
                                        FROM CLIENT_MASTER
                                        WHERE CLIENT_ID = @ClientID";
                                using (SqlConnection con_SOMS = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
                                {
                                    using (SqlCommand cmd = new SqlCommand(query, con_SOMS))
                                    {
                                        cmd.Parameters.AddWithValue("@ClientID", comiId);

                                        con_SOMS.Open();
                                        using (SqlDataReader rdr1 = cmd.ExecuteReader())
                                        {
                                            if (rdr1.Read())
                                            {
                                                compname = rdr1["CLIENT_NAME"].ToString();
                                                Address2 = rdr1["ADDRESS_1"].ToString();
                                                Address3 = rdr1["ADDRESS_2"].ToString();
                                                Address4 = rdr1["ADDRESS_3"].ToString() + " " + rdr1["ADDRESS_4"].ToString();
                                                GST = rdr1["TNGST_NO"].ToString();
                                                State = rdr1["RANGE"].ToString();
                                                stateCode = rdr1["DIVISION"].ToString();

                                                compAddress = Address2 + " " + Address3 + " " + Address4;

                                                delcompname = rdr1["DEL_COMPANY"].ToString();
                                                delAddress2 = rdr1["DEL_ADD1"].ToString();
                                                delAddress3 = rdr1["DEL_ADD2"].ToString();
                                                delAddress4 = rdr1["DEL_ADD3"].ToString() + " " + rdr1["DEL_ADD4"].ToString();
                                                delState = rdr1["LOCATION"].ToString();

                                                delGST = rdr1["DEL_GST"].ToString();
                                                if (!string.IsNullOrEmpty(delGST) && delGST.Length >= 2)
                                                {
                                                    delStateCode = delGST.Substring(0, 2);
                                                }
                                            }
                                        }
                                        con_SOMS.Close();
                                    }
                                }

                                try
                                {
                                    // 1️⃣ Insertion into DB_CR_NOTE_DETAILS
                                    string crdr_qry = @"
                                        INSERT INTO DB_CR_NOTE_DETAILS
                                            ([PO_NO],[INV_DC_NO],[DB_CR_NO],[DB_CR_DATE],
                                             [PART_NO],[PART_NAME],[HSN_CODE],[UOM],
                                             [INV_QTY],[ACTUAL_QTY],[QTY],
                                             [RATE_DIFFERENCE],
                                             [SGST_PER],[CGST_PER],[IGST_PER],
                                             [SGST_RATE],[CGST_RATE],[IGST_RATE],
                                             [TOTAL_PRICE],[TOTAL_TAX_AMOUNT],[TOTAL_AMOUNT],
                                             [INVOICE_TYPE],[DOC_TYPE],REJECTED_AMOUNT)
                                        VALUES
                                            (@PO_NO,@INV_DC_NO,@DB_CR_NO,@DB_CR_DATE,
                                             @PART_NO,@PART_NAME,@HSN_CODE,@UOM,
                                             @INV_QTY,@ACTUAL_QTY,@QTY,
                                             @RATEDIFFERENCE,
                                             @SGST_PER,@CGST_PER,@IGST_PER,
                                             @SGST_RATE,@CGST_RATE,@IGST_RATE,
                                             @TOTAL_PRICE,@TOTAL_TAX_AMOUNT,@TOTAL_AMOUNT,
                                             @INVOICE_TYPE,@DOC_TYPE,@REJECTED_AMOUNT)";

                                    using (SqlCommand cmd = new SqlCommand(crdr_qry, con_SOMS))
                                    {
                                        if (con_SOMS.State != ConnectionState.Open)
                                            con_SOMS.Open();

                                        // Parameters
                                        cmd.Parameters.AddWithValue("@PO_NO", PoNo);
                                        cmd.Parameters.AddWithValue("@INV_DC_NO", invNo);
                                        cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                                        cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);
                                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                                        cmd.Parameters.AddWithValue("@PART_NAME", partName);
                                        cmd.Parameters.AddWithValue("@HSN_CODE", HSNCode);
                                        cmd.Parameters.AddWithValue("@UOM", UOM);
                                        cmd.Parameters.AddWithValue("@INV_QTY", Convert.ToDecimal(invQty1));
                                        cmd.Parameters.AddWithValue("@ACTUAL_QTY", Convert.ToDecimal(invQty1));
                                        cmd.Parameters.AddWithValue("@QTY", Convert.ToDecimal(rejectedQty1));
                                        cmd.Parameters.AddWithValue("@RATEDIFFERENCE", rate1);
                                        cmd.Parameters.AddWithValue("@SGST_PER", Sgstper);
                                        cmd.Parameters.AddWithValue("@CGST_PER", Cgstper);
                                        cmd.Parameters.AddWithValue("@IGST_PER", Igstper);
                                        cmd.Parameters.AddWithValue("@SGST_RATE", SgstRate);
                                        cmd.Parameters.AddWithValue("@CGST_RATE", CgstRate);
                                        cmd.Parameters.AddWithValue("@IGST_RATE", IgstRate);
                                        cmd.Parameters.AddWithValue("@TOTAL_PRICE", rejectedAmount);
                                        cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", TaxAmount);
                                        cmd.Parameters.AddWithValue("@TOTAL_AMOUNT", totalInvoiceAmount);
                                        cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype);
                                        cmd.Parameters.AddWithValue("@DOC_TYPE", doctype);
                                        cmd.Parameters.AddWithValue("@REJECTED_AMOUNT", rejectedQty1);
                                        cmd.ExecuteNonQuery();
                                        con_SOMS.Close();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Utilities.LogErrors(ex);
                                }
                                try
                                {
                                    // 2️⃣ Compute Totals from DB_CR_NOTE_DETAILS
                                    string tot_qry = @"
                                    SELECT  
                                        SUM(QTY) AS TotalQty,
                                        SUM(SGST_RATE) AS SGSTAmount,
                                        SUM(CGST_RATE) AS CGSTAmount,
                                        SUM(IGST_RATE) AS IGSTAmount,
                                        SUM(TOTAL_PRICE) AS TotalPrice,
                                        SUM(TOTAL_TAX_AMOUNT) AS TotalTaxAmount,
                                        SUM(TOTAL_AMOUNT) AS TotalAmount
                                    FROM DB_CR_NOTE_DETAILS
                                    WHERE [DB_CR_NO] = @CRDR_NO";

                                    using (SqlCommand totCmd = new SqlCommand(tot_qry, con_SOMS))
                                    {
                                        totCmd.Parameters.AddWithValue("@CRDR_NO", crdrNo);

                                        if (con_SOMS.State != ConnectionState.Open)
                                            con_SOMS.Open();

                                        using (SqlDataReader totrdr = totCmd.ExecuteReader())
                                        {
                                            if (totrdr.Read())
                                            {
                                                totalqty = totrdr["TotalQty"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalQty"]) : 0;
                                                sgstamount = totrdr["SGSTAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["SGSTAmount"]) : 0;
                                                cgstamount = totrdr["CGSTAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["CGSTAmount"]) : 0;
                                                igstamount = totrdr["IGSTAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["IGSTAmount"]) : 0;
                                                totalprice = totrdr["TotalPrice"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalPrice"]) : 0;
                                                totaltaxamount = totrdr["TotalTaxAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalTaxAmount"]) : 0;
                                                totalamount = totrdr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(totrdr["TotalAmount"]) : 0;

                                                totalinvoiceNetamount = totalamount;
                                            }
                                        }
                                        con_SOMS.Close();
                                    }

                                    // 3️⃣ Upsert into DB_CR_NOTE
                                    string upsert_qry = @"
                                    IF EXISTS (SELECT 1 FROM DB_CR_NOTE WHERE DB_CR_NO = @DB_CR_NO)
                                    BEGIN
                                        -- Update totals only
                                        UPDATE DB_CR_NOTE
                                        SET
                                            TOTAL_QTY = @TOTAL_QTY,
                                            TOTAL_PRICE_AMT = @TOTAL_PRICE_AMT,
                                            SGST_RATE = @SGST_RATE,
                                            CGST_RATE = @CGST_RATE,
                                            IGST_RATE = @IGST_RATE,
                                            TOTAL_TAX_AMOUNT = @TOTAL_TAX_AMOUNT,
                                            TOTAL_NET_AMOUNT = @TOTAL_NET_AMOUNT,
                                            TIME_STAMP = @TIME_STAMP
                                        WHERE DB_CR_NO = @DB_CR_NO
                                    END
                                    ELSE
                                    BEGIN
                                        -- Insert all details
                                        INSERT INTO DB_CR_NOTE
                                            ([PO_NO],[INV_NO],[DB_CR_NO],[DB_CR_DATE],[DB_CR_PREFIX],
                                             COMP_NAME, COMP_ID, COMP_ADDR, STATE, CODE, GST_NO,
                                             [TOTAL_QTY],[TOTAL_PRICE_AMT],
                                             SGST_RATE, CGST_RATE, IGST_RATE,
                                             TOTAL_TAX_AMOUNT,[TOTAL_NET_AMOUNT],USER_STAMP,TIME_STAMP,VEHICLE_NO,DOC_TYPE,INVOICE_TYPE,NOTE_TYPE,REASON)
                                        VALUES
                                            (@PO_NO,@INV_NO,@DB_CR_NO,@DB_CR_DATE,@DB_CR_PREFIX,
                                             @COMP_NAME,@COMP_ID,@COMP_ADDR,@STATE,@CODE,@GST_NO,
                                             @TOTAL_QTY,@TOTAL_PRICE_AMT,
                                             @SGST_RATE,@CGST_RATE,@IGST_RATE,
                                             @TOTAL_TAX_AMOUNT,@TOTAL_NET_AMOUNT,@USER_STAMP,@TIME_STAMP,@VEHICLE_NO,@DOC_TYPE,@INVOICE_TYPE,@NOTE_TYPE,@REASON)
                                    END";

                                    using (SqlCommand cmd = new SqlCommand(upsert_qry, con_SOMS))
                                    {
                                        cmd.Parameters.AddWithValue("@PO_NO", PoNo);
                                        cmd.Parameters.AddWithValue("@INV_NO", invNo);
                                        cmd.Parameters.AddWithValue("@DB_CR_NO", crdrNo);
                                        cmd.Parameters.AddWithValue("@DB_CR_DATE", DateTime.Now);
                                        cmd.Parameters.AddWithValue("@DB_CR_PREFIX", crdrPrefix);
                                        cmd.Parameters.AddWithValue("@COMP_NAME", compname);
                                        cmd.Parameters.AddWithValue("@COMP_ID", comiId);
                                        cmd.Parameters.AddWithValue("@COMP_ADDR", compAddress);
                                        cmd.Parameters.AddWithValue("@STATE", State);
                                        cmd.Parameters.AddWithValue("@CODE", stateCode);
                                        cmd.Parameters.AddWithValue("@GST_NO", GST);

                                        // Totals (updated or inserted)
                                        cmd.Parameters.AddWithValue("@TOTAL_QTY", totalqty);
                                        cmd.Parameters.AddWithValue("@TOTAL_PRICE_AMT", totalprice);
                                        cmd.Parameters.AddWithValue("@SGST_RATE", sgstamount);
                                        cmd.Parameters.AddWithValue("@CGST_RATE", cgstamount);
                                        cmd.Parameters.AddWithValue("@IGST_RATE", igstamount);
                                        cmd.Parameters.AddWithValue("@TOTAL_TAX_AMOUNT", totaltaxamount);
                                        cmd.Parameters.AddWithValue("@TOTAL_NET_AMOUNT", totalinvoiceNetamount);

                                        cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                                        cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                        cmd.Parameters.AddWithValue("@VEHICLE_NO", vehicleNo);
                                        cmd.Parameters.AddWithValue("@DOC_TYPE", doctype.Trim());
                                        cmd.Parameters.AddWithValue("@INVOICE_TYPE", invtype);
                                        cmd.Parameters.AddWithValue("@NOTE_TYPE", grnno7);
                                        cmd.Parameters.AddWithValue("@REASON", reason7);
                                        if (con_SOMS.State != ConnectionState.Open)
                                            con_SOMS.Open();

                                        cmd.ExecuteNonQuery();
                                        con_SOMS.Close();
                                    }

                                }
                                catch (Exception ex)
                                {
                                    Utilities.LogErrors(ex);
                                }
                            }

                        }
                        if (!anySelected)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Please Select Atleast One Item Before Save";
                            return;
                        }
                        else
                        {
                            ClearAllGrids();
                            SalesTemplate(comiId.ToString(), crdrNo);
                            Response.Redirect(Request.RawUrl);   // ← important
                                                                 // OR better looking (if you use bootstrap/sweetalert)
                                                                 // ScriptManager.RegisterStartupScript(this, GetType(), "saveSuccess",
                                                                 //    $"Swal.fire('Success!', 'Data saved successfully!', 'success');", true);

                            // 2. Clear ALL grids immediately after save

                        }

                    }
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
            }

            BindHistory();
        }
        private void ClearAllGrids()
        {
            Gridview1.DataSource = null;
            Gridview1.DataBind();

            Gridview2.DataSource = null;
            Gridview2.DataBind();

            Gridview3.DataSource = null;
            Gridview3.DataBind();

            Gridview4.DataSource = null;
            Gridview4.DataBind();
            BindHistory();
        }

        public void SalesTemplate(string comiId, string crdrno)
        {
            DateTime crdrdateTime = DateTime.Now;
            string invGrno = "";
            string partNo = "";
            string partName = "";
            string rejectedQty = "";
            int serialno = 0; decimal Rate = 0;

            string compname = "";
            string Address1 = "";
            string Address2 = "";
            string Address3 = "";
            string GST = ""; string State = ""; string stateCode = "";

            string delcompname = ""; string delAddress1 = ""; string delAddress2 = ""; string delAddress3 = "";
            string delGST = ""; string delState = ""; string delStateCode = "";

            string PoNo = "";
            string HSNCode = "";
            string UOM = "";
            decimal Sgstper = 0;
            decimal SgstRate = 0;
            decimal Cgstper = 0;
            decimal CgstRate = 0;
            decimal Igstper = 0;
            decimal IgstRate = 0;
            string compAddress = "";

            string vehicleNo = "";
            string totalTaxWords = ""; string TotalInvoiceWords = "";

            decimal totalamount = 0;
            decimal totaltaxamount = 0;
            decimal totalInvoiceamount = 0;
            decimal totalprice = 0;

            #region
            this.DsReport = new System.Data.DataSet();

            DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

            InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(DateTime)));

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
            InvoiceTable.Columns.Add(new DataColumn("PART_NO", typeof(string)));

            InvoiceTable.Columns.Add(new DataColumn("SNo", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST9", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST8", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST7", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST6", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST5", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST4", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST3", typeof(decimal)));

            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST2", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("SGST_Rate", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("SGSTAmount", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("CGST_Rate", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("CGSTAmount", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("IGST_Rate", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("IGSTAmount", typeof(decimal)));

            InvoiceTable.Columns.Add(new DataColumn("TotalTaxableValue", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("TotalInvoiceAmount", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("VEHICLE_NO", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("TaxWords", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("InvoiceWords", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX30", typeof(string)));

            InvoiceTable.Columns.Add(new DataColumn("EX", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX1", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX2", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX3", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX4", typeof(byte[])));

            this.DsReport.Tables.Add(InvoiceTable);

            #endregion

            try
            {
                // 1️⃣ Fetch Customer Details
                string custQuery = @"
                    SELECT 
                        CLIENT_NAME, ADDRESS_1, ADDRESS_2, ADDRESS_3, ADDRESS_4,
                        TNGST_NO, RANGE, DIVISION,
                        DEL_COMPANY, DEL_ADD1, DEL_ADD2, DEL_ADD3, DEL_ADD4,
                        DEL_GST, LOCATION
                    FROM CLIENT_MASTER
                    WHERE [CLIENT_ID] = @COMP_ID";

                using (SqlCommand custCmd = new SqlCommand(custQuery, con_SOMS))
                {
                    custCmd.Parameters.AddWithValue("@COMP_ID", comiId);

                    if (con_SOMS.State != ConnectionState.Open)
                        con_SOMS.Open();

                    using (SqlDataReader rdr1 = custCmd.ExecuteReader())
                    {
                        if (rdr1.Read())
                        {
                            compname = rdr1["CLIENT_NAME"].ToString();
                            Address1 = rdr1["ADDRESS_1"].ToString();
                            Address2 = rdr1["ADDRESS_2"].ToString();
                            Address3 = rdr1["ADDRESS_3"].ToString() + " " + rdr1["ADDRESS_4"].ToString();
                            GST = rdr1["TNGST_NO"].ToString();
                            State = rdr1["RANGE"].ToString();
                            stateCode = rdr1["DIVISION"].ToString();

                            compAddress = $"{Address1} {Address2} {Address3}";

                            delcompname = rdr1["DEL_COMPANY"].ToString();
                            delAddress1 = rdr1["DEL_ADD1"].ToString();
                            delAddress2 = rdr1["DEL_ADD2"].ToString();
                            delAddress3 = rdr1["DEL_ADD3"].ToString() + " " + rdr1["DEL_ADD4"].ToString();
                            delState = rdr1["LOCATION"].ToString();

                            delGST = rdr1["DEL_GST"].ToString();
                            delStateCode = !string.IsNullOrEmpty(delGST) && delGST.Length >= 2 ? delGST.Substring(0, 2) : "";
                        }
                    }
                    con_SOMS.Close();
                }

                // 2️⃣ Fetch Credit/Debit Note Details
                string bindQuery = @"
                    SELECT 
                        DCD.DB_CR_NO, DCD.DB_CR_DATE, DCD.PO_NO, DCD.PART_NO, DCD.PART_NAME,
                        DCD.HSN_CODE, DCD.UOM, DCD.QTY, DCD.RATE_DIFFERENCE, DCD.TOTAL_PRICE,
                        DC.TOTAL_PRICE_AMT,
                        DCD.SGST_PER, DC.SGST_RATE, DCD.CGST_PER, DC.CGST_RATE,
                        DCD.IGST_PER, DC.IGST_RATE,
                        DC.TOTAL_TAX_AMOUNT, DC.TOTAL_NET_AMOUNT, DC.VEHICLE_NO,DC.NOTE_TYPE
                    FROM DB_CR_NOTE_DETAILS DCD
                    INNER JOIN DB_CR_NOTE DC ON DC.DB_CR_NO = DCD.DB_CR_NO
                    WHERE DC.DB_CR_NO = @DB_CR_NO";

                using (SqlCommand bindCmd = new SqlCommand(bindQuery, con_SOMS))
                {
                    bindCmd.Parameters.AddWithValue("@DB_CR_NO", crdrno);

                    if (con_SOMS.State != ConnectionState.Open)
                        con_SOMS.Open();

                    using (SqlDataReader bindrdr = bindCmd.ExecuteReader())
                    {
                        int serialNumber = 1;
                        while (bindrdr.Read())
                        {
                            serialno = serialNumber++;

                            crdrno = bindrdr["DB_CR_NO"].ToString();
                            crdrdateTime = bindrdr["DB_CR_DATE"] != DBNull.Value
                                            ? Convert.ToDateTime(bindrdr["DB_CR_DATE"])
                                            : DateTime.MinValue;

                            PoNo = bindrdr["PO_NO"].ToString();
                            partNo = bindrdr["PART_NO"].ToString();
                            partName = bindrdr["PART_NAME"].ToString();
                            HSNCode = bindrdr["HSN_CODE"].ToString();
                            UOM = bindrdr["UOM"].ToString();
                            rejectedQty = bindrdr["QTY"].ToString();

                            Rate = bindrdr["RATE_DIFFERENCE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["RATE_DIFFERENCE"]) : 0;
                            totalprice = bindrdr["TOTAL_PRICE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_PRICE"]) : 0;
                            totalamount = bindrdr["TOTAL_PRICE_AMT"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_PRICE_AMT"]) : 0;

                            Sgstper = bindrdr["SGST_PER"] != DBNull.Value ? Convert.ToDecimal(bindrdr["SGST_PER"]) : 0;
                            SgstRate = bindrdr["SGST_RATE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["SGST_RATE"]) : 0;

                            Cgstper = bindrdr["CGST_PER"] != DBNull.Value ? Convert.ToDecimal(bindrdr["CGST_PER"]) : 0;
                            CgstRate = bindrdr["CGST_RATE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["CGST_RATE"]) : 0;

                            Igstper = bindrdr["IGST_PER"] != DBNull.Value ? Convert.ToDecimal(bindrdr["IGST_PER"]) : 0;
                            IgstRate = bindrdr["IGST_RATE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["IGST_RATE"]) : 0;

                            totaltaxamount = bindrdr["TOTAL_TAX_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_TAX_AMOUNT"]) : 0;
                            totalInvoiceamount = bindrdr["TOTAL_NET_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_NET_AMOUNT"]) : 0;

                            vehicleNo = bindrdr["VEHICLE_NO"].ToString();

                            totalTaxWords = ConvertAmountToWords(totaltaxamount);
                            TotalInvoiceWords = ConvertAmountToWords(totalInvoiceamount);
                            invGrno = bindrdr["NOTE_TYPE"].ToString();


                            string fullAddress = "";
                            string panNo = "";
                            string gstNo = "";
                            string plantName = "";
                            string logo = "";
                            byte[] imageBytes = null;

                            string qry3 = "SELECT *, CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS FROM PLANT_MASTER;";
                            SqlDataReader rdr3 = Utilities.executeQuery(qry3);
                            while (rdr3.Read())
                            {
                                fullAddress = rdr3["ADDRESS"].ToString().Trim();
                                panNo = $"PAN NO: {rdr3["PAN_NO"].ToString().Trim()}";
                                gstNo = $"GSTIN NO: {rdr3["GST_NO"].ToString().Trim()}";
                                plantName = rdr3["PLANT_NAME"].ToString().Trim();
                                logo = Server.MapPath(rdr3["ATTR1"].ToString().Trim());
                                imageBytes = File.ReadAllBytes(logo);
                            }
                            rdr3.Close();


                            InvoiceTable.Rows.Add(
                                crdrno, crdrdateTime, compname, Address1, Address2, Address3, GST, State, stateCode,
                                delcompname, delAddress1, delAddress2, delAddress3, delGST, delState, delStateCode,
                                serialno, PoNo, partNo, partName, HSNCode, UOM, rejectedQty, Rate, totalprice, totalamount,
                                Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate,
                                totaltaxamount, totalInvoiceamount, vehicleNo, totalTaxWords, TotalInvoiceWords, invGrno,
                                fullAddress, panNo, gstNo, plantName, imageBytes
                            );
                        }
                    }
                    con_SOMS.Close();
                }

                // 3️⃣ Bind to RDLC Report
                //ReportDataSource datasource = new ReportDataSource("MUL_INV_HMI", this.DsReport.Tables[0].Copy());

                //ReportViewer1.LocalReport.ReportPath = rbCreditNote.Checked
                //    ? Server.MapPath("~/Account/CreditNote.rdlc")
                //    : Server.MapPath("~/Account/DebitNote.rdlc");

                //ReportViewer1.LocalReport.DataSources.Clear();
                //ReportViewer1.LocalReport.DataSources.Add(datasource);
                //ReportViewer1.LocalReport.Refresh();

                //byte[] bytes1 = ReportViewer1.LocalReport.Render("PDF");
                ReportDataSource datasource = new ReportDataSource(
    "MUL_INV_HMI",
    this.DsReport.Tables[0].Copy()
);

                ReportViewer1.LocalReport.ReportPath = rbCreditNote.Checked
                    ? Server.MapPath("~/Account/CreditNote.rdlc")
                    : Server.MapPath("~/Account/DebitNote.rdlc");

                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource);
                ReportViewer1.LocalReport.Refresh();

                // 🔥 Render PDF
                byte[] bytes = ReportViewer1.LocalReport.Render("PDF");

                // 🔥 Force Download
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";

                // File name as per selection
                string fileName = rbCreditNote.Checked
                    ? "CreditNote.pdf"
                    : "DebitNote.pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment; filename=" + fileName
                );

                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();

            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        public void Template(string comiId, string crdrno)
        {
            DateTime crdrdateTime = DateTime.Now;
            string invGrno = "";
            string partNo = "";
            string partName = "";
            string rejectedQty = "";
            int serialno = 0; decimal Rate = 0;

            string compname = "";
            string Address1 = "";
            string Address2 = "";
            string Address3 = "";
            string GST = ""; string State = ""; string stateCode = "";

            string delcompname = "";
            string delAddress1 = "";
            string delAddress2 = "";
            string delAddress3 = "";
            string delGST = ""; string delState = ""; string delStateCode = "";

            string PoNo = "";
            string HSNCode = "";
            string UOM = "";
            decimal Sgstper = 0;
            decimal SgstRate = 0;
            decimal Cgstper = 0;
            decimal CgstRate = 0;
            decimal Igstper = 0;
            decimal IgstRate = 0;
            string compAddress = "";

            string vehicleNo = "";
            string totalTaxWords = ""; string TotalInvoiceWords = "";

            decimal totalamount = 0;
            decimal totaltaxamount = 0;
            decimal totalInvoiceamount = 0;
            decimal totalprice = 0;

            string cndnCreatedDate = "";

            #region
            this.DsReport = new System.Data.DataSet();

            DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

            InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));
            //InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(DateTime)));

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
            InvoiceTable.Columns.Add(new DataColumn("PART_NO", typeof(string)));

            InvoiceTable.Columns.Add(new DataColumn("SNo", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST10", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST9", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST8", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST7", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST6", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST5", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST4", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST3", typeof(decimal)));

            InvoiceTable.Columns.Add(new DataColumn("AMORTISATIONCOST2", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("SGST_Rate", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("SGSTAmount", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("CGST_Rate", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("CGSTAmount", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("IGST_Rate", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("IGSTAmount", typeof(decimal)));

            InvoiceTable.Columns.Add(new DataColumn("TotalTaxableValue", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("TotalInvoiceAmount", typeof(decimal)));
            InvoiceTable.Columns.Add(new DataColumn("VEHICLE_NO", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("TaxWords", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("InvoiceWords", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX30", typeof(string)));
            
            InvoiceTable.Columns.Add(new DataColumn("EX", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX1", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX2", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX3", typeof(string)));
            InvoiceTable.Columns.Add(new DataColumn("EX4", typeof(byte[])));
            

            this.DsReport.Tables.Add(InvoiceTable);

            #endregion


            string query = "SELECT [COMP_NAME],[ADDRESS_1],[ADDRESS_2],[ADDRESS_3],[ADDRESS_4]," +
                                            "[TNGST_NO],[RANGE],[DIVISION]," +   // 👈 comma added here
                                            "[Del_COMP_NAME],[del_add1],[del_add2],[del_add3],[del_add4]," +
                                            "[D_GST],[Location] " +
                                            "FROM [CUSTOMER_MASTER] " +
                                            "WHERE [COMP_ID] = '" + comiId + "' ";

            SqlDataReader rdr1 = Utilities.executeQuery(query);
            if (rdr1.Read())
            {
                compname = rdr1["COMP_NAME"].ToString();
                Address1 = rdr1["ADDRESS_1"].ToString();
                Address2 = rdr1["ADDRESS_2"].ToString();
                Address3 = rdr1["ADDRESS_3"].ToString() + "" + rdr1["ADDRESS_4"].ToString();
                GST = rdr1["TNGST_NO"].ToString();
                State = rdr1["RANGE"].ToString();
                stateCode = rdr1["DIVISION"].ToString();

                compAddress = Address1 + "" + Address2 + " " + Address3;

                delcompname = rdr1["Del_COMP_NAME"].ToString();
                delAddress1 = rdr1["del_add1"].ToString();
                delAddress2 = rdr1["del_add2"].ToString();
                delAddress3 = rdr1["del_add3"].ToString() + "" + rdr1["del_add4"].ToString();
                delState = rdr1["Location"].ToString();

                delGST = rdr1["D_GST"].ToString();
                if (!string.IsNullOrEmpty(delGST) && delGST.Length >= 2)
                {
                    delStateCode = delGST.Substring(0, 2);
                }
            }

            try
            {
                string bindqry =
                    "SELECT " +
                    "DCD.DB_CR_NO, DCD.DB_CR_DATE, DCD.PO_NO, DCD.PART_NO, DCD.PART_NAME, " +
                    "DCD.HSN_CODE, DCD.UOM, DCD.QTY, DCD.RATE_DIFFERENCE, DCD.TOTAL_PRICE, " +
                    "DC.TOTAL_PRICE_AMT, " +
                    "DCD.SGST_PER, DC.SGST_RATE, DCD.CGST_PER, DC.CGST_RATE, " +
                    "DCD.IGST_PER, DC.IGST_RATE, " +
                    "DC.TOTAL_TAX_AMOUNT, DC.TOTAL_NET_AMOUNT, DC.VEHICLE_NO,DC.NOTE_TYPE, DC.TIME_STAMP " +
                    "FROM DB_CR_NOTE_DETAILS DCD " +
                    "INNER JOIN DB_CR_NOTE DC ON DC.DB_CR_NO = DCD.DB_CR_NO " +
                    "WHERE DC.DB_CR_NO = '" + crdrno + "' ";

                SqlDataReader bindrdr = Utilities.executeQuery(bindqry);
                int serialNumber = 1;
                while (bindrdr.Read())
                {
                    serialno = serialNumber++;

                    crdrno = bindrdr["DB_CR_NO"].ToString();
                    crdrdateTime = bindrdr["DB_CR_DATE"] != DBNull.Value
                               ? Convert.ToDateTime(bindrdr["DB_CR_DATE"])
                               : DateTime.MinValue;

                    PoNo = bindrdr["PO_NO"].ToString();
                    partNo = bindrdr["PART_NO"].ToString();
                    partName = bindrdr["PART_NAME"].ToString();

                    HSNCode = bindrdr["HSN_CODE"].ToString();
                    UOM = bindrdr["UOM"].ToString();
                    rejectedQty = bindrdr["QTY"].ToString();

                    Rate = bindrdr["RATE_DIFFERENCE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["RATE_DIFFERENCE"]) : 0;
                    totalprice = bindrdr["TOTAL_PRICE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_PRICE"]) : 0;
                    totalamount = bindrdr["TOTAL_PRICE_AMT"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_PRICE_AMT"]) : 0;

                    Sgstper = bindrdr["SGST_PER"] != DBNull.Value ? Convert.ToDecimal(bindrdr["SGST_PER"]) : 0;
                    SgstRate = bindrdr["SGST_RATE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["SGST_RATE"]) : 0;

                    Cgstper = bindrdr["CGST_PER"] != DBNull.Value ? Convert.ToDecimal(bindrdr["CGST_PER"]) : 0;
                    CgstRate = bindrdr["CGST_RATE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["CGST_RATE"]) : 0;

                    Igstper = bindrdr["IGST_PER"] != DBNull.Value ? Convert.ToDecimal(bindrdr["IGST_PER"]) : 0;
                    IgstRate = bindrdr["IGST_RATE"] != DBNull.Value ? Convert.ToDecimal(bindrdr["IGST_RATE"]) : 0;

                    totaltaxamount = bindrdr["TOTAL_TAX_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_TAX_AMOUNT"]) : 0;
                    totalInvoiceamount = bindrdr["TOTAL_NET_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(bindrdr["TOTAL_NET_AMOUNT"]) : 0;

                    vehicleNo = bindrdr["VEHICLE_NO"].ToString();
                    totalTaxWords = ConvertAmountToWords(totaltaxamount);
                    TotalInvoiceWords = ConvertAmountToWords(totalInvoiceamount);
                    invGrno = bindrdr["NOTE_TYPE"].ToString();

                    cndnCreatedDate = Convert.ToDateTime(bindrdr["TIME_STAMP"]).ToString("yyyy-MM-dd HH:mm:ss.fff");


                    string fullAddress = "";
                    string panNo = "";
                    string gstNo = "";
                    string plantName = "";
                    string logo = "";
                    byte[] imageBytes = null;

                    //string qry3 = "SELECT *, CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS FROM PLANT_MASTER;";
                    string qry3 = $@"SELECT TOP 1 *, CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS
                        FROM PLANT_MASTER
                        ORDER BY
                            CASE
                                WHEN CREATED_ON <= '{cndnCreatedDate}' THEN 0
                                ELSE 1
                            END,
                            CASE
                                WHEN CREATED_ON <= '{cndnCreatedDate}' THEN CREATED_ON
                            END DESC,
                            CASE
                                WHEN CREATED_ON > '{cndnCreatedDate}' THEN CREATED_ON
                            END ASC;";
                    SqlDataReader rdr3 = Utilities.executeQuery(qry3);
                    while (rdr3.Read())
                    {
                        fullAddress = rdr3["ADDRESS"].ToString().Trim();
                        panNo = $"PAN NO: {rdr3["PAN_NO"].ToString().Trim()}";
                        gstNo = $"GSTIN NO: {rdr3["GST_NO"].ToString().Trim()}";
                        plantName = rdr3["PLANT_NAME"].ToString().Trim();
                        logo = Server.MapPath(rdr3["ATTR1"].ToString().Trim());
                        imageBytes = File.ReadAllBytes(logo);
                    }
                    rdr3.Close();


                    InvoiceTable.Rows.Add(crdrno.ToString(), crdrdateTime, compname, Address1, Address2.ToString(), Address3.ToString(), GST.ToString(), State.ToString(), stateCode.ToString(),
                        delcompname.ToString(), delAddress1.ToString(), delAddress2.ToString(), delAddress3.ToString(), delGST.ToString(), delState.ToString(), delStateCode.ToString(), serialno, PoNo.ToString(),
                        partNo, partName, HSNCode, UOM, rejectedQty, Rate, totalprice, totalamount, Sgstper, SgstRate, Cgstper, CgstRate, Igstper, IgstRate,
                        totaltaxamount, totalInvoiceamount, vehicleNo, totalTaxWords, TotalInvoiceWords, invGrno, fullAddress, panNo, gstNo, plantName, imageBytes);
                }
                bindrdr.Close();

                ReportDataSource datasource = new ReportDataSource(
                    "MUL_INV_HMI",
                    this.DsReport.Tables[0].Copy()
                );

                ReportViewer1.LocalReport.ReportPath = rbCreditNote.Checked
                    ? Server.MapPath("~/Account/CreditNote.rdlc")
                    : Server.MapPath("~/Account/DebitNote.rdlc");

                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource);
                ReportViewer1.LocalReport.Refresh();

                // 🔥 Render PDF
                byte[] bytes = ReportViewer1.LocalReport.Render("PDF");

                // 🔥 Force Download
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";

                // File name as per selection
                string fileName = rbCreditNote.Checked
                    ? "CreditNote.pdf"
                    : "DebitNote.pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment; filename=" + fileName
                );

                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        string GetFinYear()
        {
            int y = DateTime.Now.Year;
            int m = DateTime.Now.Month;

            if (m >= 4)
                return (y % 100) + "/" + ((y + 1) % 100);
            else
                return ((y - 1) % 100) + "/" + (y % 100);
        }
        string GetNextCNNo()
        {
            string fy = GetFinYear();

            string sql = @"
            SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
            FROM DB_CR_NOTE_DETAILS
            WHERE DB_CR_NO LIKE @fy + '-CNP%'";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();

                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-CNP" + nextNo.ToString("D3");
                }
            }

        }
        string GetNextDNNo()
        {
            string fy = GetFinYear();

            string sql = @"
                SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
                FROM DB_CR_NOTE_DETAILS
                WHERE DB_CR_NO LIKE @fy + '-DNP%'";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();

                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-DNP" + nextNo.ToString("D3");
                }
            }
        }
        string SalesGetNextCNNo()
        {
            string fy = GetFinYear();

            string sql = @"
            SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
            FROM DB_CR_NOTE_DETAILS
            WHERE DB_CR_NO LIKE @fy + '-CNS%'";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();

                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-CNS" + nextNo.ToString("D3");
                }
            }

        }
        string SalesGetNextDNNo()
        {
            string fy = GetFinYear();

            string sql = @"
                SELECT ISNULL(MAX(CAST(RIGHT(DB_CR_NO,3) AS INT)),0) + 1
                FROM DB_CR_NOTE_DETAILS
                WHERE DB_CR_NO LIKE @fy + '-DNS%'";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    con.Open();

                    int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                    return fy + "-DNS" + nextNo.ToString("D3");
                }
            }
        }
        public static string ConvertAmountToWords(decimal amount)
        {
            if (amount == 0)
                return "Zero Rupees only";

            long rupees = (long)Math.Floor(amount);
            int paise = (int)Math.Round((amount - rupees) * 100);

            string result = "";

            if (rupees > 0)
                result = ConvertWholeNumberToWords(rupees) + " Rupees";

            if (paise > 0)
                result += " and " + ConvertWholeNumberToWords(paise) + " Paise";

            return result + " only";
        }
        private static string ConvertWholeNumberToWords(long number)
        {
            if (number == 0) return "Zero";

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

                string[] unitsMap =
                {
            "Zero","One","Two","Three","Four","Five","Six",
            "Seven","Eight","Nine","Ten","Eleven","Twelve",
            "Thirteen","Fourteen","Fifteen","Sixteen",
            "Seventeen","Eighteen","Nineteen"
        };

                string[] tensMap =
                {
            "Zero","Ten","Twenty","Thirty","Forty",
            "Fifty","Sixty","Seventy","Eighty","Ninety"
        };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += " " + unitsMap[number % 10];
                }
            }

            return words.Trim();
        }

        protected void Gridview3_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                System.Web.UI.WebControls.TextBox txtQty = (System.Web.UI.WebControls.TextBox)e.Row.FindControl("txtRecQtygrid3");
                if (txtQty != null)
                {
                    decimal invQty = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "QTY"));
                    txtQty.Attributes.Add("onblur", $"validateRejectedQty(this, {invQty});");
                }
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            txtGRNINVNO.Text = "";
            ddlPartNoName.SelectedIndex = 0;

            HideAllGrids();

            rbSales.Checked = false;
            rbPurchase.Checked = false;
            rbCreditNote.Checked = false;
            rbDebitNote.Checked = false;

            Label1.Visible = false;
            Gridview1.DataSource = null; Gridview1.DataBind();
            Gridview2.DataSource = null; Gridview2.DataBind();
            Gridview3.DataSource = null; Gridview3.DataBind();
            Gridview4.DataSource = null; Gridview4.DataBind();

            Save.Visible = false;   // ✅ HIDE SAVE
            Label1.Text = "";
            Label1.Visible = false;
            BindHistory();
        }

        private void HideAllGrids()
        {
            pnlPurchasePriceDiff.Visible = false;
            pnlPurchasePartReject.Visible = false;
            pnlSalesPriceDiff.Visible = false;
            pnlSalesPartReject.Visible = false;
        }

        private void ToggleSaveButton()
        {
            Save.Visible =
                (Gridview1.Visible && Gridview1.Rows.Count > 0) ||
                (Gridview2.Visible && Gridview2.Rows.Count > 0) ||
                (Gridview3.Visible && Gridview3.Rows.Count > 0) ||
                (Gridview4.Visible && Gridview4.Rows.Count > 0);
        }


        private void BindHistory()
        {
            try
            {
                DataTable dt = new DataTable();

                // ---- PURCHASE DB ----
                con.Open();
                SqlDataAdapter daP = new SqlDataAdapter(@"
            SELECT DB_CR_NO, DB_CR_DATE, DOC_TYPE, INVOICE_TYPE, COMP_ID
            FROM DB_CR_NOTE
            ORDER BY DB_CR_DATE DESC
        ", con);
                daP.Fill(dt);
                con.Close();

                // ---- SALES DB ----
                con_SOMS.Open();
                SqlDataAdapter daS = new SqlDataAdapter(@"
            SELECT DB_CR_NO, DB_CR_DATE, DOC_TYPE, INVOICE_TYPE, COMP_ID
            FROM DB_CR_NOTE
            ORDER BY DB_CR_DATE DESC
        ", con_SOMS);
                daS.Fill(dt);
                con_SOMS.Close();

                // ---- BIND GRID ----
                if (dt.Rows.Count > 0)
                {
                    gvHistory.DataSource = dt;
                    gvHistory.DataBind();
                    gvHistory.Visible = true;
                }
                else
                {
                    dt.Rows.Add(dt.NewRow());
                    gvHistory.DataSource = dt;
                    gvHistory.DataBind();

                    int colCount = gvHistory.Rows[0].Cells.Count;
                    gvHistory.Rows[0].Cells.Clear();
                    gvHistory.Rows[0].Cells.Add(new System.Web.UI.WebControls.TableCell());
                    gvHistory.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvHistory.Rows[0].Cells[0].Text = "No Records Found";
                    gvHistory.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                }

                gvHistory.UseAccessibleHeader = true;
                gvHistory.HeaderRow.TableSection = TableRowSection.TableHeader;

                ScriptManager.RegisterStartupScript(
                    this, GetType(), "dt", "initGrid();", true
                );
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                Label1.Visible = true;
                Label1.Text = "Error loading history";
                gvHistory.Visible = false;
            }
        }


        protected void gvHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Reprint")
            {
                try
                {
                    string[] args = e.CommandArgument.ToString().Split(',');
                    if (args.Length >= 3)
                    {
                        string crdrNo = args[0].Trim();
                        string invType = args[1].Trim();
                        string compId = args[2].Trim();

                        if (string.IsNullOrEmpty(crdrNo) || string.IsNullOrEmpty(invType) || string.IsNullOrEmpty(compId))
                        {
                            Label1.Visible = true;
                            Label1.Text = "⚠ Invalid record data for reprint";
                            return;
                        }

                        string docType = "";
                        SqlConnection conn = null;

                        try
                        {
                            if (invType == "PURCHASEINVOICE")
                            {
                                conn = con;
                            }
                            else if (invType == "SALESINVOICE")
                            {
                                conn = con_SOMS;
                            }
                            else
                            {
                                Label1.Visible = true;
                                Label1.Text = "⚠ Invalid invoice type";
                                return;
                            }

                            if (conn.State != ConnectionState.Open)
                                conn.Open();

                            string qry = "SELECT DOC_TYPE FROM DB_CR_NOTE WHERE DB_CR_NO = @no";
                            using (SqlCommand cmd = new SqlCommand(qry, conn))
                            {
                                cmd.Parameters.AddWithValue("@no", crdrNo);
                                var result = cmd.ExecuteScalar();
                                docType = result?.ToString() ?? "";
                            }
                        }
                        finally
                        {
                            if (conn != null && conn.State == ConnectionState.Open)
                                conn.Close();
                        }

                        // Set radio buttons based on document type
                        if (!string.IsNullOrEmpty(docType))
                        {
                            if (docType.ToUpper() == "CREDITNOTE")
                            {
                                rbCreditNote.Checked = true;
                                rbDebitNote.Checked = false;
                            }
                            else if (docType.ToUpper() == "DEBITNOTE")
                            {
                                rbCreditNote.Checked = false;
                                rbDebitNote.Checked = true;
                            }
                        }

                        // Generate report based on invoice type
                        if (invType == "PURCHASEINVOICE")
                        {
                            Template(compId, crdrNo);
                        }
                        else if (invType == "SALESINVOICE")
                        {
                            SalesTemplate(compId, crdrNo);
                        }
                        else
                        {
                            Label1.Visible = true;
                            Label1.Text = "⚠ Unsupported invoice type for reprint";
                            return;
                        }

                        // Show modal with report
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);

                        // Show success message
                        Label1.Visible = true;
                        Label1.Text = "✅ Report generated successfully for " + crdrNo;
                        Label1.CssClass = ""; // Remove blinking class for success message
                        BindHistory();
                    }
                    else
                    {
                        Label1.Visible = true;
                        Label1.Text = "⚠ Invalid command arguments";
                        BindHistory();
                    }
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                    Label1.Visible = true;
                    Label1.Text = "⚠ Error generating report: " + ex.Message;
                    Label1.CssClass = "blinking-text";
                }
            }
        }
    }

}

// new 


