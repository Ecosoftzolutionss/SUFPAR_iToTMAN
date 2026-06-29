using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Linq;

namespace IERP
{
    public partial class STOREMOVEMENT : System.Web.UI.Page
    {
        private string[] privileges;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                lbusername.Text = Session["disname"]?.ToString() ?? "Unknown";


                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }
            }
            lbalert.Visible = false;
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
            if (arr.Length < 65)
            {
                //Response.Write("Invalid privilege array length: " + arr.Length);
                return;
            }


            string permission = arr[65];


            if (permission == "2")
            {
                btnSave.Visible = true;


            }
            else
            {
                btnSave.Visible = false;

            }



        }




        private DataTable GridData
        {
            get
            {
                if (ViewState["GridData"] == null)
                    ViewState["GridData"] = new DataTable();
                return (DataTable)ViewState["GridData"];
            }
            set
            {
                ViewState["GridData"] = value;
            }
        }

        private string ScannedRackNo
        {
            get { return ViewState["ScannedRackNo"]?.ToString(); }
            set { ViewState["ScannedRackNo"] = value; }
        }

        private string ScannedStoreName
        {
            get { return ViewState["ScannedStoreName"]?.ToString(); }
            set { ViewState["ScannedStoreName"] = value; }
        }

        private DataRow TempRow
        {
            get { return (DataRow)ViewState["TempRow"]; }
            set { ViewState["TempRow"] = value; }
        }

        protected void txtRackSearch_TextChanged(object sender, EventArgs e)
        {
            lbalert.Visible = false;
            string rackInput = txtRackSearch.Text.Trim();
            if (string.IsNullOrEmpty(rackInput))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please scan a valid Rack No.";
                txtRackSearch.Text = string.Empty;
                txtRackSearch.Focus();
                return;
            }

            string[] rackParts = rackInput.Split(' ');
            if (rackParts.Length < 2)
            {
                lbalert.Visible = true;
                lbalert.Text = "Invalid Rack No format. Expected format: StoreName RackNo.";
                txtRackSearch.Text = string.Empty;
                txtRackSearch.Focus();
                return;
            }

            string storeName = rackParts[0].Trim();
            string rackNo = rackParts[1].Trim();

            // Validate Rack No in STORE_MASTER
            string query = "SELECT COUNT(*) FROM STORE_MASTER WHERE RACK_NO = @RACK_NO AND STORE_NAME = @STORE_NAME";
            int storeCount = 0;
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@RACK_NO", rackNo);
                cmd.Parameters.AddWithValue("@STORE_NAME", storeName);
                con.Open();
                storeCount = (int)cmd.ExecuteScalar();
                con.Close();
            }

            if (storeCount == 0)
            {
                lbalert.Visible = true;
                lbalert.Text = $"Store Master not available for Store: {storeName}, Rack: {rackNo}";
                txtRackSearch.Text = string.Empty;
                txtRackSearch.Focus();
                return;
            }

            // Store validated rack details and set txtRackSearch to read-only
            ScannedRackNo = rackNo;
            ScannedStoreName = storeName;
            txtRackSearch.ReadOnly = true;
            lbalert.Visible = true;
            lbalert.Text = "✔ Rack scanned successfully.";
            txtGRSearch.Text = string.Empty;
            txtGRSearch.Focus();
        }

        protected void txtGRSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ScannedRackNo) || string.IsNullOrEmpty(ScannedStoreName))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please scan a valid Rack No first.";
                txtGRSearch.Text = string.Empty;
                txtRackSearch.Text = string.Empty;
                txtRackSearch.ReadOnly = false;
                txtRackSearch.Focus();
                return;
            }
            string scannedValue = txtGRSearch.Text.Trim();
            if (string.IsNullOrEmpty(scannedValue))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please scan a valid GR No and Part No.";
                txtGRSearch.Text = string.Empty;
                txtGRSearch.Focus();
                return;
            }
            int firstSpaceIndex = scannedValue.IndexOf(' ');
            if (firstSpaceIndex < 1)
            {
                lbalert.Visible = true;
                lbalert.Text = "Invalid format. Expected format: GR_NO PART_NO";
                txtGRSearch.Text = string.Empty;
                txtGRSearch.Focus();
                return;
            }

            string grNo = scannedValue.Substring(0, firstSpaceIndex);
            string partNo = scannedValue.Substring(firstSpaceIndex + 1);
            // Validate GR_NO and PART_NO in STORE_TRANSACTION
            string query = @"SELECT TOP 1 ID, STORE_NAME, PART_NO, GR_NO, RACK_NO, QTY
                    FROM STORE_TRANSACTION
                    WHERE GR_NO = @GR_NO AND PART_NO = @PART_NO";
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@GR_NO", grNo);
                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            if (dt.Rows.Count == 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "No record found for this GR No and Part No with available stock.";
                txtGRSearch.Text = string.Empty;
                txtGRSearch.Focus();
                return;
            }
            // Store validated data temporarily
            TempRow = dt.Rows[0];
            // Initialize GridData columns if not already initialized
            if (GridData.Columns.Count == 0) // Check if columns are absent
            {
                GridData.Columns.Add("ID", typeof(int));
                GridData.Columns.Add("GR_NO", typeof(string));
                GridData.Columns.Add("PART_NO", typeof(string));
                GridData.Columns.Add("STORE_NAME", typeof(string));
                GridData.Columns.Add("RACK_NO", typeof(string));
            }
            // Check for duplicate GR_NO and PART_NO
            string grNoFromTemp = TempRow["GR_NO"].ToString();
            string partNoFromTemp = TempRow["PART_NO"].ToString();
            DataRow[] existingRows = GridData.Select($"GR_NO = '{grNoFromTemp}' AND PART_NO = '{partNoFromTemp}'");
            if (existingRows.Length > 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "❌ This GR No and Part No have already been added.";
                txtGRSearch.Text = string.Empty;
                TempRow = null;
                txtGRSearch.Focus();
                return;
            }
            // Add row to GridData
            DataRow newRow = GridData.NewRow();
            newRow["ID"] = TempRow["ID"];
            newRow["GR_NO"] = grNoFromTemp;
            newRow["PART_NO"] = partNoFromTemp;
            newRow["STORE_NAME"] = ScannedStoreName;
            newRow["RACK_NO"] = ScannedRackNo;
            GridData.Rows.Add(newRow);
            // Bind to GridView
            gvGRDetails.DataSource = GridData;
            gvGRDetails.DataBind();
            lbalert.Visible = true;
            lbalert.Text = "✔ Data added to grid.";
            txtGRSearch.Text = string.Empty;
            TempRow = null;
            txtGRSearch.Focus();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that GridData has at least one row
                if (GridData.Rows.Count == 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "No data to save. Please add records to the grid.";
                    return;
                }

                // Validate Session["disname"]
                if (string.IsNullOrEmpty(Session["disname"]?.ToString()))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "User session data missing.";
                    return;
                }

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
                {
                    con.Open();

                    foreach (DataRow row in GridData.Rows)
                    {
                        string grNo = row["GR_NO"].ToString();
                        string partNo = row["PART_NO"].ToString();
                        string storeName = row["STORE_NAME"].ToString();
                        string rackNo = row["RACK_NO"].ToString();
                        string userStamp = Session["disname"].ToString();
                        DateTime timestamp = DateTime.Now;

                        // 1. Check if record exists with same GR_NO + PART_NO
                        string checkQuery = @"SELECT STORE_NAME, RACK_NO 
                                      FROM STORE_TRANSACTION
                                      WHERE GR_NO = @GR_NO AND PART_NO = @PART_NO";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        {
                            checkCmd.Parameters.AddWithValue("@GR_NO", grNo);
                            checkCmd.Parameters.AddWithValue("@PART_NO", partNo);

                            using (SqlDataReader reader = checkCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string existingStore = reader["STORE_NAME"]?.ToString();
                                    string existingRack = reader["RACK_NO"]?.ToString();

                                    // If already stored with same values → skip
                                    if (!string.IsNullOrEmpty(existingStore) &&
                                        !string.IsNullOrEmpty(existingRack) &&
                                        existingStore == storeName &&
                                        existingRack == rackNo)
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text += $"<br/>⚠ GR_NO: {grNo}, PART_NO: {partNo} already stored at {existingStore} - Rack {existingRack}. Skipped.";
                                        reader.Close();
                                        continue; // Skip update
                                    }
                                }
                                reader.Close();
                            }
                        }

                        // 2. Update record if not same as before
                        string updateQuery = @"UPDATE STORE_TRANSACTION 
                                       SET STORE_NAME = @STORE_NAME, 
                                           RACK_NO = @RACK_NO, 
                                           USERSTAMP = @USER_STAMP, 
                                           TIMESTAMP = @TIME_STAMP
                                       WHERE GR_NO = @GR_NO 
                                         AND PART_NO = @PART_NO";

                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                        {
                            updateCmd.Parameters.AddWithValue("@GR_NO", grNo);
                            updateCmd.Parameters.AddWithValue("@PART_NO", partNo);
                            updateCmd.Parameters.AddWithValue("@STORE_NAME", storeName);
                            updateCmd.Parameters.AddWithValue("@RACK_NO", rackNo);
                            updateCmd.Parameters.AddWithValue("@USER_STAMP", userStamp);
                            updateCmd.Parameters.AddWithValue("@TIME_STAMP", timestamp);

                            updateCmd.ExecuteNonQuery();
                        }
                    }

                    con.Close();
                }

                // Clear GridData and GridView
                GridData.Clear();
                gvGRDetails.DataSource = null;
                gvGRDetails.DataBind();
                txtRackSearch.ReadOnly = false;
                txtRackSearch.Text = string.Empty;
                ScannedRackNo = null;
                ScannedStoreName = null;
                TempRow = null;

                lbalert.Visible = true;
                lbalert.Text += "<br/>✔ Data saved successfully!";
                txtRackSearch.Focus();
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
            }
        }



        protected void Delete_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            // Remove the row from GridData DataTable
            DataRow[] rows = GridData.Select($"ID = '{id}'");
            if (rows.Length > 0)
            {
                rows[0].Delete();
                GridData.AcceptChanges();
            }

            gvGRDetails.DataSource = GridData;
            gvGRDetails.DataBind();
            lbalert.Visible = true;
            lbalert.Text = "✔ Record Removed from Grid.";
        }

        protected void btnClearRack_Click(object sender, EventArgs e)
        {
            txtRackSearch.Text = "";
            txtRackSearch.ReadOnly = false;
            lbalert.Visible = true;
            lbalert.Text = "";
            GridData.Clear();
            gvGRDetails.DataSource = null;
            gvGRDetails.DataBind();
        }
    }
}