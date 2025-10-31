using HSMI_E2MS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions; // Add for regex validation
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;
namespace IERP
{
    public partial class USER_MASTER : System.Web.UI.Page
    {
        private string[] privileges;

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            divDivision.Style["display"] = "none";
            divDivision.Visible = false;
            txtDivision.Visible = false;
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
            DetailGrid();
            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }
                BindDepartmentDropdown();
            }
            lbalert.Visible = false;

            //string accessRight;
            //accessRight = userrights();
            //if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            //{
            //    Save.Visible = false;
            //}
            //else if ((accessRight == null) || (accessRight == ""))
            //{

            //}
        }
        //protected string userrights()
        //{
        //    con.Open();
        //    string qry = "SELECT * FROM USER_MASTER where [USER_ID]='" + Session["id"] + "' ";
        //    SqlDataReader rdr = Utilities.executeQuery(qry);
        //    string userrights = null;
        //    string accessRight = null;
        //    if (rdr.Read())
        //    {
        //        userrights = rdr["WEBPRIVILEGE"].ToString();
        //        string[] privilege = userrights.Split(',');
        //        accessRight = privilege[3];
        //    }
        //    rdr.Close();
        //    con.Close();
        //    return accessRight;
        //}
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
            if (arr.Length < 80)
            {
                //Response.Write("Invalid privilege array length: " + arr.Length);
                return;
            }


            string permission = arr[1];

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

                if (privileges.Length < 65)
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid privilege array length for USER_ID {userId}: {privileges.Length}");
                    return;
                }

                string permission1 = privileges[2]; // Assuming permission is at index 0
                string permission2 = privileges[3]; // Assuming permission is at index 0

                // Access the ACTION column (index 4)
                TableCell actionCell = e.Row.Cells[4];

                // Find all LinkButtons in the cell
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

                // Identify buttons by CommandName
                LinkButton viewButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "view");
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "edit");
                LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");
                LinkButton privilegeButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "previledge1");

                // Set visibility based on permission
                if (editButton != null)
                {
                    editButton.Visible = permission1 == "3";
                }

                if (deleteButton != null)
                {
                    deleteButton.Visible = permission2 == "4";
                }

                if (privilegeButton != null)
                {
                    privilegeButton.Visible = permission1 == "3";
                }

                // View button is always visible (adjust if needed)
                if (viewButton != null)
                {
                    viewButton.Visible = true;
                }
            }
        }
        private void BindDepartmentDropdown()
        {
            string query = "SELECT DISTINCT ID, [DEPARTMENT_NAME] + ' | ' + [DIVISION_NAME] AS [DEPARTMENT_WITH_DIVISION] FROM DEPARTMENT_NAME";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    ddldept.DataSource = dt;
                    ddldept.DataTextField = "DEPARTMENT_WITH_DIVISION"; // What the user sees
                    ddldept.DataValueField = "ID";             // The unique value
                    ddldept.DataBind();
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

            // Add a default "Select" option
            ddldept.Items.Insert(0, new ListItem("Select Department", ""));
        }
        protected void ddldept_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDeptId = ddldept.SelectedValue;

            if (!string.IsNullOrEmpty(selectedDeptId))
            {
                // Query to get the division name for the selected department
                string query = "SELECT DIVISION_NAME FROM DEPARTMENT_NAME WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", selectedDeptId);

                    try
                    {
                        con.Open();
                        string divisionName = cmd.ExecuteScalar() as string;

                        // Set the value of the Division TextBox
                        if (!string.IsNullOrEmpty(divisionName))
                        {
                            txtDivision.Text = divisionName;
                        }
                        else
                        {
                            txtDivision.Text = string.Empty;
                        }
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
            else
            {
                // Clear the Division TextBox if no department is selected
                txtDivision.Text = string.Empty;
            }

        }

        protected void Save_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtusername.Text.Trim()))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter the User Name!";
                txtusername.Text = "";
                return;
            }
            if (string.IsNullOrWhiteSpace(ddldept.SelectedItem?.Text.Trim()))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select the Department!";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDivision.Text.Trim()))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select the Division!";
                txtDivision.Text = "";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtpwd.Text.Trim()))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter the Password!";
                txtpwd.Text = "";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtconpwd.Text.Trim()))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter the Confirm Password!";
                txtconpwd.Text = "";
                return;
            }
            string password = txtpwd.Text.Trim();
            if (password.Length <= 5)
            {
                lbalert.Visible = true;
                lbalert.Text = "Password must be more than 5 characters long!";
                return;
            }
            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9]+$"))
            {
                lbalert.Visible = true;
                lbalert.Text = "Password must contain only letters and numbers!";
                return;
            }
            if (txtpwd.Text != txtconpwd.Text)
            {
                lbalert.Visible = true;
                lbalert.Text = "Password and Confirm Password must match!";
                return;
            }

            // Validate password: alphanumeric and more than 5 characters
            if (!FileUpload1.HasFile)
            {
                lbalert.Visible = true;
                lbalert.Text = "Please upload a signature file!";
                return;
            }

            // Handle file upload for signature
            byte[] signatureData = null;
            if (FileUpload1.HasFile)
            {
                // Validate file size (5MB = 5 * 1024 * 1024 bytes)
                if (FileUpload1.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Signature file size exceeds 5MB limit!";
                    return;
                }
                // Validate file type
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
                string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Only JPG, JPEG, PNG, or GIF files are allowed!";
                    return;
                }
                using (var binaryReader = new BinaryReader(FileUpload1.PostedFile.InputStream))
                {
                    signatureData = binaryReader.ReadBytes(FileUpload1.PostedFile.ContentLength);
                }
            }

            string departmentValue = ddldept.SelectedItem?.Text;
            string onlyDepartment = departmentValue?.Split('|')[0].Trim().ToUpper() ?? "";

            // Use a new connection with 'using' to ensure proper disposal
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"]?.ConnectionString;
            if (string.IsNullOrEmpty(connectionString))
            {
                lbalert.Visible = true;
                lbalert.Text = "Database connection string is missing or invalid.";
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                    {
                        con.Open();
                    }

                    if (Save.Text == "Save")
                    {
                        // Check for duplicate username
                        string checkQuery = "SELECT COUNT(1) FROM USER_MASTER WHERE USER_NAME = @username";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        {
                            checkCmd.Parameters.AddWithValue("@username", txtusername.Text.ToUpper());
                            int count = (int)checkCmd.ExecuteScalar();
                            if (count > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = Alerts.SaveExists;
                                ClearForm();
                                return;
                            }
                        }

                        // Insert new record
                        string sqlQuery = "INSERT INTO USER_MASTER (USER_NAME, PASSWORD, PRIVILEGE, USER_DEPT, USER_DIV, STATUS, LOG_STATUS, USER_STAMP, TIMESTAMP, signature) " +
                                         "VALUES (@UserName, @Password, '', @UserDept, @UserDiv, '1', '1', @UserStamp, @Timestamp, @Signature)";
                        using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@UserName", txtusername.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@Password", password);
                            cmd.Parameters.AddWithValue("@UserDept", onlyDepartment);
                            cmd.Parameters.AddWithValue("@UserDiv", txtDivision.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                            // Explicitly specify the parameter type for signature
                            SqlParameter signatureParam = new SqlParameter("@Signature", SqlDbType.VarBinary, -1); // -1 for varbinary(max)
                            signatureParam.Value = signatureData ?? (object)DBNull.Value;
                            cmd.Parameters.Add(signatureParam);

                            cmd.ExecuteNonQuery();
                        }
                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;
                    }
                    else if (Save.Text == "Update")
                    {
                        // Update existing record
                        string sqlQuery = "UPDATE USER_MASTER SET " +
                                         "PASSWORD = @Password, " +
                                         "USER_DEPT = @UserDept, " +
                                         "USER_DIV = @UserDiv, " +
                                         "STATUS = '1', " +
                                         "LOG_STATUS = '', " +
                                         "USER_STAMP = @UserStamp, " +
                                         "TIMESTAMP = @Timestamp, " +
                                         "signature = @Signature " +
                                         "WHERE USER_NAME = @UserName";
                        using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@UserName", txtusername.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@Password", password);
                            cmd.Parameters.AddWithValue("@UserDept", onlyDepartment);
                            cmd.Parameters.AddWithValue("@UserDiv", txtDivision.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                            // Explicitly specify the parameter type for signature
                            SqlParameter signatureParam = new SqlParameter("@Signature", SqlDbType.VarBinary, -1); // -1 for varbinary(max)
                            signatureParam.Value = signatureData ?? (object)DBNull.Value;
                            cmd.Parameters.Add(signatureParam);

                            cmd.ExecuteNonQuery();
                        }
                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Updated;
                        Save.Text = "Save";
                        txtusername.ReadOnly = false;
                    }

                    ClearForm();
                    DetailGrid();
                }
                catch (Exception ex)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "An error occurred while saving user information: " + ex.Message;
                    Utilities.LogErrors(ex);
                }
            }
        }

        // Helper method to clear form fields
        private void ClearForm()
        {
            txtusername.Text = "";
            ddldept.SelectedIndex = -1;
            txtDivision.Text = "";
            txtpwd.Text = "";
            txtconpwd.Text = "";
        }
        protected void Clear_Click(object sender, EventArgs e)
        {
            txtusername.Text = "";
            ddldept.Text = "";
  
            txtDivision.Text = "";
            txtpwd.Text = "";
            txtconpwd.Text = "";
            txtpwd.TextMode = TextBoxMode.Password; // Temporarily set to SingleLine
            txtconpwd.TextMode = TextBoxMode.Password;
            DetailGrid();

        }

        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From USER_MASTER  ORDER BY USER_ID DESC ", con);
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

        protected void view_Command(object sender, CommandEventArgs e)
        {
            

            int i = Convert.ToInt32(e.CommandArgument);

            con.Open();
            SqlCommand cmd = new SqlCommand("select * from USER_MASTER where USER_ID= '" + i + "'", con);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                lbuser.Text = reader["USER_NAME"].ToString();
                lbdept.Text = reader["USER_DEPT"].ToString();
                //lbdisname.Text = reader["DISPLAY_NAME"].ToString();
                lbdivision.Text = reader["USER_DIV"].ToString();

                // Show the password
                lbpwd.Text = reader["PASSWORD"].ToString();
                lbconpwd.Text = reader["PASSWORD"].ToString();

            }
            con.Close();
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal2();", true);


            DetailGrid();
            //}
        }
        protected void edit_Command(object sender, CommandEventArgs e)
        {

                int i = Convert.ToInt32(e.CommandArgument);

                // Open the connection
                con.Open();

                // First, retrieve the user data
                SqlCommand cmd = new SqlCommand("SELECT * FROM USER_MASTER WHERE USER_ID = @UserID", con);
                cmd.Parameters.AddWithValue("@UserID", i);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Populate fields with the user data
                    txtusername.Text = reader["USER_NAME"].ToString();
               
                    txtDivision.Text = reader["USER_DIV"].ToString();

                    // Set the password fields
                    txtpwd.TextMode = TextBoxMode.SingleLine; // Temporarily set to SingleLine
                    txtconpwd.TextMode = TextBoxMode.SingleLine;
                    txtpwd.Text = reader["PASSWORD"].ToString();
                    txtconpwd.Text = reader["PASSWORD"].ToString();

                    // Get the department and division data and concatenate
                    string deptAndDiv = reader["USER_DEPT"].ToString() + " | " + reader["USER_DIV"].ToString();

                    // Close the reader since we are done with it
                    reader.Close();

                    // Now execute the second query to get the ID from DEPARTMENT_NAME
                    SqlCommand cmdDeptDiv = new SqlCommand("SELECT DISTINCT ID FROM DEPARTMENT_NAME WHERE [DEPARTMENT_NAME] + ' | ' + [DIVISION_NAME] = @DeptAndDiv", con);
                    cmdDeptDiv.Parameters.AddWithValue("@DeptAndDiv", deptAndDiv);

                    SqlDataReader deptReader = cmdDeptDiv.ExecuteReader();

                    if (deptReader.Read())
                    {
                        // Set the DataValueField and SelectedItem
                        ddldept.DataValueField = "ID";
                        ddldept.SelectedValue = deptReader["ID"].ToString();
                    }

                    // Close the department reader
                    deptReader.Close();
                }

                // Close the connection
                con.Close();

                // Open the modal for editing
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);

                // Refresh the grid (you might want to modify this method to reload data)
                DetailGrid();

                // Change the save button text to "Update"
                Save.Text = "Update";
            }
            
        

        protected void delete_Command(object sender, CommandEventArgs e)
        {

                
                    int i = Convert.ToInt32(e.CommandArgument);
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from USER_MASTER where USER_ID = '" + i + "'", con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    lbalert.Text = Alerts.deleted;
                    DetailGrid();
                
            

        }

        //public void check()
        //{
        //    clientmaster.Checked = false;
        //    partmaster.Checked = false;
        //    transmaster.Checked = false;
        //    usermaster.Checked = false;
        //    taxmaster.Checked = false;
        //    pricemaster.Checked = false;
        //    budgetmaster.Checked = false;
        //    cb_DigitalSignature.Checked = false;
        //    trollymaster.Checked = false;
        //    departmentmaster.Checked = false;
        //    cb_im_toolStripMenuItem7.Checked = false;
        //    bom.Checked = false;

        //    //purchase web
        //    dccreation.Checked = false;
        //    manualgr.Checked = false;
        //    purchaseorder.Checked = false;
        //    servicedccreation.Checked = false;
        //    vendorgr.Checked = false;
        //    purchaserequest.Checked = false;
        //    nonpogr.Checked = false;
        //    purchase1.Checked = false;
        //    purchase2.Checked = false;
        //    purchase3.Checked = false;

        //    //purchase win
        //    cb_po_partsPOToolStripMenuItem.Checked = false;
        //    cb_po_editToolStripMenuItem.Checked = false;
        //    cb_po_authToolStripMenuItem.Checked = false;

        //    //production
        //    production1.Checked = false;
        //    production2.Checked = false;
        //    production3.Checked = false;

        //    //finished goods
        //    cb_FG_toolStripMenuItem6.Checked = false;
        //    cb_fg_man_toolStripMenuItem9.Checked = false;
        //    cb_mat_adj_ToolStripMenuItem.Checked = false;
        //    FG_deletechk.Checked = false;

        //    //sales
        //    cb_multipart_toolStripMenuItem10.Checked = false;
        //    cb_rejection_inv_rejectionInvoiceToolStripMenuItem.Checked = false;
        //    cb_dir_sales_ToolStripMenuItem.Checked = false;
        //    qrscann_check.Checked = false;
        //    mobile_check.Checked = false;
        //    mes_chk.Checked = false;

        //    //DC
        //    cb_outwardDC.Checked = false;
        //    cb_dc_mnu.Checked = false;
        //    dc_cancel.Checked = false;

        //    //Receipt
        //    cb_gate_gateEntryToolStripMenuItem.Checked = false;
        //    cb_acknowldg_acknowledgementToolStripMenuItem.Checked = false;
        //    cb_empty_trip_toolStripMenuItem8.Checked = false;
        //    cb_emptyTrip.Checked = false;
        //    cb_gateEntry.Checked = false;
        //    cb_grApproval.Checked = false;
        //    cb_TruckTrip.Checked = false;
        //    TruckTripRegReport_chk.Checked = false;
        //    cb_RegisterDetails.Checked = false;
        //    reportedit_chk.Checked = false;
        //    cb_TripCost.Checked = false;

        //    //IRP
        //    chkIrpCredentials.Checked = false;
        //    ChkIrpMaster.Checked = false;
        //    ChkCancelIRN.Checked = false;
        //    ChkIrnVerification.Checked = false;
        //    ChkManualIrpPost.Checked = false;
        //    chkGstinDetails.Checked = false;
        //    chkManualGenerateEwayBill.Checked = false;
        //    chkCancelEwayBill.Checked = false;
        //    chkManPushInvData.Checked = false;
        //    cb_IRP_StatusReport.Checked = false;
        //    cb_manualDS.Checked = false;
        //    chkAPIPost.Checked = false;
        //    //SAP Entry
        //    cb_sAPENTRYToolStripMenuItem.Checked = false;
        //    cb_printID.Checked = false;

        //    //Status updater
        //    cb_status_updater_ToolStripMenuItem1.Checked = false;
        //    cb_paymentStatus.Checked = false;

        //    //Reports
        //    cb_reports_toolStripMenuItem13.Checked = false;
        //    cb_reprint_invoiceToolStripMenuItem.Checked = false;
        //}

        //protected void previledge_Command(object sender, CommandEventArgs e)
        //{
        //    try
        //    {
        //        string accessRight;
        //        accessRight = userrights();
        //        if (accessRight == "3" || accessRight == "5" || accessRight == "7" || accessRight == "0")
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = "You dont have permission to Edit!";
        //            DetailGrid();
        //            return;
        //        }
        //        else
        //        {
        //            check();
        //            int i = Convert.ToInt32(e.CommandArgument);
        //            con.Open();
        //            SqlCommand cmd = new SqlCommand("select * from USER_MASTER where USER_ID= '" + i + "'", con);
        //            SqlDataReader reader = cmd.ExecuteReader();
        //            if (reader.Read())
        //            {
        //                Session["usernames"] = reader["USER_NAME"].ToString();


        //                // Check if the userDept is "sales" and set the relevant checkboxes to true

        //            }
        //            con.Close();
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal3();", true);

        //            string query = "Select PRIVILEGE,USER_DEPT from USER_MASTER where USER_NAME = '" + Session["usernames"].ToString().Trim() + "' and STATUS ='1' ";
        //            SqlDataReader rdr = Utilities.executeQuery(query);
        //            //string a = "";
        //            if (rdr.Read())
        //            {
        //                string userDept = rdr["USER_DEPT"].ToString();
        //                string str = rdr["PRIVILEGE"].ToString();
        //                string[] a = str.Split(',');
        //                if (str == "")
        //                {
        //                    if (userDept == "SALES")
        //                    {
        //                        cb_multipart_toolStripMenuItem10.Checked = true;
        //                        cb_rejection_inv_rejectionInvoiceToolStripMenuItem.Checked = true;
        //                        cb_dir_sales_ToolStripMenuItem.Checked = true;
        //                        qrscann_check.Checked = true;
        //                        mobile_check.Checked = true;
        //                        mes_chk.Checked = true;


        //                    }
        //                    if (userDept == "PRODUCTION")
        //                    {
        //                        production1.Checked = true;
        //                        production2.Checked = true;
        //                        production3.Checked = true;

        //                    }
        //                    if (userDept == "PURCHASE")
        //                    {
        //                        dccreation.Checked = true;
        //                        manualgr.Checked = true;
        //                        purchaseorder.Checked = true;
        //                        servicedccreation.Checked = true;
        //                        vendorgr.Checked = true;
        //                        purchaserequest.Checked = true;
        //                        nonpogr.Checked = true;
        //                        purchase1.Checked = true;
        //                        purchase2.Checked = true;
        //                        purchase3.Checked = true;
        //                        cb_po_partsPOToolStripMenuItem.Checked = true;
        //                        cb_po_editToolStripMenuItem.Checked = true;
        //                        cb_po_authToolStripMenuItem.Checked = true;

        //                        //return;

        //                    }
        //                    if (userDept == "MASTER")
        //                    {
        //                        clientmaster.Checked = true;
        //                        partmaster.Checked = true;
        //                        transmaster.Checked = true;
        //                        usermaster.Checked = true;
        //                        taxmaster.Checked = true;
        //                        pricemaster.Checked = true;
        //                        budgetmaster.Checked = true;
        //                        cb_DigitalSignature.Checked = true;
        //                        trollymaster.Checked = true;
        //                        departmentmaster.Checked = true;
        //                        cb_im_toolStripMenuItem7.Checked = true;
        //                        bom.Checked = true;
        //                    }

        //                    //check();
        //                    return;
        //                }

        //                else
        //                {
        //                    try
        //                    {
        //                        if (a[0] == "1")
        //                        {
        //                            clientmaster.Checked = true;
        //                        }
        //                        else if (a[0] == "0")
        //                        {
        //                            clientmaster.Checked = false;
        //                        }
        //                        if (a[1] == "1")
        //                        {
        //                            partmaster.Checked = true;
        //                        }
        //                        else if (a[1] == "0")
        //                        {
        //                            partmaster.Checked = false;
        //                        }
        //                        if (a[2] == "1")
        //                        {
        //                            transmaster.Checked = true;
        //                        }
        //                        else if (a[2] == "0")
        //                        {
        //                            transmaster.Checked = false;
        //                        }
        //                        if (a[3] == "1")
        //                        {
        //                            usermaster.Checked = true;
        //                        }
        //                        else if (a[3] == "0")
        //                        {
        //                            usermaster.Checked = false;
        //                        }
        //                        if (a[4] == "1")
        //                        {
        //                            cb_FG_toolStripMenuItem6.Checked = true;
        //                        }
        //                        else if (a[4] == "0")
        //                        {
        //                            cb_FG_toolStripMenuItem6.Checked = false;
        //                        }
        //                        if (a[5] == "1")
        //                        {
        //                            cb_im_toolStripMenuItem7.Checked = true;
        //                        }
        //                        else if (a[5] == "0")
        //                        {
        //                            cb_im_toolStripMenuItem7.Checked = false;
        //                        }
        //                        if (a[6] == "1")
        //                        {
        //                            cb_multipart_toolStripMenuItem10.Checked = true;
        //                        }
        //                        else if (a[6] == "0")
        //                        {
        //                            cb_multipart_toolStripMenuItem10.Checked = false;
        //                        }
        //                        if (a[7] == "1")
        //                        {
        //                            cb_mat_adj_ToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[7] == "0")
        //                        {
        //                            cb_mat_adj_ToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[8] == "1")
        //                        {
        //                            cb_po_partsPOToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[8] == "0")
        //                        {
        //                            cb_po_partsPOToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[9] == "1")
        //                        {
        //                            cb_empty_trip_toolStripMenuItem8.Checked = true;
        //                        }
        //                        else if (a[9] == "0")
        //                        {
        //                            cb_empty_trip_toolStripMenuItem8.Checked = false;
        //                        }
        //                        if (a[10] == "1")
        //                        {
        //                            cb_dir_sales_ToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[10] == "0")
        //                        {
        //                            cb_dir_sales_ToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[11] == "1")
        //                        {
        //                            cb_fg_man_toolStripMenuItem9.Checked = true;
        //                        }
        //                        else if (a[11] == "0")
        //                        {
        //                            cb_fg_man_toolStripMenuItem9.Checked = false;
        //                        }
        //                        if (a[12] == "1")
        //                        {
        //                            cb_status_updater_ToolStripMenuItem1.Checked = true;
        //                        }
        //                        else if (a[12] == "0")
        //                        {
        //                            cb_status_updater_ToolStripMenuItem1.Checked = false;
        //                        }
        //                        if (a[13] == "1")
        //                        {
        //                            cb_po_authToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[13] == "0")
        //                        {
        //                            cb_po_authToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[14] == "1")
        //                        {
        //                            cb_rejection_inv_rejectionInvoiceToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[14] == "0")
        //                        {
        //                            cb_rejection_inv_rejectionInvoiceToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[15] == "1" )
        //                        {
        //                            cb_reprint_invoiceToolStripMenuItem.Checked = true;
        //                            //cb_reports_toolStripMenuItem13.Checked = true;
        //                        }
        //                        else if (a[15] == "0" )
        //                        {
        //                            cb_reprint_invoiceToolStripMenuItem.Checked = false;
        //                            //cb_reports_toolStripMenuItem13.Checked = false;
        //                        }
        //                        if (a[16] == "1")
        //                        {
        //                            cb_gate_gateEntryToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[16] == "0")
        //                        {
        //                            cb_gate_gateEntryToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[17] == "1")
        //                        {
        //                            cb_acknowldg_acknowledgementToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[17] == "0")
        //                        {
        //                            cb_acknowldg_acknowledgementToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[18] == "1" )
        //                        {
        //                            cb_reports_toolStripMenuItem13.Checked = true;
        //                            //cb_reprint_invoiceToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[18] == "0" )
        //                        {
        //                            cb_reports_toolStripMenuItem13.Checked = false;
        //                            //cb_reprint_invoiceToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[19] == "1")                                               // Tax Master
        //                        {
        //                            taxmaster.Checked = true;
        //                        }
        //                        else if (a[19] == "0")
        //                        {
        //                            taxmaster.Checked = false;
        //                        }
        //                        if (a[20] == "1")
        //                        {
        //                            cb_po_editToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[20] == "0")
        //                        {
        //                            cb_po_editToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[21] == "1")
        //                        {
        //                            cb_sAPENTRYToolStripMenuItem.Checked = true;
        //                        }
        //                        else if (a[21] == "0")
        //                        {
        //                            cb_sAPENTRYToolStripMenuItem.Checked = false;
        //                        }
        //                        if (a[22] == "1")
        //                        {
        //                            cb_dc_mnu.Checked = true;
        //                        }
        //                        else if (a[22] == "0")
        //                        {
        //                            cb_dc_mnu.Checked = false;
        //                        }
        //                        if (a[23] == "1")
        //                        {
        //                            dc_cancel.Checked = true;
        //                        }
        //                        else if (a[23] == "0")
        //                        {
        //                            dc_cancel.Checked = false;
        //                        }
        //                        if (a[24] == "1")
        //                        {
        //                            chkAPIPost.Checked = true;
        //                        }
        //                        else if (a[24] == "0")
        //                        {
        //                            chkAPIPost.Checked = false;
        //                        }
        //                        if (a[25] == "1")
        //                        {
        //                            chkIrpCredentials.Checked = true;
        //                        }
        //                        else if (a[25] == "0")
        //                        {
        //                            chkIrpCredentials.Checked = false;
        //                        }
        //                        if (a[26] == "1")
        //                        {
        //                            ChkIrpMaster.Checked = true;
        //                        }
        //                        else if (a[26] == "0")
        //                        {
        //                            ChkIrpMaster.Checked = false;
        //                        }
        //                        if (a[27] == "1")
        //                        {
        //                            ChkCancelIRN.Checked = true;
        //                        }
        //                        else if (a[27] == "0")
        //                        {
        //                            ChkCancelIRN.Checked = false;
        //                        }
        //                        if (a[28] == "1")
        //                        {
        //                            ChkIrnVerification.Checked = true;
        //                        }
        //                        else if (a[28] == "0")
        //                        {
        //                            ChkIrnVerification.Checked = false;
        //                        }
        //                        if (a[29] == "1")
        //                        {
        //                            ChkManualIrpPost.Checked = true;
        //                        }
        //                        else if (a[29] == "0")
        //                        {
        //                            ChkManualIrpPost.Checked = false;
        //                        }
        //                        if (a[30] == "1")
        //                        {
        //                            chkManualGenerateEwayBill.Checked = true;
        //                        }
        //                        else if (a[30] == "0")
        //                        {
        //                            chkManualGenerateEwayBill.Checked = false;
        //                        }
        //                        if (a[31] == "1")
        //                        {
        //                            chkCancelEwayBill.Checked = true;
        //                        }
        //                        else if (a[31] == "0")
        //                        {
        //                            chkCancelEwayBill.Checked = false;
        //                        }
        //                        if (a[32] == "1")
        //                        {
        //                            chkGstinDetails.Checked = true;
        //                        }
        //                        else if (a[32] == "0")
        //                        {
        //                            chkGstinDetails.Checked = false;
        //                        }
        //                        if (a[33] == "1")
        //                        {
        //                            chkManPushInvData.Checked = true;
        //                        }
        //                        else if (a[33] == "0")
        //                        {
        //                            chkManPushInvData.Checked = false;
        //                        }
        //                        if (a[34] == "1")                                               // Digital Signature Master
        //                        {
        //                            cb_DigitalSignature.Checked = true;
        //                        }
        //                        else if (a[34] == "0")
        //                        {
        //                            cb_DigitalSignature.Checked = false;
        //                        }
        //                        if (a[35] == "1")                                                //Empty Trip                           
        //                        {
        //                            cb_emptyTrip.Checked = true;
        //                        }
        //                        else if (a[35] == "0")
        //                        {
        //                            cb_emptyTrip.Checked = false;
        //                        }
        //                        if (a[36] == "1")                                                //Gate Entry                               
        //                        {
        //                            cb_gateEntry.Checked = true;
        //                        }
        //                        else if (a[36] == "0")
        //                        {
        //                            cb_gateEntry.Checked = false;
        //                        }
        //                        if (a[37] == "1")                                                //GR Approval                               
        //                        {
        //                            cb_grApproval.Checked = true;
        //                        }
        //                        else if (a[37] == "0")
        //                        {
        //                            cb_grApproval.Checked = false;
        //                        }
        //                        if (a[38] == "1")                                                //IRP  Status  Report                                
        //                        {
        //                            cb_IRP_StatusReport.Checked = true;
        //                        }
        //                        else if (a[38] == "0")
        //                        {
        //                            cb_IRP_StatusReport.Checked = false;
        //                        }
        //                        if (a[39] == "1")                                                 //Manual DS                           
        //                        {
        //                            cb_manualDS.Checked = true;
        //                        }
        //                        else if (a[39] == "0")
        //                        {
        //                            cb_manualDS.Checked = false;
        //                        }
        //                        if (a[40] == "1")                                                 //Payment Status                    
        //                        {
        //                            cb_paymentStatus.Checked = true;
        //                        }
        //                        else if (a[40] == "0")
        //                        {
        //                            cb_paymentStatus.Checked = false;
        //                        }
        //                        if (a[41] == "1")                                                 //Outward DC                   
        //                        {
        //                            cb_outwardDC.Checked = true;
        //                        }
        //                        else if (a[41] == "0")
        //                        {
        //                            cb_outwardDC.Checked = false;
        //                        }
        //                        if (a[42] == "1")                                                 // Print PartID Label                           
        //                        {
        //                            cb_printID.Checked = true;
        //                        }
        //                        else if (a[42] == "0")
        //                        {
        //                            cb_printID.Checked = false;
        //                        }
        //                        if (a[43] == "1")                                                 // Trip Cost                        
        //                        {
        //                            cb_TripCost.Checked = true;
        //                        }
        //                        else if (a[43] == "0")
        //                        {
        //                            cb_TripCost.Checked = false;
        //                        }
        //                        if (a[44] == "1")                                                 // Truck Trip Register                      
        //                        {
        //                            cb_TruckTrip.Checked = true;
        //                        }
        //                        else if (a[44] == "0")
        //                        {
        //                            cb_TruckTrip.Checked = false;
        //                        }
        //                        if (a[45] == "1")                                                 // Truck Trip Register  report                     
        //                        {
        //                            TruckTripRegReport_chk.Checked = true;
        //                        }
        //                        else if (a[45] == "0")
        //                        {
        //                            TruckTripRegReport_chk.Checked = false;
        //                        }
        //                        if (a[46] == "1")                                                 // Truck Trip Register detail                
        //                        {
        //                            cb_RegisterDetails.Checked = true;
        //                        }
        //                        else if (a[46] == "0")
        //                        {
        //                            cb_RegisterDetails.Checked = false;
        //                        }
        //                        if (a[47] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            reportedit_chk.Checked = true;
        //                        }
        //                        else if (a[47] == "0")
        //                        {
        //                            reportedit_chk.Checked = false;
        //                        }
        //                        if (a[48] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            FG_deletechk.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[48] == "0")
        //                        {
        //                            FG_deletechk.Checked = false;
        //                        }
        //                        if (a[49] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            qrscann_check.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[49] == "0")
        //                        {
        //                            qrscann_check.Checked = false;
        //                        }
        //                        if (a[50] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            mobile_check.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[50] == "0")
        //                        {
        //                            mobile_check.Checked = false;
        //                        }
        //                        if (a[51] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            mes_chk.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[51] == "0")
        //                        {
        //                            mes_chk.Checked = false;
        //                        }
        //                        if (a[52] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            pricemaster.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[52] == "0")
        //                        {
        //                            pricemaster.Checked = false;
        //                        }
        //                        if (a[53] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            budgetmaster.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[53] == "0")
        //                        {
        //                            budgetmaster.Checked = false;
        //                        }
        //                        if (a[54] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            trollymaster.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[54] == "0")
        //                        {
        //                            trollymaster.Checked = false;
        //                        }
        //                        if (a[55] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            departmentmaster.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[55] == "0")
        //                        {
        //                            departmentmaster.Checked = false;
        //                        }
        //                        if (a[56] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            dccreation.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[56] == "0")
        //                        {
        //                            dccreation.Checked = false;
        //                        }
        //                        if (a[57] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            manualgr.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[57] == "0")
        //                        {
        //                            manualgr.Checked = false;
        //                        }
        //                        if (a[58] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            purchaseorder.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[58] == "0")
        //                        {
        //                            purchaseorder.Checked = false;
        //                        }
        //                        if (a[59] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            servicedccreation.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[59] == "0")
        //                        {
        //                            servicedccreation.Checked = false;
        //                        }
        //                        if (a[60] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            vendorgr.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[60] == "0")
        //                        {
        //                            vendorgr.Checked = false;
        //                        }
        //                        if (a[61] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            purchaserequest.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[61] == "0")
        //                        {
        //                            purchaserequest.Checked = false;
        //                        }
        //                        if (a[62] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            nonpogr.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[62] == "0")
        //                        {
        //                            nonpogr.Checked = false;
        //                        }
        //                        if (a[63] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            production1.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[63] == "0")
        //                        {
        //                            production1.Checked = false;
        //                        }
        //                        if (a[64] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            production2.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[64] == "0")
        //                        {
        //                            production2.Checked = false;
        //                        }
        //                        if (a[65] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            production3.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[65] == "0")
        //                        {
        //                            production3.Checked = false;
        //                        }
        //                        if (a[66] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            bom.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[66] == "0")
        //                        {
        //                            bom.Checked = false;
        //                        }
        //                        if (a[67] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            purchase1.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[67] == "0")
        //                        {
        //                            purchase1.Checked = false;
        //                        }
        //                        if (a[68] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            purchase2.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[68] == "0")
        //                        {
        //                            purchase2.Checked = false;
        //                        }
        //                        if (a[69] == "1")                                                 // Truck Trip Edit              
        //                        {
        //                            purchase3.Checked = true;                                   //FG Entry
        //                        }
        //                        else if (a[69] == "0")
        //                        {
        //                            purchase3.Checked = false;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {

        //                    }

        //                }


        //            }
        //            rdr.Close();
        //        }


        //    }
        //    catch (Exception ex)
        //    {


        //    }
        //}

        //protected void but_Click(object sender, EventArgs e)
        //{
        //    con.Open();
        //    string prvlgs = "";
        //    //try
        //    //{
        //    if (clientmaster.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = "1";
        //    }
        //    else
        //    {
        //        prvlgs = "0";
        //    }
        //    if (partmaster.Checked == true)  // 1 user master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (transmaster.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (usermaster.Checked == true)   // 2 plant master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_FG_toolStripMenuItem6.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_im_toolStripMenuItem7.Checked == true)  // 3 rfc
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_multipart_toolStripMenuItem10.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_mat_adj_ToolStripMenuItem.Checked == true)    // 4 department
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_po_partsPOToolStripMenuItem.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_empty_trip_toolStripMenuItem8.Checked == true)  // 5 asn based
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_dir_sales_ToolStripMenuItem.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_fg_man_toolStripMenuItem9.Checked == true) // 6 po based
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_status_updater_ToolStripMenuItem1.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_po_authToolStripMenuItem.Checked == true)  // 7 other gatein
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_rejection_inv_rejectionInvoiceToolStripMenuItem.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_reprint_invoiceToolStripMenuItem.Checked == true)  // 8 inward based
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_gate_gateEntryToolStripMenuItem.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_acknowldg_acknowledgementToolStripMenuItem.Checked == true)  // 9 sales po
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_reports_toolStripMenuItem13.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (taxmaster.Checked == true)  // 10 dc others
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_po_editToolStripMenuItem.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_sAPENTRYToolStripMenuItem.Checked == true)    // 11 dc creation
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_dc_mnu.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (dc_cancel.Checked == true)    // 11 dc creation
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (chkAPIPost.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (chkIrpCredentials.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (ChkIrpMaster.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (ChkCancelIRN.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (ChkIrnVerification.Checked == true)  // 1 user master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (ChkManualIrpPost.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (chkManualGenerateEwayBill.Checked == true)   // 2 plant master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (chkCancelEwayBill.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (chkGstinDetails.Checked == true)  // 3 rfc
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (chkManPushInvData.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_DigitalSignature.Checked == true)    // 4 department
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_emptyTrip.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_gateEntry.Checked == true)  // 5 asn based
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_grApproval.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_IRP_StatusReport.Checked == true) // 6 po based
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_manualDS.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_paymentStatus.Checked == true)  // 7 other gatein
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_outwardDC.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_printID.Checked == true)  // 8 inward based
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_TripCost.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_TruckTrip.Checked == true)  // 9 sales po
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (TruckTripRegReport_chk.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (cb_RegisterDetails.Checked == true)  // 10 dc others
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (reportedit_chk.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (FG_deletechk.Checked == true)    // 11 dc creation
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (qrscann_check.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (mobile_check.Checked == true)    // 11 dc creation
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (mes_chk.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (pricemaster.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (budgetmaster.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (trollymaster.Checked == true)  // 8 inward based
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (departmentmaster.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (dccreation.Checked == true)  // 9 sales po
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (manualgr.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (purchaseorder.Checked == true)  // 10 dc others
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (servicedccreation.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (vendorgr.Checked == true)    // 11 dc creation
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (purchaserequest.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (nonpogr.Checked == true)    // 11 dc creation
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (production1.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (production2.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (production3.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (bom.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (purchase1.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (purchase2.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    if (purchase3.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    SqlCommand cmd = new SqlCommand("Update USER_MASTER set PRIVILEGE= '" + prvlgs + "' where USER_NAME= '" + Session["usernames"].ToString().Trim() + "'", con);
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //    lbalert.Visible = true;
        //    lbalert.Text = "Privilege Added!";
        //    DetailGrid();
        //    //}
        //    //catch (Exception ex)
        //    //{

        //    //}
        //}

        //protected void previledge1_Command(object sender, CommandEventArgs e)
        //{
        //    try
        //    {
        //        string accessRight;
        //        accessRight = userrights();
        //        if (accessRight == "3" || accessRight == "5" || accessRight == "7" || accessRight == "0")
        //        {
        //            lbalert.Visible = true;
        //            lbalert.Text = "You dont have permission to Edit!";
        //            DetailGrid();
        //            return;
        //        }
        //        else
        //        {
        //            check1();
        //            int i = Convert.ToInt32(e.CommandArgument);
        //            con.Open();
        //            SqlCommand cmd = new SqlCommand("select * from USER_MASTER where USER_ID= '" + i + "'", con);
        //            SqlDataReader reader = cmd.ExecuteReader();
        //            if (reader.Read())
        //            {
        //                Session["usernames"] = reader["USER_NAME"].ToString();


        //                // Check if the userDept is "sales" and set the relevant checkboxes to true

        //            }
        //            con.Close();
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal2();", true);

        //            string query = "Select WEBPRIVILEGE,USER_DEPT from USER_MASTER where USER_NAME = '" + Session["usernames"].ToString().Trim() + "' and STATUS ='1' ";
        //            SqlDataReader rdr = Utilities.executeQuery(query);
        //            //string a = "";
        //            if (rdr.Read())
        //            {
        //                //string userDept = rdr["USER_DEPT"].ToString();
        //                string str = rdr["WEBPRIVILEGE"].ToString();
        //                string[] a = str.Split(',');

        //                if (str == "")
        //                {
        //                    //masters
        //                    clientmaster_chkb.Checked = false;
        //                    partmaster_chkb.Checked = false;
        //                    transportmaster_chkb.Checked = false;
        //                    usermaster_chkb.Checked = false;
        //                    taxmaster_chkb.Checked = false;
        //                    pricemaster_chkb.Checked = false;
        //                    budgetmaster_chkb.Checked = false;
        //                    dsmaster_chkb.Checked = false;
        //                    trollymaster_chkb.Checked = false;
        //                    bom_chkb.Checked = false;
        //                    //departmentmaster_chkb.Checked = false;

        //                    CheckBox2.Checked = false;
        //                    CheckBox4.Checked = false;
        //                    CheckBox6.Checked = false;
        //                    CheckBox8.Checked = false;
        //                    CheckBox10.Checked = false;
        //                    CheckBox12.Checked = false;
        //                    CheckBox14.Checked = false;
        //                    CheckBox16.Checked = false;
        //                    CheckBox18.Checked = false;
        //                    CheckBox21.Checked = false;
        //                    //CheckBox20.Checked = false;

        //                    CheckBox1.Checked = false;
        //                    CheckBox5.Checked = false;
        //                    CheckBox7.Checked = false;
        //                    CheckBox9.Checked = false;
        //                    CheckBox11.Checked = false;
        //                    CheckBox13.Checked = false;
        //                    CheckBox15.Checked = false;
        //                    CheckBox17.Checked = false;
        //                    CheckBox19.Checked = false;
        //                    CheckBox43.Checked = false;
        //                    //CheckBox21.Checked = false;


        //                    //purchase
        //                    dccreation_chkb.Checked = false;
        //                    manualdr_chkb.Checked = false;
        //                    po_chkb.Checked = false;
        //                    servicedc_chkb.Checked = false;
        //                    vendorgr_chkb.Checked = false;
        //                    pr_chkb.Checked = false;
        //                    nonpogr_chkb.Checked = false;
        //                    purchase1_chkb.Checked = false;
        //                    purchase2_chkb.Checked = false;
        //                    purchase3_chkb.Checked = false;

        //                    CheckBox22.Checked = false;
        //                    CheckBox40.Checked = false;
        //                    CheckBox24.Checked = false;
        //                    CheckBox26.Checked = false;
        //                    CheckBox28.Checked = false;
        //                    CheckBox30.Checked = false;
        //                    CheckBox32.Checked = false;
        //                    CheckBox45.Checked = false;
        //                    CheckBox48.Checked = false;
        //                    CheckBox51.Checked = false;

        //                    CheckBox23.Checked = false;
        //                    CheckBox25.Checked = false;
        //                    CheckBox27.Checked = false;
        //                    CheckBox29.Checked = false;
        //                    CheckBox31.Checked = false;
        //                    CheckBox33.Checked = false;
        //                    CheckBox35.Checked = false;
        //                    CheckBox46.Checked = false;
        //                    CheckBox49.Checked = false;
        //                    CheckBox52.Checked = false;

        //                    //production
        //                    producton1_chkb.Checked = false;
        //                    producton2_chkb.Checked = false;
        //                    production3_chkb.Checked = false;

        //                    CheckBox34.Checked = false;
        //                    CheckBox36.Checked = false;
        //                    CheckBox38.Checked = false;

        //                    CheckBox37.Checked = false;
        //                    CheckBox39.Checked = false;
        //                    CheckBox41.Checked = false;

        //                    //Reports
        //                    reports_chkb.Checked = false;
        //                    CheckBox3.Checked = false;
        //                    CheckBox42.Checked = false;
        //                    return;
        //                }
        //                else
        //                {
        //                    try
        //                    {
        //                        if (a[0] == "1")
        //                        {
        //                            clientmaster_chkb.Checked = true;
        //                            CheckBox2.Checked = true;
        //                            CheckBox1.Checked = true;
        //                        }
        //                        else if (a[0] == "2")
        //                        {
        //                            clientmaster_chkb.Checked = true;
        //                            CheckBox2.Checked = true;
        //                            CheckBox1.Checked = false;
        //                        }
        //                        else if (a[0] == "3")
        //                        {
        //                            clientmaster_chkb.Checked = true;
        //                            CheckBox2.Checked = false;
        //                            CheckBox1.Checked = true;
        //                        }
        //                        else if (a[0] == "4")
        //                        {
        //                            clientmaster_chkb.Checked = false;
        //                            CheckBox2.Checked = true;
        //                            CheckBox1.Checked = true;
        //                        }
        //                        else if (a[0] == "5")
        //                        {
        //                            clientmaster_chkb.Checked = true;
        //                            CheckBox2.Checked = false;
        //                            CheckBox1.Checked = false;
        //                        }
        //                        else if (a[0] == "6")
        //                        {
        //                            clientmaster_chkb.Checked = false;
        //                            CheckBox2.Checked = true;
        //                            CheckBox1.Checked = false;
        //                        }
        //                        else if (a[0] == "7")
        //                        {
        //                            clientmaster_chkb.Checked = false;
        //                            CheckBox2.Checked = false;
        //                            CheckBox1.Checked = true;
        //                        }
        //                        else if (a[0] == "0")
        //                        {
        //                            clientmaster_chkb.Checked = false;
        //                            CheckBox2.Checked = false;
        //                            CheckBox1.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[1] == "1")
        //                        {
        //                            partmaster_chkb.Checked = true;
        //                            CheckBox4.Checked = true;
        //                            CheckBox5.Checked = true;
        //                        }
        //                        else if (a[1] == "2")
        //                        {
        //                            partmaster_chkb.Checked = true;
        //                            CheckBox4.Checked = true;
        //                            CheckBox5.Checked = false;
        //                        }
        //                        else if (a[1] == "3")
        //                        {
        //                            partmaster_chkb.Checked = true;
        //                            CheckBox4.Checked = false;
        //                            CheckBox5.Checked = true;
        //                        }
        //                        else if (a[1] == "4")
        //                        {
        //                            partmaster_chkb.Checked = false;
        //                            CheckBox4.Checked = true;
        //                            CheckBox5.Checked = true;
        //                        }
        //                        else if (a[1] == "5")
        //                        {
        //                            partmaster_chkb.Checked = true;
        //                            CheckBox4.Checked = false;
        //                            CheckBox5.Checked = false;
        //                        }
        //                        else if (a[1] == "6")
        //                        {
        //                            partmaster_chkb.Checked = false;
        //                            CheckBox4.Checked = true;
        //                            CheckBox5.Checked = false;
        //                        }
        //                        else if (a[1] == "7")
        //                        {
        //                            partmaster_chkb.Checked = false;
        //                            CheckBox4.Checked = false;
        //                            CheckBox5.Checked = true;
        //                        }
        //                        else if (a[1] == "0")
        //                        {
        //                            partmaster_chkb.Checked = false;
        //                            CheckBox4.Checked = false;
        //                            CheckBox5.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[2] == "1")
        //                        {
        //                            transportmaster_chkb.Checked = true;
        //                            CheckBox6.Checked = true;
        //                            CheckBox7.Checked = true;
        //                        }
        //                        else if (a[2] == "2")
        //                        {
        //                            transportmaster_chkb.Checked = true;
        //                            CheckBox6.Checked = true;
        //                            CheckBox7.Checked = false;
        //                        }
        //                        else if (a[2] == "3")
        //                        {
        //                            transportmaster_chkb.Checked = true;
        //                            CheckBox6.Checked = false;
        //                            CheckBox7.Checked = true;
        //                        }
        //                        else if (a[2] == "4")
        //                        {
        //                            transportmaster_chkb.Checked = false;
        //                            CheckBox6.Checked = true;
        //                            CheckBox7.Checked = true;
        //                        }
        //                        else if (a[2] == "5")
        //                        {
        //                            transportmaster_chkb.Checked = true;
        //                            CheckBox6.Checked = false;
        //                            CheckBox7.Checked = false;
        //                        }
        //                        else if (a[2] == "6")
        //                        {
        //                            transportmaster_chkb.Checked = false;
        //                            CheckBox6.Checked = true;
        //                            CheckBox7.Checked = false;
        //                        }
        //                        else if (a[2] == "7")
        //                        {
        //                            transportmaster_chkb.Checked = false;
        //                            CheckBox6.Checked = false;
        //                            CheckBox7.Checked = true;
        //                        }
        //                        else if (a[2] == "0")
        //                        {
        //                            transportmaster_chkb.Checked = false;
        //                            CheckBox6.Checked = false;
        //                            CheckBox7.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[3] == "1")
        //                        {
        //                            usermaster_chkb.Checked = true;
        //                            CheckBox8.Checked = true;
        //                            CheckBox9.Checked = true;
        //                        }
        //                        else if (a[3] == "2")
        //                        {
        //                            usermaster_chkb.Checked = true;
        //                            CheckBox8.Checked = true;
        //                            CheckBox9.Checked = false;
        //                        }
        //                        else if (a[3] == "3")
        //                        {
        //                            usermaster_chkb.Checked = true;
        //                            CheckBox8.Checked = false;
        //                            CheckBox9.Checked = true;
        //                        }
        //                        else if (a[3] == "4")
        //                        {
        //                            usermaster_chkb.Checked = false;
        //                            CheckBox8.Checked = true;
        //                            CheckBox9.Checked = true;
        //                        }
        //                        else if (a[3] == "5")
        //                        {
        //                            usermaster_chkb.Checked = true;
        //                            CheckBox8.Checked = false;
        //                            CheckBox9.Checked = false;
        //                        }
        //                        else if (a[3] == "6")
        //                        {
        //                            usermaster_chkb.Checked = false;
        //                            CheckBox8.Checked = true;
        //                            CheckBox9.Checked = false;
        //                        }
        //                        else if (a[3] == "7")
        //                        {
        //                            usermaster_chkb.Checked = false;
        //                            CheckBox8.Checked = false;
        //                            CheckBox9.Checked = true;
        //                        }
        //                        else if (a[3] == "0")
        //                        {
        //                            usermaster_chkb.Checked = false;
        //                            CheckBox8.Checked = false;
        //                            CheckBox9.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[4] == "1")
        //                        {
        //                            taxmaster_chkb.Checked = true;
        //                            CheckBox10.Checked = true;
        //                            CheckBox11.Checked = true;
        //                        }
        //                        else if (a[4] == "2")
        //                        {
        //                            taxmaster_chkb.Checked = true;
        //                            CheckBox10.Checked = true;
        //                            CheckBox11.Checked = false;
        //                        }
        //                        else if (a[4] == "3")
        //                        {
        //                            taxmaster_chkb.Checked = true;
        //                            CheckBox10.Checked = false;
        //                            CheckBox11.Checked = true;
        //                        }
        //                        else if (a[4] == "4")
        //                        {
        //                            taxmaster_chkb.Checked = false;
        //                            CheckBox10.Checked = true;
        //                            CheckBox11.Checked = true;
        //                        }
        //                        else if (a[4] == "5")
        //                        {
        //                            taxmaster_chkb.Checked = true;
        //                            CheckBox10.Checked = false;
        //                            CheckBox11.Checked = false;
        //                        }
        //                        else if (a[4] == "6")
        //                        {
        //                            taxmaster_chkb.Checked = false;
        //                            CheckBox10.Checked = true;
        //                            CheckBox11.Checked = false;
        //                        }
        //                        else if (a[4] == "7")
        //                        {
        //                            taxmaster_chkb.Checked = false;
        //                            CheckBox10.Checked = false;
        //                            CheckBox11.Checked = true;
        //                        }
        //                        else if (a[4] == "0")
        //                        {
        //                            taxmaster_chkb.Checked = false;
        //                            CheckBox10.Checked = false;
        //                            CheckBox11.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[5] == "1")
        //                        {
        //                            pricemaster_chkb.Checked = true;
        //                            CheckBox12.Checked = true;
        //                            CheckBox13.Checked = true;
        //                        }
        //                        else if (a[5] == "2")
        //                        {
        //                            pricemaster_chkb.Checked = true;
        //                            CheckBox12.Checked = true;
        //                            CheckBox13.Checked = false;
        //                        }
        //                        else if (a[5] == "3")
        //                        {
        //                            pricemaster_chkb.Checked = true;
        //                            CheckBox12.Checked = false;
        //                            CheckBox13.Checked = true;
        //                        }
        //                        else if (a[5] == "4")
        //                        {
        //                            pricemaster_chkb.Checked = false;
        //                            CheckBox12.Checked = true;
        //                            CheckBox13.Checked = true;
        //                        }
        //                        else if (a[5] == "5")
        //                        {
        //                            pricemaster_chkb.Checked = true;
        //                            CheckBox12.Checked = false;
        //                            CheckBox13.Checked = false;
        //                        }
        //                        else if (a[5] == "6")
        //                        {
        //                            pricemaster_chkb.Checked = false;
        //                            CheckBox12.Checked = true;
        //                            CheckBox13.Checked = false;
        //                        }
        //                        else if (a[5] == "7")
        //                        {
        //                            pricemaster_chkb.Checked = false;
        //                            CheckBox12.Checked = false;
        //                            CheckBox13.Checked = true;
        //                        }
        //                        else if (a[5] == "0")
        //                        {
        //                            pricemaster_chkb.Checked = false;
        //                            CheckBox12.Checked = false;
        //                            CheckBox13.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[6] == "1")
        //                        {
        //                            budgetmaster_chkb.Checked = true;
        //                            CheckBox14.Checked = true;
        //                            CheckBox15.Checked = true;
        //                        }
        //                        else if (a[6] == "2")
        //                        {
        //                            budgetmaster_chkb.Checked = true;
        //                            CheckBox14.Checked = true;
        //                            CheckBox15.Checked = false;
        //                        }
        //                        else if (a[6] == "3")
        //                        {
        //                            budgetmaster_chkb.Checked = true;
        //                            CheckBox14.Checked = false;
        //                            CheckBox15.Checked = true;
        //                        }
        //                        else if (a[6] == "4")
        //                        {
        //                            budgetmaster_chkb.Checked = false;
        //                            CheckBox14.Checked = true;
        //                            CheckBox15.Checked = true;
        //                        }
        //                        else if (a[6] == "5")
        //                        {
        //                            budgetmaster_chkb.Checked = true;
        //                            CheckBox14.Checked = false;
        //                            CheckBox15.Checked = false;
        //                        }
        //                        else if (a[6] == "6")
        //                        {
        //                            budgetmaster_chkb.Checked = false;
        //                            CheckBox14.Checked = true;
        //                            CheckBox15.Checked = false;
        //                        }
        //                        else if (a[6] == "7")
        //                        {
        //                            budgetmaster_chkb.Checked = false;
        //                            CheckBox14.Checked = false;
        //                            CheckBox15.Checked = true;
        //                        }
        //                        else if (a[6] == "0")
        //                        {
        //                            budgetmaster_chkb.Checked = false;
        //                            CheckBox14.Checked = false;
        //                            CheckBox15.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[7] == "1")
        //                        {
        //                            dsmaster_chkb.Checked = true;
        //                            CheckBox16.Checked = true;
        //                            CheckBox17.Checked = true;
        //                        }
        //                        else if (a[7] == "2")
        //                        {
        //                            dsmaster_chkb.Checked = true;
        //                            CheckBox16.Checked = true;
        //                            CheckBox17.Checked = false;
        //                        }
        //                        else if (a[7] == "3")
        //                        {
        //                            dsmaster_chkb.Checked = true;
        //                            CheckBox16.Checked = false;
        //                            CheckBox17.Checked = true;
        //                        }
        //                        else if (a[7] == "4")
        //                        {
        //                            dsmaster_chkb.Checked = false;
        //                            CheckBox16.Checked = true;
        //                            CheckBox17.Checked = true;
        //                        }
        //                        else if (a[7] == "5")
        //                        {
        //                            dsmaster_chkb.Checked = true;
        //                            CheckBox16.Checked = false;
        //                            CheckBox17.Checked = false;
        //                        }
        //                        else if (a[7] == "6")
        //                        {
        //                            dsmaster_chkb.Checked = false;
        //                            CheckBox16.Checked = true;
        //                            CheckBox17.Checked = false;
        //                        }
        //                        else if (a[7] == "7")
        //                        {
        //                            dsmaster_chkb.Checked = false;
        //                            CheckBox16.Checked = false;
        //                            CheckBox17.Checked = true;
        //                        }
        //                        else if (a[7] == "0")
        //                        {
        //                            dsmaster_chkb.Checked = false;
        //                            CheckBox16.Checked = false;
        //                            CheckBox17.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[8] == "1")
        //                        {
        //                            trollymaster_chkb.Checked = true;
        //                            CheckBox18.Checked = true;
        //                            CheckBox19.Checked = true;
        //                        }
        //                        else if (a[8] == "2")
        //                        {
        //                            trollymaster_chkb.Checked = true;
        //                            CheckBox18.Checked = true;
        //                            CheckBox19.Checked = false;
        //                        }
        //                        else if (a[8] == "3")
        //                        {
        //                            trollymaster_chkb.Checked = true;
        //                            CheckBox18.Checked = false;
        //                            CheckBox19.Checked = true;
        //                        }
        //                        else if (a[8] == "4")
        //                        {
        //                            trollymaster_chkb.Checked = false;
        //                            CheckBox18.Checked = true;
        //                            CheckBox19.Checked = true;
        //                        }
        //                        else if (a[8] == "5")
        //                        {
        //                            trollymaster_chkb.Checked = true;
        //                            CheckBox18.Checked = false;
        //                            CheckBox19.Checked = false;
        //                        }
        //                        else if (a[8] == "6")
        //                        {
        //                            trollymaster_chkb.Checked = false;
        //                            CheckBox18.Checked = true;
        //                            CheckBox19.Checked = false;
        //                        }
        //                        else if (a[8] == "7")
        //                        {
        //                            trollymaster_chkb.Checked = false;
        //                            CheckBox18.Checked = false;
        //                            CheckBox19.Checked = true;
        //                        }
        //                        else if (a[8] == "0")
        //                        {
        //                            trollymaster_chkb.Checked = false;
        //                            CheckBox18.Checked = false;
        //                            CheckBox19.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[9] == "1")
        //                        {
        //                            dccreation_chkb.Checked = true;
        //                            CheckBox22.Checked = true;
        //                            CheckBox23.Checked = true;
        //                        }
        //                        else if (a[9] == "2")
        //                        {
        //                            dccreation_chkb.Checked = true;
        //                            CheckBox22.Checked = true;
        //                            CheckBox23.Checked = false;
        //                        }
        //                        else if (a[9] == "3")
        //                        {
        //                            dccreation_chkb.Checked = true;
        //                            CheckBox22.Checked = false;
        //                            CheckBox23.Checked = true;
        //                        }
        //                        else if (a[9] == "4")
        //                        {
        //                            dccreation_chkb.Checked = false;
        //                            CheckBox22.Checked = true;
        //                            CheckBox23.Checked = true;
        //                        }
        //                        else if (a[9] == "5")
        //                        {
        //                            dccreation_chkb.Checked = true;
        //                            CheckBox22.Checked = false;
        //                            CheckBox23.Checked = false;
        //                        }
        //                        else if (a[9] == "6")
        //                        {
        //                            dccreation_chkb.Checked = false;
        //                            CheckBox22.Checked = true;
        //                            CheckBox23.Checked = false;
        //                        }
        //                        else if (a[9] == "7")
        //                        {
        //                            dccreation_chkb.Checked = false;
        //                            CheckBox22.Checked = false;
        //                            CheckBox23.Checked = true;
        //                        }
        //                        else if (a[9] == "0")
        //                        {
        //                            dccreation_chkb.Checked = false;
        //                            CheckBox22.Checked = false;
        //                            CheckBox23.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[10] == "1")
        //                        {
        //                            manualdr_chkb.Checked = true;
        //                            CheckBox40.Checked = true;
        //                            CheckBox25.Checked = true;
        //                        }
        //                        else if (a[10] == "2")
        //                        {
        //                            manualdr_chkb.Checked = true;
        //                            CheckBox40.Checked = true;
        //                            CheckBox25.Checked = false;
        //                        }
        //                        else if (a[10] == "3")
        //                        {
        //                            manualdr_chkb.Checked = true;
        //                            CheckBox40.Checked = false;
        //                            CheckBox25.Checked = true;
        //                        }
        //                        else if (a[10] == "4")
        //                        {
        //                            manualdr_chkb.Checked = false;
        //                            CheckBox40.Checked = true;
        //                            CheckBox25.Checked = true;
        //                        }
        //                        else if (a[10] == "5")
        //                        {
        //                            manualdr_chkb.Checked = true;
        //                            CheckBox40.Checked = false;
        //                            CheckBox25.Checked = false;
        //                        }
        //                        else if (a[10] == "6")
        //                        {
        //                            manualdr_chkb.Checked = false;
        //                            CheckBox40.Checked = true;
        //                            CheckBox25.Checked = false;
        //                        }
        //                        else if (a[10] == "7")
        //                        {
        //                            manualdr_chkb.Checked = false;
        //                            CheckBox40.Checked = false;
        //                            CheckBox25.Checked = true;
        //                        }
        //                        else if (a[10] == "0")
        //                        {
        //                            manualdr_chkb.Checked = false;
        //                            CheckBox40.Checked = false;
        //                            CheckBox25.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[11] == "1")
        //                        {
        //                            po_chkb.Checked = true;
        //                            CheckBox24.Checked = true;
        //                            CheckBox27.Checked = true;
        //                        }
        //                        else if (a[11] == "2")
        //                        {
        //                            po_chkb.Checked = true;
        //                            CheckBox24.Checked = true;
        //                            CheckBox27.Checked = false;
        //                        }
        //                        else if (a[11] == "3")
        //                        {
        //                            po_chkb.Checked = true;
        //                            CheckBox24.Checked = false;
        //                            CheckBox27.Checked = true;
        //                        }
        //                        else if (a[11] == "4")
        //                        {
        //                            po_chkb.Checked = false;
        //                            CheckBox24.Checked = true;
        //                            CheckBox27.Checked = true;
        //                        }
        //                        else if (a[11] == "5")
        //                        {
        //                            po_chkb.Checked = true;
        //                            CheckBox24.Checked = false;
        //                            CheckBox27.Checked = false;
        //                        }
        //                        else if (a[11] == "6")
        //                        {
        //                            po_chkb.Checked = false;
        //                            CheckBox24.Checked = true;
        //                            CheckBox27.Checked = false;
        //                        }
        //                        else if (a[11] == "7")
        //                        {
        //                            po_chkb.Checked = false;
        //                            CheckBox24.Checked = false;
        //                            CheckBox27.Checked = true;
        //                        }
        //                        else if (a[11] == "0")
        //                        {
        //                            po_chkb.Checked = false;
        //                            CheckBox24.Checked = false;
        //                            CheckBox27.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[12] == "1")
        //                        {
        //                            servicedc_chkb.Checked = true;
        //                            CheckBox26.Checked = true;
        //                            CheckBox29.Checked = true;
        //                        }
        //                        else if (a[12] == "2")
        //                        {
        //                            servicedc_chkb.Checked = true;
        //                            CheckBox26.Checked = true;
        //                            CheckBox29.Checked = false;
        //                        }
        //                        else if (a[12] == "3")
        //                        {
        //                            servicedc_chkb.Checked = true;
        //                            CheckBox26.Checked = false;
        //                            CheckBox29.Checked = true;
        //                        }
        //                        else if (a[12] == "4")
        //                        {
        //                            servicedc_chkb.Checked = false;
        //                            CheckBox26.Checked = true;
        //                            CheckBox29.Checked = true;
        //                        }
        //                        else if (a[12] == "5")
        //                        {
        //                            servicedc_chkb.Checked = true;
        //                            CheckBox26.Checked = false;
        //                            CheckBox29.Checked = false;
        //                        }
        //                        else if (a[12] == "6")
        //                        {
        //                            servicedc_chkb.Checked = false;
        //                            CheckBox26.Checked = true;
        //                            CheckBox29.Checked = false;
        //                        }
        //                        else if (a[12] == "7")
        //                        {
        //                            servicedc_chkb.Checked = false;
        //                            CheckBox26.Checked = false;
        //                            CheckBox29.Checked = true;
        //                        }
        //                        else if (a[12] == "0")
        //                        {
        //                            servicedc_chkb.Checked = false;
        //                            CheckBox26.Checked = false;
        //                            CheckBox29.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[13] == "1")
        //                        {
        //                            vendorgr_chkb.Checked = true;
        //                            CheckBox28.Checked = true;
        //                            CheckBox31.Checked = true;
        //                        }
        //                        else if (a[13] == "2")
        //                        {
        //                            vendorgr_chkb.Checked = true;
        //                            CheckBox28.Checked = true;
        //                            CheckBox31.Checked = false;
        //                        }
        //                        else if (a[13] == "3")
        //                        {
        //                            vendorgr_chkb.Checked = true;
        //                            CheckBox28.Checked = false;
        //                            CheckBox31.Checked = true;
        //                        }
        //                        else if (a[13] == "4")
        //                        {
        //                            vendorgr_chkb.Checked = false;
        //                            CheckBox28.Checked = true;
        //                            CheckBox31.Checked = true;
        //                        }
        //                        else if (a[13] == "5")
        //                        {
        //                            vendorgr_chkb.Checked = true;
        //                            CheckBox28.Checked = false;
        //                            CheckBox31.Checked = false;
        //                        }
        //                        else if (a[13] == "6")
        //                        {
        //                            vendorgr_chkb.Checked = false;
        //                            CheckBox28.Checked = true;
        //                            CheckBox31.Checked = false;
        //                        }
        //                        else if (a[13] == "7")
        //                        {
        //                            vendorgr_chkb.Checked = false;
        //                            CheckBox28.Checked = false;
        //                            CheckBox31.Checked = true;
        //                        }
        //                        else if (a[13] == "0")
        //                        {
        //                            vendorgr_chkb.Checked = false;
        //                            CheckBox28.Checked = false;
        //                            CheckBox31.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[14] == "1")
        //                        {
        //                            pr_chkb.Checked = true;
        //                            CheckBox30.Checked = true;
        //                            CheckBox33.Checked = true;
        //                        }
        //                        else if (a[14] == "2")
        //                        {
        //                            pr_chkb.Checked = true;
        //                            CheckBox30.Checked = true;
        //                            CheckBox33.Checked = false;
        //                        }
        //                        else if (a[14] == "3")
        //                        {
        //                            pr_chkb.Checked = true;
        //                            CheckBox30.Checked = false;
        //                            CheckBox33.Checked = true;
        //                        }
        //                        else if (a[14] == "4")
        //                        {
        //                            pr_chkb.Checked = false;
        //                            CheckBox30.Checked = true;
        //                            CheckBox33.Checked = true;
        //                        }
        //                        else if (a[14] == "5")
        //                        {
        //                            pr_chkb.Checked = true;
        //                            CheckBox28.Checked = false;
        //                            CheckBox33.Checked = false;
        //                        }
        //                        else if (a[14] == "6")
        //                        {
        //                            pr_chkb.Checked = false;
        //                            CheckBox30.Checked = true;
        //                            CheckBox33.Checked = false;
        //                        }
        //                        else if (a[14] == "7")
        //                        {
        //                            pr_chkb.Checked = false;
        //                            CheckBox30.Checked = false;
        //                            CheckBox33.Checked = true;
        //                        }
        //                        else if (a[14] == "0")
        //                        {
        //                            pr_chkb.Checked = false;
        //                            CheckBox30.Checked = false;
        //                            CheckBox33.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[15] == "1")
        //                        {
        //                            nonpogr_chkb.Checked = true;
        //                            CheckBox32.Checked = true;
        //                            CheckBox35.Checked = true;
        //                        }
        //                        else if (a[15] == "2")
        //                        {
        //                            nonpogr_chkb.Checked = true;
        //                            CheckBox32.Checked = true;
        //                            CheckBox35.Checked = false;
        //                        }
        //                        else if (a[15] == "3")
        //                        {
        //                            nonpogr_chkb.Checked = true;
        //                            CheckBox32.Checked = false;
        //                            CheckBox35.Checked = true;
        //                        }
        //                        else if (a[15] == "4")
        //                        {
        //                            nonpogr_chkb.Checked = false;
        //                            CheckBox32.Checked = true;
        //                            CheckBox35.Checked = true;
        //                        }
        //                        else if (a[15] == "5")
        //                        {
        //                            nonpogr_chkb.Checked = true;
        //                            CheckBox32.Checked = false;
        //                            CheckBox35.Checked = false;
        //                        }
        //                        else if (a[15] == "6")
        //                        {
        //                            nonpogr_chkb.Checked = false;
        //                            CheckBox32.Checked = true;
        //                            CheckBox35.Checked = false;
        //                        }
        //                        else if (a[15] == "7")
        //                        {
        //                            nonpogr_chkb.Checked = false;
        //                            CheckBox32.Checked = false;
        //                            CheckBox35.Checked = true;
        //                        }
        //                        else if (a[15] == "0")
        //                        {
        //                            nonpogr_chkb.Checked = false;
        //                            CheckBox32.Checked = false;
        //                            CheckBox35.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[16] == "1")
        //                        {
        //                            producton1_chkb.Checked = true;
        //                            CheckBox34.Checked = true;
        //                            CheckBox37.Checked = true;
        //                        }
        //                        else if (a[16] == "2")
        //                        {
        //                            producton1_chkb.Checked = true;
        //                            CheckBox34.Checked = true;
        //                            CheckBox37.Checked = false;
        //                        }
        //                        else if (a[16] == "3")
        //                        {
        //                            producton1_chkb.Checked = true;
        //                            CheckBox34.Checked = false;
        //                            CheckBox37.Checked = true;
        //                        }
        //                        else if (a[16] == "4")
        //                        {
        //                            producton1_chkb.Checked = false;
        //                            CheckBox34.Checked = true;
        //                            CheckBox37.Checked = true;
        //                        }
        //                        else if (a[16] == "5")
        //                        {
        //                            producton1_chkb.Checked = true;
        //                            CheckBox34.Checked = false;
        //                            CheckBox37.Checked = false;
        //                        }
        //                        else if (a[16] == "6")
        //                        {
        //                            producton1_chkb.Checked = false;
        //                            CheckBox34.Checked = true;
        //                            CheckBox37.Checked = false;
        //                        }
        //                        else if (a[16] == "7")
        //                        {
        //                            producton1_chkb.Checked = false;
        //                            CheckBox34.Checked = false;
        //                            CheckBox37.Checked = true;
        //                        }
        //                        else if (a[16] == "0")
        //                        {
        //                            producton1_chkb.Checked = false;
        //                            CheckBox34.Checked = false;
        //                            CheckBox37.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[17] == "1")
        //                        {
        //                            producton2_chkb.Checked = true;
        //                            CheckBox36.Checked = true;
        //                            CheckBox39.Checked = true;
        //                        }
        //                        else if (a[17] == "2")
        //                        {
        //                            producton2_chkb.Checked = true;
        //                            CheckBox36.Checked = true;
        //                            CheckBox39.Checked = false;
        //                        }
        //                        else if (a[17] == "3")
        //                        {
        //                            producton2_chkb.Checked = true;
        //                            CheckBox36.Checked = false;
        //                            CheckBox39.Checked = true;
        //                        }
        //                        else if (a[17] == "4")
        //                        {
        //                            producton2_chkb.Checked = false;
        //                            CheckBox36.Checked = true;
        //                            CheckBox39.Checked = true;
        //                        }
        //                        else if (a[17] == "5")
        //                        {
        //                            producton2_chkb.Checked = true;
        //                            CheckBox36.Checked = false;
        //                            CheckBox39.Checked = false;
        //                        }
        //                        else if (a[17] == "6")
        //                        {
        //                            producton2_chkb.Checked = false;
        //                            CheckBox36.Checked = true;
        //                            CheckBox39.Checked = false;
        //                        }
        //                        else if (a[17] == "7")
        //                        {
        //                            producton2_chkb.Checked = false;
        //                            CheckBox36.Checked = false;
        //                            CheckBox39.Checked = true;
        //                        }
        //                        else if (a[17] == "0")
        //                        {
        //                            producton2_chkb.Checked = false;
        //                            CheckBox36.Checked = false;
        //                            CheckBox39.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[18] == "1")
        //                        {
        //                            production3_chkb.Checked = true;
        //                            CheckBox38.Checked = true;
        //                            CheckBox41.Checked = true;
        //                        }
        //                        else if (a[18] == "2")
        //                        {
        //                            production3_chkb.Checked = true;
        //                            CheckBox38.Checked = true;
        //                            CheckBox41.Checked = false;
        //                        }
        //                        else if (a[18] == "3")
        //                        {
        //                            production3_chkb.Checked = true;
        //                            CheckBox38.Checked = false;
        //                            CheckBox41.Checked = true;
        //                        }
        //                        else if (a[18] == "4")
        //                        {
        //                            production3_chkb.Checked = false;
        //                            CheckBox38.Checked = true;
        //                            CheckBox41.Checked = true;
        //                        }
        //                        else if (a[18] == "5")
        //                        {
        //                            production3_chkb.Checked = true;
        //                            CheckBox38.Checked = false;
        //                            CheckBox41.Checked = false;
        //                        }
        //                        else if (a[18] == "6")
        //                        {
        //                            production3_chkb.Checked = false;
        //                            CheckBox38.Checked = true;
        //                            CheckBox41.Checked = false;
        //                        }
        //                        else if (a[18] == "7")
        //                        {
        //                            production3_chkb.Checked = false;
        //                            CheckBox38.Checked = false;
        //                            CheckBox41.Checked = true;
        //                        }
        //                        else if (a[18] == "0")
        //                        {
        //                            production3_chkb.Checked = false;
        //                            CheckBox38.Checked = false;
        //                            CheckBox41.Checked = false;
        //                        }

        //                        //***********

        //                        if (a[19] == "1")
        //                        {
        //                            reports_chkb.Checked = true;
        //                            CheckBox3.Checked = true;
        //                            CheckBox42.Checked = true;
        //                        }
        //                        else if (a[19] == "2")
        //                        {
        //                            reports_chkb.Checked = true;
        //                            CheckBox3.Checked = true;
        //                            CheckBox42.Checked = false;
        //                        }
        //                        else if (a[19] == "3")
        //                        {
        //                            reports_chkb.Checked = true;
        //                            CheckBox3.Checked = false;
        //                            CheckBox42.Checked = true;
        //                        }
        //                        else if (a[19] == "4")
        //                        {
        //                            reports_chkb.Checked = false;
        //                            CheckBox3.Checked = true;
        //                            CheckBox42.Checked = true;
        //                        }
        //                        else if (a[19] == "5")
        //                        {
        //                            reports_chkb.Checked = true;
        //                            CheckBox3.Checked = false;
        //                            CheckBox42.Checked = false;
        //                        }
        //                        else if (a[19] == "6")
        //                        {
        //                            reports_chkb.Checked = false;
        //                            CheckBox3.Checked = true;
        //                            CheckBox42.Checked = false;
        //                        }
        //                        else if (a[19] == "7")
        //                        {
        //                            reports_chkb.Checked = false;
        //                            CheckBox3.Checked = false;
        //                            CheckBox42.Checked = true;
        //                        }
        //                        else if (a[19] == "0")
        //                        {
        //                            reports_chkb.Checked = false;
        //                            CheckBox3.Checked = false;
        //                            CheckBox42.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[20] == "1")
        //                        {
        //                            bom_chkb.Checked = true;
        //                            CheckBox21.Checked = true;
        //                            CheckBox43.Checked = true;
        //                        }
        //                        else if (a[20] == "2")
        //                        {
        //                            bom_chkb.Checked = true;
        //                            CheckBox21.Checked = true;
        //                            CheckBox43.Checked = false;
        //                        }
        //                        else if (a[20] == "3")
        //                        {
        //                            bom_chkb.Checked = true;
        //                            CheckBox21.Checked = false;
        //                            CheckBox43.Checked = true;
        //                        }
        //                        else if (a[20] == "4")
        //                        {
        //                            bom_chkb.Checked = false;
        //                            CheckBox21.Checked = true;
        //                            CheckBox43.Checked = true;
        //                        }
        //                        else if (a[20] == "5")
        //                        {
        //                            bom_chkb.Checked = true;
        //                            CheckBox21.Checked = false;
        //                            CheckBox43.Checked = false;
        //                        }
        //                        else if (a[20] == "6")
        //                        {
        //                            bom_chkb.Checked = false;
        //                            CheckBox21.Checked = true;
        //                            CheckBox43.Checked = false;
        //                        }
        //                        else if (a[20] == "7")
        //                        {
        //                            bom_chkb.Checked = false;
        //                            CheckBox21.Checked = false;
        //                            CheckBox43.Checked = true;
        //                        }
        //                        else if (a[20] == "0")
        //                        {
        //                            bom_chkb.Checked = false;
        //                            CheckBox21.Checked = false;
        //                            CheckBox43.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[21] == "1")
        //                        {
        //                            purchase1_chkb.Checked = true;
        //                            CheckBox45.Checked = true;
        //                            CheckBox46.Checked = true;
        //                        }
        //                        else if (a[21] == "2")
        //                        {
        //                            purchase1_chkb.Checked = true;
        //                            CheckBox45.Checked = true;
        //                            CheckBox46.Checked = false;
        //                        }
        //                        else if (a[21] == "3")
        //                        {
        //                            purchase1_chkb.Checked = true;
        //                            CheckBox45.Checked = false;
        //                            CheckBox46.Checked = true;
        //                        }
        //                        else if (a[21] == "4")
        //                        {
        //                            purchase1_chkb.Checked = false;
        //                            CheckBox45.Checked = true;
        //                            CheckBox46.Checked = true;
        //                        }
        //                        else if (a[21] == "5")
        //                        {
        //                            purchase1_chkb.Checked = true;
        //                            CheckBox45.Checked = false;
        //                            CheckBox46.Checked = false;
        //                        }
        //                        else if (a[21] == "6")
        //                        {
        //                            purchase1_chkb.Checked = false;
        //                            CheckBox45.Checked = true;
        //                            CheckBox46.Checked = false;
        //                        }
        //                        else if (a[21] == "7")
        //                        {
        //                            purchase1_chkb.Checked = false;
        //                            CheckBox45.Checked = false;
        //                            CheckBox46.Checked = true;
        //                        }
        //                        else if (a[21] == "0")
        //                        {
        //                            purchase1_chkb.Checked = false;
        //                            CheckBox45.Checked = false;
        //                            CheckBox46.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[22] == "1")
        //                        {
        //                            purchase2_chkb.Checked = true;
        //                            CheckBox48.Checked = true;
        //                            CheckBox49.Checked = true;
        //                        }
        //                        else if (a[22] == "2")
        //                        {
        //                            purchase2_chkb.Checked = true;
        //                            CheckBox48.Checked = true;
        //                            CheckBox49.Checked = false;
        //                        }
        //                        else if (a[22] == "3")
        //                        {
        //                            purchase2_chkb.Checked = true;
        //                            CheckBox48.Checked = false;
        //                            CheckBox49.Checked = true;
        //                        }
        //                        else if (a[22] == "4")
        //                        {
        //                            purchase2_chkb.Checked = false;
        //                            CheckBox48.Checked = true;
        //                            CheckBox49.Checked = true;
        //                        }
        //                        else if (a[22] == "5")
        //                        {
        //                            purchase2_chkb.Checked = true;
        //                            CheckBox48.Checked = false;
        //                            CheckBox49.Checked = false;
        //                        }
        //                        else if (a[22] == "6")
        //                        {
        //                            purchase2_chkb.Checked = false;
        //                            CheckBox48.Checked = true;
        //                            CheckBox49.Checked = false;
        //                        }
        //                        else if (a[22] == "7")
        //                        {
        //                            purchase2_chkb.Checked = false;
        //                            CheckBox48.Checked = false;
        //                            CheckBox49.Checked = true;
        //                        }
        //                        else if (a[22] == "0")
        //                        {
        //                            purchase2_chkb.Checked = false;
        //                            CheckBox48.Checked = false;
        //                            CheckBox49.Checked = false;
        //                        }
        //                        //***********

        //                        if (a[23] == "1")
        //                        {
        //                            purchase3_chkb.Checked = true;
        //                            CheckBox51.Checked = true;
        //                            CheckBox52.Checked = true;
        //                        }
        //                        else if (a[23] == "2")
        //                        {
        //                            purchase3_chkb.Checked = true;
        //                            CheckBox51.Checked = true;
        //                            CheckBox52.Checked = false;
        //                        }
        //                        else if (a[23] == "3")
        //                        {
        //                            purchase3_chkb.Checked = true;
        //                            CheckBox51.Checked = false;
        //                            CheckBox52.Checked = true;
        //                        }
        //                        else if (a[23] == "4")
        //                        {
        //                            purchase3_chkb.Checked = false;
        //                            CheckBox51.Checked = true;
        //                            CheckBox52.Checked = true;
        //                        }
        //                        else if (a[23] == "5")
        //                        {
        //                            purchase3_chkb.Checked = true;
        //                            CheckBox51.Checked = false;
        //                            CheckBox52.Checked = false;
        //                        }
        //                        else if (a[23] == "6")
        //                        {
        //                            purchase3_chkb.Checked = false;
        //                            CheckBox51.Checked = true;
        //                            CheckBox52.Checked = false;
        //                        }
        //                        else if (a[23] == "7")
        //                        {
        //                            purchase3_chkb.Checked = false;
        //                            CheckBox51.Checked = false;
        //                            CheckBox52.Checked = true;
        //                        }
        //                        else if (a[23] == "0")
        //                        {
        //                            purchase3_chkb.Checked = false;
        //                            CheckBox51.Checked = false;
        //                            CheckBox52.Checked = false;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {

        //                    }

        //                }


        //            }
        //            rdr.Close();
        //        }


        //    }
        //    catch (Exception ex)
        //    {


        //    }
        //}
        //protected void but1_Click(object sender, EventArgs e)
        //{
        //    con.Open();
        //    string prvlgs = "";
        //    //try
        //    //{
        //    if (clientmaster_chkb.Checked == true && CheckBox2.Checked == true && CheckBox1.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = "1";
        //    }
        //    else if (clientmaster_chkb.Checked == true && CheckBox2.Checked == true && CheckBox1.Checked == false)
        //    {
        //        prvlgs = "2";
        //    }
        //    else if (clientmaster_chkb.Checked == true && CheckBox2.Checked == false && CheckBox1.Checked == true)
        //    {
        //        prvlgs = "3";
        //    }
        //    else if (clientmaster_chkb.Checked == false && CheckBox2.Checked == true && CheckBox1.Checked == true)
        //    {
        //        prvlgs = "4";
        //    }
        //    else if (clientmaster_chkb.Checked == true && CheckBox2.Checked == false && CheckBox1.Checked == false)
        //    {
        //        prvlgs = "5";
        //    }
        //    else if (clientmaster_chkb.Checked == false && CheckBox2.Checked == true && CheckBox1.Checked == false)
        //    {
        //        prvlgs = "6";
        //    }
        //    else if (clientmaster_chkb.Checked == false && CheckBox2.Checked == false && CheckBox1.Checked == true)
        //    {
        //        prvlgs = "7";
        //    }
        //    else
        //    {
        //        prvlgs = "0";
        //    }

        //    //**********
        //    if (partmaster_chkb.Checked == true && CheckBox4.Checked == true && CheckBox5.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";

        //    }
        //    else if (partmaster_chkb.Checked == true && CheckBox4.Checked == true && CheckBox5.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (partmaster_chkb.Checked == true && CheckBox4.Checked == false && CheckBox5.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (partmaster_chkb.Checked == false && CheckBox4.Checked == true && CheckBox5.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (partmaster_chkb.Checked == true && CheckBox4.Checked == false && CheckBox5.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (partmaster_chkb.Checked == false && CheckBox4.Checked == true && CheckBox5.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (partmaster_chkb.Checked == false && CheckBox4.Checked == false && CheckBox5.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********


        //    if (transportmaster_chkb.Checked == true && CheckBox6.Checked == true && CheckBox7.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (transportmaster_chkb.Checked == true && CheckBox6.Checked == true && CheckBox7.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (transportmaster_chkb.Checked == true && CheckBox6.Checked == false && CheckBox7.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (transportmaster_chkb.Checked == false && CheckBox6.Checked == true && CheckBox7.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (transportmaster_chkb.Checked == true && CheckBox6.Checked == false && CheckBox7.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (transportmaster_chkb.Checked == false && CheckBox6.Checked == true && CheckBox7.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (transportmaster_chkb.Checked == false && CheckBox6.Checked == false && CheckBox7.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (usermaster_chkb.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (usermaster_chkb.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (usermaster_chkb.Checked == true && CheckBox8.Checked == false && CheckBox9.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (usermaster_chkb.Checked == false && CheckBox8.Checked == true && CheckBox9.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (usermaster_chkb.Checked == true && CheckBox8.Checked == false && CheckBox9.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (usermaster_chkb.Checked == false && CheckBox8.Checked == true && CheckBox9.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (usermaster_chkb.Checked == false && CheckBox8.Checked == false && CheckBox9.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (taxmaster_chkb.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (taxmaster_chkb.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (taxmaster_chkb.Checked == true && CheckBox10.Checked == false && CheckBox11.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (taxmaster_chkb.Checked == false && CheckBox10.Checked == true && CheckBox11.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (taxmaster_chkb.Checked == true && CheckBox10.Checked == false && CheckBox11.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (taxmaster_chkb.Checked == false && CheckBox10.Checked == true && CheckBox11.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (taxmaster_chkb.Checked == false && CheckBox10.Checked == false && CheckBox11.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (pricemaster_chkb.Checked == true && CheckBox12.Checked == true && CheckBox13.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (pricemaster_chkb.Checked == true && CheckBox12.Checked == true && CheckBox13.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (pricemaster_chkb.Checked == true && CheckBox12.Checked == false && CheckBox13.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (pricemaster_chkb.Checked == false && CheckBox12.Checked == true && CheckBox13.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (pricemaster_chkb.Checked == true && CheckBox12.Checked == false && CheckBox13.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (pricemaster_chkb.Checked == false && CheckBox12.Checked == true && CheckBox13.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (pricemaster_chkb.Checked == false && CheckBox12.Checked == false && CheckBox13.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (budgetmaster_chkb.Checked == true && CheckBox14.Checked == true && CheckBox15.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (budgetmaster_chkb.Checked == true && CheckBox14.Checked == true && CheckBox15.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (budgetmaster_chkb.Checked == true && CheckBox14.Checked == false && CheckBox15.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (budgetmaster_chkb.Checked == false && CheckBox14.Checked == true && CheckBox15.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (budgetmaster_chkb.Checked == true && CheckBox14.Checked == false && CheckBox15.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (budgetmaster_chkb.Checked == false && CheckBox14.Checked == true && CheckBox15.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (budgetmaster_chkb.Checked == false && CheckBox14.Checked == false && CheckBox15.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (dsmaster_chkb.Checked == true && CheckBox16.Checked == true && CheckBox17.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (dsmaster_chkb.Checked == true && CheckBox16.Checked == true && CheckBox17.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (dsmaster_chkb.Checked == true && CheckBox16.Checked == false && CheckBox17.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (dsmaster_chkb.Checked == false && CheckBox16.Checked == true && CheckBox17.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (dsmaster_chkb.Checked == true && CheckBox16.Checked == false && CheckBox17.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (dsmaster_chkb.Checked == false && CheckBox16.Checked == true && CheckBox17.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (dsmaster_chkb.Checked == false && CheckBox16.Checked == false && CheckBox17.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (trollymaster_chkb.Checked == true && CheckBox18.Checked == true && CheckBox19.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (trollymaster_chkb.Checked == true && CheckBox18.Checked == true && CheckBox19.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (trollymaster_chkb.Checked == true && CheckBox18.Checked == false && CheckBox19.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (trollymaster_chkb.Checked == false && CheckBox18.Checked == true && CheckBox19.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (trollymaster_chkb.Checked == true && CheckBox18.Checked == false && CheckBox19.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (trollymaster_chkb.Checked == false && CheckBox18.Checked == true && CheckBox19.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (trollymaster_chkb.Checked == false && CheckBox18.Checked == false && CheckBox19.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    //if (departmentmaster_chkb.Checked == true && CheckBox20.Checked == true && CheckBox21.Checked == true)   // 0 vendor master
        //    //{
        //    //    prvlgs = prvlgs + ",1";
        //    //}
        //    //else if (departmentmaster_chkb.Checked == true && CheckBox20.Checked == true && CheckBox21.Checked == false)
        //    //{
        //    //    prvlgs = prvlgs + ",2";
        //    //}
        //    //else if (departmentmaster_chkb.Checked == true && CheckBox20.Checked == false && CheckBox21.Checked == true)
        //    //{
        //    //    prvlgs = prvlgs + ",3";
        //    //}
        //    //else if (departmentmaster_chkb.Checked == false && CheckBox20.Checked == true && CheckBox21.Checked == true)
        //    //{
        //    //    prvlgs = prvlgs + ",4";
        //    //}
        //    //else if (departmentmaster_chkb.Checked == true && CheckBox20.Checked == false && CheckBox21.Checked == false)
        //    //{
        //    //    prvlgs = prvlgs + ",5";
        //    //}
        //    //else if (departmentmaster_chkb.Checked == false && CheckBox20.Checked == true && CheckBox21.Checked == false)
        //    //{
        //    //    prvlgs = prvlgs + ",6";
        //    //}
        //    //else if (departmentmaster_chkb.Checked == false && CheckBox20.Checked == false && CheckBox21.Checked == true)
        //    //{
        //    //    prvlgs = prvlgs + ",7";
        //    //}
        //    //else
        //    //{
        //    //    prvlgs = prvlgs + ",0";
        //    //}

        //    //**********
        //    if (dccreation_chkb.Checked == true && CheckBox22.Checked == true && CheckBox23.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (dccreation_chkb.Checked == true && CheckBox22.Checked == true && CheckBox23.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (dccreation_chkb.Checked == true && CheckBox22.Checked == false && CheckBox23.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (dccreation_chkb.Checked == false && CheckBox22.Checked == true && CheckBox23.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (dccreation_chkb.Checked == true && CheckBox22.Checked == false && CheckBox23.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (dccreation_chkb.Checked == false && CheckBox22.Checked == true && CheckBox23.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (dccreation_chkb.Checked == false && CheckBox22.Checked == false && CheckBox23.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (manualdr_chkb.Checked == true && CheckBox40.Checked == true && CheckBox25.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (manualdr_chkb.Checked == true && CheckBox40.Checked == true && CheckBox25.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (manualdr_chkb.Checked == true && CheckBox40.Checked == false && CheckBox25.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (manualdr_chkb.Checked == false && CheckBox40.Checked == true && CheckBox25.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (manualdr_chkb.Checked == true && CheckBox40.Checked == false && CheckBox25.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (manualdr_chkb.Checked == false && CheckBox40.Checked == true && CheckBox25.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (manualdr_chkb.Checked == false && CheckBox40.Checked == false && CheckBox25.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (po_chkb.Checked == true && CheckBox24.Checked == true && CheckBox27.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (po_chkb.Checked == true && CheckBox24.Checked == true && CheckBox27.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (po_chkb.Checked == true && CheckBox24.Checked == false && CheckBox27.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (po_chkb.Checked == false && CheckBox24.Checked == true && CheckBox27.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (po_chkb.Checked == true && CheckBox24.Checked == false && CheckBox27.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (po_chkb.Checked == false && CheckBox24.Checked == true && CheckBox27.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (po_chkb.Checked == false && CheckBox24.Checked == false && CheckBox27.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (servicedc_chkb.Checked == true && CheckBox26.Checked == true && CheckBox29.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (servicedc_chkb.Checked == true && CheckBox26.Checked == true && CheckBox29.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (servicedc_chkb.Checked == true && CheckBox26.Checked == false && CheckBox29.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (servicedc_chkb.Checked == false && CheckBox26.Checked == true && CheckBox29.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (servicedc_chkb.Checked == true && CheckBox26.Checked == false && CheckBox29.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (servicedc_chkb.Checked == false && CheckBox26.Checked == true && CheckBox29.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (servicedc_chkb.Checked == false && CheckBox26.Checked == false && CheckBox29.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********
        //    if (vendorgr_chkb.Checked == true && CheckBox28.Checked == true && CheckBox31.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (vendorgr_chkb.Checked == true && CheckBox28.Checked == true && CheckBox31.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (vendorgr_chkb.Checked == true && CheckBox28.Checked == false && CheckBox31.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (vendorgr_chkb.Checked == false && CheckBox28.Checked == true && CheckBox31.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (vendorgr_chkb.Checked == true && CheckBox28.Checked == false && CheckBox31.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (vendorgr_chkb.Checked == false && CheckBox28.Checked == true && CheckBox31.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (vendorgr_chkb.Checked == false && CheckBox28.Checked == false && CheckBox31.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (pr_chkb.Checked == true && CheckBox30.Checked == true && CheckBox33.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (pr_chkb.Checked == true && CheckBox30.Checked == true && CheckBox33.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (pr_chkb.Checked == true && CheckBox30.Checked == false && CheckBox33.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (pr_chkb.Checked == false && CheckBox30.Checked == true && CheckBox33.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (pr_chkb.Checked == true && CheckBox30.Checked == false && CheckBox33.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (pr_chkb.Checked == false && CheckBox30.Checked == true && CheckBox33.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (pr_chkb.Checked == false && CheckBox30.Checked == false && CheckBox33.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (nonpogr_chkb.Checked == true && CheckBox32.Checked == true && CheckBox35.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (nonpogr_chkb.Checked == true && CheckBox32.Checked == true && CheckBox35.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (nonpogr_chkb.Checked == true && CheckBox32.Checked == false && CheckBox35.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (nonpogr_chkb.Checked == false && CheckBox32.Checked == true && CheckBox35.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (nonpogr_chkb.Checked == true && CheckBox32.Checked == false && CheckBox35.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (nonpogr_chkb.Checked == false && CheckBox32.Checked == true && CheckBox35.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (nonpogr_chkb.Checked == false && CheckBox32.Checked == false && CheckBox35.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (producton1_chkb.Checked == true && CheckBox34.Checked == true && CheckBox37.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (producton1_chkb.Checked == true && CheckBox34.Checked == true && CheckBox37.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (producton1_chkb.Checked == true && CheckBox34.Checked == false && CheckBox37.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (producton1_chkb.Checked == false && CheckBox34.Checked == true && CheckBox37.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (producton1_chkb.Checked == true && CheckBox34.Checked == false && CheckBox37.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (producton1_chkb.Checked == false && CheckBox34.Checked == true && CheckBox37.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (producton1_chkb.Checked == false && CheckBox34.Checked == false && CheckBox37.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (producton2_chkb.Checked == true && CheckBox36.Checked == true && CheckBox39.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (producton2_chkb.Checked == true && CheckBox36.Checked == true && CheckBox39.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (producton2_chkb.Checked == true && CheckBox36.Checked == false && CheckBox39.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (producton2_chkb.Checked == false && CheckBox36.Checked == true && CheckBox39.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (producton2_chkb.Checked == true && CheckBox36.Checked == false && CheckBox39.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (producton2_chkb.Checked == false && CheckBox36.Checked == true && CheckBox39.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (producton2_chkb.Checked == false && CheckBox36.Checked == false && CheckBox39.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (production3_chkb.Checked == true && CheckBox38.Checked == true && CheckBox41.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (production3_chkb.Checked == true && CheckBox38.Checked == true && CheckBox41.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (production3_chkb.Checked == true && CheckBox38.Checked == false && CheckBox41.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (production3_chkb.Checked == false && CheckBox38.Checked == true && CheckBox41.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (production3_chkb.Checked == true && CheckBox38.Checked == false && CheckBox41.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (production3_chkb.Checked == false && CheckBox38.Checked == true && CheckBox41.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (production3_chkb.Checked == false && CheckBox38.Checked == false && CheckBox41.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (reports_chkb.Checked == true && CheckBox3.Checked == true && CheckBox42.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (reports_chkb.Checked == true && CheckBox3.Checked == true && CheckBox42.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (reports_chkb.Checked == true && CheckBox3.Checked == false && CheckBox42.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (reports_chkb.Checked == false && CheckBox3.Checked == true && CheckBox42.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (reports_chkb.Checked == true && CheckBox3.Checked == false && CheckBox42.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (reports_chkb.Checked == false && CheckBox3.Checked == true && CheckBox42.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (reports_chkb.Checked == false && CheckBox3.Checked == false && CheckBox42.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }

        //    //**********

        //    if (bom_chkb.Checked == true && CheckBox21.Checked == true && CheckBox43.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (bom_chkb.Checked == true && CheckBox21.Checked == true && CheckBox43.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (bom_chkb.Checked == true && CheckBox21.Checked == false && CheckBox43.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (bom_chkb.Checked == false && CheckBox21.Checked == true && CheckBox43.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (bom_chkb.Checked == true && CheckBox21.Checked == false && CheckBox43.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (bom_chkb.Checked == false && CheckBox21.Checked == true && CheckBox43.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (bom_chkb.Checked == false && CheckBox21.Checked == false && CheckBox43.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    //**********

        //    if (purchase1_chkb.Checked == true && CheckBox45.Checked == true && CheckBox46.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (purchase1_chkb.Checked == true && CheckBox45.Checked == true && CheckBox46.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (purchase1_chkb.Checked == true && CheckBox45.Checked == false && CheckBox46.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (purchase1_chkb.Checked == false && CheckBox45.Checked == true && CheckBox46.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (purchase1_chkb.Checked == true && CheckBox45.Checked == false && CheckBox46.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (purchase1_chkb.Checked == false && CheckBox45.Checked == true && CheckBox46.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (purchase1_chkb.Checked == false && CheckBox21.Checked == false && CheckBox46.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    //**********

        //    if (purchase2_chkb.Checked == true && CheckBox48.Checked == true && CheckBox49.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (purchase2_chkb.Checked == true && CheckBox48.Checked == true && CheckBox49.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (purchase2_chkb.Checked == true && CheckBox48.Checked == false && CheckBox49.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (purchase2_chkb.Checked == false && CheckBox48.Checked == true && CheckBox49.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (purchase2_chkb.Checked == true && CheckBox48.Checked == false && CheckBox49.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (purchase2_chkb.Checked == false && CheckBox48.Checked == true && CheckBox49.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (purchase2_chkb.Checked == false && CheckBox48.Checked == false && CheckBox49.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    //**********

        //    if (purchase3_chkb.Checked == true && CheckBox51.Checked == true && CheckBox52.Checked == true)   // 0 vendor master
        //    {
        //        prvlgs = prvlgs + ",1";
        //    }
        //    else if (purchase3_chkb.Checked == true && CheckBox51.Checked == true && CheckBox52.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",2";
        //    }
        //    else if (purchase3_chkb.Checked == true && CheckBox51.Checked == false && CheckBox52.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",3";
        //    }
        //    else if (purchase3_chkb.Checked == false && CheckBox51.Checked == true && CheckBox52.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",4";
        //    }
        //    else if (purchase3_chkb.Checked == true && CheckBox51.Checked == false && CheckBox52.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",5";
        //    }
        //    else if (purchase3_chkb.Checked == false && CheckBox51.Checked == true && CheckBox52.Checked == false)
        //    {
        //        prvlgs = prvlgs + ",6";
        //    }
        //    else if (purchase3_chkb.Checked == false && CheckBox51.Checked == false && CheckBox52.Checked == true)
        //    {
        //        prvlgs = prvlgs + ",7";
        //    }
        //    else
        //    {
        //        prvlgs = prvlgs + ",0";
        //    }
        //    //**********

        //    SqlCommand cmd = new SqlCommand("Update USER_MASTER set WEBPRIVILEGE= '" + prvlgs + "' where USER_NAME= '" + Session["usernames"].ToString().Trim() + "'", con);
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //    lbalert.Visible = true;
        //    lbalert.Text = "Privilege Added!";
        //    DetailGrid();


        //    //}
        //    //catch (Exception ex)
        //    //{

        //    //}
        //}


        protected void previledge1_Command(object sender, CommandEventArgs e)
        {
            string userId = e.CommandArgument.ToString();
            ViewState["id"] = userId;

            string privilegeString = GetPrivileges(userId);
            string[] privileges = string.IsNullOrEmpty(privilegeString)
                ? new string[0]
                : privilegeString.Split(',');

            // Define all menus (19 menus × 4 = 76 permissions)
            var menus = new[]
            {
        new { View = CheckBox103, Add = usermaster_chkb, Edit = CheckBox8, Delete = CheckBox9 },     // USER MASTER
        new { View = CheckBox101, Add = partmaster_chkb, Edit = CheckBox4, Delete = CheckBox5 },     // PART MASTER
        new { View = CheckBox100, Add = clientmaster_chkb, Edit = CheckBox2, Delete = CheckBox1 },   // SUPPLIER
        new { View = CheckBox109, Add = bom_chkb, Edit = CheckBox21, Delete = CheckBox43 },         // BOM
        new { View = CheckBox124, Add = departmentmaster_chkb, Edit = CheckBox125, Delete = CheckBox126 }, // DEPARTMENT
        new { View = CheckBox127, Add = machinemaster_chkb, Edit = CheckBox128, Delete = CheckBox129 }, // MACHINE
        new { View = CheckBox107, Add = dsmaster_chkb, Edit = CheckBox16, Delete = CheckBox17 },     // STORE
        new { View = CheckBox102, Add = transportmaster_chkb, Edit = CheckBox6, Delete = CheckBox7 }, // TRANSPORT
        new { View = CheckBox105, Add = pricemaster_chkb, Edit = CheckBox12, Delete = CheckBox13 }, // PRICE
        new { View = CheckBox104, Add = taxmaster_chkb, Edit = CheckBox10, Delete = CheckBox11 },   // TAX
        new { View = CheckBox112, Add = po_chkb, Edit = CheckBox24, Delete = CheckBox27 },           // PURCHASE ORDER
        new { View = CheckBox14,  Add = CheckBox15, Edit = CheckBox18, Delete = CheckBox19 },       // PURCHASE ORDER APPROVAL
        new { View = CheckBox114, Add = vendorgr_chkb, Edit = CheckBox28, Delete = CheckBox31 },    // GOODS RECEIPT
        new { View = CheckBox121, Add = producton2_chkb, Edit = CheckBox36, Delete = CheckBox39 },  // MANUAL ISSUE
        new { View = CheckBox120, Add = producton1_chkb, Edit = CheckBox34, Delete = CheckBox37 },  // WORK ORDER
        new { View = CheckBox123, Add = reports_chkb, Edit = CheckBox3, Delete = CheckBox42 },      // ALL REPORTS
        new { View = CheckBox142, Add = storemovement_chkb, Edit = CheckBox143, Delete = CheckBox144 }, // STORE MOVEMENT
        new { View = chkPacking_View,   Add = chkPacking_Add,   Edit = chkPacking_Edit,   Delete = chkPacking_Delete },   // PACKING
        new { View = chkPlanAct_View,   Add = chkPlanAct_Add,   Edit = chkPlanAct_Edit,   Delete = chkPlanAct_Delete }    // PLANNING VS ACTUAL
    };

            int expectedCount = menus.Length * 4; // 19 * 4 = 76
            int index = 0;

            foreach (var menu in menus)
            {
                // Safely check each permission
                menu.View.Checked = index < privileges.Length && privileges[index].Trim() == "1"; index++;
                menu.Add.Checked = index < privileges.Length && privileges[index].Trim() == "2"; index++;
                menu.Edit.Checked = index < privileges.Length && privileges[index].Trim() == "3"; index++;
                menu.Delete.Checked = index < privileges.Length && privileges[index].Trim() == "4"; index++;
            }

            // Optional: Warn if data mismatch (for debugging)
            // if (privileges.Length != expectedCount)
            //     System.Diagnostics.Debug.WriteLine($"Privilege count mismatch: expected {expectedCount}, got {privileges.Length}");

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "$('#myModal3').modal('show');", true);
        }

        protected void but1_Click(object sender, EventArgs e)
        {
            string userId = ViewState["id"]?.ToString();
            if (string.IsNullOrEmpty(userId))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error", "alert('Error: No user selected.');", true);
                return;
            }
            // Step 1: Collect checkbox states for the selected user
            StringBuilder privilegeString = new StringBuilder();
            foreach (var menu in new[] {
        new { View = CheckBox103, Add = usermaster_chkb, Edit = CheckBox8, Delete = CheckBox9 }, // USER MASTER
        new { View = CheckBox101, Add = partmaster_chkb, Edit = CheckBox4, Delete = CheckBox5 }, // PART MASTER
        new { View = CheckBox100, Add = clientmaster_chkb, Edit = CheckBox2, Delete = CheckBox1 }, // SUPPLIER
        new { View = CheckBox109, Add = bom_chkb, Edit = CheckBox21, Delete = CheckBox43 }, // BOM
        new { View = CheckBox124, Add = departmentmaster_chkb, Edit = CheckBox125, Delete = CheckBox126 }, // DEPARTMENT
        new { View = CheckBox127, Add = machinemaster_chkb, Edit = CheckBox128, Delete = CheckBox129 }, // MACHINE
        new { View = CheckBox107, Add = dsmaster_chkb, Edit = CheckBox16, Delete = CheckBox17 }, // STORE
        new { View = CheckBox102, Add = transportmaster_chkb, Edit = CheckBox6, Delete = CheckBox7 }, // TRANSPORT
        new { View = CheckBox105, Add = pricemaster_chkb, Edit = CheckBox12, Delete = CheckBox13 }, // PRICE
        new { View = CheckBox104, Add = taxmaster_chkb, Edit = CheckBox10, Delete = CheckBox11 }, // TAX
        new { View = CheckBox112, Add = po_chkb, Edit = CheckBox24, Delete = CheckBox27 }, // PURCHASE ORDER
        new { View = CheckBox14, Add = CheckBox15, Edit = CheckBox18, Delete = CheckBox19 }, // PURCHASE ORDER APPROVAL
        new { View = CheckBox114, Add = vendorgr_chkb, Edit = CheckBox28, Delete = CheckBox31 }, // GOODS RECEIPT
        new { View = CheckBox121, Add = producton2_chkb, Edit = CheckBox36, Delete = CheckBox39 }, // MANUAL ISSUE
        new { View = CheckBox120, Add = producton1_chkb, Edit = CheckBox34, Delete = CheckBox37 }, // WORK ORDER
        new { View = CheckBox123, Add = reports_chkb, Edit = CheckBox3, Delete = CheckBox42 }, // ALL REPORTS
        new { View = CheckBox142, Add = storemovement_chkb, Edit = CheckBox143, Delete = CheckBox144 }, // STORE MOVEMENT
        // ----- NEW MENUS -----
new { View = chkPacking_View,   Add = chkPacking_Add,   Edit = chkPacking_Edit,   Delete = chkPacking_Delete },   // PACKING
new { View = chkPlanAct_View,   Add = chkPlanAct_Add,   Edit = chkPlanAct_Edit,   Delete = chkPlanAct_Delete }    // PLANNING VS ACTUAL
    })
            {
                // Assign 1 for checked View, 0 otherwise
                privilegeString.Append(menu.View.Checked ? "1" : "0").Append(",");
                // Assign 2 for checked Add, 0 otherwise
                privilegeString.Append(menu.Add.Checked ? "2" : "0").Append(",");
                // Assign 3 for checked Edit, 0 otherwise
                privilegeString.Append(menu.Edit.Checked ? "3" : "0").Append(",");
                // Assign 4 for checked Delete, 0 otherwise
                privilegeString.Append(menu.Delete.Checked ? "4" : "0").Append(",");
            }
            // Remove the trailing comma
            string finalPrivilegeString = privilegeString.ToString().TrimEnd(',');
            // Step 2: Update the selected user's privileges in the database
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cm = new SqlCommand("UPDATE USER_MASTER SET WEBPRIVILEGE = @privilege WHERE USER_ID = @id", cn))
            {
                cm.Parameters.AddWithValue("@privilege", finalPrivilegeString);
                cm.Parameters.AddWithValue("@id", userId);
                cn.Open();
                int rows = cm.ExecuteNonQuery();
                if (rows == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "error", "alert('Error: No rows updated. Invalid USER_ID?');", true);
                    return;
                }
            }
            // Step 3: Close the modal and show success message
            ScriptManager.RegisterStartupScript(this, GetType(), "success", "alert('Privileges saved successfully for user!'); $('#myModal3').modal('hide');", true);
        }

        private string GetPrivileges(string userId)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            string sql = "SELECT WEBPRIVILEGE FROM USER_MASTER WHERE USER_ID = @id";
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cm = new SqlCommand(sql, cn))
            {
                cm.Parameters.AddWithValue("@id", userId);
                cn.Open();
                object result = cm.ExecuteScalar();
                return result?.ToString() ?? "";
            }
        }
    }
}