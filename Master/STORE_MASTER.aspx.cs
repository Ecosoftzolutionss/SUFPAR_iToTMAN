using Microsoft.Reporting.Map.WebForms.BingMaps;
using Microsoft.Reporting.WebForms;
using OnBarcode.Barcode;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows;

namespace IERP
{
    public partial class STORE_MASTER : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        public object MessageBoxButtons { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                lbusername.Text = Session["disname"].ToString();
                BindGrid(); // Load grid data on initial page load
                UpdateFieldVisibility();



                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
            lbalert.Visible = false;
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
            string permission = arr[25];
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
                string permission1 = privileges[26]; // Assuming permission is at index 0
                string permission2 = privileges[27];
                TableCell actionCell = e.Row.Cells[6];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "CustomEdit");
                if (deleteButton != null)
                {
                    deleteButton.Visible = permission2 == "4";
                }
                if (editButton != null && editButton.Text != "0")
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }
        protected void Save_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtStoreName.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter a valid Store Name!";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRackNo.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter a valid Rack No!";
                return;
            }
            if (string.IsNullOrWhiteSpace(ddlRackType.SelectedValue))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select a Rack Type!";
                return;
            }
            if (ddlRackType.SelectedValue == "STATIC")
            {
                if (string.IsNullOrWhiteSpace(txtRows.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter valid Rows!";
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtPartitions.Text))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter valid Partitions!";
                    return;
                }
            }

            try
            {
                con.Open();
                if (Save.Text == "Save")
                {
                    // Check for duplicate store name
                    string checkQuery = "SELECT COUNT(1) FROM STORE_MASTER WHERE STORE_NAME = @StoreName and RACK_NO = @RackNo";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@StoreName", txtStoreName.Text);
                        checkCmd.Parameters.AddWithValue("@RackNo", txtRackNo.Text);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Store Name already exists!";
                            con.Close();
                            return;
                        }
                    }

                    // Insert new record
                    string insertQuery = @"INSERT INTO STORE_MASTER (STORE_NAME, RACK_NO, RACK_TYPE, ROWS, PARTITIONS, TIMESTAMP, USERSTAMP) 
                                        VALUES (@StoreName, @RackNo, @RackType, @Rows, @Partitions, @Timestamp, @UserStamp)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@StoreName", txtStoreName.Text.Replace("'", "''").ToUpper());
                        cmd.Parameters.AddWithValue("@RackNo", txtRackNo.Text.Replace("'", "''"));
                        cmd.Parameters.AddWithValue("@RackType", ddlRackType.SelectedValue);
                        cmd.Parameters.AddWithValue("@Rows", string.IsNullOrWhiteSpace(txtRows.Text) ? 0 : Convert.ToInt32(txtRows.Text));
                        cmd.Parameters.AddWithValue("@Partitions", string.IsNullOrWhiteSpace(txtPartitions.Text) ? 0 : Convert.ToInt32(txtPartitions.Text));
                        cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                        cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                    lbalert.Visible = true;
                    lbalert.Text = "Saved successfully!";
                }
                else // Update existing record
                {
                    string updateQuery = @"UPDATE STORE_MASTER SET 
                                        STORE_NAME = @StoreName, 
                                        RACK_NO = @RackNo, 
                                        RACK_TYPE = @RackType, 
                                        ROWS = @Rows, 
                                        PARTITIONS = @Partitions, 
                                        TIMESTAMP = @Timestamp, 
                                        USERSTAMP = @UserStamp 
                                        WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@StoreName", txtStoreName.Text.Replace("'", "''").ToUpper());
                        cmd.Parameters.AddWithValue("@RackNo", txtRackNo.Text.Replace("'", "''"));
                        cmd.Parameters.AddWithValue("@RackType", ddlRackType.SelectedValue);
                        cmd.Parameters.AddWithValue("@Rows", string.IsNullOrWhiteSpace(txtRows.Text) ? 0 : Convert.ToInt32(txtRows.Text));
                        cmd.Parameters.AddWithValue("@Partitions", string.IsNullOrWhiteSpace(txtPartitions.Text) ? 0 : Convert.ToInt32(txtPartitions.Text));

                        cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                        cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(hfRecordID.Value));
                        cmd.ExecuteNonQuery();
                    }
                    lbalert.Visible = true;
                    lbalert.Text = "Updated successfully!";
                    Save.Text = "Save"; // Reset button text
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
            }
            finally
            {
                con.Close();
                ClearFields();
                BindGrid();
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lbalert.Visible = true;
            lbalert.Text = "Fields cleared successfully!";
            Save.Text = "Save"; // Reset button text
        }
        //protected void Print_Command(object sender, CommandEventArgs e)
        //{
        //    try
        //    {
        //        if (e.CommandName == "Print")
        //        {
        //            string recordId = e.CommandArgument.ToString();
        //            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        //            string storeName = "";
        //            string rackNo = "";

        //            // 1️⃣ Fetch STORE_NAME and RACK_NO from DB
        //            using (SqlConnection con = new SqlConnection(connectionString))
        //            {
        //                string query = @"
        //            SELECT STORE_NAME, RACK_NO
        //            FROM STORE_MASTER
        //            WHERE ID = @ID";
        //                using (SqlCommand cmd = new SqlCommand(query, con))
        //                {
        //                    cmd.Parameters.AddWithValue("@ID", recordId);
        //                    con.Open();
        //                    SqlDataReader reader = cmd.ExecuteReader();
        //                    if (reader.Read())
        //                    {
        //                        storeName = reader["STORE_NAME"].ToString();
        //                        rackNo = reader["RACK_NO"].ToString();
        //                    }
        //                    reader.Close();
        //                }
        //            }

        //            // 2️⃣ Prepare DataTable for RDLC
        //            DataTable dt = new DataTable();
        //            dt.Columns.Add("Part_No");
        //            dt.Columns.Add("PART_NAME");
        //            dt.Columns.Add("Qty");
        //            dt.Columns.Add("vendor_code");
        //            dt.Columns.Add("INV_NO_1");
        //            dt.Columns.Add("InvoiceDate");
        //            dt.Columns.Add("COMP_NAME");
        //            dt.Columns.Add("TARIFF_HEAD");
        //            dt.Columns.Add("noc");
        //            dt.Columns.Add("noc1");
        //            dt.Columns.Add("bar_code_image1", typeof(byte[]));

        //            DataRow dr = dt.NewRow();
        //            dr["INV_NO_1"] = storeName;
        //            dr["COMP_NAME"] = rackNo;

        //            // 3️⃣ Generate QR Code
        //            string qrText = $"{storeName}#{rackNo}";
        //            OnBarcode.Barcode.QRCode qrCode = new OnBarcode.Barcode.QRCode();
        //            qrCode.Data = qrText;
        //            qrCode.UOM = UnitOfMeasure.PIXEL;
        //            qrCode.X = 3;
        //            qrCode.ImageFormat = System.Drawing.Imaging.ImageFormat.Bmp;

        //            byte[] qrBytes;
        //            using (MemoryStream ms = new MemoryStream())
        //            {
        //                qrCode.drawBarcode(ms);
        //                qrBytes = ms.ToArray();
        //            }
        //            dr["bar_code_image1"] = qrBytes;

        //            dt.Rows.Add(dr);

        //            // 4️⃣ Load RDLC
        //            LocalReport report = new LocalReport();
        //            string rdlcPath = Server.MapPath("~/Account/NewOut.rdlc"); // ✅ Path inside project
        //            if (!File.Exists(rdlcPath))
        //            {
        //                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('❌ RDLC file not found.');", true);
        //                return;
        //            }

        //            report.ReportPath = rdlcPath;
        //            report.DataSources.Clear();
        //            report.DataSources.Add(new ReportDataSource("MUL_INV_HMI", dt));

        //            // 5️⃣ Render PDF and send to browser
        //            byte[] reportBytes = report.Render("PDF");
        //            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        //            string fileName = $"Outward_{storeName}_{rackNo}_{timestamp}.pdf";

        //            Response.Clear();
        //            Response.ContentType = "application/pdf";
        //            Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
        //            Response.BinaryWrite(reportBytes);
        //            Response.Flush();
        //            HttpContext.Current.ApplicationInstance.CompleteRequest();

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.LogErrors(ex);
        //        ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('❌ Error: {ex.Message}');", true);
        //    }
        //}
        protected void Print_Command(object sender, CommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Print")
                {
                    string recordId = e.CommandArgument.ToString();
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                    string storeName = "";
                    string rackNo = "";

                    // 1️⃣ Fetch STORE_NAME and RACK_NO from DB
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = @"SELECT STORE_NAME, RACK_NO FROM STORE_MASTER WHERE ID = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ID", recordId);
                            con.Open();
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.Read())
                            {
                                storeName = reader["STORE_NAME"].ToString();
                                rackNo = reader["RACK_NO"].ToString();
                            }
                        }
                    }

                    // 2️⃣ Prepare DataTable for RDLC
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Part_No");
                    dt.Columns.Add("PART_NAME");
                    dt.Columns.Add("Qty");
                    dt.Columns.Add("vendor_code");
                    dt.Columns.Add("INV_NO_1");
                    dt.Columns.Add("InvoiceDate");
                    dt.Columns.Add("COMP_NAME");
                    dt.Columns.Add("TARIFF_HEAD");
                    dt.Columns.Add("noc");
                    dt.Columns.Add("noc1");
                    dt.Columns.Add("bar_code_image1", typeof(byte[]));

                    DataRow dr = dt.NewRow();
                    dr["INV_NO_1"] = rackNo;
                    dr["COMP_NAME"] = storeName;

                    // 3️⃣ Generate QR Code
                    string qrText = (storeName + " " + rackNo).Trim();

                    OnBarcode.Barcode.QRCode qrCode = new OnBarcode.Barcode.QRCode();
                    qrCode.Data = qrText;
                    qrCode.UOM = UnitOfMeasure.PIXEL;
                    qrCode.X = 3;
                    qrCode.ImageFormat = System.Drawing.Imaging.ImageFormat.Bmp;

                    byte[] qrBytes;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        qrCode.drawBarcode(ms);
                        qrBytes = ms.ToArray();
                    }
                    dr["bar_code_image1"] = qrBytes;
                    dt.Rows.Add(dr);

                    // 4️⃣ Load RDLC
                    LocalReport report = new LocalReport();
                    string rdlcPath = Server.MapPath("~/Account/NewOut.rdlc");
                    if (!File.Exists(rdlcPath))
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('❌ RDLC file not found.');", true);
                        return;
                    }

                    report.ReportPath = rdlcPath;
                    report.DataSources.Clear();
                    report.DataSources.Add(new ReportDataSource("MUL_INV_HMI", dt));

                    // 5️⃣ Render PDF to temp folder
                    byte[] reportBytes = report.Render("PDF");
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    string fileName = $"Motrex_{storeName}_{rackNo}_{timestamp}.pdf";

                    string tempFolder = Server.MapPath("~/TempDownloads");
                    if (!Directory.Exists(tempFolder)) Directory.CreateDirectory(tempFolder);

                    string filePath = Path.Combine(tempFolder, fileName);
                    File.WriteAllBytes(filePath, reportBytes);

                    // 6️⃣ Show modal preview instead of direct download
                    string fileUrl = ResolveUrl("~/TempDownloads/" + fileName);
                    string script = $@"
                $('#pdfModal iframe').attr('src', '{fileUrl}');
                $('#downloadBtn').attr('href', '{fileUrl}');
                $('#pdfModal').modal('show');
            ";
                    ScriptManager.RegisterStartupScript(this, GetType(), "previewFile", script, true);
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('❌ Error: {ex.Message}');", true);
            }
        }



        private bool PrintPDFSilent(string pdfPath)
        {
            throw new NotImplementedException();
        }

        protected void Edit_Command(object sender, CommandEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(e.CommandArgument);
                con.Open();
                string query = "SELECT * FROM STORE_MASTER WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtStoreName.Text = reader["STORE_NAME"].ToString();
                        txtRackNo.Text = reader["RACK_NO"].ToString();
                        //string rackType = reader["RACK_TYPE"].ToString();
                        //txtRows.Text = reader["ROWS"].ToString();
                        //txtPartitions.Text = reader["PARTITIONS"].ToString();
                        hfRecordID.Value = id.ToString();
                        Save.Text = "Update";

                        // Ensure the dropdown value is set and trigger Select2 change
                        //if (!string.IsNullOrEmpty(rackType))
                        //{
                        //    ddlRackType.SelectedValue = rackType;
                        //    // Register client-side script to update Select2
                        //    string script = $"$('#{ddlRackType.ClientID}').val('{rackType}').trigger('change');";
                        //    ScriptManager.RegisterStartupScript(this, GetType(), "UpdateSelect2", script, true);
                        //}
                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Record not found!";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
            }
            finally
            {
                con.Close();
            }
        }

        protected void Delete_Command(object sender, CommandEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(e.CommandArgument);
                con.Open();
                string query = "DELETE FROM STORE_MASTER WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
                lbalert.Visible = true;
                lbalert.Text = "Deleted successfully!";
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
            }
            finally
            {
                con.Close();
                ClearFields();
                BindGrid();
            }
        }

        private void ClearFields()
        {
            txtStoreName.Text = "";
            txtRackNo.Text = "";
            ddlRackType.SelectedIndex = 0;
            txtRows.Text = "";
            txtPartitions.Text = "";
            hfRecordID.Value = "";
            BindGrid();
        }

        private void BindGrid()
        {
            try
            {
                con.Open();
                string query = "SELECT ID, STORE_NAME, RACK_NO, RACK_TYPE, ROWS, PARTITIONS FROM STORE_MASTER";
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
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
            }
            finally
            {
                con.Close();
            }
        }

        protected void ddlRackType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFieldVisibility();
        }

        private void UpdateFieldVisibility()
        {
            bool isStatic = ddlRackType.SelectedValue == "STATIC";
            rowsContainer.Visible = isStatic;
            partitionsContainer.Visible = isStatic;
            BindGrid();
        }
    }
}