using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ReportingServices.Diagnostics.Internal;

namespace IERP.PURCHASE
{
    public partial class DC_CANCEL : System.Web.UI.Page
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
            string dcNo = textgrno.Text.Trim();
            if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
            {
                if (!string.IsNullOrEmpty(dcNo))
                {
                    string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        //string query = @"SELECT 
                        //            GR_NO, GR_DATE, PO_NO, PR_NO, PART_NO, PART_NAME, 
                        //            RATE, HSN_CODE, BATCH_NO, ACTUAL_QTY, COMP_NAME 
                        //         FROM GOODS_RECEIPT_DETAILS
                        //         WHERE GR_NO = @GR_NO";
                        string query = @"SELECT 
                                DC_NO, 
                                DC_DATE, 
                                INPART_NO, 
                                ATTR2, 
                                ATTR1,
                                DCSTATUS
                             FROM DC_DETAILS 
                             WHERE DC_NO = @DC_NO";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@DC_NO", dcNo);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Columns.Contains("DCSTATUS"))
                            {
                                string status = dt.Rows[0]["DCSTATUS"].ToString();
                                if (status.Equals("CANCEL", StringComparison.OrdinalIgnoreCase))
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Cannot display DC with DC_NO: {dcNo} because it is already Cancelled.";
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
                else
                {
                    // Optional: Clear GridView if textbox is empty
                    Grid_View.DataSource = null;
                    Grid_View.DataBind();
                    lbalert.Visible = true;
                    lbalert.Text = "NO RECORDS FOUND";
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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // Open the modal popup

            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenModal", "showModal();", true);
            lbalert.Text = ""; // Clear alert if any
        }
        protected void btnSaveRemarks_Click(object sender, EventArgs e)
        {
            string dcNo = textgrno.Text.Trim();
            string remarks = txtRemarks.Text.Trim();
            if (string.IsNullOrEmpty(dcNo))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please enter a DC number.";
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
                        UPDATE DC
                        SET ATTR3 = @Remarks
                        WHERE DC_NO = @DC_NO", conn))
                            {
                                updateRemarksCmd.Transaction = transaction;
                                updateRemarksCmd.Parameters.AddWithValue("@Remarks", remarks);
                                updateRemarksCmd.Parameters.AddWithValue("@DC_NO", dcNo);
                                updateRemarksCmd.ExecuteNonQuery();
                            }
                            // Step 1: Collect DC_DETAILS with PART_NO, BATCH_NO, BAL_QTY, and MATERIAL_TYPE
                            List<(string partNo, string batchNo, decimal balQty, string materialType)> dcDetails = new List<(string, string, decimal, string)>();

                            using (SqlCommand getDCDetailsCmd = new SqlCommand(@"
                        SELECT d.INPART_NO, d.ATTR2, d.ATTR1, p.MATERIAL_TYPE
                        FROM DC_DETAILS d
                        JOIN PART_MASTER p ON d.INPART_NO = p.PART_NO
                        WHERE d.DC_NO = @DC_NO", conn))
                            {
                                getDCDetailsCmd.Parameters.AddWithValue("@DC_NO", dcNo);
                                getDCDetailsCmd.Transaction = transaction;

                                using (SqlDataReader reader = getDCDetailsCmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string partNo = reader["INPART_NO"] != DBNull.Value ? reader["INPART_NO"].ToString() : string.Empty;
                                        string batchNo = reader["ATTR1"] != DBNull.Value ? reader["ATTR1"].ToString() : string.Empty;
                                        decimal balQty = reader["ATTR2"] != DBNull.Value ? Convert.ToDecimal(reader["ATTR2"]) : 0m;
                                        string materialType = reader["MATERIAL_TYPE"] != DBNull.Value ? reader["MATERIAL_TYPE"].ToString() : null;

                                        dcDetails.Add((partNo, batchNo, balQty, materialType));
                                    }
                                }
                            }

                            if (!dcDetails.Any())
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"No records found in DC_DETAILS for DC_NO: {dcNo}.";
                                throw new InvalidOperationException(lbalert.Text);
                            }

                            // Step 2: Update STORE_TRANSACTION for each DC_DETAILS row (non-cumulative)

                            // Step 2: Update STORE_TRANSACTION for each DC_DETAILS row (non-cumulative)
                            var updatedDcDetails = new List<(string partNo, string batchNo, decimal balQty, string materialType)>();

                            try
                            {
                                foreach (var item in dcDetails)
                                {
                                    // Skip if partNo or batchNo is empty
                                    //if (string.IsNullOrEmpty(item.partNo) || string.IsNullOrEmpty(item.batchNo))
                                    //{
                                    //    lbalert.Visible = true;
                                    //    lbalert.Text = $"Invalid PART_NO or BATCH_NO for DC_NO: {dcNo}.";
                                    //    throw new InvalidOperationException(lbalert.Text);
                                    //}

                                    // Fetch RM_WEIGHT, MATERIAL_TYPE, and TYPE from PART_MASTER
                                    decimal rmWeight = 0m;
                                    string materialType = null;
                                    string type = null;
                                    string partQuery = "SELECT RM_WEIGHT, MATERIAL_TYPE, TYPE FROM PART_MASTER WHERE PART_NO = @PartNo";
                                    using (SqlCommand cmd = new SqlCommand(partQuery, conn))
                                    {
                                        cmd.Transaction = transaction;
                                        cmd.Parameters.AddWithValue("@PartNo", item.partNo);
                                        using (SqlDataReader reader = cmd.ExecuteReader())
                                        {
                                            if (reader.Read())
                                            {
                                                rmWeight = reader["RM_WEIGHT"] != DBNull.Value ? Convert.ToDecimal(reader["RM_WEIGHT"]) : 0m;
                                                materialType = reader["MATERIAL_TYPE"] != DBNull.Value ? reader["MATERIAL_TYPE"].ToString() : null;
                                                type = reader["TYPE"] != DBNull.Value ? reader["TYPE"].ToString() : null;
                                            }
                                            else
                                            {
                                                //lbalert.Visible = true;
                                                //lbalert.Text = $"No PART_MASTER record found for PART_NO: {item.partNo}.";
                                                //throw new InvalidOperationException(lbalert.Text);
                                            }
                                        }
                                    }

                                    // Validate TYPE
                                    if (!type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase) &&
                                        !type.Equals("SUBPART", StringComparison.OrdinalIgnoreCase) &&
                                        !type.Equals("GENERAL", StringComparison.OrdinalIgnoreCase))
                                    {
                                        //lbalert.Visible = true;
                                        //lbalert.Text = $"Invalid TYPE for PART_NO: {item.partNo}. Expected RAW MATERIAL, SUBPART, or GENERAL.";
                                        //throw new InvalidOperationException(lbalert.Text);
                                        lbalert.Visible = true;
                                        lbalert.Text = $"Invalid TYPE for PART_NO: {item.partNo}. Expected RAW MATERIAL, SUBPART, or GENERAL.";
                                        return;
                                    }

                                    // Initialize variables
                                    decimal adjustedQty = item.balQty * rmWeight;
                                    string balQtyValue = item.balQty.ToString();

                                    if (type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase))
                                    {
                                        // Define queries for STORE_TRANSACTION
                                        string qtyCheckQuery = @"
SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
       ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY,
       STATUS
FROM STORE_TRANSACTION 
WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO";

                                        string updateQuery = materialType != null && materialType.Equals("COIL", StringComparison.OrdinalIgnoreCase)
                                            ? @"
UPDATE STORE_TRANSACTION
SET QTY = ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) + @BAL_QTY,
    QTYKGS = CAST(ROUND(ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) + @ADJUSTED_QTY, 0) AS INT),
    STATUS = @Status
WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO"
                                            : @"
UPDATE STORE_TRANSACTION
SET QTYKGS = CAST(ROUND(ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) + @ADJUSTED_QTY, 0) AS INT),
    QTY = ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) + @BAL_QTY,
    STATUS = @Status
WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO";

                                        // Check STORE_TRANSACTION quantities
                                        string statusParam = "";
                                        using (SqlCommand checkQtyCmd = new SqlCommand(qtyCheckQuery, conn))
                                        {
                                            checkQtyCmd.Transaction = transaction;
                                            checkQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                            checkQtyCmd.Parameters.AddWithValue("@BATCH_NO", item.batchNo);

                                            using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                                            {
                                                if (reader.Read())
                                                {
                                                    decimal currentQtyKgs = reader.IsDBNull(reader.GetOrdinal("QTYKGS"))
                                                        ? 0.00m
                                                        : reader.GetDecimal(reader.GetOrdinal("QTYKGS"));
                                                    decimal currentQty = reader.IsDBNull(reader.GetOrdinal("QTY"))
                                                        ? 0.00m
                                                        : reader.GetDecimal(reader.GetOrdinal("QTY"));
                                                    statusParam = reader.IsDBNull(reader.GetOrdinal("STATUS")) ? "" : reader.GetString(reader.GetOrdinal("STATUS"));

                                                    if (materialType != null && materialType.Equals("COIL", StringComparison.OrdinalIgnoreCase))
                                                    {
                                                        adjustedQty = item.balQty;
                                                        balQtyValue = (currentQty == 0.00m) ? "1" : "0";
                                                    }
                                                    else
                                                    {
                                                        balQtyValue = item.balQty.ToString();
                                                    }
                                                }
                                                else
                                                {
                                                    lbalert.Visible = true;
                                                    lbalert.Text = $"No stock found in STORE_TRANSACTION for PART_NO: {item.partNo}, BATCH_NO: {item.batchNo}";
                                                    throw new InvalidOperationException(lbalert.Text);
                                                }
                                            }
                                        }

                                        // Update STORE_TRANSACTION
                                        using (SqlCommand updateQtyCmd = new SqlCommand(updateQuery, conn))
                                        {
                                            updateQtyCmd.Transaction = transaction;
                                            updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", balQtyValue);
                                            updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", adjustedQty);
                                            updateQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                            updateQtyCmd.Parameters.AddWithValue("@Status", "OPEN");
                                            updateQtyCmd.Parameters.AddWithValue("@BATCH_NO", item.batchNo);
                                            updateQtyCmd.ExecuteNonQuery();
                                        }

                                        // Check updated STORE_TRANSACTION quantities
                                        using (SqlCommand postUpdateCmd = new SqlCommand(@"
SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
       ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
FROM STORE_TRANSACTION 
WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO", conn))
                                        {
                                            postUpdateCmd.Transaction = transaction;
                                            postUpdateCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                            postUpdateCmd.Parameters.AddWithValue("@BATCH_NO", item.batchNo);

                                            using (SqlDataReader postUpdateReader = postUpdateCmd.ExecuteReader())
                                            {
                                                if (!postUpdateReader.Read())
                                                {
                                                    lbalert.Visible = true;
                                                    lbalert.Text = $"No stock found after update in STORE_TRANSACTION for PART_NO: {item.partNo}, BATCH_NO: {item.batchNo}";
                                                    throw new InvalidOperationException(lbalert.Text);
                                                }
                                            }
                                        }
                                    }

                                    // STOCK table update logic (for all types)
                                    decimal stockAdjustedQty = item.balQty * rmWeight;
                                    string stockBalQtyValue = item.balQty.ToString();
                                    string stockUpdateQuery = materialType != null && materialType.Equals("COIL", StringComparison.OrdinalIgnoreCase)
                                        ? @"
UPDATE STOCK
SET QTY_KG = CAST(CAST(ROUND(ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) + @ADJUSTED_QTY, 0) AS INT) AS VARCHAR(50)),
    QTY = CAST((ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) + @BAL_QTY) AS VARCHAR(50))
WHERE ID = @ID"
                                        : @"
UPDATE STOCK
SET QTY_KG = CAST(CAST(ROUND(ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) + @ADJUSTED_QTY, 0) AS INT) AS VARCHAR(50)),
    QTY = CAST((ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) + @BAL_QTY) AS VARCHAR(50))
WHERE ID = @ID";

                                    // Collect rows to update in STOCK
                                    var rowsToUpdate = new List<(int stockId, decimal currentQtyKg, decimal currentQty, decimal rowAdjustedQty, decimal rowBalQty)>();
                                    using (SqlCommand checkQtyCmd = new SqlCommand(@"
SELECT ID,
       ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) AS QTY_KG, 
       ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
FROM STOCK 
WHERE PART_ID = @PART_ID", conn))
                                    {
                                        checkQtyCmd.Transaction = transaction;
                                        checkQtyCmd.Parameters.AddWithValue("@PART_ID", item.partNo);

                                        using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                                        {
                                            while (reader.Read())
                                            {
                                                int stockId = reader.GetInt32(reader.GetOrdinal("ID"));
                                                decimal currentQtyKg = reader.GetDecimal(reader.GetOrdinal("QTY_KG"));
                                                decimal currentQty = reader.GetDecimal(reader.GetOrdinal("QTY"));
                                                decimal rowAdjustedQty = stockAdjustedQty;
                                                decimal rowBalQty = Convert.ToDecimal(balQtyValue);

                                                if (materialType != null && materialType.Equals("COIL", StringComparison.OrdinalIgnoreCase))
                                                {
                                                    rowAdjustedQty = item.balQty;
                                                    rowBalQty = Convert.ToDecimal(balQtyValue);
                                                }
                                                else
                                                {
                                                    rowBalQty = Convert.ToDecimal(balQtyValue);
                                                }

                                                rowsToUpdate.Add((stockId, currentQtyKg, currentQty, rowAdjustedQty, rowBalQty));
                                            }
                                        }
                                    }

                                    // Check if stock exists
                                    if (!rowsToUpdate.Any())
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = $"No stock found in STOCK for PART_ID: {item.partNo}.";
                                        throw new InvalidOperationException(lbalert.Text);
                                    }

                                    // Update each row in STOCK
                                    foreach (var row in rowsToUpdate)
                                    {
                                        using (SqlCommand updateQtyCmd = new SqlCommand(stockUpdateQuery, conn))
                                        {
                                            updateQtyCmd.Transaction = transaction;
                                            updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", row.rowBalQty);
                                            updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", row.rowAdjustedQty);
                                            updateQtyCmd.Parameters.AddWithValue("@ID", row.stockId);
                                            updateQtyCmd.ExecuteNonQuery();
                                        }
                                    }

                                    // Check updated STOCK quantities
                                    using (SqlCommand postUpdateCmd = new SqlCommand(@"
SELECT ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) AS QTY_KG, 
       ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
FROM STOCK 
WHERE PART_ID = @PART_ID", conn))
                                    {
                                        postUpdateCmd.Transaction = transaction;
                                        postUpdateCmd.Parameters.AddWithValue("@PART_ID", item.partNo);

                                        using (SqlDataReader postUpdateReader = postUpdateCmd.ExecuteReader())
                                        {
                                            if (!postUpdateReader.Read())
                                            {
                                                lbalert.Visible = true;
                                                lbalert.Text = $"No stock found after update in STOCK for PART_ID: {item.partNo}.";
                                                throw new InvalidOperationException(lbalert.Text);
                                            }
                                        }
                                    }

                                    // Add to updatedDcDetails
                                    updatedDcDetails.Add((item.partNo, item.batchNo, item.balQty, materialType));
                                }

                                // Update dcDetails for next steps
                                dcDetails = updatedDcDetails;
                            }
                            catch (Exception)
                            {
                                throw; // Re-throw the exception to handle it upstream (rollback handled in outer scope)
                            }

                            // Step 3: Update STOCK table


                            // Step 4: Update DC_DETAILS status
                            using (SqlCommand updateStatusCmd = new SqlCommand(@"
                        UPDATE DC_DETAILS
                        SET DCSTATUS = 'CANCEL',
        TIMESTAMP = @TIMESTAMP,
        USERSTAMP = @USERSTAMP
                        WHERE DC_NO = @DC_NO", conn))
                            {
                                updateStatusCmd.Transaction = transaction;
                                updateStatusCmd.Parameters.AddWithValue("@DC_NO", dcNo);
                                updateStatusCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                updateStatusCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                int rowsAffected = updateStatusCmd.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"No record found in DC_DETAILS for DC_NO: {dcNo}.";
                                    throw new InvalidOperationException(lbalert.Text);
                                }
                            }

                            // Commit the transaction
                            transaction.Commit();
                            textgrno.Text = "";
                            Grid_View.DataSource = null;
                            Grid_View.DataBind();
                            btnCancel.Visible = false;
                            lbalert.Visible = true;
                            lbalert.Text = "DC cancelled and stock updated successfully.";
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