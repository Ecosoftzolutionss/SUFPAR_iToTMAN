using Microsoft.Reporting.WebForms;
using OfficeOpenXml;
using OnBarcode.Barcode;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using static iTextSharp.text.pdf.AcroFields;
using System.Drawing.Imaging; // For ImageFormat, if needed

using Microsoft.Reporting.Map.WebForms.BingMaps;

namespace IERP.PURCHASE
{
    public partial class MATERIALREQUESTGEN : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        private System.Data.DataSet DsReport;
        private object SqlServerTypes;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
            btnSave.Visible = false;
            if (!IsPostBack)
            {

                LoadPartNo();
                ViewState["GridData"] = CreateTable();
                //DetailGrid();
                ddlPartno_name.Focus();


                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }

            //Add.Visible = true;
            lbalert.Visible = false;
            DetailGrid();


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
            if (arr.Length < 108)
            {
                return;
            }
            string permission = arr[169];
            if (permission == "2")
            {
                Add.Visible = true;
                clear.Visible = true;
                //btnSave.Visible = true;
            }
            else
            {
                Add.Visible = false;
                clear.Visible = false;
                //btnSave.Visible = false;
            }
        }
        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges(userId);
                if (privileges.Length < 108)
                {
                    return;
                }
                string permission1 = privileges[171]; // Assuming permission is at index 0
                string permission2 = privileges[171];
                TableCell actionCell = e.Row.Cells[9];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "DeleteRow");
                if (deleteButton != null && deleteButton.Text != "0")
                {
                    deleteButton.Visible = permission2 == "4";
                }
            }
        }






        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split(',');
            string matReqNo = args[0];
            string partNo = args[1];
            Template(matReqNo, partNo); // Pass both to Template
        }

        public void Template(string matReqNo, string partNo)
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
            SELECT MATREQ_NO, MATREQ_DATE, PART_NO, PART_NAME,
                   REQ_OTY, LINE, ISSUE_DATE, USER_STAMP
            FROM MATERIAL_REQUEST
            WHERE MATREQ_NO = @MATREQ_NO AND PART_NO = @PART_NO";
                System.Diagnostics.Debug.WriteLine($"Query Parameters: MATREQ_NO={matReqNo}, PART_NO={partNo}");

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@MATREQ_NO", matReqNo);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    int serialNumber = 1;
                    bool hasData = false;
                    while (rdr.Read())
                    {
                        hasData = true;
                        System.Diagnostics.Debug.WriteLine($"Row: {rdr["MATREQ_NO"]}, {rdr["PART_NO"]}, {rdr["PART_NAME"]}");
                        string qrText = $"{rdr["MATREQ_NO"]} {rdr["PART_NO"]}";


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
                        dr["ID"] = serialNumber++;
                        dr["PR_NO"] = rdr["MATREQ_NO"].ToString();
                        dr["PR_PART_NO"] = rdr["PART_NO"].ToString();
                        dr["PR_PART_NAME"] = rdr["PART_NAME"].ToString();
                        if (decimal.TryParse(rdr["REQ_OTY"].ToString(), out decimal qty))
                        {
                            dr["PR_QTY"] = qty;
                        }
                        else
                        {
                            dr["PR_QTY"] = 0; // fallback
                        }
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
                string rdlcPath = Server.MapPath("~/Account/PURCHASE_REQUEST.rdlc");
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




        private DataTable CreateTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PartNo");
            dt.Columns.Add("PartName");

            //dt.Columns.Add("Document");
            dt.Columns.Add("Quantity");
                 dt.Columns.Add("Remark");
            dt.Columns.Add("Line");
            dt.Columns.Add("IssueDate");
            return dt;
        }
        private void LoadPartNo()
        {
            if (!IsPostBack)
            {
                try
                {
                    //string query = "SELECT DISTINCT PM.PART_NO + ' | ' + PM.PART_NAME AS Part_No_Name FROM PART_MASTER PM INNER JOIN STORE_TRANSACTION ST ON PM.PART_NO = ST.PART_NO AND PM.PART_NAME = ST.PART_NAME WHERE PM.TYPE = 'CONSUMABLE';";
                    string query = "SELECT DISTINCT PM.PART_NO + ' | ' + PM.PART_NAME AS Part_No_Name FROM PART_MASTER PM";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader();
                            ddlPartno_name.DataSource = rdr;
                            ddlPartno_name.DataTextField = "Part_No_Name";
                            ddlPartno_name.DataValueField = "Part_No_Name";
                            ddlPartno_name.DataBind();
                            rdr.Close();
                        }
                    }
                    ddlPartno_name.Items.Insert(0, new ListItem("Select Part No", ""));
                }
                catch (Exception ex)
                {

                }
            }
        }


        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Add_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)ViewState["GridData"];
            if (ddlPartno_name.SelectedIndex == 0 || string.IsNullOrWhiteSpace(ddlPartno_name.SelectedItem.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "❌ Please select a Part No!";
                return;
            }

            if (string.IsNullOrWhiteSpace(qty.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "❌ Please enter Quantity!";
                return;
            }

            String[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
            String PartNo = str[0].Trim();
            String PartName = str[1].Trim();


            decimal quantity = Convert.ToDecimal(qty.Text);

            // ✅ Step 1: Check in DB if this PartNo already has an open request
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string checkQuery = "SELECT COUNT(*) FROM MATERIAL_REQUEST WHERE PART_NO = @PartNo AND STATUS = 'Open'";
                using (SqlCommand cmd = new SqlCommand(checkQuery, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", PartNo);
                    con.Open();
                    int existingCount = (int)cmd.ExecuteScalar();

                    if (existingCount > 0)
                    {
                        // ❌ Already exists with STATUS = 'Open'
                  
                        lbalert.Visible = true;
                        lbalert.Text = "This Part No already has an Open request!";
                        return;
                    }
                }
            }

            // Add new row
            DataRow dr = dt.NewRow();
                    //dr["PartNoName"] = ddlPartno_name.SelectedItem.Text;
                    dr["PartNo"] = PartNo;
                    dr["PartName"] = PartName;
                   
                    //dr["Document"] = hexValue; 
                    dr["Quantity"] = qty.Text;
            dr["Remark"] = txtremark.Text;
            dr["Line"] = txtLine.Text;
            dr["IssueDate"] = txtIssueDate.Text;
            dt.Rows.Add(dr);

                    // Bind to GridView and update ViewState
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    ViewState["GridData"] = dt;

                    // Clear input fields after adding
                    //ddlPRType.SelectedIndex = 0;
                    ddlPartno_name.SelectedIndex = 0;
                    qty.Text = string.Empty;
            txtremark.Text= string.Empty;
            txtLine.Text = string.Empty;
            txtIssueDate.Text = string.Empty;



            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }
        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                string[] args = e.CommandArgument.ToString().Split(',');
                string matReqNo = args[0];
                string partNo = args[1];


                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"DELETE FROM [MATERIAL_REQUEST] 
                             WHERE MATREQ_NO = @MatReqNo AND PART_NO = @PartNo";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MatReqNo", matReqNo);
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Reload the grid after deletion
                DetailGrid();
            }
        }


        protected void clear_Click(object sender, EventArgs e)
        {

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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)ViewState["GridData"];
            if (dt.Rows.Count > 0)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open(); // Open connection before loop
                    string MRNo = GenerateNextMRNo(con);

                    foreach (DataRow row in dt.Rows)
                    {
                        string insertQuery = @"
            INSERT INTO [MATERIAL_REQUEST]
            ([MATREQ_NO], [MATREQ_DATE], [PART_NO], [PART_NAME], [REQ_OTY], [PROCESS], [STATUS], [USER_STAMP], [TIME_STAMP],[ISSUE_DATE], [LINE])
            VALUES
            (@MATREQ_NO, @MATREQ_DATE, @PART_NO, @PART_NAME, @REQ_OTY, @PROCESS, @STATUS, @USER_STAMP, @TIME_STAMP,@ISSUE_DATE,@LINE)";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            // Get current user stamp from the session (assuming user is logged in)
                            string userStamp = Session["disname"]?.ToString() ?? "UnknownUser";
                            DateTime timeStamp = DateTime.Now;

                            // Add parameters to avoid SQL injection
                            cmd.Parameters.AddWithValue("@MATREQ_NO", MRNo);
                            cmd.Parameters.AddWithValue("@MATREQ_DATE", timeStamp);
                            cmd.Parameters.AddWithValue("@PART_NO", row["PartNo"]);
                            cmd.Parameters.AddWithValue("@PART_NAME", row["PartName"]);
                            cmd.Parameters.AddWithValue("@REQ_OTY", row["Quantity"]);
                            cmd.Parameters.AddWithValue("@PROCESS", row["Remark"]);
                            cmd.Parameters.AddWithValue("@STATUS", "Open");
                            cmd.Parameters.AddWithValue("@USER_STAMP", userStamp);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", timeStamp);
                            cmd.Parameters.AddWithValue("@ISSUE_DATE", row["IssueDate"]);
                            cmd.Parameters.AddWithValue("@LINE", row["Line"]);

                            // Execute the insert command
                            cmd.ExecuteNonQuery();
                        }
                    }
                    con.Close(); // Close connection after loop

                    lbalert.Visible = true;
                    lbalert.Text = "File Uploaded Successfully!";
                }

                // Clear GridView Data
                ViewState["GridData"] = CreateTable();
                GridView1.DataSource = null;
                GridView1.DataBind();
            }

            DetailGrid();
            btnSave.Visible = false;
        }
        private void DetailGrid()
        {                    
                    con.Open();
                    SqlCommand cmd = new SqlCommand(" SELECT * FROM MATERIAL_REQUEST WHERE STATUS = 'Open' AND WO_NO IS NULL ORDER BY ID DESC ; ", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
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

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            btnSave.Visible = true;
            GridView1.EditIndex = e.NewEditIndex;
            Detail_Grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Detail_Grid();

            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }
        private void Detail_Grid()
        {
            if (ViewState["GridData"] is DataTable dt)
            {
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            btnSave.Visible = true;

            
            if (ViewState["GridData"] is DataTable dt)
            {
                // Get the row index being edited
                int rowIndex = e.RowIndex;

                // Get the GridViewRow
                GridViewRow row = GridView1.Rows[rowIndex];

                // Find the Quantity TextBox
                //TextBox txtQuantity = (TextBox)row.FindControl("TextBoxQuantity");
                System.Web.UI.WebControls.TextBox txtQuantity = (System.Web.UI.WebControls.TextBox)row.FindControl("TextBoxQuantity");

                if (txtQuantity != null && int.TryParse(txtQuantity.Text, out int updatedQuantity))
                {
                   

                    // Update the DataTable
                    dt.Rows[rowIndex]["Quantity"] = updatedQuantity;
                    

                    // Reset edit mode
                    GridView1.EditIndex = -1;

                    // Save updated DataTable back to ViewState
                    ViewState["GridData"] = dt;

                    // Rebind the GridView to reflect changes
                    Detail_Grid();
                }
                System.Web.UI.WebControls.TextBox txtRemark = (System.Web.UI.WebControls.TextBox)row.FindControl("TextBoxRemark");

                if (txtRemark != null && int.TryParse(txtRemark.Text, out int updatedremark))
                {


                    // Update the DataTable
                    dt.Rows[rowIndex]["Remark"] = updatedremark;


                    // Reset edit mode
                    GridView1.EditIndex = -1;

                    // Save updated DataTable back to ViewState
                    ViewState["GridData"] = dt;

                    // Rebind the GridView to reflect changes
                    Detail_Grid();
                }
            }
        }
        protected void btnSaveExcelData_Click(object sender, EventArgs e)
        {
            try
            {
                string _sfilePath = "";
                string _sfileExtension = "";
                string _suploadDirectory = "";
                if (FileUpload1.HasFile)
                {
                    string fileExtension = Path.GetExtension(FileUpload1.FileName).ToLower();

                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        _suploadDirectory = Server.MapPath("~/RMUpload/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }
                        _sfilePath = Server.MapPath("~/RMUpload/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
                        FileUpload1.SaveAs(_sfilePath);

                        // Set the license context for EPPlus
                        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                        using (var package = new ExcelPackage(new FileInfo(_sfilePath)))
                        {
                            var worksheet = package.Workbook.Worksheets[0];
                            int rowCount = worksheet.Dimension.Rows;
                            int colCount = worksheet.Dimension.Columns;


                            // Read header row dynamically and map column indexes
                            Dictionary<string, int> columnMapping = new Dictionary<string, int>();

                            for (int col = 1; col <= colCount; col++)
                            {
                                string columnName = worksheet.Cells[1, col].Text.Trim();
                                if (!string.IsNullOrEmpty(columnName))
                                {
                                    columnMapping[columnName] = col;
                                }
                            }
                            string[] expectedColumns =  {
    "Part Number",
    "Part Name",
    "Quantity",
    "Remarks",
    "Line",
    "Issue Date"
};
                            List<string> allErrors = new List<string>();

                            // Validate if all expected columns exist in the sheet
                            foreach (string col in expectedColumns)
                            {
                                if (!columnMapping.ContainsKey(col))
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Missing column: {col} in Excel file. Please use the correct template.";
                                    return;
                                }
                            }
                            foreach (var col in columnMapping)
                            {
                                Console.WriteLine($"Column: {col.Key}, Index: {col.Value}");
                            }
                            // Process Excel data row by row
                            for (int row = 2; row <= rowCount; row++)
                            {
                                List<string> rowErrors = new List<string>(); // Clear errors for each row

                                string partno = worksheet.Cells[row, columnMapping["Part Number"]].Text.Trim();
                                string partname = worksheet.Cells[row, columnMapping["Part Name"]].Text.Trim();
                                string quantity = worksheet.Cells[row, columnMapping["Quantity"]].Text.Trim();
                                string remarks = worksheet.Cells[row, columnMapping["Remarks"]].Text.Trim();
                                string line = worksheet.Cells[row, columnMapping["Line"]].Text.Trim();
                                string issuedate = worksheet.Cells[row, columnMapping["Issue Date"]].Text.Trim();
                                // Validate each value
                                if (string.IsNullOrWhiteSpace(partno)) rowErrors.Add($"Row {row}: Part No is missing.");
                                if (string.IsNullOrWhiteSpace(partname)) rowErrors.Add($"Row {row}: Part Name is missing.");
                                if (string.IsNullOrWhiteSpace(quantity)) rowErrors.Add($"Row {row}: Quantity is missing.");
                                if (string.IsNullOrWhiteSpace(remarks)) rowErrors.Add($"Row {row}: Remarks is missing.");
                                if (string.IsNullOrWhiteSpace(line)) rowErrors.Add($"Row {row}: Line is missing.");

                                if (string.IsNullOrWhiteSpace(issuedate)) rowErrors.Add($"Row {row}: Issuedate is missing.");

                                // If no errors in this row, insert into database
                                if (rowErrors.Count == 0)
                                {
                                    InsertExcelDataToDatabase(partno, partname, quantity, remarks, line, issuedate);
                                
                                }
                                else
                                {
                                    allErrors.AddRange(rowErrors);
                                }
                            }

                            // Show all errors at once
                            if (allErrors.Count > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = string.Join("<br/>", allErrors);
                            }
                            //else
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = "Excel File Uploaded Successfully!";
                            //}
                        }
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Please upload a valid Excel file.";
                    }
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please select an Excel file to upload.";
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "An error occurred while processing the Excel file: " + ex.Message;
            }
            DetailGrid();
        }
        public void InsertExcelDataToDatabase(string partno, string partname, string quantity, string remarks, string line, string issuedate)
        {
            try
            {
                // Retrieve USER_STAMP and TIME_STAMP values
                string userStamp = Session["disname"]?.ToString() ?? "UnknownUser";
                string timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");  // Format the timestamp if needed
                // Check if the combination of PART_NO and PART_TYPE already exists


                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    // First, check if the record exists
                    
                    con.Open(); // Open connection before loop
                                // Check if PART_NO exists in PART_MASTER
                    string checkPartNoQuery = "SELECT COUNT(*) FROM [PART_MASTER] WHERE [PART_NO] = @PART_NO";
                    using (SqlCommand checkCmd = new SqlCommand(checkPartNoQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@PART_NO", partno);
                        int partNoCount = (int)checkCmd.ExecuteScalar();

                        if (partNoCount == 0)
                        {
                            // If PART_NO does not exist, display error and exit
                            lbalert.Visible = true;
                            lbalert.Text = $"Invalid Part Number: {partno}. Please ensure the Part Number exists in the Part Master.";
                            return; // Exit the method
                        }
                    }
                    string MRNo = GenerateNextMRNo(con);

                    // If no existing record, proceed with inserting the new data
                    string insertQuery = @"
INSERT INTO [MATERIAL_REQUEST]
([MATREQ_NO], [MATREQ_DATE], [PART_NO], [PART_NAME], [REQ_OTY], [PROCESS], [STATUS], [USER_STAMP], [TIME_STAMP], [ISSUE_DATE], [LINE])
VALUES
(@MATREQ_NO, @MATREQ_DATE, @PART_NO, @PART_NAME, @REQ_OTY, @PROCESS, @STATUS, @USER_STAMP, @TIME_STAMP, @ISSUE_DATE, @LINE)";


                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@MATREQ_NO", MRNo);
                        cmd.Parameters.AddWithValue("@MATREQ_DATE", timeStamp);
                        cmd.Parameters.AddWithValue("@PART_NO", partno);
                        cmd.Parameters.AddWithValue("@PART_NAME", partname);
                        cmd.Parameters.AddWithValue("@REQ_OTY", quantity);
                        cmd.Parameters.AddWithValue("@PROCESS", remarks);
                        cmd.Parameters.AddWithValue("@STATUS", "Open");
                        cmd.Parameters.AddWithValue("@USER_STAMP", userStamp);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", timeStamp);
                        cmd.Parameters.AddWithValue("@ISSUE_DATE", issuedate);
                        cmd.Parameters.AddWithValue("@LINE", line);

                        int rowsAffected = cmd.ExecuteNonQuery(); // Use the already-opened connection
                        con.Close();
                        if (rowsAffected > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Data inserted successfully.";
                            //// Log success if needed
                            //Console.WriteLine("Data inserted successfully.");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                // Log error message
                Console.WriteLine("Error inserting data: " + ex.Message);
            }
        }


        protected void Download_Click1(object sender, EventArgs e)
        {
            try
            {
                string fileName = "MaterialRequestDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("FormData");

                    // Set headers
                    string[] headers = {
    "Part Number",
    "Part Name",
    "Quantity",
    "Remarks",
    "Line",
    "Issue Date"
};


                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cells[1, i + 1].Value = headers[i]; // Set header row dynamically
                    }

                    // Auto-fit columns
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    // Save to MemoryStream
                    using (MemoryStream stream = new MemoryStream())
                    {
                        package.SaveAs(stream);
                        byte[] excelData = stream.ToArray();

                        // Prepare the response for download
                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                        Response.AddHeader("Content-Length", excelData.Length.ToString());
                        Response.BinaryWrite(excelData);
                        Response.Flush();
                        Response.End(); // Properly end response
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["GridData"] is DataTable dt)
            {
                // Delete the row from the DataTable
                dt.Rows[e.RowIndex].Delete();

                // Save updated DataTable back to ViewState
                ViewState["GridData"] = dt;

                // Rebind the GridView to reflect changes
                Detail_Grid();
            }

            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }

        }

      
    }
}