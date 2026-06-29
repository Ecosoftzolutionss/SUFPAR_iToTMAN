using HSMI_E2MS;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class MACHINE_MASTER : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["username"].ToString();
            txtMachineName.Focus();
            DetailGrid();
            lbalert.Visible = false;
            txtMachineName.ReadOnly = false;

            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
        }

        private string[] GetPrivileges(string userId)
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
                return;
            }
            string permission = arr[21];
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
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges(userId);
                if (privileges.Length < 100)
                {
                    return;
                }
                string permission1 = privileges[22]; // Assuming permission is at index 0
                string permission2 = privileges[23];
                TableCell actionCell = e.Row.Cells[8];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Ed");
                if (deleteButton != null)
                {
                    deleteButton.Visible = permission2 == "4";
                }
                if (editButton != null)
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMachineName.Text) || string.IsNullOrWhiteSpace(txtMachineNo.Text) || string.IsNullOrWhiteSpace(txtMachineID.Text) || string.IsNullOrWhiteSpace(ddlMachineType.SelectedValue) || string.IsNullOrWhiteSpace(txtMfgDate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please fill all required fields!";
                return;
            }
            if (Save.Text == "Save")
            {
                con.Open();
                string checkQuery = "SELECT COUNT(1) FROM MACHINE_MASTER WHERE MACHINE_NAME = @MachineName AND MACHINE_NO = @MachineNo";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@MachineName", txtMachineName.Text);
                    checkCmd.Parameters.AddWithValue("@MachineNo", txtMachineNo.Text);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Machine Name and No combination already exists!";
                        con.Close();
                        return;
                    }
                }
                string sqlQuery = "INSERT INTO MACHINE_MASTER (MACHINE_NAME, MACHINE_NO, MACHINE_ID, MACHINE_TYPE, MACHINE_MODEL, MACHINE_MFG_DATE, MACHINE_MANUFACTURER, DESCRIPTION, USER_STAMP, TIME_STAMP, STATUS) " +
                                  "VALUES (@MachineName, @MachineNo, @MachineID, @MachineType, @Model, @MfgDate, @Manufacturer, @Description, @UserStamp, @TimeStamp, @Status)";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                {
                    cmd.Parameters.AddWithValue("@MachineName", txtMachineName.Text.Replace("'", "''").ToUpper());
                    cmd.Parameters.AddWithValue("@MachineNo", txtMachineNo.Text.Replace("'", "''"));
                    cmd.Parameters.AddWithValue("@MachineID", txtMachineID.Text.Replace("'", "''"));
                    cmd.Parameters.AddWithValue("@MachineType", ddlMachineType.SelectedValue);
                    cmd.Parameters.AddWithValue("@Model", string.IsNullOrWhiteSpace(txtModel.Text) ? (object)DBNull.Value : txtModel.Text);
                    cmd.Parameters.AddWithValue("@MfgDate", string.IsNullOrWhiteSpace(txtMfgDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtMfgDate.Text));
                    cmd.Parameters.AddWithValue("@Manufacturer", string.IsNullOrWhiteSpace(txtManufacturer.Text) ? (object)DBNull.Value : txtManufacturer.Text);
                    cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text);
                    cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());
                    cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Status", "Active");
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = "Saved successfully!";
                ClearForm();
                DetailGrid();
            }
            else if (Save.Text == "Update")
            {
                con.Open();
                string updateQuery = "UPDATE MACHINE_MASTER SET MACHINE_NAME = @MachineName, MACHINE_NO = @MachineNo, MACHINE_ID = @MachineID, MACHINE_TYPE = @MachineType, MACHINE_MODEL = @Model, MACHINE_MFG_DATE = @MfgDate, MACHINE_MANUFACTURER = @Manufacturer, DESCRIPTION = @Description, USER_STAMP = @UserStamp, TIME_STAMP = @TimeStamp, STATUS = @Status WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@MachineName", txtMachineName.Text.Replace("'", "''").ToUpper());
                    cmd.Parameters.AddWithValue("@MachineNo", txtMachineNo.Text.Replace("'", "''"));
                    cmd.Parameters.AddWithValue("@MachineID", txtMachineID.Text.Replace("'", "''"));
                    cmd.Parameters.AddWithValue("@MachineType", ddlMachineType.SelectedValue);
                    cmd.Parameters.AddWithValue("@Model", string.IsNullOrWhiteSpace(txtModel.Text) ? (object)DBNull.Value : txtModel.Text);
                    cmd.Parameters.AddWithValue("@MfgDate", string.IsNullOrWhiteSpace(txtMfgDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtMfgDate.Text));
                    cmd.Parameters.AddWithValue("@Manufacturer", string.IsNullOrWhiteSpace(txtManufacturer.Text) ? (object)DBNull.Value : txtManufacturer.Text);
                    cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text);
                    cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());
                    cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Status", "Active");
                    cmd.Parameters.AddWithValue("@ID", hfRecordID.Value);
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = "Updated successfully!";
                ClearForm();
                DetailGrid();
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearForm();
            DetailGrid();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            DetailGrid();
        }

        private void ClearForm()
        {
            txtMachineName.Text = "";
            txtMachineNo.Text = "";
            txtMachineID.Text = "";
            ddlMachineType.SelectedIndex = 0;
            txtModel.Text = "";
            txtMfgDate.Text = "";
            txtManufacturer.Text = "";
            txtDescription.Text = "";
            Save.Text = "Save";
        }

        private void DetailGrid()
        {
            con.Open();
            string query = "SELECT [ID], [MACHINE_NAME], [MACHINE_NO], [MACHINE_ID], [MACHINE_TYPE], [MACHINE_MODEL], [MACHINE_MFG_DATE], [MACHINE_MANUFACTURER] FROM [MACHINE_MASTER] ORDER BY ID DESC";
            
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
                GridDetail.Rows[0].Visible = false;
            }
            GridDetail.UseAccessibleHeader = true;
            GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM MACHINE_MASTER WHERE ID = @ID", con);
            cmd.Parameters.AddWithValue("@ID", i);
            cmd.ExecuteNonQuery();
            con.Close();
            lbalert.Visible = true;
            lbalert.Text = "Deleted successfully!";
            ClearForm();
            DetailGrid();
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM MACHINE_MASTER WHERE ID = @ID", con);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtMachineName.Text = reader["MACHINE_NAME"].ToString();
                txtMachineNo.Text = reader["MACHINE_NO"].ToString();
                txtMachineID.Text = reader["MACHINE_ID"].ToString();
                ddlMachineType.SelectedValue = reader["MACHINE_TYPE"].ToString();
                txtModel.Text = reader["MACHINE_MODEL"].ToString();
                txtMfgDate.Text = reader["MACHINE_MFG_DATE"] != DBNull.Value ? ((DateTime)reader["MACHINE_MFG_DATE"]).ToString("yyyy-MM-dd") : "";
                txtManufacturer.Text = reader["MACHINE_MANUFACTURER"].ToString();
                txtDescription.Text = reader["DESCRIPTION"].ToString();
                hfRecordID.Value = i.ToString();
                Save.Text = "Update";
            }
            con.Close();
        }
    }
}