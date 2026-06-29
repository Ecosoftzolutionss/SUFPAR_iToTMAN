using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

namespace IERP
{
    public partial class HSN_CODE_MASTER : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null) Response.Redirect("~/Login.aspx");
            lbusername.Text = Session["disname"]?.ToString();

            if (!IsPostBack)
            {
                DetailGrid();
                txtHsnCode.Focus();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string hsn = txtHsnCode.Text.Trim();

            if (!Regex.IsMatch(hsn, @"^\d{8}$"))
            {
                ShowAlert("HSN Code must be exactly 8 digits!");
                return;
            }

            try
            {
                con.Open();

                if (btnSave.Text == "Save")
                {
                    // Duplicate Check
                    string chk = "SELECT COUNT(*) FROM HSN_CODE_MASTER WHERE HSN_CODE = @code";
                    using (SqlCommand cmd = new SqlCommand(chk, con))
                    {
                        cmd.Parameters.AddWithValue("@code", hsn);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            ShowAlert("This HSN Code already exists!");
                            DetailGrid();
                            return;
                        }
                    }

                    // Insert
                    string ins = "INSERT INTO HSN_CODE_MASTER (HSN_CODE, DESCRIPTION, USER_STAMP, TIME_STAMP) VALUES (@code, '', @user, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(ins, con))
                    {
                        cmd.Parameters.AddWithValue("@code", hsn);
                        cmd.Parameters.AddWithValue("@user", lbusername.Text);
                        cmd.ExecuteNonQuery();
                    }
                    ShowAlert("HSN Code saved successfully!");
                }
                else
                {
            
                    string upd = "UPDATE HSN_CODE_MASTER SET HSN_CODE = @code, USER_STAMP = @user, TIME_STAMP = GETDATE() WHERE ID = @id";
                    using (SqlCommand cmd = new SqlCommand(upd, con))
                    {
                        cmd.Parameters.AddWithValue("@code", hsn);
                        cmd.Parameters.AddWithValue("@user", lbusername.Text);
                        cmd.Parameters.AddWithValue("@id", hfRecordID.Value);
                        cmd.ExecuteNonQuery();
                    }
                    ShowAlert("HSN Code updated successfully!");
                    btnSave.Text = "Save";
                }
            }
            catch (Exception ex) { ShowAlert("Error: " + ex.Message); }
            finally { if (con.State == ConnectionState.Open) con.Close(); }

            ResetForm();
            DetailGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
            DetailGrid();
        }

        private void ResetForm()
        {
            txtHsnCode.Text = "";
            hfRecordID.Value = "";
            btnSave.Text = "Save";
            lbalert.Visible = false;
        }

        private void ShowAlert(string msg)
        {
            lbalert.Text = msg;
            lbalert.Visible = true;
        }

        private void DetailGrid()
        {
            string sql = "SELECT * FROM HSN_CODE_MASTER ORDER BY ID DESC";

            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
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
                    // Add an empty row if no data
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    GridDetail.DataSource = ds;
                    GridDetail.DataBind();

                    // Merge all columns into one cell
                    int columncount = GridDetail.Rows[0].Cells.Count;
                    GridDetail.Rows[0].Cells.Clear();
                    GridDetail.Rows[0].Cells.Add(new TableCell());
                    GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                    GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                    GridDetail.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                }

                // Accessible Header
                GridDetail.UseAccessibleHeader = true;
                if (GridDetail.HeaderRow != null)
                {
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
        }


        protected void view_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            using (SqlCommand cmd = new SqlCommand("SELECT HSN_CODE FROM HSN_CODE_MASTER WHERE ID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();
                lblViewHsn.Text = result?.ToString() ?? "";
            }
            DetailGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "show", "showViewModal();", true);
        }

        protected void edit_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            using (SqlCommand cmd = new SqlCommand("SELECT HSN_CODE FROM HSN_CODE_MASTER WHERE ID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();

                if (result != null)
                {
                    txtHsnCode.Text = result.ToString();
                    hfRecordID.Value = id.ToString();
                    btnSave.Text = "Update";
                }
            }
        }

        protected void delete_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            using (SqlCommand cmd = new SqlCommand("DELETE FROM HSN_CODE_MASTER WHERE ID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            ShowAlert("HSN Code deleted successfully!");
            DetailGrid();
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Keep your privilege code if needed
        }
    }
}