using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls.Primitives;
using System.Xml.Linq;
using OfficeOpenXml;

namespace IERP
{
    public partial class PRICE_MASTER : System.Web.UI.Page
    {
        private string[] privileges;

        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
            DetailGrid();
            lbalert.Visible = false;
            lblalertpop.Visible = false;

            LoadPartNo();
            LoadDeliveryCompanyID();

            //btnClear_Click(sender, e);
            //string accessRight;
            //accessRight = userrights();
            //if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            //{
            //    Save.Visible = false;


            //}
            //else if ((accessRight == null) || (accessRight == ""))
            //{

            //}
            if (!IsPostBack)
            {
                //Session["PartData"] = null;
                //{
                //    DataTable dt = Session["PartData"] as DataTable;
                //    BindGridView(dt);
                //}

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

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

        private void SetVisibility(string[] arr)
        {
            if (arr.Length < 100)
            {
                //Response.Write("Invalid privilege array length: " + arr.Length);
                return;
            }


            string permission = arr[33];

            System.Diagnostics.Debug.WriteLine("arr[37]: " + arr[37]);
            if (permission == "2")
            {
                Save.Visible = true;

            }
            else
            {
                Save.Visible = false;

            }



        }
        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the USER_ID from the DataKey

                string userId = Session["id"]?.ToString();

                // Fetch privileges for the user
                string[] privileges = GetPrivileges7(userId);

                if (privileges.Length < 100)
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid privilege array length for USER_ID {userId}: {privileges.Length}");
                    return;
                }

                string permission1 = privileges[34]; // Assuming permission is at index 0
                string permission2 = privileges[35]; // Assuming permission is at index 0

                // Access the ACTION column (index 4)
                TableCell actionCell = e.Row.Cells[8];

                // Find all LinkButtons in the cell
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

                // Identify buttons by CommandName
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "ed");
                LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");


                // Set visibility based on permission
                if (editButton != null)
                {
                    editButton.Visible = permission1 == "3";
                }

                if (deleteButton != null)
                {
                    deleteButton.Visible = permission2 == "4";
                }

                // View button is always visible (adjust if needed)
            }
        }



        private void LoadPartNo()
        {
            if (!IsPostBack)
            {
                try
                {
                    string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER";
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
        private void LoadDeliveryCompanyID()
        {
            if (!IsPostBack)
            {
                try
                {
                    string query = "SELECT COMP_ID FROM CUSTOMER_MASTER"; // Your SQL query

                    using (SqlConnection con = new SqlConnection(connectionString)) // Ensure connectionString is correctly defined
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open(); // Open connection

                            // Execute the query and get the SqlDataReader
                            SqlDataReader rdr = cmd.ExecuteReader();

                            // Clear existing items before binding new data
                            ddldeliverycompid.Items.Clear();

                            // Insert the default "Select ID" option at the top of the list
                            ddldeliverycompid.Items.Insert(0, new ListItem("Select ID", ""));

                            // Check if there are rows returned by the query
                            if (rdr.HasRows)
                            {
                                // Bind data from the SqlDataReader to the DropDownList
                                ddldeliverycompid.DataSource = rdr;
                                ddldeliverycompid.DataTextField = "COMP_ID"; // Field for displaying text in dropdown
                                ddldeliverycompid.DataValueField = "COMP_ID"; // Field for value (used for SelectedValue)
                                ddldeliverycompid.DataBind(); // Bind data to the dropdown
                            }
                            else
                            {
                                ddldeliverycompid.Items.Insert(1, new ListItem("No Companies Available", ""));
                            }

                            // Close the reader after binding the data
                            rdr.Close();
                        }
                    }
                }

                catch (Exception ex)
                {
                    // Log any errors that occur
                    Utilities.LogErrors(ex);
                    lbalert.Visible = true;
                    lbalert.Text = "An error occurred while loading the delivery company list.";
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

        private void DetailGrid()
        {
            //con.Open();
            ////SqlCommand cmd = new SqlCommand(" SELECT ID,COMPANY_ID,PART_NO,(select PART_NAME from PART_MASTER where PART_NO=PART_NO) as Description,PRICE, FORMAT(TRY_CAST(EFFECTIVE_FROM AS DATE), 'dd/MM/yyyy') AS EFFECTIVE_FROM, FORMAT(TRY_CAST(EXPIRY_TO AS DATE), 'dd/MM/yyyy') AS EXPIRY_TO FROM PRICE_MASTER ORDER BY ID DESC; ", con);
            //SqlCommand cmd = new SqlCommand("SELECT PM.ID,PM.COMPANY_ID,PM.PART_NO,PMM.PART_NAME AS Description,PM.PRICE,FORMAT(TRY_CAST(PM.EFFECTIVE_FROM AS DATE), 'dd/MM/yyyy') AS EFFECTIVE_FROM,FORMAT(TRY_CAST(PM.EXPIRY_TO AS DATE), 'dd/MM/yyyy') AS EXPIRY_TO FROM PRICE_MASTER PM LEFT JOIN PART_MASTER PMM ON PMM.PART_ID = PM.PART_NO ORDER BY PM.ID DESC; ", con);

            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //System.Data.DataSet ds = new System.Data.DataSet();
            //da.Fill(ds);
            //con.Close();

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    GridDetail.DataSource = ds;
            //    GridDetail.DataBind();
            //    GridDetail.Visible = true;
            //}
            //else
            //{
            //    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
            //    GridDetail.DataSource = ds;
            //    GridDetail.DataBind();
            //    int columncount = GridDetail.Rows[0].Cells.Count;
            //    GridDetail.Rows[0].Cells.Clear();
            //    GridDetail.Rows[0].Cells.Add(new TableCell());
            //    GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
            //    GridDetail.Rows[0].Cells[0].Text = "No Records Found";
            //}
            //GridDetail.UseAccessibleHeader = true;
            //GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            con.Open();

            // Get session variables
            string department = Session["department"] != null ? Session["department"].ToString().ToUpper() : "";
            string division = Session["division"] != null ? Session["division"].ToString().ToUpper() : "";

            // Base SQL query
            string query = @"SELECT PM.ID, PM.COMPANY_ID, PM.PART_NO, PMM.PART_NAME AS Description, 
                    (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = PM.PART_NO) AS TYPE, 
                    PM.PRICE, 
                    FORMAT(TRY_CAST(PM.EFFECTIVE_FROM AS DATE), 'dd/MM/yyyy') AS EFFECTIVE_FROM, 
                    FORMAT(TRY_CAST(PM.EXPIRY_TO AS DATE), 'dd/MM/yyyy') AS EXPIRY_TO 
                    FROM PRICE_MASTER PM 
                    LEFT JOIN PART_MASTER PMM ON PMM.PART_ID = PM.PART_NO AND PM.COMPANY_ID = PMM.ACTIVATE_STATE";

            // Add WHERE clause based on department and division
            //if (department == "SALES")
            //{
            //    query += " WHERE (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = PM.PART_NO) = 'PART'";
            //}
            //else if (department == "PURCHASE" && division == "RM" || department == "MATERIAL" && division == "MATERIAL")
            //{
            //    query += " WHERE (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = PM.PART_NO) = 'RAW MATERIAL'";
            //}
            //else if (department == "SYSTEM")
            //{

            //}
            //else
            //{
            //    query += " WHERE (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = PM.PART_NO) NOT IN ('PART', 'RAW MATERIAL')";
            //}
            // No WHERE clause needed for department == "SYSTEM" (show all records)

            query += " ORDER BY PM.ID DESC;";

            SqlCommand cmd = new SqlCommand(query, con);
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


        protected void Save_Click(object sender, EventArgs e)
        {
            string _sfilePath = "";
            string _sfileExtension = "";
            string _suploadDirectory = "";



            if (FileUpload1.HasFile)
            {
                try
                {
                    //string filePath = Server.MapPath("~/Uploads/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
                    //FileUpload1.SaveAs(filePath);
                    //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    //DataTable dt = ReadExcel(filePath);                   
                    _sfileExtension = Path.GetExtension(FileUpload1.FileName);
                    if (_sfileExtension.Equals(".xls", StringComparison.OrdinalIgnoreCase) || _sfileExtension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        _suploadDirectory = Server.MapPath("~/PriceMaster/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }
                        _sfilePath = Server.MapPath("~/PriceMaster/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
                        FileUpload1.SaveAs(_sfilePath);
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                        //DataTable dt = new DataTable();
                        DataTable dt = ReadExcel(_sfilePath);

                        // Validate and insert data
                        ValidateAndInsertData(dt);
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Invalid file! Please upload an Excel file.";
                    }
                }
                catch (Exception ex)
                {
                    lblval.Text = "Error: " + ex.Message;
                }
            }
            //INSERT
            else
            {
                string companyId = ddldeliverycompid.SelectedValue;
                if (string.IsNullOrWhiteSpace(companyId) || companyId == "0")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Select a Company";
                    ddldeliverycompid.Focus();
                    return;
                }
                string part_No = ddlPartno_name.SelectedValue;
                if (string.IsNullOrWhiteSpace(part_No) || part_No == "0")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Select a part_No";
                    ddldeliverycompid.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt_price.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter Price ";
                    txt_price.Focus();
                    return;
                }

                string parttype = "";
                List<string> errors = new List<string>();
                //foreach (DataRow row in dt.Rows)
                //{




                // Split the string by '|'
                string[] parts = part_No.Split('|');

                // Get only the part number (first part)
                string partNo = parts[0];
                string price = txt_price.Text.ToString();
                string effectiveFrom = txt_eff_from.Text.ToString();
                string expiryTo = txt_exp_to.Text.ToString();

                con.Open();
                string query = "SELECT * FROM PART_MASTER WHERE PART_NO = @part";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@part", partNo);

                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    parttype = rdr["type"].ToString().Trim();
                }
                rdr.Close();
                con.Close();
                // Check for empty fields
                //if (parttype == "RAW MATERIAL")
                //{
                //    if (string.IsNullOrWhiteSpace(partNo) ||
                //   string.IsNullOrWhiteSpace(price) || string.IsNullOrWhiteSpace(effectiveFrom) ||
                //   string.IsNullOrWhiteSpace(expiryTo))
                //    {
                //        lbalert.Text = "All fields must be filled.";
                //    }
                //}
                //else
                //{

                if (string.IsNullOrWhiteSpace(companyId) || string.IsNullOrWhiteSpace(partNo) ||
                string.IsNullOrWhiteSpace(price) || string.IsNullOrWhiteSpace(effectiveFrom) ||
                string.IsNullOrWhiteSpace(expiryTo))
                {
                    lbalert.Text = "All fields must be filled.";
                    //errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: All fields must be filled.");
                    //continue;
                }
                //}

                if (!DateTime.TryParse(effectiveFrom, out DateTime effectiveDate))
                {
                    lbalert.Text = "Invalid date format for Effective From.";
                    //errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Invalid date format for Effective From.");
                    //continue;
                }

                if (!DateTime.TryParse(expiryTo, out DateTime expiryDate))
                {
                    lbalert.Text = "Invalid date format for Expiry To.";
                    //errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Invalid date format for Expiry To.");
                    //continue;
                }

                // Validate effectiveFrom and expiryTo
                if (effectiveDate == expiryDate)
                {
                    lbalert.Text = "Effective From and Expiry To should not be the same.";
                    //errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Effective From and Expiry To should not be the same.");
                    //continue;
                }

                if (effectiveDate > expiryDate)
                {
                    lbalert.Text = "Effective From should not be later than Expiry To.";
                    //errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Effective From should not be later than Expiry To.");
                    //continue;
                }


                //if (parttype != "RAW MATERIAL")
                //{
                // Verify COMPANY_ID in company_master
                if (!CheckExists("SELECT 1 FROM CUSTOMER_MASTER WHERE COMP_ID = @COMPANY_ID", new SqlParameter[] { new SqlParameter("@COMPANY_ID", companyId) }))
                {
                    lbalert.Text = "COMPANY_ID" + companyId + " not found.";
                    //errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: COMPANY_ID {companyId} not found.");
                    //continue;
                }
                //}

                // Verify PART_NO in part_master
                //if (!CheckExists("SELECT 1 FROM PART_MASTER WHERE PART_NO = @PART_NO", new SqlParameter[] { new SqlParameter("@PART_NO", partNo) }))
                //{
                //    lbalert.Text = "PART_NO " +partNo+" not found.";
                //    //errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: PART_NO {partNo} not found.");
                //    //continue;
                //}

                // Check if COMPANY_ID and PART_NO combination already exists in PRICE_MASTER
                //if (CheckExists("SELECT 1 FROM price_master WHERE COMPANY_ID = @COMPANY_ID AND PART_NO = @PART_NO", new SqlParameter[] {new SqlParameter("@COMPANY_ID", companyId),new SqlParameter("@PART_NO", partNo) }))
                //{
                //    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Combination of COMPANY_ID {companyId} and PART_NO {partNo} already exists in PRICE_MASTER.");
                //    continue;
                //}



                if (CheckExists("SELECT 1 FROM price_master WHERE COMPANY_ID = @COMPANY_ID AND PART_NO = @PART_NO",
        new SqlParameter[] { new SqlParameter("@COMPANY_ID", companyId), new SqlParameter("@PART_NO", partNo) }))
                {

                    //lbalert.Visible = true;
                    //lbalert.Text = "DATA ALREADY AVAILABLE";  // Set the alert message

                    //                // Update existing record
                    //    string updateQuery = @"
                    //            UPDATE price_master 
                    //            SET PRICE = @PRICE, 
                    //                EFFECTIVE_FROM = @EFFECTIVE_FROM, 
                    //                EXPIRY_TO = @EXPIRY_TO
                    //            WHERE COMPANY_ID = @COMPANY_ID 
                    //              AND PART_NO = @PART_NO";

                    //    string effectiveFromFormatted = effectiveDate.ToString("yyyy-MM-dd");
                    //    string expiryToFormatted = expiryDate.ToString("yyyy-MM-dd");
                    //    ExecuteNonQuery(updateQuery, new SqlParameter[]

                    //    {

                    //    new SqlParameter("@PRICE", price),
                    //    new SqlParameter("@EFFECTIVE_FROM", effectiveFromFormatted),
                    //    new SqlParameter("@EXPIRY_TO", expiryToFormatted),
                    //    new SqlParameter("@COMPANY_ID", companyId),
                    //    new SqlParameter("@PART_NO", partNo)
                    //    });
                    //    //  continue; // No error since we updated
                    //}

                    ValidateOldDate(companyId, partNo, effectiveDate, expiryDate);
                    InsertPriceMaster(companyId, partNo, price, effectiveFrom, expiryTo);
                }
                else
                {


                    // Insert into price_master
                    InsertPriceMaster(companyId, partNo, price, effectiveFrom, expiryTo);
                }
                // }

                if (errors.Count > 0)
                {
                    //lblMessage.Text = string.Join("<br/>", errors);
                    lblval.Text = string.Join("<br/>", errors);
                }
                else
                {
                    //lbalert.Visible = true;
                    //lbalert.Text = Alerts.Saved;
                }
            }
        }
        private DataTable ReadExcel(string filePath)
        {
            using (var package = new OfficeOpenXml.ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                DataTable dt = new DataTable();

                // Add columns from the header row
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    dt.Columns.Add(worksheet.Cells[1, col].Text);
                }

                // Add rows
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    DataRow dr = dt.NewRow();
                    for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                    {
                        dr[col - 1] = worksheet.Cells[row, col].Text;
                    }
                    dt.Rows.Add(dr);
                }
                return dt;
            }
        }
        private void ValidateAndInsertData(DataTable dt)
        {
            string parttype = "";
            List<string> errors = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                string companyId = row["Company Id"].ToString();
                string partNo = row["Part No"].ToString();
                string price = row["Price"].ToString();
                string effectiveFrom = row["Effective From"].ToString();
                string expiryTo = row["Expiry To"].ToString();

                con.Open();
                string query = "SELECT * FROM PART_MASTER WHERE PART_NO = @part";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@part", partNo);

                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    parttype = rdr["type"].ToString().Trim();
                }
                rdr.Close();
                con.Close();
                // Check for empty fields
                //if (parttype == "RAW MATERIAL")
                //{
                //    if (string.IsNullOrWhiteSpace(partNo) ||
                //   string.IsNullOrWhiteSpace(price) || string.IsNullOrWhiteSpace(effectiveFrom) ||
                //   string.IsNullOrWhiteSpace(expiryTo))
                //    {
                //        errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: All fields must be filled.");
                //        continue;
                //    }
                //}
                //else
                //{

                if (string.IsNullOrWhiteSpace(companyId) || string.IsNullOrWhiteSpace(partNo) ||
                string.IsNullOrWhiteSpace(price) || string.IsNullOrWhiteSpace(effectiveFrom) ||
                string.IsNullOrWhiteSpace(expiryTo))
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: All fields must be filled.");
                    continue;
                }
                //}

                if (!DateTime.TryParse(effectiveFrom, out DateTime effectiveDate))
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Invalid date format for Effective From.");
                    continue;
                }

                if (!DateTime.TryParse(expiryTo, out DateTime expiryDate))
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Invalid date format for Expiry To.");
                    continue;
                }

                // Validate effectiveFrom and expiryTo
                if (effectiveDate == expiryDate)
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Effective From and Expiry To should not be the same.");
                    continue;
                }

                if (effectiveDate > expiryDate)
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Effective From should not be later than Expiry To.");
                    continue;
                }


                //if (parttype != "RAW MATERIAL")
                //{
                // Verify COMPANY_ID in company_master
                if (!CheckExists("SELECT 1 FROM CUSTOMER_MASTER WHERE COMP_ID = @COMPANY_ID", new SqlParameter[] { new SqlParameter("@COMPANY_ID", companyId) }))
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: COMPANY_ID {companyId} not found.");
                    continue;
                }
                //}

                // Verify PART_NO in part_master
                if (!CheckExists("SELECT 1 FROM PART_MASTER WHERE PART_NO = @PART_NO", new SqlParameter[] { new SqlParameter("@PART_NO", partNo) }))
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: PART_NO {partNo} not found.");
                    continue;
                }

                // Check if COMPANY_ID and PART_NO combination already exists in PRICE_MASTER
                //if (CheckExists("SELECT 1 FROM price_master WHERE COMPANY_ID = @COMPANY_ID AND PART_NO = @PART_NO", new SqlParameter[] {new SqlParameter("@COMPANY_ID", companyId),new SqlParameter("@PART_NO", partNo) }))
                //{
                //    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Combination of COMPANY_ID {companyId} and PART_NO {partNo} already exists in PRICE_MASTER.");
                //    continue;
                //}



                if (CheckExists("SELECT 1 FROM price_master WHERE COMPANY_ID = @COMPANY_ID AND PART_NO = @PART_NO",
        new SqlParameter[] { new SqlParameter("@COMPANY_ID", companyId), new SqlParameter("@PART_NO", partNo) }))
                {
                    ValidateOldDate(companyId, partNo, effectiveDate, expiryDate);
                    InsertPriceMaster(companyId, partNo, price, effectiveFrom, expiryTo);
                    // Update existing record
                    //                string updateQuery = @"
                    //        UPDATE price_master 
                    //        SET PRICE = @PRICE, 
                    //            EFFECTIVE_FROM = @EFFECTIVE_FROM, 
                    //            EXPIRY_TO = @EXPIRY_TO
                    //        WHERE COMPANY_ID = @COMPANY_ID 
                    //          AND PART_NO = @PART_NO";

                    //                string effectiveFromFormatted = effectiveDate.ToString("yyyy-MM-dd");
                    //                string expiryToFormatted = expiryDate.ToString("yyyy-MM-dd");
                    //                ExecuteNonQuery(updateQuery, new SqlParameter[]

                    //                {

                    //new SqlParameter("@PRICE", price),
                    //new SqlParameter("@EFFECTIVE_FROM", effectiveFromFormatted),
                    //new SqlParameter("@EXPIRY_TO", expiryToFormatted),
                    //new SqlParameter("@COMPANY_ID", companyId),
                    //new SqlParameter("@PART_NO", partNo)
                    //                });
                    continue; // No error since we updated
                }
                else
                {
                    // Insert into price_master
                    InsertPriceMaster(companyId, partNo, price, effectiveFrom, expiryTo);
                }
            }

            if (errors.Count > 0)
            {
                //lblMessage.Text = string.Join("<br/>", errors);
                lblval.Text = string.Join("<br/>", errors);
            }
            //else
            //{
            //    lbalert.Visible = true;

            //    lbalert.Text = Alerts.Saved;
            //}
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
        public void ValidateOldDate(string companyId, string partNo, DateTime newEffectiveFrom, DateTime newExpiryTo)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query = "SELECT * FROM PRICE_MASTER WHERE COMPANY_ID = @COMPANY_ID AND PART_NO = @PART_NO ORDER BY EXPIRY_TO DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@COMPANY_ID", companyId);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            // ✅ After filling the DataTable, fetch the first row if exists
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                string compid = row["COMPANY_ID"].ToString();
                string partno = row["PART_NO"].ToString();
                decimal price = row["PRICE"] != DBNull.Value ? Convert.ToDecimal(row["PRICE"]) : 0;
                string oldfrom = row["EFFECTIVE_FROM"] != DBNull.Value ? Convert.ToDateTime(row["EFFECTIVE_FROM"]).ToString("yyyy-MM-dd") : "";
                string oldto = row["EXPIRY_TO"] != DBNull.Value ? Convert.ToDateTime(row["EXPIRY_TO"]).ToString("yyyy-MM-dd") : "";


                // STEP 3: ✅ Compare dates
                if (DateTime.TryParse(oldfrom, out DateTime oldFromDate) &&
                    DateTime.TryParse(oldto, out DateTime oldToDate))
                {
                    // Directly using DateTime variables for newEffectiveFrom and newExpiryTo
                    DateTime newFromDate = newEffectiveFrom; // Assuming newEffectiveFrom is already a DateTime object
                    DateTime newToDate = newExpiryTo; // Assuming newExpiryTo is already a DateTime object

                    // First Condition: newEffectiveFrom must be after oldToDate
                    bool condition1 = newFromDate > oldToDate;

                    // Second Condition: newExpiryTo must be greater than or equal to newEffectiveFrom
                    bool condition2 = newToDate >= newFromDate;

                    if (condition1 && condition2)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "✅ Both conditions are satisfied. Dates are valid.";
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = ""; // clear any previous messages

                        // Handle condition failure
                        if (!condition1)
                        {
                            lbalert.Visible = true;
                            lbalert.Text += "❌ New Effective From date must be after Old Expiry To date.<br/>";
                            return;
                        }
                        if (!condition2)
                        {
                            lbalert.Visible = true;
                            lbalert.Text += "❌ New Expiry To date must be after or equal to New Effective From date.";
                        }
                        return;
                    }
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "❗ One or more input dates are invalid.";
                }

            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "No previous data found to compare.";
            }

            return;
        }




        private void InsertPriceMaster(string companyId, string partNo, string price, string effectiveFrom, string expiryTo)
        {
            // Declare the DataTable here
            DataTable dt = new DataTable();

            // Step 1: Fetch the existing data
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query = "SELECT * FROM PRICE_MASTER WHERE COMPANY_ID = @COMPANY_ID AND PART_NO = @PART_NO ORDER BY EXPIRY_TO DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@COMPANY_ID", companyId);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            // Step 2: Validate old date data if it exists
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                string oldFrom = row["EFFECTIVE_FROM"] != DBNull.Value ? Convert.ToDateTime(row["EFFECTIVE_FROM"]).ToString("yyyy-MM-dd") : "";
                string oldTo = row["EXPIRY_TO"] != DBNull.Value ? Convert.ToDateTime(row["EXPIRY_TO"]).ToString("yyyy-MM-dd") : "";

                // Step 3: Validate and compare dates
                if (DateTime.TryParse(oldFrom, out DateTime oldFromDate) && DateTime.TryParse(oldTo, out DateTime oldToDate))
                {
                    DateTime newFromDate = DateTime.Parse(effectiveFrom);  // Ensure effectiveFrom is a DateTime
                    DateTime newToDate = DateTime.Parse(expiryTo);          // Ensure expiryTo is a DateTime

                    // Check if the new dates satisfy the conditions
                    if (newFromDate > oldToDate && newToDate >= newFromDate)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "✅ Both conditions are satisfied. Dates are valid.";
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = ""; // clear any previous messages

                        // Handle failed conditions
                        if (!(newFromDate > oldToDate))
                        {
                            lbalert.Visible = true;
                            lbalert.Text += "❌ New Effective From date must be after Old Expiry To date.<br/>";
                        }
                        if (!(newToDate >= newFromDate))
                        {
                            lbalert.Visible = true;
                            lbalert.Text += "❌ New Expiry To date must be after or equal to New Effective From date.";
                        }
                        return; // Stop process if validation fails
                    }
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "❗ One or more input dates are invalid.";
                    return; // Stop process if dates are invalid
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "No previous data found to compare.";
            }

            // Step 4: Insert new price data
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string insertQuery = "INSERT INTO PRICE_MASTER (COMPANY_ID, PART_NO, PRICE, EFFECTIVE_FROM, EXPIRY_TO,USERSTAMP,TIMESTAMP) " +
                                     "VALUES (@COMPANY_ID, @PART_NO, @PRICE, @EFFECTIVE_FROM, @EXPIRY_TO,@USERSTAMP,@TIMESTAMP)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    if (!DateTime.TryParse(effectiveFrom, out DateTime effectiveFromDate))
                    {
                        throw new ArgumentException("Invalid Effective From date.");
                    }
                    if (!DateTime.TryParse(expiryTo, out DateTime expiryToDate))
                    {
                        throw new ArgumentException("Invalid Expiry To date.");
                    }

                    // Format the dates as 'YYYY-MM-DD'
                    string effectiveFromFormatted = effectiveFromDate.ToString("yyyy-MM-dd");
                    string expiryToFormatted = expiryToDate.ToString("yyyy-MM-dd");

                    // Add parameters to the SQL query
                    cmd.Parameters.AddWithValue("@COMPANY_ID", companyId);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    cmd.Parameters.AddWithValue("@PRICE", price);
                    cmd.Parameters.AddWithValue("@EFFECTIVE_FROM", effectiveFromFormatted);
                    cmd.Parameters.AddWithValue("@EXPIRY_TO", expiryToFormatted);
                    cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text);
                    cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);



                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            // Step 5: Update the PART_MASTER table with new price
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string updateQuery = "UPDATE PART_MASTER SET BASIC = @PRICE WHERE PART_NO = @PART_NO AND ACTIVATE_STATE = @COMPANY_ID";
                using (SqlCommand cmd1 = new SqlCommand(updateQuery, con))
                {
                    cmd1.Parameters.AddWithValue("@PRICE", price);
                    cmd1.Parameters.AddWithValue("@PART_NO", partNo);
                    cmd1.Parameters.AddWithValue("@COMPANY_ID", companyId);

                    con.Open();
                    cmd1.ExecuteNonQuery();
                    con.Close();
                }
            }

            // Final success message
            lbalert.Visible = true;
            lbalert.Text = "✅ Data saved successfully.";
            DetailGrid(); // Refresh the grid with updated data
        }


        protected void ed_Command(object sender, CommandEventArgs e)
        {

                string id = e.CommandArgument.ToString();
                lblid.Text = id;
                string qry = "SELECT ID, COMPANY_ID, PART_NO, PRICE, FORMAT(TRY_CAST(EFFECTIVE_FROM AS DATE), 'yyyy-MM-dd') AS EFFECTIVE_FROM, FORMAT(TRY_CAST(EXPIRY_TO AS DATE), 'yyyy-MM-dd') AS EXPIRY_TO FROM PRICE_MASTER   where ID = '" + id + "' ";
                SqlDataReader reader = Utilities.executeQuery(qry);
                if (reader.Read())
                {
                    txtcompid.Text = reader["COMPANY_ID"].ToString().Trim();
                    txtpartno.Text = reader["PART_NO"].ToString().Trim();
                    txtprice.Text = reader["PRICE"].ToString().Trim();
                    txteffective.Text = reader["EFFECTIVE_FROM"].ToString().Trim();
                    txtexpto.Text = reader["EXPIRY_TO"].ToString().Trim();
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            

        }
        protected void del_Command(object sender, CommandEventArgs e)
        {

                    string id = e.CommandArgument.ToString();
                    lblid.Text = id;
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from PRICE_MASTER where Id = '" + id + "'", con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    lbalert.Visible = true;

                    lbalert.Text = Alerts.deleted;
                    DetailGrid();
             


        }

        protected void Update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtprice.Text.ToString()))
            {
                lblalertpop.Visible = true;
                lblalertpop.Text = "Price Cann't be Empty";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            // Validate effectiveFrom and expiryTo
            if (txteffective.Text == txtexpto.Text)
            {
                lblalertpop.Visible = true;

                lblalertpop.Text = "Effective and Expiry Date Cann't be Same";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }

            if (DateTime.TryParse(txteffective.Text, out DateTime effectiveDate) &&
     DateTime.TryParse(txtexpto.Text, out DateTime expiryDate))
            {
                if (effectiveDate > expiryDate)
                {
                    // Effective date is later than expiry date
                    //lblError.Text = "Effective From date cannot be greater than Expiry To date.";
                    lblalertpop.Visible = true;

                    lblalertpop.Text = "Effective From date cannot be greater than Expiry To date.";

                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                    return;
                }
            }
            else
            {
                // Handle invalid date format
                lbalert.Visible = true;

                lbalert.Text = "Invalid date format";
            }
            string qry = "update PRICE_MASTER set PRICE='" + txtprice.Text + "',EFFECTIVE_FROM='" + txteffective.Text + "',EXPIRY_TO='" + txtexpto.Text + "'  where ID = '" + lblid.Text + "'";
            SqlDataReader update_rdr = Utilities.executeQuery(qry);
            DetailGrid();
            lbalert.Visible = true;

            lbalert.Text = Alerts.Updated;
        }
        protected void Close_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "hideModal();", true);
        }

        protected void Download_Click(object sender, CommandEventArgs e)
        {

        }

        protected void Download_Click1(object sender, EventArgs e)
        {
            try
            {
                string fileName = "PriceMasterDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("CustomerDetails");

                    // Set headers
                    ws.Cells["A1"].Value = "Company Id";
                    ws.Cells["B1"].Value = "Part No";
                    ws.Cells["C1"].Value = "Price";
                    ws.Cells["D1"].Value = "Effective From";
                    ws.Cells["E1"].Value = "Expiry To";

                    // Prepare the response for download
                    var excelData = package.GetAsByteArray();
                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
                    Response.BinaryWrite(excelData);

                    // Use CompleteRequest instead of Response.End
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
    }
}