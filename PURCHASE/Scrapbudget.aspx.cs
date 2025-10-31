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

namespace IERP.PURCHASE
{
    public partial class Scrabbudget : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();

            DetailGrid();
            lbalert.Visible = false;
            lblalertpop.Visible = false;

            LoadPartNo();
            LoadDeliveryCompanyID();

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

        private void LoadPartNo()
        {
            //if (!IsPostBack)
            //{
            //    try
            //    {
            //        string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER";
            //        using (SqlConnection con = new SqlConnection(connectionString))
            //        {
            //            using (SqlCommand cmd = new SqlCommand(query, con))
            //            {
            //                con.Open();
            //                SqlDataReader rdr = cmd.ExecuteReader();
            //                ddlPartno_name.DataSource = rdr;
            //                ddlPartno_name.DataTextField = "Part_No_Name";
            //                ddlPartno_name.DataValueField = "Part_No_Name";
            //                ddlPartno_name.DataBind();
            //                rdr.Close();
            //            }
            //        }
            //        ddlPartno_name.Items.Insert(0, new ListItem("Select Part No", ""));
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //}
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
                            //ddldeliverycompid.Items.Clear();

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
                    ddldeliverycompid.Items.Insert(0, new ListItem("Select Company ID", "0"));
                    ddldeliverycompid.SelectedIndex = 0; // Ensure it’s selected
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
        protected void ddldeliverycompid_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCompanyId = ddldeliverycompid.SelectedValue;
            LoadTotalBudgetByCompanyID(selectedCompanyId);
        }


        private void DetailGrid()
        {
            con.Open();
            //SqlCommand cmd = new SqlCommand(" SELECT ID,COMPANY_ID,PART_NO,(select PART_NAME from PART_MASTER where PART_NO=PART_NO) as Description,PRICE, FORMAT(TRY_CAST(EFFECTIVE_FROM AS DATE), 'dd/MM/yyyy') AS EFFECTIVE_FROM, FORMAT(TRY_CAST(EXPIRY_TO AS DATE), 'dd/MM/yyyy') AS EXPIRY_TO FROM PRICE_MASTER ORDER BY ID DESC; ", con);
            SqlCommand cmd = new SqlCommand("SELECT ID,COMPANY_ID, (SELECT COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID=COMPANY_ID) AS COMPANYNAME,PRICE,CUM_PRICE,TIMESTAMP  FROM tbl_Scrap_Budget ORDER BY ID DESC", con);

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
                        _suploadDirectory = Server.MapPath("~/scrapbudget/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }
                        _sfilePath = Server.MapPath("~/scrapbudget/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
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
                DetailGrid();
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


                if (!decimal.TryParse(txt_price.Text, out decimal priceValue) || priceValue <= 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter a valid price greater than zero.";
                    txt_price.Focus();
                    return;
                }


                string parttype = "";
                List<string> errors = new List<string>();

                string price = txt_price.Text.ToString();
                string effectiveFrom = txt_eff_from.Text.ToString();
                string expiryTo = txt_exp_to.Text.ToString();



                if (string.IsNullOrWhiteSpace(companyId) ||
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




                if (CheckExists("SELECT 1 FROM tbl_Scrap_Budget WHERE COMPANY_ID = @COMPANY_ID",
        new SqlParameter[] { new SqlParameter("@COMPANY_ID", companyId) }))
                {

                    InsertPriceMaster(companyId, price, effectiveFrom, expiryTo);
                    DetailGrid();
                }
                else
                {


                    // Insert into price_master
                    InsertPriceMaster(companyId, price, effectiveFrom, expiryTo);
                    DetailGrid();

                }
                // }

                if (errors.Count > 0)
                {
                    //lblMessage.Text = string.Join("<br/>", errors);
                    lblval.Text = string.Join("<br/>", errors);
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = Alerts.Saved;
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

                string price = row["Price"].ToString();

                if (string.IsNullOrWhiteSpace(price) || Convert.ToDecimal(price) == 0)
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: enter valid price greater than zero .");
                    continue;
                }

                string effectiveFrom = row["Effective From"].ToString();
                string expiryTo = row["Expiry To"].ToString();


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

                if (string.IsNullOrWhiteSpace(companyId) ||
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



                // Check if COMPANY_ID and PART_NO combination already exists in PRICE_MASTER
                //if (CheckExists("SELECT 1 FROM price_master WHERE COMPANY_ID = @COMPANY_ID AND PART_NO = @PART_NO", new SqlParameter[] {new SqlParameter("@COMPANY_ID", companyId),new SqlParameter("@PART_NO", partNo) }))
                //{
                //    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: Combination of COMPANY_ID {companyId} and PART_NO {partNo} already exists in PRICE_MASTER.");
                //    continue;
                //}



                if (CheckExists("SELECT 1 FROM tbl_Scrap_Budget WHERE COMPANY_ID = @COMPANY_ID",
        new SqlParameter[] { new SqlParameter("@COMPANY_ID", companyId) }))
                {
                    InsertPriceMaster(companyId, price, effectiveFrom, expiryTo);
                    continue;
                }
                else
                {

                    // Insert into price_master
                    InsertPriceMaster(companyId, price, effectiveFrom, expiryTo);
                }
            }

            if (errors.Count > 0)
            {
                //lblMessage.Text = string.Join("<br/>", errors);
                lblval.Text = string.Join("<br/>", errors);
            }
            else
            {
                ddldeliverycompid.SelectedIndex = 0;

                txt_price.Text = "";
                txt_eff_from.Text = "";
                txt_exp_to.Text = "";

                ddldeliverycompid.Focus();
                lbalert.Visible = true;
                lbalert.Text = Alerts.Saved;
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
        private void InsertPriceMaster(string companyId, string price, string effectiveFrom, string expiryTo)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string userStamp = lbusername.Text;

                string insertQuery = @"
        INSERT INTO tbl_Scrap_Budget 
        (COMPANY_ID, PRICE, EFFECTIVE_FROM, EXPIRY_TO, USERSTAMP, TIMESTAMP)
        VALUES 
        (@COMPANY_ID, @PRICE, @EFFECTIVE_FROM, @EXPIRY_TO, @USERSTAMP, @TIMESTAMP);";

                // Date parsing
                if (!DateTime.TryParse(effectiveFrom, out DateTime effectiveFromDate))
                    throw new ArgumentException("Invalid Effective From date.");

                if (!DateTime.TryParse(expiryTo, out DateTime expiryToDate))
                    throw new ArgumentException("Invalid Expiry To date.");

                string effectiveFromFormatted = effectiveFromDate.ToString("yyyy-MM-dd");
                string expiryToFormatted = expiryToDate.ToString("yyyy-MM-dd");

                con.Open();

                // 1. Insert the new row
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                {
                    insertCmd.Parameters.AddWithValue("@COMPANY_ID", companyId);
                    insertCmd.Parameters.AddWithValue("@PRICE", price);
                    insertCmd.Parameters.AddWithValue("@EFFECTIVE_FROM", effectiveFromFormatted);
                    insertCmd.Parameters.AddWithValue("@EXPIRY_TO", expiryToFormatted);
                    insertCmd.Parameters.AddWithValue("@USERSTAMP", userStamp);
                    insertCmd.Parameters.AddWithValue("@TIMESTAMP", timestamp);
                    insertCmd.ExecuteNonQuery();
                }

                // 2. Calculate cumulative price for this company
                decimal cumulativePrice = 0;
                string sumQuery = "SELECT DISTINCT CUM_PRICE FROM tbl_Scrap_Budget WHERE COMPANY_ID = @COMPANY_ID AND CUM_PRICE IS NOT NULL";

                using (SqlCommand sumCmd = new SqlCommand(sumQuery, con))
                {
                    sumCmd.Parameters.AddWithValue("@COMPANY_ID", companyId);
                    object result = sumCmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        cumulativePrice = Convert.ToDecimal(result);
                    }
                }

                // 3. Update the most recent row (just inserted) with the cumulative price
                if (!decimal.TryParse(price, out decimal INPUTPRICE))
                {
                    throw new ArgumentException("Invalid PRICE.");
                }
                decimal TOTAL = cumulativePrice + INPUTPRICE;
                string updateQuery = @"
        UPDATE tbl_Scrap_Budget
        SET CUM_PRICE = @CUM_PRICE
        WHERE  COMPANY_ID = @COMPANY_ID";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                {
                    updateCmd.Parameters.AddWithValue("@CUM_PRICE", TOTAL);
                    updateCmd.Parameters.AddWithValue("@COMPANY_ID", companyId);
                    updateCmd.ExecuteNonQuery();
                }

                con.Close();
            }

            // UI Feedback
            lbalert.Visible = true;
            lbalert.Text = Alerts.Saved;
            DetailGrid();
            ddldeliverycompid.SelectedIndex = 0;
            txt_price.Text = "";
            txt_eff_from.Text = "";
            txt_exp_to.Text = "";
        }

        protected void ed_Command(object sender, CommandEventArgs e)
        {
            string accessRight;
            accessRight = userrights();
            if (accessRight == "3" || accessRight == "5" || accessRight == "7" || accessRight == "0")
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Edit!";
                return;
            }
            else
            {
                string id = e.CommandArgument.ToString();
                lblid.Text = id;
                string qry = "SELECT ID, COMPANY_ID, PRICE, FORMAT(TRY_CAST(EFFECTIVE_FROM AS DATE), 'yyyy-MM-dd') AS EFFECTIVE_FROM, FORMAT(TRY_CAST(EXPIRY_TO AS DATE), 'yyyy-MM-dd') AS EXPIRY_TO FROM tbl_Scrap_Budget   where ID = '" + id + "' ";
                SqlDataReader reader = Utilities.executeQuery(qry);
                if (reader.Read())
                {
                    txtcompid.Text = reader["COMPANY_ID"].ToString().Trim();
                    //txtpartno.Text = reader["PART_NO"].ToString().Trim();
                    txtprice.Text = reader["PRICE"].ToString().Trim();
                    txteffective.Text = reader["EFFECTIVE_FROM"].ToString().Trim();
                    txtexpto.Text = reader["EXPIRY_TO"].ToString().Trim();
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }

        }
        protected void del_Command(object sender, CommandEventArgs e)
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
                string[] args = e.CommandArgument.ToString().Split(','); // split ID, PRICE, COMPANY_ID

                string id = args[0];
                decimal priceToSubtract = decimal.Parse(args[1]);
                string companyId = args[2]; // ⬅️ COMPANY_ID is now available

                lblid.Text = id;

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    con.Open();

                    // 1️⃣ Delete the record
                    using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM tbl_Scrap_Budget WHERE Id = @Id", con))
                    {
                        deleteCmd.Parameters.AddWithValue("@Id", id);
                        deleteCmd.ExecuteNonQuery();
                    }

                    // 2️⃣ Update CUM_PRICE
                    string updateQuery = @"
            UPDATE tbl_Scrap_Budget 
            SET CUM_PRICE = ISNULL(CUM_PRICE, 0) - @PriceToSubtract 
            WHERE COMPANY_ID = @COMPANY_ID
        ";

                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                    {
                        updateCmd.Parameters.AddWithValue("@PriceToSubtract", priceToSubtract);
                        updateCmd.Parameters.AddWithValue("@COMPANY_ID", companyId);
                        updateCmd.ExecuteNonQuery();
                    }

                   
             

                    con.Close();
                }

                lbalert.Visible = true;
                lbalert.Text = Alerts.deleted;

                DetailGrid();
            }


        }
        private void LoadTotalBudgetByCompanyID(string companyId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))

            {
                string query = "SELECT DISTINCT CUM_PRICE FROM tbl_Scrap_Budget WHERE COMPANY_ID = @COMPANY_ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@COMPANY_ID", companyId);

                    try
                    {
                        con.Open();
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                compname.Text = rdr["CUM_PRICE"].ToString();
                            }
                            else
                            {
                                compname.Text = "No Budget";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle the error (log it, display message, etc.)
                        compname.Text = "Error loading budget";
                        // You could also log ex.Message here
                    }
                }
            }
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
            if (!decimal.TryParse(txt_price.Text, out decimal priceValue) || priceValue <= 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "Please enter a valid price greater than zero.";
                txt_price.Focus();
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

            if (DateTime.TryParse(txteffective.Text, out DateTime effectiveDate) && DateTime.TryParse(txtexpto.Text, out DateTime expiryDate))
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
            string qry = "update tbl_Scrap_Budget set PRICE='" + txtprice.Text + "',EFFECTIVE_FROM='" + txteffective.Text + "',EXPIRY_TO='" + txtexpto.Text + "'  where ID = '" + lblid.Text + "'";
            SqlDataReader update_rdr = Utilities.executeQuery(qry);
            DetailGrid();
            lbalert.Visible = true;

            lbalert.Text = Alerts.Updated;
        }
        protected void Close_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "hideModal();", true);
        }



        
        protected void Download_Click2(object sender, EventArgs e)
        {
            try
            {
                string fileName = "ScrapBudgetDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("CustomerDetails");

                    // Set headers
                    ws.Cells["A1"].Value = "Company Id";
                    //ws.Cells["B1"].Value = "Part No";
                    ws.Cells["B1"].Value = "Price";
                    ws.Cells["C1"].Value = "Effective From";
                    ws.Cells["D1"].Value = "Expiry To";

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