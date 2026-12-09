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
             
                BindDepartment();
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
        private void BindDepartment()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT DEPT_NAME FROM DEPARTMENT_MASTER ORDER BY DEPT_NAME";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlDepartment.DataSource = dt;
                    ddlDepartment.DataTextField = "DEPT_NAME";
                    ddlDepartment.DataValueField = "DEPT_NAME";
                    ddlDepartment.DataBind();
                }
            }

            ddlDepartment.Items.Insert(0, new ListItem("-- Select Department --", ""));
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

        //protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ddlmachine.Items.Clear();
        //    ddlmachine.Items.Insert(0, new ListItem("-- Select Machine --", ""));

        //    if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
        //    {
        //        BindMachine(ddlDepartment.SelectedValue);
        //    }
        //}
        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlmachine.Items.Clear();

            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
            {
                // sfup: STITCHING department ki Machine dropdown badulu LINE_MASTER data vastundi
                if (ddlDepartment.SelectedValue.Trim().Equals("STITCHING", StringComparison.OrdinalIgnoreCase))
                {
                    ddlmachine.Items.Insert(0, new ListItem("-- Select Line --", ""));
                    BindLine();
                }
                else
                {
                    ddlmachine.Items.Insert(0, new ListItem("-- Select Machine --", ""));
                    BindMachine(ddlDepartment.SelectedValue);
                }
            }
            else
            {
                ddlmachine.Items.Insert(0, new ListItem("-- Select Machine --", ""));
            }
        }
        private void BindLine()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT LINE_ID, LINE_NAME
            FROM [LINE_MASTER]
            WHERE STATUS = 'Active'
            ORDER BY LINE_NAME";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlmachine.DataSource = dt;
                    ddlmachine.DataTextField = "LINE_NAME";
                    ddlmachine.DataValueField = "LINE_NAME"; // Save cheseppudu machinename ee value ne veltundi
                    ddlmachine.DataBind();
                }
            }
        }

        private void BindMachine(string department)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT MACHINE_NAME
            FROM MACHINE_MASTER
            WHERE CAST(DESCRIPTION AS NVARCHAR(MAX)) = @DEPT_NAME
            ORDER BY MACHINE_NAME";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@DEPT_NAME", SqlDbType.NVarChar).Value = department;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlmachine.DataSource = dt;
                    ddlmachine.DataTextField = "MACHINE_NAME";
                    ddlmachine.DataValueField = "MACHINE_NAME";
                    ddlmachine.DataBind();
                }
            }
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

        //    private string GenerateNextPRONumber(SqlConnection con)
        //    {
        //        string lastPRONumber = null;
        //        // Fetch the last GE_NO number from the database
        //        string query = "SELECT TOP 1 PRO_NO FROM WORKORDER_DETAILS ORDER BY PRO_NO DESC";
        //        using (SqlCommand cmd = new SqlCommand(query, con))
        //        {
        //            object result = cmd.ExecuteScalar();
        //            lastPRONumber = result != null ? result.ToString() : null;
        //        }

        //        // Generate the next GE_NO number
        //        if (!string.IsNullOrEmpty(lastPRONumber) && lastPRONumber.StartsWith("PRO"))
        //        {
        //            int lastNumber = int.Parse(lastPRONumber.Substring(3));
        //            return "PRO" + (lastNumber + 1).ToString("D4");
        //        }
        //        else
        //        {
        //            return "PRO0001"; // Default for first entry
        //        }
        //    }
        //    //sfup
        //    protected void btn_SaveTransport_Click(object sender, EventArgs e)
        //    {
        //        Validationtextox();
        //        if (lbalert.Visible)
        //        {
        //            return;
        //        }

        //        // Existing variables (unchanged)
        //        //sfup
        //        string department = ddlDepartment.SelectedValue;
        //       // 
        //        string Pfromdate = txtfromdate.Text.Trim();
        //        string Ptodate = txttodate.Text.Trim();
        //        string proqty = txtprodqty.Text.Trim();
        //        string storeRack = ddlStore.SelectedItem.Text; // "MainStore - R1"
        //        string[] parts = storeRack.Split('-');
        //        string storeName = parts.Length > 0 ? parts[0].Trim() : "";
        //        string rackNo = parts.Length > 1 ? parts[1].Trim() : "";
        //        string machinename = ddlmachine.SelectedItem.Text.Trim();
        //        string scrapqty = txtscrapqty.Text.Trim();
        //        string Sreason = txtScrapreason.Text.Trim();
        //        string missedqty = txtmissedqty.Text.Trim();
        //        string Mreason = txtmissedreason.Text.Trim();
        //        string status = txtstatus.Text.Trim();
        //        string wono = Session["wono"]?.ToString();
        //        string WoNo_ = "";
        //        string partname = "";
        //        string process = "";
        //        string bomno = "";
        //        string partno = "";
        //        decimal woQty = 0;
        //        string operatorName = TextBox1.Text.Trim(); // Operator
        //        string status2 = TextBox2.Text.Trim(); // Status (new field)
        //        string remarks = TextBox3.Text.Trim(); // Remarks

        //        try
        //        {
        //            // Validate input quantities and ensure they are integers
        //            if (!decimal.TryParse(proqty?.Trim(), out decimal newProducedQty) || newProducedQty % 1 != 0 || newProducedQty <= 0)
        //            {
        //                lbalert.Visible = true;
        //                lbalert.Text = "Please Enter a valid Produced Qty (positive integer > 0).";
        //                return;
        //            }
        //            if (!decimal.TryParse(scrapqty?.Trim(), out decimal newScrapQty) || newScrapQty % 1 != 0)
        //            {
        //                newScrapQty = 0; // Default to 0 if invalid or not an integer
        //            }
        //            if (!decimal.TryParse(missedqty?.Trim(), out decimal newMissedQty) || newMissedQty % 1 != 0)
        //            {
        //                newMissedQty = 0; // Default to 0 if invalid or not an integer
        //            }
        //            //sfup
        //            if (string.IsNullOrEmpty(department))
        //            {
        //                lbalert.Visible = true;
        //                lbalert.Text = "Please select Department.";
        //                return;
        //            }

        //            // 

        //            // Step 1: Retrieve work order details
        //            string query = "SELECT WO_NO, Item_No, BOM_NO, item_name, Process, QuantitytoProduce FROM tbl_WorkOrder WHERE WO_NO = @WO_NO";
        //            using (SqlConnection conn = new SqlConnection(connectionString))
        //            {
        //                using (SqlCommand cmd = new SqlCommand(query, conn))
        //                {
        //                    cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //                    conn.Open();
        //                    using (SqlDataReader reader = cmd.ExecuteReader())
        //                    {
        //                        if (reader.Read())
        //                        {
        //                            WoNo_ = reader["WO_NO"].ToString();
        //                            partno = reader["Item_No"].ToString();
        //                            partname = reader["item_name"].ToString();
        //                            process = reader["Process"].ToString();
        //                            bomno = reader["BOM_NO"].ToString();
        //                            woQty = reader["QuantitytoProduce"] != DBNull.Value ? Convert.ToDecimal(reader["QuantitytoProduce"]) : 0;
        //                        }
        //                        else
        //                        {
        //                            lbalert.Visible = true;
        //                            lbalert.Text = "Work Order not found.";
        //                            return;
        //                        }
        //                    }
        //                }

        //                // 🔥 WORKORDER_DETAILS lo STATUS check
        //                string wdStatusQuery = "SELECT TOP 1 STATUS FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
        //                using (SqlCommand cmd2 = new SqlCommand(wdStatusQuery, conn))
        //                {
        //                    cmd2.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //                    cmd2.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);

        //                    object statusResult = cmd2.ExecuteScalar();
        //                    string wdStatus = (statusResult != null && statusResult != DBNull.Value)
        //                                      ? statusResult.ToString()
        //                                      : "";

        //                    if (wdStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        //                    {
        //                        lbalert.Visible = true;
        //                        lbalert.Text = "Please check the quality check for this first.";
        //                        return;
        //                    }
        //                }
        //            }

        //            // Step 2: Calculate total quantities already consumed
        //            decimal existingProducedQty = 0;
        //            decimal existingScrapQty = 0;
        //            decimal existingMissedQty = 0;
        //            string queryTotals = @"SELECT SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), PRODUCED_QTY), 0) AS DECIMAL(18,0))) AS TotalProduced,
        //                                 SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), SCRAP_QTY), 0) AS DECIMAL(18,0))) AS TotalScrap,
        //                                 SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), MISSED_QTY), 0) AS DECIMAL(18,0))) AS TotalMissed
        //                          FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO";
        //            using (SqlConnection conn = new SqlConnection(connectionString))
        //            {
        //                using (SqlCommand cmd = new SqlCommand(queryTotals, conn))
        //                {
        //                    cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //                    conn.Open();
        //                    using (SqlDataReader reader = cmd.ExecuteReader())
        //                    {
        //                        if (reader.Read())
        //                        {
        //                            existingProducedQty = reader["TotalProduced"] != DBNull.Value ? Convert.ToDecimal(reader["TotalProduced"]) : 0;
        //                            existingScrapQty = reader["TotalScrap"] != DBNull.Value ? Convert.ToDecimal(reader["TotalScrap"]) : 0;
        //                            existingMissedQty = reader["TotalMissed"] != DBNull.Value ? Convert.ToDecimal(reader["TotalMissed"]) : 0;
        //                        }
        //                    }
        //                }
        //            }

        //            // Step 3: Validate new quantities against WO_QTY
        //            decimal totalExistingQty = existingProducedQty;
        //            decimal totalNewQty = newProducedQty + newScrapQty + newMissedQty;
        //            decimal totalQty = totalExistingQty + totalNewQty;

        //            if (totalQty > woQty)
        //            {
        //                lbalert.Visible = true;
        //                lbalert.Text = $"Total quantities (Produced: {newProducedQty}) " +
        //                               $"plus existing (Produced: {existingProducedQty}) " +
        //                               $"exceed WO Qty ({woQty}).";
        //                return;
        //            }

        //            // Step 4: Check if WORKORDER_DETAILS record exists for WO_NO and PART_NO
        //            bool recordExists = false;
        //            string checkQuery = "SELECT COUNT(*) FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
        //            using (SqlConnection conn = new SqlConnection(connectionString))
        //            {
        //                conn.Open();
        //                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
        //                {
        //                    cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //                    cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
        //                    int count = (int)cmd.ExecuteScalar();
        //                    recordExists = count > 0;
        //                }

        //                string nextPRONumber = GenerateNextPRONumber(conn); // Assuming this method exists
        //                string fgQcValue7 = string.Empty;
        //                string fgQcQuery7 = "SELECT TOP 1 FG_QC FROM [tbl_WorkOrder] WHERE [WO_NO] = @WO_NO AND Item_No = @FG";

        //                using (SqlConnection con = new SqlConnection(connectionString))
        //                {
        //                    con.Open();
        //                    using (SqlCommand cmd = new SqlCommand(fgQcQuery7, con))
        //                    {
        //                        cmd.Parameters.AddWithValue("@WO_NO", wono);
        //                        cmd.Parameters.AddWithValue("@FG", partno);

        //                        object result = cmd.ExecuteScalar();

        //                        // Correctly convert the result to string
        //                        fgQcValue7 = (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
        //                    }
        //                }
        //                string status7 = "";
        //                if (fgQcValue7 != "1")
        //                {
        //                    status7 = "Closed";
        //                }
        //                else
        //                {
        //                    status7 = "Pending";
        //                }
        //                    if (recordExists)
        //                {
        //                    //sfup  DEPARTMENT = @DEPARTMENT,
        //                    // Update existing WORKORDER_DETAILS record
        //                    string updateQuery = @"UPDATE WORKORDER_DETAILS
        //                                  SET PRODUCED_QTY = CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), PRODUCED_QTY), 0) + TRY_CONVERT(DECIMAL(18,0), @PRODUCED_QTY) AS VARCHAR(250)),
        //                                      SCRAP_QTY = CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), SCRAP_QTY), 0) + TRY_CONVERT(DECIMAL(18,0), @SCRAP_QTY) AS VARCHAR(250)),
        //                                      P_FROMDATE = @P_FROMDATE,
        //                                      P_TODATE = @P_TODATE,
        //                                      SCRAP_REASON = @SCRAP_REASON,
        //                                      MISSED_QTY = @MISSED_QTY,
        //                                      MISSED_REASON = @MISSED_REASON,
        //                                      STORE_NAME = @STORE_NAME,
        //                                      RACK_NO = @RACK_NO,
        //                                      STATUS = @STATUS,
        //                                      USERSTAMP = @Userstamp,
        //                                      TIMESTAMP = @Timestamp,
        //                                      OPERATOR = @OPERATOR,
        //                                      STATUS2 = @STATUS2,
        //                                      REMARKS = @REMARKS,
        //                                      MACHINE_NAME = @MACHINENAME,
        //                                      WORK_ORDER_QTY = @WORKORDERQTY,
        //                                      DEPARTMENT = @DEPARTMENT
        //                                  WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
        //                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@PRODUCED_QTY", newProducedQty.ToString("F0")); // Integer as string
        //                        cmd.Parameters.AddWithValue("@SCRAP_QTY", newScrapQty.ToString("F0")); // Integer as string
        //                        cmd.Parameters.AddWithValue("@P_FROMDATE", Pfromdate ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@P_TODATE", Ptodate ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@SCRAP_REASON", Sreason ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MISSED_QTY", newMissedQty.ToString("F0")); // Integer as string
        //                        cmd.Parameters.AddWithValue("@MISSED_REASON", Mreason ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@STORE_NAME", storeName ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@RACK_NO", rackNo ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@STATUS", status7 ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text ?? (object)DBNull.Value);
        //                        cmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
        //                        cmd.Parameters.AddWithValue("@OPERATOR", operatorName ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@STATUS2", status2 ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@REMARKS", remarks ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MACHINENAME", machinename ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@WORKORDERQTY", woQty.ToString("F0")); // Integer as string
        //                        //sufup
        //                        cmd.Parameters.AddWithValue("@DEPARTMENT", department);
        //                        //

        //                        try
        //                        {
        //                            cmd.ExecuteNonQuery();
        //                            Console.WriteLine("Update successful.");
        //                            InsertProductionLog(conn, wono, partno, partname, woQty, newProducedQty, "UPDATE","Open");
        //                        }
        //                        catch (SqlException ex)
        //                        {
        //                            Console.WriteLine($"SQL Error: {ex.Message}");
        //                            throw;
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    //sfup @DEPARTMENT,
        //                    // Insert new WORKORDER_DETAILS record
        //                    string insertQuery = @"INSERT INTO WORKORDER_DETAILS
        //                                  (WO_NO, PART_NO, PART_NAME, PROCESS, DEPARTMENT, PRODUCED_QTY, P_FROMDATE, P_TODATE,
        //                                   SCRAP_QTY, SCRAP_REASON, MISSED_QTY, MISSED_REASON, RETURN_QTY, RETURN_REASON,
        //                                   L_FROMDATE, L_TODATE, LOSS_QTY, LOSS_REASON, STORE_NAME, RACK_NO, PRO_NO, STATUS,
        //                                   USERSTAMP, TIMESTAMP, OPERATOR, STATUS2, REMARKS, MACHINE_NAME, WORK_ORDER_QTY)
        //                                  VALUES
        //                                  (@WO_NO, @PART_NO, @PART_NAME, @PROCESS, @DEPARTMENT, @PRODUCED_QTY, @P_FROMDATE, @P_TODATE,
        //                                   @SCRAP_QTY, @SCRAP_REASON, @MISSED_QTY, @MISSED_REASON, @RETURN_QTY, @RETURN_REASON,
        //                                   @L_FROMDATE, @L_TODATE, @LOSS_QTY, @LOSS_REASON, @STORE_NAME, @RACK_NO, @PRO_NO, @STATUS,
        //                                   @Userstamp, @Timestamp, @OPERATOR, @STATUS2, @REMARKS, @MACHINENAME, @WORKORDERQTY)";
        //                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@PART_NAME", partname ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@PROCESS", process ?? (object)DBNull.Value);
        //                        //sfup
        //                        cmd.Parameters.AddWithValue("@DEPARTMENT", department);
        //                        // 
        //                        cmd.Parameters.AddWithValue("@PRODUCED_QTY", newProducedQty.ToString("F0")); // Integer as string
        //                        cmd.Parameters.AddWithValue("@P_FROMDATE", Pfromdate ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@P_TODATE", Ptodate ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@SCRAP_QTY", newScrapQty.ToString("F0")); // Integer as string
        //                        cmd.Parameters.AddWithValue("@SCRAP_REASON", Sreason ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MISSED_QTY", newMissedQty.ToString("F0")); // Integer as string
        //                        cmd.Parameters.AddWithValue("@MISSED_REASON", Mreason ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@RETURN_QTY", DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@RETURN_REASON", DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@L_FROMDATE", DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@L_TODATE", DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@LOSS_QTY", DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@LOSS_REASON", DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@STORE_NAME", storeName ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@RACK_NO", rackNo ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@PRO_NO", nextPRONumber ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@STATUS", status7 ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text ?? (object)DBNull.Value);
        //                        cmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
        //                        cmd.Parameters.AddWithValue("@OPERATOR", operatorName ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@STATUS2", status2 ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@REMARKS", remarks ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MACHINENAME", machinename ?? (object)DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@WORKORDERQTY", woQty.ToString("F0")); // Integer as string

        //                        try
        //                        {
        //                            cmd.ExecuteNonQuery();
        //                            Console.WriteLine("Insert successful.");
        //                            InsertProductionLog(conn, wono, partno, partname, woQty, newProducedQty, "INSERT", "Open");
        //                        }
        //                        catch (SqlException ex)
        //                        {
        //                            Utilities.LogErrors(ex);
        //                        }
        //                    }
        //                }
        //            }



        //            string fgQcValue = string.Empty;
        //            string fgQcQuery = "SELECT TOP 1 FG_QC FROM [tbl_WorkOrder] WHERE [WO_NO] = @WO_NO AND Item_No = @FG";

        //            using (SqlConnection con = new SqlConnection(connectionString))
        //            {
        //                con.Open();
        //                using (SqlCommand cmd = new SqlCommand(fgQcQuery, con))
        //                {
        //                    cmd.Parameters.AddWithValue("@WO_NO", wono);
        //                    cmd.Parameters.AddWithValue("@FG", partno);

        //                    object result = cmd.ExecuteScalar();

        //                    // Correctly convert the result to string
        //                    fgQcValue = (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
        //                }
        //            }



        //            if (fgQcValue != "1")
        //            {
        //                // Step 5: Stock update
        //                decimal stockqty = 0;
        //                decimal qtykg = 0;
        //                string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
        //                using (SqlConnection con = new SqlConnection(connectionString))
        //                {
        //                    con.Open();
        //                    using (SqlCommand cmd = new SqlCommand(stockpart, con))
        //                    {
        //                        cmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
        //                        using (SqlDataReader rdr = cmd.ExecuteReader())
        //                        {
        //                            if (rdr.Read())
        //                            {
        //                                stockqty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
        //                                qtykg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;
        //                                decimal totqty = stockqty + newProducedQty;
        //                                decimal totqtykg = qtykg + newProducedQty;
        //                                rdr.Close();
        //                                string updateStock = @"UPDATE STOCK
        //                                          SET QTY = @Qty, QTY_KG = @QtyKg,
        //                                              F_USER_STAMP = @Userstamp,
        //                                              F_TIME_STAMP = @Timestamp
        //                                          WHERE PART_ID = @PartNo";
        //                                using (SqlCommand stockCmd = new SqlCommand(updateStock, con))
        //                                {
        //                                    stockCmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
        //                                    stockCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = totqty;
        //                                    stockCmd.Parameters.Add("@QtyKg", SqlDbType.Decimal).Value = totqtykg;
        //                                    stockCmd.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
        //                                    stockCmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
        //                                    stockCmd.ExecuteNonQuery();
        //                                }
        //                            }
        //                            else
        //                            {
        //                                rdr.Close();
        //                                string insertStock = @"INSERT INTO STOCK
        //                                          (PART_ID, QTY, QTY_KG, F_STATUS, F_USER_STAMP, F_TIME_STAMP)
        //                                          VALUES (@PartNo, @Qty, @QtyKg, @Status, @Userstamp, @Timestamp)";
        //                                using (SqlCommand stockCmd = new SqlCommand(insertStock, con))
        //                                {
        //                                    stockCmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partno;
        //                                    stockCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = newProducedQty;
        //                                    stockCmd.Parameters.Add("@QtyKg", SqlDbType.Decimal).Value = newProducedQty;
        //                                    stockCmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = "NEW";
        //                                    stockCmd.Parameters.Add("@Userstamp", SqlDbType.VarChar).Value = lbusername.Text ?? (object)DBNull.Value;
        //                                    stockCmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
        //                                    stockCmd.ExecuteNonQuery();
        //                                }
        //                            }
        //                        }
        //                    }
        //                }


        //                if (!string.IsNullOrEmpty(partno))   // we treat Produced Qty as receipt
        //                {
        //                    DateTime currentDate = DateTime.Today;

        //                    // Open a transaction for the ledger operations
        //                    using (SqlConnection con = new SqlConnection(connectionString))
        //                    {
        //                        con.Open();
        //                        using (SqlTransaction transaction = con.BeginTransaction())
        //                        {
        //                            try
        //                            {
        //                                // 1. Check if the part exists in STOCK_LEDGER for the current date
        //                                string checkLedgerQuery = @"
        //            SELECT COUNT(*)
        //            FROM STOCK_LEDGER
        //            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
        //                                bool ledgerRecordExists = false;
        //                                using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, con, transaction))
        //                                {
        //                                    checkLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
        //                                    checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
        //                                    ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
        //                                }

        //                                // 2. Get opening stock from previous day or last available day
        //                                decimal openingStockQty = 0;
        //                                decimal openingStockValue = 0;
        //                                string previousDayQuery = @"
        //            SELECT TOP 1 ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
        //            FROM STOCK_LEDGER
        //            WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
        //            GROUP BY CAST([TIMESTAMP] AS DATE)
        //            ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
        //                                using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, con, transaction))
        //                                {
        //                                    previousDayCmd.Parameters.AddWithValue("@PartNo", partno);
        //                                    previousDayCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
        //                                    using (SqlDataReader reader = previousDayCmd.ExecuteReader())
        //                                    {
        //                                        if (reader.Read())
        //                                        {
        //                                            openingStockQty = reader.GetDecimal(0);
        //                                            openingStockValue = reader.GetDecimal(1);
        //                                        }
        //                                    }
        //                                }

        //                                // 3. Calculate RECEIPT_VALUE
        //                                // Assuming rate is not available here, use 0 (or fetch from BOM/STOCK if needed)
        //                                decimal receiptValue = 0;   // placeholder – adjust if you have Rate

        //                                if (ledgerRecordExists)
        //                                {
        //                                    // Update existing record
        //                                    string updateLedgerQuery = @"
        //                UPDATE STOCK_LEDGER
        //                SET RECEIPT_QTY = RECEIPT_QTY + @ReceivedQty,
        //                    RECEIPT_VALUE = RECEIPT_VALUE + @ReceiptValue,
        //                    [TIMESTAMP] = @Now,
        //                    USER_STAMP = @User
        //                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
        //                                    using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, con, transaction))
        //                                    {
        //                                        updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", newProducedQty);
        //                                        updateLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
        //                                        updateLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
        //                                        updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
        //                                        updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
        //                                        updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
        //                                        updateLedgerCmd.ExecuteNonQuery();
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    // Insert new record
        //                                    string insertLedgerQuery = @"
        //                INSERT INTO STOCK_LEDGER
        //                (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
        //                 [TIMESTAMP], USER_STAMP)
        //                VALUES
        //                (@PartNo, @OpeningStockQty, @OpeningStockValue, @ReceivedQty, @ReceiptValue,
        //                 @Now, @User)";
        //                                    using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, con, transaction))
        //                                    {
        //                                        insertLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
        //                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
        //                                        insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
        //                                        insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", newProducedQty);
        //                                        insertLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
        //                                        insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
        //                                        insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
        //                                        insertLedgerCmd.ExecuteNonQuery();
        //                                    }
        //                                }

        //                                transaction.Commit();
        //                            }
        //                            catch
        //                            {
        //                                transaction.Rollback();
        //                                throw;
        //                            }
        //                        }
        //                    }
        //                }
        //            }

        //            // Step 8: Update tbl_WorkOrder status
        //            //string updqry2 = "UPDATE tbl_WorkOrder SET STATUS = @STATUS WHERE WO_NO = @WO_NO";
        //            //using (SqlConnection _con2 = new SqlConnection(connectionString))
        //            //{
        //            //    using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
        //            //    {
        //            //        _cmd2.Parameters.AddWithValue("@STATUS", "PRO Completed");
        //            //        _cmd2.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //            //        _con2.Open();
        //            //        _cmd2.ExecuteNonQuery();
        //            //    }
        //            //}
        //            decimal totalProduced = existingProducedQty + newProducedQty;
        //            decimal totalScrap = newScrapQty;
        //            decimal totalProducedPlusScrap = totalProduced + totalScrap;

        //            string newWOStatus = "Closed";


        //            if (Math.Abs(totalProducedPlusScrap - woQty) < 0.001M)
        //            {
        //                newWOStatus = "PRO Completed";
        //            }


        //            string updqry2 = "UPDATE tbl_WorkOrder SET STATUS = @STATUS WHERE WO_NO = @WO_NO";
        //            using (SqlConnection _con2 = new SqlConnection(connectionString))
        //            {
        //                using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
        //                {
        //                    _cmd2.Parameters.AddWithValue("@STATUS", newWOStatus);
        //                    _cmd2.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
        //                    _con2.Open();
        //                    _cmd2.ExecuteNonQuery();
        //                }
        //            }

        //            // ✅ Update Production Log
        //            if (fgQcValue != "1")
        //            {
        //                string updateWO = @"
        //UPDATE WORKORDER_PRODUCTION_LOG
        //SET STATUS = @Status
        //WHERE WO_NO = @WONo AND PART_NO = @PartNo";

        //                using (SqlConnection _con = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(updateWO, _con))
        //                    {
        //                        cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = "Closed";
        //                        cmd.Parameters.Add("@User", SqlDbType.VarChar).Value = string.IsNullOrEmpty(lbusername.Text) ? "QC_USER" : lbusername.Text;
        //                        cmd.Parameters.Add("@WONo", SqlDbType.VarChar).Value = string.IsNullOrEmpty(wono) ? (object)DBNull.Value : wono;
        //                        cmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = string.IsNullOrEmpty(partno) ? (object)DBNull.Value : partno;

        //                        _con.Open(); // 🔥 IMPORTANT (you missed this)
        //                        cmd.ExecuteNonQuery();
        //                    }
        //                }
        //            }

        //            DetailGrid();
        //            Clear1();
        //            lbalert.Visible = true;
        //            lbalert.Text = Alerts.Saved;
        //        }
        //        catch (Exception ex)
        //        {
        //            Utilities.LogErrors(ex);
        //            lbalert.Visible = true;
        //            lbalert.Text = "An error occurred: " + ex.Message;
        //        }
        //    }


        //    private void InsertProductionLog(SqlConnection conn, string woNo, string partNo, string partName, decimal woQty, decimal producedQty, string logType, string status)
        //    {
        //        string logQuery = @"INSERT INTO WORKORDER_PRODUCTION_LOG
        //            (WO_NO, PART_NO, PART_NAME, WO_QTY, PRODUCED_QTY, LOG_TYPE, USERSTAMP, TIMESTAMP, STATUS)
        //            VALUES
        //            (@WO_NO, @PART_NO, @PART_NAME, @WO_QTY, @PRODUCED_QTY, @LOG_TYPE, @USERSTAMP, @TIMESTAMP, @STATUS)";

        //        using (SqlCommand logCmd = new SqlCommand(logQuery, conn))
        //        {
        //            logCmd.Parameters.AddWithValue("@WO_NO", woNo ?? (object)DBNull.Value);
        //            logCmd.Parameters.AddWithValue("@PART_NO", partNo ?? (object)DBNull.Value);
        //            logCmd.Parameters.AddWithValue("@PART_NAME", partName ?? (object)DBNull.Value);
        //            logCmd.Parameters.AddWithValue("@WO_QTY", woQty);
        //            logCmd.Parameters.AddWithValue("@PRODUCED_QTY", producedQty);
        //            logCmd.Parameters.AddWithValue("@LOG_TYPE", logType);                            // 🔥 once only
        //            logCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text ?? (object)DBNull.Value);
        //            logCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
        //            logCmd.Parameters.AddWithValue("@STATUS", status ?? (object)DBNull.Value);     // 🔥 @STATUS correct
        //            logCmd.ExecuteNonQuery();
        //        }
        //    }
        protected void btn_SaveTransport_Click(object sender, EventArgs e)
        {
            Validationtextox();
            if (lbalert.Visible)
            {
                return;
            }

            // Existing variables (unchanged)
            string department = ddlDepartment.SelectedValue;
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

            // ===== SINGLE CONNECTION & TRANSACTION =====
            SqlConnection conn = null;
            SqlTransaction transaction = null;

            try
            {
                conn = new SqlConnection(connectionString);
                conn.Open();
                transaction = conn.BeginTransaction();

                // Validate input quantities
                if (!decimal.TryParse(proqty?.Trim(), out decimal newProducedQty) || newProducedQty % 1 != 0 || newProducedQty <= 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter a valid Produced Qty (positive integer > 0).";
                    transaction.Rollback();
                    return;
                }
                if (!decimal.TryParse(scrapqty?.Trim(), out decimal newScrapQty) || newScrapQty % 1 != 0)
                {
                    newScrapQty = 0;
                }
                if (!decimal.TryParse(missedqty?.Trim(), out decimal newMissedQty) || newMissedQty % 1 != 0)
                {
                    newMissedQty = 0;
                }
                if (string.IsNullOrEmpty(department))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please select Department.";
                    transaction.Rollback();
                    return;
                }

                // ============ STEP 1: RETRIEVE WORK ORDER DETAILS (SAME TRANSACTION) ============
                string query = "SELECT WO_NO, Item_No, BOM_NO, item_name, Process, QuantitytoProduce FROM tbl_WorkOrder WHERE WO_NO = @WO_NO";
                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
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
                            transaction.Rollback();
                            return;
                        }
                    }
                }

                // 🔥 CHECK WORKORDER_DETAILS STATUS (SAME TRANSACTION)
                string wdStatusQuery = "SELECT TOP 1 STATUS FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
                using (SqlCommand cmd2 = new SqlCommand(wdStatusQuery, conn, transaction))
                {
                    cmd2.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                    cmd2.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);

                    object statusResult = cmd2.ExecuteScalar();
                    string wdStatus = (statusResult != null && statusResult != DBNull.Value)
                                      ? statusResult.ToString()
                                      : "";

                    if (wdStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Please check the quality check for this first.";
                        transaction.Rollback();
                        return;
                    }
                }

                // ============ STEP 2: CALCULATE TOTAL QUANTITIES (SAME TRANSACTION) ============
                decimal existingProducedQty = 0;
                decimal existingScrapQty = 0;
                decimal existingMissedQty = 0;
                string queryTotals = @"SELECT SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), PRODUCED_QTY), 0) AS DECIMAL(18,0))) AS TotalProduced,
                                     SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), SCRAP_QTY), 0) AS DECIMAL(18,0))) AS TotalScrap,
                                     SUM(CAST(COALESCE(TRY_CONVERT(DECIMAL(18,0), MISSED_QTY), 0) AS DECIMAL(18,0))) AS TotalMissed
                              FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO";
                using (SqlCommand cmd = new SqlCommand(queryTotals, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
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

                // ============ STEP 3: VALIDATE NEW QUANTITIES (SAME TRANSACTION) ============
                decimal totalExistingQty = existingProducedQty;
                decimal totalNewQty = newProducedQty + newScrapQty + newMissedQty;
                decimal totalQty = totalExistingQty + totalNewQty;

                if (totalQty > woQty)
                {
                    lbalert.Visible = true;
                    lbalert.Text = $"Total quantities (Produced: {newProducedQty}) " +
                                   $"plus existing (Produced: {existingProducedQty}) " +
                                   $"exceed WO Qty ({woQty}).";
                    transaction.Rollback();
                    return;
                }

                // ============ STEP 4: CHECK IF WORKORDER_DETAILS RECORD EXISTS (SAME TRANSACTION) ============
                bool recordExists = false;
                string checkQuery = "SELECT COUNT(*) FROM WORKORDER_DETAILS WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
                    int count = (int)cmd.ExecuteScalar();
                    recordExists = count > 0;
                }

                string nextPRONumber = GenerateNextPRONumber(conn, transaction); // Pass transaction

                // GET FG_QC VALUE (SAME TRANSACTION)
                string fgQcValue7 = string.Empty;
                string fgQcQuery7 = "SELECT TOP 1 FG_QC FROM [tbl_WorkOrder] WHERE [WO_NO] = @WO_NO AND Item_No = @FG";
                using (SqlCommand cmd = new SqlCommand(fgQcQuery7, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@WO_NO", wono);
                    cmd.Parameters.AddWithValue("@FG", partno);
                    object result = cmd.ExecuteScalar();
                    fgQcValue7 = (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
                }

                string status7 = fgQcValue7 != "1" ? "Closed" : "Pending";

                // ============ STEP 5: UPDATE OR INSERT WORKORDER_DETAILS (SAME TRANSACTION) ============
                if (recordExists)
                {
                    // Update existing record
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
                                      WORK_ORDER_QTY = @WORKORDERQTY,
                                      DEPARTMENT = @DEPARTMENT
                                  WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PRODUCED_QTY", newProducedQty.ToString("F0"));
                        cmd.Parameters.AddWithValue("@SCRAP_QTY", newScrapQty.ToString("F0"));
                        cmd.Parameters.AddWithValue("@P_FROMDATE", Pfromdate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_TODATE", Ptodate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SCRAP_REASON", Sreason ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MISSED_QTY", newMissedQty.ToString("F0"));
                        cmd.Parameters.AddWithValue("@MISSED_REASON", Mreason ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@STORE_NAME", storeName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@RACK_NO", rackNo ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@STATUS", status7 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text ?? (object)DBNull.Value);
                        cmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                        cmd.Parameters.AddWithValue("@OPERATOR", operatorName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@STATUS2", status2 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@REMARKS", remarks ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MACHINENAME", machinename ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@WORKORDERQTY", woQty.ToString("F0"));
                        cmd.Parameters.AddWithValue("@DEPARTMENT", department);
                        cmd.ExecuteNonQuery();
                    }
                    InsertProductionLog(conn, transaction, wono, partno, partname, woQty, newProducedQty, "UPDATE", "Open");
                }
                else
                {
                    // Insert new record
                    string insertQuery = @"INSERT INTO WORKORDER_DETAILS
                                  (WO_NO, PART_NO, PART_NAME, PROCESS, DEPARTMENT, PRODUCED_QTY, P_FROMDATE, P_TODATE,
                                   SCRAP_QTY, SCRAP_REASON, MISSED_QTY, MISSED_REASON, RETURN_QTY, RETURN_REASON,
                                   L_FROMDATE, L_TODATE, LOSS_QTY, LOSS_REASON, STORE_NAME, RACK_NO, PRO_NO, STATUS,
                                   USERSTAMP, TIMESTAMP, OPERATOR, STATUS2, REMARKS, MACHINE_NAME, WORK_ORDER_QTY)
                                  VALUES
                                  (@WO_NO, @PART_NO, @PART_NAME, @PROCESS, @DEPARTMENT, @PRODUCED_QTY, @P_FROMDATE, @P_TODATE,
                                   @SCRAP_QTY, @SCRAP_REASON, @MISSED_QTY, @MISSED_REASON, @RETURN_QTY, @RETURN_REASON,
                                   @L_FROMDATE, @L_TODATE, @LOSS_QTY, @LOSS_REASON, @STORE_NAME, @RACK_NO, @PRO_NO, @STATUS,
                                   @Userstamp, @Timestamp, @OPERATOR, @STATUS2, @REMARKS, @MACHINENAME, @WORKORDERQTY)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PART_NO", partno ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PART_NAME", partname ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PROCESS", process ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DEPARTMENT", department);
                        cmd.Parameters.AddWithValue("@PRODUCED_QTY", newProducedQty.ToString("F0"));
                        cmd.Parameters.AddWithValue("@P_FROMDATE", Pfromdate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_TODATE", Ptodate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SCRAP_QTY", newScrapQty.ToString("F0"));
                        cmd.Parameters.AddWithValue("@SCRAP_REASON", Sreason ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MISSED_QTY", newMissedQty.ToString("F0"));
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
                        cmd.Parameters.AddWithValue("@STATUS", status7 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text ?? (object)DBNull.Value);
                        cmd.Parameters.Add("@Timestamp", SqlDbType.DateTime).Value = DateTime.Now;
                        cmd.Parameters.AddWithValue("@OPERATOR", operatorName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@STATUS2", status2 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@REMARKS", remarks ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MACHINENAME", machinename ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@WORKORDERQTY", woQty.ToString("F0"));
                        cmd.ExecuteNonQuery();
                    }
                    InsertProductionLog(conn, transaction, wono, partno, partname, woQty, newProducedQty, "INSERT", "Open");
                }

                // ============ STEP 6: STOCK UPDATE (SAME TRANSACTION) ============
                string fgQcValue = fgQcValue7; // Reuse the value we already fetched

                if (fgQcValue != "1")
                {
                    decimal stockqty = 0;
                    decimal qtykg = 0;
                    string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                    using (SqlCommand cmd = new SqlCommand(stockpart, conn, transaction))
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

                                // Update stock
                                string updateStock = @"UPDATE STOCK
                                              SET QTY = @Qty, QTY_KG = @QtyKg,
                                                  F_USER_STAMP = @Userstamp,
                                                  F_TIME_STAMP = @Timestamp
                                              WHERE PART_ID = @PartNo";
                                using (SqlCommand stockCmd = new SqlCommand(updateStock, conn, transaction))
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
                                // Insert new stock record
                                string insertStock = @"INSERT INTO STOCK
                                              (PART_ID, QTY, QTY_KG, F_STATUS, F_USER_STAMP, F_TIME_STAMP)
                                              VALUES (@PartNo, @Qty, @QtyKg, @Status, @Userstamp, @Timestamp)";
                                using (SqlCommand stockCmd = new SqlCommand(insertStock, conn, transaction))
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

                    // ============ STEP 7: STOCK LEDGER UPDATE (SAME TRANSACTION) ============
                    if (!string.IsNullOrEmpty(partno))
                    {
                        DateTime currentDate = DateTime.Today;

                        // Check if ledger record exists
                        string checkLedgerQuery = @"
                SELECT COUNT(*)
                FROM STOCK_LEDGER
                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                        bool ledgerRecordExists = false;
                        using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, conn, transaction))
                        {
                            checkLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
                            checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                            ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                        }

                        // Get opening stock from previous day
                        decimal openingStockQty = 0;
                        decimal openingStockValue = 0;
                        string previousDayQuery = @"
                SELECT TOP 1 ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
                FROM STOCK_LEDGER
                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
                GROUP BY CAST([TIMESTAMP] AS DATE)
                ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
                        using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, conn, transaction))
                        {
                            previousDayCmd.Parameters.AddWithValue("@PartNo", partno);
                            previousDayCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                            using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    openingStockQty = reader.GetDecimal(0);
                                    openingStockValue = reader.GetDecimal(1);
                                }
                            }
                        }

                        decimal receiptValue = 0;   // placeholder

                        if (ledgerRecordExists)
                        {
                            // Update existing record
                            string updateLedgerQuery = @"
                    UPDATE STOCK_LEDGER
SET RECEIPT_QTY   = ISNULL(RECEIPT_QTY, 0) + @ReceivedQty,
    RECEIPT_VALUE = ISNULL(RECEIPT_VALUE, 0) + @ReceiptValue,
                        [TIMESTAMP] = @Now,
                        USER_STAMP = @User
                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                            using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, conn, transaction))
                            {
                                updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", newProducedQty);
                                updateLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
                                updateLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
                                updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                updateLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                updateLedgerCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Insert new record
                            string insertLedgerQuery = @"
                    INSERT INTO STOCK_LEDGER
                    (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY, RECEIPT_VALUE,
                     [TIMESTAMP], USER_STAMP)
                    VALUES
                    (@PartNo, @OpeningStockQty, @OpeningStockValue, @ReceivedQty, @ReceiptValue,
                     @Now, @User)";
                            using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, conn, transaction))
                            {
                                insertLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
                                insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", newProducedQty);
                                insertLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
                                insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                insertLedgerCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                // ============ STEP 8: UPDATE WORK ORDER STATUS (SAME TRANSACTION) ============
                decimal totalProduced = existingProducedQty + newProducedQty;
                decimal totalScrap = newScrapQty;
                decimal totalProducedPlusScrap = totalProduced + totalScrap;
                string newWOStatus = Math.Abs(totalProducedPlusScrap - woQty) < 0.001M ? "PRO Completed" : "Closed";

                string updqry2 = "UPDATE tbl_WorkOrder SET STATUS = @STATUS WHERE WO_NO = @WO_NO";
                using (SqlCommand _cmd2 = new SqlCommand(updqry2, conn, transaction))
                {
                    _cmd2.Parameters.AddWithValue("@STATUS", newWOStatus);
                    _cmd2.Parameters.AddWithValue("@WO_NO", wono ?? (object)DBNull.Value);
                    _cmd2.ExecuteNonQuery();
                }

                // ============ STEP 9: UPDATE PRODUCTION LOG (SAME TRANSACTION) ============
                if (fgQcValue != "1")
                {
                    string updateWO = @"
            UPDATE WORKORDER_PRODUCTION_LOG
            SET STATUS = @Status
            WHERE WO_NO = @WONo AND PART_NO = @PartNo";

                    using (SqlCommand cmd = new SqlCommand(updateWO, conn, transaction))
                    {
                        cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = "Closed";
                        cmd.Parameters.Add("@WONo", SqlDbType.VarChar).Value = string.IsNullOrEmpty(wono) ? (object)DBNull.Value : wono;
                        cmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = string.IsNullOrEmpty(partno) ? (object)DBNull.Value : partno;
                        cmd.ExecuteNonQuery();
                    }
                }

                // ===== COMMIT ALL CHANGES =====
                transaction.Commit();
                DetailGrid();
                Clear1();
                lbalert.Visible = true;
                lbalert.Text = Alerts.Saved;
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch { }
                }

                Utilities.LogErrors(ex);
                lbalert.Visible = true;
                lbalert.Text = "An error occurred: " + ex.Message;
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
                if (conn != null)
                    conn.Dispose();
            }
        }

        // ===== UPDATED InsertProductionLog METHOD =====
        private void InsertProductionLog(SqlConnection conn, SqlTransaction transaction, string woNo, string partNo,
                                          string partName, decimal woQty, decimal producedQty, string logType, string status)
        {
            string logQuery = @"INSERT INTO WORKORDER_PRODUCTION_LOG
                        (WO_NO, PART_NO, PART_NAME, WO_QTY, PRODUCED_QTY, LOG_TYPE, USERSTAMP, TIMESTAMP, STATUS)
                        VALUES
                        (@WO_NO, @PART_NO, @PART_NAME, @WO_QTY, @PRODUCED_QTY, @LOG_TYPE, @USERSTAMP, @TIMESTAMP, @STATUS)";

            using (SqlCommand logCmd = new SqlCommand(logQuery, conn, transaction))
            {
                logCmd.Parameters.AddWithValue("@WO_NO", woNo ?? (object)DBNull.Value);
                logCmd.Parameters.AddWithValue("@PART_NO", partNo ?? (object)DBNull.Value);
                logCmd.Parameters.AddWithValue("@PART_NAME", partName ?? (object)DBNull.Value);
                logCmd.Parameters.AddWithValue("@WO_QTY", woQty);
                logCmd.Parameters.AddWithValue("@PRODUCED_QTY", producedQty);
                logCmd.Parameters.AddWithValue("@LOG_TYPE", logType);
                logCmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text ?? (object)DBNull.Value);
                logCmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                logCmd.Parameters.AddWithValue("@STATUS", status ?? (object)DBNull.Value);
                logCmd.ExecuteNonQuery();
            }
        }

        // ===== UPDATED GenerateNextPRONumber WITH TRANSACTION =====
        private string GenerateNextPRONumber(SqlConnection con, SqlTransaction transaction)
        {
            string lastPRONumber = null;
            // Fetch the last PRO_NO number from the database
            string query = "SELECT TOP 1 PRO_NO FROM WORKORDER_DETAILS ORDER BY PRO_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con, transaction))  // 🔥 Add transaction parameter
            {
                object result = cmd.ExecuteScalar();
                lastPRONumber = result != null ? result.ToString() : null;
            }
            // Generate the next PRO_NO number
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
            //sfup
            ddlDepartment.SelectedIndex = 0;
            //d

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
            //sfup comment
            //else if (string.IsNullOrWhiteSpace(txttodate.Text))
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Enter To Date ";
            //    txttodate.Focus();
            //    return;
            //}
            

            //else if (string.IsNullOrWhiteSpace(txttodate.Text))
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Enter To Date ";
            //    txttodate.Focus();
            //    return;
            //}
            //sfupdone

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