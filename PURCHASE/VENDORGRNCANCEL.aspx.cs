using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.PURCHASE
{
    public partial class VENDORGRNCANCEL : System.Web.UI.Page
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
  GRD.VENGRQTY,
  GRD.VENGRKG,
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
                //    using (SqlConnection conn = new SqlConnection(connStr))
                //    {
                //        conn.Open();
                //        using (SqlTransaction transaction = conn.BeginTransaction())
                //        {
                //            try
                //            {

                //                using (SqlCommand updateRemarksCmd = new SqlCommand(@"
                //                        UPDATE GOODS_RECEIPT_DETAILS
                //                        SET ATTR3 = @Remarks,STATUS = 'CANCEL'
                //                          WHERE GR_NO = @GR_NO", conn))
                //                {
                //                    updateRemarksCmd.Transaction = transaction;
                //                    updateRemarksCmd.Parameters.AddWithValue("@Remarks", remarks);
                //                    updateRemarksCmd.Parameters.AddWithValue("@GR_NO", grNo);
                //                    updateRemarksCmd.ExecuteNonQuery();
                //                }


                //                // Step 1: Collect GOODS_RECEIPT_DETAILS with BATCH_NO and aggregate for PURCHASE_ORDERDETAILS
                //                List<(string poNo, string partNo,  decimal balQty,  decimal qtyno, decimal qtykg)> grDetails = new List<(string, string,  decimal,  decimal, decimal)>();
                //                Dictionary<(string poNo, string partNo), decimal> poUpdates = new Dictionary<(string, string), decimal>();
                //                Dictionary<(string dcNo, string poNo, string partNo, string inPartNo), decimal> dcUpdates = new Dictionary<(string, string, string, string), decimal>();
                //                using (SqlCommand getGRDetailsCmd = new SqlCommand(@"
                //                    SELECT PO_NO, PART_NO, ACTUAL_QTY,VENGRQTY,VENGRKG
                //                    FROM GOODS_RECEIPT_DETAILS 
                //                    WHERE GR_NO = @GR_NO", conn))
                //                {
                //                    getGRDetailsCmd.Parameters.AddWithValue("@GR_NO", grNo);
                //                    getGRDetailsCmd.Transaction = transaction;

                //                    using (SqlDataReader reader = getGRDetailsCmd.ExecuteReader())
                //                    {
                //                        while (reader.Read())
                //                        {
                //                            string poNo = reader["PO_NO"] != DBNull.Value ? reader["PO_NO"].ToString() : string.Empty;
                //                            string partNo = reader["PART_NO"] != DBNull.Value ? reader["PART_NO"].ToString() : string.Empty;                                           
                //                            decimal balQty = reader["ACTUAL_QTY"] != DBNull.Value ? Convert.ToDecimal(reader["ACTUAL_QTY"]) : 0m;                                        
                //                              decimal qtyno = reader["INPUTQTY"] != DBNull.Value ? Convert.ToDecimal(reader["INPUTQTY"]) : 0m;
                //                            decimal qtykg = reader["CHANGEINPUTQTY"] != DBNull.Value ? Convert.ToDecimal(reader["CHANGEINPUTQTY"]) : 0m;


                //                            // Store for non-cumulative STORE_TRANSACTION updates
                //                            grDetails.Add((poNo, partNo,  balQty,  qtyno, qtykg));

                //                            // Aggregate for cumulative PURCHASE_ORDERDETAILS updates
                //                            var key = (poNo, partNo);
                //                            if (poUpdates.ContainsKey(key))
                //                                poUpdates[key] += balQty;
                //                            else
                //                                poUpdates[key] = balQty;

                //                            // Aggregate for cumulative STOCK updates
                //                        }
                //                    }
                //                }
                //                // Step 2: Update PURCHASE_ORDERDETAILS (non-cumulative)
                //                foreach (var item in grDetails)
                //                {
                //                    using (SqlCommand updateCmd = new SqlCommand(@"
                //            UPDATE PURCHASE_ORDERDETAILS
                //            SET PO_BALQTY = CAST(ISNULL(TRY_CAST(PO_BALQTY AS DECIMAL(18,2)), 0) + @Qty AS VARCHAR(250))
                //            WHERE PO_NO = @PO_NO AND PO_PART_NO = @PART_NO", conn))
                //                    {
                //                        updateCmd.Transaction = transaction;
                //                        updateCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = item.balQty;
                //                        updateCmd.Parameters["@Qty"].Precision = 18;
                //                        updateCmd.Parameters["@Qty"].Scale = 2;

                //                        updateCmd.Parameters.Add("@PO_NO", SqlDbType.VarChar, 50).Value = item.poNo;
                //                        updateCmd.Parameters.Add("@PART_NO", SqlDbType.VarChar, 50).Value = item.partNo;

                //                        updateCmd.ExecuteNonQuery();
                //                    }
                //                }


                //                List<(string partNo,  decimal balQty, string type, decimal qtyno, decimal qtykg)> rawMaterialUpdates = new List<(string,  decimal, string, decimal, decimal)>();

                //                foreach (var item in grDetails)
                //                {
                //                    string poNo = item.poNo;
                //                    string partNo = item.partNo;

                //                    decimal balQty = item.balQty;
                //                    decimal qtyno = item.qtyno;
                //                    decimal qtykg = item.qtykg;

                //                }


                //                using (SqlConnection connection = new SqlConnection(connStr))
                //                {
                //                    connection.Open();
                //                    using (SqlTransaction sqlTransaction = connection.BeginTransaction())
                //                    {
                //                        try
                //                        {
                //                            var updatedRawMaterialUpdates = new List<(string partNo,  decimal balQty, string type, decimal qtyno, decimal qtykg)>();
                //                            foreach (var item in rawMaterialUpdates)
                //                            {
                //                                var modifiedItem = item; // Copy the tuple

                //                                // Fetch RM_WEIGHT and MATERIAL_TYPE from PART_MASTER
                //                                decimal rmWeight = 0m;
                //                                string materialType = null;
                //                                string partQuery = "SELECT RM_WEIGHT, MATERIAL_TYPE FROM PART_MASTER WHERE PART_NO = @PartNo";
                //                                using (SqlCommand cmd = new SqlCommand(partQuery, connection))
                //                                {
                //                                    cmd.Transaction = sqlTransaction;
                //                                    cmd.Parameters.AddWithValue("@PartNo", item.partNo);
                //                                    using (SqlDataReader rdr1 = cmd.ExecuteReader())
                //                                    {
                //                                        if (rdr1.Read())
                //                                        {
                //                                            rmWeight = rdr1["RM_WEIGHT"] != DBNull.Value ? Convert.ToDecimal(rdr1["RM_WEIGHT"]) : 0m;
                //                                            materialType = rdr1["MATERIAL_TYPE"] != DBNull.Value ? rdr1["MATERIAL_TYPE"].ToString() : null;
                //                                        }
                //                                    }
                //                                }

                //                                // Initialize variables for STORE_TRANSACTION
                //                                decimal adjustedQty = item.balQty * rmWeight;
                //                                string qtyCheckQuery;
                //                                string updateQuery = "";
                //                                string balQtyValue = item.balQty.ToString();
                //                                string SHI = "";
                //                                string statusParam = "";


                //                                    qtyCheckQuery = @"
                //                                                SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
                //                                                ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY,
                //                                                STATUS
                //                                                FROM STORE_TRANSACTION 
                //                                                WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO";

                //                                    updateQuery = @"
                //                                                UPDATE STORE_TRANSACTION
                //                                                SET QTYKGS = CAST(ROUND(ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) - @qtykg, 0) AS INT),
                //                                                 QTY = ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) - @qtyno,
                //                                                 STATUS = @Status
                //                                                WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO";
                //                                //}

                //                                // Check STORE_TRANSACTION quantities
                //                                //using (SqlCommand checkQtyCmd = new SqlCommand(qtyCheckQuery, connection))
                //                                using (SqlCommand checkQtyCmd = new SqlCommand(qtyCheckQuery, connection))
                //                                {
                //                                    checkQtyCmd.Transaction = sqlTransaction;
                //                                    checkQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);

                //                                        checkQtyCmd.Parameters.AddWithValue("@GR_NO", grNo);                                                 

                //                                    using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                //                                    {
                //                                        if (reader.Read())
                //                                        {
                //                                            decimal currentQtyKgs = reader.GetDecimal(reader.GetOrdinal("QTYKGS"));
                //                                            decimal currentQty = reader.GetDecimal(reader.GetOrdinal("QTY"));
                //                                            statusParam = reader.IsDBNull(reader.GetOrdinal("STATUS")) ? "" : reader.GetString(reader.GetOrdinal("STATUS"));                                                           
                //                                                if (currentQtyKgs < item.qtykg)
                //                                                {
                //                                                    //adjustedQty = currentQtyKgs;
                //                                                    lbalert.Visible = true;
                //                                                    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                //                                                    return;
                //                                                }
                //                                                if (currentQty < item.qtyno)
                //                                                {
                //                                                    //modifiedItem.balQty = currentQty;
                //                                                    lbalert.Visible = true;
                //                                                    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                //                                                    return;
                //                                                }
                //                                           }
                //                                        else
                //                                        {
                //                                            lbalert.Visible = true;
                //                                            lbalert.Text = $"No stock found for PART_NO: {item.partNo}, " +
                //                                                           $"{(item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase) ? $"BATCH_NO: {item.batchNo}" : $"GR_NO: {grNo}")}";
                //                                            throw new InvalidOperationException(lbalert.Text);
                //                                        }
                //                                    }
                //                                }

                //                                // Update STORE_TRANSACTION
                //                                if (statusParam == "OPEN")
                //                                {
                //                                    statusParam = "CLOSE";
                //                                }

                //                                using (SqlCommand updateQtyCmd = new SqlCommand(updateQuery, connection))
                //                                {
                //                                    updateQtyCmd.Transaction = sqlTransaction;
                //                                    updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", balQtyValue);
                //                                    updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", adjustedQty);
                //                                    updateQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                //                                    updateQtyCmd.Parameters.AddWithValue("@Status", statusParam);                                                   
                //                                        updateQtyCmd.Parameters.AddWithValue("@GR_NO", grNo);

                //                                    updateQtyCmd.ExecuteNonQuery();
                //                                }

                //                                // Check updated STORE_TRANSACTION quantities
                //                                string postUpdateCheckQuery = item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase)
                //                                    ? @"
                //                                SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
                //                                   ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                //                                    FROM STORE_TRANSACTION 
                //                                        WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO"
                //                                    : @"
                //                                    SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
                //                                    ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                //                                    FROM STORE_TRANSACTION 
                //                                    WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO";

                //                                using (SqlCommand postUpdateCmd = new SqlCommand(postUpdateCheckQuery, connection))
                //                                {
                //                                    postUpdateCmd.Transaction = sqlTransaction;
                //                                    postUpdateCmd.Parameters.AddWithValue("@PART_NO", item.partNo);

                //                                        postUpdateCmd.Parameters.AddWithValue("@GR_NO", grNo);


                //                                    using (SqlDataReader postUpdateReader = postUpdateCmd.ExecuteReader())
                //                                    {
                //                                        if (postUpdateReader.Read())
                //                                        {
                //                                            //decimal updatedQtyKgs = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTYKGS"));
                //                                            //decimal updatedQty = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY"));
                //                                            decimal updatedQtyKgs = postUpdateReader.IsDBNull(postUpdateReader.GetOrdinal("QTYKGS"))
                //                                                ? 0.00m
                //                                                : postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTYKGS"));

                //                                            decimal updatedQty = postUpdateReader.IsDBNull(postUpdateReader.GetOrdinal("QTY"))
                //                                                ? 0.00m
                //                                                : postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY"));
                //                                            // Check if either quantity is negative
                //                                            //if (updatedQtyKgs <= 0.00m || updatedQty <= 0.00m)
                //                                            //{
                //                                            //    negativeQtyKgsCount++;
                //                                            //}
                //                                        }

                //                                    }
                //                                }

                //                                // STOCK table update logic
                //                                // Calculate adjusted quantity for STOCK
                //                                decimal stockAdjustedQty = item.qtykg;
                //                                string stockUpdateQuery = "";
                //                                //string stockBalQtyValue = item.qtyno.ToString();
                //                                decimal stockBalQtyValue = item.qtyno;

                //                                // Collect rows to update in STOCK
                //                                var rowsToUpdate = new List<(int stockId, decimal currentQtyKg, decimal currentQty, decimal rowAdjustedQty, decimal rowBalQty)>();
                //                                using (SqlCommand checkQtyCmd = new SqlCommand(@"
                //                                SELECT ID,
                //                                ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) AS QTY_KG, 
                //                                ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                //                                FROM STOCK 
                //                                WHERE PART_ID = @PART_ID", connection))
                //                                {
                //                                    checkQtyCmd.Transaction = sqlTransaction;
                //                                    checkQtyCmd.Parameters.AddWithValue("@PART_ID", item.partNo);

                //                                    using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                //                                    {
                //                                        while (reader.Read())
                //                                        {
                //                                            int stockId = reader.GetInt32(reader.GetOrdinal("ID"));
                //                                            decimal currentQtyKg = reader.GetDecimal(reader.GetOrdinal("QTY_KG"));
                //                                            decimal currentQty = reader.GetDecimal(reader.GetOrdinal("QTY"));

                //                                            decimal rowAdjustedQty = stockAdjustedQty;
                //                                            decimal rowBalQty = stockBalQtyValue;



                //                                                stockUpdateQuery = @"
                //                                                    UPDATE STOCK
                //                                                    SET QTY_KG = CAST(CAST(ROUND(ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) - @ADJUSTED_QTY, 0) AS INT) AS VARCHAR(50)),
                //                                                    QTY = CAST((ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) - @BAL_QTY) AS VARCHAR(50))
                //                                                    WHERE ID = @ID";


                //                                            rowsToUpdate.Add((stockId, currentQtyKg, currentQty, rowAdjustedQty, rowBalQty));
                //                                        }
                //                                    }
                //                                }

                //                                // Check if any rows were found in STOCK
                //                                if (!rowsToUpdate.Any())
                //                                {
                //                                    lbalert.Visible = true;
                //                                    lbalert.Text = $"No stock found for PART_ID: {item.partNo}.";
                //                                    throw new InvalidOperationException(lbalert.Text);
                //                                }

                //                                // Update each row in STOCK
                //                                foreach (var row in rowsToUpdate)
                //                                {
                //                                    using (SqlCommand updateQtyCmd = new SqlCommand(stockUpdateQuery, connection))
                //                                    {
                //                                        updateQtyCmd.Transaction = sqlTransaction;
                //                                        updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", row.rowBalQty);
                //                                        updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", row.rowAdjustedQty);
                //                                        updateQtyCmd.Parameters.AddWithValue("@ID", row.stockId);
                //                                        updateQtyCmd.ExecuteNonQuery();
                //                                    }
                //                                }

                //                                //                                            //Check updated STOCK quantities
                //                                using (SqlCommand postUpdateCmd = new SqlCommand(@"
                //                                SELECT ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) AS QTY_KG, 
                //                                ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                //                                FROM STOCK 
                //                                WHERE PART_ID = @PART_ID", connection))
                //                                {
                //                                    postUpdateCmd.Transaction = sqlTransaction;
                //                                    postUpdateCmd.Parameters.AddWithValue("@PART_ID", item.partNo);

                //                                    using (SqlDataReader postUpdateReader = postUpdateCmd.ExecuteReader())
                //                                    {
                //                                        while (postUpdateReader.Read())
                //                                        {
                //                                            decimal updatedQtyKg = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY_KG"));
                //                                            decimal updatedQty = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY"));
                //                                            //if (updatedQtyKg < 0 || updatedQty < 0)
                //                                            //{
                //                                            //    negativeQtyKgsCount++;
                //                                            //}
                //                                        }
                //                                    }
                //                                }

                //                                updatedRawMaterialUpdates.Add(modifiedItem);
                //                            }
                //                            rawMaterialUpdates = updatedRawMaterialUpdates;

                //                            // Commit the transaction if all operations succeed
                //                            sqlTransaction.Commit();
                //                        }
                //                        catch (Exception)
                //                        {
                //                            // Rollback the transaction on any error
                //                            sqlTransaction.Rollback();
                //                            throw; // Re-throw the exception to handle it upstream
                //                        }
                //                    }
                //                }


                //                // Step 6: Update GOODS_RECEIPT status to CANCEL
                //                using (SqlCommand updateStatusCmd = new SqlCommand(@"
                //                         UPDATE GOODS_RECEIPT
                //                         SET STATUS = 'CANCEL',
                //                         TIMESTAMP = @TIMESTAMP,
                //                         USERSTAMP = @USERSTAMP
                //                 WHERE GR_NO = @GR_NO", conn))
                //                {
                //                    updateStatusCmd.Transaction = transaction;
                //                    updateStatusCmd.Parameters.AddWithValue("@GR_NO", grNo);
                //                    updateStatusCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                //                    updateStatusCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));

                //                    int rowsAffected = updateStatusCmd.ExecuteNonQuery();
                //                    if (rowsAffected == 0)
                //                    {
                //                        lbalert.Visible = true;
                //                        lbalert.Text = $"No record found in GOODS_RECEIPT for GR_NO: {grNo}.";
                //                        throw new InvalidOperationException(lbalert.Text);
                //                    }
                //                }


                //                transaction.Commit();
                //                textgrno.Text = "";
                //                lbalert.Visible = true;
                //                lbalert.Text = "GR cancelled, PO balance and stock updated successfully.";
                //                Grid_View.DataSource = null;
                //                Grid_View.DataBind();
                //                btnCancel.Visible = false;

                //            }
                //            catch
                //            {
                //                transaction.Rollback();
                //                throw;
                //            }
                //        }
                //    }
                //}
                //catch (Exception ex)
                //{
                //    lbalert.Visible = true;
                //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error: {ex.Message}');", true);
                //    lbalert.Text = $"Error: {ex.Message}";
                //}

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
                            var grDetails = new List<(string poNo, string partNo, decimal balQty, decimal qtyno, decimal qtykg)>();
                            using (SqlCommand getGRDetailsCmd = new SqlCommand(@"
                            SELECT PO_NO, PART_NO, ACTUAL_QTY, VENGRQTY, VENGRKG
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
                                            Convert.ToDecimal(reader["ACTUAL_QTY"]),
                                            Convert.ToDecimal(reader["VENGRQTY"]),
                                            Convert.ToDecimal(reader["VENGRKG"])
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
                                    updateCmd.Parameters.AddWithValue("@Qty", item.qtyno);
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

                                            if (qtykgs < item.qtykg || qty < item.qtyno)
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
                                    updateStoreCmd.Parameters.AddWithValue("@qtykg", item.qtykg);
                                    updateStoreCmd.Parameters.AddWithValue("@qtyno", item.qtyno);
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
                                    updateStockCmd.Parameters.AddWithValue("@qtykg", Convert.ToDecimal(item.qtykg));
                                    updateStockCmd.Parameters.AddWithValue("@qtyno", Convert.ToDecimal(item.qtyno));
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





        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenModal", "showModal();", true);
            lbalert.Text = ""; // Clear alert if any
        }

        protected void updateDate_Click(object sender, EventArgs e)
        {
            string invDate = invdate.Text.Trim();
            string invNo = txtinvno.Text.Trim();
            string grNo = textgrno.Text.Trim();

            if (string.IsNullOrEmpty(invDate) && string.IsNullOrEmpty(invNo))
            {
                // One or both fields are empty
                // You can show a message or handle the error
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please enter  Invoice Date or Invoice Number.');", true);
                return;
            }
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            if (!string.IsNullOrEmpty(invDate) && !string.IsNullOrEmpty(invNo))
            {
                DateTime parsedDate;
                bool isValidDate = DateTime.TryParse(invdate.Text.Trim(), out parsedDate);
                string invDateFormatted = "";

                if (isValidDate)
                {
                    invDateFormatted = parsedDate.ToString("dd/MM/yyyy"); // This is a string in your desired format
                }
                else
                {
                    // Handle invalid date input
                    lbalert.Visible = true;
                    lbalert.Text = "Invalid invoice date format.";
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE GOODS_RECEIPT SET INV_DC_DATE = @invDate,INV_DC_NO = @inv WHERE GR_NO = @GR_NO";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@invdate", invDateFormatted);
                        cmd.Parameters.AddWithValue("@inv", invNo);
                        cmd.Parameters.AddWithValue("@GR_NO", grNo);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Invoice date or No updated successfully!";

                        }
                        else
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Check invoice date or no";
                        }
                    }
                }

            }


            else if (!string.IsNullOrEmpty(invNo))
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE GOODS_RECEIPT SET INV_DC_NO = @inv WHERE GR_NO = @GR_NO";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@inv", invNo);
                        cmd.Parameters.AddWithValue("@GR_NO", grNo);


                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {                            
                            lbalert.Visible = true;
                            lbalert.Text = "Invoice No updated successfully!";

                        }
                        else
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Check invoice number";
                        }
                    }
                }
            }
            else if (!string.IsNullOrEmpty(invDate))
            {
                DateTime parsedDate;
                bool isValidDate = DateTime.TryParse(invdate.Text.Trim(), out parsedDate);
                string invDateFormatted = "";

                if (isValidDate)
                {
                     invDateFormatted = parsedDate.ToString("dd/MM/yyyy"); // This is a string in your desired format
                }
                else
                {
                    // Handle invalid date input
                    lbalert.Visible = true;
                    lbalert.Text = "Invalid invoice date format.";
                    return;
                }


                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE GOODS_RECEIPT SET INV_DC_DATE = @invDate WHERE GR_NO =@GR_NO";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@invdate", invDateFormatted);
                        cmd.Parameters.AddWithValue("@GR_NO", grNo);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {                          
                            lbalert.Visible = true;
                            lbalert.Text = "Invoice Date updated successfully!";
                        }
                        else
                        {                            
                            lbalert.Visible = true;
                            lbalert.Text = "Check invoice date";
                        }
                    }
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "INCORRECT VAUE";
            }


        }
    }
}