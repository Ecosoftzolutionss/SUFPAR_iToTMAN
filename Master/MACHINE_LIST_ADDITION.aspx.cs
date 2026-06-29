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

namespace IERP.Master
{
    public partial class MACHINE_LIST_ADDITION : System.Web.UI.Page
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

                BindDepartments();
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

            string addPermission = arr[21];
            System.Diagnostics.Debug.WriteLine("arr[37]: " + arr[37]);

            Save.Visible = addPermission == "2";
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

            string editPermission = privileges[22];
            string deletePermission = privileges[23];

            TableCell actionCell = e.Row.Cells[10];
            var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

            LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Ed");
            LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");

            if (editButton != null) editButton.Visible = editPermission == "3";
            if (deleteButton != null) deleteButton.Visible = deletePermission == "4";
        }

        private void BindDepartments()
        {
            string query = "SELECT DEPT_NAME FROM DEPARTMENT_MASTER";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    dllDepartment.DataSource = dr;
                    dllDepartment.DataTextField = "DEPT_NAME";   // what user sees
                    dllDepartment.DataValueField = "DEPT_NAME";  // value (same here)

                    dllDepartment.DataBind();
                }
            }

            // Add default item at top
            dllDepartment.Items.Insert(0, new ListItem("Select", ""));
        }

        private void BindGrid()
        {
            string query = "SELECT * FROM MACHINE_MASTER ORDER BY TIME_STAMP DESC";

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

                        //GridDetail.DataSource = dt;
                        //GridDetail.DataBind();
                    }
                }
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMachineName.Text) || string.IsNullOrWhiteSpace(txtMachineNo.Text) || string.IsNullOrWhiteSpace(dllDepartment.SelectedValue) || string.IsNullOrWhiteSpace(ddlMachineType.SelectedValue) || string.IsNullOrWhiteSpace(txtPurDate.Text) || string.IsNullOrWhiteSpace(txtPurRate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please fill all required fields!";
                return;
            }
            else
            {
                lbalert.Visible = false;
                lbalert.Text = "";
            }

            int rowsAffected = 0;

            if (Save.Text == "Save")
            {
                string macID = GenerateMachineId();

                string query = @"INSERT INTO MACHINE_MASTER 
                (MACHINE_NO, MACHINE_NAME, MACHINE_TYPE, MACHINE_MODEL, DESCRIPTION, MACHINE_MANUFACTURER, ATTRIBUTE1, ATTRIBUTE2, MACHINE_MFG_DATE, ATTRIBUTE3, MACHINE_ID, USER_STAMP, TIME_STAMP, STATUS) 
                VALUES (@MacNo, @MacName, @MacType, @MacModel, @Desc, @MacMfr, @Attr1, @Attr2, @MacMfgDate, @Attr3, @MacID, @User, @Time, @Status)";

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@MacNo", txtMachineNo.Text.Trim());
                        cmd.Parameters.AddWithValue("@MacName", txtMachineName.Text.Trim());
                        cmd.Parameters.AddWithValue("@MacType", ddlMachineType.SelectedValue.Trim());
                        cmd.Parameters.AddWithValue("@MacModel", txtModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@Desc", dllDepartment.SelectedValue.Trim());
                        cmd.Parameters.AddWithValue("@MacMfr", txtSupplierName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Attr1", txtPurDate.Text.Trim());
                        cmd.Parameters.AddWithValue("@Attr2", txtPurRate.Text.Trim());
                        cmd.Parameters.AddWithValue("@MacMfgDate", txtMfgYear.Text.Trim());
                        cmd.Parameters.AddWithValue("@Attr3", txtRemarks.Text.Trim());
                        cmd.Parameters.AddWithValue("@MacID", macID.Trim());
                        cmd.Parameters.AddWithValue("@User", lbusername.Text.Trim());
                        cmd.Parameters.AddWithValue("@Time", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Status", "Active");

                        con.Open();
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }

                ClearFields();
                BindGrid();

                if (rowsAffected > 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Saved Succefully";
                    lbalert.ForeColor = System.Drawing.Color.Green;
                }
            }
            else if (Save.Text == "Update")
            {
                string query = @"UPDATE MACHINE_MASTER
                    SET 
                        MACHINE_NO = @MacNo,
                        MACHINE_NAME = @MacName,
                        MACHINE_TYPE = @MacType,
                        MACHINE_MODEL = @MacModel,
                        DESCRIPTION = @Desc,
                        MACHINE_MANUFACTURER = @MacMfr,
                        ATTRIBUTE1 = @Attr1,
                        ATTRIBUTE2 = @Attr2,
                        MACHINE_MFG_DATE = @MacMfgDate,
                        ATTRIBUTE3 = @Attr3,
                        USER_STAMP = @User,
                        TIME_STAMP = @Time,
                        STATUS = @Status
                    WHERE ID = @ID;";

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@MacNo", txtMachineNo.Text.Trim());
                        cmd.Parameters.AddWithValue("@MacName", txtMachineName.Text.Trim());
                        cmd.Parameters.AddWithValue("@MacType", ddlMachineType.SelectedValue.Trim());
                        cmd.Parameters.AddWithValue("@MacModel", txtModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@Desc", dllDepartment.SelectedValue.Trim());
                        cmd.Parameters.AddWithValue("@MacMfr", txtSupplierName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Attr1", txtPurDate.Text.Trim());
                        cmd.Parameters.AddWithValue("@Attr2", txtPurRate.Text.Trim());
                        cmd.Parameters.AddWithValue("@MacMfgDate", txtMfgYear.Text.Trim());
                        cmd.Parameters.AddWithValue("@Attr3", txtRemarks.Text.Trim());
                        cmd.Parameters.AddWithValue("@User", lbusername.Text.Trim());
                        cmd.Parameters.AddWithValue("@Time", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Status", "Active");
                        cmd.Parameters.AddWithValue("@ID", hfRecordID.Value);

                        con.Open();
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }

                ClearFields();
                BindGrid();

                Save.Text = "Save";

                if (rowsAffected > 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Updated Succefully";
                    lbalert.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

        public string GenerateMachineId()
        {
            string fy = GetFinancialYear(); // 2627

            int lastNo = GetLastNumber(fy);
            int nextNo = lastNo + 1;

            string formattedNo = nextNo.ToString("D4"); // 0001

            return $"SUFMAC{fy}-{formattedNo}";
        }

        public int GetLastNumber(string fy)
        {
            string query = @"
                SELECT ISNULL(MAX(CAST(RIGHT(MACHINE_ID, 4) AS INT)), 0)
                FROM MACHINE_MASTER
                WHERE MACHINE_ID LIKE @Prefix";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Prefix", "SUFMAC" + fy + "-%");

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

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            Save.Text = "Save";
        }

        private void ClearFields()
        {
            // Clear TextBoxes
            txtMachineNo.Text = "";
            txtMachineName.Text = "";
            txtModel.Text = "";
            txtSupplierName.Text = "";
            txtPurDate.Text = "";
            txtPurRate.Text = "";
            txtMfgYear.Text = "";
            txtRemarks.Text = "";

            // Reset DropDownLists
            ddlMachineType.SelectedIndex = 0;
            dllDepartment.SelectedIndex = 0;

            BindGrid();

            lbalert.Visible = false;
            lbalert.Text = "";
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;

            Response.AddHeader("content-disposition", "attachment;filename=MachineDetails.xls");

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

        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for Export to Excel
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM MACHINE_MASTER WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtMachineNo.Text = reader["MACHINE_NO"].ToString().Trim();
                txtMachineName.Text = reader["MACHINE_NAME"].ToString().Trim();
                ddlMachineType.SelectedValue = reader["MACHINE_TYPE"].ToString().Trim();
                txtModel.Text = reader["MACHINE_MODEL"].ToString().Trim();
                dllDepartment.SelectedValue = reader["DESCRIPTION"].ToString().Trim();
                txtSupplierName.Text = reader["MACHINE_MANUFACTURER"].ToString().Trim();  //!= DBNull.Value ? ((DateTime)reader["MACHINE_MFG_DATE"]).ToString("yyyy-MM-dd") : "";
                txtPurDate.Text = reader["ATTRIBUTE1"] != DBNull.Value ? ((DateTime)reader["ATTRIBUTE1"]).ToString("yyyy-MM-dd") : "";
                txtPurRate.Text = reader["ATTRIBUTE2"].ToString().Trim();
                txtMfgYear.Text = reader["MACHINE_MFG_DATE"] != DBNull.Value ? ((DateTime)reader["MACHINE_MFG_DATE"]).ToString("yyyy-MM-dd") : "";
                txtRemarks.Text = reader["ATTRIBUTE3"].ToString().Trim();
                hfRecordID.Value = i.ToString().Trim();
                Save.Text = "Update";
            }
            conStr1.Close();

            BindGrid();
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM MACHINE_MASTER WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            cmd.ExecuteNonQuery();
            conStr1.Close();
            ClearFields();
            lbalert.Visible = true;
            lbalert.Text = "Deleted successfully!";
            BindGrid();
        }
    }
}