using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Linq;
using System.Text.RegularExpressions;

namespace IERP
{
    public partial class TRANSPORT_MASTER : System.Web.UI.Page
    {
        private string[] privileges;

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
                Loadtransid();
                BindGrid();

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }

            }
            lbalert.Visible = false;
            Label1.Visible = false;

            //string accessRight;
            //accessRight = userrights();
            //if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            //{
            //    btn_SaveTransport.Visible = false;


            //}
            //else if ((accessRight == null) || (accessRight == ""))
            //{

            //}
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
            if (arr.Length < 108)
            {
                //Response.Write("Invalid privilege array length: " + arr.Length);
                return;
            }


            string permission = arr[29];

            System.Diagnostics.Debug.WriteLine("arr[37]: " + arr[37]);
            if (permission == "2")
            {
                btn_SaveTransport.Visible = true;
                btn_SaveVehicle.Visible = true;

            }
            else
            {
                btn_SaveTransport.Visible = false;
                btn_SaveVehicle.Visible = false;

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

                if (privileges.Length < 108)
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid privilege array length for USER_ID {userId}: {privileges.Length}");
                    return;
                }

                string permission1 = privileges[30]; // Assuming permission is at index 0
                string permission2 = privileges[31]; // Assuming permission is at index 0

                // Access the ACTION column (index 4)
                TableCell actionCell = e.Row.Cells[5];

                // Find all LinkButtons in the cell
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

                // Identify buttons by CommandName
                LinkButton viewButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "view");
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "edit_Command1");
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
                accessRight = privilege[2];
            }
            rdr.Close();
            con.Close();
            return accessRight;
        }
        // Method to bind the GridView
        private void BindGrid()
        {

            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT TRANS_NAME, TRANS_ID, ADDRESS_1 as FullAddress, CONTACT_NO, MODE_OF_TRANSPORT FROM TRANSPORT_MASTER", con);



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
        private void Loadtransid()
        {
            try
            {
                string query = "SELECT TRANS_ID FROM TRANSPORT_MASTER";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        ddltransid.DataSource = rdr;
                        ddltransid.DataTextField = "TRANS_ID";
                        ddltransid.DataValueField = "TRANS_ID";
                        ddltransid.DataBind();
                        rdr.Close();
                    }
                }
                ddltransid.Items.Insert(0, new ListItem("Select ID", ""));
            }
            catch (Exception ex)
            {

            }
        }
        protected void SaveTransport_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Transport Name
                if (string.IsNullOrWhiteSpace(txttransname.Text))
                {
                    Label1.Visible = true;
                    Label1.Text = "Please enter the Transport Name";
                    txttransname.Text = "";
                    txttransname.Focus();
                    BindGrid();
                    return;
                }

                // Validate Transport ID
                if (string.IsNullOrWhiteSpace(txttransid.Text))
                {
                    Label1.Visible = true;
                    Label1.Text = "Please enter the Transport ID";
                    txttransid.Text = "";
                    txttransid.Focus();
                    BindGrid();
                    return;
                }

                // Validate Address
                if (string.IsNullOrWhiteSpace(txtaddress1.Text))
                {
                    Label1.Visible = true;
                    Label1.Text = "Please enter the Address";
                    txtaddress1.Text = "";
                    txtaddress1.Focus();
                    BindGrid();
                    return;
                }

                // Validate Contact Number
                if (string.IsNullOrWhiteSpace(txtcontactno.Text) || txtcontactno.Text.Length != 10 || !txtcontactno.Text.All(char.IsDigit))
                {
                    Label1.Visible = true;
                    Label1.Text = "Please enter a valid Contact No (10 digits required)";
                    txtcontactno.Text = "";
                    txtcontactno.Focus();
                    BindGrid();
                    return;
                }

                // Validate GST Number (15 characters, alphanumeric)
                if (string.IsNullOrWhiteSpace(txtgstno.Text) || txtgstno.Text.Length != 15 || !txtgstno.Text.All(c => char.IsLetterOrDigit(c)))
                {
                    Label1.Visible = true;
                    Label1.Text = "Please enter a valid GST Number (15 characters required)";
                    txtgstno.Text = "";
                    txtgstno.Focus();
                    BindGrid();
                    return;
                }

                if (btn_SaveTransport.Text == "Save")
                {
                    // Prepare SELECT query to check if the data already exists
                    string checkQuery = "SELECT COUNT(*) FROM TRANSPORT_MASTER WHERE TRANS_ID = @TRANSID OR TRANS_NAME = @TRANSNAME OR GST_NO = @GSTNO";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                    // Add parameters for the select query
                    checkCmd.Parameters.AddWithValue("@TRANSNAME", txttransname.Text.ToString().Trim().ToUpper());
                    checkCmd.Parameters.AddWithValue("@TRANSID", txttransid.Text.Trim().ToUpper());
                    checkCmd.Parameters.AddWithValue("@GSTNO", txtgstno.Text.Trim().ToUpper());

                    con.Open();

                    // Execute the SELECT query and get the result
                    int recordCount = (int)checkCmd.ExecuteScalar();
                    if (recordCount > 0)
                    {
                        Label1.Visible = true;
                        Label1.Text = "Data already exists";
                        txttransname.Text = "";
                        txttransid.Text = "";
                        txtaddress1.Text = "";
                        txtcontactno.Text = "";
                        txtgstno.Text = "";
                        txttransname.Focus();
                    }
                    else
                    {
                        string userStamp = Session["disname"].ToString();
                        DateTime timeStamp = DateTime.Now;

                        // Insert query with GST_NO
                        string query = "INSERT INTO TRANSPORT_MASTER (TRANS_NAME, TRANS_ID, ADDRESS_1, CONTACT_NO, GST_NO, USER_STAMP, TIME_STAMP) " +
                                      "VALUES (@TRANSNAME, @TRANSID, @ADDRESS1, @CONTACTNO, @GSTNO, @USER_STAMP, @TIME_STAMP)";
                        SqlCommand cmd = new SqlCommand(query, con);

                        // Add parameters for the insert query
                        cmd.Parameters.AddWithValue("@TRANSNAME", txttransname.Text.ToString().Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@TRANSID", txttransid.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@ADDRESS1", txtaddress1.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@CONTACTNO", txtcontactno.Text.Trim());
                        cmd.Parameters.AddWithValue("@GSTNO", txtgstno.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@USER_STAMP", userStamp);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", timeStamp);

                        cmd.ExecuteNonQuery();

                        Label1.Visible = true;
                        Label1.Text = "Data Save Successfully";
                        txttransname.Text = "";
                        txttransid.Text = "";
                        txtaddress1.Text = "";
                        txtcontactno.Text = "";
                        txtgstno.Text = "";
                        txttransname.Focus();
                        Loadtransid();
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "An error occurred while saving data: " + ex.Message;
                lbalert.CssClass = "blinking-text";
            }
            BindGrid();
        }

        protected void SaveVehicle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddltransid.Text))
                {
                    lbalert.Visible = true;

                    lbalert.Text = "Please select the Transport ID";
                    ddltransid.Text = "";
                    ddltransid.Focus();
                    BindGrid();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtvehicleno.Text))

                    {
                        lbalert.Visible = true;

                    lbalert.Text = "Please enter the Vehicle No";

                    txtvehicleno.Text = "";
                    txtvehicleno.Focus();
                    BindGrid();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtdrivername.Text))
                {lbalert.Visible = true;
                    lbalert.Text = "Please enter the Driver Name";

                    txtdrivername.Text = "";
                    txtdrivername.Focus();
                    BindGrid();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtdriverno.Text) || txtdriverno.Text.Length != 10 || !txtdriverno.Text.All(char.IsDigit))

                {

                        lbalert.Visible = true;
                    lbalert.Text = "Please enter a valid Contact No (10 digits required)";



                    txtdriverno.Text = "";
                        txtdriverno.Focus();
                        BindGrid();
                    return;
                }

                if (btn_SaveVehicle.Text == "Save")
                {
                    // Prepare SELECT query to check if the data already exists
                    string checkQuery = "SELECT COUNT(*) FROM VEHICLE_MASTER WHERE TRANS_ID = @TRANS_ID AND VEHICLE_NO = @VEHICLE_NO";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                    // Add parameters for the select query
                    checkCmd.Parameters.AddWithValue("@TRANS_ID", ddltransid.Text.Trim().ToUpper());
                    checkCmd.Parameters.AddWithValue("@VEHICLE_NO", txtvehicleno.Text.Trim().ToUpper());

                    con.Open();

                    // Execute the SELECT query and get the result
                    int recordCount = (int)checkCmd.ExecuteScalar();

                    if (recordCount > 0)
                    {lbalert.Visible = true;
                        lbalert.Text = "Vehicle with the same Transport ID and Vehicle Number already exists";
                        ddltransid.Text = "";
                        txtvehicleno.Text = "";
                        txtdrivername.Text = "";
                        txtdriverno.Text = "";
                       
                        ddltransid.Focus();
                    }
                    else
                    {
                        string userStamp = Session["disname"].ToString();
                        DateTime timeStamp = DateTime.Now;
                        // If no record exists, proceed with the INSERT query
                        string query = "INSERT INTO VEHICLE_MASTER (TRANS_ID, VEHICLE_NO, DRIVER_NAME, DRIVER_NO, USER_STAMP, TIME_STAMP) " +
                                       "VALUES (@TRANS_ID, @VEHICLE_NO, @DRIVER_NAME, @DRIVER_NO, @USER_STAMP, @TIME_STAMP)";


                        SqlCommand cmd = new SqlCommand(query, con);

                        // Add parameters for the insert query
                        cmd.Parameters.AddWithValue("@TRANS_ID", ddltransid.Text.Trim());
                        cmd.Parameters.AddWithValue("@VEHICLE_NO", txtvehicleno.Text.Trim());
                        cmd.Parameters.AddWithValue("@DRIVER_NAME", txtdrivername.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@DRIVER_NO", txtdriverno.Text.Trim());
                        cmd.Parameters.AddWithValue("@USER_STAMP", userStamp);
                        cmd.Parameters.AddWithValue("@TIME_STAMP", timeStamp);

                        cmd.ExecuteNonQuery();

                        // Show success message after successful insertion
                        lbalert.Visible = true;

                        ddltransid.Text = "";
                        txtvehicleno.Text = "";
                        txtdrivername.Text = "";
                        txtdriverno.Text = "";
                        ddltransid.Focus();
                        lbalert.Text = "Data Saved Successfully";
                    }

                    con.Close();
                }

            }
            catch (Exception ex)
            {
                // Handle any exceptions here (e.g., log the error)
                lbalert.Visible = true;

                lbalert.Text = "An error occurred while saving data.";
                lbalert.CssClass = "blinking-text";  // Optional: Add blinking effect for error
            }
            BindGrid();
            //DetailGrid();  // Refresh the grid
            //Response.Redirect("TRANSPORT_MASTER.aspx");  // Redirect to the page
        }


        private void DetailGrid()
        {
            try
            {
                GridDetail.DataSource = null;

                con.Open();
                SqlDataReader rdr = null;
                string qry = "SELECT TRANS_NAME,TRANS_ID ,ADDRESS_1,ADDRESS_2,ADDRESS_3,ADDRESS_4,CONTACT_NO ,MODE_OF_TRANSPORT FROM TRANSPORT_MASTER order by TIME_STAMP desc ";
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
            BindGrid();
        }
      
        protected void Update_Click(object sender, EventArgs e)
        {
            try
            {
                // Capture the data from the modal form
                string transportName = transportname.Text.Trim().ToUpper();
                string transId = transid.Text.Trim();  // This is usually read-only, but it's needed for the update
                string address1 = e_address1.Text.Trim().ToUpper();
                //string address2 = e_address2.Text.Trim().ToUpper();
                //string address3 = e_address3.Text.Trim().ToUpper();
                //string address4 = e_address4.Text.Trim().ToUpper();
                string contactNo = contactno.Text.Trim();
                string gstNo = gstno1.Text.Trim();
                //string modeOfTransport = modeoftransport.Text.Trim();

                // Validation (you can add additional checks here)
                if (string.IsNullOrEmpty(transportName) || string.IsNullOrEmpty(contactNo))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please fill in all required fields.');", true);
                    return;
                }

                // SQL query to update the transport information in the database
                string updateQuery = @"UPDATE TRANSPORT_MASTER 
                               SET 
                                   TRANS_NAME = @TransportName, 
                                   ADDRESS_1 = @Address1,
                                   CONTACT_NO = @ContactNo,
                                    GST_NO = @GST_NO
                               WHERE TRANS_ID = @TransId";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@TransportName", transportName);
                    cmd.Parameters.AddWithValue("@Address1", address1);
                    //cmd.Parameters.AddWithValue("@Address2", address2);
                    //cmd.Parameters.AddWithValue("@Address3", address3);
                    //cmd.Parameters.AddWithValue("@Address4", address4);
                    cmd.Parameters.AddWithValue("@ContactNo", contactNo);
                    cmd.Parameters.AddWithValue("@GST_NO", gstNo);
                    //cmd.Parameters.AddWithValue("@ModeOfTransport", modeOfTransport);
                    cmd.Parameters.AddWithValue("@TransId", transId);  // The ID to update the record

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // Inform the user that the record has been updated
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "alert('Record Updated Successfully!');", true);

                        // Optionally, close the modal
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseModal", "$('#myModal').modal('hide');", true);

                        // Refresh or update the GridView (if needed)
                        BindGrid_edit(transId); // Rebind the grid to reflect changes
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "alert('Failed to Update. Please try again.');", true);
                        BindGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
                BindGrid();
            }
            BindGrid();
        }


        protected void edit_Command1(object sender, CommandEventArgs e)
        {
            try
            {
                
                    string Id = e.CommandArgument.ToString();

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "SELECT * FROM TRANSPORT_MASTER WHERE TRANS_ID = @TRANSID";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@TRANSID", Id);

                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.Read())
                        {
                            // Binding values to the modal fields
                            transportname.Text = rdr["TRANS_NAME"].ToString().Trim();
                            transid.Text = rdr["TRANS_ID"].ToString().Trim();
                            e_address1.Text = rdr["ADDRESS_1"].ToString().Trim();
                            contactno.Text = rdr["CONTACT_NO"].ToString().Trim();

                        gstno1.Text = rdr["GST_NO"].ToString().Trim();
                        // Open modal
                        BindGrid_edit(Id);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
                            BindGrid();
                        }
                        rdr.Close();
                    }
                
                
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            }
            BindGrid();
        }
        private void BindGrid_edit(string TRANS_ID)
        {
            string gridQuery = @"
        SELECT 
            tm.TRANS_NAME,
            tm.TRANS_ID,
            tm.ADDRESS_1,
            tm.ADDRESS_2,
            tm.ADDRESS_3,
            tm.ADDRESS_4,
            tm.CONTACT_NO,
            tm.MODE_OF_TRANSPORT,
            vm.VEHICLE_NO,
            vm.DRIVER_NAME,
            vm.DRIVER_NO,
            vm.USER_STAMP,
            vm.TIME_STAMP
        FROM 
            TRANSPORT_MASTER tm
        JOIN 
            VEHICLE_MASTER vm
        ON tm.TRANS_ID = vm.TRANS_ID
        WHERE
            tm.TRANS_ID = @TRANSID;";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(gridQuery, con))
                {
                    cmd.Parameters.AddWithValue("@TRANSID", TRANS_ID);
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind the DataTable to the GridView
                    GridView2.DataSource = dt;
                    GridView2.DataBind();
                    GridView3.DataSource = dt;
                    GridView3.DataBind();
                }

            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
        }
        protected void GridDetail_RowEditing(object sender, GridViewEditEventArgs e)
        {
            // Set the GridView to edit mode
            GridView3.EditIndex = e.NewEditIndex;
            BindGrid_edit(transid.Text);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
            BindGrid();

        }

        protected void GridDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int rowIndex = e.RowIndex;

            // Access the TRANS_ID from DataKeys to identify the record.
            string transId = GridView2.DataKeys[rowIndex].Value.ToString();

            // Get the original values from GridView2 (hidden fields)
            string originalVehicleNo = ((HiddenField)GridView2.Rows[rowIndex].FindControl("hfVehicleNo")).Value;
            string originalDriverName = ((HiddenField)GridView2.Rows[rowIndex].FindControl("hfDriverName")).Value;
            string originalDriverNo = ((HiddenField)GridView2.Rows[rowIndex].FindControl("hfDriverNo")).Value;

            // Get the updated values from GridView3 (visible textboxes)
            TextBox txtVehicleNo = (TextBox)GridView3.Rows[rowIndex].FindControl("txtVehicleNoEdit");
            TextBox txtDriverName = (TextBox)GridView3.Rows[rowIndex].FindControl("txtDriverNameEdit");
            TextBox txtDriverNo = (TextBox)GridView3.Rows[rowIndex].FindControl("txtDriverNoEdit");

            string updatedVehicleNo = txtVehicleNo.Text;
            string updatedDriverName = txtDriverName.Text;
            string updatedDriverNo = txtDriverNo.Text;

            // Update the database with the new values
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Delete the old record
                string deleteQuery = @"
        DELETE FROM VEHICLE_MASTER 
        WHERE TRANS_ID = @TransId AND VEHICLE_NO = @VehicleNo AND DRIVER_NAME = @DriverName AND DRIVER_NO = @DriverNo";

                SqlCommand cmdDelete = new SqlCommand(deleteQuery, con);
                cmdDelete.Parameters.AddWithValue("@TransId", transId);
                cmdDelete.Parameters.AddWithValue("@VehicleNo", originalVehicleNo);
                cmdDelete.Parameters.AddWithValue("@DriverName", originalDriverName);
                cmdDelete.Parameters.AddWithValue("@DriverNo", originalDriverNo);
                cmdDelete.ExecuteNonQuery();

                // Insert the updated record
                string insertQuery = @"
        INSERT INTO VEHICLE_MASTER (TRANS_ID, VEHICLE_NO, DRIVER_NAME, DRIVER_NO) 
        VALUES (@TransId, @VehicleNo, @DriverName, @DriverNo)";

                SqlCommand cmdInsert = new SqlCommand(insertQuery, con);
                cmdInsert.Parameters.AddWithValue("@TransId", transId);
                cmdInsert.Parameters.AddWithValue("@VehicleNo", updatedVehicleNo);
                cmdInsert.Parameters.AddWithValue("@DriverName", updatedDriverName);
                cmdInsert.Parameters.AddWithValue("@DriverNo", updatedDriverNo);
                cmdInsert.ExecuteNonQuery();
            }

            // After updating, rebind the data to reflect changes
            BindGrid_edit(transId);

            // Cancel the edit mode
            GridView3.EditIndex = -1;
            GridView3.DataBind();
            BindGrid();
        }






        protected void GridDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Get the index of the row being deleted
            int rowIndex = e.RowIndex;

            // Access the TRANS_ID from the DataKeys collection
            string transId = GridView2.DataKeys[rowIndex].Value.ToString();

            // Optionally, if you also need Vehicle No, Driver Name, or Driver No, access them via DataKeys or Eval.
            // For example, you can add columns like VehicleNo and DriverName in the DataKeyNames or use Eval if needed.
            string vehicleNo = (string)GridView3.DataKeys[rowIndex].Values["VEHICLE_NO"];
            string driverName = (string)GridView3.DataKeys[rowIndex].Values["DRIVER_NAME"];
            string driverNo = (string)GridView3.DataKeys[rowIndex].Values["DRIVER_NO"];

            // Proceed with deletion if values are found
            if (!string.IsNullOrEmpty(transId) && !string.IsNullOrEmpty(vehicleNo) && !string.IsNullOrEmpty(driverName) && !string.IsNullOrEmpty(driverNo))
            {
                // Perform the deletion
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string deleteQuery = @"
                DELETE FROM VEHICLE_MASTER 
                WHERE TRANS_ID = @TransId AND VEHICLE_NO = @VehicleNo AND DRIVER_NAME = @DriverName AND DRIVER_NO = @DriverNo";

                    SqlCommand cmdDelete = new SqlCommand(deleteQuery, con);
                    cmdDelete.Parameters.AddWithValue("@TransId", transId);
                    cmdDelete.Parameters.AddWithValue("@VehicleNo", vehicleNo);
                    cmdDelete.Parameters.AddWithValue("@DriverName", driverName);
                    cmdDelete.Parameters.AddWithValue("@DriverNo", driverNo);

                    // Execute the delete query
                    cmdDelete.ExecuteNonQuery();
                }

                // Rebind the grid after deletion to reflect changes
                BindGrid(); // Make sure this method is properly implemented to rebind the data

            }
            else
            {
                // Handle error if required data is not found or is invalid
                Console.WriteLine("Error: Missing necessary data for deletion.");
            }
            BindGrid();
        }





        // This event is triggered when the Cancel button is clicked
        protected void GridDetail_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            // Exit the edit mode without making changes
            GridView2.EditIndex = -1;
            BindGrid_edit(transid.Text); // Rebind the grid to show original data
        }




        protected void delete_Command1(object sender, CommandEventArgs e)
        {
            
                string id = Convert.ToString(e.CommandArgument);
                try
                {
                    string del_qry = "Delete from TRANSPORT_MASTER WHERE TRANS_ID ='" + id.ToString().Trim() + "'";
                    SqlCommand cmd = new SqlCommand(del_qry, con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    BindGrid();
                }
                catch (Exception ex)
                {
                }
            }
            
        
       
        protected void btn_clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("TRANSPORT_MASTER.aspx");
        }

        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                string TRANS_ID = e.CommandArgument.ToString();


                string query = @" SELECT TRANS_NAME, TRANS_ID,ADDRESS_1,ADDRESS_2,ADDRESS_3,ADDRESS_4,CONTACT_NO,MODE_OF_TRANSPORT,GST_NO FROM TRANSPORT_MASTER where  TRANS_ID = @TRANSID;";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Add parameter for TRANS_ID
                        cmd.Parameters.AddWithValue("@TRANSID", TRANS_ID);

                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            ddl_transportName.Text = reader["TRANS_NAME"].ToString().Trim();
                            ddl_transportid.Text = reader["TRANS_ID"].ToString().Trim();
                            ddl_address1.Text = reader["ADDRESS_1"].ToString().Trim();
                            //ddl_address2.Text = reader["ADDRESS_2"].ToString().Trim();
                            //ddl_address3.Text = reader["ADDRESS_3"].ToString().Trim();
                            //ddl_address4.Text = reader["ADDRESS_4"].ToString().Trim();
                            ddl_contactno.Text = reader["CONTACT_NO"].ToString().Trim();
                            ddl_gstno.Text = reader["GST_NO"].ToString().Trim();
                            //txtvehicleno.Text = reader["TNGST_NO"].ToString().Trim();
                            //txtdrivername.Text = reader["TIN_NO"].ToString().Trim();
                            //txtdriverno.Text = reader["FAX_1"].ToString().Trim();
                            //txtaddress3.Text = reader["ADDRESS_3"].ToString().Trim();
                            //txtcontactno.Text = reader["CONTACT_NO"].ToString().Trim();
                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
                        }

                        reader.Close();
                    }
                }
                BindGrid(TRANS_ID);
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                BindGrid();
            }
        }
        private void BindGrid(string TRANS_ID)
        {
            string gridQuery = @"
        SELECT 
            tm.TRANS_NAME,
            tm.TRANS_ID,
            tm.ADDRESS_1,
            tm.ADDRESS_2,
            tm.ADDRESS_3,
            tm.ADDRESS_4,
            tm.CONTACT_NO,
            tm.MODE_OF_TRANSPORT,
            vm.VEHICLE_NO,
            vm.DRIVER_NAME,
            vm.DRIVER_NO,
            vm.USER_STAMP,
            vm.TIME_STAMP
        FROM 
            TRANSPORT_MASTER tm
        JOIN 
            VEHICLE_MASTER vm
        ON tm.TRANS_ID = vm.TRANS_ID
        WHERE
            tm.TRANS_ID = @TRANSID;";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(gridQuery, con))
                {
                    cmd.Parameters.AddWithValue("@TRANSID", TRANS_ID);
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind the DataTable to the GridView
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }
    }
}
