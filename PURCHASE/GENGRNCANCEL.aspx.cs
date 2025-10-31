using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.PURCHASE
{
    public partial class GENGRNCANCEL : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lbalert.Visible = false;
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();

        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            string grNo = textgrno.Text.Trim();
            if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
            {
                if (!string.IsNullOrEmpty(grNo))
                {
                    string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        string query = @"SELECT 
                                GRD.GR_NO, 
                                GRD.GR_DATE, 
                                GRD.PO_NO, 
                                GRD.PART_NO, 
                                GRD.PART_NAME, 
                                GRD.RATE, 
                                GRD.HSN_CODE,                                 
                                GRD.ACTUAL_QTY,
                                GR.COMPANY_ID,
                                GR.COMPANY_NAME,
 
                                GR.STATUS
                             FROM GOODS_RECEIPT_DETAILS GRD
                             INNER JOIN GOODS_RECEIPT GR ON GRD.GR_NO = GR.GR_NO
                             WHERE GRD.GR_NO = @GR_NO and (GRD.STATUS != 'CANCEL' OR GRD.STATUS IS NULL)  ";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@GR_NO", grNo);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            // Check if the GR status is CANCEL
                            string status = dt.Rows[0]["STATUS"].ToString();
                            if (status.Equals("CANCEL", StringComparison.OrdinalIgnoreCase))
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Cannot display GR with GR_NO: {grNo} because it is already Cancelled.";
                                Grid_View.DataSource = null;
                                Grid_View.DataBind();
                                btnCancel.Visible = false;
                                return;
                            }

                            Grid_View.DataSource = dt;
                            Grid_View.DataBind();
                            btnCancel.Visible = true;
                            lbalert.Visible = false;
                        }
                        else
                        {
                            Grid_View.DataSource = null;
                            Grid_View.DataBind();
                            btnCancel.Visible = false;
                            lbalert.Visible = true;
                            lbalert.Text = $"Cannot display GR with GR_NO: {grNo} because it is already Cancelled OR No data found.";
                            return;
                        }
                    }
                }
                else
                {
                    // Optional: Clear GridView if textbox is empty
                    Grid_View.DataSource = null;
                    Grid_View.DataBind();
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter a GR No.";
                    btnCancel.Visible = false;
                    return;
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to cancel!";

                return;
            }
        }

        protected void btnSaveRemarks_Click(object sender, EventArgs e)
        {

            {
                string grNo = textgrno.Text.Trim();
                string remarks = txtRemarks.Text.Trim();
                if (string.IsNullOrEmpty(grNo))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter a GR number.";
                    return;
                }
                if (string.IsNullOrEmpty(remarks))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter remarks.";
                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true); // Keep modal open
                    return;
                }
                string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                try
                {              

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        using (SqlTransaction transaction = conn.BeginTransaction())
                        {
                            try
                            {
                                // Step 1: Update GOODS_RECEIPT_DETAILS
                                using (SqlCommand updateRemarksCmd = new SqlCommand(@"
                            UPDATE GOODS_RECEIPT_DETAILS
                            SET ATTR3 = @Remarks, STATUS = 'CANCEL'
                            WHERE GR_NO = @GR_NO", conn, transaction))
                                {
                                    updateRemarksCmd.Parameters.AddWithValue("@Remarks", remarks);
                                    updateRemarksCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                    updateRemarksCmd.ExecuteNonQuery();
                                }

                                // Step 2: Fetch relevant GR Details
                                var grDetails = new List<(string poNo, string partNo, decimal balQty)>();
                                using (SqlCommand getGRDetailsCmd = new SqlCommand(@"
                            SELECT PO_NO, PART_NO, ACTUAL_QTY
                            FROM GOODS_RECEIPT_DETAILS WHERE GR_NO = @GR_NO", conn, transaction))
                                {
                                    getGRDetailsCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                    using (SqlDataReader reader = getGRDetailsCmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            grDetails.Add((
                                                reader["PO_NO"].ToString(),
                                                reader["PART_NO"].ToString(),
                                                Convert.ToDecimal(reader["ACTUAL_QTY"])
                                               
                                            ));
                                        }
                                    }
                                }

                                // Step 3: Update PURCHASE_ORDERDETAILS
                                foreach (var item in grDetails)
                                {
                                    using (SqlCommand updateCmd = new SqlCommand(@"
                                UPDATE PURCHASE_ORDERDETAILS
                                SET PO_BALQTY = CAST(ISNULL(TRY_CAST(PO_BALQTY AS DECIMAL(18,2)), 0) + @Qty AS VARCHAR(250))
                                WHERE PO_NO = @PO_NO AND PO_PART_NO = @PART_NO", conn, transaction))
                                    {
                                        updateCmd.Parameters.AddWithValue("@Qty", item.balQty);
                                        updateCmd.Parameters.AddWithValue("@PO_NO", item.poNo);
                                        updateCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                        updateCmd.ExecuteNonQuery();
                                    }
                                }

                                // Step 4: Update STORE_TRANSACTION and STOCK
                                foreach (var item in grDetails)
                                {
                                    // STORE_TRANSACTION - Check and Update
                                    using (SqlCommand checkStoreCmd = new SqlCommand(@"
                                SELECT QTYKGS, QTY, STATUS FROM STORE_TRANSACTION
                                WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO", conn, transaction))
                                    {
                                        checkStoreCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                        checkStoreCmd.Parameters.AddWithValue("@GR_NO", grNo);

                                        using (SqlDataReader storeReader = checkStoreCmd.ExecuteReader())
                                        {
                                            if (storeReader.Read())
                                            {
                                                decimal qtykgs = storeReader.IsDBNull(0) ? 0 : Convert.ToDecimal(storeReader[0]);
                                                decimal qty = storeReader.IsDBNull(1) ? 0 : Convert.ToDecimal(storeReader[1]);

                                                if (qtykgs < item.balQty || qty < item.balQty)
                                                {
                                                    lbalert.Visible = true;
                                                    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                lbalert.Visible = true;
                                                lbalert.Text = $"No STORE_TRANSACTION found for PART_NO: {item.partNo} and GR_NO: {grNo}.";
                                                throw new InvalidOperationException(lbalert.Text);
                                            }
                                        }
                                    }

                                    using (SqlCommand updateStoreCmd = new SqlCommand(@"
                                        UPDATE STORE_TRANSACTION
                                        SET QTYKGS = QTYKGS - @qtykg, QTY = QTY - @qtyno, STATUS = CASE WHEN QTY = 0 THEN 'CLOSE' ELSE STATUS END
                                        WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO", conn, transaction))
                                    {
                                        updateStoreCmd.Parameters.AddWithValue("@qtykg", item.balQty);
                                        updateStoreCmd.Parameters.AddWithValue("@qtyno", item.balQty);
                                        updateStoreCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                        updateStoreCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                        updateStoreCmd.ExecuteNonQuery();
                                    }

                                    // STOCK - Update
                                    using (SqlCommand updateStockCmd = new SqlCommand(@"
                                    UPDATE STOCK
                                            SET 
                                             QTY_KG = CAST(QTY_KG AS DECIMAL(18,3)) - @qtykg, 
                                             QTY = CAST(QTY AS DECIMAL(18,3)) - @qtyno
                                             WHERE PART_ID = @PART_NO", conn, transaction))
                                    {
                                        updateStockCmd.Parameters.AddWithValue("@qtykg", Convert.ToDecimal(item.balQty));
                                        updateStockCmd.Parameters.AddWithValue("@qtyno", Convert.ToDecimal(item.balQty));
                                        updateStockCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                        updateStockCmd.ExecuteNonQuery();
                                    }
                                }

                                // Step 5: Update GOODS_RECEIPT
                                using (SqlCommand updateStatusCmd = new SqlCommand(@"
                            UPDATE GOODS_RECEIPT
                            SET STATUS = 'CANCEL', TIMESTAMP = @TIMESTAMP, USERSTAMP = @USERSTAMP
                            WHERE GR_NO = @GR_NO", conn, transaction))
                                {
                                    updateStatusCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                    updateStatusCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                    updateStatusCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);

                                    int rowsAffected = updateStatusCmd.ExecuteNonQuery();
                                    if (rowsAffected == 0)
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = $"No record found in GOODS_RECEIPT for GR_NO: {grNo}.";
                                        throw new InvalidOperationException(lbalert.Text);
                                    }
                                }

                                // Final: Commit the transaction
                                transaction.Commit();

                                textgrno.Text = "";
                                lbalert.Visible = true;
                                lbalert.Text = "GR cancelled, PO balance and stock updated successfully.";
                                Grid_View.DataSource = null;
                                Grid_View.DataBind();
                                btnCancel.Visible = false;
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw new ApplicationException("Transaction failed: " + ex.Message, ex);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lbalert.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error: {ex.Message}');", true);
                    lbalert.Text = $"Error: {ex.Message}";
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenModal", "showModal();", true);
            lbalert.Text = ""; // Clear alert if any
        }
    }
}