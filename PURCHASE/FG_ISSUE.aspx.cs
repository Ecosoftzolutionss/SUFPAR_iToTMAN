using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class FG_ISSUE : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            lbusername.Text = Session["disname"]?.ToString() ?? "";

            if (!IsPostBack)
            {
                btnAdd.Visible = true;
                btnClear.Visible = true;
                btnSave.Visible = false;
                lbalert.Visible = false;
                ddlPartNo.Enabled = false;

                InitializeGridData();
                DetailGrid();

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
            if (arr.Length < 108)
            {
                return;
            }
            string permission = arr[89];
            if (permission == "2")
            {
                btnSave.Visible = false; // Initially hidden, shows when items added
                btnAdd.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
                btnAdd.Visible = false;
            }
        }

        private void DetailGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM FG_ISSUE ORDER BY [ISSUE_NO] DESC", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();
                    GridDetail.Visible = true;
                }
                else
                {
                    GridDetail.Visible = false;
                }

                GridDetail.UseAccessibleHeader = true;
                if (GridDetail.HeaderRow != null)
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        private void InitializeGridData()
        {
            DataTable dt = ViewState["GridData"] as DataTable;

            if (dt == null || !dt.Columns.Contains("INVENTORY_TYPE"))
            {
                dt = CreateDataTable();
                ViewState["GridData"] = dt;
            }

            BindGrid(dt);
        }

        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("INVENTORY_TYPE", typeof(string));  // NEW: FG or RM
            dt.Columns.Add("PART_NO", typeof(string));
            dt.Columns.Add("PART_NAME", typeof(string));
            dt.Columns.Add("QTY", typeof(decimal));
            dt.Columns.Add("ISSUED_QTY", typeof(decimal));
            dt.Columns.Add("REFERENCE_NO", typeof(string));
            dt.Columns.Add("REMARKS", typeof(string));
            return dt;
        }

        private void BindGrid(DataTable dt)
        {
            gvIssue.DataSource = dt;
            gvIssue.DataBind();
            btnSave.Visible = dt.Rows.Count > 0;
        }

        // ✅ NEW METHOD: Handle Inventory Type selection
        protected void ddlInventoryType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string inventoryType = ddlInventoryType.SelectedValue;

            // Clear previous selections
            ddlPartNo.Items.Clear();
            ddlPartNo.Items.Add(new ListItem("Select Part No", "0"));
            txtQty.Text = "0";

            if (inventoryType == "0")
            {
                ddlPartNo.Enabled = false;
            }
            else if (inventoryType == "FG")
            {
                ddlPartNo.Enabled = true;
                LoadFGParts();
            }
            else if (inventoryType == "RM")
            {
                ddlPartNo.Enabled = true;
                LoadRMParts();
            }
        }

        // ✅ NEW METHOD: Load FG Parts from FG_QUALITY_INSPECTION
        private void LoadFGParts()
        {
            try
            {
                string query = @"
                    SELECT DISTINCT PART_ID
                    FROM FG_QUALITY_INSPECTION
                    ORDER BY PART_ID";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlPartNo.DataSource = dt;
                        ddlPartNo.DataTextField = "PART_ID";
                        ddlPartNo.DataValueField = "PART_ID";
                        ddlPartNo.DataBind();
                        ddlPartNo.Items.Insert(0, new ListItem("Select Part No", "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading FG Parts: " + ex.Message);
            }
        }

        // ✅ NEW METHOD: Load RM Parts from QUALITY_TRANSACTION
        private void LoadRMParts()
        {
            try
            {
                string query = @"
            SELECT DISTINCT PART_NO
            FROM QUALITY_TRANSACTION
            WHERE ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0) > 0
            ORDER BY PART_NO";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlPartNo.DataSource = dt;
                        ddlPartNo.DataTextField = "PART_NO";
                        ddlPartNo.DataValueField = "PART_NO";
                        ddlPartNo.DataBind();
                        ddlPartNo.Items.Insert(0, new ListItem("Select Part No", "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading RM Parts: " + ex.Message);
            }
        }
        // ✅ UPDATED: Handle Part Number selection based on type
        protected void ddlPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtQty.Text = "0";

            if (ddlPartNo.SelectedValue == "0")
            {
                return;
            }

            string inventoryType = ddlInventoryType.SelectedValue;
            string partNo = ddlPartNo.SelectedValue;

            if (inventoryType == "FG")
            {
                LoadFGQuantity(partNo);
            }
            else if (inventoryType == "RM")
            {
                LoadRMQuantity(partNo);
            }
        }

        // ✅ NEW METHOD: Load FG Quantity from FG_QUALITY_INSPECTION
        private void LoadFGQuantity(string partId)
        {
            try
            {
                string query = "SELECT ISNULL(SUM(QTY), 0) FROM FG_QUALITY_INSPECTION WHERE PART_ID = @PART_ID";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PART_ID", partId);
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        txtQty.Text = result?.ToString() ?? "0";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading FG Quantity: " + ex.Message);
            }
        }

        // ✅ NEW METHOD: Load RM Quantity from QUALITY_TRANSACTION
        private void LoadRMQuantity(string partNo)
        {
            try
            {
                string query = @"
            SELECT ISNULL(SUM(ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0)), 0)
            FROM QUALITY_TRANSACTION
            WHERE PART_NO = @PART_NO";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        con.Open();

                        object result = cmd.ExecuteScalar();
                        txtQty.Text = result == null ? "0" : Convert.ToDecimal(result).ToString("0.##");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading RM Quantity: " + ex.Message);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (ddlInventoryType.SelectedValue == "0")
                {
                    ShowAlert("❌ Please select Inventory Type (FG or RM).");
                    return;
                }

                if (ddlPartNo.SelectedValue == "0")
                {
                    ShowAlert("❌ Please select a Part No.");
                    return;
                }

                if (!decimal.TryParse(txtIssuedQty.Text, out decimal issuedQty) || issuedQty <= 0)
                {
                    ShowAlert("❌ Please enter a valid Issued Quantity.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReferenceNo.Text))
                {
                    ShowAlert("❌ Please enter a Reference No.");
                    return;
                }

                decimal availableQty = decimal.Parse(txtQty.Text);
                if (issuedQty > availableQty)
                {
                    ShowAlert($"❌ Issued Qty ({issuedQty}) cannot exceed Available Qty ({availableQty}).");
                    return;
                }

                // Check for pending status
                string fgStatus = "";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string qry = "SELECT TOP 1 STATUS FROM FG_ISSUE WHERE STATUS = 'PENDING' ORDER BY TIME_STAMP DESC";
                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        con.Open();
                        fgStatus = cmd.ExecuteScalar()?.ToString();
                    }
                }

                if (fgStatus == "PENDING")
                {
                    ShowAlert("⚠️ Already some parts are Pending. Please complete Scrap Issue first.");
                    return;
                }

                DataTable dt = ViewState["GridData"] as DataTable ?? CreateDataTable();

                // Prevent duplicate part
                foreach (DataRow row in dt.Rows)
                {
                    if (row["PART_NO"].ToString() == ddlPartNo.SelectedValue)
                    {
                        ShowAlert("❌ This Part No is already added.");
                        return;
                    }
                }

                // Get part name
                string partName = GetPartName(ddlPartNo.SelectedValue);

                // Add to DataTable
                DataRow dr = dt.NewRow();
                dr["INVENTORY_TYPE"] = ddlInventoryType.SelectedValue;
                dr["PART_NO"] = ddlPartNo.SelectedValue;
                dr["PART_NAME"] = partName;
                dr["QTY"] = availableQty;
                dr["ISSUED_QTY"] = issuedQty;
                dr["REFERENCE_NO"] = txtReferenceNo.Text.Trim();
                dr["REMARKS"] = txtRemarks.Text.Trim();
                dt.Rows.Add(dr);

                ViewState["GridData"] = dt;
                BindGrid(dt);

                // Clear inputs
                ddlInventoryType.SelectedValue = "0";
                ddlPartNo.Items.Clear();
                ddlPartNo.Items.Add(new ListItem("Select Part No", "0"));
                ddlPartNo.Enabled = false;
                txtQty.Text = txtIssuedQty.Text = txtReferenceNo.Text = txtRemarks.Text = "";
                lbalert.Visible = false;

                ShowAlert("✅ Item added successfully!");
            }
            catch (Exception ex)
            {
                ShowAlert("❌ Error adding item: " + ex.Message);
            }
        }

        // ✅ NEW METHOD: Get Part Name from PART_MASTER
        private string GetPartName(string partNo)
        {
            try
            {
                string query = "SELECT PART_NAME FROM PART_MASTER WHERE PART_NO = @PART_NO";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                        con.Open();
                        return cmd.ExecuteScalar()?.ToString() ?? partNo;
                    }
                }
            }
            catch
            {
                return partNo;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ViewState["GridData"] = CreateDataTable();
            BindGrid(ViewState["GridData"] as DataTable);

            ddlInventoryType.SelectedValue = "0";
            ddlPartNo.Items.Clear();
            ddlPartNo.Items.Add(new ListItem("Select Part No", "0"));
            ddlPartNo.Enabled = false;
            txtQty.Text = txtIssuedQty.Text = txtReferenceNo.Text = txtRemarks.Text = "";
            lbalert.Visible = false;
            btnSave.Visible = false;

            Response.Redirect(Request.Url.AbsolutePath);
        }

        protected void gvIssue_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = ViewState["GridData"] as DataTable;
            if (dt != null)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                ViewState["GridData"] = dt;
                BindGrid(dt);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = ViewState["GridData"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowAlert("❌ No items to save. Please add at least one part.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string issueNo = GenerateIssueNo();

                    foreach (DataRow row in dt.Rows)
                    {
                        string inventoryType = row["INVENTORY_TYPE"].ToString();
                        string partNo = row["PART_NO"].ToString();
                        decimal issuedQty = Convert.ToDecimal(row["ISSUED_QTY"]);
                        string referenceNo = row["REFERENCE_NO"].ToString();
                        string partName = row["PART_NAME"].ToString();
                        string remarks = row["REMARKS"].ToString();

                        // Validate stock before issue
                        decimal currentStock = 0;

                        if (inventoryType == "FG")
                        {
                            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(QTY), 0) FROM FG_QUALITY_INSPECTION WHERE PART_ID = @PART_ID", con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PART_ID", partNo);
                                currentStock = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                        }
                        else if (inventoryType == "RM")
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
    SELECT ISNULL(SUM(ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0)), 0)
    FROM QUALITY_TRANSACTION
    WHERE PART_NO = @PART_NO", con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PART_NO", partNo);
                                currentStock = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                        }

                        if (issuedQty > currentStock)
                        {
                            transaction.Rollback();
                            ShowAlert($"❌ Insufficient stock for {partNo}. Current: {currentStock}, Required: {issuedQty}");
                            return;
                        }

                        // Insert issue record
                        string insertIssue = @"
                            INSERT INTO FG_ISSUE 
                            (ISSUE_NO, FG_PART_NO, PART_NAME, ISSUED_QTY, REFERENCE_NO, REMARKS, STATUS, ISSUE_TYPE, USER_STAMP, TIME_STAMP)
                            VALUES 
                            (@ISSUE_NO, @PART_NO, @PART_NAME, @ISSUED_QTY, @REFERENCE_NO, @REMARKS, 'PENDING', @ISSUE_TYPE, @USER_STAMP, GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(insertIssue, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ISSUE_NO", issueNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@PART_NAME", partName);
                            cmd.Parameters.AddWithValue("@ISSUED_QTY", issuedQty);
                            cmd.Parameters.AddWithValue("@REFERENCE_NO", referenceNo);
                            cmd.Parameters.AddWithValue("@REMARKS", remarks ?? "");
                            cmd.Parameters.AddWithValue("@ISSUE_TYPE", inventoryType); // FG or RM
                            cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    ShowAlert("✅ FG/RM Issue saved successfully! Issue No: " + issueNo);
                    DetailGrid();
                    btnClear_Click(sender, e);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ShowAlert("❌ Save failed: " + ex.Message);
                }
            }
        }

        private string GenerateIssueNo()
        {
            string newIssueNo = "FGI0000000001";
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 ISSUE_NO FROM FG_ISSUE ORDER BY ISSUE_NO DESC", con);
                    object result = cmd.ExecuteScalar();

                    if (result != null && long.TryParse(result.ToString().Substring(3), out long num))
                    {
                        num++;
                        newIssueNo = "FGI" + num.ToString("D10");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error generating Issue No: " + ex.Message);
            }
            return newIssueNo;
        }

        private void ShowAlert(string message)
        {
            lbalert.Visible = true;
            lbalert.Text = message;
        }
    }
}