using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HSMI_E2MS;
using System.IO;
using Microsoft.Ajax.Utilities;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Web.Services.Description;
using OfficeOpenXml;

namespace IERP
{
    public partial class BUDGET_MASTER : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        private DataTable dt { get; set; }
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
                DetailGrid();
                BindFinancialYears();
                DisplayCurrentMonthLink();
            }
            DetailGrid();
            lblError.Visible = false;

            string accessRight;
            accessRight = userrights();
            if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            {
                Button1.Visible = false;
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
                accessRight = privilege[6];
            }
            rdr.Close();
            con.Close();
            return accessRight;
        }

        protected void DisplayCurrentMonthLink()
        {
            // Get the current month index (0-based, January = 0)
            int currentMonthIndex = DateTime.Now.Month - 1; // 0-based index

            string[] monthIds = { "january", "february", "march", "april", "may", "june", "july", "august", "september", "october", "november", "december" };

            // Iterate through each month
            for (int i = 0; i < monthIds.Length; i++)
            {
                string month = monthIds[i];

                // Find the LinkButton within the container
                LinkButton linkButton = monthLinksContainer.FindControl("lib" + month) as LinkButton;

                if (linkButton != null)
                {
                    //if (i == currentMonthIndex || i == currentMonthIndex - 1)
                    if ( i == currentMonthIndex - 1)
                    {
                        // Enable the current month and the previous month
                        linkButton.Enabled = true;
                        linkButton.Style["color"] = "green";
                        linkButton.Style["font-weight"] = "bold";
                    }
                    else
                    {
                        // Disable other months
                        linkButton.Enabled = false;
                        linkButton.Style["color"] = "gray";
                    }
                }
            }
        }




        protected void Save_Click(object sender, EventArgs e)
        {
            if (ddlfinyear.SelectedItem.Text.Trim() == "Select Year")
            {
                lblError.Visible = true;
                lblError.Text = "Select Financial Year";
                ddlfinyear.Focus();
                return;
            }
            string _sfilePath = "";
            string _sfileExtension = "";
            string _suploadDirectory = "";
            try
            {
                #region variables
                string _dept = "";
                string _division = "";
                string _budget = "";
              
                string selectedValue = ddlfinyear.SelectedItem.Text;

                decimal dPjan = 0.00m, dPfeb = 0.00m, dPmar = 0.00m, dPapr = 0.00m, dPmay = 0.00m,
                        dPjune = 0.00m, dPjuly = 0.00m, dPaug = 0.00m, dPsep = 0.00m, dPoct = 0.00m,
                        dPnov = 0.00m, dPdec = 0.00m;

                decimal dSjan = 0.00m, dSfeb = 0.00m, dSmar = 0.00m, dSapr = 0.00m, dSmay = 0.00m,
                        dSjune = 0.00m, dSjuly = 0.00m, dSaug = 0.00m, dSsep = 0.00m, dSoct = 0.00m,
                        dSnov = 0.00m, dSdec = 0.00m;

                decimal dAjan = 0.00m, dAfeb = 0.00m, dAmar = 0.00m, dAapr = 0.00m, dAmay = 0.00m,
                        dAjune = 0.00m, dAjuly = 0.00m, dAaug = 0.00m, dAsep = 0.00m, dAoct = 0.00m,
                        dAnov = 0.00m, dAdec = 0.00m;
                #endregion

                if (FileUpload1.HasFile)
                {
                    // Get the name and extension of the uploaded file
                    string fileName = FileUpload1.FileName;
                    _sfileExtension = Path.GetExtension(fileName);

                    //if (_sfileExtension.Equals(".xls", StringComparison.OrdinalIgnoreCase) || _sfileExtension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    // Define the path to save the uploaded file
                    //    string savePath = Server.MapPath("~/Uploads/") + fileName;

                    //    // Create directory if it doesn't exist
                    //    string directoryPath = Server.MapPath("~/Uploads/");
                    //    if (!Directory.Exists(directoryPath))
                    //    {
                    //        Directory.CreateDirectory(directoryPath);
                    //    }

                    //    // Save the uploaded file on the server
                    //    FileUpload1.SaveAs(savePath);


                    //_sfileExtension = Path.GetExtension(FileUpload1.FileName);
                    if (_sfileExtension.Equals(".xls", StringComparison.OrdinalIgnoreCase) || _sfileExtension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        _suploadDirectory = Server.MapPath("~/PriceMaster/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }

                        _sfilePath = Server.MapPath("~/PriceMaster/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
                        FileUpload1.SaveAs(_sfilePath);

                        // Ensure EPPlus license context is set
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                        // Read data from the Excel file

                        //DataTable dt = ReadExcel(savePath);
                        DataTable dt = ReadExcel(_sfilePath);
                        int rowsInserted = 0;
                        List<string> duplicateDivisions = new List<string>();

                        if (dt != null && dt.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                _dept = row[0].ToString().Trim();
                                _division = row[1].ToString().Trim();
                                _budget = row[2].ToString().Trim();

                                if (string.IsNullOrEmpty(_dept) || string.IsNullOrEmpty(_division) || string.IsNullOrEmpty(_budget))
                                {
                                    continue; // Skip invalid rows
                                }

                                // Check if the division already exists in the database
                                string checkQuery = "SELECT COUNT(1) FROM [BUDGET_MASTER] WHERE [DEPARTMENT] = @Department AND [DIVISION] = @Division";
                                bool recordExists = CheckIfRecordExists(checkQuery, _dept, _division);

                                if (recordExists)
                                {
                                    // Add to duplicate list if record exists
                                    duplicateDivisions.Add(_division);
                                }
                                else
                                {
                                    // Insert the record into the BUDGET_MASTER table
                                    string insertQuery = @"
                                 INSERT INTO [BUDGET_MASTER] ([FIN_YEAR], [DEPARTMENT], [DIVISION], [BUDGET], [TIMESTAMP], [USERSTAMP])
                                 VALUES (@FinYear, @Department, @Division, @Budget, GETDATE(), @UserStamp)";

                                    bool isInserted = InsertBudgetData(insertQuery, selectedValue, _dept, _division, _budget, lbusername.Text.Trim());

                                    if (isInserted)
                                    {
                                        rowsInserted++;
                                        // Insert into BUDGET_DETAILS table
                                        string detailsQuery = @"
                             INSERT INTO BUDGET_DETAILS (
                                 FIN_YEAR, DEPARTMENT, DIVISION, JAN_PLAN, FEB_PLAN, MAR_PLAN, APRIL_PLAN,
                                 MAY_PLAN, JUNE_PLAN, JULY_PLAN, AUG_PLAN, SEP_PLAN, OCT_PLAN, NOV_PLAN, DEC_PLAN,
                                 JAN_SPE, FEB_SPE, MAR_SPE, APRIL_SPE, MAY_SPE, JUNE_SPE, JULY_SPE, AUG_SPE,
                                 SEP_SPE, OCT_SPE, NOV_SPE, DEC_SPE,JAN_ACTUAL, FEB_ACTUAL, MAR_ACTUAL, APRIL_ACTUAL,
 MAY_ACTUAL, JUNE_ACTUAL, JULY_ACTUAL, AUG_ACTUAL, SEP_ACTUAL, OCT_ACTUAL, NOV_ACTUAL, DEC_ACTUAL, USERSTAMP, TIMESTAMP
                             ) VALUES (
                                 @FinYear, @Department, @Division, @JanPlan, @FebPlan, @MarPlan, @AprilPlan,
                                 @MayPlan, @JunePlan, @JulyPlan, @AugPlan, @SepPlan, @OctPlan, @NovPlan, @DecPlan,
                                 @JanSpe, @FebSpe, @MarSpe, @AprilSpe, @MaySpe, @JuneSpe, @JulySpe, @AugSpe,
                                 @SepSpe, @OctSpe, @NovSpe, @DecSpe,@JanActual, @FebActual, @MarActual, @AprilActual,
 @MayActual, @JuneActual, @JulyActual, @AugActual, @SepActual, @OctActual, @NovActual, @DecActual, @USERSTAMP, @TIMESTAMP
                             )";

                                        // Open a SQL connection and execute the command
                                        string connectionString = Utilities._sConString;
                                        using (SqlConnection connection = new SqlConnection(connectionString))
                                        {
                                            SqlCommand cmd = new SqlCommand(detailsQuery, connection);
                                            cmd.Parameters.AddWithValue("@FinYear", selectedValue);
                                            cmd.Parameters.AddWithValue("@Department", _dept);
                                            cmd.Parameters.AddWithValue("@Division", _division);
                                            cmd.Parameters.AddWithValue("@JanPlan", dPjan);
                                            cmd.Parameters.AddWithValue("@FebPlan", dPfeb);
                                            cmd.Parameters.AddWithValue("@MarPlan", dPmar);
                                            cmd.Parameters.AddWithValue("@AprilPlan", dPapr);
                                            cmd.Parameters.AddWithValue("@MayPlan", dPmay);
                                            cmd.Parameters.AddWithValue("@JunePlan", dPjune);
                                            cmd.Parameters.AddWithValue("@JulyPlan", dPjuly);
                                            cmd.Parameters.AddWithValue("@AugPlan", dPaug);
                                            cmd.Parameters.AddWithValue("@SepPlan", dPsep);
                                            cmd.Parameters.AddWithValue("@OctPlan", dPoct);
                                            cmd.Parameters.AddWithValue("@NovPlan", dPnov);
                                            cmd.Parameters.AddWithValue("@DecPlan", dPdec);
                                            cmd.Parameters.AddWithValue("@JanSpe", dSjan);
                                            cmd.Parameters.AddWithValue("@FebSpe", dSfeb);
                                            cmd.Parameters.AddWithValue("@MarSpe", dSmar);
                                            cmd.Parameters.AddWithValue("@AprilSpe", dSapr);
                                            cmd.Parameters.AddWithValue("@MaySpe", dSmay);
                                            cmd.Parameters.AddWithValue("@JuneSpe", dSjune);
                                            cmd.Parameters.AddWithValue("@JulySpe", dSjuly);
                                            cmd.Parameters.AddWithValue("@AugSpe", dSaug);
                                            cmd.Parameters.AddWithValue("@SepSpe", dSsep);
                                            cmd.Parameters.AddWithValue("@OctSpe", dSoct);
                                            cmd.Parameters.AddWithValue("@NovSpe", dSnov);
                                            cmd.Parameters.AddWithValue("@DecSpe", dSdec);
                                            cmd.Parameters.AddWithValue("@JanActual", dAjan);
                                            cmd.Parameters.AddWithValue("@FebActual", dAfeb);
                                            cmd.Parameters.AddWithValue("@MarActual", dAmar);
                                            cmd.Parameters.AddWithValue("@AprilActual", dAapr);
                                            cmd.Parameters.AddWithValue("@MayActual", dAmay);
                                            cmd.Parameters.AddWithValue("@JuneActual", dAjune);
                                            cmd.Parameters.AddWithValue("@JulyActual", dAjuly);
                                            cmd.Parameters.AddWithValue("@AugActual", dAaug);
                                            cmd.Parameters.AddWithValue("@SepActual", dAsep);
                                            cmd.Parameters.AddWithValue("@OctActual", dAoct);
                                            cmd.Parameters.AddWithValue("@NovActual", dAnov);
                                            cmd.Parameters.AddWithValue("@DecActual", dAdec);
                                            cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim());
                                            cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                                            connection.Open();
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            // Show duplicates if any
                            if (duplicateDivisions.Count > 0)
                            {
                                // If there are any duplicates, show them in the error message
                                lblError.Visible = true;
                                lblError.Text = "Duplicate divisions: " + string.Join(", ", duplicateDivisions);

                                // Check if no rows were inserted
                                if (rowsInserted == 0)
                                {
                                    lblError.Visible = true;
                                    lblError.Text += "<br />No new rows were inserted because all rows were duplicates.";
                                }
                            }

                            if (rowsInserted > 0)
                            {
                                // If rows were inserted, show the number of inserted rows
                                lblError.Visible = true;
                                lblError.Text += $"<br />Successfully inserted {rowsInserted} rows into BUDGET_MASTER.";
                            }
                            else if (duplicateDivisions.Count == 0)
                            {
                                // If no rows were inserted and no duplicates were found, show a generic error
                                lblError.Visible = true;
                                lblError.Text = "No rows were inserted.";
                            }



                            //lblError.Text += "<br />Duplicate divisions: " + string.Join(", ", duplicateDivisions);

                            ddlfinyear.ClearSelection();
                            DetailGrid(); // Refresh the data grid
                        }
                        else
                        {
                            lblError.Visible = true;
                            lblError.Text = "No valid data found in the uploaded file.";
                        }
                    }
                    else
                    {
                        lblError.Visible = true;
                        lblError.Text = "Invalid file! Please upload an Excel file.";
                    }
                }
                else
                {
                    lblError.Visible = true;
                    lblError.Text = "Please select a file to upload.";
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                lblError.Visible = true;
                lblError.Text = "An error occurred while processing your request.";
            }
        }

        private bool CheckIfRecordExists(string query, string department, string division)
        {
            using (SqlConnection connection = new SqlConnection(Utilities._sConString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Department", department);
                    command.Parameters.AddWithValue("@Division", division);
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // Method to insert the budget data
        private bool InsertBudgetData(string query, string finYear, string department, string division, string budget, string userStamp)
        {
            using (SqlConnection connection = new SqlConnection(Utilities._sConString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FinYear", finYear);
                    command.Parameters.AddWithValue("@Department", department);
                    command.Parameters.AddWithValue("@Division", division);
                    command.Parameters.AddWithValue("@Budget", budget);
                    command.Parameters.AddWithValue("@UserStamp", userStamp);
                    connection.Open();
                    int result = command.ExecuteNonQuery();
                    return result > 0;
                }
            }
        }
        private void BindFinancialYears()
        {
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;

            // Adjust if current month is before April (assuming financial year starts in April)
            if (currentMonth < 4)
            {
                currentYear--;
            }

            // Clear existing items
            ddlfinyear.Items.Clear();

            // Add "Select Year" item
            ddlfinyear.Items.Add(new ListItem("Select Year", "0"));

            // Loop through next 1 years (you can adjust the loop as needed)
            for (int i = 0; i < 1; i++)
            {
                string startYear = (currentYear + i).ToString();
                string endYear = (currentYear + i + 1).ToString();
                string yearRange = $"{startYear}-{endYear}";

                // Add the new ListItem
                ddlfinyear.Items.Add(new ListItem(yearRange, (i + 1).ToString()));
            }
        }

        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From BUDGET_MASTER  ORDER BY ID DESC ", con);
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
                lblError.Visible = false;
                lblalertpopup.Visible = false;
                lbalert.Visible = false;
                string id = e.CommandArgument.ToString();

                Session["SelectedID"] = id;

                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);

                DetailGrid();

                binddetails();

                Retrievedata();
            }

        }

        protected void de_Command(object sender, CommandEventArgs e)
        {
            if (lbldep.Text == "SYSTEM" && lbusername.Text == "ADMINISTRATOR")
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
                    string id = e.CommandArgument.ToString();

                    // Step 1: Retrieve the FIN_YEAR, DEPARTMENT, and DIVISION based on the ID
                    string finYear = "";
                    string department = "";
                    string division = "";

                    string sel_qry = "SELECT [FIN_YEAR], [DEPARTMENT], [DIVISION] FROM [BUDGET_MASTER] WHERE [ID] = @id";
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(Utilities._sConString))
                        {
                            SqlCommand cmd = new SqlCommand(sel_qry, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            conn.Open();

                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    finYear = rdr["FIN_YEAR"].ToString();
                                    department = rdr["DEPARTMENT"].ToString();
                                    division = rdr["DIVISION"].ToString();
                                }
                            }
                        }

                        // Step 2: Delete from [BUDGET_MASTER] using the ID
                        string del_qry_master = "DELETE FROM [BUDGET_MASTER] WHERE [ID] = @id";
                        using (SqlConnection conn = new SqlConnection(Utilities._sConString))
                        {
                            SqlCommand cmd = new SqlCommand(del_qry_master, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            conn.Open();
                            cmd.ExecuteNonQuery(); // Execute the DELETE query for the master table
                        }

                        // Step 3: Delete from [BUDGET_DETAILS] using the retrieved values (FIN_YEAR, DEPARTMENT, DIVISION)
                        string del_qry_details = "DELETE FROM [BUDGET_DETAILS] WHERE [FIN_YEAR] = @finYear AND [DEPARTMENT] = @department AND [DIVISION] = @division";
                        using (SqlConnection conn = new SqlConnection(Utilities._sConString))
                        {
                            SqlCommand cmd = new SqlCommand(del_qry_details, conn);
                            cmd.Parameters.AddWithValue("@finYear", finYear);
                            cmd.Parameters.AddWithValue("@department", department);
                            cmd.Parameters.AddWithValue("@division", division);
                            conn.Open();
                            cmd.ExecuteNonQuery(); // Execute the DELETE query for the details table
                        }

                        // Success message after deleting both records
                        lblError.Visible = true;
                        lblError.Text = "Budget and related details deleted successfully!";
                        lblError.Text = "";
                        DetailGrid(); // Refresh the grid after deletion
                    }
                    catch (Exception ex)
                    {
                        // Handle any errors that may occur
                        lblError.Visible = true;
                        lblError.Text = "Error occurred while deleting the budget.";
                        Utilities.LogErrors(ex); // Log the error for debugging purposes
                    }
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Delete!";
                DetailGrid();
                return;
            }
        }


        // Helper method to safely convert strings to decimal
        private decimal ConvertToDecimal(string value)
        {
            if (decimal.TryParse(value, out decimal result))
            {
                return result;
            }
            return 0; // Return 0 if conversion fails
        }

        private void ExecuteInsertQuery(string query)
        {
            // Example of how to execute the query
            using (SqlConnection conn = new SqlConnection(Utilities._sConString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        private void Retrievedata()
        {
            try
            {
                string selctqry = "select * from BUDGET_DETAILS where DEPARTMENT='" + Session["dept"] + "' and DIVISION ='" + Session["div"] + "'";
                using (SqlDataReader rdr = Utilities.executeQuery(selctqry))
                {
                    if (rdr.Read())
                    {
                        //planamount
                        txtpjan.Text = rdr["JAN_PLAN"].ToString();
                        txtpfeb.Text = rdr["FEB_PLAN"].ToString();
                        txtpmar.Text = rdr["MAR_PLAN"].ToString();
                        txtpapr.Text = rdr["APRIL_PLAN"].ToString();
                        txtpmay.Text = rdr["MAY_PLAN"].ToString();
                        txtpjune.Text = rdr["JUNE_PLAN"].ToString();
                        txtpjuly.Text = rdr["JULY_PLAN"].ToString();
                        txtpaug.Text = rdr["AUG_PLAN"].ToString();
                        txtpsep.Text = rdr["SEP_PLAN"].ToString();
                        txtpoct.Text = rdr["OCT_PLAN"].ToString();
                        txtpnov.Text = rdr["NOV_PLAN"].ToString();
                        txtpdec.Text = rdr["DEC_PLAN"].ToString();

                        //spclbudget

                        txtsjan.Text = rdr["JAN_SPE"].ToString();
                        txtsfeb.Text = rdr["FEB_SPE"].ToString();
                        txtsmar.Text = rdr["MAR_SPE"].ToString();
                        txtsapr.Text = rdr["APRIL_SPE"].ToString();
                        txtsmay.Text = rdr["MAY_SPE"].ToString();
                        txtsjune.Text = rdr["JUNE_SPE"].ToString();
                        txtsjuly.Text = rdr["JULY_SPE"].ToString();
                        txtsaug.Text = rdr["AUG_SPE"].ToString();
                        txtssep.Text = rdr["SEP_SPE"].ToString();
                        txtsoct.Text = rdr["OCT_SPE"].ToString();
                        txtsnov.Text = rdr["NOV_SPE"].ToString();
                        txtsdec.Text = rdr["DEC_SPE"].ToString();

                        //actual


                        txtJan.Text = string.IsNullOrEmpty(Convert.ToString(rdr["JAN_ACTUAL"])) ? "0.00" : rdr["JAN_ACTUAL"].ToString();
                        txtFeb.Text = string.IsNullOrEmpty(Convert.ToString(rdr["FEB_ACTUAL"])) ? "0.00" : rdr["FEB_ACTUAL"].ToString();
                        txtMarch.Text = string.IsNullOrEmpty(Convert.ToString(rdr["MAR_ACTUAL"])) ? "0.00" : rdr["MAR_ACTUAL"].ToString();
                        txtApril.Text = string.IsNullOrEmpty(Convert.ToString(rdr["APRIL_ACTUAL"])) ? "0.00" : rdr["APRIL_ACTUAL"].ToString();
                        txtMay.Text = string.IsNullOrEmpty(Convert.ToString(rdr["MAY_ACTUAL"])) ? "0.00" : rdr["MAY_ACTUAL"].ToString();
                        txtJune.Text = string.IsNullOrEmpty(Convert.ToString(rdr["JUNE_ACTUAL"])) ? "0.00" : rdr["JUNE_ACTUAL"].ToString();
                        txtJuly.Text = string.IsNullOrEmpty(Convert.ToString(rdr["JULY_ACTUAL"])) ? "0.00" : rdr["JULY_ACTUAL"].ToString();
                        txtAugust.Text = string.IsNullOrEmpty(Convert.ToString(rdr["AUG_ACTUAL"])) ? "0.00" : rdr["AUG_ACTUAL"].ToString();
                        txtSeptember.Text = string.IsNullOrEmpty(Convert.ToString(rdr["SEP_ACTUAL"])) ? "0.00" : rdr["SEP_ACTUAL"].ToString();
                        txtOctober.Text = string.IsNullOrEmpty(Convert.ToString(rdr["OCT_ACTUAL"])) ? "0.00" : rdr["OCT_ACTUAL"].ToString();
                        txtNovember.Text = string.IsNullOrEmpty(Convert.ToString(rdr["NOV_ACTUAL"])) ? "0.00" : rdr["NOV_ACTUAL"].ToString();
                        txtDecember.Text = string.IsNullOrEmpty(Convert.ToString(rdr["DEC_ACTUAL"])) ? "0.00" : rdr["DEC_ACTUAL"].ToString();




                    }
                    else
                    {
                        //planamount
                        txtpjan.Text = "";
                        txtpfeb.Text = "";
                        txtpmar.Text = "";
                        txtpapr.Text = "";
                        txtpmay.Text = "";
                        txtpjune.Text = "";
                        txtpjuly.Text = "";
                        txtpaug.Text = "";
                        txtpsep.Text = "";
                        txtpoct.Text = "";
                        txtpnov.Text = "";
                        txtpdec.Text = "";

                        //spclbudget

                        txtsjan.Text = "";
                        txtsfeb.Text = "";
                        txtsmar.Text = "";
                        txtsapr.Text = "";
                        txtsmay.Text = "";
                        txtsjune.Text = "";
                        txtsjuly.Text = "";
                        txtsaug.Text = "";
                        txtssep.Text = "";
                        txtsoct.Text = "";
                        txtsnov.Text = "";
                        txtsdec.Text = "";
                    }

                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        private void binddetails()
        {
            string finyr = "";
            string div = "";
            string dept = "";
            decimal budget = 0;
            string selctqry = "select * from BUDGET_MASTER where ID='" + Session["SelectedID"] + "' ";
            using (SqlDataReader rdr = Utilities.executeQuery(selctqry))
            {
                if (rdr.Read())
                {
                    finyr = rdr["FIN_YEAR"].ToString();
                    dept = rdr["DEPARTMENT"].ToString();
                    div = rdr["DIVISION"].ToString();
                    if (rdr["BUDGET"] != DBNull.Value)
                    {
                        budget = Convert.ToDecimal(rdr["BUDGET"]);
                    }
                    Label2.Text = dept;
                    Label5.Text = budget.ToString();
                   
                    Label3.Text = div;
                    Label4.Text = finyr;
                    Session["dept"] = dept;
                    Session["div"] = div;
                    Session["finyr"] = finyr;
                }
            }
            using (SqlConnection conn = new SqlConnection(Utilities._sConString))
            {
                // Open the connection
                conn.Open();

                // Define the SQL query to calculate the total special budget for a given department and division
                string selectQry = @"
                                SELECT 
                                    SUM([JAN_SPE]) + SUM([FEB_SPE]) + SUM([MAR_SPE]) + 
                                    SUM([APRIL_SPE]) + SUM([MAY_SPE]) + SUM([JUNE_SPE]) + 
                                    SUM([JULY_SPE]) + SUM([AUG_SPE]) + SUM([SEP_SPE]) + 
                                    SUM([OCT_SPE]) + SUM([NOV_SPE]) + SUM([DEC_SPE]) AS Total_Special_Budget
                                FROM 
                                    [BUDGET_DETAILS]
                                WHERE 
                                    [DEPARTMENT] = @Dept AND [DIVISION] = @Division AND [FIN_YEAR] = @Finyr";

                // Prepare the SQL command
                using (SqlCommand cmd = new SqlCommand(selectQry, conn))
                {
                    // Add parameters to prevent SQL Injection
                    cmd.Parameters.AddWithValue("@Dept", Session["dept"].ToString());  // Get the department value from Session
                    cmd.Parameters.AddWithValue("@Division", Session["div"].ToString());  // Get the division value from Session
                    cmd.Parameters.AddWithValue("@Finyr", Session["finyr"].ToString());

                    // Execute the query
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            // Check if the Total_Special_Budget is not null and retrieve the value
                            if (rdr["Total_Special_Budget"] != DBNull.Value)
                            {
                                decimal totalSpecialBudget = Convert.ToDecimal(rdr["Total_Special_Budget"]);
                                // Convert to string and assign to Label6
                                Label6.Text = totalSpecialBudget.ToString();  // Format as currency (optional)
                            }
                            else
                            {
                                Label6.Text = "0.00";  // Default value if there is no data
                            }
                        }
                    }
                }
            }

        }

        protected void Budgetdetails_Click(object sender, EventArgs e)
        {
            try
            {
                string department = Session["dept"]?.ToString();
                string division = Session["div"]?.ToString();
                string finYear = Session["finyr"]?.ToString();

                // Check if the session variables are valid
                if (string.IsNullOrEmpty(department) || string.IsNullOrEmpty(division) || string.IsNullOrEmpty(finYear))
                {
                    lblError.Visible = true;
                    lblError.Text = "Department, Division, or Fiscal Year information is missing.";
                    return;
                }

                // Query to get the budget from the BUDGET_MASTER table
                decimal budgetFromDB = 0;
                string selectQuery = @"
        SELECT [BUDGET] 
        FROM [BUDGET_MASTER] 
        WHERE [DEPARTMENT] = @Department 
        AND [DIVISION] = @Division 
        AND [FIN_YEAR] = @FinYear;";

                using (SqlConnection conn = new SqlConnection(Utilities._sConString))
                {
                    using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Department", department);
                        cmd.Parameters.AddWithValue("@Division", division);
                        cmd.Parameters.AddWithValue("@FinYear", finYear);

                        conn.Open();
                        var result = cmd.ExecuteScalar();
                        if (result == null)
                        {
                            lblalertpopup.Visible = true;
                            lblalertpopup.Text = "No budget found for the specified Department, Division, and Fiscal Year.";
                            //return;
                        }
                        budgetFromDB = Convert.ToDecimal(result);  // Ensure conversion is valid
                    }
                }

                // Convert textboxes to decimal values
                decimal dPjan = ConvertToDecimal(txtpjan.Text);
                decimal dPfeb = ConvertToDecimal(txtpfeb.Text);
                decimal dPmar = ConvertToDecimal(txtpmar.Text);
                decimal dPapr = ConvertToDecimal(txtpapr.Text);
                decimal dPmay = ConvertToDecimal(txtpmay.Text);
                decimal dPjune = ConvertToDecimal(txtpjune.Text);
                decimal dPjuly = ConvertToDecimal(txtpjuly.Text);
                decimal dPaug = ConvertToDecimal(txtpaug.Text);
                decimal dPsep = ConvertToDecimal(txtpsep.Text);
                decimal dPoct = ConvertToDecimal(txtpoct.Text);
                decimal dPnov = ConvertToDecimal(txtpnov.Text);
                decimal dPdec = ConvertToDecimal(txtpdec.Text);

                decimal TotalPlanned = dPjan + dPfeb + dPmar + dPapr + dPmay + dPjune + dPjuly + dPaug + dPsep + dPoct + dPnov + dPdec;

                if (TotalPlanned >= budgetFromDB)
                {
                    lblalertpopup.Visible = true;
                    lblalertpopup.Text = $"Total Planned Budget ({TotalPlanned}) does not match the budget in the system ({budgetFromDB}).";
                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);

                }
                else
                {
                    // Proceed with the update if the totals match
                    decimal dSjan = ConvertToDecimal(txtsjan.Text);
                    decimal dSfeb = ConvertToDecimal(txtsfeb.Text);
                    decimal dSmar = ConvertToDecimal(txtsmar.Text);
                    decimal dSapr = ConvertToDecimal(txtsapr.Text);
                    decimal dSmay = ConvertToDecimal(txtsmay.Text);
                    decimal dSjune = ConvertToDecimal(txtsjune.Text);
                    decimal dSjuly = ConvertToDecimal(txtsjuly.Text);
                    decimal dSaug = ConvertToDecimal(txtsaug.Text);
                    decimal dSsep = ConvertToDecimal(txtssep.Text);
                    decimal dSoct = ConvertToDecimal(txtsoct.Text);
                    decimal dSnov = ConvertToDecimal(txtsnov.Text);
                    decimal dSdec = ConvertToDecimal(txtsdec.Text);

                    string updateQuery = @"
            UPDATE [BUDGET_DETAILS]
            SET 
                [JAN_PLAN] = @JanPlan,
                [FEB_PLAN] = @FebPlan,
                [MAR_PLAN] = @MarPlan,
                [APRIL_PLAN] = @AprilPlan,
                [MAY_PLAN] = @MayPlan,
                [JUNE_PLAN] = @JunePlan,
                [JULY_PLAN] = @JulyPlan,
                [AUG_PLAN] = @AugPlan,
                [SEP_PLAN] = @SepPlan,
                [OCT_PLAN] = @OctPlan,
                [NOV_PLAN] = @NovPlan,
                [DEC_PLAN] = @DecPlan,
                [JAN_SPE] = @JanSpe,
                [FEB_SPE] = @FebSpe,
                [MAR_SPE] = @MarSpe,
                [APRIL_SPE] = @AprilSpe,
                [MAY_SPE] = @MaySpe,
                [JUNE_SPE] = @JuneSpe,
                [JULY_SPE] = @JulySpe,
                [AUG_SPE] = @AugSpe,
                [SEP_SPE] = @SepSpe,
                [OCT_SPE] = @OctSpe,
                [NOV_SPE] = @NovSpe,
                [DEC_SPE] = @DecSpe
            WHERE 
                [DEPARTMENT] = @Department
                AND [DIVISION] = @Division
                AND [FIN_YEAR] = @FinYear";

                    using (SqlConnection conn = new SqlConnection(Utilities._sConString))
                    {
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@JanPlan", dPjan);
                            cmd.Parameters.AddWithValue("@FebPlan", dPfeb);
                            cmd.Parameters.AddWithValue("@MarPlan", dPmar);
                            cmd.Parameters.AddWithValue("@AprilPlan", dPapr);
                            cmd.Parameters.AddWithValue("@MayPlan", dPmay);
                            cmd.Parameters.AddWithValue("@JunePlan", dPjune);
                            cmd.Parameters.AddWithValue("@JulyPlan", dPjuly);
                            cmd.Parameters.AddWithValue("@AugPlan", dPaug);
                            cmd.Parameters.AddWithValue("@SepPlan", dPsep);
                            cmd.Parameters.AddWithValue("@OctPlan", dPoct);
                            cmd.Parameters.AddWithValue("@NovPlan", dPnov);
                            cmd.Parameters.AddWithValue("@DecPlan", dPdec);

                            cmd.Parameters.AddWithValue("@JanSpe", dSjan);
                            cmd.Parameters.AddWithValue("@FebSpe", dSfeb);
                            cmd.Parameters.AddWithValue("@MarSpe", dSmar);
                            cmd.Parameters.AddWithValue("@AprilSpe", dSapr);
                            cmd.Parameters.AddWithValue("@MaySpe", dSmay);
                            cmd.Parameters.AddWithValue("@JuneSpe", dSjune);
                            cmd.Parameters.AddWithValue("@JulySpe", dSjuly);
                            cmd.Parameters.AddWithValue("@AugSpe", dSaug);
                            cmd.Parameters.AddWithValue("@SepSpe", dSsep);
                            cmd.Parameters.AddWithValue("@OctSpe", dSoct);
                            cmd.Parameters.AddWithValue("@NovSpe", dSnov);
                            cmd.Parameters.AddWithValue("@DecSpe", dSdec);

                            cmd.Parameters.AddWithValue("@Department", department);
                            cmd.Parameters.AddWithValue("@Division", division);
                            cmd.Parameters.AddWithValue("@FinYear", finYear);

                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                lblError.Visible = true;
                                lblError.Text = "Budget details updated successfully!";
                            }
                            else
                            {
                                lblError.Visible = true;
                                lblError.Text = "No records found to update.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Visible = true;
                lblError.Text = "Error occurred while updating budget details.";
                Utilities.LogErrors(ex);  // Log the error for debugging
            }
        }


        // Method to convert TextBox value to decimal



        //protected void Budgetdetails_Click(object sender, EventArgs e)
        //{
        //    string finyr = "";
        //    string div = "";
        //    string dept = "";
        //    decimal budget = 0;
        //    // Attempt to convert input strings to decimals; use 0 as a fallback if conversion fails
        //    decimal dPjan = ConvertToDecimal(txtpjan.Text);
        //    decimal dPfeb = ConvertToDecimal(txtpfeb.Text);
        //    decimal dPmar = ConvertToDecimal(txtpmar.Text);
        //    decimal dPapr = ConvertToDecimal(txtpapr.Text);
        //    decimal dPmay = ConvertToDecimal(txtpmay.Text);
        //    decimal dPjune = ConvertToDecimal(txtpjune.Text);
        //    decimal dPjuly = ConvertToDecimal(txtpjuly.Text);
        //    decimal dPaug = ConvertToDecimal(txtpaug.Text);
        //    decimal dPsep = ConvertToDecimal(txtpsep.Text);
        //    decimal dPoct = ConvertToDecimal(txtpoct.Text);
        //    decimal dPnov = ConvertToDecimal(txtpnov.Text);
        //    decimal dPdec = ConvertToDecimal(txtpdec.Text);

        //    decimal dSjan = ConvertToDecimal(txtsjan.Text);
        //    decimal dSfeb = ConvertToDecimal(txtsfeb.Text);
        //    decimal dSmar = ConvertToDecimal(txtsmar.Text);
        //    decimal dSapr = ConvertToDecimal(txtsapr.Text);
        //    decimal dSmay = ConvertToDecimal(txtsmay.Text);
        //    decimal dSjune = ConvertToDecimal(txtsjune.Text);
        //    decimal dSjuly = ConvertToDecimal(txtsjuly.Text);
        //    decimal dSaug = ConvertToDecimal(txtsaug.Text);
        //    decimal dSsep = ConvertToDecimal(txtssep.Text);
        //    decimal dSoct = ConvertToDecimal(txtsoct.Text);
        //    decimal dSnov = ConvertToDecimal(txtsnov.Text);
        //    decimal dSdec = ConvertToDecimal(txtsdec.Text);

        //    string selctqry = "select * from BUDGET_MASTER where ID='" + Session["SelectedID"] + "'";
        //    using (SqlDataReader rdr = Utilities.executeQuery(selctqry))
        //    {
        //        if (rdr.Read())
        //        {
        //            finyr = rdr["FIN_YEAR"].ToString();
        //            dept = rdr["DEPARTMENT"].ToString();
        //            div = rdr["DIVISION"].ToString();
        //            if (rdr["BUDGET"] != DBNull.Value)
        //            {
        //                budget = Convert.ToDecimal(rdr["BUDGET"]);
        //            }
        //        }
        //    }

        //    // Compare total Budget with Planned budget
        //    decimal totalPlannedBudget = dPjan + dPfeb + dPmar + dPapr + dPmay + dPjune + dPjuly + dPaug + dPsep + dPoct + dPnov + dPdec;
        //    if (totalPlannedBudget != budget)
        //    {
        //        lbalert.Text = "Planned Budget does not match the Total Budget...";

        //        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //        return;
        //    }
        //    else
        //    {
        //        string connectionString = Utilities._sConString;

        //        using (SqlConnection connection = new SqlConnection(connectionString))
        //        {
        //            try
        //            {
        //                connection.Open();

        //                string query = @"
        //                         INSERT INTO BUDGET_DETAILS (
        //                            FIN_YEAR, DEPARTMENT, DIVISION, JAN_PLAN, FEB_PLAN, MAR_PLAN, APRIL_PLAN,
        //                            MAY_PLAN, JUNE_PLAN, JULY_PLAN, AUG_PLAN, SEP_PLAN, OCT_PLAN, NOV_PLAN, DEC_PLAN,
        //                            JAN_SPE, FEB_SPE, MAR_SPE, APRIL_SPE, MAY_SPE, JUNE_SPE, JULY_SPE, AUG_SPE,
        //                            SEP_SPE, OCT_SPE, NOV_SPE, DEC_SPE,USERSTAMP,TIMESTAMP
        //                        ) VALUES (
        //                            @FinYear, @Department, @Division, @JanPlan, @FebPlan, @MarPlan, @AprilPlan,
        //                            @MayPlan, @JunePlan, @JulyPlan, @AugPlan, @SepPlan, @OctPlan, @NovPlan, @DecPlan,
        //                            @JanSpe, @FebSpe, @MarSpe, @AprilSpe, @MaySpe, @JuneSpe, @JulySpe, @AugSpe,
        //                            @SepSpe, @OctSpe, @NovSpe, @DecSpe,@USERSTAMP,@TIMESTAMP
        //                        )";

        //                using (SqlCommand cmd = new SqlCommand(query, connection))
        //                {
        //                    cmd.Parameters.AddWithValue("@FinYear", finyr);
        //                    cmd.Parameters.AddWithValue("@Department", dept);
        //                    cmd.Parameters.AddWithValue("@Division", div);

        //                    cmd.Parameters.AddWithValue("@JanPlan", dPjan);
        //                    cmd.Parameters.AddWithValue("@FebPlan", dPfeb);
        //                    cmd.Parameters.AddWithValue("@MarPlan", dPmar);
        //                    cmd.Parameters.AddWithValue("@AprilPlan", dPapr);
        //                    cmd.Parameters.AddWithValue("@MayPlan", dPmay);
        //                    cmd.Parameters.AddWithValue("@JunePlan", dPjune);
        //                    cmd.Parameters.AddWithValue("@JulyPlan", dPjuly);
        //                    cmd.Parameters.AddWithValue("@AugPlan", dPaug);
        //                    cmd.Parameters.AddWithValue("@SepPlan", dPsep);
        //                    cmd.Parameters.AddWithValue("@OctPlan", dPoct);
        //                    cmd.Parameters.AddWithValue("@NovPlan", dPnov);
        //                    cmd.Parameters.AddWithValue("@DecPlan", dPdec);

        //                    cmd.Parameters.AddWithValue("@JanSpe", dSjan);
        //                    cmd.Parameters.AddWithValue("@FebSpe", dSfeb);
        //                    cmd.Parameters.AddWithValue("@MarSpe", dSmar);
        //                    cmd.Parameters.AddWithValue("@AprilSpe", dSapr);
        //                    cmd.Parameters.AddWithValue("@MaySpe", dSmay);
        //                    cmd.Parameters.AddWithValue("@JuneSpe", dSjune);
        //                    cmd.Parameters.AddWithValue("@JulySpe", dSjuly);
        //                    cmd.Parameters.AddWithValue("@AugSpe", dSaug);
        //                    cmd.Parameters.AddWithValue("@SepSpe", dSsep);
        //                    cmd.Parameters.AddWithValue("@OctSpe", dSoct);
        //                    cmd.Parameters.AddWithValue("@NovSpe", dSnov);
        //                    cmd.Parameters.AddWithValue("@DecSpe", dSdec);
        //                    cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.ToString().Trim());
        //                    cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);

        //                    cmd.ExecuteNonQuery();
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Utilities.LogErrors(ex);
        //            }
        //        }
        //    }
        //    DetailGrid();

        //}

        protected void libjanuary_Click(object sender, EventArgs e)
        {
            if (txtpjan.Text.Trim() == txtJan.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtJan.Text);

                decimal plannedbudget = ConvertToDecimal(txtpjan.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpjan.Text) - ConvertToDecimal(txtJan.Text);

                decimal february = ConvertToDecimal(txtpfeb.Text) + (decimal)subtraction;

                string update_qry = "UPDATE [BUDGET_DETAILS] SET [JAN_PLAN] = '" + plannedbudget + "', [FEB_PLAN] = '" + february + "' WHERE DEPARTMENT = '" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";

                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                DetailGrid();

                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
      
        }

        protected void libfebruary_Click(object sender, EventArgs e)
        {
            if (txtpfeb.Text.Trim() == txtFeb.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtFeb.Text);

                decimal plannedbudget = ConvertToDecimal(txtpfeb.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpfeb.Text) - ConvertToDecimal(txtFeb.Text);

                decimal march = ConvertToDecimal(txtpmar.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [FEB_PLAN] ='" + plannedbudget + "' , [MAR_PLAN] ='" + march + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                DetailGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            
        }

        protected void libmarch_Click(object sender, EventArgs e)
        {
            if (txtpmar.Text.Trim() == txtMarch.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtMarch.Text);

                decimal plannedbudget = ConvertToDecimal(txtpmar.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpmar.Text) - ConvertToDecimal(txtMarch.Text);

                decimal april = ConvertToDecimal(txtpapr.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [MAR_PLAN] ='" + plannedbudget + "' , [APRIL_PLAN] ='" + april + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                DetailGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            
        }

        protected void libapril_Click(object sender, EventArgs e)
        {
            if (txtpapr.Text.Trim() == txtApril.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtApril.Text);

                decimal plannedbudget = ConvertToDecimal(txtpapr.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpapr.Text) - ConvertToDecimal(txtApril.Text);

                decimal may = ConvertToDecimal(txtpmay.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [APRIL_PLAN] ='" + plannedbudget + "' , [MAY_PLAN] ='" + may + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                DetailGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
        
        }

        protected void libmay_Click(object sender, EventArgs e)
        {
            if (txtpmay.Text.Trim() == txtMay.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtMay.Text);

                decimal plannedbudget = ConvertToDecimal(txtpmay.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpmay.Text) - ConvertToDecimal(txtMay.Text);

                decimal june = ConvertToDecimal(txtpjune.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [MAY_PLAN] ='" + plannedbudget + "' , [JUNE_PLAN] ='" + june + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                DetailGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
        
        }

        protected void libjune_Click(object sender, EventArgs e)
        {
            if (txtpjune.Text.Trim() == txtJune.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtJune.Text);

                decimal plannedbudget = ConvertToDecimal(txtpjune.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpjune.Text) - ConvertToDecimal(txtJune.Text);

                decimal july = ConvertToDecimal(txtpjuly.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [JUNE_PLAN] ='" + plannedbudget + "' , [JULY_PLAN] ='" + july + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);


                lbalert.Text = "Forwarded Successfully...";
                DetailGrid();
                Retrievedata();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
           
        }

        protected void libjuly_Click(object sender, EventArgs e)
        {
            if (txtpjuly.Text.Trim() == txtJuly.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtJuly.Text);

                decimal plannedbudget = ConvertToDecimal(txtpjuly.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpjuly.Text) - ConvertToDecimal(txtJuly.Text);

                decimal august = ConvertToDecimal(txtpaug.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [JULY_PLAN] ='" + plannedbudget + "' , [AUG_PLAN] ='" + august + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                DetailGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
        
        }

        protected void libaugust_Click(object sender, EventArgs e)
        {
            if (txtpaug.Text.Trim() == txtAugust.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtAugust.Text);

                decimal plannedbudget = ConvertToDecimal(txtpaug.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpaug.Text) - ConvertToDecimal(txtAugust.Text);

                decimal september = ConvertToDecimal(txtpsep.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [AUG_PLAN] ='" + plannedbudget + "' , [SEP_PLAN] ='" + september + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] +"'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            DetailGrid();

        }

        protected void libseptember_Click(object sender, EventArgs e)
        {
            if (txtpsep.Text.Trim() == txtSeptember.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtSeptember.Text);

                decimal plannedbudget = ConvertToDecimal(txtpsep.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpsep.Text) - ConvertToDecimal(txtSeptember.Text);

                decimal october = ConvertToDecimal(txtpoct.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [SEP_PLAN] ='" + plannedbudget + "' , [OCT_PLAN] ='" + october + "'  where DEPARTMENT='" + Session["dept"] + "' AND DIVISION = '" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            DetailGrid();

        }

        protected void liboctober_Click(object sender, EventArgs e)
        {
            lbalert.Visible = true;

            if (txtpoct.Text.Trim() == txtOctober.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else if(txtOctober.Text !="" && txtpoct.Text !="")
            {
                decimal actualbudget = ConvertToDecimal(txtOctober.Text);

                decimal plannedbudget = ConvertToDecimal(txtpoct.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpoct.Text) - ConvertToDecimal(txtOctober.Text);

                decimal november = ConvertToDecimal(txtpnov.Text) + (decimal)subtraction;

                string update_qry = "Update [BUDGET_DETAILS] set [OCT_PLAN]='" + plannedbudget + "'  , [NOV_PLAN]='" + november + "'  where DEPARTMENT='" + Session["dept"] + "' and DIVISION ='" + Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";

                Retrievedata();

                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            else
            {
                lbalert.Text = "Please enter the amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            DetailGrid();

        }

        protected void libnovember_Click(object sender, EventArgs e)
        {
            if (txtpnov.Text.Trim() == txtNovember.Text.Trim())
            {
                lbalert.Text = "You Can not Forward the Amount...";
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }
            else
            {
                decimal actualbudget = ConvertToDecimal(txtNovember.Text);

                decimal plannedbudget = ConvertToDecimal(txtpnov.Text);

                plannedbudget = (decimal)actualbudget;

                decimal subtraction = ConvertToDecimal(txtpnov.Text) - ConvertToDecimal(txtNovember.Text);

                decimal december = ConvertToDecimal(txtpdec.Text) + (decimal)subtraction;

                string update_qry ="Update [BUDGET_DETAILS] set [NOV_PLAN]='" + plannedbudget + "' , [DEC_PLAN] ='" + december + "'  where DEPARTMENT='" + Session["dept"] + "' and DIVISION ='"+ Session["div"] + "' AND FIN_YEAR = '" + Session["finyr"] + "'";
                SqlDataReader rdr = Utilities.executeQuery(update_qry);

                lbalert.Text = "Forwarded Successfully...";
                Retrievedata();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            DetailGrid();
        }


        private DataTable ReadExcel(string _sfilePath)
        {
            //DataTable dt = new DataTable();
            string _sconnectionString = "";
            string _ssheetName = "";
            try
            {
                // Use double quotes around the file path
                //_sconnectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\"{_sfilePath}\";Extended Properties='Excel 12.0;IMEX=1;'";

                //         _sconnectionString = _sfilePath.EndsWith(".xls")
                //? "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" + _sfilePath + ";Extended Properties='Excel 8.0;HDR=YES;IMEX=1;'"
                //: "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" + _sfilePath + ";Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1;'";


                //         using (OleDbConnection con = new OleDbConnection(_sconnectionString))
                //         {
                //             using (OleDbCommand cmd = new OleDbCommand())
                //             {
                //                 cmd.Connection = con;
                //                 con.Open();
                //                 System.Data.DataTable dtExcelSchema = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                //                 _ssheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                //                 con.Close();
                //             }
                //         }
                //         using (OleDbConnection con = new OleDbConnection(_sconnectionString))
                //         {
                //             using (OleDbCommand cmd = new OleDbCommand())
                //             {
                //                 using (OleDbDataAdapter oda = new OleDbDataAdapter())
                //                 {
                //                     cmd.CommandText = $"SELECT * FROM [{_ssheetName}]";
                //                     cmd.Connection = con;
                //                     con.Open();
                //                     oda.SelectCommand = cmd;
                //                     oda.Fill(dt);
                //                     con.Close();
                //                 }
                //             }
                //         }

                using (var package = new OfficeOpenXml.ExcelPackage(new FileInfo(_sfilePath)))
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
            catch (Exception ex)
            {

                Utilities.LogErrors(ex);
            }
            return dt;
        }

        protected void Download_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = "BudgetMasterDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("CustomerDetails");

                    // Set headers             
                    ws.Cells["A1"].Value = "Department";
                    ws.Cells["A2"].Value = "PURCHASE";
                    ws.Cells["A3"].Value = "PURCHASE";
                    ws.Cells["A4"].Value = "PURCHASE";
                    ws.Cells["A5"].Value = "SALES";
                    ws.Cells["A6"].Value = "PRODUCTION";
                    ws.Cells["A7"].Value = "MAINTENANCE";
                    ws.Cells["A8"].Value = "SYSTEM";
                    ws.Cells["A9"].Value = "HR";
                    ws.Cells["A10"].Value = "FINANCE";
                    ws.Cells["A11"].Value = "FINANCE";
                    ws.Cells["A12"].Value = "DEVELOPMENT";


                    ws.Cells["B1"].Value = "Division";    

                    ws.Cells["B2"].Value = "RM";
                    ws.Cells["B3"].Value = "VENDOR";
                    ws.Cells["B4"].Value = "GENERAL";
                    ws.Cells["B5"].Value = "CC";
                    ws.Cells["B6"].Value = "PRODUCTION";
                    ws.Cells["B7"].Value = "MAINTENANCE";
                    ws.Cells["B8"].Value = "IT";
                    ws.Cells["B9"].Value = "HR";
                    ws.Cells["B10"].Value = "FINANCE";
                    ws.Cells["B11"].Value = "COSTING";
                    ws.Cells["B12"].Value = "DEVELOPMENT";

                    ws.Cells["C1"].Value = "Budget";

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