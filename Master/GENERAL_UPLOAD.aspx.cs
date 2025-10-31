using OfficeOpenXml;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;

namespace IERP.Master
{
    public partial class GENERAL_UPLOAD : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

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
                string _suploadDirectory = "";

                if (FileUpload1.HasFile)
                {
                    string fileExtension = Path.GetExtension(FileUpload1.FileName).ToLower();

                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        _suploadDirectory = Server.MapPath("~/GENERALUpload/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }

                        _sfilePath = Path.Combine(_suploadDirectory, Path.GetFileName(FileUpload1.FileName));
                        FileUpload1.SaveAs(_sfilePath);

                        // Set the license context for EPPlus
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                        using (var package = new ExcelPackage(new FileInfo(_sfilePath)))
                        {
                            var worksheet = package.Workbook.Worksheets[0];
                            int rowCount = worksheet.Dimension.Rows;
                            int colCount = worksheet.Dimension.Columns;

                            // Read headers and create column mapping
                            Dictionary<string, int> columnMapping = new Dictionary<string, int>();
                            for (int col = 1; col <= colCount; col++)
                            {
                                string columnName = worksheet.Cells[1, col].Text.Trim();
                                if (!string.IsNullOrEmpty(columnName))
                                {
                                    columnMapping[columnName] = col;
                                }
                            }

                            // Expected columns
                            string[] expectedColumns = { "Part Type", "Material Type", "Part No", "Part Name", "Specification", "Description", "RM Wt", "Scrap Wt", "Stuff Qty", "Model", "UOM", "Yield QTY", "Basic", "HSN Code", "Unit", "Vendor Code", "Plant", "Plant1", "Gate No", "Gate No1", "Shop", "Shop1", "Shop Code", "Shop Code1", "Company id", "Sub Part No" };
                            List<string> allErrors = new List<string>();

                            // Validate column headers
                            foreach (string col in expectedColumns)
                            {
                                if (!columnMapping.ContainsKey(col))
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Missing column: {col} in Excel file. Please use the correct template.";
                                    return;
                                }
                            }

                            // Numeric columns to validate
                            string[] numericColumns = { "Stuff Qty", "Basic", "RM Wt", "Scrap Wt" };

                            for (int row = 2; row <= rowCount; row++)  // Start at row 2 (first row of data)
                            {
                                // Validate numeric columns
                                foreach (string column in numericColumns)
                                {
                                    string value = worksheet.Cells[row, columnMapping[column]].Text.Trim();

                                    // Check if the value is not empty before validating as numeric
                                    if (!string.IsNullOrEmpty(value) && !IsNumeric(value))
                                    {
                                        allErrors.Add($"Invalid data in {column} at row {row}: {value}. Only numbers allowed!");
                                    }
                                }

                                // Additional logic for other validations...
                            }
                            // Define mandatory fields per Part Type
                            var mandatoryFieldsByPartType = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
{
    { "RAW MATERIAL", new List<string> { "Material Type", "Part No", "Part Name", "Specification", "Description", "UOM", "HSN Code", "Company id", "Vendor Code", "RM Wt", "Scrap Wt" } },
    { "PART", new List<string> { "Material Type", "Part No", "Part Name", "Specification", "Description", "UOM", "HSN Code", "Company id", "Vendor Code", "Plant", "Gate No", "Shop", "Shop Code" } },
    { "SUBPART", new List<string> { "Material Type", "Part No", "Part Name", "Specification", "Description", "UOM", "HSN Code", "Company id", "Vendor Code", "RM Wt", "Scrap Wt", "Yield QTY" } },
    { "GENERAL", new List<string> { "Material Type", "Part No", "Part Name", "Specification", "Description", "UOM", "HSN Code", "Company id", "Vendor Code" } },
    { "CKD", new List<string> {  "Material Type", "Part No", "Part Name", "Specification", "Description", "UOM", "HSN Code", "Company id", "Vendor Code" } },
    { "SCRAP", new List<string> {  "Material Type", "Part No", "Part Name", "Specification", "Description", "UOM", "HSN Code", "Company id", "Vendor Code" } },
};
                            for (int row = 2; row <= rowCount; row++)
                            {
                                List<string> rowErrors = new List<string>();

                                // Read all cell values into a dictionary
                                var cellData = new Dictionary<string, string>();
                                foreach (var field in columnMapping.Keys)
                                {
                                    cellData[field] = worksheet.Cells[row, columnMapping[field]].Text.Trim();
                                }

                                string partType = cellData.ContainsKey("Part Type") ? cellData["Part Type"] : "";
                                string companyId = cellData.ContainsKey("Company id") ? cellData["Company id"] : "";

                                // Validate Part Type exists in defined rules
                                if (!mandatoryFieldsByPartType.ContainsKey(partType))
                                {
                                    rowErrors.Add($"Row {row}: Unknown Part Type '{partType}'.");
                                    allErrors.AddRange(rowErrors);
                                    continue;
                                }

                                // Individual validation per part type
                                switch (partType.ToUpper())
                                {
                                    case "RAW MATERIAL":
                                        if (string.IsNullOrWhiteSpace(cellData["Material Type"])) rowErrors.Add($"Row {row}: Material Type is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part No"])) rowErrors.Add($"Row {row}: Part No is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part Name"])) rowErrors.Add($"Row {row}: Part Name is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Specification"])) rowErrors.Add($"Row {row}: Specification is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Description"])) rowErrors.Add($"Row {row}: Description is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["UOM"])) rowErrors.Add($"Row {row}: UOM is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["HSN Code"])) rowErrors.Add($"Row {row}: HSN Code is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Company id"])) rowErrors.Add($"Row {row}: Company ID is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Vendor Code"])) rowErrors.Add($"Row {row}: Vendor Code is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["RM Wt"])) rowErrors.Add($"Row {row}: RM Wt is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Scrap Wt"])) rowErrors.Add($"Row {row}: Scrap Wt is missing.");
                                        break;

                                    case "PART":
                                        if (string.IsNullOrWhiteSpace(cellData["Material Type"])) rowErrors.Add($"Row {row}: Material Type is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part No"])) rowErrors.Add($"Row {row}: Part No is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part Name"])) rowErrors.Add($"Row {row}: Part Name is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Specification"])) rowErrors.Add($"Row {row}: Specification is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Description"])) rowErrors.Add($"Row {row}: Description is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["UOM"])) rowErrors.Add($"Row {row}: UOM is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["HSN Code"])) rowErrors.Add($"Row {row}: HSN Code is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Company id"])) rowErrors.Add($"Row {row}: Company ID is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Vendor Code"])) rowErrors.Add($"Row {row}: Vendor Code is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Plant"])) rowErrors.Add($"Row {row}: Plant is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Gate No"])) rowErrors.Add($"Row {row}: Gate No is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Shop"])) rowErrors.Add($"Row {row}: Shop is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Shop Code"])) rowErrors.Add($"Row {row}: Shop Code is missing.");
                                        break;

                                    case "SUBPART":
                                        if (string.IsNullOrWhiteSpace(cellData["Material Type"])) rowErrors.Add($"Row {row}: Material Type is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part No"])) rowErrors.Add($"Row {row}: Part No is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part Name"])) rowErrors.Add($"Row {row}: Part Name is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Specification"])) rowErrors.Add($"Row {row}: Specification is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Description"])) rowErrors.Add($"Row {row}: Description is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["UOM"])) rowErrors.Add($"Row {row}: UOM is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["HSN Code"])) rowErrors.Add($"Row {row}: HSN Code is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Company id"])) rowErrors.Add($"Row {row}: Company ID is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Vendor Code"])) rowErrors.Add($"Row {row}: Vendor Code is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["RM Wt"])) rowErrors.Add($"Row {row}: RM Wt is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Scrap Wt"])) rowErrors.Add($"Row {row}: Scrap Wt is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Yield QTY"])) rowErrors.Add($"Row {row}: Yield QTY is missing.");
                                        break;

                                    case "GENERAL":
                                    case "CKD":
                                    case "SCRAP":
                                        if (string.IsNullOrWhiteSpace(cellData["Material Type"])) rowErrors.Add($"Row {row}: Material Type is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part No"])) rowErrors.Add($"Row {row}: Part No is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Part Name"])) rowErrors.Add($"Row {row}: Part Name is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Specification"])) rowErrors.Add($"Row {row}: Specification is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Description"])) rowErrors.Add($"Row {row}: Description is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["UOM"])) rowErrors.Add($"Row {row}: UOM is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["HSN Code"])) rowErrors.Add($"Row {row}: HSN Code is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Company id"])) rowErrors.Add($"Row {row}: Company ID is missing.");
                                        if (string.IsNullOrWhiteSpace(cellData["Vendor Code"])) rowErrors.Add($"Row {row}: Vendor Code is missing.");
                                        break;
                                }

                                // Extra validation only if Company ID is H00001
                                if (companyId == "H00001")
                                {
                                    var companyFields = new[] { "Plant", "Plant1", "Gate No", "Gate No1", "Shop", "Shop1", "Shop Code", "Shop Code1" };
                                    foreach (var field in companyFields)
                                    {
                                        if (!cellData.ContainsKey(field) || string.IsNullOrWhiteSpace(cellData[field]))
                                        {
                                            rowErrors.Add($"Row {row}: {field} is mandatory for Company ID H00001.");
                                        }
                                    }
                                }
                                // Insert into database if valid
                                if (rowErrors.Count == 0)
                                {
                                    string materialType = cellData.ContainsKey("Material Type") ? cellData["Material Type"] : "";
                                    string partno = cellData.ContainsKey("Part No") ? cellData["Part No"] : "";
                                    string partname = cellData.ContainsKey("Part Name") ? cellData["Part Name"] : "";
                                    string specification = cellData.ContainsKey("Specification") ? cellData["Specification"] : "";
                                    string description = cellData.ContainsKey("Description") ? cellData["Description"] : "";
                                    string rmWt = cellData.ContainsKey("RM Wt") ? cellData["RM Wt"] : "";
                                    string scrapWt = cellData.ContainsKey("Scrap Wt") ? cellData["Scrap Wt"] : "";
                                    string stuffQty = cellData.ContainsKey("Stuff QTY") ? cellData["Stuff QTY"] : "";
                                    string model = cellData.ContainsKey("Model") ? cellData["Model"] : "";
                                    string uom = cellData.ContainsKey("UOM") ? cellData["UOM"] : "";
                                    string yieldQty = cellData.ContainsKey("Yield QTY") ? cellData["Yield QTY"] : "";
                                    string basic = cellData.ContainsKey("Basic") ? cellData["Basic"] : "";
                                    string hsnCode = cellData.ContainsKey("HSN Code") ? cellData["HSN Code"] : "";
                                    string unit = cellData.ContainsKey("Unit") ? cellData["Unit"] : "";
                                    string vendorCode = cellData.ContainsKey("Vendor Code") ? cellData["Vendor Code"] : "";
                                    string plant = cellData.ContainsKey("Plant") ? cellData["Plant"] : "";
                                    string plant1 = cellData.ContainsKey("Plant1") ? cellData["Plant1"] : "";
                                    string gateNo = cellData.ContainsKey("Gate No") ? cellData["Gate No"] : "";
                                    string gateNo1 = cellData.ContainsKey("Gate No1") ? cellData["Gate No1"] : "";
                                    string shop = cellData.ContainsKey("Shop") ? cellData["Shop"] : "";
                                    string shop1 = cellData.ContainsKey("Shop1") ? cellData["Shop1"] : "";
                                    string shopCode = cellData.ContainsKey("Shop Code") ? cellData["Shop Code"] : "";
                                    string shopCode1 = cellData.ContainsKey("Shop Code1") ? cellData["Shop Code1"] : "";
                                    string subPartNo = cellData.ContainsKey("Sub Part No") ? cellData["Sub Part No"] : "";

                                    InsertExcelDataToDatabase(partType, materialType, partno, partname, specification, description, rmWt, scrapWt, stuffQty, model, uom, yieldQty, basic, hsnCode, unit, vendorCode, plant, plant1, gateNo, gateNo1, shop, shop1, shopCode, shopCode1, companyId, subPartNo);
                                }
                                else
                                {
                                    allErrors.AddRange(rowErrors);
                                }
                                //// Final save or log error
                                //if (rowErrors.Count == 0)
                                //{
                                //    // Save to DB
                                //    InsertExcelDataToDatabase(
                                //        cellData["Part Type"], cellData["Material Type"], cellData["Part No"], cellData["Part Name"],
                                //        cellData["Specification"], cellData["Description"], cellData["RM Wt"], cellData["Scrap Wt"],
                                //        cellData["Stuff Qty"], cellData["Model"], cellData["UOM"], cellData["Yield QTY"], cellData["Basic"],
                                //        cellData["HSN Code"], cellData["Unit"], cellData["Vendor Code"], cellData["Plant"], cellData["Plant1"],
                                //        cellData["Gate No"], cellData["Gate No1"], cellData["Shop"], cellData["Shop1"], cellData["Shop Code"],
                                //        cellData["Shop Code1"], cellData["Company id"], cellData["Sub Part No"]
                                //    );
                                //}
                                //else
                                //{
                                //    allErrors.AddRange(rowErrors);
                                //}
                            }
                            // Process Excel data
                            //for (int row = 2; row <= rowCount; row++)  // Start at row 2 (first row of data)
                            //{
                            //    List<string> rowErrors = new List<string>();

                            //    // Read cell values
                            //    string partType = worksheet.Cells[row, columnMapping["Part Type"]].Text.Trim();
                            //    string materialType = worksheet.Cells[row, columnMapping["Material Type"]].Text.Trim();
                            //    string partno = worksheet.Cells[row, columnMapping["Part No"]].Text.Trim();
                            //    string partname = worksheet.Cells[row, columnMapping["Part Name"]].Text.Trim();
                            //    string specification = worksheet.Cells[row, columnMapping["Specification"]].Text.Trim();
                            //    string description = worksheet.Cells[row, columnMapping["Description"]].Text.Trim();
                            //    string rmWt = worksheet.Cells[row, columnMapping["RM Wt"]].Text.Trim();
                            //    string scrapWt = worksheet.Cells[row, columnMapping["Scrap Wt"]].Text.Trim();
                            //    string stuffQty = worksheet.Cells[row, columnMapping["Stuff Qty"]].Text.Trim();
                            //    string model = worksheet.Cells[row, columnMapping["Model"]].Text.Trim();
                            //    string uom = worksheet.Cells[row, columnMapping["UOM"]].Text.Trim();
                            //    string yieldQty = worksheet.Cells[row, columnMapping["Yield QTY"]].Text.Trim();
                            //    string basic = worksheet.Cells[row, columnMapping["Basic"]].Text.Trim();
                            //    string hsnCode = worksheet.Cells[row, columnMapping["HSN Code"]].Text.Trim();
                            //    string unit = worksheet.Cells[row, columnMapping["Unit"]].Text.Trim();
                            //    string vendorCode = worksheet.Cells[row, columnMapping["Vendor Code"]].Text.Trim();
                            //    string plant = worksheet.Cells[row, columnMapping["Plant"]].Text.Trim();
                            //    string plant1 = worksheet.Cells[row, columnMapping["Plant1"]].Text.Trim();
                            //    string gateNo = worksheet.Cells[row, columnMapping["Gate No"]].Text.Trim();
                            //    string gateNo1 = worksheet.Cells[row, columnMapping["Gate No1"]].Text.Trim();
                            //    string shop = worksheet.Cells[row, columnMapping["Shop"]].Text.Trim();
                            //    string shop1 = worksheet.Cells[row, columnMapping["Shop1"]].Text.Trim();
                            //    string shopCode = worksheet.Cells[row, columnMapping["Shop Code"]].Text.Trim();
                            //    string shopCode1 = worksheet.Cells[row, columnMapping["Shop Code1"]].Text.Trim();
                            //    string companyId = worksheet.Cells[row, columnMapping["Company id"]].Text.Trim();
                            //    string subPartNo = worksheet.Cells[row, columnMapping["Sub Part No"]].Text.Trim();

                            //    // Validate each value
                            //    if (string.IsNullOrWhiteSpace(partType)) rowErrors.Add($"Row {row}: Part Type is missing.");
                            //    if (string.IsNullOrWhiteSpace(materialType)) rowErrors.Add($"Row {row}: Material Type is missing.");
                            //    if (string.IsNullOrWhiteSpace(partno)) rowErrors.Add($"Row {row}: Part No is missing.");
                            //    if (string.IsNullOrWhiteSpace(partname)) rowErrors.Add($"Row {row}: Part Name is missing.");
                            //    if (string.IsNullOrWhiteSpace(specification)) rowErrors.Add($"Row {row}: Specification is missing.");
                            //    if (string.IsNullOrWhiteSpace(description)) rowErrors.Add($"Row {row}: Description is missing.");
                            //    if (string.IsNullOrWhiteSpace(rmWt)) rowErrors.Add($"Row {row}: RM Wt is missing.");
                            //    if (string.IsNullOrWhiteSpace(scrapWt)) rowErrors.Add($"Row {row}: Scrap Wt is missing.");
                            //    if (string.IsNullOrWhiteSpace(stuffQty)) rowErrors.Add($"Row {row}: Stuff Qty is missing.");
                            //    if (string.IsNullOrWhiteSpace(model)) rowErrors.Add($"Row {row}: Model is missing.");
                            //    if (string.IsNullOrWhiteSpace(uom)) rowErrors.Add($"Row {row}: UOM is missing.");
                            //    if (string.IsNullOrWhiteSpace(yieldQty)) rowErrors.Add($"Row {row}: Yield QTY is missing.");
                            //    if (string.IsNullOrWhiteSpace(basic)) rowErrors.Add($"Row {row}: Basic is missing.");
                            //    if (string.IsNullOrWhiteSpace(hsnCode)) rowErrors.Add($"Row {row}: HSN Code is missing.");
                            //    if (string.IsNullOrWhiteSpace(unit)) rowErrors.Add($"Row {row}: Unit is missing.");
                            //    if (string.IsNullOrWhiteSpace(vendorCode)) rowErrors.Add($"Row {row}: Vendor Code is missing.");
                            //    if (string.IsNullOrWhiteSpace(companyId)) rowErrors.Add($"Row {row}: Company ID is missing.");

                            //    if (companyId == "H00001")
                            //    {
                            //        if (string.IsNullOrWhiteSpace(plant)) rowErrors.Add($"Row {row}: Plant is missing.");
                            //        if (string.IsNullOrWhiteSpace(plant1)) rowErrors.Add($"Row {row}: Plant1 is missing.");
                            //        if (string.IsNullOrWhiteSpace(gateNo)) rowErrors.Add($"Row {row}: Gate No is missing.");
                            //        if (string.IsNullOrWhiteSpace(gateNo1)) rowErrors.Add($"Row {row}: Gate No1 is missing.");
                            //        if (string.IsNullOrWhiteSpace(shop)) rowErrors.Add($"Row {row}: Shop is missing.");
                            //        if (string.IsNullOrWhiteSpace(shop1)) rowErrors.Add($"Row {row}: Shop1 is missing.");
                            //        if (string.IsNullOrWhiteSpace(shopCode)) rowErrors.Add($"Row {row}: Shop Code is missing.");
                            //        if (string.IsNullOrWhiteSpace(shopCode1)) rowErrors.Add($"Row {row}: Shop Code1 is missing.");
                            //    }

                            //    // Insert into database if valid
                            //    if (rowErrors.Count == 0)
                            //    {
                            //        InsertExcelDataToDatabase(partType, materialType, partno, partname, specification, description, rmWt, scrapWt, stuffQty, model, uom, yieldQty, basic, hsnCode, unit, vendorCode, plant, plant1, gateNo, gateNo1, shop, shop1, shopCode, shopCode1, companyId, subPartNo);
                            //    }
                            //    else
                            //    {
                            //        allErrors.AddRange(rowErrors);
                            //    }
                            //}

                            // Display errors at the end
                            if (allErrors.Count > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = string.Join("<br/>", allErrors);
                            }
                            //else
                            //{
                            //    lbalert.Visible = false;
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
                lbalert.Text = "An error occurred: " + ex.Message;
            }
        }

        private bool IsNumeric(string value)
        {
            return decimal.TryParse(value, out _); // Supports integer & decimal numbers
        }
        public void InsertExcelDataToDatabase(string partType, string materialType, string partno, string partname, string specification, string description, string rmWt, string scrapWt, string stuffQty, string model, string uom, string yieldQty, string basic, string hsnCode, string unit, string vendorCode, string plant, string plant1, string gateNo, string gateNo1, string shop, string shop1, string shopCode, string shopCode1, string companyId, string subPartNo)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();  // Ensure the connection is opened before executing the command

                    // Check if the record already exists
                    string checkQuery = "SELECT COUNT(*) FROM PART_MASTER WHERE ACTIVATE_STATE = @activateState AND PART_NO = @partNo";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, conn))
                    {
                        checkCommand.Parameters.AddWithValue("@activateState", companyId);
                        checkCommand.Parameters.AddWithValue("@partNo", partno);

                        int existingRecords = (int)checkCommand.ExecuteScalar();
                        if (existingRecords > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "This Part No and Client ID already exist.";
                            return;
                            //// Show popup or message that the record already exists
                            //MessageBox.Show("This Part No and Activate State already exist.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            //return; // Exit the method to prevent insertion
                        }
                    }

                    // Proceed with the insert if the record doesn't exist
                    string query = "INSERT INTO PART_MASTER (PART_NAME, PART_ID, PART_NO, SPECIFICATION, BASIC, UOM, GATE_NO, CHAPTER_HEADING, DESCRIPTION, STUFF_QTY, SHOP, SHOP_CODE, UNIT, MODEL, ACTIVATE_STATE, vendor_code, type, plant, PLANT_, GATE_NO_, SHOP_CODE1, SHOP1, RM_WEIGHT, SCRAP_WEIGHT, YIELD_QUANTITY, MATERIAL_TYPE, SUB_PARTNO) " +
                                   "VALUES (@partName, @partId, @partNo, @specification, @basic, @uom, @gateNo, @chapterHeading, @description, @stuffQty, @shop, @shopCode, @unit, @model, @activateState, @vendorCode, @partType, @plant, @plant1, @gateNo1, @shopCode1, @shop1, @rmWeight, @scrapWeight, @yieldQty, @materialType, @subPartNo)";
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@partName", partname.ToUpper());
                        command.Parameters.AddWithValue("@partId", partno);
                        command.Parameters.AddWithValue("@partNo", partno);
                        command.Parameters.AddWithValue("@specification", specification.ToUpper());
                        command.Parameters.AddWithValue("@basic", basic);
                        command.Parameters.AddWithValue("@uom", uom.ToUpper());
                        command.Parameters.AddWithValue("@gateNo", gateNo);
                        command.Parameters.AddWithValue("@chapterHeading", hsnCode);
                        command.Parameters.AddWithValue("@description", description.ToUpper());
                        command.Parameters.AddWithValue("@stuffQty", stuffQty);
                        command.Parameters.AddWithValue("@shop", shop.ToUpper());
                        command.Parameters.AddWithValue("@shopCode", shopCode.ToUpper());
                        command.Parameters.AddWithValue("@unit", unit);
                        command.Parameters.AddWithValue("@model", model.ToUpper());
                        command.Parameters.AddWithValue("@activateState", companyId.ToUpper());
                        command.Parameters.AddWithValue("@vendorCode", vendorCode.ToUpper());
                        command.Parameters.AddWithValue("@partType", partType.ToUpper());
                        command.Parameters.AddWithValue("@plant", plant.ToUpper());
                        command.Parameters.AddWithValue("@plant1", plant1.ToUpper());
                        command.Parameters.AddWithValue("@gateNo1", gateNo1.ToUpper());
                        command.Parameters.AddWithValue("@shopCode1", shopCode1.ToUpper());
                        command.Parameters.AddWithValue("@shop1", shop1.ToUpper());
                        command.Parameters.AddWithValue("@rmWeight", rmWt);
                        command.Parameters.AddWithValue("@scrapWeight", scrapWt);
                        command.Parameters.AddWithValue("@yieldQty", yieldQty);
                        command.Parameters.AddWithValue("@materialType", materialType.ToUpper());
                        command.Parameters.AddWithValue("@subPartNo", subPartNo);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Inserted successfully.";
                        }
                        else
                        {
                            // Handle failure if needed
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Log the exception details
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    // Log general exceptions
                    Console.WriteLine("General Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();  // Always close the connection after use
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            lblval.Text = string.Empty;
            lbalert.Visible = false;
        }
        protected void Download_Click1(object sender, EventArgs e)
        {
            try
            {
                string fileName = "GeneralDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("CustomerDetails");

                    // Set headers
                    string[] headers = { "Part Type", "Material Type", "Part No", "Part Name", "Specification", "Description",
                "RM Wt", "Scrap Wt", "Stuff Qty", "Model", "UOM", "Yield QTY", "Basic", "HSN Code", "Unit",
                "Vendor Code", "Plant", "Plant1", "Gate No", "Gate No1", "Shop", "Shop1", "Shop Code",
                "Shop Code1", "Company id", "Sub Part No" };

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

        //protected void Download_Click1(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string fileName = "GeneralDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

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
        //            ws.Cells["F1"].Value = "Description";
        //            ws.Cells["G1"].Value = "RM Wt";
        //            ws.Cells["H1"].Value = "Scrap Wt";
        //            ws.Cells["I1"].Value = "Stuff Qty";
        //            ws.Cells["J1"].Value = "Model";
        //            ws.Cells["K1"].Value = "UOM";
        //            ws.Cells["L1"].Value = "Yield QTY";
        //            ws.Cells["M1"].Value = "Basic";
        //            ws.Cells["N1"].Value = "HSN Code";
        //            ws.Cells["O1"].Value = "Unit";
        //            ws.Cells["P1"].Value = "Vendor Code";
        //            ws.Cells["Q1"].Value = "Plant";
        //            ws.Cells["R1"].Value = "Plant1";
        //            ws.Cells["S1"].Value = "Gate No";
        //            ws.Cells["T1"].Value = "Gate No1";
        //            ws.Cells["U1"].Value = "Shop";
        //            ws.Cells["V1"].Value = "Shop1";
        //            ws.Cells["W1"].Value = "Shop Code";
        //            ws.Cells["X1"].Value = "Shop Code1";
        //            ws.Cells["Y1"].Value = "Company id";
        //            ws.Cells["Z1"].Value = "Sub Part No";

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