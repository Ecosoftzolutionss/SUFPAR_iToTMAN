using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class EmailMaster : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lbusername.Text = Session["Username"]?.ToString() ?? "User"; // Set username from session
                BindGrid();
            }
        }

        //private void BindGrid()
        //{
        //    string query = "SELECT ID, FROM_EMAIL, TO_EMAIL, HOST, PORT FROM EMAIL_MASTER";
        //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //    {
        //        using (SqlDataAdapter sda = new SqlDataAdapter(query, con))
        //        {
        //            DataTable dt = new DataTable();
        //            sda.Fill(dt);
        //            GridDetail.DataSource = dt;
        //            GridDetail.DataBind();
        //        }
        //    }
        //}
        private void BindGrid()
        {
            con.Open();
            string query = "SELECT ID, FROM_EMAIL, TO_EMAIL, HOST, PORT FROM EMAIL_MASTER";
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

        protected void Save_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) // Check client-side validation
            {
                lbalert.Text = "Please correct the errors in the form!";
                lbalert.Visible = true;
                return;
            }

            // Check for duplicate FROM_EMAIL only for new records
            if (hfRecordID.Value == "")
            {
                string checkQuery = "SELECT COUNT(*) FROM EMAIL_MASTER WHERE FROM_EMAIL = @FromEmail";
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(checkQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@FromEmail", txtFromEmail.Text.Trim());
                        con.Open();
                        int count = (int)cmd.ExecuteScalar();
                        con.Close();
                        if (count > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "This email is already registered!";
                            BindGrid();
                            return;
                        }
                    }
                }
            }

            // Get the current user for USERSTAMP
            string userStamp = Session["Username"]?.ToString() ?? lbusername.Text ?? "Unknown";

            // Insert or Update the record
            string query = hfRecordID.Value == ""
                ? "INSERT INTO EMAIL_MASTER (FROM_EMAIL, PASSWORD, TO_EMAIL, HOST, PORT, CREATED_DATE, USERSTAMP) " +
                  "VALUES (@FromEmail, @Password, @ToEmail, @Host, @Port, GETDATE(), @UserStamp)"
                : "UPDATE EMAIL_MASTER SET FROM_EMAIL = @FromEmail, PASSWORD = @Password, TO_EMAIL = @ToEmail, " +
                  "HOST = @Host, PORT = @Port, UPDATED_DATE = GETDATE(), USERSTAMP = @UserStamp WHERE ID = @ID";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FromEmail", txtFromEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim()); // Consider encryption
                    cmd.Parameters.AddWithValue("@ToEmail", txtToEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Host", txtHost.Text.Trim());
                    cmd.Parameters.AddWithValue("@Port", Convert.ToInt32(txtPort.Text.Trim()));
                    cmd.Parameters.AddWithValue("@UserStamp", userStamp);
                    if (hfRecordID.Value != "") cmd.Parameters.AddWithValue("@ID", hfRecordID.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            lbalert.Text = hfRecordID.Value == "" ? "Email record saved successfully!" : "Email record updated successfully!";
            lbalert.Visible = true;
            ClearFields();
            BindGrid();
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtFromEmail.Text = "";
            txtPassword.Text = "";
            txtToEmail.Text = "";
            txtHost.Text = "";
            txtPort.Text = "";
            hfRecordID.Value = "";
            lbalert.Text = "";
            lbalert.Visible = false;
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            string id = e.CommandArgument.ToString();
            string query = "SELECT FROM_EMAIL, PASSWORD, TO_EMAIL, HOST, PORT FROM EMAIL_MASTER WHERE ID = @ID";
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtFromEmail.Text = dr["FROM_EMAIL"].ToString();
                        txtPassword.Text = dr["PASSWORD"].ToString(); // Handle decryption if needed
                        txtToEmail.Text = dr["TO_EMAIL"].ToString();
                        txtHost.Text = dr["HOST"].ToString();
                        txtPort.Text = dr["PORT"].ToString();
                        hfRecordID.Value = id;
                    }
                    con.Close();
                }
            }
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            string id = e.CommandArgument.ToString();
            string query = "DELETE FROM EMAIL_MASTER WHERE ID = @ID";
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            lbalert.Text = "Email record deleted successfully!";
            lbalert.Visible = true;
            ClearFields();
            BindGrid();
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Optional: Add custom row styling or logic here
        }
    }
}