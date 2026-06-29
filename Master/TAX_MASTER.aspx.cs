using HSMI_E2MS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class TAX_MASTER : System.Web.UI.Page
    {
        private string[] privileges;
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
            hsncode.Focus();
            DetailGrid();
            lbalert.Visible = false;
            txttaxtype.ReadOnly = false;
            //string accessRight;
            //accessRight = userrights();
            //if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            //{
            // Save.Visible = false;
            //}
            //else if ((accessRight == null) || (accessRight == ""))
            //{
            //}
            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);
                    SetVisibility(privileges);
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
                accessRight = privilege[4];
            }
            rdr.Close();
            con.Close();
            return accessRight;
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
            string permission = arr[37];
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
                string permission1 = privileges[38]; // Assuming permission is at index 0
                string permission2 = privileges[39]; // Assuming permission is at index 0
                // Access the ACTION column (index 5 now, since HSN_CODE added as column 2)
                TableCell actionCell = e.Row.Cells[6];
                // Find all LinkButtons in the cell
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                // Identify buttons by CommandName
                LinkButton viewButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "view");
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "edit");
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
                if (viewButton != null)
                {
                    viewButton.Visible = true;
                }
            }
        }
        protected void Save_Click(object sender, EventArgs e)
        {
            // Validate TAX_TYPE
            if (string.IsNullOrWhiteSpace(txttaxtype.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter a valid Tax Type!";
                txttaxtype.Text = "";
                return;
            }
            // Validate HSN_CODE
            if (string.IsNullOrWhiteSpace(hsncode.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter a valid HSN Code!";
                hsncode.Text = "";
                return;
            }
            // Validate CGST or IGST
            if (string.IsNullOrWhiteSpace(txtcgst.Text) && string.IsNullOrWhiteSpace(txtigst.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter the CGST or IGST Value";
                txtcgst.Text = "";
                txtigst.Text = "";
                return;
            }
            // Validate SGST and CGST equality
            if (!string.IsNullOrWhiteSpace(txtsgst.Text) && !string.IsNullOrWhiteSpace(txtcgst.Text) && txtsgst.Text != txtcgst.Text)
            {
                lbalert.Visible = true;
                lbalert.Text = "SGST and CGST values must be the same!";
                txtsgst.Text = "0.00";
                txtcgst.Text = "0.00";
                return;
            }
            // Validate that CGST, SGST, and IGST are not all non-zero
            decimal cgst = string.IsNullOrWhiteSpace(txtcgst.Text) ? 0.00m : Convert.ToDecimal(txtcgst.Text);
            decimal sgst = string.IsNullOrWhiteSpace(txtsgst.Text) ? 0.00m : Convert.ToDecimal(txtsgst.Text);
            decimal igst = string.IsNullOrWhiteSpace(txtigst.Text) ? 0.00m : Convert.ToDecimal(txtigst.Text);
            if ((cgst > 0.00m && sgst > 0.00m) && igst > 0.00m)
            {
                lbalert.Visible = true;
                lbalert.Text = "CGST, SGST, and IGST should not all contain values";
                txtigst.Focus();
                return;
            }
            // Database connection (uncomment and configure as needed)
            // SqlConnection con = new SqlConnection("Data Source=EZDESK-SANTHANA;Initial Catalog=E2MS;User ID=sa;Password=hns@123;");
            if (Save.Text == "Save")
            {
                con.Open();
                // Check if TAX_TYPE already exists (now considering HSN_CODE uniqueness if needed, but keeping original logic)
                //string checkQuery = "SELECT COUNT(1) FROM TAX_MASTER WHERE TAX_TYPE = @TaxType AND HSN_CODE = @HsnCode";
                //using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                //{
                // checkCmd.Parameters.AddWithValue("@TaxType", txttaxtype.Text);
                // checkCmd.Parameters.AddWithValue("@HsnCode", hsncode.Text);
                // int count = (int)checkCmd.ExecuteScalar();
                // if (count > 0)
                // {
                // lbalert.Visible = true;
                // lbalert.Text = Alerts.SaveExists;
                // con.Close();
                // return;
                // }
                //}
                // Insert new record
                string sqlQuery = "INSERT INTO TAX_MASTER (TAX_TYPE, HSN_CODE, SGST, CGST, IGST, STATUS, USER_STAMP, TIME_STAMP) " +
                                  "VALUES (@TaxType, @HsnCode, @SGST, @CGST, @IGST, 'TRUE', @UserStamp, @TimeStamp)";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                {
                    cmd.Parameters.AddWithValue("@TaxType", txttaxtype.Text.Replace("'", "''").ToUpper());
                    cmd.Parameters.AddWithValue("@HsnCode", hsncode.Text.Replace("'", "''").ToUpper());
                    cmd.Parameters.AddWithValue("@SGST", txtsgst.Text);
                    cmd.Parameters.AddWithValue("@CGST", txtcgst.Text);
                    cmd.Parameters.AddWithValue("@IGST", txtigst.Text);
                    cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());
                    cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = Alerts.Saved;
                ResetForm();
                DetailGrid();
            }
            else if (Save.Text == "Update")
            {
                con.Open();
                // Update existing record
                string sqlQuery = "UPDATE TAX_MASTER SET " +
                                  "TAX_TYPE = @TaxType, " +
                                  "HSN_CODE = @HsnCode, " +
                                  "SGST = @SGST, " +
                                  "CGST = @CGST, " +
                                  "IGST = @IGST, " +
                                  "STATUS = 'TRUE', " +
                                  "USER_STAMP = @UserStamp, " +
                                  "TIME_STAMP = @TimeStamp " +
                                  "WHERE ID = @ID";  // Use ID for update to avoid issues with TAX_TYPE
                using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                {
                    cmd.Parameters.AddWithValue("@ID", hfRecordID.Value);  // Assuming hfRecordID holds the ID during edit
                    cmd.Parameters.AddWithValue("@TaxType", txttaxtype.Text.Replace("'", "''").ToUpper());
                    cmd.Parameters.AddWithValue("@HsnCode", hsncode.Text.Replace("'", "''").ToUpper());
                    cmd.Parameters.AddWithValue("@SGST", txtsgst.Text);
                    cmd.Parameters.AddWithValue("@CGST", txtcgst.Text);
                    cmd.Parameters.AddWithValue("@IGST", txtigst.Text);
                    cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());
                    cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = Alerts.Updated;
                ResetForm();
                DetailGrid();
            }
        }
        private void ResetForm()
        {
            hsncode.Text = "";
            txttaxtype.Text = "";
            txtsgst.Text = "0.00";
            txtcgst.Text = "0.00";
            txtigst.Text = "0.00";
            Save.Text = "Save";
            hfRecordID.Value = "";
            txttaxtype.ReadOnly = false;
        }
        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From TAX_MASTER ORDER BY ID DESC ", con);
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
        protected void Clear_Click(object sender, EventArgs e)
        {
            ResetForm();
            DetailGrid();
        }
        protected void view_Command(object sender, CommandEventArgs e)
        {
            //string accessRight;
            //accessRight = userrights();
            //if (accessRight == "1")
            //{
            // ClientScript.RegisterClientScriptBlock(this.GetType(), "alert",
            // "swal('You dont have permission to edit !', '', 'error')", true);
            //}
            //else
            //{
            int i = Convert.ToInt32(e.CommandArgument);
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from TAX_MASTER where ID= '" + i + "'", con);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                lbhsncode.Text = reader["HSN_CODE"].ToString();
                lbtaxtype.Text = reader["TAX_TYPE"].ToString();
                lbsgst.Text = reader["sgst"].ToString();
                lbcgst.Text = reader["cgst"].ToString();
                lbigst.Text = reader["igst"].ToString();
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
            hfRecordID.Value = i.ToString();  // Store ID for update
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from TAX_MASTER where ID= '" + i + "'", con);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                hsncode.Text = reader["HSN_CODE"].ToString();
                txttaxtype.Text = reader["TAX_TYPE"].ToString();
                txttaxtype.ReadOnly = true;
                hsncode.ReadOnly = true;
                txtsgst.Text = reader["sgst"].ToString();
                txtcgst.Text = reader["cgst"].ToString();
                txtigst.Text = reader["igst"].ToString();
            }
            con.Close();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
            DetailGrid();
            // Change button text to "Update"
            Save.Text = "Update";
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            con.Open();
            SqlCommand cmd = new SqlCommand("delete from TAX_MASTER where ID = '" + i + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
            lbalert.Visible = true;
            lbalert.Text = Alerts.deleted;
            DetailGrid();
        }
    }
}