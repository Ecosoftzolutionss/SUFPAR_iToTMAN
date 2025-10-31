using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace IERP
{
    public partial class TROLLEY_MASTER : System.Web.UI.Page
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
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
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
        // Method to bind the GridView
        private void BindGrid()
        {
            string query = "SELECT ID, TROLLEY_ID, TROLLEY_NAME, TROLLEY_WEIGHT FROM TROLLEY_MASTER";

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
            decimal trolleyWeight;
            if (!decimal.TryParse(txttrolleyweight.Text, out trolleyWeight))
            {
                lbalert.Visible = false;
                lbalert.Text = "Invalid weight. Please enter a valid decimal value.";
                lbalert.CssClass = "blinking-text";
                return;  // Exit the function if the weight is invalid
            }

            try
            {
                if (btn_Save.Text == "Save")
                {
                    string queryCheck = "SELECT COUNT(*) FROM TROLLEY_MASTER WHERE TROLLEY_ID = @TrolleyID AND TROLLEY_NAME = @TrolleyName";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, con);

                    // Add parameters for the check query
                    cmdCheck.Parameters.AddWithValue("@TrolleyID", txttrolleyid.Text.Trim());
                    cmdCheck.Parameters.AddWithValue("@TrolleyName", txttrolleyname.Text.Trim().ToUpper());

                    con.Open();

                    // Check if the TROLLEY_ID and TROLLEY_NAME combination already exists
                    int count = (int)cmdCheck.ExecuteScalar();
                    con.Close(); // Close connection after checking

                    if (count > 0)
                    {
                        txttrolleyid.Text = string.Empty;
                        txttrolleyname.Text = string.Empty;
                        txttrolleyweight.Text = string.Empty;
                        lbalert.Visible = true;
                        lbalert.Text = "Trolley with this ID and Name already exists.";
                    }
                    else
                    {
                        string query = @"INSERT INTO TROLLEY_MASTER 
                        (TROLLEY_ID, TROLLEY_NAME, TROLLEY_WEIGHT, USERSTAMP, TIMESTAMP) 
                        VALUES (@TrolleyID, @TrolleyName, @TrolleyWeight, @UserStamp, @TimeStamp)";

                        SqlCommand cmd = new SqlCommand(query, con);

                        // Add parameters for the insert query
                        cmd.Parameters.AddWithValue("@TrolleyID", txttrolleyid.Text.Trim());
                        cmd.Parameters.AddWithValue("@TrolleyName", txttrolleyname.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@TrolleyWeight", txttrolleyweight.Text.Trim());
                        cmd.Parameters.AddWithValue("@UserStamp", Environment.UserName); // Get Windows username
                        cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now); // Store current timestamp

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        txttrolleyid.Text = string.Empty;
                        txttrolleyname.Text = string.Empty;
                        txttrolleyweight.Text = string.Empty;
                        lbalert.Visible = true;
                        lbalert.Text = "Data Saved Successfully!";
                    }
                }
                else
                {
                    string Id = Session["SelectedId"]?.ToString();

                    string upd_qry = "UPDATE TROLLEY_MASTER SET TROLLEY_ID = @TrolleyID, TROLLEY_NAME = @TrolleyName, TROLLEY_WEIGHT = @TrolleyWeight WHERE [ID] = @Id";
                    SqlCommand cmd = new SqlCommand(upd_qry, con);

                    // Add parameters for the update query
                    cmd.Parameters.AddWithValue("@TrolleyID", txttrolleyid.Text.Trim());
                    cmd.Parameters.AddWithValue("@TrolleyName", txttrolleyname.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@TrolleyWeight", trolleyWeight);
                    cmd.Parameters.AddWithValue("@Id", Id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    btn_Save.Text = "Save";
                    txttrolleyid.Text = string.Empty;
                    txttrolleyname.Text = string.Empty;
                    txttrolleyweight.Text = string.Empty;
                    lbalert.Visible = true;
                    lbalert.Text = "Data Updated Successfully!";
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
            txttrolleyid.Text = string.Empty;
            txttrolleyname.Text = string.Empty;
            txttrolleyweight.Text = string.Empty;
        }
        private void DetailGrid()
        {
            try
            {
                GridDetail.DataSource = null;

                con.Open();
                SqlDataReader rdr = null;
                string qry = "SELECT ID,TROLLEY_ID, TROLLEY_NAME,TROLLEY_WEIGHT FROM TROLLEY_MASTER /*order by TIME_STAMP desc*/ ";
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
                        string query = "SELECT * FROM TROLLEY_MASTER WHERE ID = @ID";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@ID", Id);
                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.Read())
                        {
                            txttrolleyid.Text = rdr["TROLLEY_ID"].ToString().Trim();
                            txttrolleyname.Text = rdr["TROLLEY_NAME"].ToString().Trim();
                            txttrolleyweight.Text = rdr["TROLLEY_WEIGHT"].ToString().Trim();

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
            if (lbldep.Text == "SYSTEM" && lbusername.Text == "ADMINISTRATOR")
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
                        string del_qry = "Delete from TROLLEY_MASTER WHERE ID ='" + id.ToString().Trim() + "'";
                        SqlCommand cmd = new SqlCommand(del_qry, con);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                        txttrolleyid.Text = string.Empty;
                        txttrolleyname.Text = string.Empty;
                        txttrolleyweight.Text = string.Empty;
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
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Delete!";
                DetailGrid();
                return;
            }

        }


        protected void btn_clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("TROLLEY_MASTER.aspx");
        }

        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                string Id = e.CommandArgument.ToString();


                string query = "SELECT TROLLEY_ID, TROLLEY_NAME,TROLLEY_WEIGHT FROM TROLLEY_MASTER WHERE ID = @ID";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", Id);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            txttrolleyid.Text = reader["TROLLEY_ID"].ToString().Trim();
                            txttrolleyname.Text = reader["TROLLEY_NAME"].ToString().Trim();
                            txttrolleyweight.Text = reader["TROLLEY_WEIGHT"].ToString().Trim();
                           
                            
                        }

                        reader.Close();
                    }
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
        }

       
    }
}
