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
using System.Text.RegularExpressions;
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
            if (arr.Length < 100) return;

            string permission = arr[1];
            System.Diagnostics.Debug.WriteLine("arr[37]: " + arr[37]);

            Save.Visible = permission == "2";
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            string userId = Session["id"]?.ToString();
            string[] privileges = GetPrivileges7(userId);

            if (privileges.Length < 100)
            {
                System.Diagnostics.Debug.WriteLine($"Invalid privilege array length for USER_ID {userId}: {privileges.Length}");
                return;
            }

            string permission1 = privileges[2];
            string permission2 = privileges[3];

            TableCell actionCell = e.Row.Cells[4];
            var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

            LinkButton viewButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "view");
            LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "edit");
            LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");
            LinkButton privilegeButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "previledge1");

            if (editButton != null) editButton.Visible = permission1 == "3";
            if (deleteButton != null) deleteButton.Visible = permission2 == "4";
            if (privilegeButton != null) privilegeButton.Visible = permission1 == "3";
            if (viewButton != null) viewButton.Visible = true;
        }

        private void BindDepartmentDropdown()
        {
            string query = "SELECT DISTINCT ID, [DEPT_NAME] + ' | ' + [DESCRIPTION] AS [DEPARTMENT_WITH_DIVISION] FROM DEPARTMENT_MASTER";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    ddldept.DataSource = dt;
                    ddldept.DataTextField = "DEPARTMENT_WITH_DIVISION";
                    ddldept.DataValueField = "ID";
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
            ddldept.Items.Insert(0, new ListItem("Select Department", ""));
        }

        protected void ddldept_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDeptId = ddldept.SelectedValue;
            if (!string.IsNullOrEmpty(selectedDeptId))
            {
                string query = "SELECT DESCRIPTION FROM DEPARTMENT_MASTER WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", selectedDeptId);
                    try
                    {
                        con.Open();
                        string divisionName = cmd.ExecuteScalar() as string;
                        txtDivision.Text = !string.IsNullOrEmpty(divisionName) ? divisionName : string.Empty;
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
                txtDivision.Text = string.Empty;
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            // === VALIDATIONS ===
            if (string.IsNullOrWhiteSpace(txtusername.Text.Trim()))
            {
                ShowAlert("Please Enter the User Name!");
                txtusername.Text = "";
                return;
            }
            if (string.IsNullOrWhiteSpace(ddldept.SelectedItem?.Text.Trim()) || ddldept.SelectedValue == "")
            {
                ShowAlert("Please Select the Department!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDivision.Text.Trim()))
            {
                ShowAlert("Please Select the Division!");
                txtDivision.Text = "";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtpwd.Text.Trim()))
            {
                ShowAlert("Please Enter the Password!");
                txtpwd.Text = "";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtconpwd.Text.Trim()))
            {
                ShowAlert("Please Enter the Confirm Password!");
                txtconpwd.Text = "";
                return;
            }

            string password = txtpwd.Text.Trim();
            if (password.Length <= 5)
            {
                ShowAlert("Password must be more than 5 characters long!");
                return;
            }
            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9]+$"))
            {
                ShowAlert("Password must contain only letters and numbers!");
                return;
            }
            if (txtpwd.Text != txtconpwd.Text)
            {
                ShowAlert("Password and Confirm Password must match!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSystemNo.Text.Trim()))
            {
                ShowAlert("Please Enter the System No!");
                return;
            }
            //if (!FileUpload1.HasFile)
            //{
            //    ShowAlert("Please upload a signature file!");
            //    return;
            //}

            // File validation
            //if (FileUpload1.PostedFile.ContentLength > 5 * 1024 * 1024)
            //{
            //    ShowAlert("Signature file size exceeds 5MB limit!");
            //    return;
            //}
            //done
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName).ToLower();
            //if (!allowedExtensions.Contains(fileExtension))
            //{
            //    ShowAlert("Only JPG, JPEG, PNG, or GIF files are allowed!");
            //    return;
            //}
            //
            byte[] signatureData = null;
            using (var binaryReader = new BinaryReader(FileUpload1.PostedFile.InputStream))
            {
                signatureData = binaryReader.ReadBytes(FileUpload1.PostedFile.ContentLength);
            }

            string departmentValue = ddldept.SelectedItem.Text;
            string onlyDepartment = departmentValue.Split('|')[0].Trim().ToUpper();

            string connectionString = ConfigurationManager.ConnectionStrings["strcon"]?.ConnectionString;
            if (string.IsNullOrEmpty(connectionString))
            {
                ShowAlert("Database connection string is missing or invalid.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    if (Save.Text == "Save")
                    {
                        // Check duplicate
                        string checkQuery = "SELECT COUNT(1) FROM USER_MASTER WHERE USER_NAME = @username";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        {
                            checkCmd.Parameters.AddWithValue("@username", txtusername.Text.ToUpper());
                            int count = (int)checkCmd.ExecuteScalar();
                            if (count > 0)
                            {
                                ShowAlert(Alerts.SaveExists);
                                ClearForm();
                                return;
                            }
                        }

                        // Insert
                        string sqlQuery = "INSERT INTO USER_MASTER (USER_NAME, PASSWORD, PRIVILEGE, USER_DEPT, USER_DIV, STATUS, LOG_STATUS, USER_STAMP, TIMESTAMP, signature,SYSTEM_NO) " +
                                         "VALUES (@UserName, @Password, '', @UserDept, @UserDiv, '1', '1', @UserStamp, @Timestamp, @Signature,@SystemNo)";

                        using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@UserName", txtusername.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@Password", password);
                            cmd.Parameters.AddWithValue("@UserDept", onlyDepartment);
                            cmd.Parameters.AddWithValue("@UserDiv", txtDivision.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                            cmd.Parameters.AddWithValue("@SystemNo", txtSystemNo.Text.Trim());
                            SqlParameter signatureParam = new SqlParameter("@Signature", SqlDbType.VarBinary, -1);

                            signatureParam.Value = signatureData ?? (object)DBNull.Value;
                            cmd.Parameters.Add(signatureParam);

                            cmd.ExecuteNonQuery();
                        }
                        ShowAlert(Alerts.Saved);
                    }
                    else if (Save.Text == "Update")
                    {
                        string sqlQuery = "UPDATE USER_MASTER SET " +
                                         "PASSWORD = @Password, " +
                                         "USER_DEPT = @UserDept, " +
                                         "USER_DIV = @UserDiv, " +
                                         "STATUS = '1', " +
                                         "LOG_STATUS = '', " +
                                         "USER_STAMP = @UserStamp, " +
                                         "TIMESTAMP = @Timestamp, " +
                                         "signature = @Signature, " +
                                         "SYSTEM_NO = @SystemNo " +
                                         "WHERE USER_NAME = @UserName";

                        using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@UserName", txtusername.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@Password", password);
                            cmd.Parameters.AddWithValue("@UserDept", onlyDepartment);
                            cmd.Parameters.AddWithValue("@UserDiv", txtDivision.Text.ToUpper());
                            cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                            cmd.Parameters.AddWithValue("@SystemNo", txtSystemNo.Text.Trim());
                            SqlParameter signatureParam = new SqlParameter("@Signature", SqlDbType.VarBinary, -1);
                            signatureParam.Value = signatureData ?? (object)DBNull.Value;
                            cmd.Parameters.Add(signatureParam);

                            cmd.ExecuteNonQuery();
                        }
                        ShowAlert(Alerts.Updated);
                        Save.Text = "Save";
                        txtusername.ReadOnly = false;
                    }

                    ClearForm();
                    DetailGrid();
                }
                catch (Exception ex)
                {
                    ShowAlert("An error occurred: " + ex.Message);
                    Utilities.LogErrors(ex);
                }
            }
        }

        private void ShowAlert(string message)
        {
            lbalert.Visible = true;
            lbalert.Text = message;
            lbalert.CssClass = "blinking-text";
        }

        private void ClearForm()
        {
            txtusername.Text = "";
            ddldept.SelectedIndex = 0;
            txtDivision.Text = "";
            txtpwd.Text = "";
            txtconpwd.Text = "";
            txtusername.ReadOnly = false;
            txtSystemNo.Text = "";
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtpwd.TextMode = TextBoxMode.Password;
            txtconpwd.TextMode = TextBoxMode.Password;
            DetailGrid();
        }

        private void DetailGrid()
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM USER_MASTER ORDER BY USER_ID DESC", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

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
                    GridDetail.Rows[0].Cells.Add(new TableCell { ColumnSpan = columncount, Text = "No Records Found" });
                }

                GridDetail.UseAccessibleHeader = true;
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        protected void view_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM USER_MASTER WHERE USER_ID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", i);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lbuser.Text = reader["USER_NAME"].ToString();
                    lbdept.Text = reader["USER_DEPT"].ToString();
                    lbdivision.Text = reader["USER_DIV"].ToString();
                    lbpwd.Text = reader["PASSWORD"].ToString();
                    lbconpwd.Text = reader["PASSWORD"].ToString();
                    lbSystemNo.Text = reader["SYSTEM_NO"].ToString();
                }
                con.Close();
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            DetailGrid();
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);
            con.Open();

            string sql = "SELECT * FROM USER_MASTER WHERE USER_ID = @UserID";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtusername.Text = reader["USER_NAME"].ToString();
                        txtDivision.Text = reader["USER_DIV"].ToString();
                        txtpwd.TextMode = TextBoxMode.SingleLine;
                        txtconpwd.TextMode = TextBoxMode.SingleLine;
                        txtpwd.Text = reader["PASSWORD"].ToString();
                        txtconpwd.Text = reader["PASSWORD"].ToString();
                  
           
                        string deptName = reader["USER_DEPT"].ToString().Trim();
                        string divName = reader["USER_DIV"].ToString().Trim();
                        string combined = deptName + " | " + divName;
                        txtSystemNo.Text = reader["SYSTEM_NO"].ToString();
                        reader.Close();

                        // Re-bind dropdown first
                        BindDepartmentDropdown();

                        // Now find and select the correct item
                        ListItem item = ddldept.Items.FindByText(combined);
                        if (item != null)
                        {
                            ddldept.SelectedIndex = ddldept.Items.IndexOf(item);
                        }
                        else
                        {
                            // Fallback: search by partial match or just set dept
                            foreach (ListItem li in ddldept.Items)
                            {
                                if (li.Text.StartsWith(deptName, StringComparison.OrdinalIgnoreCase))
                                {
                                    ddldept.SelectedIndex = ddldept.Items.IndexOf(li);
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            con.Close();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
            DetailGrid();
            Save.Text = "Update";
            txtusername.ReadOnly = true;
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            using (SqlCommand cmd = new SqlCommand("DELETE FROM USER_MASTER WHERE USER_ID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", i);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            ShowAlert(Alerts.deleted);
            DetailGrid();
        }

        protected void previledge1_Command(object sender, CommandEventArgs e)
        {
            string userId = e.CommandArgument.ToString();
            ViewState["id"] = userId;

            string privilegeString = GetPrivileges(userId);     // ← your existing method
            string[] privileges = string.IsNullOrEmpty(privilegeString) ? new string[0] : privilegeString.Split(',');

            // Very important → keep same order as you added in aspx page!
            var menus = new[]
            {
        // ──────────────────────────────────────────────
        //   Existing menus (keep same order!)
        // ──────────────────────────────────────────────
        new { View = CheckBox103,     Add = usermaster_chkb,      Edit = CheckBox8,      Delete = CheckBox9 },
        new { View = CheckBox101,     Add = partmaster_chkb,      Edit = CheckBox4,      Delete = CheckBox5 },
        new { View = CheckBox100,     Add = clientmaster_chkb,    Edit = CheckBox2,      Delete = CheckBox1 },
        new { View = CheckBox109,     Add = bom_chkb,             Edit = CheckBox21,     Delete = CheckBox43 },
        new { View = CheckBox124,     Add = departmentmaster_chkb,Edit = CheckBox125,    Delete = CheckBox126 },
        new { View = CheckBox127,     Add = machinemaster_chkb,   Edit = CheckBox128,    Delete = CheckBox129 },
        new { View = CheckBox107,     Add = dsmaster_chkb,        Edit = CheckBox16,     Delete = CheckBox17 },
        new { View = CheckBox102,     Add = transportmaster_chkb, Edit = CheckBox6,      Delete = CheckBox7 },
        new { View = CheckBox105,     Add = pricemaster_chkb,     Edit = CheckBox12,     Delete = CheckBox13 },
        new { View = CheckBox104,     Add = taxmaster_chkb,       Edit = CheckBox10,     Delete = CheckBox11 },
        new { View = CheckBox112,     Add = po_chkb,              Edit = CheckBox24,     Delete = CheckBox27 },
        new { View = CheckBox14,      Add = CheckBox15,           Edit = CheckBox18,     Delete = CheckBox19 },
        new { View = CheckBox114,     Add = vendorgr_chkb,        Edit = CheckBox28,     Delete = CheckBox31 },
        new { View = CheckBox121,     Add = producton2_chkb,      Edit = CheckBox36,     Delete = CheckBox39 },
        new { View = CheckBox120,     Add = producton1_chkb,      Edit = CheckBox34,     Delete = CheckBox37 },
        // new { View = CheckBox123,  Add = reports_chkb,         Edit = CheckBox3,      Delete = CheckBox42 },   ← REMOVED

        new { View = CheckBox142,     Add = storemovement_chkb,   Edit = CheckBox143,    Delete = CheckBox144 },
        new { View = chkPacking_View, Add = chkPacking_Add,       Edit = chkPacking_Edit,Delete = chkPacking_Delete },
        new { View = chkPlanAct_View, Add = chkPlanAct_Add,       Edit = chkPlanAct_Edit,Delete = chkPlanAct_Delete },

        // ──────────────────────────────────────────────
        //        NEW ITEMS YOU ADDED (VERY IMPORTANT!)
        // ──────────────────────────────────────────────
        new { View = chkGRNQC_View,              Add = chkGRNQC_Add,               Edit = chkGRNQC_Edit,               Delete = chkGRNQC_Delete },
        new { View = chkPhysicalStock_View,      Add = chkPhysicalStock_Add,       Edit = chkPhysicalStock_Edit,       Delete = chkPhysicalStock_Delete },
        new { View = chkCreditDebit_View,        Add = chkCreditDebit_Add,         Edit = chkCreditDebit_Edit,         Delete = chkCreditDebit_Delete },
        new { View = chkDC_View,                 Add = chkDC_Add,                  Edit = chkDC_Edit,                  Delete = chkDC_Delete },
        new { View = chkScrapIssue_View,         Add = chkScrapIssue_Add,          Edit = chkScrapIssue_Edit,          Delete = chkScrapIssue_Delete },
        new { View = chkScrapApprove_View,       Add = chkScrapApprove_Add,        Edit = chkScrapApprove_Edit,        Delete = chkScrapApprove_Delete },
        new { View = chkProdList_View,           Add = chkProdList_Add,            Edit = chkProdList_Edit,            Delete = chkProdList_Delete },
        new { View = chkFGQC_View,               Add = chkFGQC_Add,                Edit = chkFGQC_Edit,                Delete = chkFGQC_Delete },
        new { View = chkJobWorkDC_View,          Add = chkJobWorkDC_Add,           Edit = chkJobWorkDC_Edit,           Delete = chkJobWorkDC_Delete },

        new { View = chkPurchaseReport_View,     Add = chkPurchaseReport_Add,      Edit = chkPurchaseReport_Edit,      Delete = chkPurchaseReport_Delete },
        new { View = chkMatIssueReport_View,     Add = chkMatIssueReport_Add,      Edit = chkMatIssueReport_Edit,      Delete = chkMatIssueReport_Delete },
        new { View = chkMatReqReport_View,       Add = chkMatReqReport_Add,        Edit = chkMatReqReport_Edit,        Delete = chkMatReqReport_Delete },
        new { View = chkStockReports_View,       Add = chkStockReports_Add,        Edit = chkStockReports_Edit,        Delete = chkStockReports_Delete },
        new { View = chkPackingDetailsReport_View,Add = chkPackingDetailsReport_Add,Edit = chkPackingDetailsReport_Edit,Delete = chkPackingDetailsReport_Delete },
        new { View = chkWorkOrderReport_View,    Add = chkWorkOrderReport_Add,     Edit = chkWorkOrderReport_Edit,     Delete = chkWorkOrderReport_Delete },
        new { View = chkPlanVsActualReport_View, Add = chkPlanVsActualReport_Add,  Edit = chkPlanVsActualReport_Edit,  Delete = chkPlanVsActualReport_Delete },
        new { View = chkWIPReport_View,          Add = chkWIPReport_Add,           Edit = chkWIPReport_Edit,           Delete = chkWIPReport_Delete },
        new { View = chkGRReports_View,          Add = chkGRReports_Add,           Edit = chkGRReports_Edit,           Delete = chkGRReports_Delete },
        new { View = chkDCReports_View,          Add = chkDCReports_Add,           Edit = chkDCReports_Edit,           Delete = chkDCReports_Delete },
        new { View = chkRMCReport_View,          Add = chkRMCReport_Add,           Edit = chkRMCReport_Edit,           Delete = chkRMCReport_Delete },
        new { View = chkFGQCReport_View,         Add = chkFGQCReport_Add,          Edit = chkFGQCReport_Edit,          Delete = chkFGQCReport_Delete },
        new { View = chkScrapIssueReport_View,   Add = chkScrapIssueReport_Add,    Edit = chkScrapIssueReport_Edit,    Delete = chkScrapIssueReport_Delete },
        new { View = chkScrapInvoiceReport_View, Add = chkScrapInvoiceReport_Add,  Edit = chkScrapInvoiceReport_Edit,  Delete = chkScrapInvoiceReport_Delete },
        new { View = chkCreditDebitReport_View,  Add = chkCreditDebitReport_Add,   Edit = chkCreditDebitReport_Edit,   Delete = chkCreditDebitReport_Delete },

        // ───────── NEW REPORTS ─────────
new { View = chkPurchaseRequest_View, Add = chkPurchaseRequest_Add, Edit = chkPurchaseRequest_Edit, Delete = chkPurchaseRequest_Delete },
new { View = chkPurchaseIssue_View,   Add = chkPurchaseIssue_Add,   Edit = chkPurchaseIssue_Edit,   Delete = chkPurchaseIssue_Delete },

        new { View = CheckBox3, Add = CheckBox20, Edit = CheckBox22, Delete = CheckBox23},
        new { View = CheckBox25, Add = CheckBox26, Edit = CheckBox29, Delete = CheckBox30},
        new { View = CheckBox32, Add = CheckBox33, Edit = CheckBox35, Delete = CheckBox38},
        new { View = CheckBox40, Add = CheckBox41, Edit = CheckBox42, Delete = CheckBox44},
       new { View = chkDashboard_View, Add = chkDashboard_Add, Edit = chkDashboard_Edit, Delete = chkDashboard_Delete }  // 👈 NEW (192, 193, 194, 195)


    };

            int index = 0;
            foreach (var menu in menus)
            {
                menu.View.Checked = index < privileges.Length && privileges[index++].Trim() == "1";
                menu.Add.Checked = index < privileges.Length && privileges[index++].Trim() == "2";
                menu.Edit.Checked = index < privileges.Length && privileges[index++].Trim() == "3";
                menu.Delete.Checked = index < privileges.Length && privileges[index++].Trim() == "4";
            }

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

            StringBuilder privilegeString = new StringBuilder();

            var menus = new[]
            {
        // Must be **exactly same order** as above!
        new { View = CheckBox103,     Add = usermaster_chkb,      Edit = CheckBox8,      Delete = CheckBox9 },
        new { View = CheckBox101,     Add = partmaster_chkb,      Edit = CheckBox4,      Delete = CheckBox5 },
        new { View = CheckBox100,     Add = clientmaster_chkb,    Edit = CheckBox2,      Delete = CheckBox1 },
        new { View = CheckBox109,     Add = bom_chkb,             Edit = CheckBox21,     Delete = CheckBox43 },
        new { View = CheckBox124,     Add = departmentmaster_chkb,Edit = CheckBox125,    Delete = CheckBox126 },
        new { View = CheckBox127,     Add = machinemaster_chkb,   Edit = CheckBox128,    Delete = CheckBox129 },
        new { View = CheckBox107,     Add = dsmaster_chkb,        Edit = CheckBox16,     Delete = CheckBox17 },
        new { View = CheckBox102,     Add = transportmaster_chkb, Edit = CheckBox6,      Delete = CheckBox7 },
        new { View = CheckBox105,     Add = pricemaster_chkb,     Edit = CheckBox12,     Delete = CheckBox13 },
        new { View = CheckBox104,     Add = taxmaster_chkb,       Edit = CheckBox10,     Delete = CheckBox11 },
        new { View = CheckBox112,     Add = po_chkb,              Edit = CheckBox24,     Delete = CheckBox27 },
        new { View = CheckBox14,      Add = CheckBox15,           Edit = CheckBox18,     Delete = CheckBox19 },
        new { View = CheckBox114,     Add = vendorgr_chkb,        Edit = CheckBox28,     Delete = CheckBox31 },
        new { View = CheckBox121,     Add = producton2_chkb,      Edit = CheckBox36,     Delete = CheckBox39 },
        new { View = CheckBox120,     Add = producton1_chkb,      Edit = CheckBox34,     Delete = CheckBox37 },
        // reports removed

        new { View = CheckBox142,     Add = storemovement_chkb,   Edit = CheckBox143,    Delete = CheckBox144 },
        new { View = chkPacking_View, Add = chkPacking_Add,       Edit = chkPacking_Edit,Delete = chkPacking_Delete },
        new { View = chkPlanAct_View, Add = chkPlanAct_Add,       Edit = chkPlanAct_Edit,Delete = chkPlanAct_Delete },

        // New added items — same order very important!
        new { View = chkGRNQC_View,              Add = chkGRNQC_Add,               Edit = chkGRNQC_Edit,               Delete = chkGRNQC_Delete },
        new { View = chkPhysicalStock_View,      Add = chkPhysicalStock_Add,       Edit = chkPhysicalStock_Edit,       Delete = chkPhysicalStock_Delete },
        new { View = chkCreditDebit_View,        Add = chkCreditDebit_Add,         Edit = chkCreditDebit_Edit,         Delete = chkCreditDebit_Delete },
        new { View = chkDC_View,                 Add = chkDC_Add,                  Edit = chkDC_Edit,                  Delete = chkDC_Delete },
        new { View = chkScrapIssue_View,         Add = chkScrapIssue_Add,          Edit = chkScrapIssue_Edit,          Delete = chkScrapIssue_Delete },
        new { View = chkScrapApprove_View,       Add = chkScrapApprove_Add,        Edit = chkScrapApprove_Edit,        Delete = chkScrapApprove_Delete },
        new { View = chkProdList_View,           Add = chkProdList_Add,            Edit = chkProdList_Edit,            Delete = chkProdList_Delete },
        new { View = chkFGQC_View,               Add = chkFGQC_Add,                Edit = chkFGQC_Edit,                Delete = chkFGQC_Delete },
        new { View = chkJobWorkDC_View,          Add = chkJobWorkDC_Add,           Edit = chkJobWorkDC_Edit,           Delete = chkJobWorkDC_Delete },

        new { View = chkPurchaseReport_View,     Add = chkPurchaseReport_Add,      Edit = chkPurchaseReport_Edit,      Delete = chkPurchaseReport_Delete },
        new { View = chkMatIssueReport_View,     Add = chkMatIssueReport_Add,      Edit = chkMatIssueReport_Edit,      Delete = chkMatIssueReport_Delete },
        new { View = chkMatReqReport_View,       Add = chkMatReqReport_Add,        Edit = chkMatReqReport_Edit,        Delete = chkMatReqReport_Delete },
        new { View = chkStockReports_View,       Add = chkStockReports_Add,        Edit = chkStockReports_Edit,        Delete = chkStockReports_Delete },
        new { View = chkPackingDetailsReport_View,Add = chkPackingDetailsReport_Add,Edit = chkPackingDetailsReport_Edit,Delete = chkPackingDetailsReport_Delete },
        new { View = chkWorkOrderReport_View,    Add = chkWorkOrderReport_Add,     Edit = chkWorkOrderReport_Edit,     Delete = chkWorkOrderReport_Delete },
        new { View = chkPlanVsActualReport_View, Add = chkPlanVsActualReport_Add,  Edit = chkPlanVsActualReport_Edit,  Delete = chkPlanVsActualReport_Delete },
        new { View = chkWIPReport_View,          Add = chkWIPReport_Add,           Edit = chkWIPReport_Edit,           Delete = chkWIPReport_Delete },
        new { View = chkGRReports_View,          Add = chkGRReports_Add,           Edit = chkGRReports_Edit,           Delete = chkGRReports_Delete },
        new { View = chkDCReports_View,          Add = chkDCReports_Add,           Edit = chkDCReports_Edit,           Delete = chkDCReports_Delete },
        new { View = chkRMCReport_View,          Add = chkRMCReport_Add,           Edit = chkRMCReport_Edit,           Delete = chkRMCReport_Delete },
        new { View = chkFGQCReport_View,         Add = chkFGQCReport_Add,          Edit = chkFGQCReport_Edit,          Delete = chkFGQCReport_Delete },
        new { View = chkScrapIssueReport_View,   Add = chkScrapIssueReport_Add,    Edit = chkScrapIssueReport_Edit,    Delete = chkScrapIssueReport_Delete },
        new { View = chkScrapInvoiceReport_View, Add = chkScrapInvoiceReport_Add,  Edit = chkScrapInvoiceReport_Edit,  Delete = chkScrapInvoiceReport_Delete },
        new { View = chkCreditDebitReport_View,  Add = chkCreditDebitReport_Add,   Edit = chkCreditDebitReport_Edit,   Delete = chkCreditDebitReport_Delete },

        // ───────── NEW REPORTS ─────────
new { View = chkPurchaseRequest_View, Add = chkPurchaseRequest_Add, Edit = chkPurchaseRequest_Edit, Delete = chkPurchaseRequest_Delete },
new { View = chkPurchaseIssue_View,   Add = chkPurchaseIssue_Add,   Edit = chkPurchaseIssue_Edit,   Delete = chkPurchaseIssue_Delete },

        new { View = CheckBox3, Add = CheckBox20, Edit = CheckBox22, Delete = CheckBox23}, // 176, 177, 178, 179
        new { View = CheckBox25, Add = CheckBox26, Edit = CheckBox29, Delete = CheckBox30}, // 180, 181, 182, 183
        new { View = CheckBox32, Add = CheckBox33, Edit = CheckBox35, Delete = CheckBox38}, // 184, 185, 186, 187
        new { View = CheckBox40, Add = CheckBox41, Edit = CheckBox42, Delete = CheckBox44}, // 188, 189, 190, 191
                new { View = chkDashboard_View, Add = chkDashboard_Add, Edit = chkDashboard_Edit, Delete = chkDashboard_Delete } // 👈 NEW (192, 193, 194, 195)


    };

            foreach (var menu in menus)
            {
                privilegeString.Append(menu.View.Checked ? "1" : "0").Append(",");
                privilegeString.Append(menu.Add.Checked ? "2" : "0").Append(",");
                privilegeString.Append(menu.Edit.Checked ? "3" : "0").Append(",");
                privilegeString.Append(menu.Delete.Checked ? "4" : "0").Append(",");
            }

            string finalPrivilegeString = privilegeString.ToString().TrimEnd(',');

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

            ScriptManager.RegisterStartupScript(this, GetType(), "success",
                "alert('Privileges saved successfully!'); $('#myModal3').modal('hide');", true);
        }

        private string GetPrivileges(string userId)
        {
            string sql = "SELECT WEBPRIVILEGE FROM USER_MASTER WHERE USER_ID = @id";
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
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