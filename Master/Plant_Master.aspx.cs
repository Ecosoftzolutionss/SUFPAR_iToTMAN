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
    public partial class Plant_Master : System.Web.UI.Page
    {
        SqlConnection connStr = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["username"].ToString();

            BindGrid();

            //bool doesExist = DoesRecordExist();
            //if (doesExist == true)
            //{
            //    inputfields.Visible = false;
            //}
            //else
            //{
            //    inputfields.Visible = true;
            //}
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(txtPlantName.Text) ||
                string.IsNullOrWhiteSpace(txtFlatNo.Text) ||
                string.IsNullOrWhiteSpace(txtStreet.Text) ||
                string.IsNullOrWhiteSpace(txtLandmark.Text) ||
                string.IsNullOrWhiteSpace(txtVillage.Text) ||
                string.IsNullOrWhiteSpace(txtDistrict.Text) ||
                string.IsNullOrWhiteSpace(txtState.Text) ||
                string.IsNullOrWhiteSpace(txtPinCode.Text) ||
                string.IsNullOrWhiteSpace(txtGstNo.Text) ||
                string.IsNullOrWhiteSpace(txtPanNo.Text) ||
                string.IsNullOrWhiteSpace(txtCinNo.Text) ||
                string.IsNullOrWhiteSpace(txtRange.Text) ||
                string.IsNullOrWhiteSpace(txtDivision.Text) ||
                string.IsNullOrWhiteSpace(txtCommissionerate.Text)
               )
            {
                lbalert.Text = "All fields are mandatory!";
                lbalert.ForeColor = System.Drawing.Color.Red;
                lbalert.Visible = true;

                // Call JS to clear after 30 sec
                ScriptManager.RegisterStartupScript(this, GetType(), "clearMsg", "clearMessage();", true);

                inputfields.Visible = true;

                return;
            }

            lbalert.Text = "";

            if (Save.Text == "Save")
            {
                //string query = $@"
                //INSERT INTO PLANT_MASTER
                //(PLANT_NAME, FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE, PIN_CODE,
                // GST_NO, PAN_NO, CIN_NO, [RANGE], DIVISION, COMMISSIONERATE,
                // CREATED_ON, CREATED_BY, ATTR1, ATTR2, ATTR3)
                //VALUES
                //(
                //    '{txtPlantName.Text}',
                //    '{txtFlatNo.Text}',
                //    '{txtStreet.Text}',
                //    '{txtLandmark.Text}',
                //    '{txtVillage.Text}',
                //    '{txtDistrict.Text}',
                //    '{txtState.Text}',
                //    '{txtPinCode.Text}',
                //    '{txtGstNo.Text}',
                //    '{txtPanNo.Text}',
                //    '{txtCinNo.Text}',
                //    '{txtRange.Text}',
                //    '{txtDivision.Text}',
                //    '{txtCommissionerate.Text}',
                //    GETDATE(),
                //    '{Session["UserName"]}',
                //    '',
                //    '',
                //    ''
                //)";

                //using (SqlConnection con = new SqlConnection(conStr))
                //{
                //    using (SqlCommand cmd = new SqlCommand(query, con))
                //    {
                //        try
                //        {
                //            con.Open();
                //            int rows = cmd.ExecuteNonQuery(); // Executes INSERT

                //            if (rows > 0)
                //            {
                //                lbalert.Text = "Saved successfully!";
                //                lbalert.ForeColor = System.Drawing.Color.Green;
                //                ClearFields();
                //            }
                //            else
                //            {
                //                lbalert.Text = "Insert failed!";
                //                lbalert.ForeColor = System.Drawing.Color.Red;
                //                ClearFields();
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            lbalert.Text = ex.Message;
                //            lbalert.ForeColor = System.Drawing.Color.Red;
                //        }
                //    }
                //}

                //bool doesExist = DoesRecordExist();
                //if (doesExist == true)
                //{
                //    inputfields.Visible = false;
                //}
                //else
                //{
                //    inputfields.Visible = true;
                //}

                InsertData();
            }
            else if (Save.Text == "Update")
            {
                //string query = $@"
                //    UPDATE PLANT_MASTER
                //    SET
                //        PLANT_NAME = '{txtPlantName.Text}',
                //        FLAT_NO = '{txtFlatNo.Text}',
                //        STREET = '{txtStreet.Text}',
                //        LANDMARK = '{txtLandmark.Text}',
                //        VILLAGE = '{txtVillage.Text}',
                //        DISTRICT = '{txtDistrict.Text}',
                //        STATE = '{txtState.Text}',
                //        PIN_CODE = '{txtPinCode.Text}',
                //        GST_NO = '{txtGstNo.Text}',
                //        PAN_NO = '{txtPanNo.Text}',
                //        CIN_NO = '{txtCinNo.Text}',
                //        [RANGE] = '{txtRange.Text}',
                //        DIVISION = '{txtDivision.Text}',
                //        COMMISSIONERATE = '{txtCommissionerate.Text}',
                //        UPDATED_ON = GETDATE(),
                //        UPDATED_BY = '{Session["UserName"]}',
                //        ATTR1 = '',
                //        ATTR2 = '',
                //        ATTR3 = ''
                //    WHERE ID = '{hfRecordID.Value}'
                //    ";

                //using (SqlConnection con = new SqlConnection(conStr))
                //{
                //    using (SqlCommand cmd = new SqlCommand(query, con))
                //    {
                //        try
                //        {
                //            con.Open();
                //            int rows = cmd.ExecuteNonQuery(); // Executes INSERT

                //            if (rows > 0)
                //            {
                //                lbalert.Text = "Updated successfully!";
                //                lbalert.ForeColor = System.Drawing.Color.Green;
                //                lbalert.Visible = true;
                //                ClearFields();
                //            }
                //            else
                //            {
                //                lbalert.Text = "Update failed!";
                //                lbalert.ForeColor = System.Drawing.Color.Red;
                //                lbalert.Visible = true;
                //                ClearFields();
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            lbalert.Text = ex.Message;
                //            lbalert.ForeColor = System.Drawing.Color.Red;
                //            lbalert.Visible = true;
                //        }
                //    }
                //}

                InsertData();

                Save.Text = "Save";

                //inputfields.Visible = false;
            }

            BindGrid();
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        public void InsertData()
        {
            string query = $@"
                INSERT INTO PLANT_MASTER
                (PLANT_NAME, FLAT_NO, STREET, LANDMARK, VILLAGE, DISTRICT, STATE, PIN_CODE,
                 GST_NO, PAN_NO, CIN_NO, [RANGE], DIVISION, COMMISSIONERATE,
                 CREATED_ON, CREATED_BY, ATTR1, ATTR2, ATTR3)
                VALUES
                (
                    '{txtPlantName.Text}',
                    '{txtFlatNo.Text}',
                    '{txtStreet.Text}',
                    '{txtLandmark.Text}',
                    '{txtVillage.Text}',
                    '{txtDistrict.Text}',
                    '{txtState.Text}',
                    '{txtPinCode.Text}',
                    '{txtGstNo.Text}',
                    '{txtPanNo.Text}',
                    '{txtCinNo.Text}',
                    '{txtRange.Text}',
                    '{txtDivision.Text}',
                    '{txtCommissionerate.Text}',
                    GETDATE(),
                    '{Session["UserName"]}',
                    '',
                    '',
                    ''
                )";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        int rows = cmd.ExecuteNonQuery(); // Executes INSERT

                        if (rows > 0)
                        {
                            lbalert.Text = "Saved successfully!";
                            lbalert.ForeColor = System.Drawing.Color.Green;
                            ClearFields();
                        }
                        else
                        {
                            lbalert.Text = "Insert failed!";
                            lbalert.ForeColor = System.Drawing.Color.Red;
                            ClearFields();
                        }
                    }
                    catch (Exception ex)
                    {
                        lbalert.Text = ex.Message;
                        lbalert.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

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
            txtCinNo.Text = "";
            txtRange.Text = "";
            txtDivision.Text = "";
            txtCommissionerate.Text = "";

            Save.Text = "Save";

            //bool doesExist = DoesRecordExist();
            //if (doesExist == true)
            //{
            //    inputfields.Visible = false;
            //}
            //else
            //{
            //    inputfields.Visible = true;
            //}

            BindGrid();
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            connStr.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM PLANT_MASTER WHERE ID = @ID", connStr);
            cmd.Parameters.AddWithValue("@ID", i);
            SqlDataReader reader = cmd.ExecuteReader();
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
                txtCinNo.Text = reader["CIN_NO"].ToString().Trim();
                txtLandmark.Text = reader["LANDMARK"].ToString().Trim();
                txtPinCode.Text = reader["PIN_CODE"].ToString().Trim();
                txtRange.Text = reader["RANGE"].ToString().Trim();

                hfRecordID.Value = reader["ID"].ToString().Trim();
            }
            connStr.Close();

            inputfields.Visible = true;

            BindGrid();

            Save.Text = "Update";

            lbalert.Visible = false;
            lbalert.Text = "";
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            connStr.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM PLANT_MASTER WHERE ID = @ID", connStr);
            cmd.Parameters.AddWithValue("@ID", i);
            cmd.ExecuteNonQuery();
            connStr.Close();
            ClearFields();
            lbalert.Visible = true;
            lbalert.Text = "Deleted successfully!";
            //BindDraftGrid();
            BindGrid();

            //bool doesExist = DoesRecordExist();
            //if (doesExist == true)
            //{
            //    inputfields.Visible = false;
            //}
            //else
            //{
            //    inputfields.Visible = true;
            //}

            Save.Text = "Save";
        }

        private void BindGrid()
        {
            string query = @"SELECT 
                    ID,
                    PLANT_NAME,
                    CONCAT_WS(', ',
                        FLAT_NO,
                        STREET,
                        LANDMARK,
                        VILLAGE,
                        DISTRICT,
                        STATE
                    ) + ' - ' + ISNULL(PIN_CODE, '') AS ADDRESS,
                    GST_NO,
                    PAN_NO
                FROM PLANT_MASTER
                ORDER BY CREATED_ON DESC;";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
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
                            int columncount = GridDetail.Rows[0].Cells.Count;
                            GridDetail.Rows[0].Cells.Clear();
                            GridDetail.Rows[0].Cells.Add(new TableCell());
                            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                            GridDetail.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                        }

                        GridDetail.UseAccessibleHeader = true;
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
        }

        private bool DoesRecordExist()
        {
            int rowCount = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM PLANT_MASTER", con))
                {
                    con.Open();
                    rowCount = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            if (rowCount == 0)
            {
                return false;
            }
            else if (rowCount == 1)
            {
                return true;
            }

            return false;
        }
    }
}