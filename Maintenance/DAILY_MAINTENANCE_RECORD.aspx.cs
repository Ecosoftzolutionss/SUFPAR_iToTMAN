using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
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

namespace IERP.Maintenance
{
    public partial class DAILY_MAINTENANCE_RECORD : System.Web.UI.Page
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

            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);
                    SetVisibility(privileges);
                }

                BindLineName();
                BindMacNameNo();
                BindSpareList();
                BindDraftGrid();
                BindGrid();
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

            string addPermission = arr[181];
            System.Diagnostics.Debug.WriteLine("arr[181]: " + arr[181]);

            SaveDraft.Visible = addPermission == "2";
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

            string editPermission = privileges[182];
            string deletePermission = privileges[183];

            TableCell actionCell = e.Row.Cells[8];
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

                    ddlLineName.DataSource = dr;
                    ddlLineName.DataTextField = "LINE_NAME";   // what user sees
                    ddlLineName.DataValueField = "LINE_NAME";  // value (same here)

                    ddlLineName.DataBind();
                    //ddlLineName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Supplier", ""));
                }
            }

            // Add default item at top
            ddlLineName.Items.Insert(0, new ListItem("Select", ""));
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

                    ddlMacName.DataSource = dr;
                    ddlMacName.DataTextField = "MachineInfo";   // what user sees
                    ddlMacName.DataValueField = "MachineInfo";  // value (same here)

                    ddlMacName.DataBind();
                }
            }

            // Add default item at top
            ddlMacName.Items.Insert(0, new ListItem("Select", ""));
        }

        private void BindSpareList()
        {
            string query = "SELECT DISTINCT CONCAT(PART_NO, ' | ', PART_NAME) AS GRInfo FROM GOODS_RECEIPT_DETAILS;";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlSpareList.DataSource = dr;
                    ddlSpareList.DataTextField = "GRInfo";   // what user sees
                    ddlSpareList.DataValueField = "GRInfo";  // value (same here)

                    ddlSpareList.DataBind();
                }
            }

            // Add default item at top
            ddlSpareList.Items.Insert(0, new ListItem("Select", ""));
        }

        protected void SaveDraft_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlLineName.SelectedValue == "" || string.IsNullOrWhiteSpace(txtFromDate.Text) || ddlMacName.SelectedValue == "" || string.IsNullOrWhiteSpace(txtToDate.Text) || ddlStatus.SelectedValue == "")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please fill all required fields!";
                    return;
                }

                string[] macNameNo = ddlMacName.SelectedValue.ToString().Split('|');
                string macName = macNameNo[0].Trim();
                string macNo = macNameNo[1].Trim();


                List<string> names = new List<string>();
                List<string> numbers = new List<string>();

                foreach (ListItem item in ddlSpareList.Items)
                {
                    if (item.Selected)
                    {
                        // Example: "name | no"
                        string[] parts = item.Text.Split('|');

                        if (parts.Length == 2)
                        {
                            numbers.Add(parts[0].Trim());     // name
                            names.Add(parts[1].Trim());   // no
                        }
                    }
                }

                string nameList = string.Join(", ", names);
                string numberList = string.Join(", ", numbers);


                DateTime fromDate = DateTime.Parse(txtFromDate.Text);
                DateTime toDate = DateTime.Parse(txtToDate.Text);


                byte[] pdfBytes = null;
                string fileName = null;

                if (fuInvoicePDF.HasFile)
                {
                    string extension = Path.GetExtension(fuInvoicePDF.FileName).ToLower();
                    if (extension != ".pdf")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Only PDF files are allowed!');", true);
                        return;
                    }

                    // Optional: size limit (e.g. 10 MB)
                    if (fuInvoicePDF.PostedFile.ContentLength > 10 * 1024 * 1024)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('File size exceeds 10MB limit!');", true);
                        return;
                    }

                    pdfBytes = fuInvoicePDF.FileBytes;
                    fileName = fuInvoicePDF.FileName;
                }


                int rowsAffected = 0;

                if (SaveDraft.Text == "Save Draft")
                {
                    string query = @"INSERT INTO DAILY_MAINTENANCE_RECORD 
                        (LINE_NAME, MACHINE_NAME, MACHINE_NUMBER, STATUS, FROM_DATE, TO_DATE, MECHANIC_NAME, GR_PART_NUMBER, GR_PART_NAME, REMARKS, PDF_FILE, PDF_FILENAME, USER_STAMP, TIME_STAMP, DRAFT_STATUS) 
                        VALUES (@LineName, @MacName, @MacNo, @Status, @FromDate, @ToDate, @MechName, @GrPartNo, @GrPartName, @Remarks, @PdfFile, @PdfFileName, @User, @Time, @DraftStatus)";

                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@LineName", ddlLineName.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@MacName", macName.Trim());
                            cmd.Parameters.AddWithValue("@MacNo", macNo.Trim());
                            cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@FromDate", fromDate);
                            cmd.Parameters.AddWithValue("@ToDate", toDate);
                            cmd.Parameters.AddWithValue("@MechName", txtMechName.Text.Trim());
                            cmd.Parameters.AddWithValue("@GrPartNo", numberList.Trim());
                            cmd.Parameters.AddWithValue("@GrPartName", nameList.Trim());
                            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());

                            if (fuInvoicePDF.HasFile)
                            {
                                cmd.Parameters.AddWithValue("@PdfFile", pdfBytes);
                                cmd.Parameters.AddWithValue("@PdfFileName", fileName);
                            }
                            else
                            {
                                cmd.Parameters.Add("@PdfFile", SqlDbType.VarBinary).Value = DBNull.Value;
                                cmd.Parameters.Add("@PdfFileName", SqlDbType.NVarChar).Value = DBNull.Value;
                            }

                            cmd.Parameters.AddWithValue("@User", lbusername.Text.Trim());
                            cmd.Parameters.AddWithValue("@Time", DateTime.Now);
                            cmd.Parameters.AddWithValue("@DraftStatus", "Draft");

                            con.Open();
                            rowsAffected = cmd.ExecuteNonQuery();
                        }
                    }

                    ClearFields();
                    BindDraftGrid();
                    BindGrid();

                    if (rowsAffected > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Saved Successfully";
                        lbalert.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else if (SaveDraft.Text == "Update")
                {
                    string pdfQuery = "";
                    if (fuInvoicePDF.HasFile)
                    {
                        pdfQuery = ", PDF_FILE = @PdfFile, PDF_FILENAME = @PdfFileName";
                    }

                    string query = $@"UPDATE DAILY_MAINTENANCE_RECORD
                        SET 
                            LINE_NAME = @LineName,
                            MACHINE_NAME = @MacName,
                            MACHINE_NUMBER = @MacNo,
                            STATUS = @Status,
                            FROM_DATE = @FromDate,
                            TO_DATE = @ToDate,
                            MECHANIC_NAME = @MechName,
                            GR_PART_NUMBER = @GrPartNo,
                            GR_PART_NAME = @GrPartName,
                            REMARKS = @Remarks,
                            USER_STAMP = @User,
                            TIME_STAMP = @Time,
                            DRAFT_STATUS = @DraftStatus
                            {pdfQuery}
                        WHERE ID = @ID;";

                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@LineName", ddlLineName.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@MacName", macName.Trim());
                            cmd.Parameters.AddWithValue("@MacNo", macNo.Trim());
                            cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue.Trim());
                            cmd.Parameters.AddWithValue("@FromDate", fromDate);
                            cmd.Parameters.AddWithValue("@ToDate", toDate);
                            cmd.Parameters.AddWithValue("@MechName", txtMechName.Text.Trim());
                            cmd.Parameters.AddWithValue("@GrPartNo", numberList.Trim());
                            cmd.Parameters.AddWithValue("@GrPartName", nameList.Trim());
                            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());

                            if (fuInvoicePDF.HasFile)
                            {
                                cmd.Parameters.AddWithValue("@PdfFile", pdfBytes);
                                cmd.Parameters.AddWithValue("@PdfFileName", fileName);
                            }

                            cmd.Parameters.AddWithValue("@User", lbusername.Text.Trim());
                            cmd.Parameters.AddWithValue("@Time", DateTime.Now);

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

                    ClearFields();
                    BindDraftGrid();
                    BindGrid();

                    SaveDraft.Text = "Save Draft";

                    if (rowsAffected > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Updated Successfully";
                        lbalert.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void ClearFields()
        {
            // Clear TextBoxes
            ddlLineName.SelectedIndex = 0;
            txtFromDate.Text = "";
            txtMechName.Text = "";
            ddlMacName.SelectedIndex = 0;
            txtToDate.Text = "";
            ddlSpareList.ClearSelection();
            ddlStatus.SelectedIndex = 0;
            txtRemarks.Text = "";

            //BindGrid();

            lbalert.Visible = false;
            lbalert.Text = "";

            SaveDraft.Text = "Save Draft";
        }

        private void BindDraftGrid()
        {
            string query = $"SELECT * FROM DAILY_MAINTENANCE_RECORD WHERE USER_STAMP='{lbusername.Text.Trim()}' and DRAFT_STATUS='Draft'";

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
                        }
                        else
                        {
                            DraftGrid.Visible = false;
                            Save.Visible = false;
                        }
                    }
                }
            }
        }

        protected void edit_Draft_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM DAILY_MAINTENANCE_RECORD WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                //string macNameNo = $"{reader["MACHINE_NAME"].ToString().Trim()} | {reader["MACHINE_NUMBER"].ToString().Trim()}";

                ddlLineName.SelectedValue = reader["LINE_NAME"].ToString().Trim();
                DateTime fromDate = Convert.ToDateTime(reader["TO_DATE"]);
                txtFromDate.Text = fromDate.ToString("yyyy-MM-ddTHH:mm");
                txtMechName.Text = reader["MECHANIC_NAME"].ToString().Trim();
                ddlMacName.SelectedValue = $"{reader["MACHINE_NAME"].ToString().Trim()} | {reader["MACHINE_NUMBER"].ToString().Trim()}";
                DateTime toDate = Convert.ToDateTime(reader["TO_DATE"]);
                txtToDate.Text = toDate.ToString("yyyy-MM-ddTHH:mm");
                ddlStatus.SelectedValue = reader["STATUS"].ToString().Trim();
                txtRemarks.Text = reader["REMARKS"].ToString().Trim();

                string savedCodes = reader["GR_PART_NUMBER"].ToString().Trim();
                string[] selectedCodes = savedCodes.Split(',').Select(x => x.Trim()).ToArray();

                // Clear first
                ddlSpareList.ClearSelection();

                // Reselect
                foreach (ListItem item in ddlSpareList.Items)
                {
                    string itemCode = item.Value.Split('|')[0].Trim();

                    if (selectedCodes.Contains(itemCode))
                    {
                        item.Selected = true;
                    }
                }

                hfRecordID.Value = i.ToString().Trim();
                hfDraftStatus.Value = reader["DRAFT_STATUS"].ToString().Trim();
                SaveDraft.Text = "Update";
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
            SqlCommand cmd = new SqlCommand("DELETE FROM DAILY_MAINTENANCE_RECORD WHERE ID = @ID", conStr1);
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
            SqlCommand cmd = new SqlCommand("SELECT * FROM DAILY_MAINTENANCE_RECORD WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                //string macNameNo = $"{reader["MACHINE_NAME"].ToString().Trim()} | {reader["MACHINE_NUMBER"].ToString().Trim()}";

                ddlLineName.SelectedValue = reader["LINE_NAME"].ToString().Trim();
                DateTime fromDate = Convert.ToDateTime(reader["TO_DATE"]);
                txtFromDate.Text = fromDate.ToString("yyyy-MM-ddTHH:mm");
                txtMechName.Text = reader["MECHANIC_NAME"].ToString().Trim();
                ddlMacName.SelectedValue = $"{reader["MACHINE_NAME"].ToString().Trim()} | {reader["MACHINE_NUMBER"].ToString().Trim()}";
                DateTime toDate = Convert.ToDateTime(reader["TO_DATE"]);
                txtToDate.Text = toDate.ToString("yyyy-MM-ddTHH:mm");
                ddlStatus.SelectedValue = reader["STATUS"].ToString().Trim();
                txtRemarks.Text = reader["REMARKS"].ToString().Trim();

                string savedCodes = reader["GR_PART_NUMBER"].ToString().Trim();
                string[] selectedCodes = savedCodes.Split(',').Select(x => x.Trim()).ToArray();

                // Clear first
                ddlSpareList.ClearSelection();

                // Reselect
                foreach (ListItem item in ddlSpareList.Items)
                {
                    string itemCode = item.Value.Split('|')[0].Trim();

                    if (selectedCodes.Contains(itemCode))
                    {
                        item.Selected = true;
                    }
                }

                hfRecordID.Value = i.ToString().Trim();
                hfDraftStatus.Value = reader["DRAFT_STATUS"].ToString().Trim();
                SaveDraft.Text = "Update";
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
            SqlCommand cmd = new SqlCommand("DELETE FROM DAILY_MAINTENANCE_RECORD WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            cmd.ExecuteNonQuery();
            conStr1.Close();
            ClearFields();
            lbalert.Visible = true;
            lbalert.Text = "Deleted successfully!";
            BindDraftGrid();
            BindGrid();
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            int rowsAffected = 0;

            string macID = GenerateMachineId();

            string query = @"UPDATE DAILY_MAINTENANCE_RECORD 
                SET MACHINE_ID = @MacID, DRAFT_STATUS = 'Saved', TIME_STAMP = @Time 
                WHERE USER_STAMP = @User and DRAFT_STATUS = 'Draft'";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MacID", macID.Trim());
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

        public string GenerateMachineId()
        {
            string fy = GetFinancialYear(); // 2627

            int lastNo = GetLastNumber(fy);
            int nextNo = lastNo + 1;

            string formattedNo = nextNo.ToString("D4"); // 0001

            return $"SUFDMR{fy}-{formattedNo}";
        }

        public int GetLastNumber(string fy)
        {
            string query = @"
                SELECT ISNULL(MAX(CAST(RIGHT(MACHINE_ID, 4) AS INT)), 0)
                FROM DAILY_MAINTENANCE_RECORD
                WHERE MACHINE_ID LIKE @Prefix";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Prefix", "SUFDMR" + fy + "-%");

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

        private void BindGrid()
        {
            string query = "SELECT * FROM DAILY_MAINTENANCE_RECORD WHERE DRAFT_STATUS = 'Saved' ORDER BY TIME_STAMP DESC";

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
            GridDetail.Columns[8].Visible = false;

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
            GridDetail.Columns[8].Visible = true;
        }

        public override void VerifyRenderingInServerForm(System.Web.UI.Control control)
        {
            // Required for GridView export
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}