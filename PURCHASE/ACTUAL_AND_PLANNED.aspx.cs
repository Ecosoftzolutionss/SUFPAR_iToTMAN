using OfficeOpenXml;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class ACTUAL_AND_PLANNED : System.Web.UI.Page
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            if (!IsPostBack)
            {
                lbalert.Text = "";
                lbusername.Text = Session["Username"]?.ToString() ?? "User";
                BindYearDropdown();
                BindGrid();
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
            if (arr.Length < 65)
            {
                return;
            }
            string permission = arr[73];
            if (permission == "2")
            {
                Button1.Visible = true;
            }
            else
            {
                Button1.Visible = false;
            }
        }
        private void BindYearDropdown()
        {
            int currentYear = DateTime.Now.Year;
            ddlYear.Items.Clear();
            ddlYear.Items.Add(new ListItem("Select Year", "0"));

            for (int year = 2000; year <= currentYear + 5; year++)
            {
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            }

            ddlYear.SelectedValue = currentYear.ToString();
        }

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT CUSTOMER_NAME, PART_NO, QTY, TIMESTAMP, USERNAME FROM ACTUAL_AND_PLANNED ORDER BY TIMESTAMP DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Optional: if you want to call company() only once when page loads first time


                if (dt.Rows.Count > 0)
                {
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    GridView1.Visible = true;
                }
                else
                {
                    // Create an empty row to show "No Records Found"
                    dt.Rows.Add(dt.NewRow());
                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    int columnCount = GridView1.Rows[0].Cells.Count;
                    GridView1.Rows[0].Cells.Clear();
                    GridView1.Rows[0].Cells.Add(new TableCell());
                    GridView1.Rows[0].Cells[0].ColumnSpan = columnCount;
                    GridView1.Rows[0].Cells[0].Text = "No Records Found";
                    GridView1.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                }

                GridView1.UseAccessibleHeader = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }


        protected void Save_Click(object sender, EventArgs e)
        {
            if (!FileUpload1.HasFile)
            {
                lbalert.Text = "Please upload a valid Excel file (.xlsx).";
                return;
            }

            string ext = Path.GetExtension(FileUpload1.FileName).ToLower();
            if (ext != ".xlsx")
            {
                lbalert.Text = "Only .xlsx files are allowed.";
                return;
            }

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var stream = FileUpload1.PostedFile.InputStream)
                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    DataTable dt = new DataTable();
                    dt.Columns.Add("CUSTOMER_NAME", typeof(string));
                    dt.Columns.Add("PART_NO", typeof(string));
                    dt.Columns.Add("QTY", typeof(string));

                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        string customerName = worksheet.Cells[row, 1].Text.Trim();
                        string partNo = worksheet.Cells[row, 2].Text.Trim();
                        string qty = worksheet.Cells[row, 3].Text.Trim();

                        if (string.IsNullOrEmpty(customerName) || string.IsNullOrEmpty(partNo) || string.IsNullOrEmpty(qty))
                            continue;

                        DataRow dr = dt.NewRow();
                        dr["CUSTOMER_NAME"] = customerName;
                        dr["PART_NO"] = partNo;
                        dr["QTY"] = qty;
                        dt.Rows.Add(dr);
                    }

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        foreach (DataRow row in dt.Rows)
                        {
                            string customer = row["CUSTOMER_NAME"].ToString();
                            string part = row["PART_NO"].ToString();
                            string qty = row["QTY"].ToString();
                            string user = Session["Username"]?.ToString() ?? "User";

                            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM ACTUAL_AND_PLANNED WHERE CUSTOMER_NAME=@Customer AND PART_NO=@Part", con);
                            checkCmd.Parameters.AddWithValue("@Customer", customer);
                            checkCmd.Parameters.AddWithValue("@Part", part);
                            int exists = (int)checkCmd.ExecuteScalar();

                            if (exists > 0)
                            {
                                SqlCommand updateCmd = new SqlCommand(
                                    "UPDATE ACTUAL_AND_PLANNED SET QTY=@Qty, TIMESTAMP=GETDATE(), USERNAME=@User WHERE CUSTOMER_NAME=@Customer AND PART_NO=@Part", con);
                                updateCmd.Parameters.AddWithValue("@Qty", qty);
                                updateCmd.Parameters.AddWithValue("@User", user);
                                updateCmd.Parameters.AddWithValue("@Customer", customer);
                                updateCmd.Parameters.AddWithValue("@Part", part);
                                updateCmd.ExecuteNonQuery();
                            }
                            else
                            {
                                SqlCommand insertCmd = new SqlCommand(
                                    "INSERT INTO ACTUAL_AND_PLANNED (CUSTOMER_NAME, PART_NO, QTY, TIMESTAMP, USERNAME) VALUES (@Customer, @Part, @Qty, GETDATE(), @User)", con);
                                insertCmd.Parameters.AddWithValue("@Customer", customer);
                                insertCmd.Parameters.AddWithValue("@Part", part);
                                insertCmd.Parameters.AddWithValue("@Qty", qty);
                                insertCmd.Parameters.AddWithValue("@User", user);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    lbalert.Text = "Data saved successfully!";
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error: " + ex.Message;
            }
        }
    }
}
