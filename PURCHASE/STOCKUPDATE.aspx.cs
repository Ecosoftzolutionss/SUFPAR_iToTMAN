using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Web.UI.WebControls.WebParts;
using System.IO.Ports;
using System.Windows;
using System.Windows.Controls.Primitives;


namespace IERP.PURCHASE
{
    public partial class STOCKUPDATE : System.Web.UI.Page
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
            if (!IsPostBack)
            {

                ViewState["GridData"] = CreateTable();
                //DetailGrid();
                store();
                process();

            }

            DetailGrid();
            
        }
        protected void Download_Click1(object sender, EventArgs e)
        {
            try
            {
                string fileName = "Stock_Update" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("CustomerDetails");

                    // Set headers
                    string[] headers = {"PART_NO","PART_NAME","QTY","BATCH_NO","STATUS","QTYINKGS"};


                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cells[1, i + 1].Value = headers[i]; 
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


        protected void Save_Click(object sender, EventArgs e)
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
                        _suploadDirectory = Server.MapPath("~/StockUpdate/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }
                        _sfilePath = Server.MapPath("~/StockUpdate/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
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

                            string[] expectedColumns = { "PART_NO", "PART_NAME", "QTY", "BATCH_NO", "STATUS","QTYINKGS" };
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

                            // Process Excel data row by row
                            for (int row = 2; row <= rowCount; row++)
                            {
                                List<string> rowErrors = new List<string>(); // Clear errors for each row

                                string PART_NO = worksheet.Cells[row, columnMapping["PART_NO"]].Text.Trim();
                                string PART_NAME = worksheet.Cells[row, columnMapping["PART_NAME"]].Text.Trim();
                                string QTY = worksheet.Cells[row, columnMapping["QTY"]].Text.Trim();
                                string BATCH_NO = worksheet.Cells[row, columnMapping["BATCH_NO"]].Text.Trim();
                                string STATUS = worksheet.Cells[row, columnMapping["STATUS"]].Text.Trim();
                                string QTYINKGS = worksheet.Cells[row, columnMapping["QTYINKGS"]].Text.Trim();

                                // Perform row-specific validation
                                if (string.IsNullOrWhiteSpace(PART_NO)) rowErrors.Add($"Row {row}: PART_NO is missing.");
                                if (string.IsNullOrWhiteSpace(PART_NAME)) rowErrors.Add($"Row {row}: PART_NAME is missing.");
                                if (string.IsNullOrWhiteSpace(QTY)) rowErrors.Add($"Row {row}: QTY is missing.");
                                //if (string.IsNullOrWhiteSpace(STATUS)) rowErrors.Add($"Row {row}: STATUS is missing.");
                                if (string.IsNullOrWhiteSpace(QTYINKGS)) rowErrors.Add($"Row {row}: QTY IN KG is missing.");

                                // Validate PART_NO existence in the database
                                var partValidationErrors = ValidatePartNoAndBatchNo(PART_NO, BATCH_NO, row);
                                rowErrors.AddRange(partValidationErrors);

                                // If no errors in this row, insert into database
                                if (rowErrors.Count == 0)
                                {
                                    InsertExcelDataToDatabase(PART_NO, PART_NAME, QTY, BATCH_NO, STATUS, QTYINKGS);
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
                            else
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Excel File Uploaded Successfully!";
                            }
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
        }

        public List<string> ValidatePartNoAndBatchNo(string PART_NO, string BATCH_NO, int row)
        {
            List<string> rowErrors = new List<string>();

            // Validate PART_NO
            if (string.IsNullOrWhiteSpace(PART_NO))
            {
                rowErrors.Add($"Row {row}: PART_NO is missing.");
            }
            else
            {
                string partCheckQuery = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PartNo";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd1 = new SqlCommand(partCheckQuery, conn))
                    {
                        cmd1.Parameters.AddWithValue("@PartNo", PART_NO.ToUpper());

                        conn.Open();
                        int partRecordCount = (int)cmd1.ExecuteScalar();
                        bool partRecordExists = partRecordCount > 0;

                        if (!partRecordExists)
                        {
                            rowErrors.Add($"Row {row}: PART_NO '{PART_NO}' does not exist in the PART_MASTER table.");
                        }
                    }
                }
            }

            //if (string.IsNullOrWhiteSpace(BATCH_NO))
            //{
            //    rowErrors.Add($"Row {row}: BATCH_NO is missing.");
            //}
            //else
            //{
            //    string batchCheckQuery = "SELECT COUNT(*) FROM STORE_TRANSACTION WHERE BATCH_NO = @BatchNo";

            //    using (SqlConnection conn = new SqlConnection(connectionString))
            //    {
            //        using (SqlCommand cmd2 = new SqlCommand(batchCheckQuery, conn))
            //        {
            //            cmd2.Parameters.AddWithValue("@BatchNo", BATCH_NO.ToUpper());

            //            conn.Open();
            //            int batchRecordCount = (int)cmd2.ExecuteScalar();
            //            bool batchRecordExists = batchRecordCount > 0;

            //            if (!batchRecordExists)
            //            {
            //                rowErrors.Add($"Row {row}: BATCH_NO '{BATCH_NO}' does not exist in the STORE_TRANSACTION table.");
            //            }
            //        }
            //    }
            //}

            return rowErrors;
        }



        public void InsertExcelDataToDatabase(
    string PART_NO,
    string PART_NAME,
    string QTY,
    string BATCH_NO,
    string STATUS,
    string QTYINKGS)
        {
            try
            {
                // Get the selected store and process names
                string storeName = ddlStore.SelectedItem.Text;
                string processName = ddlprocess.SelectedItem.Text;

                // Validate the store and process selection
                if (string.IsNullOrEmpty(storeName) || storeName == "Select Store" ||
                    string.IsNullOrEmpty(processName) || processName == "Select Process")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please select both Store and Process.";
                    return; // Stop further execution
                }

                // Prepare additional values for insertion
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string userStamp = lbusername.Text;
                string status1 = "OPEN";

                string newGRNo = GenerateNewGRNo(); // Ensure this method works as expected
                string attr1 = processName; // Example ATTR1, replace with actual data

               

                // Connect to the database and execute the query
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    con.Open();

                    // Step 1: Check if the part exists in the STOCK table
                    string checkStockQuery = "SELECT COUNT(*) FROM [dbo].[STOCK] WHERE PART_ID = @PART_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkStockQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@PART_ID", PART_NO.ToUpper());
                        int recordCount = (int)checkCmd.ExecuteScalar();

                        // Step 2: If the part exists, update the stock
                        if (recordCount > 0)
                        {
                            string updateStockQuery = @"
    UPDATE [dbo].[STOCK]
    SET QTY = QTY + @QTY, F_STATUS = 'NEW', F_USER_STAMP = @USERSTAMP, F_TIME_STAMP = @TIMESTAMP, 

    QTY_KG = CAST(ISNULL(CAST(NULLIF(QTY_KG, '') AS DECIMAL(18,2)), 0) + @QTYKGS AS VARCHAR(255))
    WHERE PART_ID = @PART_ID";

                            using (SqlCommand updateCmd = new SqlCommand(updateStockQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@PART_ID", PART_NO.ToUpper());
                                updateCmd.Parameters.AddWithValue("@QTY", QTY);
                                updateCmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                                updateCmd.Parameters.AddWithValue("@TIMESTAMP", timestamp);
                                updateCmd.Parameters.AddWithValue("@QTYKGS", QTYINKGS); 

                                int rowsAffected = updateCmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Stock updated successfully.";
                                }
                                else
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "No stock updated.";
                                }
                            }
                        }
                        // Step 3: If the part does not exist, insert a new record
                        else
                        {
                            string insertStockQuery = @"
INSERT INTO [dbo].[STOCK]
           ([PART_ID], [QTY], [F_STATUS],  [F_USER_STAMP], [F_TIME_STAMP], [QTY_KG])
     VALUES
           (@PART_ID, @QTY, 'NEW',  @USERSTAMP, @TIMESTAMP, CAST(@QTYKGS AS VARCHAR(255)))";

                            using (SqlCommand insertCmd = new SqlCommand(insertStockQuery, con))
                            {
                                insertCmd.Parameters.AddWithValue("@PART_ID", PART_NO.ToUpper());
                                insertCmd.Parameters.AddWithValue("@QTY", QTY);
                               
                                insertCmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                                insertCmd.Parameters.AddWithValue("@TIMESTAMP", timestamp);
                                insertCmd.Parameters.AddWithValue("@QTYKGS", QTYINKGS); // Assuming QTY_KGS is the same as QTY for now

                                int rowsAffected = insertCmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Stock inserted successfully.";
                                }
                                else
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "No stock inserted.";
                                }
                            }
                        }
                    }

                    // Step 4: Now insert the data into the STORE_TRANSACTION table
                    string insertTransactionQuery = @"
INSERT INTO [dbo].[STORE_TRANSACTION]
           ([STORE_NAME], [PART_NO], [PART_NAME], [QTY], [TIMESTAMP], [USERSTAMP], [GR_NO], [BATCH_NO], [STATUS], [QTYKGS], [ATTR1],ATTR2)
     VALUES
           (@STORE_NAME, @PART_NO, @PART_NAME, @QTY, @TIMESTAMP, @USERSTAMP, @GR_NO, @BATCH_NO, @STATUS, @QTYKGS, @ATTR1,@ATTR2)";

                    using (SqlCommand insertCmd = new SqlCommand(insertTransactionQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue("@STORE_NAME", storeName);
                        insertCmd.Parameters.AddWithValue("@PART_NO", PART_NO.ToUpper());
                        insertCmd.Parameters.AddWithValue("@PART_NAME", PART_NAME.ToUpper());
                        insertCmd.Parameters.AddWithValue("@QTY", QTY);
                        insertCmd.Parameters.AddWithValue("@TIMESTAMP", timestamp);
                        insertCmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                        insertCmd.Parameters.AddWithValue("@GR_NO", newGRNo);
                        insertCmd.Parameters.AddWithValue("@BATCH_NO", BATCH_NO);
                        insertCmd.Parameters.AddWithValue("@STATUS", status1);
                        insertCmd.Parameters.AddWithValue("@QTYKGS", QTYINKGS); // Assuming QTY_KGS is the same as QTY for now
                        insertCmd.Parameters.AddWithValue("@ATTR1", attr1);
                        insertCmd.Parameters.AddWithValue("@ATTR2", "EXCEL");

                        int rowsAffectedTransaction = insertCmd.ExecuteNonQuery();
                        if (rowsAffectedTransaction > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Transaction data inserted successfully.";
                        }
                        else
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "No transaction data inserted.";
                        }
                    }
                }

                // Refresh or update the data grid (if needed)
                DetailGrid();
            }
            catch (Exception ex)
            {
                // Log error message
                Console.WriteLine("Error processing data: " + ex.Message);
                lbalert.Visible = true;
                lbalert.Text = "An error occurred while processing data: " + ex.Message;
            }
        }

        public string GenerateNewGRNo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    string query = @"
                SELECT TOP 1 GR_NO
                FROM STORE_TRANSACTION
                WHERE GR_NO LIKE 'S%' 
                ORDER BY GR_NO DESC"; 

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();

                        var result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            string lastGRNo = result.ToString();

                            string numericPart = lastGRNo.Substring(1);

                            int newNumber = int.Parse(numericPart) + 1;

                            string formattedNumber = newNumber.ToString("D9");

                            return "S" + formattedNumber;
                        }
                        else
                        {
                            return "S000000001";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine("Error generating GR_NO: " + ex.Message);
                return null;
            }
        }


        public void process()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select * from PROCESS_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlprocess.DataSource = dt2;
            ddlprocess.DataBind();
            con.Close();
        }
        private DataTable CreateTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PartNo");
            dt.Columns.Add("PartName");

            //dt.Columns.Add("Document");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Remark");

            return dt;
        }
       
        public void store()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("SELECT STORE_NAME FROM STORE", con);
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlStore.DataSource = dt2;
            ddlStore.DataTextField = "STORE_NAME";
            ddlStore.DataValueField = "STORE_NAME";
            ddlStore.DataBind();
            con.Close();
        }
        protected void Add_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)ViewState["GridData"];







            // Add new row
            DataRow dr = dt.NewRow();
           

            //dr["Document"] = hexValue; 
            //dr["Remark"] = txtremark.Text;

            dt.Rows.Add(dr);

            // Bind to GridView and update ViewState
            //GridView1.DataSource = dt;
            //GridView1.DataBind();
            ViewState["GridData"] = dt;

            // Clear input fields after adding
            //ddlPRType.SelectedIndex = 0;
            //txtremark.Text = string.Empty;




            //if (GridView1.Rows.Count > 0)
            //{
            //    btnSave.Visible = true;
            //}
            //else
            //{
            //    btnSave.Visible = false;
            //}
        }
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            //GridView1.EditIndex = -1;
            ////Detail_Grid();

            //if (GridView1.Rows.Count > 0)
            //{
            //    btnSave.Visible = true;
            //}
            //else
            //{
            //    btnSave.Visible = false;
            //}
        }
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            //btnSave.Visible = true;


            //if (ViewState["GridData"] is DataTable dt)
            //{
            //    // Get the row index being edited
            //    int rowIndex = e.RowIndex;

            //    // Get the GridViewRow
            //    GridViewRow row = GridView1.Rows[rowIndex];

            //    // Find the Quantity TextBox
            //    //TextBox txtQuantity = (TextBox)row.FindControl("TextBoxQuantity");
            //    System.Web.UI.WebControls.TextBox txtQuantity = (System.Web.UI.WebControls.TextBox)row.FindControl("TextBoxQuantity");

            //    if (txtQuantity != null && int.TryParse(txtQuantity.Text, out int updatedQuantity))
            //    {


            //        // Update the DataTable
            //        dt.Rows[rowIndex]["Quantity"] = updatedQuantity;


            //        // Reset edit mode
            //        GridView1.EditIndex = -1;

            //        // Save updated DataTable back to ViewState
            //        ViewState["GridData"] = dt;

            //        // Rebind the GridView to reflect changes
            //        Detail_Grid();
            //    }
            //    System.Web.UI.WebControls.TextBox txtRemark = (System.Web.UI.WebControls.TextBox)row.FindControl("TextBoxRemark");

            //    if (txtRemark != null && int.TryParse(txtRemark.Text, out int updatedremark))
            //    {


            //        // Update the DataTable
            //        dt.Rows[rowIndex]["Remark"] = updatedremark;


            //        // Reset edit mode
            //        GridView1.EditIndex = -1;

            //        // Save updated DataTable back to ViewState
            //        ViewState["GridData"] = dt;

            //        // Rebind the GridView to reflect changes
            //        Detail_Grid();
            //    }
            //}
        }


        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //if (ViewState["GridData"] is DataTable dt)
            //{
            //    // Delete the row from the DataTable
            //    dt.Rows[e.RowIndex].Delete();

            //    // Save updated DataTable back to ViewState
            //    ViewState["GridData"] = dt;

            //    // Rebind the GridView to reflect changes
            //    Detail_Grid();
            //}

            //if (GridView1.Rows.Count > 0)
            //{
            //    btnSave.Visible = true;
            //}
            //else
            //{
            //    btnSave.Visible = false;
            //}

        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            //Save.Visible = true;
            //GridView1.EditIndex = e.NewEditIndex;
            //Detail_Grid();
        }
        protected void clear_Click(object sender, EventArgs e)
        {

        }
        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
       
        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(" SELECT * FROM STORE_TRANSACTION WHERE STATUS = 'Open' AND ATTR2='EXCEL' ORDER BY ID DESC  ", con);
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
    }
}