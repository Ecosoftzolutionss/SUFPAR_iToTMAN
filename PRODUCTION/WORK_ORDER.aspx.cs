using DocumentFormat.OpenXml.Bibliography;
using Microsoft.Reporting.WebForms;
using OnBarcode.Barcode;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace IERP
{

    public partial class WORK_ORDER : System.Web.UI.Page
    {
        private string[] privileges;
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
                Loadpartid();
                BindDepartment();
                BindDepartment1();
                //LoadPartName();


                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }
            }
            BindGrid();
            DetailGrid();
            
            lbalert.Visible = false;
        }
        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(" SELECT DISTINCT   MR.WO_NO,MR.MATREQ_NO,  MR.WO_NO,   WO.Item_No AS FG_PART_NO,  WO.item_name AS FG_PART_NAME FROM MATERIAL_REQUEST MR INNER JOIN tbl_WorkOrder WO   ON MR.WO_NO = WO.WO_NO WHERE MR.STATUS = 'Open' AND MR.WO_NO IS NOT NULL", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView2.DataSource = ds;
                GridView2.DataBind();
                GridView2.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridView2.DataSource = ds;
                GridView2.DataBind();
                int columncount = GridView2.Rows[0].Cells.Count;
                GridView2.Rows[0].Cells.Clear();
                GridView2.Rows[0].Cells.Add(new TableCell());
                GridView2.Rows[0].Cells[0].ColumnSpan = columncount;
                GridView2.Rows[0].Cells[0].Text = "No Records Found";
            }
            GridView2.UseAccessibleHeader = true;
            GridView2.HeaderRow.TableSection = TableRowSection.TableHeader;
            return;
        }
        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split(',');
            string matReqNo = args[0];
            string partNo = args[1];
            string woNo = args[2]; // New WO_NO parameter
            Template(matReqNo, partNo, woNo); // Pass all three to Template
        }

        public void Template(string matReqNo, string partNo, string woNo)
        {
            try
            {
                DataTable dt = new DataTable("DataSet1");
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("PR_TYPE", typeof(string));
                dt.Columns.Add("PR_NO", typeof(string));
                dt.Columns.Add("PR_PART_NO", typeof(string));
                dt.Columns.Add("PR_PART_NAME", typeof(string));
                dt.Columns.Add("PR_UOM", typeof(string));
                dt.Columns.Add("PR_HSNCODE", typeof(string));
                dt.Columns.Add("PR_QTY", typeof(decimal));  // Instead of string
                dt.Columns.Add("PR_BALQTY", typeof(string));
                dt.Columns.Add("PR_RATE", typeof(string));
                dt.Columns.Add("PR_ASSAMT", typeof(string));
                dt.Columns.Add("PR_TOTAL_AMT", typeof(string));
                dt.Columns.Add("PR_STATUS", typeof(string));
                dt.Columns.Add("PR_DOC_STATUS", typeof(string));
                dt.Columns.Add("PR_DEPARTMENT", typeof(string));
                dt.Columns.Add("PR_DIVISION", typeof(string));
                dt.Columns.Add("PR_DOCUPLOAD", typeof(byte[]));
                dt.Columns.Add("PR_REMARKS", typeof(string));
                dt.Columns.Add("PR_CREATEDBY", typeof(string));
                dt.Columns.Add("PR_TIMESTAMP", typeof(string));
                dt.Columns.Add("PR_USERSTAMP", typeof(string));

                string qry = @"
SELECT
    ROW_NUMBER() OVER (ORDER BY X.INPART_NO) AS RowNum,
    X.*
FROM (
    SELECT DISTINCT
        B.INPART_NO,
        B.INPART_NAME,
        MR.MATREQ_NO,
        MR.MATREQ_DATE,
        MR.USER_STAMP,
        T.WO_NO,
        B.FGINPART_NO AS FG_PART_NO,

        CAST(T.QuantitytoProduce AS DECIMAL(18,2)) AS QuantitytoProduce,
        B.USAGE AS Usage,

        CAST(T.QuantitytoProduce AS DECIMAL(18,2)) * B.USAGE AS Required

    FROM MATERIAL_REQUEST MR
    LEFT JOIN tbl_WorkOrder T ON MR.WO_NO = T.WO_NO
    LEFT JOIN BOM B ON T.BOM_NO = B.BOM_NO
    WHERE MR.MATREQ_NO = @MATREQ_NO
      AND B.FGINPART_NO = @PART_NO
      AND T.WO_NO = @WO_NO
) X
ORDER BY X.INPART_NO;
";




                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    cmd.Parameters.AddWithValue("@WO_NO", woNo);
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
  
                    bool hasData = false;
                    int serialNumber = 1;
                    while (rdr.Read())
                    {
                        hasData = true;
                        string qrText = $"{rdr["MATREQ_NO"]} {rdr["FG_PART_NO"]}";
                        byte[] qrBytes;
                        try
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                var qrCode = new OnBarcode.Barcode.QRCode
                                {
                                    Data = qrText,
                                    UOM = UnitOfMeasure.PIXEL,
                                    X = 3,
                                    ImageFormat = System.Drawing.Imaging.ImageFormat.Bmp
                                };
                                qrCode.drawBarcode(ms);
                                qrBytes = ms.ToArray();
                                System.Diagnostics.Debug.WriteLine($"QR Code Size: {qrBytes.Length}");
                                if (qrBytes.Length == 0)
                                {
                                    throw new Exception("QR code generation resulted in empty data.");
                                }
                            }
                        }
                        catch (Exception qrEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"QR Code Error: {qrEx.Message}");
                            throw new Exception("Failed to generate QR code.", qrEx);
                        }

                        DataRow dr = dt.NewRow();
                        dr["PR_TIMESTAMP"] = Convert.ToDateTime(rdr["MATREQ_DATE"]).ToString("dd-MM-yyyy");
                        dr["PR_DEPARTMENT"] = rdr["USER_STAMP"].ToString();
                        dr["ID"] = Convert.ToInt32(rdr["RowNum"]);
                        dr["PR_NO"] = rdr["MATREQ_NO"].ToString();
                        dr["PR_PART_NO"] = rdr["INPART_NO"].ToString();
                        dr["PR_PART_NAME"] = rdr["INPART_NAME"].ToString();
                        dr["PR_DIVISION"] = rdr["FG_PART_NO"].ToString();
                        dr["PR_UOM"] = rdr["WO_NO"].ToString();

                        dr["PR_QTY"] = rdr["QuantitytoProduce"].ToString();
                        dr["PR_ASSAMT"] = rdr["Usage"].ToString();
                        dr["PR_TOTAL_AMT"] = rdr["Required"].ToString();
                        //if (decimal.TryParse(rdr["REQ_OTY"].ToString(), out decimal qty))
                        //{
                        //    dr["PR_QTY"] = qty;
                        //}
                        //else
                        //{
                        //    dr["PR_QTY"] = 0; // fallback
                        //}
                        //dr["PR_UOM"] = rdr["LINE"].ToString();
                        //dr["PR_CREATEDBY"] = Convert.ToDateTime(rdr["ISSUE_DATE"]).ToString("dd-MM-yyyy");
                        dr["PR_DOCUPLOAD"] = qrBytes;

                        dt.Rows.Add(dr);
                    }
                    if (!hasData)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('❌ No data found for the given parameters.');", true);
                        return;
                    }
                }

                LocalReport report = new LocalReport();
                string rdlcPath = Server.MapPath("~/Account/PRODUCTION_REQUEST.rdlc");
                System.Diagnostics.Debug.WriteLine($"RDLC Path: {rdlcPath}");
                if (!File.Exists(rdlcPath))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('❌ RDLC file not found.');", true);
                    return;
                }
                report.ReportPath = rdlcPath;
                report.DataSources.Clear();
                report.DataSources.Add(new ReportDataSource("DataSet1", dt));
                System.Diagnostics.Debug.WriteLine($"DataTable Rows: {dt.Rows.Count}");
                foreach (DataRow row in dt.Rows)
                {
                    System.Diagnostics.Debug.WriteLine($"Row Data: {string.Join(", ", row.ItemArray.Select(x => x?.ToString() ?? "null"))}");
                }

                byte[] pdfBytes = report.Render("PDF");
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                string fileName = $"MaterialRequest_{matReqNo}_{timestamp}.pdf";
                string tempFolder = Server.MapPath("~/TempDownloads");
                System.Diagnostics.Debug.WriteLine($"PDF File Path: {Path.Combine(tempFolder, fileName)}");
                if (!Directory.Exists(tempFolder))
                    Directory.CreateDirectory(tempFolder);
                string filePath = Path.Combine(tempFolder, fileName);
                File.WriteAllBytes(filePath, pdfBytes);

                string fileUrl = ResolveUrl("~/TempDownloads/" + fileName);
                string script = $@"
    $('#pdfModal iframe').attr('src', '{fileUrl}');
    $('#downloadBtn').attr('href', '{fileUrl}');
    $('#pdfModal').modal('show');
";
                ScriptManager.RegisterStartupScript(this, GetType(), "previewPDF", script, true);
            }
            catch (LocalProcessingException lpe)
            {
                string errorDetails = lpe.Message;
                if (lpe.InnerException != null)
                {
                    errorDetails += "\nInner Exception: " + lpe.InnerException.Message;
                }
                System.Diagnostics.Debug.WriteLine($"Report Error: {errorDetails}\nStack Trace: {lpe.StackTrace}");
                Utilities.LogErrors(lpe);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('❌ Report Processing Error: {errorDetails.Replace("'", "\\'")}');", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                Utilities.LogErrors(ex);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('❌ Error: {ex.Message.Replace("'", "\\'")}\\nInner: {ex.InnerException?.Message?.Replace("'", "\\'")}');", true);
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

        private void SetVisibility(string[] arr)
        {
            if (arr.Length < 100)
            {
                //Response.Write("Invalid privilege array length: " + arr.Length);
                return;
            }


            string permission = arr[57];


            if (permission == "2")
            {
                Button1.Visible = true;


            }
            else
            {
                Button1.Visible = false;

            }
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges7(userId);
                if (privileges.Length < 100)
                {
                    return;
                }
                string permission1 = privileges[58]; // Assuming permission is at index 0
                TableCell actionCell = e.Row.Cells[6];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "view");
                if (editButton != null && editButton.Text != "0")
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }

        private void BindDepartment1()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
SELECT DISTINCT WO_Department AS DEPT_NAME
FROM tbl_WorkOrder
WHERE WO_Department IS NOT NULL
  AND WO_Department <> ''
ORDER BY DEPT_NAME;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DropDownList1.DataSource = dt;
                    DropDownList1.DataBind();
                }
            }

            // Default option
            DropDownList1.Items.Insert(0,
                new ListItem("-- Select --", ""));
        }
        protected void ddlWODepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dept = DropDownList1.SelectedValue;

            // 🔐 Persist filter
            Session["WO_DEPT"] = dept;

            BindGrid(dept);
        }

        private void BindGrid()
        {
            string dept = Session["WO_DEPT"]?.ToString();
            BindGrid(dept);
        }
        private void BindGrid(string dept)
        {
            string query = @"
    SELECT 
        WO_NO,
        BOM_NO,
        Item_No,
        item_name,
        QuantitytoProduce,
        WO_Department AS Department,
        STATUS
    FROM tbl_WorkOrder
    WHERE STATUS IN ('Open')";

            // 🔴 Department filter apply cheyyali
            if (!string.IsNullOrEmpty(dept))
            {
                query += " AND WO_Department = @Department";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(dept))
                    {
                        cmd.Parameters.AddWithValue("@Department", dept);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();
                    }
                    else
                    {
                        dt.Rows.Add(dt.NewRow());
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();

                        int columncount = GridDetail.Columns.Count;
                        GridDetail.Rows[0].Cells.Clear();
                        GridDetail.Rows[0].Cells.Add(new TableCell());
                        GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                        GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                    }
                }

                GridDetail.UseAccessibleHeader = true;
                if (GridDetail.HeaderRow != null)
                {
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
        }

        private void LoadBomNo()
        {
            try
            {
                if (ddlpartno.SelectedIndex > 0) // valid part selection
                {
                    string selectedPartNo = ddlpartno.SelectedValue;
                    string[] str = ddlpartno.SelectedItem.ToString().Split('|');
                    string partno1 = str[0].Trim(); // FG Part No

                    // Fetch only the latest BOM_NO
                    string query = @"
                SELECT TOP 1 BOM_NO 
                FROM BOM 
                WHERE FGINPART_NO = @FGPART_NO
                ORDER BY BOM_NO DESC"; // Change to TimeStamp if required

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@FGPART_NO", partno1);

                            con.Open();
                            object result = cmd.ExecuteScalar();

                            if (result != null)
                            {
                                txtBomNo.Text = result.ToString(); // Set latest BOM No
                            }
                            else
                            {
                                txtBomNo.Text = "No BOM found";
                            }
                        }
                    }
                }
                else
                {
                    txtBomNo.Text = "Please select a part number";
                }
            }
            catch (Exception ex)
            {
                txtBomNo.Text = "Error loading BOM";
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        //private string GenerateNextWorkNo(SqlConnection con)
        //{
        //    string lastWorkNo = null;

        //    // Ensure the connection is open
        //    if (con.State != System.Data.ConnectionState.Open)
        //    {
        //        con.Open();  // Open the connection if it's closed
        //    }

        //    // Get the latest WO_NO from the database
        //    string query = "SELECT TOP 1 WO_NO FROM [tbl_WorkOrder] ORDER BY WO_NO DESC";
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        object result = cmd.ExecuteScalar();
        //        lastWorkNo = result != null ? result.ToString() : null;  // Use lastWorkNo, not WorkNo
        //    }

        //    // Generate the next Work Order number
        //    if (!string.IsNullOrEmpty(lastWorkNo) && lastWorkNo.StartsWith("WO"))
        //    {
        //        int lastNumber = int.Parse(lastWorkNo.Substring(2));  // Remove "WO" prefix and convert the rest to an integer
        //        return "WO" + (lastNumber + 1).ToString("D4");  // Increment and format to 4 digits
        //    }
        //    else
        //    {
        //        return "WO0001";  // Default for the first entry
        //    }
        //}
        private string GenerateNextWorkNo(SqlConnection con)
        {
            if (con.State != ConnectionState.Open)
                con.Open();

            // Sort by the numeric part, not the text
            string query = @"
        SELECT TOP 1 WO_NO
        FROM [tbl_WorkOrder] WITH (UPDLOCK, HOLDLOCK)
        WHERE WO_NO LIKE 'WO%' AND TRY_CAST(SUBSTRING(WO_NO, 3, 20) AS BIGINT) IS NOT NULL
        ORDER BY TRY_CAST(SUBSTRING(WO_NO, 3, 20) AS BIGINT) DESC";

            string lastWorkNo = null;
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastWorkNo = result != null ? result.ToString() : null;
            }

            if (!string.IsNullOrEmpty(lastWorkNo) &&
                long.TryParse(lastWorkNo.Substring(2), out long lastNumber))
            {
                // D4 = minimum 4 digits; grows automatically (WO9999 -> WO10000 -> WO100000 ...)
                return "WO" + (lastNumber + 1).ToString("D4");
            }

            return "WO0001";
        }
        private string GenerateNextMRNo(SqlConnection con)
        {
            string lastMRNo = null;

            // Ensure the connection is open
            if (con.State != System.Data.ConnectionState.Open)
            {
                con.Open();  // Open the connection if it's closed
            }

            // Get the latest WO_NO from the database
            string query = "SELECT TOP 1 MATREQ_NO FROM [MATERIAL_REQUEST] ORDER BY MATREQ_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastMRNo = result != null ? result.ToString() : null;  // Use lastWorkNo, not WorkNo
            }

            // Generate the next Work Order number
            if (!string.IsNullOrEmpty(lastMRNo) && lastMRNo.StartsWith("MR"))
            {
                int lastNumber = int.Parse(lastMRNo.Substring(2));  // Remove "WO" prefix and convert the rest to an integer
                return "MR" + (lastNumber + 1).ToString("D10");  // Increment and format to 4 digits
            }
            else
            {
                return "MR0000000001";  // Default for the first entry
            }
        }

        private void BindDepartment()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT DEPT_NAME 
            FROM DEPARTMENT_MASTER
            ORDER BY DEPT_NAME";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlWODepartment.DataSource = dt;
                    ddlWODepartment.DataBind();
                }
            }

            // Default option
            ddlWODepartment.Items.Insert(0,
                new ListItem("-- Select --", ""));
        }

        protected void ClearForm(object sender, EventArgs e)
        {
            try
            {
                // Clear the textboxes
                txtQuantity.Text = string.Empty;  // Assuming txtQuantity is your quantity TextBox

                // Clear the dropdowns
                ddlpartno.SelectedIndex = -1;  // Resets dropdown to "Select ID" or empty
        
                txtBomNo.Text= string.Empty;

                // Hide the alert label initially
                lbalert.Visible = false;

                // Optionally reset other fields like labels, checkboxes, etc.
                // Example: if you have a label for success or error messages
                lbalert.Text = string.Empty;

            }
            catch (Exception ex)
            {
                // Handle any errors if needed
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
                lbalert.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void save_wo(object sender, EventArgs e)
        {
            try
            {
                // ✅ Validate part number
                if (ddlpartno.SelectedItem == null || ddlpartno.SelectedItem.Text == "Select ID")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please select a valid part number.";
                    lbalert.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // ✅ Validate quantity
                int quantityToProduce;
                if (!int.TryParse(txtQuantity.Text, out quantityToProduce))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter a valid quantity.";
                    lbalert.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                if (string.IsNullOrEmpty(ddlWODepartment.SelectedValue))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please select a valid department.";
                    lbalert.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string[] strPartNo = ddlpartno.SelectedItem.ToString().Split('|');
                    string partNo7 = strPartNo[0].Trim(); // FG Part No

                    // ✅ Correct Query (Your required one)
                    string checkQuery = @"
                SELECT TOP 1 WO_No, QuantitytoProduce, STATUS 
                FROM [tbl_WorkOrder] 
                WHERE Item_No = @PartNo 
                  AND STATUS IN ('Open', 'Pending')
                ORDER BY WO_No DESC";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@PartNo", partNo7);

                        con.Open();

                        using (SqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string existingStatus = reader["STATUS"].ToString();

                                // ✅ Block if any Open or Pending WO exists
                                lbalert.Visible = true;
                                lbalert.Text = "Cannot create new Work Order. There is already an OPEN or PENDING Work Order.";
                                lbalert.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                    }

                    // ✅ If no open/pending WO, create new one

                    string woNo = GenerateNextWorkNo(con);
                    string partNo = ddlpartno.SelectedItem.Text;
                    string bomNo = txtBomNo.Text;
                    string process = string.Empty;



                    // ✅ Check input part stock before creating WO
                    List<StockShortageItem> shortageList = CheckInputPartStockBeforeWO(con, bomNo, partNo7, quantityToProduce);

                    if (shortageList.Count > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.ForeColor = System.Drawing.Color.Red;

                        string message = "Cannot create Work Order. Stock not available for below input parts:<br/><br/>";

                        foreach (StockShortageItem item in shortageList)
                        {
                            message += "INPART NO: " + item.InPartNo +
                                       " | NAME: " + item.InPartName +
                                       " | REQUIRED: " + item.RequiredQty.ToString("0.###") +
                                       " | AVAILABLE: " + item.AvailableQty.ToString("0.###") +
                                       " | SHORT: " + item.ShortQty.ToString("0.###") +
                                       "<br/>";
                        }

                        lbalert.Text = message;
                        return;
                    }


                    // ✅ Get Process from BOM
                    string bomQuery = "SELECT TOP 1 Process FROM Bom WHERE Bom_no = @BomNo";

                    using (SqlCommand cmd = new SqlCommand(bomQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@BomNo", bomNo);
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            process = result.ToString();
                        }
                    }

                    // ✅ Insert new Work Order
                    string status = "Open";
                    //sfup
                    //InsertWorkOrder(con, woNo, partNo, bomNo, quantityToProduce, status, process);
                    string woDepartment = ddlWODepartment.SelectedValue;
                    InsertWorkOrder(con, woNo, partNo, bomNo, quantityToProduce, status, process, woDepartment);

                }

                // ✅ Success UI reset
                ddlpartno.SelectedIndex = 0;
                txtBomNo.Text = "";
                txtQuantity.Text = "";

                lbalert.Visible = true;
                lbalert.ForeColor = System.Drawing.Color.Green;
                lbalert.Text = "Work Order saved successfully.";

                DetailGrid();
                BindGrid();
                BindDepartment1();
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
                lbalert.ForeColor = System.Drawing.Color.Red;
            }
        }

        //sfup
        //public void InsertWorkOrder(SqlConnection con, string woNo, string ddlPartNoSelectedItem, string ddlBomnoSelectedItem, int quantityToProduce, string status, string process)
        public void InsertWorkOrder(SqlConnection con, string woNo, string ddlPartNoSelectedItem,
    string ddlBomnoSelectedItem, int quantityToProduce, string status,
    string process, string woDepartment)


        {
            try
            {
               
                
          
                string[] str = ddlPartNoSelectedItem.Split('|');
                string itemNo = str.Length > 0 ? str[0].Trim() : string.Empty;  // Extract Item No
                string itemName = str.Length > 1 ? str[1].Trim() : string.Empty;  // Extract Item Name
               
                string userStamp = Session["disname"].ToString(); // Assuming the username is stored in the session
                DateTime timeStamp = DateTime.Now;
                string bomNo = ddlBomnoSelectedItem;

                string department = Session["department"] != null ? Session["department"].ToString() : "N/A";

                string fgQcValue = string.Empty;
                string fgQcQuery = "SELECT TOP 1 FGQC FROM [BOM] WHERE [BOM_NO] = @BOM AND FGINPART_NO = @FG";

                using (SqlCommand cmd = new SqlCommand(fgQcQuery, con))
                {
                    cmd.Parameters.AddWithValue("@BOM", bomNo);
                    cmd.Parameters.AddWithValue("@FG", itemNo);

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        // No record found → return empty
                        fgQcValue = string.Empty;
                    }
                    else
                    {
                        // result is a bit → 0 or 1
                        int bitValue = Convert.ToInt32(result);

                        // Only return "1". If 0, return empty
                        fgQcValue = bitValue == 1 ? "1" : string.Empty;
                    }
                }

                //    string query = @"
                //INSERT INTO [tbl_WorkOrder]
                //([WO_NO], [BOM_NO], [Item_No], [item_name], [QuantitytoProduce], [UserStamp], [TimeStamp], [STATUS],[Process])
                //VALUES
                //(@WO_NO, @BOM_NO, @Item_No, @Item_Name, @QuantitytoProduce, @UserStamp, GETDATE(), @STATUS,@Process)";
                //sfup add WO_Department
                string query = @"
        INSERT INTO [tbl_WorkOrder]
(
 [WO_NO], [BOM_NO], [Item_No], [item_name],
 [QuantitytoProduce], [UserStamp], [TimeStamp],
 [STATUS], [Process],
 [Department],       -- session value
 [WO_Department],    -- dropdown value
 FG_QC
)
VALUES
(
 @WO_NO, @BOM_NO, @Item_No, @Item_Name,
 @QuantitytoProduce, @UserStamp, GETDATE(),
 @STATUS, @Process,
 @Department,
 @WO_Department,
 @FG_QC
)
";


                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Add parameters to the command to prevent SQL injection
                    cmd.Parameters.AddWithValue("@WO_NO", woNo);
                    cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                    cmd.Parameters.AddWithValue("@Item_No", itemNo);
                    cmd.Parameters.AddWithValue("@Item_Name", itemName);
                    cmd.Parameters.AddWithValue("@QuantitytoProduce", quantityToProduce);
                    cmd.Parameters.AddWithValue("@UserStamp", userStamp);
                    cmd.Parameters.AddWithValue("@STATUS", status);
                    cmd.Parameters.AddWithValue("@Process", process);
                    //cmd.Parameters.AddWithValue("@Department", department);
                    cmd.Parameters.AddWithValue("@Department", department);        // 🔹 SESSION
                    cmd.Parameters.AddWithValue("@WO_Department", woDepartment);  // 🔹 DROPDOWN

                    cmd.Parameters.AddWithValue("@FG_QC", fgQcValue);
                    //sfup
                    //cmd.Parameters.AddWithValue("@WO_Department", woDepartment);

                    // Open connection if it is not already open
                    if (con.State != ConnectionState.Open)
                    {
                        con.Open();
                    }

                    // Execute the insert command
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Handle errors (e.g., log them)
                Console.WriteLine("Error: " + ex.Message);
            }
        }


        private void Loadpartid()
        {
            try
            {
                string query = "select  ID,(PART_NO + ' | ' + PART_NAME) as PART_NO  from PART_MASTER WHERE type = 'FINISHED GOODS' OR type = 'SUB-FG'";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        ddlpartno.DataSource = rdr;
                        ddlpartno.DataTextField = "PART_NO";
                        ddlpartno.DataValueField = "PART_NO";
                        ddlpartno.DataBind();
                        rdr.Close();
                    }
                }
                ddlpartno.Items.Insert(0, new ListItem("Select ID", ""));
            }
            catch (Exception ex)
            {

            }
        }
        protected void ddlBomno_SelectedIndexChanged(object sender, EventArgs e)
        {
           // LoadPartName();
            LoadBomNo();
        }

        
       
        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Check if the command is "view"
            if (e.CommandName == "view")
            {
                // Get the CommandArgument which contains both WO_NO and BOM_NO
                string commandArgument = e.CommandArgument.ToString();

                // Split the command argument into WO_NO and BOM_NO
                string[] commandArgs = commandArgument.Split(',');

                string woNo = commandArgs[0]; // WO_NO
                string bomNo = commandArgs[1]; // BOM_NO

                // Fetch data from the database for this specific WO_NO and BOM_NO
                BindModalData(woNo, bomNo);

                // Show the modal
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            // Check if the command is "materialRequest"
            else if (e.CommandName == "materialRequest")
            {
                // Get the CommandArgument which contains both WO_NO and BOM_NO
                string commandArgument = e.CommandArgument.ToString();

                // Split the command argument into WO_NO and BOM_NO
                string[] commandArgs = commandArgument.Split(',');

                string woNo = commandArgs[0]; // WO_NO
                string bomNo = commandArgs[1]; // BOM_NO

                // Handle the material request logic (e.g., process or show details in a modal)
                ProcessMaterialRequest(woNo, bomNo);

                // Show the modal (if needed)
                ScriptManager.RegisterStartupScript(this, GetType(), "showMaterialRequestModal", "showMaterialRequestModal();", true);
            }
            else if (e.CommandName == "DeleteRow")
            {
                string woNo = e.CommandArgument.ToString();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM [tbl_WorkOrder] WHERE STATUS = 'Open' AND WO_NO = @WO_NO";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        con.Open();

                        int rowsAffected = cmd.ExecuteNonQuery(); // check how many rows got deleted

                        if (rowsAffected > 0)
                        {
                            // Record deleted successfully
                     
                            lbalert.Visible = true;
                            lbalert.Text = "Work Order deleted successfully.";
                            DetailGrid();
                            BindGrid();
                            BindDepartment1();
                        }
                        else
                        {
                            // No matching row (maybe WO is not 'Open')
                         
                            lbalert.Visible = true;
                            lbalert.Text = "Work Order is not in 'Open' status. Deletion failed.";
                            DetailGrid();
                            BindGrid();
                            BindDepartment1();
                        }
                    }
                }
            }

        }
        //
        // Method to process the material request
        private void ProcessMaterialRequest(string woNo, string bomNo)
        {
            
        }
        // Assuming the MaterialRequest class has these properties
        public class MaterialRequest
        {
            public string WO_NO { get; set; }
            public string BOM_NO { get; set; }
            public string INPART_NO { get; set; }

            public string INPART_NAME { get; set; }
            public string Item_No { get; set; }
            public string Item_Name { get; set; }
            public string PROCESS { get; set; }
            public int QuantitytoProduce { get; set; }
            public decimal Usage { get; set; }
            public decimal Required { get; set; }
            public decimal Avail { get; set; }
            public decimal Bal { get; set; }
        }
        protected void SubmitAllMaterialRequests_Click(object sender, EventArgs e)
        {
            // List to hold all the material requests
            List<MaterialRequest> materialRequests = new List<MaterialRequest>();

            bool allPartsAvailable = true;
            string missingPartNo = ""; // To store the part number that is not available



            foreach (GridViewRow row in GridView1.Rows)
            {
                // Extract values from GridView
                string woNo = row.Cells[1].Text;  // WO_NO in the second column
                string bomNo = row.Cells[2].Text; // BOM_NO in the third column
                string inPartNo = HttpUtility.HtmlDecode(row.Cells[3].Text); // INPART_NO in the fourth column


                string inPartNAME = HttpUtility.HtmlDecode(row.Cells[4].Text);

                //string itemName = row.Cells[5].Text; // item_name in the sixth column
                string process = row.Cells[5].Text; // PROCESS in the seventh column

                // Safely parse numeric columns with fallback to zero if empty or invalid
                //int quantityToProduce = ParseOrDefault(row.Cells[6].Text); // Quantity to Produce
                decimal usage = ParseOrDefault(row.Cells[6].Text);
                decimal required = ParseOrDefault(row.Cells[7].Text);
                decimal avail = ParseOrDefault(row.Cells[8].Text);
                decimal balance = ParseOrDefault(row.Cells[9].Text);


                if (avail < required)
                {
                    allPartsAvailable = false;
                    missingPartNo = inPartNo; // Store the missing part number
                    break; // Stop checking further
                }


                // Create a new MaterialRequest object and populate it
                materialRequests.Add(new MaterialRequest
                {
                    WO_NO = woNo,
                    BOM_NO = bomNo,
                    INPART_NO = inPartNo,
                    INPART_NAME = inPartNAME,
                    //Item_Name = itemName,
                    PROCESS = process,
                    //QuantitytoProduce = quantityToProduce,
                    Usage = usage,
                    Required = required,
                    Avail = avail,
                    Bal = balance
                });
            }

            if (allPartsAvailable && materialRequests.Count > 0)
            {
                SaveMaterialRequests(materialRequests);
                lbalert.Visible = true;
                lbalert.Text = "Material Requests Raised Successfully.";
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = $"Material request not raised. One or more parts '{missingPartNo}' are not available in the store.";
            }
            BindGrid();
            DetailGrid();
            BindDepartment1();
        }

        private void SaveMaterialRequests(List<MaterialRequest> materialRequests)
        {
            // Open the connection to the database
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string MRNo = GenerateNextMRNo(con);  // Generate the material request number
                foreach (var request in materialRequests)
                {
                    // Prepare the insert query
                //    string insertQuery = @"
                //INSERT INTO [MATERIAL_REQUEST]
                //([MATREQ_NO], [MATREQ_DATE], [WO_NO], [PART_NO], [PART_NAME], [REQ_OTY], [PROCESS], [STATUS], [USER_STAMP], [TIME_STAMP])
                //VALUES
                //(@MATREQ_NO, @MATREQ_DATE, @WO_NO, @PART_NO, @PART_NAME, @REQ_OTY, @PROCESS, @STATUS, @USER_STAMP, @TIME_STAMP)";


                    string insertQuery = @"
                INSERT INTO [MATERIAL_REQUEST]
                ([MATREQ_NO], [MATREQ_DATE], [WO_NO], [PART_NO], [PART_NAME], [REQ_OTY], [PROCESS], [STATUS], [USER_STAMP], [TIME_STAMP])
                VALUES
                (@MATREQ_NO, @MATREQ_DATE, @WO_NO, @PART_NO,@PART_NAME,  @REQ_OTY, @PROCESS, @STATUS, @USER_STAMP, @TIME_STAMP)";


                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        // Generate the next MATREQ_NO (assuming you have this method)
              

                        // Get current user stamp from the session (assuming user is logged in)
                        string userStamp = Session["disname"].ToString();
                        DateTime timeStamp = DateTime.Now;

                        // Add parameters to avoid SQL injection
                        cmd.Parameters.AddWithValue("@MATREQ_NO", MRNo);
                        cmd.Parameters.AddWithValue("@MATREQ_DATE", timeStamp);
                        cmd.Parameters.AddWithValue("@WO_NO", request.WO_NO);
                        cmd.Parameters.AddWithValue("@PART_NO", request.INPART_NO);
                        cmd.Parameters.AddWithValue("@PART_NAME", request.INPART_NAME); // Assuming the part name is part of the request object
                        cmd.Parameters.AddWithValue("@REQ_OTY", request.Required); // Assuming QuantitytoProduce is the requested quantity
                        cmd.Parameters.AddWithValue("@PROCESS", request.PROCESS); // Process type
                        cmd.Parameters.AddWithValue("@STATUS", "Open"); // Default status to Open
                        cmd.Parameters.AddWithValue("@USER_STAMP", userStamp); // User making the request
                        cmd.Parameters.AddWithValue("@TIME_STAMP", timeStamp); // Current timestamp

                        // Execute the insert command
                        cmd.ExecuteNonQuery();
                    }

                    // Now, run the update query to change the work order status
                    string updateQuery = @"
                UPDATE [tbl_WorkOrder]
                SET status = 'Pending'
                WHERE WO_NO = @WO_NO";

                    using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, con))
                    {
                        // Add parameter for the update query
                        cmdUpdate.Parameters.AddWithValue("@WO_NO", request.WO_NO);

                        // Execute the update command
                        cmdUpdate.ExecuteNonQuery();
                    }
                }
            }
        }


        private decimal ParseOrDefault(string value)
        {
            decimal result;
            return decimal.TryParse(value, out result) ? result : 0m;
        }




        protected void MaterialRequest_Click(object sender, EventArgs e)
        {
            // Retrieve the CommandArgument, which contains both WO_NO and BOM_NO
            Button btn = (Button)sender;
            string commandArgument = btn.CommandArgument;

            // Split the CommandArgument by the comma to get WO_NO, BOM_NO, and other details
            string[] args = commandArgument.Split(',');

            // Ensure that there are enough values (8 in this case)
            if (args.Length == 10)
            {
                string woNo = args[0];  // Work Order Number
                string bomNo = args[1];  // BOM Number
                string itemNo = args[2]; // Item Number
                string qtyToProduce = args[3]; // Quantity to Produce
                string usage = args[4]; // Usage
                string required = args[5]; // Required Quantity
                string avail = args[6]; // Available Stock
                string balance = args[7]; // Balance
                string itemName = args[8];  // Item Name
                string process = args[9];   // Process
                // User who is making the request (from the session)
                string userStamp = Session["disname"].ToString();
                DateTime timeStamp = DateTime.Now;

                // Generate the next MATREQ_NO
                //string MRNo = GenerateNextMRNo();

                // Insert the data into the MATERIAL_REQUEST table
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string MRNo = GenerateNextMRNo(con);

                    string insertQuery = @"
                                INSERT INTO [MATERIAL_REQUEST]
                                ([MATREQ_NO], [MATREQ_DATE], [WO_NO], [PART_NO], [PART_NAME], [REQ_OTY], [PROCESS], [STATUS], [USER_STAMP], [TIME_STAMP])
                                VALUES
                                (@MATREQ_NO, @MATREQ_DATE, @WO_NO, @PART_NO, @PART_NAME, @REQ_OTY, @PROCESS, @STATUS, @USER_STAMP, @TIME_STAMP)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        // Add parameters to avoid SQL injection
                        cmd.Parameters.AddWithValue("@MATREQ_NO", MRNo);
                        cmd.Parameters.AddWithValue("@MATREQ_DATE", timeStamp);
                        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                        cmd.Parameters.AddWithValue("@PART_NO", itemNo);
                        cmd.Parameters.AddWithValue("@PART_NAME", itemName); // Assuming you have the item name. Replace with actual logic if needed
                        cmd.Parameters.AddWithValue("@REQ_OTY", Convert.ToDecimal(qtyToProduce));
                        // Convert the quantity to an integer
                        cmd.Parameters.AddWithValue("@PROCESS", process); // Assuming "Process A", replace with actual process if needed
                        cmd.Parameters.AddWithValue("@STATUS", "Open"); // Default status, you can change it as needed
                        cmd.Parameters.AddWithValue("@USER_STAMP", userStamp);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", timeStamp);

                        // Open the connection and execute the insert command
                        //con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Now you can use woNo and bomNo as needed, e.g., binding data or processing logic
                // For example, you could call a method like BindModalData(woNo, bomNo);
                BindModalData(woNo, bomNo);
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            else
            {
                // Handle error if CommandArgument format is invalid
                Response.Write("Invalid CommandArgument format.");
            }
        }

        // Example GenerateNextMRNo method (you should customize it based on your logic)
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow) // only for data rows
            {
                // Get "bal" column value
                int balValue = 0;
                if (int.TryParse(DataBinder.Eval(e.Row.DataItem, "bal").ToString(), out balValue))
                {
                    if (balValue < 0) // condition
                    {
                        e.Row.BackColor = System.Drawing.Color.Red; // full row red
                        e.Row.ForeColor = System.Drawing.Color.White; // text white for readability
                    }
                }
            }
        }


        private void BindModalData(string woNo, string bomNo)
        {
            string query = @"
SELECT DISTINCT
    wo.WO_NO, 
    wo.BOM_NO, 
    th.INPART_NO,  
    th.INPART_NAME,  
    th.PROCESS,
    wo.QuantitytoProduce, 
    TRY_CAST(th.USAGE AS DECIMAL(18,6)) AS Usage,
    (wo.QuantitytoProduce * TRY_CAST(th.USAGE AS DECIMAL(18,6))) AS required,
    (SELECT TOP 1 qty 
        FROM STOCK 
        WHERE PART_ID = th.INPART_NO) AS avail,
    ((SELECT TOP 1 qty 
        FROM STOCK 
        WHERE PART_ID = th.INPART_NO) 
        - (wo.QuantitytoProduce * TRY_CAST(th.USAGE AS DECIMAL(18,6)))) AS bal
FROM 
    [tbl_WorkOrder] AS wo
JOIN 
    [bom] AS th
    ON wo.BOM_NO = th.BOM_NO
WHERE 
    wo.WO_NO = @WO_NO 
    AND wo.BOM_NO = @BOM_NO 
    AND wo.STATUS = 'Open'";


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@WO_NO", woNo);
                cmd.Parameters.AddWithValue("@BOM_NO", bomNo);

                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)  // Corrected: No need for dt.Tables[0]
                {
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    btnSubmitAll.Visible = true;
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "No Records Found";
                    btnSubmitAll.Visible = false;
                }

                //if (dt.Rows.Count > 0)  // Corrected: No need for dt.Tables[0]
                //{
                //    GridDetail.DataSource = dt;  // Corrected: Replaced ds with dt
                //    GridDetail.DataBind();
                //    GridDetail.Visible = true;
                //    btnSubmitAll.Visible = true;
                //}
                //else
                //{
                //    dt.Rows.Add(dt.NewRow());  // Corrected: Using dt instead of ds
                //    GridDetail.DataSource = dt;
                //    GridDetail.DataBind();
                //    int columncount = GridDetail.Rows[0].Cells.Count;
                //    GridDetail.Rows[0].Cells.Clear();
                //    GridDetail.Rows[0].Cells.Add(new TableCell());
                //    GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                //    GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                //    btnSubmitAll.Visible= false;

                //}
                //GridDetail.UseAccessibleHeader = true;
                //GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                //return;
            }
        }


        // Example of DeleteRecord function done
        private void DeleteRecord(int id)
        {
            string query = "DELETE FROM [tbl_WorkOrder] WHERE ID = @ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private List<StockShortageItem> CheckInputPartStockBeforeWO(SqlConnection con, string bomNo, string fgPartNo, int quantityToProduce)
        {
            List<StockShortageItem> shortageList = new List<StockShortageItem>();

            string query = @"
SELECT 
    B.INPART_NO,
    B.INPART_NAME,
    TRY_CAST(B.USAGE AS DECIMAL(18,6)) AS USAGE,
    (@QuantityToProduce * TRY_CAST(B.USAGE AS DECIMAL(18,6))) AS REQUIRED_QTY,
    ISNULL(S.AvailableQty, 0) AS AVAILABLE_QTY,
    (ISNULL(S.AvailableQty, 0) - (@QuantityToProduce * TRY_CAST(B.USAGE AS DECIMAL(18,6)))) AS BALANCE_QTY
FROM BOM B
OUTER APPLY
(
    SELECT ISNULL(SUM(TRY_CAST(QTY AS DECIMAL(18,6))), 0) AS AvailableQty
    FROM STOCK
    WHERE PART_ID = B.INPART_NO
) S
WHERE B.BOM_NO = @BOM_NO
  AND B.FGINPART_NO = @FG_PART_NO
  AND ISNULL(LTRIM(RTRIM(B.INPART_NO)), '') <> ''
  AND TRY_CAST(B.USAGE AS DECIMAL(18,6)) IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                cmd.Parameters.AddWithValue("@FG_PART_NO", fgPartNo);
                cmd.Parameters.AddWithValue("@QuantityToProduce", quantityToProduce);

                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        decimal requiredQty = rdr["REQUIRED_QTY"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["REQUIRED_QTY"]);
                        decimal availableQty = rdr["AVAILABLE_QTY"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["AVAILABLE_QTY"]);

                        if (availableQty < requiredQty)
                        {
                            shortageList.Add(new StockShortageItem
                            {
                                InPartNo = rdr["INPART_NO"].ToString(),
                                InPartName = rdr["INPART_NAME"].ToString(),
                                Usage = rdr["USAGE"] == DBNull.Value ? 0 : Convert.ToDecimal(rdr["USAGE"]),
                                RequiredQty = requiredQty,
                                AvailableQty = availableQty,
                                ShortQty = requiredQty - availableQty
                            });
                        }
                    }
                }
            }

            return shortageList;
        }
        public class StockShortageItem
        {
            public string InPartNo { get; set; }
            public string InPartName { get; set; }
            public decimal Usage { get; set; }
            public decimal RequiredQty { get; set; }
            public decimal AvailableQty { get; set; }
            public decimal ShortQty { get; set; }
        }
    }


}