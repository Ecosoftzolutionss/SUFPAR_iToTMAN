using DocumentFormat.OpenXml.Office.Word;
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

namespace IERP.Master
{
    public partial class LINE_MASTER : System.Web.UI.Page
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

            string addPermission = arr[177];
            System.Diagnostics.Debug.WriteLine("arr[37]: " + arr[177]);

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

            string editPermission = privileges[178];
            string deletePermission = privileges[179];

            TableCell actionCell = e.Row.Cells[7];
            var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

            LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Ed");
            LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");

            if (editButton != null) editButton.Visible = editPermission == "3";
            if (deleteButton != null) deleteButton.Visible = deletePermission == "4";
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLineName.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please fill all required fields!";
                return;
            }
            else if (!int.TryParse(txtNoOfMac.Text, out int qty))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please enter a valid number without decimal point!";
                txtNoOfMac.Focus();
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
                string lineID = GenerateLineId();

                string query = @"INSERT INTO LINE_MASTER 
                (LINE_ID, LINE_NAME, NO_OF_MACHINES, SUPERVISOR_NAME, REMARKS, TIME_STAMP, USER_STAMP, STATUS) 
                VALUES (@LineId, @LineName, @NoOfMac, @Supervisor_Name, @Remarks, @Time, @User, @Status)";

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@LineId", lineID.Trim());
                        cmd.Parameters.AddWithValue("@LineName", txtLineName.Text.Trim());
                        cmd.Parameters.AddWithValue("@NoOfMac", txtNoOfMac.Text.Trim());
                        cmd.Parameters.AddWithValue("@Supervisor_Name", txtSupervisor.Text.Trim());
                        cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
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
                    lbalert.Text = "Saved Successfully";
                    lbalert.ForeColor = System.Drawing.Color.Green;
                }
            }
            else if (Save.Text == "Update")
            {
                string query = @"UPDATE LINE_MASTER
                    SET 
                        LINE_NAME = @LineName,
                        NO_OF_MACHINES = @NoOfMac,
                        SUPERVISOR_NAME = @Supervisor_Name,
                        REMARKS = @Remarks,
                        TIME_STAMP = @Time,
                        USER_STAMP = @User,
                        STATUS = @Status
                    WHERE 
                        ID = @ID;";

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@LineName", txtLineName.Text.Trim());
                        cmd.Parameters.AddWithValue("@NoOfMac", txtNoOfMac.Text.Trim());
                        cmd.Parameters.AddWithValue("@Supervisor_Name", txtSupervisor.Text.Trim());
                        cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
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
                    lbalert.Text = "Updated Successfully";
                    lbalert.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

        public string GenerateLineId()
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
                SELECT ISNULL(MAX(CAST(RIGHT(LINE_ID, 4) AS INT)), 0)
                FROM LINE_MASTER
                WHERE LINE_ID LIKE @Prefix";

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

        private void ClearFields()
        {
            // Clear TextBoxes
            txtLineName.Text = "";
            txtNoOfMac.Text = "";
            txtSupervisor.Text = "";
            txtRemarks.Text = "";

            BindGrid();

            lbalert.Visible = false;
            lbalert.Text = "";
        }

        private void BindGrid()
        {
            string query = "SELECT * FROM LINE_MASTER ORDER BY TIME_STAMP DESC";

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

            Response.AddHeader("content-disposition", "attachment;filename=LineDetails.xls");

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            GridDetail.AllowPaging = false;

            // Rebind Grid
            BindGrid();

            // Hide Action column
            GridDetail.Columns[7].Visible = false;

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
            GridDetail.Columns[7].Visible = true;
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for Export to Excel
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM LINE_MASTER WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtLineName.Text = reader["LINE_NAME"].ToString().Trim();
                txtSupervisor.Text = reader["SUPERVISOR_NAME"].ToString().Trim();
                txtNoOfMac.Text = reader["NO_OF_MACHINES"].ToString().Trim();
                txtRemarks.Text = reader["REMARKS"].ToString().Trim();
                hfRecordID.Value = i.ToString().Trim();
                Save.Text = "Update";
            }
            conStr1.Close();

            BindGrid();

            lbalert.Visible = false;
            lbalert.Text = "";
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            conStr1.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM LINE_MASTER WHERE ID = @ID", conStr1);
            cmd.Parameters.AddWithValue("@ID", i);
            cmd.ExecuteNonQuery();
            conStr1.Close();
            ClearFields();
            lbalert.Visible = true;
            lbalert.Text = "Deleted successfully!";
            BindGrid();
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            Save.Text = "Save";
        }
    }
}