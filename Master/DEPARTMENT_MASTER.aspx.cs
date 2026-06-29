using HSMI_E2MS;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class DEPARTMENT_MASTER : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        private string[] privileges;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["username"].ToString();
            //lbldep.Text = Session["department"].ToString();
            //lbldiv.Text = Session["division"].ToString();
            txtdeptname.Focus();
            DetailGrid();
            lbalert.Visible = false;
            txtdeptname.ReadOnly = false;
            //string accessRight = userrights();
            //if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            //{
            //    Save.Visible = false;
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


            string permission = arr[17];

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

                string permission1 = privileges[18]; // Assuming permission is at index 0
                string permission2 = privileges[19]; // Assuming permission is at index 0

                // Access the ACTION column (index 4)
                TableCell actionCell = e.Row.Cells[3];

                // Find all LinkButtons in the cell
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

                // Identify buttons by CommandName
                LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");

                // Set visibility based on permission


                if (deleteButton != null)
                {
                    deleteButton.Visible = permission2 == "4";
                }



                // View button is always visible (adjust if needed)
            }
        }
        protected string userrights()
        {
            con.Open();
            string qry = "SELECT * FROM USER_MASTER WHERE [USER_ID]='" + Session["id"] + "' ";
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

        protected void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtdeptname.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter a valid Department Name!";
                txtdeptname.Text = "";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtdescription.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter the Description!";
                txtdescription.Text = "";
                return;
            }

            if (Save.Text == "Save")
            {
                con.Open();
                string checkQuery = "SELECT COUNT(1) FROM DEPARTMENT_MASTER WHERE DEPT_NAME = @DeptName";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@DeptName", txtdeptname.Text);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Department Name already exists!";
                        con.Close();
                        return;
                    }
                }
                string sqlQuery = "INSERT INTO DEPARTMENT_MASTER (DEPT_NAME, DESCRIPTION, TIME_STAMP, USER_STAMP) " +
                                  "VALUES (@DeptName, @Description, @TimeStamp, @UserStamp)";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                {
                    cmd.Parameters.AddWithValue("@DeptName", txtdeptname.Text.Replace("'", "''").ToUpper());
                    cmd.Parameters.AddWithValue("@Description", txtdescription.Text.Replace("'", "''"));
                    cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                    cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = "Saved successfully!";
                txtdeptname.Text = "";
                txtdescription.Text = "";
                DetailGrid();
            }
        }

        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT [ID], [DEPT_NAME], [DESCRIPTION] FROM [DEPARTMENT_MASTER] ORDER BY ID DESC", con);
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
                // Create a dummy row to keep column structure
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridDetail.DataSource = ds;
                GridDetail.DataBind();

                // Hide the dummy row but keep column structure intact
                GridDetail.Rows[0].Visible = false;
            }

            GridDetail.UseAccessibleHeader = true;
            GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        }


        protected void Clear_Click(object sender, EventArgs e)
        {
            txtdeptname.Text = "";
            txtdescription.Text = "";
            Save.Text = "Save";
            DetailGrid();
        }

        //protected void view_Command(object sender, CommandEventArgs e)
        //{
        //    int i = Convert.ToInt32(e.CommandArgument);
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("SELECT * FROM DEPARTMENT_MASTER WHERE ID = @ID", con);
        //    cmd.Parameters.AddWithValue("@ID", i);
        //    SqlDataReader reader = cmd.ExecuteReader();
        //    if (reader.Read())
        //    {
        //        lbdeptname.Text = reader["DEPT_NAME"].ToString();
        //        lbdescription.Text = reader["DESCRIPTION"].ToString();
        //    }
        //    con.Close();
        //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //    DetailGrid();
        //}

        //protected void edit_Command(object sender, CommandEventArgs e)
        //{
        //    string accessRight = userrights();
        //    if (accessRight == "3" || accessRight == "5" || accessRight == "7" || accessRight == "0")
        //    {
        //        lbalert.Visible = true;
        //        lbalert.Text = "You don't have permission to Edit!";
        //        DetailGrid();
        //        return;
        //    }
        //    int i = Convert.ToInt32(e.CommandArgument);
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("SELECT * FROM DEPARTMENT_MASTER WHERE ID = @ID", con);
        //    cmd.Parameters.AddWithValue("@ID", i);
        //    SqlDataReader reader = cmd.ExecuteReader();
        //    if (reader.Read())
        //    {
        //        txtdeptname.Text = reader["DEPT_NAME"].ToString();
        //        txtdeptname.ReadOnly = true;
        //        txtdescription.Text = reader["DESCRIPTION"].ToString();
        //        hfRecordID.Value = i.ToString();
        //    }
        //    con.Close();
        //    ScriptManager.RegisterStartupScript(this, GetType(), "Pop", "openModal();", true);
        //    Save.Text = "Update";
        //    DetailGrid();
        //}

        protected void delete_Command(object sender, CommandEventArgs e)
        {
                int i = Convert.ToInt32(e.CommandArgument);
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM DEPARTMENT_MASTER WHERE ID = @ID", con);
                cmd.Parameters.AddWithValue("@ID", i);
                cmd.ExecuteNonQuery();
                con.Close();
                lbalert.Visible = true;
                lbalert.Text = "Deleted successfully!";
            txtdeptname.Text = "";
            txtdescription.Text = "";
            DetailGrid();
            }

        }
    }
