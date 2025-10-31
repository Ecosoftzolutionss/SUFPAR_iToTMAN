using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class Production_Return_Approval : System.Web.UI.Page
    {
        private string[] privileges;


        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            if (!IsPostBack)
            {
                BindGrid();
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);


                }
            }

        }



        private string[] GetPrivileges7(string userId)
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


        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges7(userId);
                if (privileges.Length < 108)
                {
                    return;
                }
                string permission1 = privileges[94]; // Assuming permission is at index 0
                TableCell actionCell = e.Row.Cells[5];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "View");
                if (editButton != null && editButton.Text != "0")
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }



        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT WORK_ORDER_NO, PART_NO, PART_NAME, QUANTITY_TO_PRODUCE FROM PRODUCTION_RETURN WHERE STATUS = 'Return Pending Approval'", con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            GridDetail.DataSource = dt;
                            GridDetail.DataBind();
                            GridDetail.Visible = true;
                        }
                        else
                        {
                            dt.Rows.Add(dt.NewRow());
                            GridDetail.DataSource = dt;
                            GridDetail.DataBind();
                            int columncount = GridDetail.Rows[0].Cells.Count;
                            GridDetail.Rows[0].Cells.Clear();
                            GridDetail.Rows[0].Cells.Add(new TableCell());
                            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                        }
                        GridDetail.UseAccessibleHeader = true;
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
        }

        protected void View_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName != "View") return;
            try
            {
                string[] args = e.CommandArgument.ToString().Split('|');
                if (args.Length < 2)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Invalid command arguments.');", true);
                    return;
                }
                string woNo = args[0];
                string partNo = args[1];

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    // Query to fetch common fields (Work Order No, Part No, Part Name, MatReq No)
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT DISTINCT WORK_ORDER_NO, PART_NO, PART_NAME, MTR_NO,RETURNED_QTY
                          FROM PRODUCTION_RETURN
                          WHERE WORK_ORDER_NO = @WO_NO
                          AND PART_NO = @PART_NO", con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtwoid.Text = dr["WORK_ORDER_NO"]?.ToString() ?? string.Empty;
                                txtpartno.Text = dr["PART_NO"]?.ToString() ?? string.Empty;
                                txtpartname.Text = dr["PART_NAME"]?.ToString() ?? string.Empty;
                                txtreturn.Text = dr["RETURNED_QTY"]?.ToString() ?? string.Empty ;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No return details found.');", true);
                                return;
                            }
                        }
                        con.Close();
                    }
                    // Query to fetch all records for GridView (Subpart No, Quantities, GR No, MTR No)
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal", "showModal();", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        private string GenerateNextMRNo(SqlConnection con)
        {
            string lastMRNo = null;
            if (con.State != System.Data.ConnectionState.Open)
            {
                con.Open();
            }
            string query = "SELECT TOP 1 MATREQ_NO FROM [MATERIAL_REQUEST] ORDER BY MATREQ_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastMRNo = result != null ? result.ToString() : null;
            }
            if (!string.IsNullOrEmpty(lastMRNo) && lastMRNo.StartsWith("MR"))
            {
                int lastNumber = int.Parse(lastMRNo.Substring(2));
                return "MR" + (lastNumber + 1).ToString("D10");
            }
            return "MR0000000001"; // Default for the first entry
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                string woNo = txtwoid.Text.Trim();
                string partNo = txtpartno.Text.Trim();
                string remarks = txtremarks.Text.Trim();
                string userStamp = lbusername.Text.Trim().ToUpper();
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                if (string.IsNullOrEmpty(woNo) || string.IsNullOrEmpty(partNo))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Work Order No and Part No are required.');", true);
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Step 1: Fetch RETURNED_QTY and PART_NAME from PRODUCTION_RETURN
                    decimal returnedQty = 0;
                    string partName = "";
                    string selectQuery = @"
                SELECT RETURNED_QTY, PART_NAME
                FROM PRODUCTION_RETURN
                WHERE WORK_ORDER_NO = @WO_NO AND PART_NO = @PART_NO";
                    using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                returnedQty = dr["RETURNED_QTY"] != DBNull.Value ? Convert.ToDecimal(dr["RETURNED_QTY"]) : 0;
                                partName = dr["PART_NAME"] != DBNull.Value ? dr["PART_NAME"].ToString() : "";
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No production return details found.');", true);
                                return;
                            }
                        }
                    }

                    // Step 2: Update PRODUCTION_RETURN
                    string updateProductionQuery = @"
                UPDATE PRODUCTION_RETURN
                SET STATUS = 'Approved', TIME_STAMP = @TIME_STAMP, USERSTAMP = @USERSTAMP, REMARKS = @REMARKS
                WHERE WORK_ORDER_NO = @WO_NO AND PART_NO = @PART_NO";
                    using (SqlCommand cmd = new SqlCommand(updateProductionQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                        cmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                        cmd.Parameters.AddWithValue("@REMARKS", remarks);
                        cmd.ExecuteNonQuery();
                    }

                    // Step 3: Get BOM_NO for WorkOrder
                    string bomNo = string.Empty;
                    using (SqlCommand cmd = new SqlCommand(@"
                SELECT BOM_NO
                FROM tbl_WorkOrder
                WHERE WO_NO = @WO_NO AND Item_No = @PART_NO", con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        object result = cmd.ExecuteScalar();
                        if (result != null) bomNo = result.ToString();
                    }

                    // Step 4: Get SubParts if BOM exists
                    if (!string.IsNullOrEmpty(bomNo))
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        B.INPART_NO AS SubPartNo,
                        B.INPART_NAME AS SubPartName,
                        B.USAGE
                    FROM BOM B
                    LEFT JOIN MATERIAL_ISSUE MI
                        ON MI.PART_NO = B.INPART_NO
                        AND MI.STATUS = 'Return Waiting For Approval'
                    WHERE B.BOM_NO = @BOM_NO
                    GROUP BY B.INPART_NO, B.INPART_NAME, B.USAGE", con))
                        {
                            cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                            DataTable dt = new DataTable();
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                da.Fill(dt);
                            }

                            if (dt.Rows.Count > 0)
                            {
                                foreach (DataRow row in dt.Rows)
                                {
                                    string subPartNo = row["SubPartNo"].ToString();
                                    decimal usage = row["USAGE"] != DBNull.Value ? Convert.ToDecimal(row["USAGE"]) : 1;
                                    string subPartName = row["SubPartName"].ToString();

                                    // Calculate subpart return quantity
                                    decimal subPartReturnQty = returnedQty * usage;

                                    // Step 5: Update MATERIAL_ISSUE
                                    string updateMaterialQuery = @"
                                UPDATE MATERIAL_ISSUE
                                SET STATUS = 'Return Approved', TIME_STAMP = @TIME_STAMP, USER_STAMP = @USERSTAMP
                                WHERE PART_NO = @PART_NO AND WO_NO = @WO_NO AND STATUS = 'Return Waiting For Approval'";
                                    using (SqlCommand cmd2 = new SqlCommand(updateMaterialQuery, con))
                                    {
                                        cmd2.Parameters.AddWithValue("@PART_NO", subPartNo);
                                        cmd2.Parameters.AddWithValue("@WO_NO", woNo);
                                        cmd2.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                        cmd2.Parameters.AddWithValue("@USERSTAMP", userStamp);
                                        cmd2.ExecuteNonQuery();
                                    }

                                    // Step 6: Get latest GR_NO
                                    string latestGrNo = string.Empty;
                                    using (SqlCommand cmd3 = new SqlCommand(@"
                                SELECT TOP 1 st.GR_NO
                                FROM STORE_TRANSACTION st
                                INNER JOIN GOODS_RECEIPT_DETAILS grd
                                    ON st.GR_NO = grd.GR_NO
                                   AND st.PART_NO = grd.PART_NO
                                WHERE st.PART_NO = @PART_NO
                                ORDER BY grd.GR_DATE DESC", con))
                                    {
                                        cmd3.Parameters.AddWithValue("@PART_NO", subPartNo);
                                        object grResult = cmd3.ExecuteScalar();
                                        if (grResult != null)
                                            latestGrNo = grResult.ToString();
                                    }

                                    // Step 7: Update STOCK
                                    string updateStockQuery = @"
                                UPDATE STOCK
                                SET QTY = QTY + @Qty, F_TIME_STAMP = @Timestamp
                                WHERE PART_ID = @PartNo";
                                    using (SqlCommand cmd4 = new SqlCommand(updateStockQuery, con))
                                    {
                                        cmd4.Parameters.AddWithValue("@Qty", subPartReturnQty);
                                        cmd4.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                        cmd4.Parameters.AddWithValue("@PartNo", subPartNo);
                                        int rowsAffected = cmd4.ExecuteNonQuery();
                                        if (rowsAffected == 0)
                                        {
                                            string insertStockQuery = @"
                                        INSERT INTO STOCK (PART_ID, QTY, F_TIME_STAMP, F_USER_STAMP)
                                        VALUES (@PartNo, @Qty, @Timestamp, @UserStamp)";
                                            using (SqlCommand cmd5 = new SqlCommand(insertStockQuery, con))
                                            {
                                                cmd5.Parameters.AddWithValue("@PartNo", subPartNo);
                                                cmd5.Parameters.AddWithValue("@Qty", subPartReturnQty);
                                                cmd5.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                                cmd5.Parameters.AddWithValue("@UserStamp", userStamp);
                                                cmd5.ExecuteNonQuery();
                                            }
                                        }
                                    }

                                    // Step 8: Update/Insert STORE_TRANSACTION
                                    if (!string.IsNullOrEmpty(latestGrNo))
                                    {
                                        string updateStoreTransactionQuery = @"
                                    UPDATE STORE_TRANSACTION
                                    SET QTY = QTY + @Qty, TIMESTAMP = @Timestamp, USERSTAMP = @USERSTAMP
                                    WHERE PART_NO = @PartNo AND GR_NO = @GrNo";
                                        using (SqlCommand cmd6 = new SqlCommand(updateStoreTransactionQuery, con))
                                        {
                                            cmd6.Parameters.AddWithValue("@PartNo", subPartNo);
                                            cmd6.Parameters.AddWithValue("@GrNo", latestGrNo);
                                            cmd6.Parameters.AddWithValue("@Qty", subPartReturnQty);
                                            cmd6.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                            cmd6.Parameters.AddWithValue("@USERSTAMP", userStamp);
                                            int rowsAffected = cmd6.ExecuteNonQuery();
                                            if (rowsAffected == 0)
                                            {
                                                string insertStoreTransactionQuery = @"
                                            INSERT INTO STORE_TRANSACTION
                                            (STORE_NAME, PART_NO, PART_NAME, QTY, TIMESTAMP, CREATEDBY, USERSTAMP, GR_NO, STATUS)
                                            VALUES (@StoreName, @PartNo, @PartName, @Qty, @Timestamp, @CreatedBy, @UserStamp, @GrNo, @Status)";
                                                using (SqlCommand cmd7 = new SqlCommand(insertStoreTransactionQuery, con))
                                                {
                                                    cmd7.Parameters.AddWithValue("@StoreName", "");
                                                    cmd7.Parameters.AddWithValue("@PartNo", subPartNo);
                                                    cmd7.Parameters.AddWithValue("@PartName", subPartName);
                                                    cmd7.Parameters.AddWithValue("@Qty", subPartReturnQty);
                                                    cmd7.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                                    cmd7.Parameters.AddWithValue("@CreatedBy", userStamp);
                                                    cmd7.Parameters.AddWithValue("@UserStamp", userStamp);
                                                    cmd7.Parameters.AddWithValue("@GrNo", latestGrNo);
                                                    cmd7.Parameters.AddWithValue("@Status", "");
                                                    cmd7.ExecuteNonQuery();
                                                }
                                            }
                                        }
                                    }

                                    // Step 9: STOCK_LEDGER
                                    DateTime currentDate = DateTime.Today;
                                    bool recordExists = false;
                                    using (SqlCommand checkLedgerCmd = new SqlCommand(@"
                                SELECT COUNT(*)
                                FROM STOCK_LEDGER
                                WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate", con))
                                    {
                                        checkLedgerCmd.Parameters.AddWithValue("@PartNo", subPartNo);
                                        checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                        recordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                                    }

                                    if (recordExists)
                                    {
                                        using (SqlCommand updateLedgerCmd = new SqlCommand(@"
                                    UPDATE STOCK_LEDGER
                                    SET RETURN_QTY = ISNULL(RETURN_QTY, 0) + @ReturnQty,
                                        [TIMESTAMP] = @Now,
                                        USER_STAMP = @User
                                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate", con))
                                        {
                                            updateLedgerCmd.Parameters.AddWithValue("@ReturnQty", subPartReturnQty);
                                            updateLedgerCmd.Parameters.AddWithValue("@PartNo", subPartNo);
                                            updateLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                                            updateLedgerCmd.Parameters.AddWithValue("@User", userStamp);
                                            updateLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                            updateLedgerCmd.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        decimal openingStockQty = 0;
                                        decimal openingStockValue = 0;
                                        using (SqlCommand previousDayCmd = new SqlCommand(@"
                                    SELECT ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
                                    FROM STOCK_LEDGER
                                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @PreviousDay", con))
                                        {
                                            previousDayCmd.Parameters.AddWithValue("@PartNo", subPartNo);
                                            previousDayCmd.Parameters.AddWithValue("@PreviousDay", currentDate.AddDays(-1));
                                            using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                                            {
                                                if (reader.Read())
                                                {
                                                    openingStockQty = reader.GetDecimal(0);
                                                    openingStockValue = reader.GetDecimal(1);
                                                }
                                            }
                                        }

                                        using (SqlCommand insertLedgerCmd = new SqlCommand(@"
                                    INSERT INTO STOCK_LEDGER
                                    (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY,
                                     ISSUED_QTY, ISSUED_VALUE, RETURN_QTY,
                                     [TIMESTAMP], USER_STAMP)
                                    VALUES
                                    (@PartNo, @OpeningStockQty, @OpeningStockValue, 0, 0,
                                     0, @ReturnQty,
                                     @Now, @User)", con))
                                        {
                                            insertLedgerCmd.Parameters.AddWithValue("@PartNo", subPartNo);
                                            insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                            insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                            insertLedgerCmd.Parameters.AddWithValue("@ReturnQty", subPartReturnQty);
                                            insertLedgerCmd.Parameters.AddWithValue("@User", userStamp);
                                            insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                            insertLedgerCmd.ExecuteNonQuery();
                                        }
                                    }

                                    // Step X: Handle Output Parts from BOM
                                    using (SqlCommand cmdOut = new SqlCommand(@"
                                SELECT OUTPART_NO, OUTPART_NAME, OUTPUT_USAGE
                                FROM BOM
                                WHERE BOM_NO = @BOM_NO AND INPART_NO = @INPART_NO AND OUTPART_NO IS NOT NULL", con))
                                    {
                                        cmdOut.Parameters.AddWithValue("@BOM_NO", bomNo);
                                        cmdOut.Parameters.AddWithValue("@INPART_NO", subPartNo);
                                        DataTable dtOut = new DataTable();
                                        using (SqlDataAdapter daOut = new SqlDataAdapter(cmdOut))
                                        {
                                            daOut.Fill(dtOut);
                                        }

                                        if (dtOut.Rows.Count > 0)
                                        {
                                            foreach (DataRow row1 in dtOut.Rows)
                                            {

                                                string outPartNo = row1["OUTPART_NO"]?.ToString().Trim();

                                                // 🚫 Skip if OUTPART_NO is null or empty
                                                if (string.IsNullOrEmpty(outPartNo)) continue;

                                                string outPartName = row1["OUTPART_NAME"].ToString();

                                                // ✅ Safe parse for OUTPUT_USAGE
                                                decimal outputUsage = 1;
                                                if (row1["OUTPUT_USAGE"] != DBNull.Value)
                                                {
                                                    decimal.TryParse(row1["OUTPUT_USAGE"].ToString(), out outputUsage);
                                                    if (outputUsage == 0) outputUsage = 1;
                                                }

                                                // ✅ Calculate OUTPUT PART return qty
                                                decimal outPartReturnQty = returnedQty * outputUsage;

                                                // 🔽 Only runs if OUTPART_NO exists 🔽
                                                // Update CHILD_STOCK
                                                string updateChildStockQuery = @"
    UPDATE DC_CHILD_STOCK
    SET QTY = QTY + @Qty, F_TIME_STAMP = @Timestamp
    WHERE PART_ID = @PartNo";

                                                using (SqlCommand cmdUpdChild = new SqlCommand(updateChildStockQuery, con))
                                                {
                                                    cmdUpdChild.Parameters.AddWithValue("@Qty", outPartReturnQty);
                                                    cmdUpdChild.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                                    cmdUpdChild.Parameters.AddWithValue("@PartNo", outPartNo);
                                                    int rowsAffected = cmdUpdChild.ExecuteNonQuery();

                                                    if (rowsAffected == 0)
                                                    {
                                                        string insertChildStockQuery = @"
            INSERT INTO DC_CHILD_STOCK (PART_ID, QTY, F_TIME_STAMP, F_USER_STAMP)
            VALUES (@PartNo, @Qty, @Timestamp, @UserStamp)";
                                                        using (SqlCommand cmdInsChild = new SqlCommand(insertChildStockQuery, con))
                                                        {
                                                            cmdInsChild.Parameters.AddWithValue("@PartNo", outPartNo);
                                                            cmdInsChild.Parameters.AddWithValue("@Qty", outPartReturnQty);
                                                            cmdInsChild.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                                                            cmdInsChild.Parameters.AddWithValue("@UserStamp", userStamp);
                                                            cmdInsChild.ExecuteNonQuery();
                                                        }
                                                    }
                                                }

                                                // ✅ STOCK_LEDGER update/insert only if OUTPART_NO exists
                                                // Step 9: STOCK_LEDGER for Output Part
                                                DateTime currentDate1 = DateTime.Today;
                                                bool outRecordExists = false;

                                                using (SqlCommand checkOutLedger = new SqlCommand(@"
SELECT COUNT(*)
FROM STOCK_LEDGER
WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate", con))
                                                {
                                                    checkOutLedger.Parameters.AddWithValue("@PartNo", outPartNo);
                                                    checkOutLedger.Parameters.AddWithValue("@CurrentDate", currentDate1);
                                                    outRecordExists = (int)checkOutLedger.ExecuteScalar() > 0;
                                                }

                                                if (outRecordExists)
                                                {
                                                    using (SqlCommand updOutLedger = new SqlCommand(@"
    UPDATE STOCK_LEDGER
    SET RETURN_QTY = ISNULL(RETURN_QTY, 0) + @ReturnQty,
        [TIMESTAMP] = @Now,
        USER_STAMP = @User
    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate", con))
                                                    {
                                                        updOutLedger.Parameters.AddWithValue("@ReturnQty", outPartReturnQty);
                                                        updOutLedger.Parameters.AddWithValue("@PartNo", outPartNo);
                                                        updOutLedger.Parameters.AddWithValue("@CurrentDate", currentDate1);
                                                        updOutLedger.Parameters.AddWithValue("@User", userStamp);
                                                        updOutLedger.Parameters.AddWithValue("@Now", DateTime.Now);
                                                        updOutLedger.ExecuteNonQuery();
                                                    }
                                                }
                                                else
                                                {
                                                    decimal openingStockQty = 0;
                                                    decimal openingStockValue = 0;

                                                    // ✅ Get Previous Day Closing
                                                    using (SqlCommand previousDayCmd = new SqlCommand(@"
    SELECT ISNULL(SUM(CLOSING_QTY), 0), ISNULL(SUM(CLOSING_VALUE), 0)
    FROM STOCK_LEDGER
    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @PreviousDay", con))
                                                    {
                                                        previousDayCmd.Parameters.AddWithValue("@PartNo", outPartNo);
                                                        previousDayCmd.Parameters.AddWithValue("@PreviousDay", currentDate1.AddDays(-1));

                                                        using (SqlDataReader reader = previousDayCmd.ExecuteReader())
                                                        {
                                                            if (reader.Read())
                                                            {
                                                                openingStockQty = reader.GetDecimal(0);
                                                                openingStockValue = reader.GetDecimal(1);
                                                            }
                                                        }
                                                    }

                                                    // ✅ Insert with proper opening values
                                                    using (SqlCommand insOutLedger = new SqlCommand(@"
    INSERT INTO STOCK_LEDGER
    (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE, RECEIPT_QTY,
     ISSUED_QTY, ISSUED_VALUE, RETURN_QTY,
     [TIMESTAMP], USER_STAMP)
    VALUES
    (@PartNo, @OpeningStockQty, @OpeningStockValue, 0, 0, 0,
     @ReturnQty, @Now, @User)", con))
                                                    {
                                                        insOutLedger.Parameters.AddWithValue("@PartNo", outPartNo);
                                                        insOutLedger.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                                        insOutLedger.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                                        insOutLedger.Parameters.AddWithValue("@ReturnQty", outPartReturnQty);
                                                        insOutLedger.Parameters.AddWithValue("@User", userStamp);
                                                        insOutLedger.Parameters.AddWithValue("@Now", DateTime.Now);
                                                        insOutLedger.ExecuteNonQuery();
                                                    }
                                                }

                                            }

                                        }
                                    }
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No subparts found for the specified BOM.');", true);
                                return;
                            }
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No BOM found for the specified work order and part.');", true);
                        return;
                    }

                    // Step 9: Update WORKORDER_DETAILS
                    string updateWorkOrderQuery = @"
                UPDATE WORKORDER_DETAILS
                SET STATUS = 'Return Approved', TIMESTAMP = @TIME_STAMP, USERSTAMP = @USERSTAMP
                WHERE PART_NO = @PART_NO AND WO_NO = @WO_NO";
                    using (SqlCommand cmd = new SqlCommand(updateWorkOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                        cmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No records updated in WORKORDER_DETAILS.');", true);
                            return;
                        }
                    }

                    // Step 10: Update tbl_WorkOrder
                    string updateTblWorkOrderQuery = @"
                UPDATE tbl_WorkOrder
                SET STATUS = 'Return Approved',
                    TimeStamp = @TIME_STAMP,
                    UserStamp = @USERSTAMP
                WHERE WO_NO = @WO_NO AND Item_No = @PART_NO ";
                    using (SqlCommand cmd = new SqlCommand(updateTblWorkOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                        cmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No records updated in tbl_WorkOrder.');", true);
                            return;
                        }
                    }

                    // Final Step: Refresh Grid
                    BindGrid();
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Approved successfully. Stock, store transactions, and output part returns updated.'); hideModal();", true);
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
            }
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
          
        }
    }
}