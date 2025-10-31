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
    public partial class GR_Cancel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lbalert.Visible = false;
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();

            //Grid_View.Visible = false;
            //btnCancel.Visible = false;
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
                                GRD.BATCH_NO, 
                                GRD.ACTUAL_QTY,
                                GR.COMPANY_ID,
                                GR.COMPANY_NAME,
                                GRD.INV_DCQTY,
                                GRD.CHANGEINPUTQTY,
                                GR.STATUS
                             FROM GOODS_RECEIPT_DETAILS GRD
                             INNER JOIN GOODS_RECEIPT GR ON GRD.GR_NO = GR.GR_NO
                             WHERE GRD.GR_NO = @GR_NO";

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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // Open the modal popup

            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenModal", "showModal();", true);
            lbalert.Text = ""; // Clear alert if any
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
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {

                            using (SqlCommand updateRemarksCmd = new SqlCommand(@"
                                        UPDATE GOODS_RECEIPT_DETAILS
                                        SET ATTR3 = @Remarks,STATUS = 'CANCEL'
                                          WHERE GR_NO = @GR_NO", conn))
                            {
                                updateRemarksCmd.Transaction = transaction;
                                updateRemarksCmd.Parameters.AddWithValue("@Remarks", remarks);
                                updateRemarksCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                updateRemarksCmd.ExecuteNonQuery();
                            }


                            // Step 1: Collect GOODS_RECEIPT_DETAILS with BATCH_NO and aggregate for PURCHASE_ORDERDETAILS
                            List<(string poNo, string partNo, string batchNo, decimal balQty, string dcNo,decimal qtyno,decimal qtykg)> grDetails = new List<(string, string, string, decimal, string , decimal, decimal)>();
                            Dictionary<(string poNo, string partNo), decimal> poUpdates = new Dictionary<(string, string), decimal>();
                            Dictionary<(string dcNo, string poNo, string partNo, string inPartNo), decimal> dcUpdates = new Dictionary<(string, string, string, string), decimal>();
                            //using (SqlCommand getGRDetailsCmd = new SqlCommand(@"
                            //        SELECT PO_NO, PART_NO, BATCH_NO, ACTUAL_QTY,DC_NO,INPUTQTY,CHANGEINPUTQTY
                            //        FROM GOODS_RECEIPT_DETAILS 
                            //        WHERE GR_NO = @GR_NO", conn))
                            using (SqlCommand getGRDetailsCmd = new SqlCommand(@"
                                    SELECT PO_NO, PART_NO, BATCH_NO, ACTUAL_QTY,DC_NO,INV_DCQTY,CHANGEINPUTQTY
                                    FROM GOODS_RECEIPT_DETAILS 
                                    WHERE GR_NO = @GR_NO", conn))
                            {
                                getGRDetailsCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                getGRDetailsCmd.Transaction = transaction;

                                using (SqlDataReader reader = getGRDetailsCmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string poNo = reader["PO_NO"] != DBNull.Value ? reader["PO_NO"].ToString() : string.Empty;
                                        string partNo = reader["PART_NO"] != DBNull.Value ? reader["PART_NO"].ToString() : string.Empty;
                                        string batchNo = reader["BATCH_NO"] != DBNull.Value ? reader["BATCH_NO"].ToString() : string.Empty;
                                        decimal balQty = reader["ACTUAL_QTY"] != DBNull.Value ? Convert.ToDecimal(reader["ACTUAL_QTY"]) : 0m;
                                        string dcNo = reader["DC_NO"] != DBNull.Value ? reader["DC_NO"].ToString() : string.Empty;

                                        decimal qtyno = reader["INV_DCQTY"] != DBNull.Value ? Convert.ToDecimal(reader["INV_DCQTY"]) : 0m;
                                        decimal qtykg = reader["CHANGEINPUTQTY"] != DBNull.Value ? Convert.ToDecimal(reader["CHANGEINPUTQTY"]) : 0m;


                                        // Store for non-cumulative STORE_TRANSACTION updates
                                        grDetails.Add((poNo, partNo, batchNo, balQty, dcNo, qtyno, qtykg));

                                        // Aggregate for cumulative PURCHASE_ORDERDETAILS updates
                                        var key = (poNo, partNo);
                                        if (poUpdates.ContainsKey(key))
                                            poUpdates[key] += balQty;
                                        else
                                            poUpdates[key] = balQty;

                                        // Aggregate for cumulative STOCK updates
                                    }
                                }
                            }
                            // Step 2: Update PURCHASE_ORDERDETAILS (non-cumulative)
                            foreach (var item in grDetails)
                            {
                                using (SqlCommand updateCmd = new SqlCommand(@"
                            UPDATE PURCHASE_ORDERDETAILS
                            SET PO_BALQTY = CAST(ISNULL(TRY_CAST(PO_BALQTY AS DECIMAL(18,2)), 0) + @Qty AS VARCHAR(250))
                            WHERE PO_NO = @PO_NO AND PO_PART_NO = @PART_NO", conn))
                                {
                                    updateCmd.Transaction = transaction;
                                    updateCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = item.balQty;
                                    updateCmd.Parameters["@Qty"].Precision = 18;
                                    updateCmd.Parameters["@Qty"].Scale = 2;

                                    updateCmd.Parameters.Add("@PO_NO", SqlDbType.VarChar, 50).Value = item.poNo;
                                    updateCmd.Parameters.Add("@PART_NO", SqlDbType.VarChar, 50).Value = item.partNo;

                                    updateCmd.ExecuteNonQuery();
                                }
                            }

                            // Step 3: Process each GOODS_RECEIPT_DETAILS row and collect for STORE_TRANSACTION (non-cumulative)
                            // Step 3: Process each GOODS_RECEIPT_DETAILS row and collect for STORE_TRANSACTION (non-cumulative)
                            List<(string partNo, string batchNo, decimal balQty, string type,decimal qtyno,decimal qtykg)> rawMaterialUpdates = new List<(string, string, decimal, string,decimal,decimal)>();

                            foreach (var item in grDetails)
                            {
                                string poNo = item.poNo;
                                string partNo = item.partNo;
                                string batchNo = item.batchNo;
                                decimal balQty = item.balQty;
                                decimal qtyno = item.qtyno;
                                decimal qtykg = item.qtykg;


                                // Check if the PART_NO is of type RAW MATERIAL, SUBPART, or GENERAL
                                using (SqlCommand cmd = new SqlCommand(@"
                                        SELECT g.BATCH_NO, p.TYPE 
                                        FROM GOODS_RECEIPT_DETAILS g
                                        INNER JOIN PART_MASTER p ON g.PART_NO = p.PART_NO
                                        WHERE g.GR_NO = @GR_NO AND g.PART_NO = @PART_NO", conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.AddWithValue("@GR_NO", grNo);
                                    cmd.Parameters.AddWithValue("@PART_NO", partNo);

                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            string type = reader["TYPE"] != DBNull.Value ? reader["TYPE"].ToString() : string.Empty;

                                            if (type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(batchNo))
                                            {
                                                rawMaterialUpdates.Add((partNo, batchNo, balQty, type, qtyno, qtykg));
                                            }
                                            else if (type.Equals("SUBPART", StringComparison.OrdinalIgnoreCase) || type.Equals("GENERAL", StringComparison.OrdinalIgnoreCase) || type.Equals("PART", StringComparison.OrdinalIgnoreCase))
                                            {
                                                rawMaterialUpdates.Add((partNo, batchNo, balQty, type, qtyno, qtykg));                                            }
                                        }
                                    }
                                }
                            }
                            // Step 4: Update STORE_TRANSACTION for raw materials, subparts, or general (non-cumulative)
                            // Define the counter variable before the foreach loop
                            //int negativeQtyKgsCount = 0;
                            using (SqlConnection connection = new SqlConnection(connStr))
                            {
                                connection.Open();
                                using (SqlTransaction sqlTransaction = connection.BeginTransaction())
                                {
                                    try
                                    {
                                        var updatedRawMaterialUpdates = new List<(string partNo, string batchNo, decimal balQty, string type, decimal qtyno, decimal qtykg)>();
                                        foreach (var item in rawMaterialUpdates)
                                        {
                                            var modifiedItem = item; // Copy the tuple

                                            // Fetch RM_WEIGHT and MATERIAL_TYPE from PART_MASTER
                                            decimal rmWeight = 0m;
                                            string materialType = null;
                                            string type = null;
                                            string partQuery = "SELECT RM_WEIGHT, MATERIAL_TYPE,type FROM PART_MASTER WHERE PART_NO = @PartNo";
                                            using (SqlCommand cmd = new SqlCommand(partQuery, connection))
                                            {
                                                cmd.Transaction = sqlTransaction;
                                                cmd.Parameters.AddWithValue("@PartNo", item.partNo);
                                                using (SqlDataReader rdr1 = cmd.ExecuteReader())
                                                {
                                                    if (rdr1.Read())
                                                    {
                                                        rmWeight = rdr1["RM_WEIGHT"] != DBNull.Value ? Convert.ToDecimal(rdr1["RM_WEIGHT"]) : 0m;
                                                        materialType = rdr1["MATERIAL_TYPE"] != DBNull.Value ? rdr1["MATERIAL_TYPE"].ToString() : null;
                                                       type  = rdr1["type"] != DBNull.Value ? rdr1["type"].ToString() : null;
                                                    }
                                                }
                                            }

                                            // Initialize variables for STORE_TRANSACTION
                                            decimal adjustedQty = item.balQty * rmWeight;
                                            string qtyCheckQuery;
                                            string updateQuery = "";
                                            string balQtyValue = item.balQty.ToString();
                                            string SHI = "";
                                            string statusParam = "";

                                            // Define queries for STORE_TRANSACTION
                                            if (item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase))
                                            {
                                                qtyCheckQuery = @"
                                                            SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
                                                             ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY,
                                                             STATUS
                                                                FROM STORE_TRANSACTION 
                                                                    WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO";

                                                if (materialType != null && materialType.Equals("COIL", StringComparison.OrdinalIgnoreCase))
                                                {
                                                    updateQuery = @"
                                                            UPDATE STORE_TRANSACTION
                                                            SET QTY = ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) - @qtyno,
                                                            QTYKGS = CAST(ROUND(ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) - @qtykg, 0) AS INT),
                                                            STATUS = @Status
                                                            WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO";
                                                }
                                                else
                                                {
                                                    updateQuery = @"
                                                    UPDATE STORE_TRANSACTION
                                                    SET QTYKGS = CAST(ROUND(ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) - @qtykg, 0) AS INT),
                                                    QTY = ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) - @qtyno,
                                                    STATUS = @Status
                                                    WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO";
                                                }
                                            }
                                            else // SUBPART or GENERAL
                                            {
                                                qtyCheckQuery = @"
                                                                SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
                                                                ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY,
                                                                STATUS
                                                                FROM STORE_TRANSACTION 
                                                                WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO";

                                                updateQuery = @"
                                                                UPDATE STORE_TRANSACTION
                                                                SET QTYKGS = CAST(ROUND(ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) - @qtykg, 0) AS INT),
                                                                 QTY = ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) - @qtyno,
                                                                 STATUS = @Status
                                                                WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO";
                                            }

                                            // Check STORE_TRANSACTION quantities
                                            //using (SqlCommand checkQtyCmd = new SqlCommand(qtyCheckQuery, connection))
                                            using (SqlCommand checkQtyCmd = new SqlCommand(qtyCheckQuery, connection))
                                            {
                                                checkQtyCmd.Transaction = sqlTransaction;
                                                checkQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                                if (item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase))
                                                {
                                                    checkQtyCmd.Parameters.AddWithValue("@BATCH_NO", item.batchNo);
                                                }
                                                else
                                                {
                                                    checkQtyCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                                }

                                                using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                                                {
                                                    if (reader.Read())
                                                    {
                                                        decimal currentQtyKgs = reader.GetDecimal(reader.GetOrdinal("QTYKGS"));
                                                        decimal currentQty = reader.GetDecimal(reader.GetOrdinal("QTY"));
                                                        statusParam = reader.IsDBNull(reader.GetOrdinal("STATUS")) ? "" : reader.GetString(reader.GetOrdinal("STATUS"));

                                                        if (item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase))
                                                        {
                                                            if (materialType != null && materialType.Equals("COIL", StringComparison.OrdinalIgnoreCase))
                                                            {
                                                                adjustedQty = item.qtykg;
                                                                if (currentQtyKgs < adjustedQty)
                                                                {
                                                                    //adjustedQty = currentQtyKgs;
                                                                    //balQtyValue = currentQty.ToString();
                                                                    lbalert.Visible = true;
                                                                    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                                    return;
                                                                }
                                                                else
                                                                {
                                                                    adjustedQty = item.qtykg;
                                                                    balQtyValue = (currentQtyKgs == adjustedQty) ? currentQty.ToString() : "0";
                                                                    //SHI = balQtyValue;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                //adjustedQty = item.qtykg;
                                                                if (currentQtyKgs < item.qtykg)
                                                                {
                                                                    //adjustedQty = currentQtyKgs;
                                                                    lbalert.Visible = true;
                                                                    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                                    return;
                                                                }
                                                                if (currentQty < item.qtyno)
                                                                {
                                                                    //modifiedItem.balQty = currentQty;
                                                                    lbalert.Visible = true;
                                                                    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                                    return;
                                                                }
                                                                adjustedQty = item.qtykg;
                                                                //balQtyValue = item.qtyno.ToString();
                                                                //balQtyValue = modifiedItem.balQty.ToString();
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (currentQtyKgs < item.qtykg)
                                                            {
                                                                //adjustedQty = currentQtyKgs;
                                                                lbalert.Visible = true;
                                                                lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                                return;
                                                            }
                                                            if (currentQty < item.qtyno)
                                                            {
                                                                //modifiedItem.balQty = currentQty;
                                                                lbalert.Visible = true;
                                                                lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                                return;
                                                            }
                                                            //balQtyValue = 

                                                        }
                                                    }
                                                    else
                                                    {
                                                        lbalert.Visible = true;
                                                        lbalert.Text = $"No stock found for PART_NO: {item.partNo}, " +
                                                                       $"{(item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase) ? $"BATCH_NO: {item.batchNo}" : $"GR_NO: {grNo}")}";
                                                        throw new InvalidOperationException(lbalert.Text);
                                                    }
                                                }
                                            }

                                            // Update STORE_TRANSACTION
                                            if (statusParam == "OPEN")
                                            {
                                                statusParam = "CLOSE";
                                            }
                                            else
                                            {
                                                lbalert.Visible = true;
                                                lbalert.Text = $"Its Not open for PART_NO: {item.partNo}, BATCH_NO: {item.batchNo}";
                                                return;
                                            }
                                            using (SqlCommand updateQtyCmd = new SqlCommand(updateQuery, connection))
                                            {
                                                updateQtyCmd.Transaction = sqlTransaction;
                                                updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", balQtyValue);
                                                updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", adjustedQty);
                                                updateQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                                updateQtyCmd.Parameters.AddWithValue("@Status", statusParam);
                                                if (item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase))
                                                {
                                                    updateQtyCmd.Parameters.AddWithValue("@BATCH_NO", item.batchNo);
                                                    updateQtyCmd.Parameters.AddWithValue("@qtyno", item.qtyno);
                                                    updateQtyCmd.Parameters.AddWithValue("@qtykg", item.qtykg);
                                                }
                                                else
                                                {
                                                    updateQtyCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                                }
                                                updateQtyCmd.ExecuteNonQuery();
                                            }

                                            // Check updated STORE_TRANSACTION quantities
                                            string postUpdateCheckQuery = item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase)
                                                ? @"
                                                SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
                                                   ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                                                    FROM STORE_TRANSACTION 
                                                        WHERE PART_NO = @PART_NO AND BATCH_NO = @BATCH_NO"
                                                : @"
                                                    SELECT ISNULL(CAST(QTYKGS AS DECIMAL(18,2)), 0) AS QTYKGS, 
                                                    ISNULL(CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                                                    FROM STORE_TRANSACTION 
                                                    WHERE PART_NO = @PART_NO AND GR_NO = @GR_NO";

                                            using (SqlCommand postUpdateCmd = new SqlCommand(postUpdateCheckQuery, connection))
                                            {
                                                postUpdateCmd.Transaction = sqlTransaction;
                                                postUpdateCmd.Parameters.AddWithValue("@PART_NO", item.partNo);
                                                if (item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase))
                                                {
                                                    postUpdateCmd.Parameters.AddWithValue("@BATCH_NO", item.batchNo);
                                                }
                                                else
                                                {
                                                    postUpdateCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                                }

                                                using (SqlDataReader postUpdateReader = postUpdateCmd.ExecuteReader())
                                                {
                                                    if (postUpdateReader.Read())
                                                    {
                                                        //decimal updatedQtyKgs = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTYKGS"));
                                                        //decimal updatedQty = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY"));
                                                        decimal updatedQtyKgs = postUpdateReader.IsDBNull(postUpdateReader.GetOrdinal("QTYKGS"))
                                                            ? 0.00m
                                                            : postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTYKGS"));

                                                        decimal updatedQty = postUpdateReader.IsDBNull(postUpdateReader.GetOrdinal("QTY"))
                                                            ? 0.00m
                                                            : postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY"));
                                                        // Check if either quantity is negative
                                                        //if (updatedQtyKgs <= 0.00m || updatedQty <= 0.00m)
                                                        //{
                                                        //    negativeQtyKgsCount++;
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        lbalert.Visible = true;
                                                        lbalert.Text = $"No stock found after update for PART_NO: {item.partNo}, " +
                                                                       $"{(item.type.Equals("RAW MATERIAL", StringComparison.OrdinalIgnoreCase) ? $"BATCH_NO: {item.batchNo}" : $"GR_NO: {grNo}")}";
                                                        throw new InvalidOperationException(lbalert.Text);
                                                    }
                                                }
                                            }

                                            // STOCK table update logic
                                            // Calculate adjusted quantity for STOCK
                                            decimal stockAdjustedQty = item.qtykg;
                                            string stockUpdateQuery = "";
                                            //string stockBalQtyValue = item.qtyno.ToString();
                                            decimal stockBalQtyValue = item.qtyno;

                                            // Collect rows to update in STOCK
                                            var rowsToUpdate = new List<(int stockId, decimal currentQtyKg, decimal currentQty, decimal rowAdjustedQty, decimal rowBalQty)>();
                                            using (SqlCommand checkQtyCmd = new SqlCommand(@"
                                                SELECT ID,
                                                ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) AS QTY_KG, 
                                                ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                                                FROM STOCK 
                                                WHERE PART_ID = @PART_ID", connection))
                                            {
                                                checkQtyCmd.Transaction = sqlTransaction;
                                                checkQtyCmd.Parameters.AddWithValue("@PART_ID", item.partNo);

                                                using (SqlDataReader reader = checkQtyCmd.ExecuteReader())
                                                {
                                                    while (reader.Read())
                                                    {
                                                        int stockId = reader.GetInt32(reader.GetOrdinal("ID"));
                                                        decimal currentQtyKg = reader.GetDecimal(reader.GetOrdinal("QTY_KG"));
                                                        decimal currentQty = reader.GetDecimal(reader.GetOrdinal("QTY"));

                                                        decimal rowAdjustedQty = stockAdjustedQty;
                                                        decimal rowBalQty = stockBalQtyValue;

                                                        if (materialType != null && materialType.Equals("COIL", StringComparison.OrdinalIgnoreCase))
                                                        {
                                                            // For COIL: Keep QTY unchanged, subtract from QTY_KG
                                                            //stockAdjustedQty = item.balQty;
                                                            //rowAdjustedQty = stockAdjustedQty;
                                                            //rowBalQty = currentQty;
                                                            //if (currentQtyKg < rowAdjustedQty)
                                                            //{
                                                            //    //rowAdjustedQty = currentQtyKg; // Prevent negative QTY_KG
                                                            //    //stockBalQtyValue = currentQty.ToString();
                                                            //    lbalert.Visible = true;
                                                            //    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                            //    return;
                                                            //}
                                                            //else
                                                            //{
                                                            //    rowAdjustedQty = stockAdjustedQty;
                                                            //    rowBalQty = Convert.ToDecimal(balQtyValue);
                                                            //    stockBalQtyValue = rowBalQty.ToString(); // Use negativeQtyKgsCount as per provided logic
                                                            //}
                                                            stockUpdateQuery = @"
                                                                        UPDATE STOCK
                                                                        SET QTY_KG = CAST(CAST(ROUND(ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) - @ADJUSTED_QTY, 0) AS INT) AS VARCHAR(50)),
                                                                          QTY = CAST((ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) - @BAL_QTY) AS VARCHAR(50))
                                                                        WHERE ID = @ID";
                                                        }
                                                        else
                                                        {
                                                            //stockBalQtyValue = item.balQty.ToString();
                                                            //rowBalQty = Convert.ToDecimal(stockBalQtyValue);

                                                            // Non-COIL: Subtract from both QTY_KG and QTY
                                                            //if (currentQtyKg < rowAdjustedQty)
                                                            //{
                                                            //    //rowAdjustedQty = currentQtyKg; // Prevent negative QTY_KG
                                                            //    lbalert.Visible = true;
                                                            //    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                            //    return;
                                                            //}
                                                            //if (currentQty < item.balQty)
                                                            //{
                                                            //    //rowBalQty = currentQty; // Prevent negative QTY
                                                            //    lbalert.Visible = true;
                                                            //    lbalert.Text = $"The given PART_NO: {item.partNo} has already been issued and cannot be cancelled.";
                                                            //    return;
                                                            //}
                                                            //stockBalQtyValue = rowBalQty.ToString();
                                                            stockUpdateQuery = @"
                                                                    UPDATE STOCK
                                                                    SET QTY_KG = CAST(CAST(ROUND(ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) - @ADJUSTED_QTY, 0) AS INT) AS VARCHAR(50)),
                                                                    QTY = CAST((ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) - @BAL_QTY) AS VARCHAR(50))
                                                                    WHERE ID = @ID";
                                                        }

                                                        rowsToUpdate.Add((stockId, currentQtyKg, currentQty, rowAdjustedQty, rowBalQty));
                                                    }
                                                }
                                            }

                                            // Check if any rows were found in STOCK
                                            if (!rowsToUpdate.Any())
                                            {
                                                lbalert.Visible = true;
                                                lbalert.Text = $"No stock found for PART_ID: {item.partNo}.";
                                                throw new InvalidOperationException(lbalert.Text);
                                            }

                                            // Update each row in STOCK
                                            foreach (var row in rowsToUpdate)
                                            {
                                                using (SqlCommand updateQtyCmd = new SqlCommand(stockUpdateQuery, connection))
                                                {
                                                    updateQtyCmd.Transaction = sqlTransaction;
                                                    updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", row.rowBalQty);
                                                    updateQtyCmd.Parameters.AddWithValue("@ADJUSTED_QTY", row.rowAdjustedQty);
                                                    updateQtyCmd.Parameters.AddWithValue("@ID", row.stockId);
                                                    updateQtyCmd.ExecuteNonQuery();
                                                }
                                            }

                                            //                                            //Check updated STOCK quantities
                                            using (SqlCommand postUpdateCmd = new SqlCommand(@"
                                                SELECT ISNULL(TRY_CAST(QTY_KG AS DECIMAL(18,2)), 0) AS QTY_KG, 
                                                ISNULL(TRY_CAST(QTY AS DECIMAL(18,2)), 0) AS QTY
                                                FROM STOCK 
                                                WHERE PART_ID = @PART_ID", connection))
                                            {
                                                postUpdateCmd.Transaction = sqlTransaction;
                                                postUpdateCmd.Parameters.AddWithValue("@PART_ID", item.partNo);

                                                using (SqlDataReader postUpdateReader = postUpdateCmd.ExecuteReader())
                                                {
                                                    while (postUpdateReader.Read())
                                                    {
                                                        decimal updatedQtyKg = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY_KG"));
                                                        decimal updatedQty = postUpdateReader.GetDecimal(postUpdateReader.GetOrdinal("QTY"));
                                                        //if (updatedQtyKg < 0 || updatedQty < 0)
                                                        //{
                                                        //    negativeQtyKgsCount++;
                                                        //}
                                                    }
                                                }
                                            }

                                            updatedRawMaterialUpdates.Add(modifiedItem);
                                        }
                                        rawMaterialUpdates = updatedRawMaterialUpdates;

                                        // Commit the transaction if all operations succeed
                                        sqlTransaction.Commit();
                                    }
                                    catch (Exception)
                                    {
                                        // Rollback the transaction on any error
                                        sqlTransaction.Rollback();
                                        throw; // Re-throw the exception to handle it upstream
                                    }
                                }
                            }






                            // Step 6: Update GOODS_RECEIPT status to CANCEL
                            using (SqlCommand updateStatusCmd = new SqlCommand(@"
                                         UPDATE GOODS_RECEIPT
                                         SET STATUS = 'CANCEL',
                                         TIMESTAMP = @TIMESTAMP,
                                         USERSTAMP = @USERSTAMP
                                 WHERE GR_NO = @GR_NO", conn))
                            {
                                updateStatusCmd.Transaction = transaction;
                                updateStatusCmd.Parameters.AddWithValue("@GR_NO", grNo);
                                updateStatusCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                                updateStatusCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));

                                int rowsAffected = updateStatusCmd.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"No record found in GOODS_RECEIPT for GR_NO: {grNo}.";
                                    throw new InvalidOperationException(lbalert.Text);
                                }
                            }

                            // Step 3: Update DC_DETAILS (non-cumulative)
                            foreach (var item in grDetails)
                            {
                                // Skip if DC_NO is empty
                                if (string.IsNullOrEmpty(item.dcNo))
                                    continue;

                                // Check if BAL_QTY in DC_DETAILS can be increased without issues
                                using (SqlCommand checkQtyCmd = new SqlCommand(@"
                                          SELECT ISNULL(TRY_CAST(BAL_QTY AS DECIMAL(18,2)), 0)
                                          FROM DC_DETAILS
                                          WHERE DC_NO = @DC_NO AND PONO = @PONO AND PART_NO = @PART_NO", conn))
                                {
                                    checkQtyCmd.Transaction = transaction;
                                    checkQtyCmd.Parameters.AddWithValue("@DC_NO", item.dcNo);
                                    checkQtyCmd.Parameters.AddWithValue("@PONO", item.poNo);
                                    checkQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);

                                    object result = checkQtyCmd.ExecuteScalar();
                                    decimal currentQty = 0m;

                                    if (result != null && result != DBNull.Value)
                                    {
                                        currentQty = Convert.ToDecimal(result);
                                    }

                                    // Optional: Check if the update is valid (e.g., ensure no negative quantities if required)
                                    // In this case, we're increasing BAL_QTY, so negative check may not be needed unless specified
                                }

                                // Update BAL_QTY in DC_DETAILS
                                using (SqlCommand updateQtyCmd = new SqlCommand(@"
                                         UPDATE DC_DETAILS
                                         SET BAL_QTY = CAST((ISNULL(TRY_CAST(BAL_QTY AS DECIMAL(18,2)), 0) + @BAL_QTY) AS VARCHAR(50))
                                         WHERE  PONO = @PONO AND PART_NO = @PART_NO", conn))
                                {
                                    updateQtyCmd.Transaction = transaction;
                                    updateQtyCmd.Parameters.AddWithValue("@BAL_QTY", item.balQty);
                                    updateQtyCmd.Parameters.AddWithValue("@DC_NO", item.dcNo);
                                    updateQtyCmd.Parameters.AddWithValue("@PONO", item.poNo);
                                    updateQtyCmd.Parameters.AddWithValue("@PART_NO", item.partNo);

                                    int rowsAffected = updateQtyCmd.ExecuteNonQuery();
                                    if (rowsAffected == 0)
                                    {
                                        //lbalert.Text = $"No record found in DC_DETAILS for DC_NO: {item.dcNo}, PONO: {item.poNo}, PART_NO: {item.partNo}.";
                                        //throw new InvalidOperationException(lbalert.Text);
                                        continue;
                                    }
                                }
                            }
                            transaction.Commit();
                            textgrno.Text = "";
                            lbalert.Visible = true;
                            lbalert.Text = "GR cancelled, PO balance and stock updated successfully.";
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