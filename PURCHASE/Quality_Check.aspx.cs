using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;
using System.Web.UI.WebControls;
using System.IO;
using WebGrease.Activities;
using DocumentFormat.OpenXml.Office.Word;
using System.Web;
namespace IERP
{
    public partial class Quality_Check : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Form.Enctype = "multipart/form-data";
            if (!IsPostBack)
            {
                LoadOpenQCData();
                LoadRejectedQCData();
                lbusername.Text = Session["disname"].ToString();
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
            string permission = arr[73];
            if (permission == "2")
            {

                btnSaveQC.Visible = true;
            }
            else
            {

                btnSaveQC.Visible = false;
            }
        }
        // Load only OPEN QC records from GOODS_RECEIPT_DETAILS
        //private void LoadOpenQCData()
        //{
        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(conStr))
        //        {
        //    string query = @"
        //        SELECT
        //            GRD.GR_NO,
        //            GRD.PO_NO,
        //            GR.INV_DC_NO AS INVOICE_NO,
        //            GRD.PART_NO AS PO_PART_NO,
        //            GRD.PART_NAME AS PO_PART_NAME,
        //            GRD.ACTUAL_QTY,
        //            GRD.COMP_NAME
        //        FROM GOODS_RECEIPT_DETAILS GRD
        //        INNER JOIN GOODS_RECEIPT GR 
        //            ON GRD.GR_NO = GR.GR_NO
        //        WHERE GRD.STATUS = 'OPEN' AND GRD.GR_NO NOT LIKE 'SUFDCGRN%'
        //        ORDER BY GRD.GR_NO DESC";
        //            SqlDataAdapter da = new SqlDataAdapter(query, con);
        //            DataTable dt = new DataTable();
        //            da.Fill(dt);
        //            Qtycheck.DataSource = dt;
        //            Qtycheck.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Write("Error loading data: " + ex.Message);
        //    }
        //}

        private void LoadOpenQCData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = @"
                SELECT
                    GRD.GR_NO,
                    GRD.PO_NO,
                    GR.INV_DC_NO AS INVOICE_NO,
                    GRD.PART_NO AS PO_PART_NO,
                    GRD.PART_NAME AS PO_PART_NAME,
                    GRD.ACTUAL_QTY,
                    GRD.COMP_NAME
                FROM GOODS_RECEIPT_DETAILS GRD
                INNER JOIN GOODS_RECEIPT GR 
                    ON GRD.GR_NO = GR.GR_NO
                WHERE GRD.STATUS = 'OPEN' AND GRD.GR_NO NOT LIKE 'SUFDCGRN%'
                ORDER BY GRD.GR_NO DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    Qtycheck.DataSource = dt;
                    Qtycheck.DataBind();

                    // ADD THESE TWO LINES (renders <thead>/<th> so the sticky header works)
                    Qtycheck.UseAccessibleHeader = true;
                    if (Qtycheck.HeaderRow != null)
                        Qtycheck.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                Response.Write("Error loading data: " + ex.Message);
            }
        }
        protected void gvQCHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DownloadImage") // name same unchavachu
                return;
            string qcNo = e.CommandArgument.ToString();
            byte[] pdfBytes = null;
            string fileName = "QC_Document.pdf";
            string sql = @"
        SELECT IMAGE_PATH
        FROM QUALITY_TRANSACTION
        WHERE QC_NO = @QC_NO";
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@QC_NO", qcNo);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    pdfBytes = (byte[])result;
                }
            }
            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                // ✅ PDF content type
                Response.ContentType = "application/pdf";
                // ✅ force download
                Response.AddHeader(
                    "Content-Disposition",
                    $"attachment; filename=\"{fileName}\""
                );
                Response.BinaryWrite(pdfBytes);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write("No PDF file found for this QC record.");
                Response.End();
            }
        }
        private void LoadRejectedQCData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    //    string query = @"
                    //SELECT 
                    //    ID, 
                    //    QC_NO, 
                    //    GR_NO, 
                    //    PO_NO,
                    //    ATTR2 AS COMPANY_NAME,
                    //    ATTR1 AS INV_DC_NO,
                    //    PART_NO, 
                    //    PART_NAME,
                    //    ISNULL(TRY_CONVERT(decimal(18,2), ACTUAL_QTY), 0) AS ACTUAL_QTY,
                    //    ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0) AS REJECTED_QTY,
                    //    REMARKS, 
                    //    [TIMESTAMP], 
                    //    IMAGE_PATH
                    //FROM QUALITY_TRANSACTION
                    //WHERE ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0) > 0
                    //ORDER BY [TIMESTAMP] DESC";

                    string query = @"
                        SELECT 
                            QC_NO, 
                            GR_NO, 
                            PO_NO,
                            ATTR2 AS COMPANY_NAME,
                            ATTR1 AS INV_DC_NO,
                            PART_NO, 
                            PART_NAME,
                            ISNULL(TRY_CONVERT(decimal(18,2), ACTUAL_QTY), 0) AS ACTUAL_QTY,
                            ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0) AS REJECTED_QTY,
                            REMARKS, 
                            [TIMESTAMP]
                        FROM QUALITY_TRANSACTION
                        WHERE TRY_CONVERT(decimal(18,2), REJECTED_QTY) > 0
                        ORDER BY [TIMESTAMP] DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        gvQCHistory.DataSource = dt;
                        gvQCHistory.DataBind();
                    }
                    else
                    {
                        dt.Rows.Add(dt.NewRow());
                        gvQCHistory.DataSource = dt;
                        gvQCHistory.DataBind();

                        int columnCount = gvQCHistory.Rows[0].Cells.Count;
                        gvQCHistory.Rows[0].Cells.Clear();
                        gvQCHistory.Rows[0].Cells.Add(new TableCell());
                        gvQCHistory.Rows[0].Cells[0].ColumnSpan = columnCount;
                        gvQCHistory.Rows[0].Cells[0].Text = "No Records Found";
                        gvQCHistory.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                    }

                    gvQCHistory.UseAccessibleHeader = true;

                    if (gvQCHistory.HeaderRow != null)
                    {
                        gvQCHistory.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error loading Rejected Data: " + ex.Message;
                lbalert.Visible = true;
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MANUAL_GOODS_RECEIPT.aspx");
        }
        // Generate QC number similar to your existing method
        private string GenerateNextQC(SqlConnection con, SqlTransaction tr)
        {
            string nextQC = "QC00001";
            string q = "SELECT ISNULL(MAX(QC_NO),'') FROM QUALITY_TRANSACTION";
            using (SqlCommand cmd = new SqlCommand(q, con, tr))
            {
                object res = cmd.ExecuteScalar();
                if (res != null && res.ToString() != "")
                {
                    int num = Convert.ToInt32(res.ToString().Substring(2)) + 1;
                    nextQC = "QC" + num.ToString("00000");
                }
            }
            return nextQC;
        }
        protected void btnSaveQC_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();
                try
                {
                    bool hasSelectedRows = false;
                    foreach (GridViewRow row in Qtycheck.Rows)
                    {
                        CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                        if (chkSelect == null || !chkSelect.Checked)
                        {
                            continue;
                        }
                        hasSelectedRows = true;
                        // 0. Read values from Grid row
                        string grNo = ((TextBox)row.FindControl("txtgrno")).Text.Trim();
                        string pono = ((TextBox)row.FindControl("txtpono")).Text.Trim();
                        string partno = ((TextBox)row.FindControl("txtpartno")).Text.Trim();
                        string partname = ((TextBox)row.FindControl("txtpartname")).Text.Trim();
                        string actStr = ((TextBox)row.FindControl("txtactqty")).Text.Trim();
                        string rejStr = ((TextBox)row.FindControl("txtrejqty")).Text.Trim();
                        string remarks = ((TextBox)row.FindControl("txtremarks")).Text.Trim();
                        if (string.IsNullOrWhiteSpace(actStr))
                            continue; // or throw error
                        decimal actual = Convert.ToDecimal(actStr);
                        decimal rejected = string.IsNullOrWhiteSpace(rejStr) ? 0 : Convert.ToDecimal(rejStr);
                        if (rejected > actual)
                        {
                            ((Label)row.FindControl("lblErr")).Text = "Rejected cannot exceed actual qty!";
                            tr.Rollback();
                            return;
                        }
                        decimal goodqty = actual - rejected; // e.g. 400 - 100 = 300
                                                             // NEW: Handle Image Upload
                                                             //FileUpload fu = (FileUpload)row.FindControl("fuImage");
                                                             //byte[] imageBytes = null;
                                                             //if (fu != null && fu.HasFile && fu.PostedFile.ContentLength > 0)
                                                             //{
                                                             // using (var stream = fu.PostedFile.InputStream)
                                                             // {
                                                             // using (var reader = new BinaryReader(stream))
                                                             // {
                                                             // imageBytes = reader.ReadBytes((int)stream.Length);
                                                             // }
                                                             // }
                                                             //}
                                                             //FileUpload fu = (FileUpload)row.FindControl("fuImage");
                                                             //byte[] fileBytes = null; // ✅ initialize
                                                             //if (fu != null && fu.HasFile)
                                                             //{
                                                             //    string extension = Path.GetExtension(fu.FileName).ToLower();
                                                             //    string contentType = fu.PostedFile.ContentType;
                                                             //    if (extension != ".pdf" || contentType != "application/pdf")
                                                             //    {
                                                             //        lbalert.Visible = true;
                                                             //        lbalert.Text = "Only PDF files are allowed.";
                                                             //        return;
                                                             //    }
                                                             //    using (BinaryReader br = new BinaryReader(fu.PostedFile.InputStream))
                                                             //    {
                                                             //        fileBytes = br.ReadBytes(fu.PostedFile.ContentLength);
                                                             //    }
                                                             // Handle PDF Upload
                        FileUpload fu = (FileUpload)row.FindControl("fuImage");
                        byte[] fileBytes = null;

                        if (fu != null && fu.HasFile)
                        {
                            string extension = Path.GetExtension(fu.FileName).ToLower();

                            if (extension != ".pdf")
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Only PDF files are allowed.";

                                tr.Rollback();
                                return;
                            }

                            using (BinaryReader br = new BinaryReader(fu.PostedFile.InputStream))
                            {
                                fileBytes = br.ReadBytes(fu.PostedFile.ContentLength);
                            }

                            if (fileBytes.Length < 5 ||
                                System.Text.Encoding.ASCII.GetString(fileBytes, 0, 5) != "%PDF-")
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Invalid PDF file.";

                                tr.Rollback();
                                return;
                            }
                        }
                    
                        // 1. Get GE_NO, Store, Rack, Rate for this GR+PO+PART
                        string geNo = string.Empty;
                        string storeName = string.Empty;
                        string rackName = string.Empty;
                        decimal rate = 0;
                        string getGR = @"
                        SELECT TOP 1 GE_NO, GR_NO, ATTR6, ATTR7, RATE
                        FROM GOODS_RECEIPT_DETAILS
                        WHERE PO_NO = @PO
                          AND PART_NO = @PT
                          AND GR_NO = @GRNO
                          AND STATUS = 'OPEN'";
                        using (SqlCommand cmdGet = new SqlCommand(getGR, con, tr))
                        {
                            cmdGet.Parameters.AddWithValue("@PO", pono);
                            cmdGet.Parameters.AddWithValue("@PT", partno);
                            cmdGet.Parameters.AddWithValue("@GRNO", grNo);
                            using (SqlDataReader rdr = cmdGet.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    geNo = rdr["GE_NO"].ToString();
                                    storeName = rdr["ATTR6"] == DBNull.Value ? string.Empty : rdr["ATTR6"].ToString();
                                    rackName = rdr["ATTR7"] == DBNull.Value ? string.Empty : rdr["ATTR7"].ToString();
                                }
                                else
                                {
                                    // No matching GR open – handle as needed
                                    ((Label)row.FindControl("lblErr")).Text = "GR not found or already closed.";
                                    tr.Rollback();
                                    return;
                                }
                            }
                        }
                        //point
                        string invDcNo = "";
                        string companyName = "";
                        string grInfoQry = @"
                        SELECT TOP 1 INV_DC_NO, COMPANY_NAME
                        FROM GOODS_RECEIPT
                        WHERE GR_NO = @GRNO AND GE_NO = @GENO";
                        using (SqlCommand cmdGR = new SqlCommand(grInfoQry, con, tr))
                        {
                            cmdGR.Parameters.AddWithValue("@GRNO", grNo);
                            cmdGR.Parameters.AddWithValue("@GENO", geNo);
                            using (SqlDataReader rdr = cmdGR.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    invDcNo = rdr["INV_DC_NO"]?.ToString();
                                    companyName = rdr["COMPANY_NAME"]?.ToString();
                                }
                            }
                        }
                        //done
                        // 2. Insert QC transaction (QUALITY_TRANSACTION)
                        string qcno = GenerateNextQC(con, tr);
                        // string qcquery = @"
                        //INSERT INTO QUALITY_TRANSACTION
                        //(QC_NO, GE_NO, GR_NO, PO_NO, PART_NO, PART_NAME, ACTUAL_QTY, REJECTED_QTY, REMARKS, USERSTAMP, TIMESTAMP)
                        //VALUES
                        //(@QC, @GE, @GR, @PO, @PT, @PNAME, @ACT, @REJ, @REM, @USER, GETDATE())";
                        //point
                        if (rejected > 0)
                        {
                            string qcquery = @"
                    INSERT INTO QUALITY_TRANSACTION
                             (QC_NO, GE_NO, GR_NO, PO_NO, PART_NO, PART_NAME,
                             ACTUAL_QTY, REJECTED_QTY, REMARKS,
                             ATTR1, ATTR2, IMAGE_PATH,
                             USERSTAMP, TIMESTAMP)
                                                VALUES
                                                (@QC, @GE, @GR, @PO, @PT, @PNAME,
                             @ACT, @REJ, @REM,
                             @ATTR1, @ATTR2, @IMAGE_PATH,
                             @USER, GETDATE())";
                            using (SqlCommand cmd = new SqlCommand(qcquery, con, tr))
                            {
                                cmd.Parameters.AddWithValue("@QC", qcno);
                                cmd.Parameters.AddWithValue("@GE", geNo);
                                cmd.Parameters.AddWithValue("@GR", grNo);
                                cmd.Parameters.AddWithValue("@PO", pono);
                                cmd.Parameters.AddWithValue("@PT", partno);
                                cmd.Parameters.AddWithValue("@PNAME", partname);
                                cmd.Parameters.AddWithValue("@ACT", actual); // full 400
                                cmd.Parameters.AddWithValue("@REJ", rejected); // rejected 100
                                cmd.Parameters.AddWithValue("@REM", remarks);
                                cmd.Parameters.AddWithValue("@USER", lbusername.Text); // or Session["UserName"]
                                cmd.Parameters.AddWithValue("@ATTR1", invDcNo); // INV_DC_NO
                                cmd.Parameters.AddWithValue("@ATTR2", companyName); // COMPANY_NAME
                                cmd.Parameters.Add("@IMAGE_PATH", SqlDbType.VarBinary, -1).Value = fileBytes ?? (object)DBNull.Value; // NEW: Image bytes or NULL
                                cmd.ExecuteNonQuery();
                            }
                        }
                        // 3. Update GOODS_RECEIPT_DETAILS – store good qty & close
                        string updGRD = @"
                    UPDATE GOODS_RECEIPT_DETAILS
                    SET
                        STATUS = 'CLOSED',
                        IMAGE_PATH = @IMAGE_PATH
                    WHERE GE_NO = @GE
                      AND GR_NO = @GR
                      AND PO_NO = @PO
                      AND PART_NO = @PT";
                        using (SqlCommand cmd = new SqlCommand(updGRD, con, tr))
                        {
                            cmd.Parameters.AddWithValue("@GE", geNo);
                            cmd.Parameters.AddWithValue("@GR", grNo);
                            cmd.Parameters.AddWithValue("@PO", pono);
                            cmd.Parameters.AddWithValue("@PT", partno);
                            cmd.Parameters.Add("@IMAGE_PATH", SqlDbType.VarBinary, -1).Value = fileBytes ?? (object)DBNull.Value; // NEW: Image bytes or NULL
                            cmd.ExecuteNonQuery();
                        }
                        // 4. STORE_TRANSACTION (use goodqty and current GR)
                        string storeQry = @"
                    INSERT INTO STORE_TRANSACTION
                    (GR_NO, STORE_NAME, RACK_NO, PART_NO, PART_NAME, QTY, TIMESTAMP, USERSTAMP, STATUS, QTYKGS)
                    VALUES
                    (@GRNumber, @Store, @RackNo, @PartNumber, @PartName, @Qty, @Timestamp, @Userstamp, @Status, @QtyINKG)";
                        using (SqlCommand cmd1 = new SqlCommand(storeQry, con, tr))
                        {
                            cmd1.Parameters.AddWithValue("@GRNumber", grNo);
                            cmd1.Parameters.AddWithValue("@Store", storeName);
                            cmd1.Parameters.AddWithValue("@RackNo", rackName);
                            cmd1.Parameters.AddWithValue("@PartNumber", partno);
                            cmd1.Parameters.AddWithValue("@PartName", partname);
                            cmd1.Parameters.AddWithValue("@Qty", goodqty);
                            cmd1.Parameters.AddWithValue("@QtyINKG", goodqty);
                            cmd1.Parameters.AddWithValue("@Status", "OPEN");
                            cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                            cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                            cmd1.ExecuteNonQuery();
                        }
                        // 5. STOCK (Insert/Update) using goodqty
                        string stockpart = "SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PartNo";
                        decimal existingQty = 0;
                        decimal existingQtyKg = 0;
                        bool stockExists = false;
                        using (SqlCommand cmd = new SqlCommand(stockpart, con, tr))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", partno);
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    stockExists = true;
                                    existingQty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
                                    existingQtyKg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;
                                }
                            }
                        }
                        if (stockExists)
                        {
                            decimal totqty = existingQty + goodqty;
                            decimal totqtykg = existingQtyKg + goodqty; // adjust if needed
                            string updqry = "UPDATE STOCK SET QTY = @Qty, QTY_KG = @QtyKg,F_TIME_STAMP = @Timestamp WHERE PART_ID = @PartNo";

                            Utilities.LogQualityCheckQuery(updqry);

                            using (SqlCommand _cmd = new SqlCommand(updqry, con, tr))
                            {
                                _cmd.Parameters.AddWithValue("@PartNo", partno);
                                _cmd.Parameters.AddWithValue("@Qty", totqty);
                                _cmd.Parameters.AddWithValue("@QtyKg", totqtykg);
                                _cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                                _cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string insertqry = @"
                                INSERT INTO STOCK (PART_ID, QTY, F_STATUS, F_USER_STAMP, F_TIME_STAMP, QTY_KG)
                                VALUES (@PartNo, @Qty, @Status, @Userstamp, @Timestamp, @QtyKg)";

                            Utilities.LogQualityCheckQuery(insertqry);

                            using (SqlCommand _cmd = new SqlCommand(insertqry, con, tr))
                            {
                                _cmd.Parameters.AddWithValue("@PartNo", partno);
                                _cmd.Parameters.AddWithValue("@Qty", goodqty);
                                _cmd.Parameters.AddWithValue("@QtyKg", goodqty);
                                _cmd.Parameters.AddWithValue("@Status", "NEW");
                                _cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                _cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                                _cmd.ExecuteNonQuery();
                            }
                        }
                        // 6. STOCK_LEDGER (Insert/Update)
                        DateTime currentDate = DateTime.Today;
                        // Check if ledger record exists for this part and date
                        string checkLedgerQuery = @"
                    SELECT COUNT(*)
                    FROM STOCK_LEDGER
                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                        bool ledgerRecordExists = false;
                        using (SqlCommand checkLedgerCmd = new SqlCommand(checkLedgerQuery, con, tr))
                        {
                            checkLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
                            checkLedgerCmd.Parameters.AddWithValue("@CurrentDate", currentDate);
                            ledgerRecordExists = (int)checkLedgerCmd.ExecuteScalar() > 0;
                        }
                        // Get opening stock from previous day or last available day
                        decimal openingStockQty = 0;
                        decimal openingStockValue = 0;
                        string previousDayQuery = @"
                    SELECT TOP 1 ISNULL(SUM(CLOSING_QTY), 0) AS QTY,
                                 ISNULL(SUM(CLOSING_VALUE), 0) AS VAL
                    FROM STOCK_LEDGER
                    WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) < @CurrentDate
                    GROUP BY CAST([TIMESTAMP] AS DATE)
                    ORDER BY CAST([TIMESTAMP] AS DATE) DESC";
                        using (SqlCommand previousDayCmd = new SqlCommand(previousDayQuery, con, tr))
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
                        // Receipt value = goodqty * rate
                        decimal receiptValue = Math.Round(goodqty * rate, 2);
                        if (ledgerRecordExists)
                        {
                            string updateLedgerQuery = @"
  UPDATE STOCK_LEDGER
SET RECEIPT_QTY   = ISNULL(RECEIPT_QTY, 0)   + @ReceivedQty,
    RECEIPT_VALUE = ISNULL(RECEIPT_VALUE, 0) + @ReceiptValue,
                            [TIMESTAMP] = @Now,
                            USER_STAMP = @User
                        WHERE PART_NO = @PartNo AND CAST([TIMESTAMP] AS DATE) = @CurrentDate";
                            using (SqlCommand updateLedgerCmd = new SqlCommand(updateLedgerQuery, con, tr))
                            {
                                updateLedgerCmd.Parameters.AddWithValue("@ReceivedQty", goodqty);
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
                            string insertLedgerQuery = @"
                        INSERT INTO STOCK_LEDGER
                        (PART_NO, OPENING_STOCK_QTY, OPENING_STOCK_VALUE,
                         RECEIPT_QTY, RECEIPT_VALUE, [TIMESTAMP], USER_STAMP)
                        VALUES
                        (@PartNo, @OpeningStockQty, @OpeningStockValue,
                         @ReceivedQty, @ReceiptValue, @Now, @User)";
                            using (SqlCommand insertLedgerCmd = new SqlCommand(insertLedgerQuery, con, tr))
                            {
                                insertLedgerCmd.Parameters.AddWithValue("@PartNo", partno);
                                insertLedgerCmd.Parameters.AddWithValue("@OpeningStockQty", openingStockQty);
                                insertLedgerCmd.Parameters.AddWithValue("@OpeningStockValue", openingStockValue);
                                insertLedgerCmd.Parameters.AddWithValue("@ReceivedQty", goodqty);
                                insertLedgerCmd.Parameters.AddWithValue("@ReceiptValue", receiptValue);
                                insertLedgerCmd.Parameters.AddWithValue("@User", lbusername.Text);
                                insertLedgerCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                                insertLedgerCmd.ExecuteNonQuery();
                            }
                        }
                    }
                    if (!hasSelectedRows)
                    {
                        lbalert.Text = "No rows selected to save.";
                        lbalert.Visible = true;
                        tr.Rollback();
                        return;
                    }
                    //tr.Commit();
                    //Response.Write("<script>alert('QC Saved Successfully');</script>");
                    //LoadOpenQCData(); // reload remaining OPEN items
                    tr.Commit();
                    LoadOpenQCData(); // reload grid with updated OPEN rows doned
                    LoadRejectedQCData(); // reload grid with new rejected history
                    Response.Write("<script>alert('QC Saved Successfully');</script>");
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    Response.Write("Error: " + ex.Message);
                }
            }
        }
    }
}
