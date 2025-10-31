using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using static iTextSharp.text.pdf.AcroFields;

namespace IERP
{
    public partial class PRODUCTION_PLAN : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();

            if (!IsPostBack)
            {
                store();
                machine();
            }

            string wono = Session["wono"].ToString();
            string itemno = Session["itemno"]?.ToString();
            string qtytoproduce = Session["qtytoproduce"]?.ToString();
            // SQL query to select the 'Process' value from tbl_WorkOrder
            string query = "SELECT STATUS, QuantityToProduce, Item_No, BOM_NO, item_name,Process FROM tbl_WorkOrder WHERE WO_NO = @WO_NO AND Item_No = @item_no AND QuantitytoProduce = @qtyproduce";

            // Using the connection and command to retrieve the data
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@WO_NO", wono); // Add WO_NO parameter to prevent SQL injection
                    cmd.Parameters.AddWithValue("@item_no", itemno); // Add WO_NO parameter to prevent SQL injection
                    cmd.Parameters.AddWithValue("@qtyproduce", qtytoproduce); // Add WO_NO parameter to prevent SQL injection

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader()) // Execute the query and get the first column value
                        {
                            if (reader.Read())
                            {
                                // Update the TextBox with the 'Process' value
                                txtstatus.Text = reader["STATUS"].ToString();
                                txtrequestedqty.Text = reader["QuantityToProduce"].ToString();
                                txtwono.Text = wono;
                                txtpartname.Text = reader["item_name"].ToString();
                                txtpartno.Text = reader["Item_No"].ToString();
                                process.Text = reader["Process"].ToString();

                                if (txtstatus.Text == "Open")
                                {
                                    txtstatus.Text = "Pending";
                                    txtfromdate.ReadOnly = true;
                                    process.ReadOnly = true;
                                    txttodate.ReadOnly = true;
                                    ddlStore.Enabled = true;
                                    txtscrapqty.ReadOnly = true;
                                    txtScrapreason.ReadOnly = true;
                                    txtmissedqty.ReadOnly = true;
                                    txtmissedreason.ReadOnly = true;
                                    //txtretqty.ReadOnly = true;
                                    //txtretreason.ReadOnly = true;
                                    //txtlossqty.ReadOnly = true;
                                    //txtlossreason.ReadOnly = true;
                                    //txtfrmdate2.ReadOnly = true;
                                    //txttodate2.ReadOnly = true;

                                }
                                else
                                {
                                    txtstatus.Text = "Issued";
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle any exceptions (e.g., database errors)
                        Response.Write("Error: " + ex.Message);
                    }
                }
            }
            lbalert.Visible = false;
            DetailGrid();
            
        }

        public void store()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand(@"
        SELECT ID, STORE_NAME, RACK_NO, 
               (STORE_NAME + ' - ' + RACK_NO) AS StoreRack 
        FROM STORE_MASTER 
        ORDER BY STORE_NAME, RACK_NO", con);

            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);

            ddlStore.DataSource = dt2;
            ddlStore.DataTextField = "StoreRack"; // Display "StoreName - RackNo"
            ddlStore.DataValueField = "ID";       // Keep ID for reference
            ddlStore.DataBind();

            ddlStore.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Store", "0"));
            con.Close();
        }
        public void machine()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select *  from [MACHINE_MASTER]  ", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlmachine.DataSource = dt2;
            ddlmachine.DataBind();
            con.Close();
        }
        private void DetailGrid()
        {
            string wono = Session["wono"].ToString();

            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM WORKORDER_DETAILS WHERE WO_NO = @wono;", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@wono", wono);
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

        private string GenerateNextPRONumber(SqlConnection con)
        {
            string lastPRONumber = null;
            // Fetch the last GE_NO number from the database
            string query = "SELECT TOP 1 PRO_NO FROM WORKORDER_DETAILS ORDER BY PRO_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastPRONumber = result != null ? result.ToString() : null;
            }

            // Generate the next GE_NO number
            if (!string.IsNullOrEmpty(lastPRONumber) && lastPRONumber.StartsWith("PRO"))
            {
                int lastNumber = int.Parse(lastPRONumber.Substring(3));
                return "PRO" + (lastNumber + 1).ToString("D4");
            }
            else
            {
                return "PRO0001"; // Default for first entry
            }
        }

        protected void btn_SaveTransport_Click(object sender, EventArgs e)
        {
            Validationtextox();
            if (lbalert.Visible)
            {
                return;
            }

            // Existing variables (unchanged)
            string Pfromdate = txtfromdate.Text.Trim();
            string Ptodate = txttodate.Text.Trim();
            string proqty = txtprodqty.Text.Trim();
            string storeRack = ddlStore.SelectedItem.Text; // "MainStore - R1"
            string[] parts = storeRack.Split('-');
            string storeName = parts.Length > 0 ? parts[0].Trim() : "";
            string rackNo = parts.Length > 1 ? parts[1].Trim() : "";
            string machinename = ddlmachine.SelectedItem.Text.Trim();
            string scrapqty = txtscrapqty.Text.Trim();
            string Sreason = txtScrapreason.Text.Trim();
            string missedqty = txtmissedqty.Text.Trim();
            string Mreason = txtmissedreason.Text.Trim();
            string status = txtstatus.Text.Trim();
            string wono = Session["wono"]?.ToString();
            string WoNo_ = "";
            string partname = "";
            string process = "";
            string bomno = "";
            string partno = "";
            decimal woQty = 0;
            string operatorName = TextBox1.Text.Trim(); // Operator
            string status2 = TextBox2.Text.Trim(); // Status (new field)
            string remarks = TextBox3.Text.Trim(); // Remarks

            try
            {
                // Validate input quantities and ensure they are integers
                if (!decimal.TryParse(proqty?.Trim(), out decimal newProducedQty) || newProducedQty % 1 != 0 || newProducedQty <= 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter a valid Produced Qty (positive integer > 0).";
                    return;
                }
                if (!decimal.TryParse(scrapqty?.Trim(), out decimal newScrapQty) || newScrapQty % 1 != 0)
                {
                    newScrapQty = 0; // Default to 0 if invalid or not an integer
                }
                if (!decimal.TryParse(missedqty?.Trim(), out decimal newMissedQty) || newMissedQty % 1 != 0)
                {
                    newMissedQty = 0; // Default to 0 if invalid or not an integer
                }

                // Step 1: Retrieve work order details
                string query = "SELECT WO_NO, Item_No, BOM_NO, item_name, Process, QuantitytoProduce FROM tbl_WorkOrder WHERE WO_NO = @WO_NO";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                WoNo_ = reader["WO_NO"].ToString();
                                partno = reader["Item_No"].ToString();
                                partname = reader["item_name"].ToString();
                                process = reader["Process"].ToString();
                                bomno = reader["BOM_NO"].ToString();
                                woQty = reader["QuantitytoProduce"] != DBNull.Value ? Convert.ToDecimal(reader["QuantitytoProduce"]) : 0;
                            }
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Work Order not found.";
                                return;
                            }
                        }
                    }
                }

                // Step 2: Calculate total quantities already consumed
                decimal existingProducedQty = 0;
                decimal existingScrapQty = 0;
                decimal existingMissedQty = 0;
                string queryTotals = @"SELECT SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), PRODUCED_QTY), 0) AS DECIMAL(18,0))) AS TotalProduced,
                                     SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), SCRAP_QTY), 0) AS DECIMAL(18,0))) AS TotalScrap,
                                     SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), MISSED_QTY), 0) AS DECIMAL(18,0))) AS TotalMissed
                              FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(queryTotals, conn))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                existingProducedQty = reader["TotalProduced"] != DBNull.Value ? Convert.ToDecimal(reader["TotalProduced"]) : 0;
                                existingScrapQty = reader["TotalScrap"] != DBNull.Value ? Convert.ToDecimal(reader["TotalScrap"]) : 0;
                                existingMissedQty = reader["TotalMissed"] != DBNull.Value ? Convert.ToDecimal(reader["TotalMissed"]) : 0;
                            }
                        }
                    }
                }

                // Step 3: Validate new quantities against WO_QTY
                decimal totalExistingQty = existingProducedQty + existingScrapQty + existingMissedQty;
                decimal totalNewQty = newProducedQty + newScrapQty + newMissedQty;
                decimal totalQty = totalExistingQty + totalNewQty;

                if (totalQty > woQty)
                {
                    lbalert.Visible = true;
                    lbalert.Text = $"Total quantities (Produced: {newProducedQty}, Scrap: {newScrapQty}, Missed: {newMissedQty}) " +
                                   $"plus existing (Produced: {existingProducedQty}, Scrap: {existingScrapQty}, Missed: {existingMissedQty}) " +
                                   $"exceed WO Qty ({woQty}).";
                    return;
                }

                // Step 4: Check if WORKORDER_DETAILS record exists for WO_NO and PART_NO
                bool recordExists = false;
                string checkQuery = "SELECT COUNT(*) FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
                        int count = (int)cmd.ExecuteScalar();
                        recordExists = count > 0;
                    }

                    string nextPRONumber = GenerateNextPRONumber(conn); // Assuming this method exists

                    if (recordExists)
                    {
                        // Update existing WORKORDER_DETAILS record
                        string updateQuery = @"UPDATE WORKORDER_DETAILS
                                      SET PRODUCED_QTY = CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), PRODUCED_QTY), 0) + TRY_CONVERT(DECIMAL(18,0), @PRODUCED_QTY) AS VARCHAR(250)),
                                          SCRAP_QTY = CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), SCRAP_QTY), 0) + TRY_CONVERT(DECIMAL(18,0), @SCRAP_QTY) AS VARCHAR(250)),
                                          P_FROMDATE = @P_FROMDATE,
                                          P_TODATE = @P_TODATE,
                                          SCRAP_REASON = @SCRAP_REASON,
                                          MISSED_QTY = @MISSED_QTY,
                                          MISSED_REASON = @MISSED_REASON,
                                          STORE_NAME = @STORE_NAME,
                                          RACK_NO = @RACK_NO,
                                          STATUS = @STATUS,
                                          USERSTAMP = @Userstamp,
                                          TIMESTAMP = @Timestamp,
                                          OPERATOR = @OPERATOR,
                                          STATUS2 = @STATUS2,
                                          REMARKS = @REMARKS,
                                          MACHINE_NAME = @MACHINENAME,
                                          WORK_ORDER_QTY = @WORKORDERQTY
                                      WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PRODUCED_QTY", newProducedQty.ToString("F0")); // Integer as string
                            cmd.Parameters.AddWithValue("@SCRAP_QTY", newScrapQty.ToString("F0")); // Integer as string
                            cmd.Parameters.AddWithValue("@P_FROMDATE", Pfromdate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@P_TODATE", Ptodate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@SCRAP_REASON", Sreason ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@MISSED_QTY", newMissedQty.ToString("F0")); // Integer as string
                            cmd.Parameters.AddWithValue("@MISSED_REASON", Mreason ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@STORE_NAME", storeName ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@RACK_NO", rackNo ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@STATUS", "Closed");
                            cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text ?? (object)DBNull.Value);
                            cmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.AddWithValue("@OPERATOR", operatorName ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@STATUS2", status2 ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@REMARKS", remarks ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@MACHINENAME", machinename ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@WORKORDERQTY", woQty.ToString("F0")); // Integer as string

                            try
                            {
                                cmd.ExecuteNonQuery();
                                Console.WriteLine("Update successful.");
                            }
                            catch (SqlException ex)
                            {
                                Console.WriteLine($"SQL Error: {ex.Message}");
                                throw;
                            }
                        }
                    }
                    else
                    {
                        // Insert new WORKORDER_DETAILS record
                        string insertQuery = @"INSERT INTO WORKORDER_DETAILS
                                      (WO_NO, PART_NO, PART_NAME, PROCESS, PRODUCED_QTY, P_FROMDATE, P_TODATE,
                                       SCRAP_QTY, SCRAP_REASON, MISSED_QTY, MISSED_REASON, RETURN_QTY, RETURN_REASON,
                                       L_FROMDATE, L_TODATE, LOSS_QTY, LOSS_REASON, STORE_NAME, RACK_NO, PRO_NO, STATUS,
                                       USERSTAMP, TIMESTAMP, OPERATOR, STATUS2, REMARKS, MACHINE_NAME, WORK_ORDER_QTY)
                                      VALUES
                                      (@WO_NO, @PART_NO, @PART_NAME, @PROCESS, @PRODUCED_QTY, @P_FROMDATE, @P_TODATE,
                                       @SCRAP_QTY, @SCRAP_REASON, @MISSED_QTY, @MISSED_REASON, @RETURN_QTY, @RETURN_REASON,
                                       @L_FROMDATE, @L_TODATE, @LOSS_QTY, @LOSS_REASON, @STORE_NAME, @RACK_NO, @PRO_NO, @STATUS,
                                       @Userstamp, @Timestamp, @OPERATOR, @STATUS2, @REMARKS, @MACHINENAME, @WORKORDERQTY)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PART_NAME", partname ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PROCESS", process ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PRODUCED_QTY", newProducedQty.ToString("F0")); // Integer as string
                            cmd.Parameters.AddWithValue("@P_FROMDATE", Pfromdate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@P_TODATE", Ptodate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@SCRAP_QTY", newScrapQty.ToString("F0")); // Integer as string
                            cmd.Parameters.AddWithValue("@SCRAP_REASON", Sreason ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@MISSED_QTY", newMissedQty.ToString("F0")); // Integer as string
                            cmd.Parameters.AddWithValue("@MISSED_REASON", Mreason ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@RETURN_QTY", DBNull.Value);
                            cmd.Parameters.AddWithValue("@RETURN_REASON", DBNull.Value);
                            cmd.Parameters.AddWithValue("@L_FROMDATE", DBNull.Value);
                            cmd.Parameters.AddWithValue("@L_TODATE", DBNull.Value);
                            cmd.Parameters.AddWithValue("@LOSS_QTY", DBNull.Value);
                            cmd.Parameters.AddWithValue("@LOSS_REASON", DBNull.Value);
                            cmd.Parameters.AddWithValue("@STORE_NAME", storeName ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@RACK_NO", rackNo ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PRO_NO", nextPRONumber ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@STATUS", "Closed");
                            cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text ?? (object)DBNull.Value);
                            cmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.AddWithValue("@OPERATOR", operatorName ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@STATUS2", status2 ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@REMARKS", remarks ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@MACHINENAME", machinename ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@WORKORDERQTY", woQty.ToString("F0")); // Integer as string

                            try
                            {
                                cmd.ExecuteNonQuery();
                                Console.WriteLine("Insert successful.");
                            }
                            catch (SqlException ex)
                            {
                                Utilities.LogErrors(ex);
                            }
                        }
                    }
                }

                // Step 5: Stock update
                decimal stockqty = 0;
                decimal qtykg = 0;
                string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(stockpart, con))
                    {
                        cmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                stockqty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
                                qtykg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;
                                decimal totqty = stockqty + newProducedQty;
                                decimal totqtykg = qtykg + newProducedQty;
                                rdr.Close();
                                string updateStock = @"UPDATE STOCK
                                              SET QTY = @Qty, QTY_KG = @QtyKg,
                                                  F_USER_STAMP = @Userstamp,
                                                  F_TIME_STAMP = @Timestamp
                                              WHERE PART_ID = @PartNo";
                                using (SqlCommand stockCmd = new SqlCommand(updateStock, con))
                                {
                                    stockCmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
                                    stockCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = totqty;
                                    stockCmd.Parameters.Add("@QtyKg", SqlDbType.Decimal).Value = totqtykg;
                                    stockCmd.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
                                    stockCmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                                    stockCmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                rdr.Close();
                                string insertStock = @"INSERT INTO STOCK
                                              (PART_ID, QTY, QTY_KG, F_STATUS, F_USER_STAMP, F_TIME_STAMP)
                                              VALUES (@PartNo, @Qty, @QtyKg, @Status, @Userstamp, @Timestamp)";
                                using (SqlCommand stockCmd = new SqlCommand(insertStock, con))
                                {
                                    stockCmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
                                    stockCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = newProducedQty;
                                    stockCmd.Parameters.Add("@QtyKg", SqlDbType.Decimal).Value = newProducedQty;
                                    stockCmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = "NEW";
                                    stockCmd.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
                                    stockCmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                                    stockCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    // Step 6: Update/Insert STORE_TRANSACTION
                    string updateTransaction = @"
                UPDATE STORE_TRANSACTION
                SET QTY = QTY + @Qty,
                    STATUS = 'OPEN',
                    PRODUCTION_TYPE = 'PRODUCTION',
                    USERSTAMP = @Userstamp,
                    TIMESTAMP = @Timestamp,
                    STORE_NAME = @STORE_NAME,
                    RACK_NO = @RACK_NO
                WHERE ID = (
                    SELECT TOP 1 ID
                    FROM STORE_TRANSACTION
                    WHERE PART_NO = @PartNo AND PART_NAME = @PartName
                    ORDER BY TIMESTAMP ASC
                )";
                    using (SqlCommand transCmd = new SqlCommand(updateTransaction, con))
                    {
                        transCmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
                        transCmd.Parameters.Add("@PartName", SqlDbType.VarChar).Value = partname;
                        transCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = newProducedQty;
                        transCmd.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
                        transCmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                        transCmd.Parameters.Add("@STORE_NAME", SqlDbType.VarChar).Value = storeName;
                        transCmd.Parameters.Add("@RACK_NO", SqlDbType.VarChar).Value = rackNo;
                        int rowsAffected = transCmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            string insertTransaction = @"INSERT INTO STORE_TRANSACTION
                                                (PART_NO, PART_NAME, QTY, PRODUCTION_TYPE, STATUS, USERSTAMP, TIMESTAMP, STORE_NAME, RACK_NO)
                                                VALUES (@PartNo, @PartName, @Qty, 'PRODUCTION', 'OPEN', @Userstamp, @Timestamp, @STORE_NAME, @RACK_NO)";
                            using (SqlCommand insertCmd = new SqlCommand(insertTransaction, con))
                            {
                                insertCmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
                                insertCmd.Parameters.Add("@PartName", SqlDbType.VarChar).Value = partname;
                                insertCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = newProducedQty;
                                insertCmd.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
                                insertCmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                                insertCmd.Parameters.Add("@STORE_NAME", SqlDbType.VarChar).Value = storeName;
                                insertCmd.Parameters.Add("@RACK_NO", SqlDbType.VarChar).Value = rackNo;
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }

                //    // Step 7: Update/Insert GOODS_RECEIPT_DETAILS
                //    string updateTransaction1 = @"
                //UPDATE GOODS_RECEIPT_DETAILS
                //SET ACTUAL_QTY = ACTUAL_QTY + @Qty,
                //    STATUS = 'OPEN',
                //    USERSTAMP = @Userstamp,
                //    [TIMESTAMP] = @Timestamp
                //WHERE ID = (
                //    SELECT TOP 1 ID
                //    FROM GOODS_RECEIPT_DETAILS
                //    WHERE PART_NO = @PartNo AND PART_NAME = @PartName
                //    ORDER BY [TIMESTAMP] ASC
                //)";
                //    using (SqlCommand transCmd1 = new SqlCommand(updateTransaction1, con))
                //    {
                //        transCmd1.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
                //        transCmd1.Parameters.Add("@PartName", SqlDbType.VarChar).Value = partname;
                //        transCmd1.Parameters.Add("@Qty", SqlDbType.Decimal).Value = newProducedQty;
                //        transCmd1.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
                //        transCmd1.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                //        int rowsAffected = transCmd1.ExecuteNonQuery();
                //        if (rowsAffected == 0)
                //        {
                //            string insertTransaction1 = @"INSERT INTO GOODS_RECEIPT_DETAILS
                //                                 (PART_NO, PART_NAME, ACTUAL_QTY, STATUS, USERSTAMP, TIMESTAMP)
                //                                 VALUES (@PartNo, @PartName, @Qty, 'OPEN', @Userstamp, @Timestamp)";
                //            using (SqlCommand insertCmd = new SqlCommand(insertTransaction1, con))
                //            {
                //                insertCmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
                //                insertCmd.Parameters.Add("@PartName", SqlDbType.VarChar).Value = partname;
                //                insertCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = newProducedQty;
                //                insertCmd.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
                //                insertCmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                //                insertCmd.ExecuteNonQuery();
                //            }
                //        }
                //    }
                }

                // Step 8: Update tbl_WorkOrder status
                string updqry2 = "UPDATE tbl_WorkOrder SET STATUS = @STATUS WHERE WO_NO = @WO_NO";
                using (SqlConnection _con2 = new SqlConnection(connectionString))
                {
                    using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
                    {
                        _cmd2.Parameters.AddWithValue("@STATUS", "PRO Completed");
                        _cmd2.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                        _con2.Open();
                        _cmd2.ExecuteNonQuery();
                    }
                }

                DetailGrid();
                Clear1();
                lbalert.Visible = true;
                lbalert.Text = Alerts.Saved;
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                lbalert.Visible = true;
                lbalert.Text = "An error occurred: " + ex.Message;
            }
        }

        public void Clear1()
        {
            txtfromdate.Text = "";
            txttodate.Text = "";
            ddlStore.SelectedIndex = 0;
            ddlmachine.SelectedIndex = 0;

            txtprodqty.Text = "0.00";        // Produced Qty
            txtscrapqty.Text = "0.00";       // Scrap Qty
            txtScrapreason.Text = "";
            txtmissedqty.Text = "0.00";      // Missed Qty
            txtmissedreason.Text = "";
            txtstatus.Text = "";             // Status (old one)

            // New fields
            TextBox1.Text = "";   // Operator
            TextBox2.Text = "";   // Status2
            TextBox3.Text = "";   // Remarks

            // Uncomment below if you want to reset future fields too
            //txtretqty.Text = "0.00";
            //txtretreason.Text = "";
            //txtlossqty.Text = "0.00";
            //txtlossreason.Text = "";
            //txtfrmdate2.Text = "";
            //txttodate2.Text = "";

            lbalert.Visible = false;
            lbalert.Text = "";
        }



        public void Validationtextox()
        {
            if (string.IsNullOrWhiteSpace(txtfromdate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter From Date  ";
                txtfromdate.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txttodate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter To Date ";
                txttodate.Focus();
                return;
            }

            else if (string.IsNullOrWhiteSpace(txttodate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter To Date ";
                txttodate.Focus();
                return;
            }
            //else if (ddlStore.SelectedItem.Text.Trim() == "Select Store")
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Select Store ";
            //    ddlStore.Focus();
            //    return;
            //}
            else if (string.IsNullOrWhiteSpace(txtscrapqty.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Scrap Qty ";
                txtscrapqty.Focus();
                return;
            }
           
        }


    }
}