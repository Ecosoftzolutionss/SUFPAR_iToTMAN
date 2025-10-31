using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.Master
{
    public partial class SPEC_MASTER : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            if (!IsPostBack)
            {
                // Bind data on initial load
            }
            BindGrid();
            lbalert.Visible = false;
            string accessRight;
            accessRight = userrights();
            if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            {
                btn_Save.Visible = false;


            }
            else if ((accessRight == null) || (accessRight == ""))
            {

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
                accessRight = privilege[8];
            }
            rdr.Close();
            con.Close();
            return accessRight;
        }
        //Method to bind the GridView
        private void BindGrid()
        {
            string query = "SELECT Id, Spec_name, Spec_code, USERSTAMP FROM RM_SPEC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Data exists, bind to GridView
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();
                    }
                    else
                    {
                        // No records found, display message in GridView
                        dt.Rows.Add(dt.NewRow());  // Add an empty row
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();

                        int columncount = GridDetail.Rows[0].Cells.Count;
                        GridDetail.Rows[0].Cells.Clear();
                        GridDetail.Rows[0].Cells.Add(new TableCell());
                        GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                        GridDetail.Rows[0].Cells[0].Text = "No Records Found";  // Set the message text
                    }
                }

                // Make sure the GridView has accessible headers
                GridDetail.UseAccessibleHeader = true;
                if (GridDetail.HeaderRow != null)
                {
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }

        }
        // Save button click handler
        protected void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtspecname.Text.ToString().Trim()))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter the Spec Name!";
                    txtspecname.Text = "";
                    return;
                }
                else if (string.IsNullOrWhiteSpace(txtspeccode.Text.ToString().Trim()))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter the Spec Code!";
                    txtspeccode.Text = "";
                    return;
                }
                if (btn_Save.Text == "Save")
                {
                    string queryCheck = "SELECT COUNT(*) FROM RM_SPEC WHERE Spec_name = @SpecName";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, con);

                    // Add parameter for the check query
                    cmdCheck.Parameters.AddWithValue("@SpecName", txtspecname.Text.Trim());

                    con.Open();

                    // Check if the Spec_name already exists
                    int count = (int)cmdCheck.ExecuteScalar();
                    con.Close(); // Close the connection after checking

                    if (count > 0)
                    {
                        txtspecname.Text = string.Empty;
                        txtspeccode.Text = string.Empty;
                        lbalert.Visible = true;
                        lbalert.Text = "Spec Name already exists!";
                    }
                    else
                    {
                        // Define the insert query with additional columns
                        string query = @"INSERT INTO RM_SPEC 
                        (Spec_name, Spec_code, USERSTAMP, TIMESTAMP, CREATEDBY) 
                        VALUES (@SpecName, @SpecCode, @UserStamp, @TimeStamp, @CreatedBy)";

                        SqlCommand cmd = new SqlCommand(query, con);

                        // Add parameters for the insert query
                        cmd.Parameters.AddWithValue("@SpecName", txtspecname.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@SpecCode", txtspeccode.Text.Trim());
                        cmd.Parameters.AddWithValue("@UserStamp", Environment.UserName); // Example: Get Windows username
                        cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now); // Store current timestamp
                        cmd.Parameters.AddWithValue("@CreatedBy", Session["Username"]?.ToString()); // Example: Get username from session

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        txtspecname.Text = string.Empty;
                        txtspeccode.Text = string.Empty;
                        lbalert.Visible = true;
                        lbalert.Text = "Data Saved Successfully!";
                    }
                }
                else
                {
                    string Id = Session["SelectedId"]?.ToString();

                    string upd_qry = "UPDATE RM_SPEC SET  Spec_code = @SpecCode WHERE Spec_name = @SpecName";
                    SqlCommand cmd = new SqlCommand(upd_qry, con);

                    // Add parameters for the update query
                    cmd.Parameters.AddWithValue("@SpecName", txtspecname.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@SpecCode", txtspeccode.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    btn_Save.Text = "Save";
                    txtspecname.Text = string.Empty;
                    txtspeccode.Text = string.Empty;
                    lbalert.Visible = true;
                    lbalert.Text = "Data Updated Successfully!";
                    txtspecname.Enabled = true;
                    // Reset the button text after update
                    // Reset the button text after update
                }
            }
            catch (Exception ex)
            {
                // Handle any exceptions here (e.g., log the error)
                lbalert.Text = "An error occurred while saving data.";
                lbalert.CssClass = "blinking-text";  // Optional: Add blinking effect for error
            }

            BindGrid(); // Refresh the grid
            //Response.Redirect("TROLLEY_MASTER.aspx");  // Redirect to the page
        }
        private void ClearInputs()
        {
            txtspecname.Text = string.Empty;
            txtspeccode.Text = string.Empty;
        }
        private void DetailGrid()
        {
            try
            {
                GridDetail.DataSource = null;

                con.Open();
                SqlDataReader rdr = null;
                string qry = "SELECT Id, Spec_name,Spec_code FROM RM_SPEC /*order by TIMESTAMP desc*/ ";
                using (SqlDataAdapter sda = new SqlDataAdapter(qry, con))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();
                }
                con.Close();
            }
            catch (Exception ex)
            {

            }
        }

        protected void edit_Command1(object sender, CommandEventArgs e)
        {
            txtspecname.Enabled = false;
            string accessRight;
            accessRight = userrights();
            if (accessRight == "3" || accessRight == "5" || accessRight == "7" || accessRight == "0")
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Edit!";
                return;
            }
            else
            {
                #region Query Process
                try
                {
                    string Id = e.CommandArgument.ToString();

                    Session["SelectedId"] = Id;

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "SELECT * FROM RM_SPEC WHERE Id = @ID";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@ID", Id);
                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.Read())
                        {
                            txtspecname.Text = rdr["Spec_name"].ToString().Trim();
                            txtspeccode.Text = rdr["Spec_code"].ToString().Trim();

                        }
                        rdr.Close();
                        btn_Save.Text = "Update";

                    }
                }
                catch (Exception ex)
                {

                }
                BindGrid();
                #endregion
            }


        }
        protected void delete_Command1(object sender, CommandEventArgs e)
        {
            string accessRight;
            accessRight = userrights();
            if (accessRight == "2" || accessRight == "5" || accessRight == "6" || accessRight == "0")
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Delete!";
                DetailGrid();
                return;
            }
            else
            {
                string id = Convert.ToString(e.CommandArgument);
                try
                {
                    string del_qry = "Delete from RM_SPEC WHERE ID ='" + id.ToString().Trim() + "'";
                    SqlCommand cmd = new SqlCommand(del_qry, con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    txtspecname.Text = string.Empty;
                    txtspeccode.Text = string.Empty;
                    lbalert.Visible = true;
                    lbalert.Text = "Data Deleted Successfully!";
                    DetailGrid();
                }
                catch (Exception ex)
                {

                }
                BindGrid();
            }

        }


        protected void btn_clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("SPEC_MASTER.aspx");
        }

        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                string Id = e.CommandArgument.ToString();


                string query = "SELECT Id, Spec_name,Spec_code FROM RM_SPEC WHERE Id = @ID";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", Id);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            txtspecname.Text = reader["Spec_name"].ToString().Trim();
                            txtspeccode.Text = reader["Spec_code"].ToString().Trim();


                        }

                        reader.Close();
                    }
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
        }

    }
}