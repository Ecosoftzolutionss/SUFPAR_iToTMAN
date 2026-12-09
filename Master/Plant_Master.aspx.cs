using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.Master
{
    public partial class Plant_Master : System.Web.UI.Page
    {
        private const int MaxImageBytes = 5 * 1024 * 1024; // 5 MB

        private readonly string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            lbusername.Text = Convert.ToString(Session["username"]);

            // File upload does not work in an async (UpdatePanel) postback,
            // so force a full postback for the Save button.
            ScriptManager sm = ScriptManager.GetCurrent(this);
            if (sm != null)
            {
                sm.RegisterPostBackControl(Save);
            }

            BindGrid();
        }

        // ---------------------------------------------------------------
        // SAVE / UPDATE
        // ---------------------------------------------------------------
        protected void Save_Click(object sender, EventArgs e)
        {
            // 1. Mandatory fields
            if (string.IsNullOrWhiteSpace(txtPlantName.Text) ||
                string.IsNullOrWhiteSpace(txtFlatNo.Text) ||
                string.IsNullOrWhiteSpace(txtStreet.Text) ||
                string.IsNullOrWhiteSpace(txtLandmark.Text) ||
                string.IsNullOrWhiteSpace(txtVillage.Text) ||
                string.IsNullOrWhiteSpace(txtDistrict.Text) ||
                string.IsNullOrWhiteSpace(txtState.Text) ||
                string.IsNullOrWhiteSpace(txtPinCode.Text) ||
                string.IsNullOrWhiteSpace(txtGstNo.Text) ||
                string.IsNullOrWhiteSpace(txtPanNo.Text) ||
                string.IsNullOrWhiteSpace(txtRange.Text) ||
                string.IsNullOrWhiteSpace(txtDivision.Text) ||
                string.IsNullOrWhiteSpace(txtCommissionerate.Text))
            {
                ShowError("All fields are mandatory!");
                return;
            }

            // 2. GST format
            string gstinPattern = @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$";
            if (!Regex.IsMatch(txtGstNo.Text.Trim().ToUpper(), gstinPattern))
            {
                ShowError("GST Number is not in correct format");
                txtGstNo.Focus();
                return;
            }

            // 3. PAN format
            string panNoPattern = @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$";
            if (!Regex.IsMatch(txtPanNo.Text.Trim().ToUpper(), panNoPattern))
            {
                ShowError("PAN Number is not in correct format");
                txtPanNo.Focus();
                return;
            }

            // 4. Image
            bool isInsert = (Save.Text == "Save");
            string imageDataUri = null;

            if (fuImage.HasFile)
            {
                string imgError;
                if (!TryGetImageData(out imageDataUri, out imgError))
                {
                    ShowError(imgError);
                    fuImage.Focus();
                    return;
                }
            }
            else if (isInsert)
            {
                // Image is compulsory for a new record; optional while updating
                ShowError("Please select an image (PNG/JPG, max 5 MB)");
                fuImage.Focus();
                return;
            }

            // 5. Save
            if (isInsert)
            {
                InsertData(imageDataUri);
            }
            else
            {
                UpdateData(imageDataUri);
            }

            BindGrid();
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // ---------------------------------------------------------------
        // IMAGE HELPERS
        // ---------------------------------------------------------------
        // Validates size / type / real file signature and converts to Base64 data URI
        private bool TryGetImageData(out string dataUri, out string error)
        {
            dataUri = null;
            error = null;

            int length = fuImage.PostedFile.ContentLength;

            if (length <= 0)
            {
                error = "Selected image is empty.";
                return false;
            }

            if (length > MaxImageBytes)
            {
                double mb = length / (1024.0 * 1024.0);
                error = "Image size is " + mb.ToString("0.00") + " MB. Maximum allowed size is 5 MB.";
                return false;
            }

            string ext = Path.GetExtension(fuImage.FileName).ToLowerInvariant();
            byte[] bytes = fuImage.FileBytes;

            bool isPng = bytes.Length >= 8 &&
                         bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47;
            bool isJpg = bytes.Length >= 3 &&
                         bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF;

            bool valid = (ext == ".png" && isPng) ||
                         ((ext == ".jpg" || ext == ".jpeg") && isJpg);

            if (!valid)
            {
                error = "Only valid PNG or JPG images are allowed.";
                return false;
            }

            string mime = isPng ? "image/png" : "image/jpeg";
            dataUri = "data:" + mime + ";base64," + Convert.ToBase64String(bytes);
            return true;
        }

        private void ShowImagePreview(string stored)
        {
            if (string.IsNullOrWhiteSpace(stored))
            {
                imgPreview.Src = "";
                imgPreview.Style["display"] = "none";
                return;
            }

            if (!stored.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                stored = "data:image/png;base64," + stored;
            }

            imgPreview.Src = stored;
            imgPreview.Style["display"] = "block";
        }

        // ---------------------------------------------------------------
        // INSERT
        // ---------------------------------------------------------------
        private void InsertData(string imageDataUri)
        {
            string query = @"
                INSERT INTO PLANT_MASTER
                (PLANT_NAME, FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE, PIN_CODE,
                 GST_NO, PAN_NO, [RANGE], DIVISION, COMMISSIONERATE,
                 CREATED_ON, CREATED_BY, ATTR1, ATTR2, ATTR3, IMAGE_BASE64)
                VALUES
                (@PLANT_NAME, @FLAT_NO, @STREET, @LANDMARK, @VILLAGE, @DISTRICT, @STATE, @PIN_CODE,
                 @GST_NO, @PAN_NO, @RANGE, @DIVISION, @COMMISSIONERATE,
                 GETDATE(), @CREATED_BY, @ATTR1, '', '', @IMAGE_BASE64)";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                AddCommonParameters(cmd);
                cmd.Parameters.AddWithValue("@CREATED_BY", Convert.ToString(Session["UserName"]));
                cmd.Parameters.AddWithValue("@ATTR1", "~/UploadedLogos/SUFPAR LOGO.png");
                cmd.Parameters.Add("@IMAGE_BASE64", SqlDbType.NVarChar, -1).Value =
                    (object)imageDataUri ?? DBNull.Value;

                try
                {
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        ClearFields();
                        ShowSuccess("Saved successfully!");
                    }
                    else
                    {
                        ShowError("Insert failed!");
                    }
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        // ---------------------------------------------------------------
        // UPDATE  (image is changed only if a new file was chosen)
        // ---------------------------------------------------------------
        private void UpdateData(string imageDataUri)
        {
            string query = @"
                UPDATE PLANT_MASTER
                SET PLANT_NAME = @PLANT_NAME,
                    FLAT_NO = @FLAT_NO,
                    STREET = @STREET,
                    LANDMARK = @LANDMARK,
                    VILLAGE = @VILLAGE,
                    DISTRICT = @DISTRICT,
                    STATE = @STATE,
                    PIN_CODE = @PIN_CODE,
                    GST_NO = @GST_NO,
                    PAN_NO = @PAN_NO,
                    [RANGE] = @RANGE,
                    DIVISION = @DIVISION,
                    COMMISSIONERATE = @COMMISSIONERATE,
                    UPDATED_ON = GETDATE(),
                    UPDATED_BY = @UPDATED_BY"
                + (imageDataUri != null ? ", IMAGE_BASE64 = @IMAGE_BASE64" : "") + @"
                WHERE ID = @ID";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                AddCommonParameters(cmd);
                cmd.Parameters.AddWithValue("@UPDATED_BY", Convert.ToString(Session["UserName"]));
                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(hfRecordID.Value));

                if (imageDataUri != null)
                {
                    cmd.Parameters.Add("@IMAGE_BASE64", SqlDbType.NVarChar, -1).Value = imageDataUri;
                }

                try
                {
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        ClearFields();
                        ShowSuccess("Updated successfully!");
                    }
                    else
                    {
                        ShowError("Update failed!");
                    }
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void AddCommonParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@PLANT_NAME", txtPlantName.Text.Trim());
            cmd.Parameters.AddWithValue("@FLAT_NO", txtFlatNo.Text.Trim());
            cmd.Parameters.AddWithValue("@STREET", txtStreet.Text.Trim());
            cmd.Parameters.AddWithValue("@LANDMARK", txtLandmark.Text.Trim());
            cmd.Parameters.AddWithValue("@VILLAGE", txtVillage.Text.Trim());
            cmd.Parameters.AddWithValue("@DISTRICT", txtDistrict.Text.Trim());
            cmd.Parameters.AddWithValue("@STATE", txtState.Text.Trim());
            cmd.Parameters.AddWithValue("@PIN_CODE", txtPinCode.Text.Trim());
            cmd.Parameters.AddWithValue("@GST_NO", txtGstNo.Text.Trim().ToUpper());
            cmd.Parameters.AddWithValue("@PAN_NO", txtPanNo.Text.Trim().ToUpper());
            cmd.Parameters.AddWithValue("@RANGE", txtRange.Text.Trim());
            cmd.Parameters.AddWithValue("@DIVISION", txtDivision.Text.Trim());
            cmd.Parameters.AddWithValue("@COMMISSIONERATE", txtCommissionerate.Text.Trim());
        }

        // ---------------------------------------------------------------
        // CLEAR
        // ---------------------------------------------------------------
        public void ClearFields()
        {
            txtPlantName.Text = "";
            txtFlatNo.Text = "";
            txtStreet.Text = "";
            txtLandmark.Text = "";
            txtVillage.Text = "";
            txtDistrict.Text = "";
            txtState.Text = "";
            txtPinCode.Text = "";
            txtGstNo.Text = "";
            txtPanNo.Text = "";
            txtRange.Text = "";
            txtDivision.Text = "";
            txtCommissionerate.Text = "";
            hfRecordID.Value = "";

            ShowImagePreview(null);

            Save.Text = "Save";

            BindGrid();
        }

        // ---------------------------------------------------------------
        // EDIT
        // ---------------------------------------------------------------
        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM PLANT_MASTER WHERE ID = @ID", con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtPlantName.Text = reader["PLANT_NAME"].ToString().Trim();
                        txtVillage.Text = reader["VILLAGE"].ToString().Trim();
                        txtGstNo.Text = reader["GST_NO"].ToString().Trim();
                        txtDivision.Text = reader["DIVISION"].ToString().Trim();
                        txtFlatNo.Text = reader["FLAT_NO"].ToString().Trim();
                        txtDistrict.Text = reader["DISTRICT"].ToString().Trim();
                        txtPanNo.Text = reader["PAN_NO"].ToString().Trim();
                        txtCommissionerate.Text = reader["COMMISSIONERATE"].ToString().Trim();
                        txtStreet.Text = reader["STREET"].ToString().Trim();
                        txtState.Text = reader["STATE"].ToString().Trim();
                        txtLandmark.Text = reader["LANDMARK"].ToString().Trim();
                        txtPinCode.Text = reader["PIN_CODE"].ToString().Trim();
                        txtRange.Text = reader["RANGE"].ToString().Trim();

                        hfRecordID.Value = reader["ID"].ToString().Trim();

                        ShowImagePreview(reader["IMAGE_BASE64"].ToString());
                    }
                }
            }

            inputfields.Visible = true;
            Save.Text = "Update";
            lbalert.Text = "";

            BindGrid();
        }

        // ---------------------------------------------------------------
        // DELETE
        // ---------------------------------------------------------------
        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM PLANT_MASTER WHERE ID = @ID", con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ClearFields();
            ShowSuccess("Deleted successfully!");
        }

        // ---------------------------------------------------------------
        // GRID
        // ---------------------------------------------------------------
        private void BindGrid()
        {
            string query = @"SELECT
                    ID,
                    PLANT_NAME,
                    CONCAT_WS(', ', FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE)
                        + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS,
                    GST_NO,
                    PAN_NO
                FROM PLANT_MASTER
                ORDER BY CREATED_ON DESC;";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);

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
                    int columnCount = GridDetail.Rows[0].Cells.Count;
                    GridDetail.Rows[0].Cells.Clear();
                    GridDetail.Rows[0].Cells.Add(new TableCell());
                    GridDetail.Rows[0].Cells[0].ColumnSpan = columnCount;
                    GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                    GridDetail.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                }

                GridDetail.UseAccessibleHeader = true;
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        // ---------------------------------------------------------------
        // MESSAGES
        // ---------------------------------------------------------------
        private void ShowError(string message)
        {
            lbalert.Text = message;
            lbalert.ForeColor = System.Drawing.Color.Red;
            lbalert.Visible = true;
            inputfields.Visible = true;
        }

        private void ShowSuccess(string message)
        {
            lbalert.Text = message;
            lbalert.ForeColor = System.Drawing.Color.Green;
            lbalert.Visible = true;
        }
    }
}