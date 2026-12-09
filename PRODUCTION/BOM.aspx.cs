using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using WebGrease.Activities;
using System.Globalization;

namespace IERP
{
    public partial class BOM : System.Web.UI.Page
    {
        private string[] privileges;


        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                if (Request.HttpMethod == "POST" && Request.Form["bomAction"] == "view")
                {
                    WriteJson(new { success = false, sessionExpired = true, message = "Session expired. Please login again." });
                }
                Response.Redirect("~/Login.aspx");
            }

            // BOM popup AJAX request: return JSON and stop
            if (Request.HttpMethod == "POST" && Request.Form["bomAction"] == "view")
            {
                WriteJson(GetBomView(Request.Form["fg"], Request.Form["bom"]));
            }

            lbusername.Text = Session["disname"].ToString();

            if (!IsPostBack)
            {
                fgpart();
                inputpart();
                outputpart();
                process();
                DataTable dt1 = ViewState["GridData1"] as DataTable;

                if (dt1 == null)
                {
                    dt1 = CreateDataTable(); // Initializes a new DataTable structure
                }

                ViewState["GridData1"] = dt1; // Store in ViewState
                BindGrid1(dt1); // Bind to GridView

                DetailGrid();

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }

            }
            else
            {
                if (Request["__EVENTTARGET"] == "DeleteBOMWithReason")
                {
                    string arg = Request["__EVENTARGUMENT"];
                    HandleDeleteWithReason(arg);
                }
            }
            lbalert.Visible = false;
            btn_SaveTransport.Visible = false;
            btn_clear.Visible = false;

            //DetailGrid();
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
            if (arr.Length < 100)
            {
                //Response.Write("Invalid privilege array length: " + arr.Length);
                return;
            }


            string permission = arr[13];


            if (permission == "2")
            {
                Add.Visible = true;


            }
            else
            {
                Add.Visible = false;

            }



        }

        //    private void DetailGrid()
        //    {
        //        con.Open();
        //        SqlCommand cmd = new SqlCommand(@"
        //SELECT BOM_NO,
        //       MAX(PROCESS) AS PROCESS,
        //       MAX(FGINPART_NO) AS FGINPART_NO,
        //       MAX(FGINPART_NAME) AS FGINPART_NAME,
        //       MAX(INPART_NO) AS INPART_NO,
        //       MAX(INPART_NAME) AS INPART_NAME,
        //       MAX(INPUT_TYPE) AS INPUT_TYPE,
        //       MAX(USAGE) AS USAGE,
        //       MAX(CAVITY) AS CAVITY,
        //       MAX(OUTPUT_TYPE) AS OUTPUT_TYPE,
        //       MAX(OUTPART_NO) AS OUTPART_NO,
        //       MAX(OUTPART_NAME) AS OUTPART_NAME,
        //       MAX(STATUS) AS STATUS,
        //       MAX(USER_STAMP) AS USER_STAMP,
        //       MAX(TIME_STAMP) AS TIME_STAMP,
        //      MAX(CAST(FGQC AS INT)) AS FGQC
        //FROM BOM
        //GROUP BY BOM_NO
        //ORDER BY MAX(ID) DESC", con);

        //        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        System.Data.DataSet ds = new System.Data.DataSet();
        //        da.Fill(ds);
        //        con.Close();

        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            GridDetail.DataSource = ds;
        //            GridDetail.DataBind();
        //            GridDetail.Visible = true;
        //        }
        //        else
        //        {
        //            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
        //            GridDetail.DataSource = ds;
        //            GridDetail.DataBind();
        //            int columncount = GridDetail.Rows[0].Cells.Count;
        //            GridDetail.Rows[0].Cells.Clear();
        //            GridDetail.Rows[0].Cells.Add(new TableCell());
        //            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
        //            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
        //        }
        //        GridDetail.UseAccessibleHeader = true;
        //        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        return;
        //    }

        private void DetailGrid()
        {
            string query = @"
        SELECT
            BOM_NO,
            MAX(PROCESS) AS PROCESS,
            MAX(FGINPART_NO) AS FGINPART_NO,
            MAX(FGINPART_NAME) AS FGINPART_NAME,
            MAX(CAST(FGQC AS INT)) AS FGQC
        FROM BOM
        GROUP BY BOM_NO
        ORDER BY MAX(ID) DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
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
                    dt.Rows.Add(dt.NewRow());

                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();

                    int columnCount = GridDetail.Rows[0].Cells.Count;

                    GridDetail.Rows[0].Cells.Clear();
                    GridDetail.Rows[0].Cells.Add(new TableCell());

                    GridDetail.Rows[0].Cells[0].ColumnSpan = columnCount;
                    GridDetail.Rows[0].Cells[0].Text = "No Records Found";

                    GridDetail.Visible = true;
                }
            }

            GridDetail.UseAccessibleHeader = true;

            if (GridDetail.HeaderRow != null)
            {
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
        public void fgpart()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(PART_NO + ' | ' + PART_NAME) as PART_ID from PART_MASTER WHERE type = 'FINISHED GOODS' OR type = 'SUB-FG'", con);
            // table named   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlfgpartno.DataSource = dt2;
            ddlfgpartno.DataBind();
            con.Close();
        }
        public void inputpart()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(PART_NO + ' | ' + PART_NAME) as PART_ID   from PART_MASTER WHERE type != 'FINISHED GOODS'", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlpartno.DataSource = dt2;
            ddlpartno.DataBind();
            con.Close();
        }
        protected void ddlpartno_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlpartno.SelectedIndex > 0) // Ensure that a valid part is selected
            {
                // Split the selected item to get the PART_NO and PART_NAME
                string selectedValue = ddlpartno.SelectedItem.ToString();
                string[] str = selectedValue.Split('|');

                string partno1 = str[0].Trim(); // PART_NO
                string partname = str[1].Trim(); // PART_NAME

                // Now, get the RM_WEIGHT based on PART_NO
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT TOP 1 RM_WEIGHT FROM PART_MASTER WHERE PART_NO = @partno", con);
                cmd.Parameters.AddWithValue("@partno", partno1);

                object result = cmd.ExecuteScalar();
                con.Close();

                if (result != null)
                {
                    // If RM_WEIGHT is found, update the txtusage TextBox with the value
                    txtusage.Text = result.ToString();
                }
                else
                {
                    // If no RM_WEIGHT is found, you can either show a message or leave it blank
                    txtusage.Text = "";
                }
            }
        }
        public void outputtype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(PART_NO + ' | ' + PART_NAME) as PART_ID   from PART_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);

            con.Close();
        }
        public void outputpart()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(PART_NO + ' | ' + PART_NAME) as PART_ID   from PART_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);

            con.Close();
        }

        public void process()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select * from PROCESS_MASTER", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlprocess.DataSource = dt2;
            ddlprocess.DataBind();
            con.Close();
        }

        private DataTable CreateDataTable()
        {
            // Create a new DataTable
            DataTable dt1 = new DataTable();

            // Define the columns in the DataTable to match your GridView
            dt1.Columns.Add("SNo", typeof(int));               // Serial Number
            dt1.Columns.Add("Input_Type", typeof(string));          // 
            dt1.Columns.Add("Input_Part", typeof(string));           // 
            dt1.Columns.Add("Input_Name", typeof(string));         // 
            dt1.Columns.Add("Usage", typeof(string));

            return dt1;
        }

        private void BindGrid1(DataTable dt1)
        {
            // Bind the updated DataTable to the GridView
            Addinput.DataSource = dt1;
            Addinput.DataBind();
        }

        private string GenerateNextBOMNumber(SqlConnection con)
        {
            string lastBOMNumber = null;
            // Fetch the last GE_NO number from the database
            string query = "SELECT TOP 1 BOM_NO FROM BOM ORDER BY BOM_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastBOMNumber = result != null ? result.ToString() : null;
            }

            // Generate the next GE_NO number
            if (!string.IsNullOrEmpty(lastBOMNumber) && lastBOMNumber.StartsWith("BOM"))
            {
                int lastNumber = int.Parse(lastBOMNumber.Substring(3));
                return "BOM" + (lastNumber + 1).ToString("D4");
            }
            else
            {
                return "BOM0001"; // Default for first entry
            }
        }

        protected void Add_Click(object sender, EventArgs e)
        {
            DataTable dt1 = ViewState["GridData1"] as DataTable;
            Validationtextox();
            if (lbalert.Visible)
            {
                return;
            }
            if (dt1 == null || dt1.Rows.Count == 0)
            {
                dt1 = CreateDataTable();
            }
            // ★ NEW: Ensure "Bom_Value" column exists
            if (!dt1.Columns.Contains("Bom_Value"))
            {
                dt1.Columns.Add("Bom_Value", typeof(string));
            }
            //string partno = ddlpartno.SelectedItem.Text;
            //string usage = txtusage.Text;
            //string bomval = bomvalue.Text; // ★ NEW: BOM Value from TextBox
            //String[] str = ddlpartno.SelectedItem.ToString().Split('|');
            //string partno1 = str[0].Trim(); //company id
            //string partname = str[1].Trim(); //name
            string partno = ddlpartno.SelectedItem.Text;
            string usage = txtusage.Text;

            String[] str = ddlpartno.SelectedItem.ToString().Split('|');

            string partno1 = str[0].Trim();
            string partname = str[1].Trim();

            // Calculate BOM Value using Part Master Basic Rate × Usage
            decimal basicRate;
            decimal usageValue;
            decimal calculatedBomValue;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
        SELECT TOP 1 TRY_CONVERT(DECIMAL(18,6), BASIC)
        FROM PART_MASTER
        WHERE PART_NO = @PartNo";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partno1);

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Basic Rate not found for selected part.";
                        return;
                    }

                    basicRate = Convert.ToDecimal(result);
                }
            }

            if (!decimal.TryParse(
                usage,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out usageValue))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please enter valid Usage.";
                return;
            }

            calculatedBomValue = basicRate * usageValue;

            string bomval = calculatedBomValue.ToString(
                CultureInfo.InvariantCulture);

            bomvalue.Text = bomval;
            bool exists = dt1.AsEnumerable().Any(row => row["Input_Part"].ToString() == partno1);
            if (exists)
            {
                lbalert.Visible = true;
                lbalert.Text = "This part is already added.";
                return;
            }
            DataRow dr1 = dt1.NewRow();
            dr1["SNo"] = dt1.Rows.Count + 1;
            dr1["Input_Part"] = partno1;
            dr1["Input_Name"] = partname;
            dr1["Usage"] = usage;
            dr1["Bom_Value"] = bomval; // ★ NEW: Add BOM Value to row
            dt1.Rows.Add(dr1);
            // Save the updated DataTables and rebind the GridViews
            ViewState["GridData1"] = dt1;
            BindGrid1(dt1);
            ddlfgpartno.Enabled = false;
            ddlpartno.SelectedIndex = -1;
            txtusage.Text = "";
            bomvalue.Text = ""; // ★ NEW: Clear BOM Value TextBox
            btn_SaveTransport.Visible = true;
            btn_clear.Visible = true;
        }
        public class GridData
        {
            //public string InputType { get; set; }
            public string InputName { get; set; }
            public string Usage { get; set; }
            public string InputPart { get; set; }
            public string BomValue { get; set; } // ★ NEW: BOM Value property
        }

        private List<GridData> GetGridData()
        {
            var GridDataList = new List<GridData>();
            foreach (GridViewRow row in Addinput.Rows)
            {
                var data = new GridData
                {
                    //InputType = ((TextBox)row.FindControl("txtiptype")).Text,
                    InputPart = ((TextBox)row.FindControl("txtippart")).Text,
                    InputName = ((TextBox)row.FindControl("txtipname")).Text,
                    Usage = ((TextBox)row.FindControl("txtusage")).Text,
                    BomValue = ((TextBox)row.FindControl("txtbomvalue")).Text, // ★ NEW: BOM Value from grid TextBox (assume control ID: txtbomvalue)
                };
                GridDataList.Add(data);
                // Check if the row is not being deleted
                //if (!((TextBox)row.FindControl("txtiptype")).Text.Equals("deleted"))
                //{
                // var dat = new GridData
                // {
                // //InputType = ((TextBox)row.FindControl("txtiptype")).Text,
                // InputPart = ((TextBox)row.FindControl("txtippart")).Text,
                // InputName = ((TextBox)row.FindControl("txtipname")).Text,
                // Usage = ((TextBox)row.FindControl("txtusage")).Text,
                // BomValue = ((TextBox)row.FindControl("txtbomvalue")).Text,
                // };
                // GridDataList.Add(dat);
                //}
            }
            return GridDataList;
        }

        protected void btn_SaveTransport_Click(object sender, EventArgs e)
        {
            Validationtextox1();
            if (lbalert.Visible)
            {
                btn_SaveTransport.Visible = true;
                btn_clear.Visible = true;
                return;
            }
            String[] str_ = ddlfgpartno.SelectedItem.ToString().Split('|');
            string fgpart = str_[0].Trim(); //company id
            string fgname = str_[1].Trim(); //name
            string process = ddlprocess.SelectedItem.Text;
            bool fgqc = chkFGQC.Checked;
            //Validationtextox();
            //if (lbalert.Visible)
            //{
            // return;
            //}
            var GridData = GetGridData();
            string intype = "";
            string inpart = "";
            string inname = "";
            string usage = "";
            /*string bomval = "";*/ // ★ NEW: BOM Value
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM BOM WHERE FGINPART_NO = @FGPart";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@FGPart", fgpart);

                    int existingCount = (int)checkCmd.ExecuteScalar();

                    if (existingCount > 0)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "BOM already exists for FG Part No: " + fgpart + ". Duplicate BOM not allowed!";
                        btn_SaveTransport.Visible = true;
                        btn_clear.Visible = true;
                        return; // Stop execution - no insert
                    }
                }
                string nextBOMNumber = GenerateNextBOMNumber(conn);
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in GridData)
                        {
                            //intype = item.InputType;
                            inpart = item.InputPart;
                            inname = item.InputName;
                            usage = item.Usage;
                            /*bomval = item.BomValue; */// ★ NEW: Get BOM Value per item
                                                        //if (inpart == oppart)
                                                        //{
                                                        // lbalert.Visible = true;
                                                        // lbalert.Text = "Input Part And Output Part Should Not Be Same ";
                                                        // btn_SaveTransport.Visible = true;
                                                        // btn_clear.Visible = true;
                                                        // return;
                                                        //}
                                                        //string query1 = "INSERT INTO BOM (BOM_NO,FGINPART_NO,FGINPART_NAME,PROCESS,INPART_NO,INPART_NAME,USAGE,USER_STAMP,TIME_STAMP) VALUES (@BOMNumber, @FGPart, @FGName, @Process, @InpartNo, @InpartName, @Usage, @Userstamp, @Timestamp)";
                            decimal calculatedBomValue = CalculateBOMValue(
                                conn,
                                transaction,
                                item.InputPart,
                                item.Usage
                            );

                            string query1 = @"INSERT INTO BOM (
 BOM_NO,
 FGINPART_NO,
 FGINPART_NAME,
 PROCESS,
 INPART_NO,
 INPART_NAME,
 USAGE,
 FGQC,
 BOM_VALUE,
 USER_STAMP,
 TIME_STAMP
)
VALUES (
 @BOMNumber,
 @FGPart,
 @FGName,
 @Process,
 @InpartNo,
 @InpartName,
 @Usage,
 @FGQC,
 @BomValue,
 @Userstamp,
 @Timestamp
)"; // ★ UPDATED: Added BOM_VALUE to INSERT
                            using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                            {
                                //@BOMNumber, @Process, @InpartNo, @InpartName, @InputType, @Usage, @Cavity, @OutputType, @OutPartNo, @OutPartName, @HSN, @Rate, @InvoiceQty, @ActualQty, @ActualQty, @TrolleyNumber, @Deviation, @SGST, @CGST, @IGST, @SGSTAmt, @CGSTAmt, @IGSTAmt, @TotalAmt, @Userstamp, @Timestamp
                                cmd1.Parameters.AddWithValue("@BOMNumber", nextBOMNumber);
                                cmd1.Parameters.AddWithValue("@FGPart", fgpart);
                                cmd1.Parameters.AddWithValue("@FGName", fgname);
                                cmd1.Parameters.AddWithValue("@Process", process);
                                cmd1.Parameters.AddWithValue("@InpartNo", item.InputPart);
                                cmd1.Parameters.AddWithValue("@InpartName", item.InputName);
                                //cmd1.Parameters.AddWithValue("@InputType", item.InputType);
                                cmd1.Parameters.AddWithValue("@Usage", item.Usage);
                                cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")); // ★ FIXED: HH for 24-hour format
                                cmd1.Parameters.AddWithValue("@FGQC", fgqc ? 1 : 0);
                                //cmd1.Parameters.AddWithValue("@BomValue", string.IsNullOrWhiteSpace(item.BomValue) ? (object)DBNull.Value : decimal.Parse(item.BomValue)); // ★ NEW: Add BOM_VALUE parameter
                                cmd1.Parameters.Add("@BomValue", SqlDbType.Decimal).Value = calculatedBomValue;
                                cmd1.Parameters["@BomValue"].Precision = 18;
                                cmd1.Parameters["@BomValue"].Scale = 6;
                                cmd1.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        ddlfgpartno.SelectedIndex = 0;
                        ddlprocess.SelectedIndex = 0;
                        ddlpartno.SelectedIndex = 0;
                        txtusage.Text = "";
                        bomvalue.Text = ""; // ★ NEW: Clear BOM Value TextBox
                        ClearGrids();
                        DetailGrid();
                        ddlfgpartno.Enabled = true;
                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        lbalert.Visible = true;
                        lbalert.Text = "Error saving data: " + ex.Message; // ★ NEW: Show error message
                        Utilities.LogErrors(ex); // Assuming you have a logging utility
                    }
                }
            }
        }
        protected void Clear_Normal_Text(object sender, EventArgs e)
        {
            ddlfgpartno.SelectedIndex = 0;
            ddlprocess.SelectedIndex = 0;

            ddlpartno.SelectedIndex = 0;
            txtusage.Text = "";
            //ddlfgpartno.Enabled = true;
        }

        public void Validationtextox2()
        {
            String[] str_ = ddlfgpartno.SelectedItem.ToString().Split('|');
            string fgpart = str_[0].Trim(); //company id
            string fgname = str_[1].Trim(); //name
        }

        public void Validationtextox()
        {
            if (ddlfgpartno.SelectedItem.Text.Trim() == "Select FG Part")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select FG Part ";
                ddlfgpartno.Focus();
                return;
            }
            else if (ddlprocess.SelectedItem.Text.Trim() == "Select Process")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Process ";
                ddlprocess.Focus();
                return;
            }


            else if (ddlpartno.SelectedItem.Text.Trim() == "Select Input Part")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Input Part ";
                ddlpartno.Focus();
                return;
            }
            else if (ddlfgpartno.SelectedItem.Text.Trim() == ddlpartno.SelectedItem.Text.Trim())
            {
                lbalert.Visible = true;
                lbalert.Text = "FG Part And Input Part Should Not Be Same";
                ddlpartno.Focus();
                ddlfgpartno.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtusage.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Usage ";
                txtusage.Focus();
                return;
            }
        }

        public void Validationtextox1()
        {
            //if (ddlpartno.SelectedItem.Text.Trim() == ddloppart.SelectedItem.Text.Trim())
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Input Part And Output Part Should Not Be Same";
            //    ddlpartno.Focus();
            //    ddloppart.Focus();
            //    return;
            //}
        }

        protected void btn_clear_Click(object sender, EventArgs e)
        {
            ddlfgpartno.SelectedIndex = 0;
            ddlprocess.SelectedIndex = 0;

            ddlpartno.SelectedIndex = 0;
            txtusage.Text = "";

            ClearGrids();
            ddlfgpartno.Enabled = true;
        }

        protected void ClearGrids()
        {
            // Clear second grid
            DataTable dt1 = ViewState["GridData1"] as DataTable;
            if (dt1 != null)
            {
                dt1.Rows.Clear(); // Clear all rows
                ViewState["GridData1"] = dt1; // Update ViewState
                BindGrid1(dt1); // Re-bind the second grid
            }

            Addinput.DataSource = null;  // Clear the grid data source
            Addinput.DataBind();         // Rebind the gridview to reflect the empty state
        }

        protected void Download_Command(object sender, CommandEventArgs e)
        {
            try
            {
                // Extract FGINPART_NO and BOM_NO from CommandArgument
                string[] args = e.CommandArgument.ToString().Split('|');
                string fgInPartNo = args[0]; // FGINPART_NO
                string bomNo = args[1]; // BOM_NO
                                        // Fetch BOM details from the database
                DataTable bomData = GetBomDetails(fgInPartNo, bomNo);
                // Check if data exists
                if (bomData == null || bomData.Rows.Count == 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "No data found for the selected BOM.";
                    return;
                }
                // Set license context for EPPlus
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                // Create Excel package
                using (ExcelPackage package = new ExcelPackage())
                {
                    // Create worksheet
                    var ws = package.Workbook.Worksheets.Add("BOM Details");
                    // Set headers to match GridView
                    ws.Cells[1, 1].Value = "S.No";
                    ws.Cells[1, 2].Value = "BOM No";
                    ws.Cells[1, 3].Value = "Process";
                    ws.Cells[1, 4].Value = "FG Part No";
                    ws.Cells[1, 5].Value = "FG Part Name";
                    ws.Cells[1, 6].Value = "Inpart No";
                    ws.Cells[1, 7].Value = "Inpart Name";
                    ws.Cells[1, 8].Value = "Usage";
                    //abu
                    ws.Cells[1, 9].Value = "FG QC";
                    ws.Cells[1, 10].Value = "Bom Value"; // ★ NEW: Bom Value column
                                                         // Format headers
                    using (var range = ws.Cells[1, 1, 1, 10]) // Updated to 10 columns
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }
                    // Populate data
                    int rowIndex = 2;
                    for (int i = 0; i < bomData.Rows.Count; i++)
                    {
                        var row = bomData.Rows[i];
                        ws.Cells[rowIndex, 1].Value = i + 1; // S.No
                        ws.Cells[rowIndex, 2].Value = row["BOM_NO"].ToString();
                        ws.Cells[rowIndex, 3].Value = row["PROCESS"].ToString();
                        ws.Cells[rowIndex, 4].Value = row["FGINPART_NO"].ToString();
                        ws.Cells[rowIndex, 5].Value = row["FGINPART_NAME"].ToString();
                        ws.Cells[rowIndex, 6].Value = row["INPART_NO"].ToString();
                        ws.Cells[rowIndex, 7].Value = row["INPART_NAME"].ToString();
                        ws.Cells[rowIndex, 8].Value = row["USAGE"].ToString();
                        // ★ FGQC ACTIVE / INACTIVE LOGIC abu
                        string fgqcStatus =
                            row.Table.Columns.Contains("FGQC") &&
                            row["FGQC"] != DBNull.Value &&
                            Convert.ToInt32(row["FGQC"]) == 1
                            ? "Active"
                            : "Inactive";
                        ws.Cells[rowIndex, 9].Value = fgqcStatus;
                        //
                        // ★ NEW: Populate Bom Value
                        string bomValue = row.Table.Columns.Contains("BOM_VALUE") && row["BOM_VALUE"] != DBNull.Value
                            ? row["BOM_VALUE"].ToString()
                            : "";
                        ws.Cells[rowIndex, 10].Value = bomValue;
                        //
                        rowIndex++;
                    }
                    // Auto-fit columns
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    // Generate file name
                    string fileName = $"BOM_Details_{bomNo}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                    // Prepare response
                    var excelData = package.GetAsByteArray();
                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
                    Response.BinaryWrite(excelData);
                    Response.Flush();
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "An error occurred while generating the Excel file.";
                Utilities.LogErrors(ex); // Log the error
            }
        }

        private DataTable GetBomDetails(string fgInPartNo, string bom)
        {
            // Example database query to fetch BOM details
            //string query = "SELECT * FROM BOM WHERE FGINPART_NO = @FgInPartNo and BOM_NO =@bomno ";

            string query = @"
    SELECT
        B.ID,
        B.BOM_NO,
        B.PROCESS,
        B.FGINPART_NO,
        B.FGINPART_NAME,
        B.INPART_NO,
        B.INPART_NAME,
        B.USAGE,
        B.FGQC,

        CAST(
            TRY_CONVERT(DECIMAL(18,6), P.BASIC) *
            TRY_CONVERT(DECIMAL(18,6), B.USAGE)
            AS DECIMAL(18,6)
        ) AS BOM_VALUE,

        B.USER_STAMP,
        B.TIME_STAMP

    FROM BOM B

    LEFT JOIN PART_MASTER P
        ON P.PART_NO = B.INPART_NO

    WHERE B.FGINPART_NO = @FgInPartNo
      AND B.BOM_NO = @bomno";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FgInPartNo", fgInPartNo);
                    cmd.Parameters.AddWithValue("@bomno", bom);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("BOM Template");
                // ---- NEW HEADER (BOM No column removed) ----
                ws.Cells[1, 1].Value = "S.No";
                ws.Cells[1, 2].Value = "Process";
                ws.Cells[1, 3].Value = "FG Part No";
                ws.Cells[1, 4].Value = "FG Part Name";
                ws.Cells[1, 5].Value = "Inpart No";
                ws.Cells[1, 6].Value = "Inpart Name";
                ws.Cells[1, 7].Value = "Usage";
                ws.Cells[1, 8].Value = "FG QC";
                ws.Cells[1, 9].Value = "Bom Value"; // ★ NEW: Bom Value column
                                                    // Format headers (now 9 columns)
                using (var range = ws.Cells[1, 1, 1, 9])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }
                ws.Cells.AutoFitColumns();
                string fileName = "BOM_Template.xlsx";
                var excelData = package.GetAsByteArray();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
                Response.BinaryWrite(excelData);
                Response.End();
            }
        }

        protected void btnUploadSaveConfirmed_Click(object sender, EventArgs e)
        {
            if (fuExcel.HasFile)
            {
                string fileName = fuExcel.PostedFile.FileName;
                string fileExtension = System.IO.Path.GetExtension(fileName).ToLower();
                bool fgqc = chkFGQC.Checked;
                if (fileExtension == ".xlsx" || fileExtension == ".xls")
                {
                    try
                    {
                        Stream stream = fuExcel.PostedFile.InputStream;
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        using (ExcelPackage package = new ExcelPackage(stream))
                        {
                            ExcelWorksheet ws = package.Workbook.Worksheets[0];
                            int rowCount = ws.Dimension?.Rows ?? 0;
                            if (rowCount < 2)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "The Excel file is empty or has no data rows.";
                                return;
                            }
                            List<Dictionary<string, string>> data = new List<Dictionary<string, string>>();
                            for (int row = 2; row <= rowCount; row++) // start after header
                            {
                                var dict = new Dictionary<string, string>
                                {
                                    ["SNo"] = ws.Cells[row, 1].Value?.ToString() ?? "", // S.No
                                    ["Process"] = ws.Cells[row, 2].Value?.ToString() ?? "", // Process
                                    ["FGPartNo"] = ws.Cells[row, 3].Value?.ToString() ?? "", // FG Part No
                                    ["FGPartName"] = ws.Cells[row, 4].Value?.ToString() ?? "", // FG Part Name
                                    ["InpartNo"] = ws.Cells[row, 5].Value?.ToString() ?? "", // Inpart No
                                    ["InpartName"] = ws.Cells[row, 6].Value?.ToString() ?? "", // Inpart Name
                                    ["Usage"] = ws.Cells[row, 7].Value?.ToString() ?? "", // Usage
                                    ["FGQC"] = ws.Cells[row, 8].Value?.ToString() ?? "", // FG QC (for validation if needed)
                                    ["BomValue"] = ws.Cells[row, 9].Value?.ToString() ?? "" // ★ NEW: Bom Value
                                };
                                // ---- Validation (required fields) ----
                                if (string.IsNullOrWhiteSpace(dict["Process"]) ||
                                    string.IsNullOrWhiteSpace(dict["FGPartNo"]) ||
                                    string.IsNullOrWhiteSpace(dict["FGPartName"]) ||
                                    string.IsNullOrWhiteSpace(dict["InpartNo"]) ||
                                    string.IsNullOrWhiteSpace(dict["InpartName"]) ||
                                    string.IsNullOrWhiteSpace(dict["Usage"]))
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Error in row {row}: Please fill all required fields (Process, FG Part No, FG Part Name, Inpart No, Inpart Name, Usage).";
                                    return;
                                }
                                // ---- FG Part No ≠ Inpart No ----
                                if (dict["FGPartNo"].Trim() == dict["InpartNo"].Trim())
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Error in row {row}: FG Part No and Inpart No must be different.";
                                    return;
                                }
                                // ---- Usage must be an integer ----
                                if (!decimal.TryParse(dict["Usage"], out decimal usageValue))
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Error in row {row}: Usage must be a valid decimal number.";
                                    return;
                                }
                                // ★ NEW: Bom Value must be a valid decimal (optional, but if provided, validate)
                                if (!string.IsNullOrWhiteSpace(dict["BomValue"]) && !decimal.TryParse(dict["BomValue"], out decimal bomValue))
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = $"Error in row {row}: Bom Value must be a valid decimal number (or leave blank).";
                                    return;
                                }
                                data.Add(dict);
                            }
                            if (data.Count == 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "No data rows found in the Excel file.";
                                return;
                            }
                            // ---- Duplicate InpartNo check (across all rows) ----
                            var inpartNos = data.Select(d => d["InpartNo"].Trim()).ToList();
                            var duplicates = inpartNos
                                                .GroupBy(x => x)
                                                .Where(g => g.Count() > 1)
                                                .Select(g => g.Key)
                                                .ToList();
                            if (duplicates.Any())
                            {
                                var firstDup = duplicates.First();
                                var dupRows = string.Join(", ", data
                                    .Select((d, i) => new { Row = i + 2, Inp = d["InpartNo"].Trim() })
                                    .Where(x => x.Inp == firstDup)
                                    .Select(x => x.Row));
                                lbalert.Visible = true;
                                lbalert.Text = $"Duplicate Inpart No '{firstDup}' found in rows {dupRows}. Each Inpart No must be unique.";
                                return;
                            }
                            // ---- Take FG & Process from the **first** row (all rows must share them) ----
                            string fgPartNo = data[0]["FGPartNo"];
                            string fgPartName = data[0]["FGPartName"];
                            string process = data[0]["Process"];
                            // ---- Save to DB ----
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                string checkQuery = "SELECT COUNT(*) FROM BOM WHERE FGINPART_NO = @FGPart";
                                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                                {
                                    checkCmd.Parameters.AddWithValue("@FGPart", fgPartNo);

                                    int existingCount = (int)checkCmd.ExecuteScalar();

                                    if (existingCount > 0)
                                    {
                                        lbalert.Visible = true;
                                        lbalert.Text = $"BOM already exists for FG Part No: {fgPartNo}.<br/>Upload rejected to prevent duplicate BOM.";
                                        return;
                                    }
                                }
                                string nextBOMNumber = GenerateNextBOMNumber(conn);
                                using (SqlTransaction transaction = conn.BeginTransaction())
                                {
                                    try
                                    {
                                        foreach (var item in data)
                                        {
                                            // ★ INSERT INTO BOM TABLE (with BOM_VALUE)
                                            string bomQuery = @"
                                INSERT INTO BOM
                                (BOM_NO, FGINPART_NO, FGINPART_NAME, PROCESS, INPART_NO, INPART_NAME, USAGE, USER_STAMP, TIME_STAMP, FGQC, BOM_VALUE)
                                VALUES
                                (@BOMNumber, @FGPart, @FGName, @Process, @InpartNo, @InpartName, @Usage, @Userstamp, @Timestamp, @FGQC, @BomValue)";
                                            using (SqlCommand bomCmd = new SqlCommand(bomQuery, conn, transaction))
                                            {
                                                bomCmd.Parameters.AddWithValue("@BOMNumber", nextBOMNumber);
                                                bomCmd.Parameters.AddWithValue("@FGPart", fgPartNo);
                                                bomCmd.Parameters.AddWithValue("@FGName", fgPartName);
                                                bomCmd.Parameters.AddWithValue("@Process", process);
                                                bomCmd.Parameters.AddWithValue("@InpartNo", item["InpartNo"]);
                                                bomCmd.Parameters.AddWithValue("@InpartName", item["InpartName"]);
                                                bomCmd.Parameters.AddWithValue("@Usage", item["Usage"]);
                                                bomCmd.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                                bomCmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                                                bomCmd.Parameters.AddWithValue("@FGQC", fgqc ? 1 : 0);
                                                bomCmd.Parameters.AddWithValue("@BomValue", string.IsNullOrWhiteSpace(item["BomValue"]) ? (object)DBNull.Value : decimal.Parse(item["BomValue"]));
                                                bomCmd.ExecuteNonQuery();
                                            }
                                        }
                                        transaction.Commit();
                                        lbalert.Visible = true;
                                        lbalert.Text = "Data uploaded and saved successfully.";
                                        DetailGrid(); // refresh the main grid
                                    }
                                    catch (Exception ex)
                                    {
                                        transaction.Rollback();
                                        lbalert.Visible = true;
                                        lbalert.Text = "Error saving data: " + ex.Message;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "Error reading Excel file: " + ex.Message;
                    }
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please upload an Excel file (.xlsx or .xls).";
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "Please select a file to upload.";
            }
        }


        public class PartDetails
        {
            public string BomNo { get; set; }
            public string Process { get; set; }
            public string FgInPartNo { get; set; }
            public string FgInPartName { get; set; }
            public string InPartNo { get; set; }
            public string InPartName { get; set; }
            public string InputType { get; set; }
            public string Usage { get; set; }
            public string Cavity { get; set; }
            public string OutputType { get; set; }
            public string OuPartNo { get; set; }
            public string OuPartName { get; set; }
            public decimal? BomValue { get; set; } // ★ NEW: Bom Value property (nullable decimal)
        }

        protected void Addinput_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //// Get the index of the row to be deleted
            //int rowIndex = e.RowIndex;

            //// Retrieve the DataTable from ViewState
            //DataTable dt1 = ViewState["GridData1"] as DataTable;

            //if (dt1 != null)
            //{
            //    // Remove the row from the DataTable
            //    dt1.Rows.RemoveAt(rowIndex);

            //    // Save the updated DataTable back to ViewState
            //    ViewState["GridData1"] = dt1;

            //    // Rebind the GridView to reflect the changes
            //    BindGrid1(dt1);

            //    btn_SaveTransport.Visible = true;
            //    btn_clear.Visible = true;
            //}
            // Get the index of the row to be deleted
            int rowIndex = e.RowIndex;

            // Retrieve the DataTable from ViewState
            DataTable dt1 = ViewState["GridData1"] as DataTable;

            if (dt1 != null)
            {
                // Remove the row from the DataTable
                dt1.Rows.RemoveAt(rowIndex);

                // Save the updated DataTable back to ViewState
                ViewState["GridData1"] = dt1;

                // Rebind the GridView to reflect the changes
                BindGrid1(dt1);

                // Check if there are any rows left in the DataTable and update the visibility of the buttons
                if (dt1.Rows.Count == 0)
                {
                    // Hide buttons if no rows are left
                    btn_SaveTransport.Visible = false;
                    btn_clear.Visible = false;
                }
                else
                {
                    // Show buttons if there are rows left
                    btn_SaveTransport.Visible = true;
                    btn_clear.Visible = true;
                }
            }
        }

        private void HandleDeleteWithReason(string argument)
        {
            try
            {
                string[] parts = argument.Split('|');
                if (parts.Length != 3) return;

                string fgInPartNo = parts[0];
                string bomNo = parts[1];
                string remarks = Uri.UnescapeDataString(parts[2]);

                // 1. Fetch current BOM data
                DataTable currentData = GetBomDetails(fgInPartNo, bomNo);
                if (currentData.Rows.Count == 0)
                {
                    ShowAlert("No data found to delete.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // 2. Insert into backup table (assume table name: BOM_BACKUP)
                            string backupQuery = @"
                        INSERT INTO BOM_BACKUP 
                        (BOM_NO, PROCESS, FGINPART_NO, FGINPART_NAME, INPART_NO, INPART_NAME, USAGE, FGQC, BOM_VALUE, 
                        CREATED_ON, DELETED_ON, DELETED_BY, DELETED_REMARKS)
                        SELECT BOM_NO, PROCESS, FGINPART_NO, FGINPART_NAME, INPART_NO, INPART_NAME, USAGE, FGQC, BOM_VALUE,
                               TIME_STAMP,GETDATE(), @DeletedBy, @Remarks
                        FROM BOM 
                        WHERE FGINPART_NO = @FgInPartNo AND BOM_NO = @BomNo";

                            using (SqlCommand cmd = new SqlCommand(backupQuery, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@FgInPartNo", fgInPartNo);
                                cmd.Parameters.AddWithValue("@BomNo", bomNo);
                                cmd.Parameters.AddWithValue("@Remarks", remarks);
                                cmd.Parameters.AddWithValue("@DeletedBy", Session["UserID"]?.ToString() ?? "Unknown"); // adjust as needed
                                cmd.ExecuteNonQuery();
                            }

                            // 3. Delete from original table
                            string deleteQuery = "DELETE FROM BOM WHERE FGINPART_NO = @FgInPartNo AND BOM_NO = @BomNo";
                            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@FgInPartNo", fgInPartNo);
                                cmd.Parameters.AddWithValue("@BomNo", bomNo);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                ShowAlert("BOM deleted successfully and backed up.");
                DetailGrid();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                ShowAlert("Error during deletion: " + ex.Message);
            }
        }

        private void ShowAlert(string message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", $"alert('{message}');", true);
        }
        protected void ViewPrevious_Command(object sender, CommandEventArgs e)
        {
            string fgInPartNo = e.CommandArgument.ToString();

            DataTable previousData = GetPreviousBomDetails(fgInPartNo);

            if (previousData == null || previousData.Rows.Count == 0)
            {
                ShowAlert("No previous/deleted versions found for this FG Part.");
                return;
            }

            // Same Excel generation logic as Download_Command, but from backup table
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Previous BOM Versions");

                // Headers (same as before + extra columns if needed)
                ws.Cells[1, 1].Value = "S.No";
                ws.Cells[1, 2].Value = "BOM No";
                ws.Cells[1, 3].Value = "Process";
                ws.Cells[1, 4].Value = "FG Part No";
                ws.Cells[1, 5].Value = "FG Part Name";
                ws.Cells[1, 6].Value = "Inpart No";
                ws.Cells[1, 7].Value = "Inpart Name";
                ws.Cells[1, 8].Value = "Usage";
                ws.Cells[1, 9].Value = "FG QC";
                ws.Cells[1, 10].Value = "Bom Value";
                ws.Cells[1, 11].Value = "Created On";      // ← NEW
                ws.Cells[1, 12].Value = "Deleted On";
                ws.Cells[1, 13].Value = "Deleted Remarks";

                // Format headers...
                using (var range = ws.Cells[1, 1, 1, 12])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                int rowIndex = 2;
                foreach (DataRow row in previousData.Rows)
                {
                    ws.Cells[rowIndex, 1].Value = rowIndex - 1;
                    ws.Cells[rowIndex, 2].Value = row["BOM_NO"];
                    ws.Cells[rowIndex, 3].Value = row["PROCESS"];
                    ws.Cells[rowIndex, 4].Value = row["FGINPART_NO"];
                    ws.Cells[rowIndex, 5].Value = row["FGINPART_NAME"];
                    ws.Cells[rowIndex, 6].Value = row["INPART_NO"];
                    ws.Cells[rowIndex, 7].Value = row["INPART_NAME"];
                    ws.Cells[rowIndex, 8].Value = row["USAGE"];
                    ws.Cells[rowIndex, 9].Value = Convert.ToInt32(row["FGQC"]) == 1 ? "Active" : "Inactive";
                    ws.Cells[rowIndex, 10].Value = row["BOM_VALUE"];
                    ws.Cells[rowIndex, 11].Value = row["CREATED_ON"];    // ← NEW
                    ws.Cells[rowIndex, 12].Value = row["DELETED_ON"];
                    ws.Cells[rowIndex, 13].Value = row["DELETED_REMARKS"];
                    rowIndex++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                string fileName = $"Previous_BOM_{fgInPartNo}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                var excelData = package.GetAsByteArray();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
                Response.BinaryWrite(excelData);
                Response.Flush();
                Response.End();
            }
        }

        private DataTable GetPreviousBomDetails(string fgInPartNo)
        {
            string query = "SELECT * FROM BOM_BACKUP WHERE FGINPART_NO = @FgInPartNo ORDER BY DELETED_ON DESC";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FgInPartNo", fgInPartNo);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }


        protected void btnDownloadAllBOM_Click(object sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (ExcelPackage package = new ExcelPackage())
            {
                DataTable allData = GetAllBomDetails();

                var ws = package.Workbook.Worksheets.Add("All BOM Details");

                ws.Cells["A1"].LoadFromDataTable(allData, true);

                using (var range = ws.Cells[1, 1, 1, allData.Columns.Count])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                string fileName = $"ALL_BOM_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
                Response.BinaryWrite(package.GetAsByteArray());
                Response.End();
            }
        }
        private DataTable GetAllBomDetails()
        {
            //    string query = @"
            //SELECT 
            //    BOM_NO,
            //    PROCESS,
            //    FGINPART_NO,
            //    FGINPART_NAME,
            //    INPART_NO,
            //    INPART_NAME,
            //    USAGE,
            //    FGQC,
            //    BOM_VALUE,
            //    USER_STAMP,
            //    TIME_STAMP
            //FROM BOM
            //ORDER BY BOM_NO, ID";

            string query = @"
    SELECT
        B.BOM_NO,
        B.PROCESS,
        B.FGINPART_NO,
        B.FGINPART_NAME,
        B.INPART_NO,
        B.INPART_NAME,
        B.USAGE,
        B.FGQC,

        CAST(
            TRY_CONVERT(DECIMAL(18,6), P.BASIC) *
            TRY_CONVERT(DECIMAL(18,6), B.USAGE)
            AS DECIMAL(18,6)
        ) AS BOM_VALUE,

        B.USER_STAMP,
        B.TIME_STAMP

    FROM BOM B

    LEFT JOIN PART_MASTER P
        ON P.PART_NO = B.INPART_NO

    ORDER BY B.BOM_NO, B.ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        private decimal CalculateBOMValue(
    SqlConnection conn,
    SqlTransaction transaction,
    string partNo,
    string usage)
        {
            if (!decimal.TryParse(
                usage,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal usageValue))
            {
                throw new Exception("Invalid BOM Usage.");
            }

            string query = @"
        SELECT TOP 1
            TRY_CONVERT(DECIMAL(18,6), BASIC)
        FROM PART_MASTER
        WHERE PART_NO = @PartNo";

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    throw new Exception(
                        "Basic Rate not found for Part No: " + partNo);
                }

                decimal basicRate = Convert.ToDecimal(result);

                return basicRate * usageValue;
            }
        }


        public static object GetBomView(string fgPartNo, string bomNo)
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["id"] == null)
                return new { success = false, sessionExpired = true, message = "Session expired. Please login again." };

            if (string.IsNullOrWhiteSpace(fgPartNo) || string.IsNullOrWhiteSpace(bomNo))
                return new { success = false, message = "Invalid BOM details." };

            try
            {
                const string sql = @"
            SELECT B.BOM_NO, B.PROCESS, B.FGINPART_NO, B.FGINPART_NAME,
                   B.INPART_NO, B.INPART_NAME, B.USAGE, B.FGQC, B.USER_STAMP,
                   CAST(TRY_CONVERT(DECIMAL(18,6), P.BASIC) *
                        TRY_CONVERT(DECIMAL(18,6), B.USAGE) AS DECIMAL(18,6)) AS BOM_VALUE
            FROM BOM B
            LEFT JOIN PART_MASTER P ON P.PART_NO = B.INPART_NO
            WHERE B.FGINPART_NO = @Fg AND B.BOM_NO = @Bom
            ORDER BY B.ID";

                string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                var items = new List<object>();
                string pBom = "", pFgNo = "", pFgName = "", pProcess = "", pUser = "", pFgqc = "Inactive";
                bool first = true;

                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Fg", fgPartNo);
                    cmd.Parameters.AddWithValue("@Bom", bomNo);
                    conn.Open();

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            if (first)
                            {
                                pBom = Convert.ToString(r["BOM_NO"]);
                                pFgNo = Convert.ToString(r["FGINPART_NO"]);
                                pFgName = Convert.ToString(r["FGINPART_NAME"]);
                                pProcess = Convert.ToString(r["PROCESS"]);
                                pUser = Convert.ToString(r["USER_STAMP"]);
                                pFgqc = (r["FGQC"] != DBNull.Value && Convert.ToInt32(r["FGQC"]) == 1)
                                            ? "Active" : "Inactive";
                                first = false;
                            }

                            items.Add(new
                            {
                                partNo = Convert.ToString(r["INPART_NO"]),
                                partName = Convert.ToString(r["INPART_NAME"]),
                                usage = Convert.ToString(r["USAGE"]),
                                bomValue = r["BOM_VALUE"] == DBNull.Value ? "" : Convert.ToString(r["BOM_VALUE"])
                            });
                        }
                    }
                }

                if (items.Count == 0)
                    return new { success = false, message = "No BOM records found." };

                return new
                {
                    success = true,
                    bomNo = pBom,
                    fgPartNo = pFgNo,
                    fgPartName = pFgName,
                    process = pProcess,
                    fgqc = pFgqc,
                    createdBy = pUser,
                    items = items
                };
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                return new { success = false, message = "Unable to load BOM details. Please try again." };
            }
        }

        private void WriteJson(object obj)
        {
            Response.Clear();
            Response.ContentType = "application/json";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Write(new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(obj));
            Response.End();
        }

    }
}