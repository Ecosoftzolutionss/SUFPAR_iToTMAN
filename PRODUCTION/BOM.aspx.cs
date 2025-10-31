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
                Response.Redirect("~/Login.aspx");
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

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }

            }
            lbalert.Visible = false;
            btn_SaveTransport.Visible = false;
            btn_clear.Visible = false;

            DetailGrid();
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

        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"
    SELECT BOM_NO,
           MAX(PROCESS) AS PROCESS,
           MAX(FGINPART_NO) AS FGINPART_NO,
           MAX(FGINPART_NAME) AS FGINPART_NAME,
           MAX(INPART_NO) AS INPART_NO,
           MAX(INPART_NAME) AS INPART_NAME,
           MAX(INPUT_TYPE) AS INPUT_TYPE,
           MAX(USAGE) AS USAGE,
           MAX(CAVITY) AS CAVITY,
           MAX(OUTPUT_TYPE) AS OUTPUT_TYPE,
           MAX(OUTPART_NO) AS OUTPART_NO,
           MAX(OUTPART_NAME) AS OUTPART_NAME,
           MAX(STATUS) AS STATUS,
           MAX(USER_STAMP) AS USER_STAMP,
           MAX(TIME_STAMP) AS TIME_STAMP
    FROM BOM
    GROUP BY BOM_NO
    ORDER BY MAX(ID) DESC", con);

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
        public void fgpart()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(PART_NO + ' | ' + PART_NAME) as PART_ID from PART_MASTER WHERE type = 'FINISHED GOODS' OR type = 'SUB-FG'", con);
            // table name   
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
            
            if (dt1.Rows.Count == 0)
            {
                dt1 = CreateDataTable();
            }


            string partno = ddlpartno.SelectedItem.Text;
            string usage = txtusage.Text;

            String[] str = ddlpartno.SelectedItem.ToString().Split('|');
            string partno1 = str[0].Trim(); //company id
            string partname = str[1].Trim(); //name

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
            dt1.Rows.Add(dr1);

            // Save the updated DataTables and rebind the GridViews
            ViewState["GridData1"] = dt1;
            BindGrid1(dt1);

            ddlfgpartno.Enabled = false;
            ddlpartno.SelectedIndex = -1;
            txtusage.Text = "";
            btn_SaveTransport.Visible = true;
            btn_clear.Visible = true;
        }
        public class GridData
        {
            //public string InputType { get; set; }
            public string InputName { get; set; }
            public string Usage { get; set; }
            public string InputPart { get; set; }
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
                };
                GridDataList.Add(data);
                // Check if the row is not being deleted
                //if (!((TextBox)row.FindControl("txtiptype")).Text.Equals("deleted"))
                //{
                //    var dat = new GridData
                //    {
                //        //InputType = ((TextBox)row.FindControl("txtiptype")).Text,
                //        InputPart = ((TextBox)row.FindControl("txtippart")).Text,
                //        InputName = ((TextBox)row.FindControl("txtipname")).Text,
                //        Usage = ((TextBox)row.FindControl("txtusage")).Text,
                //    };
                //    GridDataList.Add(dat);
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

            //Validationtextox();
            //if (lbalert.Visible)
            //{
            //    return;
            //}
            var GridData = GetGridData();

            string intype = "";
            string inpart = "";
            string inname = "";
            string usage = "";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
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

                            //if (inpart  == oppart)
                            //{
                            //    lbalert.Visible = true;
                            //    lbalert.Text = "Input Part And Output Part Should Not Be Same ";
                            //    btn_SaveTransport.Visible = true;
                            //    btn_clear.Visible = true;
                            //    return;
                            //}

                            string query1 = "INSERT INTO BOM (BOM_NO,FGINPART_NO,FGINPART_NAME,PROCESS,INPART_NO,INPART_NAME,USAGE,USER_STAMP,TIME_STAMP) VALUES (@BOMNumber, @FGPart, @FGName, @Process, @InpartNo, @InpartName, @Usage, @Userstamp, @Timestamp)";
                           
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
                                cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                cmd1.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        ddlfgpartno.SelectedIndex = 0;
                        ddlprocess.SelectedIndex = 0;

                        ddlpartno.SelectedIndex = 0;
                        txtusage.Text = "";

                        ClearGrids();
                        DetailGrid();
                        lbalert.Visible = true;
                        lbalert.Text = Alerts.Saved;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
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

                    // Format headers
                    using (var range = ws.Cells[1, 1, 1, 8])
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

        private DataTable GetBomDetails(string fgInPartNo,string bom)
        {
            // Example database query to fetch BOM details
            string query = "SELECT * FROM BOM WHERE FGINPART_NO = @FgInPartNo and BOM_NO =@bomno ";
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

        //protected void Download_Command(object sender, CommandEventArgs e)
        //{
        //    try
        //    {
        //        string fgInPartNo = e.CommandArgument.ToString();
        //        string fileName = "PartDetails_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

        //        // Set license context
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //        using (ExcelPackage package = new ExcelPackage())
        //        {
        //            // Add a worksheet
        //            var ws = package.Workbook.Worksheets.Add("PartDetails");

        //            // Set headers
        //            ws.Cells["A1"].Value = "BOM NO";
        //            ws.Cells["B1"].Value = "PROCESS";
        //            ws.Cells["C1"].Value = "FGINPART NO";
        //            ws.Cells["D1"].Value = "FGINPART NAME";
        //            ws.Cells["E1"].Value = "INPART NO";
        //            ws.Cells["F1"].Value = "INPART NAME";
        //            ws.Cells["G1"].Value = "INPUT TYPE";
        //            ws.Cells["H1"].Value = "USAGE";
        //            ws.Cells["I1"].Value = "CAVITY";
        //            ws.Cells["J1"].Value = "OUTPUT TYPE";
        //            ws.Cells["K1"].Value = "OUPART NO";
        //            ws.Cells["L1"].Value = "OUPART NAME";

        //            // Format headers
        //            ws.Cells["A1:L1"].Style.Font.Bold = true;
        //            ws.Cells["A1:L1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //            ws.Cells["A1:L1"].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //            // Fetch the row data (this should be based on your data source)
        //            var rowData = GetRowData(fgInPartNo); // Custom function to fetch data for the selected row

        //            // Populate data into the worksheet
        //            if (rowData != null)
        //            {
        //                ws.Cells["A2"].Value = rowData.BomNo;
        //                ws.Cells["B2"].Value = rowData.Process;
        //                ws.Cells["C2"].Value = rowData.FgInPartNo;
        //                ws.Cells["D2"].Value = rowData.FgInPartName;
        //                ws.Cells["E2"].Value = rowData.InPartNo;
        //                ws.Cells["F2"].Value = rowData.InPartName;
        //                ws.Cells["G2"].Value = rowData.InputType;
        //                ws.Cells["H2"].Value = rowData.Usage;
        //                ws.Cells["I2"].Value = rowData.Cavity;
        //                ws.Cells["J2"].Value = rowData.OutputType;
        //                ws.Cells["K2"].Value = rowData.OuPartNo;
        //                ws.Cells["L2"].Value = rowData.OuPartName;
        //            }

        //            // Prepare the response for download
        //            var excelData = package.GetAsByteArray();
        //            Response.Clear();
        //            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
        //            Response.BinaryWrite(excelData);
        //            HttpContext.Current.ApplicationInstance.CompleteRequest();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception
        //        Utilities.LogErrors(ex);
        //    }
        //}

        //// Sample method to fetch row data based on the primary key
        //private PartDetails GetRowData(string fgInPartNo)
        //{
        //    PartDetails partDetails = null;


        //    // Define the query
        //    string query = "SELECT BOM_NO, PROCESS, FGINPART_NO, FGINPART_NAME, INPART_NO, INPART_NAME, " +
        //                   "INPUT_TYPE, USAGE, CAVITY, OUTPUT_TYPE, OUPART_NO, OUPART_NAME " +
        //                   "FROM BOM WHERE FGINPART_NO = @FGINPART_NO";

        //    using (SqlConnection connection = new SqlConnection(connectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.Parameters.AddWithValue("@FGINPART_NO", fgInPartNo);

        //            connection.Open();

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    partDetails = new PartDetails
        //                    {
        //                        BomNo = reader["BOM_NO"].ToString(),
        //                        Process = reader["PROCESS"].ToString(),
        //                        FgInPartNo = reader["FGINPART_NO"].ToString(),
        //                        FgInPartName = reader["FGINPART_NAME"].ToString(),
        //                        InPartNo = reader["INPART_NO"].ToString(),
        //                        InPartName = reader["INPART_NAME"].ToString(),
        //                        InputType = reader["INPUT_TYPE"].ToString(),
        //                        Usage = reader["USAGE"].ToString(),
        //                        Cavity = reader["CAVITY"].ToString(),
        //                        OutputType = reader["OUTPUT_TYPE"].ToString(),
        //                        OuPartNo = reader["OUPART_NO"].ToString(),
        //                        OuPartName = reader["OUPART_NAME"].ToString()
        //                    };
        //                }
        //            }
        //        }
        //    }

        //    return partDetails;
        //}

        // Define a PartDetails class to represent the row data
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
    }
}