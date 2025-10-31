using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace IERP.Master
{
    public partial class VENDOR_BLANKMASTER : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            DetailGrid();
            //DetailGrid();
            lbalert.Visible = false;
            //lblalertpop.Visible = false;

            //btnClear_Click(sender, e);
            string accessRight;
            accessRight = userrights();
            if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            {
                //Save.Visible = false;
            }
            else if ((accessRight == null) || (accessRight == ""))
            {

            }
            //Save.Visible = false;
        }
        protected void delete_Command(object sender, CommandEventArgs e)
        {
            string accessRight;
            accessRight = userrights();
            if (accessRight == "2" || accessRight == "5" || accessRight == "6" || accessRight == "0")
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Delete!";
                DetailGrid();
                return;
            }
            else
            {
                int i = Convert.ToInt32(e.CommandArgument);
                con.Open();
                SqlCommand cmd = new SqlCommand("delete from VENDOR_BLANK_MASTER where ID = '" + i + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = Alerts.deleted;
                DetailGrid();
            }


        }
        protected string userrights()
        {
            con.Open();
            string qry = "SELECT * FROM USER_MASTER where [USER_ID]='" + Session["id"] + "' ";
            SqlDataReader rdr = Utilities.executeQuery(qry);
            string userrights = null;
            string accessRight = null;
            if (rdr.Read())
            {
                userrights = rdr["WEBPRIVILEGE"].ToString();
                string[] privilege = userrights.Split(',');
                accessRight = privilege[5];
            }
            rdr.Close();
            con.Close();
            return accessRight;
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
                        _suploadDirectory = Server.MapPath("~/VENDORBLANKMASTER/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }
                        _sfilePath = Server.MapPath("~/VENDORBLANKMASTER/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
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
                            string[] expectedColumns = {
                                                            "SubPartNo",
                                                            "RmPartNo",
                                                            "PartWtKg",
                                                            "PerBlkWtKg_InclRmScrap",
                                                            "SpecificGravity",
                                                            "Spec",
                                                            "THICKNESS",
                                                            "RmSizeW",
                                                            "RmSizeL",
                                                            "RmSizeP",
                                                            "BlankSizeW",
                                                            "BlankSizeL",
                                                            "Cavity",
                                                            "YieldPerSheet",
                                                            "PerSheetWtKg",
                                                            "PerBlkWtKg"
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

                                string subPartNo = worksheet.Cells[row, columnMapping["SubPartNo"]].Text.Trim();
                                string rmPartNo = worksheet.Cells[row, columnMapping["RmPartNo"]].Text.Trim();
                                string partWtKg = worksheet.Cells[row, columnMapping["PartWtKg"]].Text.Trim();
                                string perBlkWtKgInclRmScrap = worksheet.Cells[row, columnMapping["PerBlkWtKg_InclRmScrap"]].Text.Trim();
                                string specificGravity = worksheet.Cells[row, columnMapping["SpecificGravity"]].Text.Trim();
                                string spec = worksheet.Cells[row, columnMapping["Spec"]].Text.Trim();
                                string thickness = worksheet.Cells[row, columnMapping["THICKNESS"]].Text.Trim();
                                string rmSizeW = worksheet.Cells[row, columnMapping["RmSizeW"]].Text.Trim();
                                string rmSizeL = worksheet.Cells[row, columnMapping["RmSizeL"]].Text.Trim();
                                string rmSizeP = worksheet.Cells[row, columnMapping["RmSizeP"]].Text.Trim();
                                string blankSizeW = worksheet.Cells[row, columnMapping["BlankSizeW"]].Text.Trim();
                                string blankSizeL = worksheet.Cells[row, columnMapping["BlankSizeL"]].Text.Trim();
                                string cavity = worksheet.Cells[row, columnMapping["Cavity"]].Text.Trim();
                                string yieldPerSheet = worksheet.Cells[row, columnMapping["YieldPerSheet"]].Text.Trim();
                                string perSheetWtKg = worksheet.Cells[row, columnMapping["PerSheetWtKg"]].Text.Trim();
                                string perBlkWtKg = worksheet.Cells[row, columnMapping["PerBlkWtKg"]].Text.Trim();



                                // Validate each value
                                if (string.IsNullOrWhiteSpace(subPartNo)) rowErrors.Add($"Row {row}: SubPartNo is missing.");
                                if (string.IsNullOrWhiteSpace(rmPartNo)) rowErrors.Add($"Row {row}: RmPartNo is missing.");
                                if (string.IsNullOrWhiteSpace(partWtKg)) rowErrors.Add($"Row {row}: PartWtKg is missing.");
                                if (string.IsNullOrWhiteSpace(perBlkWtKgInclRmScrap)) rowErrors.Add($"Row {row}: PerBlkWtKg_InclRmScrap is missing.");
                                if (string.IsNullOrWhiteSpace(specificGravity)) rowErrors.Add($"Row {row}: SpecificGravity is missing.");
                                if (string.IsNullOrWhiteSpace(spec)) rowErrors.Add($"Row {row}: Spec is missing.");
                                if (string.IsNullOrWhiteSpace(thickness)) rowErrors.Add($"Row {row}: THICKNESS is missing.");
                                if (string.IsNullOrWhiteSpace(rmSizeW)) rowErrors.Add($"Row {row}: RmSizeW is missing.");
                                if (string.IsNullOrWhiteSpace(rmSizeL)) rowErrors.Add($"Row {row}: RmSizeL is missing.");
                                if (string.IsNullOrWhiteSpace(rmSizeP)) rowErrors.Add($"Row {row}: RmSizeP is missing.");
                                if (string.IsNullOrWhiteSpace(blankSizeW)) rowErrors.Add($"Row {row}: BlankSizeW is missing.");
                                if (string.IsNullOrWhiteSpace(blankSizeL)) rowErrors.Add($"Row {row}: BlankSizeL is missing.");
                                if (string.IsNullOrWhiteSpace(cavity)) rowErrors.Add($"Row {row}: Cavity is missing.");
                                if (string.IsNullOrWhiteSpace(yieldPerSheet)) rowErrors.Add($"Row {row}: YieldPerSheet is missing.");
                                if (string.IsNullOrWhiteSpace(perSheetWtKg)) rowErrors.Add($"Row {row}: PerSheetWtKg is missing.");
                                if (string.IsNullOrWhiteSpace(perBlkWtKg)) rowErrors.Add($"Row {row}: PerBlkWtKg is missing.");




                                // If no errors in this row, insert into database
                                if (rowErrors.Count == 0)
                                {
                                    InsertExcelDataToDatabase(
                                        subPartNo,          
                                        rmPartNo,          
                                        partWtKg,          
                                        perBlkWtKgInclRmScrap, 
                                        specificGravity,    
                                        spec,               
                                        thickness,       
                                        rmSizeW,            
                                        rmSizeL,           
                                        rmSizeP,           
                                        blankSizeW,       
                                        blankSizeL,        
                                        cavity,        
                                        yieldPerSheet,      
                                        perSheetWtKg,      
                                        perBlkWtKg          
                                    );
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
                                //lbalert.Visible = true;
                                //lbalert.Text = "Excel File Uploaded Successfully!";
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
        public void InsertExcelDataToDatabase(
                     string subPartNo,
                     string rmPartNo,
                     string partWtKg,
                     string perBlkWtKgInclRmScrap,
                     string specificGravity,
                     string spec,
                     string thickness,
                     string rmSizeW,
                     string rmSizeL,
                     string rmSizeP,
                     string blankSizeW,
                     string blankSizeL,
                     string cavity,
                     string yieldPerSheet,
                     string perSheetWtKg,
                     string perBlkWtKg)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    // First, check if the combination of SubPartNo and RmPartNo already exists
                    string checkQuery = @"
        SELECT COUNT(*) 
        FROM VENDOR_BLANK_MASTER 
        WHERE SubPartNo = @SubPartNo 
        AND RmPartNo = @RmPartNo";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@SubPartNo", subPartNo.ToUpper());
                        checkCmd.Parameters.AddWithValue("@RmPartNo", rmPartNo.ToUpper());

                        con.Open();
                        int existingRecordCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                        con.Close();

                        if (existingRecordCount > 0)
                        {
                            // Record already exists - Perform the update instead of insert
                            string updateQuery = @"
                UPDATE VENDOR_BLANK_MASTER
                SET 
                    PartWtKg = @PartWtKg,
                    PerBlkWtKg_InclRmScrap = @PerBlkWtKg_InclRmScrap,
                    SpecificGravity = @SpecificGravity,
                    Spec = @Spec,
                    THICKNESS = @Thickness,
                    RmSizeW = @RmSizeW,
                    RmSizeL = @RmSizeL,
                    RmSizeP = @RmSizeP,
                    BlankSizeW = @BlankSizeW,
                    BlankSizeL = @BlankSizeL,
                    Cavity = @Cavity,
                    YieldPerSheet = @YieldPerSheet,
                    PerSheetWtKg = @PerSheetWtKg,
                    PerBlkWtKg = @PerBlkWtKg
                WHERE 
                    SubPartNo = @SubPartNo 
                    AND RmPartNo = @RmPartNo";

                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@SubPartNo", subPartNo.ToUpper());
                                updateCmd.Parameters.AddWithValue("@RmPartNo", rmPartNo.ToUpper());
                                updateCmd.Parameters.AddWithValue("@PartWtKg", partWtKg);
                                updateCmd.Parameters.AddWithValue("@PerBlkWtKg_InclRmScrap", perBlkWtKgInclRmScrap);
                                updateCmd.Parameters.AddWithValue("@SpecificGravity", specificGravity);
                                updateCmd.Parameters.AddWithValue("@Spec", spec.ToUpper());
                                updateCmd.Parameters.AddWithValue("@Thickness", thickness);
                                updateCmd.Parameters.AddWithValue("@RmSizeW", rmSizeW);
                                updateCmd.Parameters.AddWithValue("@RmSizeL", rmSizeL);
                                updateCmd.Parameters.AddWithValue("@RmSizeP", rmSizeP);
                                updateCmd.Parameters.AddWithValue("@BlankSizeW", blankSizeW);
                                updateCmd.Parameters.AddWithValue("@BlankSizeL", blankSizeL);
                                updateCmd.Parameters.AddWithValue("@Cavity", cavity);
                                updateCmd.Parameters.AddWithValue("@YieldPerSheet", yieldPerSheet);
                                updateCmd.Parameters.AddWithValue("@PerSheetWtKg", perSheetWtKg);
                                updateCmd.Parameters.AddWithValue("@PerBlkWtKg", perBlkWtKg);

                                con.Open();
                                int rowsAffected = updateCmd.ExecuteNonQuery();
                                con.Close();

                                if (rowsAffected > 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Data updated successfully.";
                                }
                                else
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "No data updated.";
                                }
                            }
                        }
                        else
                        {
                            // If no existing record, proceed with the insert
                            string insertQuery = @"
                INSERT INTO VENDOR_BLANK_MASTER (
                    SubPartNo, RmPartNo, PartWtKg, PerBlkWtKg_InclRmScrap, SpecificGravity, Spec, 
                    THICKNESS, RmSizeW, RmSizeL, RmSizeP, BlankSizeW, BlankSizeL, Cavity, YieldPerSheet, 
                    PerSheetWtKg, PerBlkWtKg
                ) 
                VALUES (
                    @SubPartNo, @RmPartNo, @PartWtKg, @PerBlkWtKg_InclRmScrap, @SpecificGravity, @Spec, 
                    @Thickness, @RmSizeW, @RmSizeL, @RmSizeP, @BlankSizeW, @BlankSizeL, @Cavity, @YieldPerSheet, 
                    @PerSheetWtKg, @PerBlkWtKg
                )";

                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                            {
                                insertCmd.Parameters.AddWithValue("@SubPartNo", subPartNo.ToUpper());
                                insertCmd.Parameters.AddWithValue("@RmPartNo", rmPartNo.ToUpper());
                                insertCmd.Parameters.AddWithValue("@PartWtKg", partWtKg);
                                insertCmd.Parameters.AddWithValue("@PerBlkWtKg_InclRmScrap", perBlkWtKgInclRmScrap);
                                insertCmd.Parameters.AddWithValue("@SpecificGravity", specificGravity);
                                insertCmd.Parameters.AddWithValue("@Spec", spec.ToUpper());
                                insertCmd.Parameters.AddWithValue("@Thickness", thickness);
                                insertCmd.Parameters.AddWithValue("@RmSizeW", rmSizeW);
                                insertCmd.Parameters.AddWithValue("@RmSizeL", rmSizeL);
                                insertCmd.Parameters.AddWithValue("@RmSizeP", rmSizeP);
                                insertCmd.Parameters.AddWithValue("@BlankSizeW", blankSizeW);
                                insertCmd.Parameters.AddWithValue("@BlankSizeL", blankSizeL);
                                insertCmd.Parameters.AddWithValue("@Cavity", cavity);
                                insertCmd.Parameters.AddWithValue("@YieldPerSheet", yieldPerSheet);
                                insertCmd.Parameters.AddWithValue("@PerSheetWtKg", perSheetWtKg);
                                insertCmd.Parameters.AddWithValue("@PerBlkWtKg", perBlkWtKg);

                                con.Open();
                                int rowsAffected = insertCmd.ExecuteNonQuery();
                                con.Close();

                                if (rowsAffected > 0)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Data inserted successfully.";
                                }
                            }
                        }
                    }
                }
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


        private void ExecuteNonQuery(string query, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))

            using (SqlCommand command = new SqlCommand(query, con))
            {
                command.Parameters.AddRange(parameters);
                con.Open();
                command.ExecuteNonQuery();
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            lblval.Text = string.Empty;
            lbalert.Visible = false;
        }


        // Check if record exists in the database
        private bool CheckExists(string query, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    con.Open();
                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From VENDOR_BLANK_MASTER", con);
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


        protected void Download_Click1(object sender, EventArgs e)
        {
            try
            {
                string fileName = "Vendor_Blank_Master_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("CustomerDetails");

                    // Set headers
                    string[] headers = {
    "SubPartNo", "RmPartNo", "PartWtKg", "PerBlkWtKg_InclRmScrap", "SpecificGravity", "Spec",
    "THICKNESS", "RmSizeW", "RmSizeL", "RmSizeP", "BlankSizeW", "BlankSizeL",
    "Cavity", "YieldPerSheet", "PerSheetWtKg", "PerBlkWtKg"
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

        protected void Unnamed_Command(object sender, CommandEventArgs e)
        {
            //string accessRight;
            //accessRight = userrights();
            //if (accessRight == "2" || accessRight == "5" || accessRight == "6" || accessRight == "0")
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "You dont have permission to Delete!";
            //    DetailGrid();
            //    return;
            //}
            //else
            //{
                int i = Convert.ToInt32(e.CommandArgument);
                con.Open();
                SqlCommand cmd = new SqlCommand("delete from VENDOR_BLANK_MASTER where ID = '" + i + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = Alerts.deleted;
                DetailGrid();
            //}

        }
    }
}