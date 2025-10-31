using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Tls;

namespace IERP.PURCHASE
{
    public partial class SCRP_GR_CANCEL : System.Web.UI.Page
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
            string sgrNo = txtponumber.Text.Trim();  // Input from user
            if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
            {

                if (!string.IsNullOrEmpty(sgrNo))
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = @"
                SELECT 
                    SGR_NO, 
                    PART_NO, 
                    ACTUAL_QTY,
                    STATUS  
                FROM [SCARP_GRNDETAILS]
                WHERE SGR_NO = @SGRNO";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@SGRNO", sgrNo);
                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                if (dt.Columns.Contains("STATUS"))
                                {
                                    string status = dt.Rows[0]["STATUS"].ToString();
                                    if (status.Equals("CANCEL", StringComparison.OrdinalIgnoreCase))
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = $"Cannot display SGR with SGR_NO: {sgrNo} because it is already Cancelled.";
                                        Grid_View.DataSource = null;
                                        Grid_View.DataBind();
                                        btnCancel.Visible = false;
                                        return;
                                    }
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
                                lbalert.Text = "NO RECORDS FOUND";
                                return;
                            }
                        }
                    }
                }
                else
                {
                    Grid_View.DataSource = null;
                    Grid_View.DataBind();
                    btnCancel.Visible = false;
                    lbalert.Visible = true;
                    lbalert.Text = "NO RECORDS FOUND";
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
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // Open the modal popup

            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenModal", "showModal();", true);
            lbalert.Text = ""; // Clear alert if any
        }

        protected void btnSaveRemarks_Click(object sender, EventArgs e)
        {
            string sgrNo = txtponumber.Text.Trim();
            string remarks = txtRemarks.Text.Trim();
            if (string.IsNullOrEmpty(sgrNo))
            {
                lbalert.Text = "Please enter a valid SGR_NO.";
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
                            using (SqlCommand updateRemarksCmd = new SqlCommand(@"
                        UPDATE [SCARP_GRN]
                        SET ATTR1 = @Remarks
                        WHERE SGR_NO = @SGR_NO", conn))
                            {
                                updateRemarksCmd.Transaction = transaction;
                                updateRemarksCmd.Parameters.AddWithValue("@Remarks", remarks);
                                updateRemarksCmd.Parameters.AddWithValue("@SGR_NO", sgrNo);
                                updateRemarksCmd.ExecuteNonQuery();
                            }

                            // Step 0: Check](# Check if any SCARP_GRNDETAILS records are CLOSED for the given SGR_NO
                            bool hasClosedRecords = false;
                            using (SqlCommand checkStatusCmd = new SqlCommand(@"
                        SELECT COUNT(*) 
                        FROM SCARP_GRNDETAILS 
                        WHERE SGR_NO = @SGR_NO AND STATUS = 'CLOSED'", conn))
                            {
                                checkStatusCmd.Transaction = transaction;
                                checkStatusCmd.Parameters.AddWithValue("@SGR_NO", sgrNo);

                                int closedCount = (int)checkStatusCmd.ExecuteScalar();
                                if (closedCount > 0)
                                {
                                    hasClosedRecords = true;
                                }
                            }

                            // If there are CLOSED records, display message and stop
                            if (hasClosedRecords)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"Cannot cancel Scrap GR with SGR_NO: {sgrNo} because it is CLOSED.";
                                return; // Exit the method
                            }

                            // Step 1: Collect SCARP_GRNDETAILS with PART_NO and ACTUAL_QTY
                            List<(string partNo, decimal actualQty)> scrapDetails = new List<(string, decimal)>();
                            Dictionary<string, decimal> stockUpdates = new Dictionary<string, decimal>(); // For STOCK table

                            using (SqlCommand getScrapDetailsCmd = new SqlCommand(@"
                        SELECT PART_NO, ACTUAL_QTY
                        FROM SCARP_GRNDETAILS
                        WHERE SGR_NO = @SGR_NO", conn))
                            {
                                getScrapDetailsCmd.Parameters.AddWithValue("@SGR_NO", sgrNo);
                                getScrapDetailsCmd.Transaction = transaction;

                                using (SqlDataReader reader = getScrapDetailsCmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string partNo = reader["PART_NO"] != DBNull.Value ? reader["PART_NO"].ToString() : string.Empty;
                                        decimal actualQty = reader["ACTUAL_QTY"] != DBNull.Value ? Convert.ToDecimal(reader["ACTUAL_QTY"]) : 0m;

                                        scrapDetails.Add((partNo, actualQty));

                                        // Aggregate for cumulative STOCK updates
                                        if (stockUpdates.ContainsKey(partNo))
                                            stockUpdates[partNo] += actualQty;
                                        else
                                            stockUpdates[partNo] = actualQty;
                                    }
                                }
                            }

                            if (!scrapDetails.Any())
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"No details found for SGR_NO: {sgrNo}.";
                                throw new InvalidOperationException(lbalert.Text);
                            }

                            
                            var updatedScrapDetails = new List<(string partNo, decimal actualQty)>();

                            foreach (var item in scrapDetails)
                            {
                                var modifiedItem = item; // Copy the tuple

                                // Fetch RM_WEIGHT from PART_MASTER
                                decimal rmWeight = 0m;
                                using (SqlCommand weightCmd = new SqlCommand("SELECT RM_WEIGHT FROM PART_MASTER WHERE PART_ID = @PART_ID", conn))
                                {
                                    weightCmd.Transaction = transaction;
                                    weightCmd.Parameters.AddWithValue("@PART_ID", item.partNo);
                                    object result = weightCmd.ExecuteScalar();
                                    if (result != null && result != DBNull.Value)
                                    {
                                        rmWeight = Convert.ToDecimal(result);
                                    }
                                }

                                // Calculate adjusted quantity for QTYKGS
                                decimal adjustedQty = item.actualQty * rmWeight;

                                // Check if subtraction would result in negative QTYKGS or QTY
                                using (SqlCommand checkQtyCmd = new SqlCommand(@"
    SELECT ISNULL(TRY_CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
           ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
    FROM STORE_TRANSACTION 
    WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO", conn))
                                {
                                    checkQtyCmd.Transaction = transaction;
                                    checkQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                    checkQtyCmd.Parameters.AddWithValue("@GR_NO", sgrNo);

                                    using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            decimal currentQtyKgs = reader.GetDecimal(reader.GetOrdinal("QTYKGS"));
                                            decimal currentQty = reader.GetDecimal(reader.GetOrdinal("QTY"));

                                            // Adjust quantities to prevent negative values
                                            if (currentQtyKgs < adjustedQty)
                                            {
                                                adjustedQty = currentQtyKgs; // Use available QTYKGS
                                            }
                                            if (currentQty < item.actualQty)
                                            {
                                                modifiedItem.actualQty = currentQty; // Adjust actualQty to available QTY
                                            }
                                        }
                                        else
                                        {
                                            lbalert.Visible = true;
                                            lbalert.Text = $"No stock found in STORE_TRANSACTION for PART_NO: {item.partNo}, GR_NO: {sgrNo}";
                                            throw new InvalidOperationException(lbalert.Text);
                                        }
                                    }
                                }

                                // Update QTYKGS and QTY in STORE_TRANSACTION
                                using (SqlCommand updateQtyCmd = new SqlCommand(@"
    UPDATE STORE_TRANSACTION
    SET QTYKGS = CAST(ROUND(ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) - @ADJUSTED_QTY, 0) AS INT),
        QTY = ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) - @ACTUAL_QTY,
        TIMESTAMP = GETDATE()
    WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO", conn))
                                {
                                    updateQtyCmd.Transaction = transaction;
                                    updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", adjustedQty);
                                    updateQtyCmd.Parameters.AddWithValue("@ACTUAL_QTY", modifiedItem.actualQty);
                                    updateQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                    updateQtyCmd.Parameters.AddWithValue("@GR_NO", sgrNo);
                                    updateQtyCmd.ExecuteNonQuery();
                                }

                                updatedScrapDetails.Add(modifiedItem);
                            }

                            // Update scrapDetails with adjusted values
                            scrapDetails = updatedScrapDetails;



                            
                            var updatedStockUpdates = new List<(string partId, decimal balQty)>();

                            foreach (var item in stockUpdates)
                            {
                                var modifiedItem = (partId: item.Key, balQty: item.Value); // Copy the dictionary entry

                                // Fetch RM_WEIGHT from PART_MASTER
                                decimal rmWeight = 0m;
                                using (SqlCommand weightCmd = new SqlCommand("SELECT RM_WEIGHT FROM PART_MASTER WHERE PART_ID = @PART_ID", conn))
                                {
                                    weightCmd.Transaction = transaction;
                                    weightCmd.Parameters.AddWithValue("@PART_ID", item.Key);
                                    object result = weightCmd.ExecuteScalar();
                                    if (result != null && result != DBNull.Value)
                                    {
                                        rmWeight = Convert.ToDecimal(result);
                                    }
                                }

                                // Calculate adjusted quantity for QTY_KG
                                decimal adjustedQty = item.Value * rmWeight;

                                // Collect rows to update
                                var rowsToUpdate = new List<(int stockId, decimal currentQtyKg, decimal currentQty, decimal rowAdjustedQty, decimal rowBalQty)>();
                                using (SqlCommand checkQtyCmd = new SqlCommand(@"
        SELECT ID,
               ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) AS QTY_KG, 
               ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
        FROM STOCK 
        WHERE PART_ID = @PART_ID", conn))
                                {
                                    checkQtyCmd.Transaction = transaction;
                                    checkQtyCmd.Parameters.AddWithValue("@PART_ID", item.Key);

                                    using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            int stockId = reader.GetInt32(reader.GetOrdinal("ID"));
                                            decimal currentQtyKg = reader.GetDecimal(reader.GetOrdinal("QTY_KG"));
                                            decimal currentQty = reader.GetDecimal(reader.GetOrdinal("QTY"));

                                            // Validate QTY_KG and QTY
                                            decimal rowAdjustedQty = adjustedQty;
                                            decimal rowBalQty = modifiedItem.balQty;

                                            if (currentQtyKg < rowAdjustedQty)
                                            {
                                                rowAdjustedQty = currentQtyKg; // Subtract currentQtyKg to result in 0
                                            }
                                            if (currentQty < item.Value)
                                            {
                                                rowBalQty = currentQty; // Subtract currentQty to result in 0
                                            }

                                            rowsToUpdate.Add((stockId, currentQtyKg, currentQty, rowAdjustedQty, rowBalQty));
                                        }
                                    }
                                }

                                // Check if any rows were found
                                if (!rowsToUpdate.Any())
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"No stock found for PART_ID: {item.Key}.";
                                    throw new InvalidOperationException(lbalert.Text);
                                }

                                // Update each row
                                foreach (var row in rowsToUpdate)
                                {
                                    using (SqlCommand updateQtyCmd = new SqlCommand(@"
            UPDATE STOCK
            SET QTY_KG = CAST(CAST(ROUND(ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) - @ADJUSTED_QTY, 0) AS INT) AS VARCHAR(50)),
                QTY = CAST((ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) - @BAL_QTY) AS VARCHAR(50)),
                F_TIME_STAMP = GETDATE()
            WHERE ID = @ID", conn))
                                    {
                                        updateQtyCmd.Transaction = transaction;
                                        updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", row.rowBalQty);
                                        updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", row.rowAdjustedQty);
                                        updateQtyCmd.Parameters.AddWithValue("@ID", row.stockId);

                                        updateQtyCmd.ExecuteNonQuery();
                                    }
                                }

                                // Add modifiedItem to updatedStockUpdates
                                updatedStockUpdates.Add(modifiedItem);
                            }

                            // Convert updatedStockUpdates back to dictionary
                            stockUpdates = updatedStockUpdates.ToDictionary(x => x.partId, x => x.balQty);


                            // Step 4: Update SCARP_GRNDETAILS status to CANCEL
                            using (SqlCommand updateStatusCmd = new SqlCommand(@"
                        UPDATE SCARP_GRNDETAILS
                        SET STATUS = 'CANCEL',
        TIMESTAMP = @TIMESTAMP,
        USERSTAMP = @USERSTAMP
                        WHERE SGR_NO = @SGR_NO", conn))
                            {
                                updateStatusCmd.Transaction = transaction;
                                updateStatusCmd.Parameters.AddWithValue("@SGR_NO", sgrNo);
                                updateStatusCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                updateStatusCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                int rowsAffected = updateStatusCmd.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"No record found in SCARP_GRNDETAILS for SGR_NO: {sgrNo}.";
                                    throw new InvalidOperationException(lbalert.Text);
                                }
                            }

                            // Commit the transaction
                            transaction.Commit();
                            txtponumber.Text = "";
                            lbalert.Visible = true;
                            lbalert.Text = "Scrap GR cancelled, stock updated successfully.";
                            Grid_View.DataSource = null;
                            Grid_View.DataBind();
                            btnCancel.Visible = false;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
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
}