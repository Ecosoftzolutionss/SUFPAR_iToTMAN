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
using static iTextSharp.text.pdf.AcroFields;

namespace IERP.Master
{
    public partial class RM_UPLOAD : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        public static string _sConString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();

            //DetailGrid();
            lbalert.Visible = false;
            //lblalertpop.Visible = false;

            //btnClear_Click(sender, e);
            string accessRight;
            accessRight = userrights();
            if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            {
                Save.Visible = false;
            }
            else if ((accessRight == null) || (accessRight == ""))
            {

            }
           
            if (!IsPostBack)
            {
                BindPartNoName();
                company();
            }
        }
        public void company()
        {
            string query = "SELECT DISTINCT COMP_ID, COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "COMP_ID + ' | ' + COMP_NAME");

                    // Bind the concatenated string to the DropDownList
                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlcomidname.DataValueField = "COMP_ID";    // Use PART_ID as the value for each item in the dropdown
                    ddlcomidname.DataBind();

                    // Insert a default "Select" option at the top of the dropdown
                    ddlcomidname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Company", ""));

                 
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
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
                            string[] expectedColumns = { "Part Type", "Material Type", "Part No", "Part Name", "Specification", "Thickness", "Width", "Length", "Gravity", "UOM", "RM Weight", "HSN Code" };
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

                                string partType = worksheet.Cells[row, columnMapping["Part Type"]].Text.Trim();
                                string materialType = worksheet.Cells[row, columnMapping["Material Type"]].Text.Trim();
                                string partno = worksheet.Cells[row, columnMapping["Part No"]].Text.Trim();
                                string partname = worksheet.Cells[row, columnMapping["Part Name"]].Text.Trim();
                                string specification = worksheet.Cells[row, columnMapping["Specification"]].Text.Trim();
                                string thickness = worksheet.Cells[row, columnMapping["Thickness"]].Text.Trim();
                                string width = worksheet.Cells[row, columnMapping["Width"]].Text.Trim();
                                string length = worksheet.Cells[row, columnMapping["Length"]].Text.Trim();
                                string gravity = worksheet.Cells[row, columnMapping["Gravity"]].Text.Trim();
                                string uom = worksheet.Cells[row, columnMapping["UOM"]].Text.Trim();
                                string RMWeight = worksheet.Cells[row, columnMapping["RM Weight"]].Text.Trim();
                                string hsnCode = worksheet.Cells[row, columnMapping["HSN Code"]].Text.Trim();


                                // Validate each value
                                if (string.IsNullOrWhiteSpace(partType)) rowErrors.Add($"Row {row}: Part Type is missing.");
                                if (string.IsNullOrWhiteSpace(materialType)) rowErrors.Add($"Row {row}: Material Type is missing.");
                                if (string.IsNullOrWhiteSpace(partno)) rowErrors.Add($"Row {row}: Part No is missing.");
                                if (string.IsNullOrWhiteSpace(partname)) rowErrors.Add($"Row {row}: Part Name is missing.");
                                if (string.IsNullOrWhiteSpace(specification)) rowErrors.Add($"Row {row}: Specification is missing.");
                                if (string.IsNullOrWhiteSpace(thickness)) rowErrors.Add($"Row {row}: Thickness is missing.");
                                if (string.IsNullOrWhiteSpace(width)) rowErrors.Add($"Row {row}: Width is missing.");
                                if (string.IsNullOrWhiteSpace(length)) rowErrors.Add($"Row {row}: Length is missing.");
                                if (string.IsNullOrWhiteSpace(gravity)) rowErrors.Add($"Row {row}: Gravity is missing.");
                                if (string.IsNullOrWhiteSpace(uom)) rowErrors.Add($"Row {row}: UOM is missing.");
                                if (string.IsNullOrWhiteSpace(RMWeight)) rowErrors.Add($"Row {row}: RM Weight is missing.");
                                if (string.IsNullOrWhiteSpace(hsnCode)) rowErrors.Add($"Row {row}: Vendor Code is missing.");



                                // If no errors in this row, insert into database
                                if (rowErrors.Count == 0)
                                {
                                    InsertExcelDataToDatabase(partType, materialType, thickness, width, length, gravity, specification, uom, RMWeight, partno, partname, hsnCode);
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
        public void InsertExcelDataToDatabase(string partType, string materialType, string thickness, string width, string length, string gravity, string specification, string uom, string RMWeight, string partno, string partname, string hsnCode)
        {
            try
            {
                // Retrieve USER_STAMP and TIME_STAMP values
                string userStamp = Session["disname"].ToString();
                string timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");  // Format the timestamp if needed
                // Check if the combination of PART_NO and PART_TYPE already exists
                string checkQuery = @"SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @partno AND type = @partType";

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    // First, check if the record exists
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@partno", partno);
                        checkCmd.Parameters.AddWithValue("@partType", partType);

                        con.Open();
                        int existingRecordCount = (int)checkCmd.ExecuteScalar();
                        con.Close();

                        if (existingRecordCount > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "This Part No and Part Type already exist.";
                            return;
                            //// If a record with the same PART_NO and PART_TYPE exists, show validation message
                            //Console.WriteLine("Error: Part Number and Part Type combination already exists.");
                            //return; // Exit the method without inserting
                        }
                    }

                    // If no existing record, proceed with inserting the new data
                    string query = @"INSERT INTO PART_MASTER (PART_ID, PART_NO, PART_NAME, DESCRIPTION, type, MATERIAL_TYPE, SPECIFICATION, UOM, THICKNESS, WIDTH, RM_WEIGHT, LENGTH, GEN,CHAPTER_HEADING,USER_STAMP, TIME_STAMP) 
                             VALUES (@partno, @partno, @partname, @partname, @PartType, @MaterialType, @Specification, @UOM, @Thickness, @Width, @RMWeight, @Length, @Gravity,@hsnCode,@UserStamp, @TimeStamp)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PartType", partType.ToUpper());
                        cmd.Parameters.AddWithValue("@MaterialType", materialType.ToUpper());
                        cmd.Parameters.AddWithValue("@Specification", specification.ToUpper());
                        cmd.Parameters.AddWithValue("@partno", partno);
                        cmd.Parameters.AddWithValue("@UOM", uom.ToUpper());
                        cmd.Parameters.AddWithValue("@partname", partname.ToUpper());
                        cmd.Parameters.AddWithValue("@RMWeight", RMWeight);

                        // Ensure numeric values are valid before inserting
                        cmd.Parameters.AddWithValue("@Thickness", thickness);
                        cmd.Parameters.AddWithValue("@Width", width);
                        cmd.Parameters.AddWithValue("@Length", length);
                        cmd.Parameters.AddWithValue("@Gravity", gravity);
                        cmd.Parameters.AddWithValue("@hsnCode", hsnCode);
                        // Insert USER_STAMP and TIME_STAMP
                        cmd.Parameters.AddWithValue("@UserStamp", userStamp);
                        cmd.Parameters.AddWithValue("@TimeStamp", timeStamp);
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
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

        //public void InsertExcelDataToDatabase(string partType, string materialType, string thickness, string width, string length, string gravity, string specification, string uom, string RMWeight, string partno, string partname)
        //{
        //    try
        //    {
        //        string query = @"INSERT INTO PART_MASTER (PART_ID, PART_NO,PART_NAME,DESCRIPTION,type,MATERIAL_TYPE, SPECIFICATION, UOM,THICKNESS, WIDTH, RM_WEIGHT, LENGTH, GEN) 
        //                 VALUES (@partno, @partno, @partname,  @partname, @PartType, @MaterialType, @Specification,@UOM,@Thickness, @Width, @RMWeight, @Length, @Gravity)";

        //        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //        {
        //            using (SqlCommand cmd = new SqlCommand(query, con))
        //            {
        //                cmd.Parameters.AddWithValue("@PartType", partType);
        //                cmd.Parameters.AddWithValue("@MaterialType", materialType);
        //                cmd.Parameters.AddWithValue("@Specification", specification);
        //                cmd.Parameters.AddWithValue("@partno", partno);
        //                cmd.Parameters.AddWithValue("@UOM", uom);
        //                cmd.Parameters.AddWithValue("@partname", partname);
        //                cmd.Parameters.AddWithValue("@RMWeight", RMWeight);

        //                // Ensure numeric values are valid before inserting
        //                cmd.Parameters.AddWithValue("@Thickness",thickness);
        //                cmd.Parameters.AddWithValue("@Width",width);
        //                cmd.Parameters.AddWithValue("@Length", length);
        //                cmd.Parameters.AddWithValue("@Gravity", gravity);


        //                con.Open();
        //                int rowsAffected = cmd.ExecuteNonQuery();
        //                con.Close();

        //                if (rowsAffected > 0)
        //                {
        //                    // Log success if needed
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log error message
        //        Console.WriteLine("Error inserting data: " + ex.Message);
        //    }
        //}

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

        protected void Download_Click1(object sender, EventArgs e)
        {
            try
            {
                string fileName = "RawMaterialDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("CustomerDetails");

                    // Set headers
                    string[] headers = { "Part Type", "Material Type", "Part No", "Part Name", "Specification", "Thickness",
                "Width", "Length", "Gravity", "UOM", "RM Weight","HSN Code" };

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
        private void BindPartNoName()
        {
            string query = "SELECT  ID,PART_ID, PART_NAME FROM PART_MASTER WHERE PART_ID IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "CONVERT(ID, 'System.String') + ' | ' + PART_ID + ' | ' + PART_NAME");

                    // Bind the concatenated string to the DropDownList
                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlPartNoName.DataValueField = "PART_ID";
                    //ddlPartNoName.DataValueField = "PART_NAME";
                    ddlPartNoName.DataBind();
                    // Insert a default "Select" option at the top of the dropdown
                    ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string[] str = ddlPartNoName.SelectedItem.ToString().Split('|');
            string ID = str[0].Trim();
            string PartNo = str[1].Trim();
            string PartName = str[2].Trim();



            string[] str1 = ddlcomidname.SelectedItem.ToString().Split('|');
            string COMID = str1[0].Trim();
            string COMPNAME = str1[1].Trim();

            string userStamp = Session["disname"].ToString();
            string timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");  // Format the timestamp if needed


            string updqry = "UPDATE PART_MASTER SET ACTIVATE_STATE = @comid,vendor_code = @comid,USER_STAMP=@user,TIME_STAMP=@time WHERE PART_ID = @PartNo AND ID=@id ";
            using (SqlConnection _con = new SqlConnection(connectionString))
            {
                using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                {
                    _cmd.Parameters.AddWithValue("@PartNo", PartNo);
                    _cmd.Parameters.AddWithValue("@id", ID);
                    _cmd.Parameters.AddWithValue("@comid", COMID);
                    _cmd.Parameters.AddWithValue("@user", userStamp);
                    _cmd.Parameters.AddWithValue("@time", timeStamp);
                    _con.Open();
                    _cmd.ExecuteNonQuery();
                    _con.Close();
                }
                lbalert.Visible = true;
                lbalert.Text = "Company Id is updated successfully.";

                if (ddlPartNoName.Items.Count > 0)
                    ddlPartNoName.SelectedIndex = 0; 
                if (ddlcomidname.Items.Count > 0)
                    ddlcomidname.SelectedIndex = 0; 

            }

        }

        //protected void Download_Click1(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string fileName = "RawMaterialDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

        //        using (ExcelPackage package = new ExcelPackage())
        //        {
        //            var ws = package.Workbook.Worksheets.Add("CustomerDetails");

        //            // Set headers
        //            ws.Cells["A1"].Value = "Part Type";
        //            ws.Cells["B1"].Value = "Material Type";
        //            ws.Cells["C1"].Value = "Part No";
        //            ws.Cells["D1"].Value = "Part Name";
        //            ws.Cells["E1"].Value = "Specification";
        //            ws.Cells["F1"].Value = "Thickness";
        //            ws.Cells["G1"].Value = "Width";
        //            ws.Cells["H1"].Value = "Length";
        //            ws.Cells["I1"].Value = "Gravity";
        //            ws.Cells["J1"].Value = "UOM";
        //            ws.Cells["K1"].Value = "RM Weight";

        //            // Prepare the response for download
        //            var excelData = package.GetAsByteArray();
        //            Response.Clear();
        //            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
        //            Response.BinaryWrite(excelData);

        //            // Use CompleteRequest instead of Response.End
        //            HttpContext.Current.ApplicationInstance.CompleteRequest();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.LogErrors(ex);
        //    }
        //}

    }
}