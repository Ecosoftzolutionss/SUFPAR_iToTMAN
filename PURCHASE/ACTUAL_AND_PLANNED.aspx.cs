using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using System.Globalization;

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
            string permission = arr[69];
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
                string query = "SELECT CUSTOMER_NAME, PART_NO, QTY, PPC_PLAN, REVISION_PLAN, TIMESTAMP, USERNAME FROM ACTUAL_AND_PLANNED ORDER BY TIMESTAMP DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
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
        lbalert.Text = "";

        // Validation
        if (ddlYear.SelectedValue == "0" || ddlMonth.SelectedValue == "0")
        {
            lbalert.Text = "Select Year and Month";
            return;
        }

        if (!FileUpload1.HasFile)
        {
            lbalert.Text = "Upload Excel file";
            return;
        }

        int year = int.Parse(ddlYear.SelectedValue);
        int month = int.Parse(ddlMonth.SelectedValue);
        string user = Session["Username"]?.ToString() ?? "User";
        bool isRevision = chkPPCPlan.Checked;

        try
        {
            using (var stream = FileUpload1.PostedFile.InputStream)
            using (var package = new ExcelPackage(stream))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0];

                int startRow = 2;
                int lastRow = ws.Dimension.End.Row;
                int lastCol = ws.Dimension.End.Column;

                // Date columns
                Dictionary<int, DateTime> dateCols = new Dictionary<int, DateTime>();

                for (int col = 1; col <= lastCol; col++)
                {
                    var cell = ws.Cells[1, col];
                    string cellText = cell.Text.Trim();

                    DateTime dt;

                    // 🔥 FIX: Exact format parse
                    if (DateTime.TryParseExact(cellText, "dd-MM-yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out dt))
                    {
                        if (dt.Year == year && dt.Month == month)
                            dateCols[col] = dt.Date;
                    }
                    // 🔥 fallback (excel internal date)
                    else if (cell.Value != null && DateTime.TryParse(cell.Value.ToString(), out dt))
                    {
                        if (dt.Year == year && dt.Month == month)
                            dateCols[col] = dt.Date;
                    }
                }

                if (dateCols.Count == 0)
                {
                    lbalert.Text = "No valid dates found in Excel";
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string insertQuery = @"
INSERT INTO ACTUAL_AND_PLANNED
(CUSTOMER_NAME, PART_NO, QTY, PPC_PLAN, [TIMESTAMP], USERNAME)
SELECT @Customer, @Part, @Qty, @Qty, @Date, @User
WHERE NOT EXISTS
(
 SELECT 1 FROM ACTUAL_AND_PLANNED
 WHERE CUSTOMER_NAME=@Customer AND PART_NO=@Part AND [TIMESTAMP]=@Date
)";

                    string updateQuery = @"
UPDATE ACTUAL_AND_PLANNED
SET QTY=@Qty, REVISION_PLAN=@Qty, USERNAME=@User
WHERE CUSTOMER_NAME=@Customer AND PART_NO=@Part AND [TIMESTAMP]=@Date";

                    string insertRevision = @"
INSERT INTO ACTUAL_AND_PLANNED
(CUSTOMER_NAME, PART_NO, QTY, REVISION_PLAN, [TIMESTAMP], USERNAME)
SELECT @Customer, @Part, @Qty, @Qty, @Date, @User
WHERE NOT EXISTS
(
 SELECT 1 FROM ACTUAL_AND_PLANNED
 WHERE CUSTOMER_NAME=@Customer AND PART_NO=@Part AND [TIMESTAMP]=@Date
)";

                    SqlCommand cmd = new SqlCommand("", con);

                    cmd.Parameters.Add("@Customer", SqlDbType.VarChar);
                    cmd.Parameters.Add("@Part", SqlDbType.VarChar);
                    cmd.Parameters.Add("@Qty", SqlDbType.Decimal);
                    cmd.Parameters.Add("@Date", SqlDbType.Date);
                    cmd.Parameters.Add("@User", SqlDbType.VarChar);

                    for (int row = startRow; row <= lastRow; row++)
                    {
                        string customer = ws.Cells[row, 2].Text.Trim();
                        string part = ws.Cells[row, 3].Text.Trim();

                        if (string.IsNullOrEmpty(customer) || string.IsNullOrEmpty(part))
                            continue;

                        foreach (var dc in dateCols)
                        {
                            var cellText = ws.Cells[row, dc.Key].Text.Trim();

                            if (!decimal.TryParse(cellText, out decimal qty))
                                continue;

                            cmd.Parameters["@Customer"].Value = customer;
                            cmd.Parameters["@Part"].Value = part;
                            cmd.Parameters["@Qty"].Value = qty;
                            cmd.Parameters["@Date"].Value = dc.Value;
                            cmd.Parameters["@User"].Value = user;

                            if (isRevision)
                            {
                                cmd.CommandText = updateQuery;
                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                {
                                    cmd.CommandText = insertRevision;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                cmd.CommandText = insertQuery;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

            lbalert.Text = "Upload Success";
            BindGrid();
        }
        catch (Exception ex)
        {
            lbalert.Text = ex.Message;
        }
    }

    protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            int year = ddlYear.SelectedValue != "0"
                ? int.Parse(ddlYear.SelectedValue)
                : DateTime.Now.Year;
            int month = ddlMonth.SelectedValue != "0"
                ? int.Parse(ddlMonth.SelectedValue)
                : DateTime.Now.Month;
            using (ExcelPackage package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Plan_Template");
                // ===== FIXED HEADERS =====
                ws.Cells[1, 1].Value = "S.No";
                ws.Cells[1, 2].Value = "Customer Name";
                ws.Cells[1, 3].Value = "Part No";
                ws.Cells[1, 4].Value = "UOM";
                int colIndex = 5;
                int daysInMonth = DateTime.DaysInMonth(year, month);
                // ===== DATE HEADERS (VERY IMPORTANT) =====
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(year, month, day);
                    ws.Cells[1, colIndex].Value = date;
                    ws.Cells[1, colIndex].Style.Numberformat.Format = "dd-MM-yyyy";
                    colIndex++;
                }
                // ===== HEADER FORMATTING =====
                using (var range = ws.Cells[1, 1, 1, colIndex - 1])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                }
                ws.Cells.AutoFitColumns();
                string fileName = $"ACTUAL_AND_PLANNED_Template_{month}_{year}.xlsx";
                byte[] excelData = package.GetAsByteArray();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
                Response.BinaryWrite(excelData);
                Response.End();
            }
        }
    }
}