using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Asn1.Cmp;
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

namespace IERP.PRODUCTION
{
    public partial class PRODUCTION_ENTRY_DAYWISE : System.Web.UI.Page
    {
        private string[] privileges;
        string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection conStr1 = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["username"].ToString();
            lbalert.Visible = false;
            lbalert.Text = "";
            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);
                    SetVisibility(privileges);
                }

                BindLineName();
                BindDept();
                ToggleMachineLineVisibility();

                // 👈 FIX: use department-filtered machine list on initial load too,
                // since BindDept() already auto-selects the logged-in user's department.
                // Previously this called BindMacNameNo() (no WHERE clause), which loaded
                // ALL machines regardless of the auto-selected department.
                BindMacNameNoByDept(ddlDept.SelectedValue);

                BindPartNameNo();
                BindDraftGrid();
                BindGrid();

                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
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
            if (arr.Length < 100) return;

            string addPermission = arr[185];
            System.Diagnostics.Debug.WriteLine("arr[185]: " + arr[185]);

            Save_Draft.Visible = addPermission == "2";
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

            string editPermission = privileges[186];
            string deletePermission = privileges[187];

            TableCell actionCell = e.Row.Cells[10];
            var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

            LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Ed");
            LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");

            if (editButton != null) editButton.Visible = editPermission == "3";
            if (deleteButton != null) deleteButton.Visible = deletePermission == "4";
        }

        private void BindLineName()
        {
            string query = "SELECT LINE_NAME FROM LINE_MASTER";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlLine.DataSource = dr;
                    ddlLine.DataTextField = "LINE_NAME";   // what user sees
                    ddlLine.DataValueField = "LINE_NAME";  // value (same here)

                    ddlLine.DataBind();
                    //ddlLineName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Supplier", ""));
                }
            }

            // Add default item at top
            ddlLine.Items.Insert(0, new ListItem("Select", ""));
        }

        private void BindDept()
        {
            string query = "SELECT USER_DEPT FROM USER_MASTER";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlDept.DataSource = dr;
                    ddlDept.DataTextField = "USER_DEPT";
                    ddlDept.DataValueField = "USER_DEPT";

                    ddlDept.DataBind();
                }
            }

            // Add default item at top
            ddlDept.Items.Insert(0, new ListItem("Select", ""));

            // ---- Auto-fetch logged-in user's department ----
            string userDept = "";
            string userId = Session["id"]?.ToString();

            string defaultUserQuery = "SELECT USER_DEPT FROM USER_MASTER WHERE USER_ID = @UserId";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(defaultUserQuery, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    con.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        userDept = result.ToString().Trim();
                    }
                }
            }

            // Set dropdown selected value automatically
            if (!string.IsNullOrEmpty(userDept) && ddlDept.Items.FindByValue(userDept) != null)
            {
                ddlDept.SelectedValue = userDept;
            }
        }

        private void BindMacNameNo()
        {
            string query = "SELECT CONCAT(MACHINE_NAME, ' | ', MACHINE_NO) AS MachineInfo FROM MACHINE_MASTER;";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlMachine.DataSource = dr;
                    ddlMachine.DataTextField = "MachineInfo";   // what user sees
                    ddlMachine.DataValueField = "MachineInfo";  // value (same here)

                    ddlMachine.DataBind();
                }
            }

            // Add default item at top
            ddlMachine.Items.Insert(0, new ListItem("Select", ""));
        }

        // 👈 NEW: extracted the department-filtered machine query (previously only
        // lived inside ddlDept_SelectedIndexChanged) into a reusable helper so
        // Page_Load can call it too, keeping the machine list in sync with whatever
        // department is currently selected (including the auto-selected one).
        private void BindMacNameNoByDept(string deptId)
        {
            string query = @"SELECT CONCAT(MACHINE_NAME, ' | ', MACHINE_NO) AS MachineInfo 
         FROM MACHINE_MASTER 
         WHERE CAST(DESCRIPTION AS VARCHAR(MAX)) = @Dept";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Dept", (deptId ?? "").Trim());

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        ddlMachine.DataSource = dr;
                        ddlMachine.DataTextField = "MachineInfo";
                        ddlMachine.DataValueField = "MachineInfo";

                        ddlMachine.DataBind();
                    }
                }
            }

            ddlMachine.Items.Insert(0, new ListItem("Select", ""));
        }

        private void BindPartNameNo()
        {
            string query = "SELECT CONCAT(PART_NAME, ' | ', PART_NO) AS PartInfo FROM PART_MASTER WHERE type IN ('FINISHED GOODS','SUB-FG')";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlPartNameNo.DataSource = dr;
                    ddlPartNameNo.DataTextField = "PartInfo";   // what user sees
                    ddlPartNameNo.DataValueField = "PartInfo";  // value (same here)

                    ddlPartNameNo.DataBind();
                }
            }

            // Add default item at top
            ddlPartNameNo.Items.Insert(0, new ListItem("Select", ""));
        }

        protected void SaveDraft_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text) ||
        string.IsNullOrWhiteSpace(ddlPartNameNo.SelectedValue) ||
        string.IsNullOrWhiteSpace(txtProdQty.Text) ||
        string.IsNullOrWhiteSpace(ddlDept.SelectedValue))
            {
                lbalert.Visible = true;
                lbalert.CssClass = "blinking-text"; // keeps the blink so it stands out
                lbalert.Text = "Date, Part No, Quantity and Department are required";
                lbalert.ForeColor = System.Drawing.Color.Red;
                return;
            }
            try
            {
                int rowsAffected = 0;

                if (Save_Draft.Text == "Save Draft")
                {
                    string query = @"INSERT INTO PRODUCTION_ENTRY_DAYWISE 
                (ENTRY_DATE, DEPARTMENT, LINE, MACHINE_NAME, MACHINE_NUMBER, PART_NAME, PART_NUMBER, PRODUCTION_QTY, START_TIME, END_TIME, REMARKS, CREATED_DATE, USER_STAMP, DRAFT_STATUS) 
                VALUES (@EntryDate, @Dept, @Line, @MacName, @MacNo, @PartName, @PartNo, @ProdQty, @StartTime, @EndTime, @Remarks, @CreatedDate, @User, @DraftStatus)";

                    string[] macData = ddlMachine.SelectedValue.Trim().Split('|');
                    string macName = macData.Length > 0 ? macData[0].Trim() : "";
                    string macNo = macData.Length > 1 ? macData[1].Trim() : "";

                    string[] partData = ddlPartNameNo.SelectedValue.Trim().Split('|');
                    string partName = partData.Length > 0 ? partData[0].Trim() : "";
                    string partNo = partData.Length > 1 ? partData[1].Trim() : "";

                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@EntryDate", txtDate.Text.Trim());
                            cmd.Parameters.AddWithValue("@Dept", ddlDept.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@Line", ddlLine.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@MacName", macName.Trim());
                            cmd.Parameters.AddWithValue("@MacNo", macNo.Trim());
                            cmd.Parameters.AddWithValue("@PartName", partName.Trim());
                            cmd.Parameters.AddWithValue("@PartNo", partNo.Trim());
                            cmd.Parameters.AddWithValue("@ProdQty", txtProdQty.Text.Trim());
                            cmd.Parameters.AddWithValue("@StartTime", txtStartTime.Text.Trim());
                            cmd.Parameters.AddWithValue("@EndTime", txtEndTime.Text.Trim());
                            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text.Trim());
                            cmd.Parameters.AddWithValue("@DraftStatus", "Draft");

                            con.Open();
                            rowsAffected = cmd.ExecuteNonQuery();
                        }
                    }

                    ddlDept.Enabled = false;

                    if (rowsAffected > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Saved Successfully";
                        lbalert.ForeColor = System.Drawing.Color.Green;
                    }

                    ClearFields();
                    BindDraftGrid();
                    BindGrid();
                }
                else if (Save_Draft.Text == "Update")
                {
                    string query = @"UPDATE PRODUCTION_ENTRY_DAYWISE
                SET 
                    ENTRY_DATE = @EntryDate,
                    DEPARTMENT = @Dept,
                    LINE = @Line,
                    MACHINE_NAME = @MacName,
                    MACHINE_NUMBER = @MacNo,
                    PART_NAME = @PartName,
                    PART_NUMBER = @PartNo,
                    PRODUCTION_QTY = @ProdQty,
                    START_TIME = @StartTime,
                    END_TIME = @EndTime,
                    REMARKS = @Remarks,
                    CREATED_DATE = @CreatedDate,
                    USER_STAMP = @User,
                    DRAFT_STATUS = @DraftStatus
                WHERE ID = @ID;";

                    string[] macData = ddlMachine.SelectedValue.Trim().Split('|');
                    string macName = macData.Length > 0 ? macData[0].Trim() : "";
                    string macNo = macData.Length > 1 ? macData[1].Trim() : "";

                    string[] partData = ddlPartNameNo.SelectedValue.Trim().Split('|');
                    string partName = partData.Length > 0 ? partData[0].Trim() : "";
                    string partNo = partData.Length > 1 ? partData[1].Trim() : "";

                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@EntryDate", txtDate.Text.Trim());
                            cmd.Parameters.AddWithValue("@Dept", ddlDept.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@Line", ddlLine.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@MacName", macName.Trim());
                            cmd.Parameters.AddWithValue("@MacNo", macNo.Trim());
                            cmd.Parameters.AddWithValue("@PartName", partName.Trim());
                            cmd.Parameters.AddWithValue("@PartNo", partNo.Trim());
                            cmd.Parameters.AddWithValue("@ProdQty", txtProdQty.Text.Trim());
                            cmd.Parameters.AddWithValue("@StartTime", txtStartTime.Text.Trim());
                            cmd.Parameters.AddWithValue("@EndTime", txtEndTime.Text.Trim());
                            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@User", lbusername.Text.Trim());

                            if (hfDraftStatus.Value == "Saved")
                            {
                                cmd.Parameters.AddWithValue("@DraftStatus", "Saved");
                            }
                            else if (hfDraftStatus.Value == "Draft")
                            {
                                cmd.Parameters.AddWithValue("@DraftStatus", "Draft");
                            }

                            cmd.Parameters.AddWithValue("@ID", hfRecordID.Value);

                            con.Open();
                            rowsAffected = cmd.ExecuteNonQuery();
                        }
                    }

                    ddlDept.Enabled = false;

                    if (rowsAffected > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Updated Successfully";
                        lbalert.ForeColor = System.Drawing.Color.Green;
                    }

                    ClearFields();
                    BindDraftGrid();
                    BindGrid();

                    Save_Draft.Text = "Save Draft";
                    DateTime currentDate = Convert.ToDateTime(DateTime.Now);
                    txtDate.Text = currentDate.ToString("yyyy-MM-dd");
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void BindDraftGrid()
        {
            string query = $"SELECT * FROM PRODUCTION_ENTRY_DAYWISE WHERE USER_STAMP='{lbusername.Text.Trim()}' and DRAFT_STATUS='Draft'";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            DraftGrid.DataSource = dt;
                            DraftGrid.DataBind();
                            DraftGrid.Visible = true;
                            Save.Visible = true;
                            ddlDept.Enabled = false;
                        }
                        else
                        {
                            DraftGrid.Visible = false;
                            Save.Visible = false;
                            ddlDept.Enabled = true;
                        }
                    }
                }
            }
        }

        private void ClearFields()
        {
            // Clear TextBoxes
            txtRemarks.Text = "";
            txtProdQty.Text = "";
            txtStartTime.Text = "";
            txtEndTime.Text = "";

            // Reset DropDownLists
            ddlPartNameNo.SelectedIndex = 0;
            ddlLine.SelectedIndex = 0;
            ddlMachine.SelectedIndex = 0;
            // 👈 FIX: removed "ddlDept.SelectedIndex = 0;" here.
            // Resetting department to "Select" on every Save Draft (ClearFields is
            // called right after a successful save) was wiping out the user's
            // department selection even though ddlDept.Enabled = false keeps it
            // visually locked - so it looked blank/reset after each Save Draft click.
            // Department should persist across saves in the same session.
            BindGrid();
            BindDraftGrid();

            lbalert.Visible = false;
            lbalert.Text = "";
        }

        public string GeneratePRId()
        {
            string fy = GetFinancialYear(); // 2627

            int lastNo = GetLastNumber(fy);
            int nextNo = lastNo + 1;

            string formattedNo = nextNo.ToString("D4"); // 0001

            return $"SUFLINE{fy}-{formattedNo}";
        }

        public int GetLastNumber(string fy)
        {
            string query = @"
                SELECT ISNULL(MAX(CAST(RIGHT(PR_ID, 4) AS INT)), 0)
                FROM PRODUCTION_ENTRY_DAYWISE
                WHERE PR_ID LIKE @Prefix";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Prefix", "SUFLINE" + fy + "-%");

                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public string GetFinancialYear()
        {
            DateTime today = DateTime.Now;

            int year = today.Year;
            int nextYear = year + 1;

            // Financial year starts in April
            if (today.Month < 4)
            {
                year = year - 1;
                nextYear = year + 1;
            }

            string fy = year.ToString().Substring(2, 2) + nextYear.ToString().Substring(2, 2);

            return fy; // Example: "2627"
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            int rowsAffected = 0;

            string prID = GeneratePRId();

            string query = @"UPDATE PRODUCTION_ENTRY_DAYWISE 
                SET PR_ID = @prID, DRAFT_STATUS = 'Saved', CREATED_DATE = @Time 
                WHERE USER_STAMP = @User and DRAFT_STATUS = 'Draft'";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@prID", prID.Trim());
                    cmd.Parameters.AddWithValue("@User", lbusername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Time", DateTime.Now);

                    con.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }

            if (rowsAffected > 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "Saved Successfully";
                lbalert.ForeColor = System.Drawing.Color.Green;
            }

            BindDraftGrid();
            BindGrid();
        }

        private void BindGrid()
        {
            string query = "SELECT * FROM PRODUCTION_ENTRY_DAYWISE WHERE DRAFT_STATUS = 'Saved' ORDER BY CREATED_DATE DESC";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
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
                            GridDetail.Rows[0].Cells.Add(new TableCell());
                            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                            GridDetail.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                        }

                        GridDetail.UseAccessibleHeader = true;
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;

            Response.AddHeader("content-disposition", "attachment;filename=MaintenanceRecord.xls");

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            GridDetail.AllowPaging = false;

            // Rebind Grid
            BindGrid();

            // Hide Action column
            GridDetail.Columns[10].Visible = false;

            foreach (TableCell cell in GridDetail.HeaderRow.Cells)
            {
                cell.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B9BD5");
                cell.ForeColor = System.Drawing.Color.White;
                cell.Font.Bold = true;
            }

            GridDetail.RenderControl(hw);

            Response.Output.Write(sw.ToString());

            Response.Flush();
            Response.End();

            // Show again
            GridDetail.Columns[10].Visible = true;
        }

        public override void VerifyRenderingInServerForm(System.Web.UI.Control control)
        {
            // Required for GridView export
        }

        private void SetDropDownSafe(DropDownList ddl, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                ddl.SelectedIndex = 0;
                return;
            }

            value = value.Trim();

            ListItem match = ddl.Items.Cast<ListItem>()
                .FirstOrDefault(item => string.Equals(item.Value.Trim(), value, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                ddl.ClearSelection();
                match.Selected = true;
            }
            else
            {
                ddl.SelectedIndex = 0; // fallback to "Select"
            }
        }

        protected void edit_Draft_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM PRODUCTION_ENTRY_DAYWISE WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                DateTime entryDate = Convert.ToDateTime(reader["ENTRY_DATE"]);
                txtDate.Text = entryDate.ToString("yyyy-MM-dd");
                string partNameNo = $"{reader["PART_NAME"].ToString().Trim()} | {reader["PART_NUMBER"].ToString().Trim()}";
                SetDropDownSafe(ddlPartNameNo, partNameNo);
                txtRemarks.Text = reader["REMARKS"].ToString().Trim();
                SetDropDownSafe(ddlDept, reader["DEPARTMENT"].ToString().Trim());
                ToggleMachineLineVisibility();
                txtProdQty.Text = reader["PRODUCTION_QTY"].ToString().Trim();
                SetDropDownSafe(ddlLine, reader["LINE"].ToString().Trim());

                if (reader["START_TIME"] != DBNull.Value)
                {
                    TimeSpan time = (TimeSpan)reader["START_TIME"];
                    txtStartTime.Text = time.ToString(@"hh\:mm");
                }

                string macNameNo = $"{reader["MACHINE_NAME"].ToString().Trim()} | {reader["MACHINE_NUMBER"].ToString().Trim()}";
                SetDropDownSafe(ddlMachine, macNameNo.Trim());

                if (reader["END_TIME"] != DBNull.Value)
                {
                    TimeSpan time = (TimeSpan)reader["END_TIME"];
                    txtEndTime.Text = time.ToString(@"hh\:mm");
                }

                hfRecordID.Value = i.ToString().Trim();
                hfDraftStatus.Value = reader["DRAFT_STATUS"].ToString().Trim();
                Save_Draft.Text = "Update";
            }
            conStr1.Close();

            BindDraftGrid();
            BindGrid();

            lbalert.Visible = false;
            lbalert.Text = "";
        }

        protected void delete_Draft_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM PRODUCTION_ENTRY_DAYWISE WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            cmd.ExecuteNonQuery();
            conStr1.Close();
            ClearFields();
            lbalert.Visible = true;
            lbalert.Text = "Deleted successfully!";
            BindDraftGrid();
            BindGrid();
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM PRODUCTION_ENTRY_DAYWISE WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                DateTime entryDate = Convert.ToDateTime(reader["ENTRY_DATE"]);
                txtDate.Text = entryDate.ToString("yyyy-MM-dd");
                string partNameNo = $"{reader["PART_NAME"].ToString().Trim()} | {reader["PART_NUMBER"].ToString().Trim()}";
                SetDropDownSafe(ddlPartNameNo, partNameNo);
                txtRemarks.Text = reader["REMARKS"].ToString().Trim();
                SetDropDownSafe(ddlDept, reader["DEPARTMENT"].ToString().Trim());
                ToggleMachineLineVisibility();
                txtProdQty.Text = reader["PRODUCTION_QTY"].ToString().Trim();
                SetDropDownSafe(ddlLine, reader["LINE"].ToString().Trim());

                if (reader["START_TIME"] != DBNull.Value)
                {
                    TimeSpan time = (TimeSpan)reader["START_TIME"];
                    txtStartTime.Text = time.ToString(@"hh\:mm");
                }

                string macNameNo = $"{reader["MACHINE_NAME"].ToString().Trim()} | {reader["MACHINE_NUMBER"].ToString().Trim()}";
                SetDropDownSafe(ddlMachine, macNameNo.Trim());

                if (reader["END_TIME"] != DBNull.Value)
                {
                    TimeSpan time = (TimeSpan)reader["END_TIME"];
                    txtEndTime.Text = time.ToString(@"hh\:mm");
                }

                hfRecordID.Value = i.ToString().Trim();
                hfDraftStatus.Value = reader["DRAFT_STATUS"].ToString().Trim();
                Save_Draft.Text = "Update";
            }
            conStr1.Close();

            BindDraftGrid();
            BindGrid();

            lbalert.Visible = false;
            lbalert.Text = "";
        }
        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM PRODUCTION_ENTRY_DAYWISE WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            cmd.ExecuteNonQuery();
            conStr1.Close();
            ClearFields();
            lbalert.Visible = true;
            lbalert.Text = "Deleted successfully!";
            BindDraftGrid();
            BindGrid();
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            DateTime currentDate = Convert.ToDateTime(DateTime.Now);
            txtDate.Text = currentDate.ToString("yyyy-MM-dd");

            Save_Draft.Text = "Save Draft";

            BindDraftGrid();
            BindGrid();
        }

        // 👈 CHANGED (per user request): Line and Machine should NOT reserve empty
        // space when hidden. Whichever one is visible should slide into the
        // freed-up cell with NO gap. So we go back to real Visible=true/false -
        // the hidden panel is removed from the render tree entirely. Because the
        // form uses CSS Grid auto-placement (not explicit grid-column per field),
        // the next rendered field automatically fills the next open cell.
        // Date / Part / Department / Production Qty (cells 1-4) are always visible,
        // so they never move. Start Time / End Time / Remarks live in a separate
        // grid row, so they are never affected by Line/Machine toggling either.
        private void ToggleMachineLineVisibility()
        {
            string deptSelected = ddlDept.SelectedItem?.Text.Trim().ToUpper() ?? "";

            if (deptSelected == "CUTTING")
            {
                pnlMachine.Visible = true;
                pnlLine.Visible = false; // 👈 removed entirely - Machine slides into cell 5
            }
            else if (deptSelected == "STITCHING")
            {
                pnlMachine.Visible = false; // 👈 removed entirely - cell 6 simply stays empty
                pnlLine.Visible = true;
            }
            else
            {
                pnlMachine.Visible = true;
                pnlLine.Visible = true;
            }
        }

        protected void ddlDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 👈 now reuses the same helper Page_Load calls, so behavior is
            // identical whether the department was auto-set or manually changed.
            BindMacNameNoByDept(ddlDept.SelectedValue);

            ToggleMachineLineVisibility();   // NEW

            BindDraftGrid();
            BindGrid();
        }
    }
}