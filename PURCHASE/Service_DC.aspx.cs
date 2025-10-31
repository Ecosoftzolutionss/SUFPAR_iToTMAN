using HSMI_E2MS;
using Microsoft.Ajax.Utilities;
using Microsoft.Data.SqlClient.DataClassification;
using Microsoft.Reporting.WebForms;
using Org.BouncyCastle.Asn1.Cmp;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using System.Xml.Linq;
using static IERP.PURCHASEREQ;
using static System.Runtime.CompilerServices.RuntimeHelpers;



namespace IERP
{
    public partial class Service_DC : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        public string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        private System.Data.DataSet DsReport;
        private object SqlServerTypes;
        private string barcode_value;
        private Bitmap barcodeInBitmap;


        LocalReport viewer = new LocalReport();

        public byte[] barcodeInBytes;

        protected void Page_Load(object sender, EventArgs e)
        {
            //savePrint.Visible = false;
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();

            if (!Page.IsPostBack)
            {
                //string qry = "Select [PO_NO] From [PURCHASE_ORDER] Where [PO_TYPE]='RM'";
                //string qry = "SELECT DISTINCT [PO_NO]  FROM PURCHASE_ORDERDETAILS WHERE PO_TYPE = 'RM' AND EXISTS(SELECT 1 FROM PR WHERE (PR.PR_TYPE = 'JOBWORK' OR PR.PR_TYPE = 'SERVICE'))";

                //string qry = "SELECT[PO_NO]  FROM PURCHASE_ORDER WHERE PO_TYPE = 'RM' AND(PR_TYPE = 'JOB WORK' OR PR_TYPE = 'SERVICE' OR PR_TYPE = 'JOBWORK')";
                //              string qry = "SELECT [PO_NO] FROM PURCHASE_ORDER " +
                //"WHERE PO_TYPE = 'RM' " +
                //"AND (PR_TYPE = 'JOB WORK' OR PR_TYPE = 'SERVICE' OR PR_TYPE = 'JOBWORK') " +
                //$"AND PO_EXPIRYDATE >= '{DateTime.Now:yyyy-MM-dd}'";

                //SqlDataReader rdr = Utilities.executeQuery(qry);
                //if (rdr.HasRows)
                //{
                //    dd_ponumber.DataSource = rdr;
                //    dd_ponumber.DataTextField = "PO_NO";
                //    dd_ponumber.DataBind();
                //}
                //else
                //{

                //}
                company();
                DataTable dt = new DataTable();
                dt.Columns.Add("INPUT_PART_NO");
                dt.Columns.Add("WEIGHT");

                ViewState["Data"] = dt;
                BindGridView();
                ddlinput();
            }

            GridRefresh();
            lblValidationMessage.Visible = false;
            lbladd.Visible = false;

            Save.Enabled = true;
        }
        public void GetRecordCountAndUpdateLabel(string poNo)
        {
            // SQL query to get the count of records
            string query = "SELECT COUNT(*) as rows FROM SERVICEDC_INPUTPART WHERE PO_NO = @PONo";

            int recordCount = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Add the parameter for PO_NO
                    cmd.Parameters.AddWithValue("@PONo", poNo);

                    try
                    {
                        con.Open();
                        // Execute the query and get the result
                        recordCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        // Handle any exceptions (like connection issues or SQL errors)
                        Console.WriteLine("Error: " + ex.Message);
                        lblRecordCount.Text = "Error: " + ex.Message;  // Update label with error
                        return;
                    }
                }
            }

            // Update the label with the record count
            lblRecordCount.Text = "Record Count: " + recordCount.ToString();
            con.Close();
        }

        public void company()
        {
            string query = "SELECT DISTINCT COMP_ID, COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "COMP_ID + ' | ' + COMP_NAME");

                    // Bind the concatenated string to the DropDownList
                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlcomidname.DataValueField = "COMP_ID";    // Use PART_ID as the value for each item in the dropdown
                    ddlcomidname.DataBind();

                    // Insert a default "Select" option at the top of the dropdown
                    ddlcomidname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Company", ""));

                    dd_ponumber.Items.Clear();
                    dd_ponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        protected void ddlcomidname_SelectedIndexChanged(object sender, EventArgs e)
        {
            string compId = ddlcomidname.SelectedValue;

            if (!string.IsNullOrEmpty(compId))
            {
                LoadPONumbers(compId);

            }
            else
            {
                //dd_ponumber.Items.Clear();
                //dd_ponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));
                //LoadCompanyName(compId);

            }
        }
        public void LoadPONumbers(string compId)
        {
            //            string query = "SELECT [PO_NO] FROM PURCHASE_ORDER " +
            //"WHERE PO_TYPE = 'VENDOR' " +
            //"AND (PR_TYPE = 'JOB WORK' OR PR_TYPE = 'SERVICE' OR PR_TYPE = 'JOBWORK') " +
            //$"AND PO_EXPIRYDATE > '{DateTime.Now:yyyy-MM-dd} '";
            string qry = "SELECT [PO_NO] FROM PURCHASE_ORDER " +
"WHERE PO_TYPE = 'RM' " +
"AND (PR_TYPE = 'JOB WORK' OR PR_TYPE = 'SERVICE' OR PR_TYPE = 'JOBWORK') " +
$"AND PO_EXPIRYDATE >= '{DateTime.Now:yyyy-MM-dd}'"+
                           "AND [PO_COMPANYID] = @COMP_ID " +
                           "AND PO_NO IS NOT NULL";

            //string query = "SELECT [PO_NO] FROM PURCHASE_ORDER " +
            //   "WHERE PO_TYPE = 'VENDOR' " +
            //  "AND (PR_TYPE = 'JOB WORK' OR PR_TYPE = 'SERVICE' OR PR_TYPE = 'JOBWORK') " +
            //   $"AND PO_EXPIRYDATE > '{DateTime.Now:yyyy-MM-dd}' " +
            //   "AND [PO_COMPANYID] = @COMP_ID " +
            //   "AND PO_NO IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(qry, con))
            {
                cmd.Parameters.AddWithValue("@COMP_ID", compId);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    if (dt.Rows.Count > 0)
                    {
                        dd_ponumber.Visible = true;
                        dd_ponumber.DataSource = dt;
                        dd_ponumber.DataTextField = "PO_NO";
                        dd_ponumber.DataValueField = "PO_NO";
                        dd_ponumber.DataBind();
                        //LoadCompanyName(compId);
                        //dd_ponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO Number", ""));

                        lbl_dcerror.Visible = false; // Hide alert if shown previously
                        compname.Text = "";
                    }
                    else
                    {
                        //txtponumber.Items.Clear(); // Clear any previous data


                        lbl_dcerror.Visible = true;
                        lbl_dcerror.Text = "No Records Found";
                        dd_ponumber.Items.Clear();
                        dd_ponumber.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select PO NO", ""));
                        compname.Text = "";
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        public void LoadCompanyName(string compId)
        {
            string query = "SELECT COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID = @COMP_ID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@COMP_ID", compId);

                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        compname.Text = result.ToString();
                    }
                    else
                    {
                        compname.Text = "Company name not found.";
                    }
                }
                catch (Exception ex)
                {
                    compname.Text = "Error: " + ex.Message;
                }
                finally
                {
                    con.Close();
                }
            }
        }

        public void ddlinput()
        {
          
            try
            {
                string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as PART_ID FROM STORE_TRANSACTION";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        dd_inputPartNo.DataSource = rdr;
                        dd_inputPartNo.DataTextField = "PART_ID";
                        dd_inputPartNo.DataValueField = "PART_ID";
                        dd_inputPartNo.DataBind();
                        rdr.Close();
                    }
                }
                dd_inputPartNo.Items.Insert(0, new ListItem("Select Part No", ""));
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
            //}
        }

        protected void dd_ponumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            string pono = dd_ponumber.SelectedValue;
            GetRecordCountAndUpdateLabel(pono);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query4 = "SELECT PO_COMPANYID, PO_COMPANYNAME FROM PURCHASE_ORDER WHERE PO_NO = @PONo";
                using (SqlCommand cmd4 = new SqlCommand(query4, con))
                {
                    cmd4.Parameters.AddWithValue("@PONo", pono);
                    //con.Open();
                    SqlDataReader rdr4 = cmd4.ExecuteReader();

                    while (rdr4.Read())
                    {
                        compname.Text = rdr4["PO_COMPANYID"].ToString() + "||" + rdr4["PO_COMPANYNAME"].ToString();
                        //compname.Text = comname;
                    }
                    rdr4.Close();
                }
                con.Close();
            }
            if (pono != "0")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Select [PO_NO], PR_NO, PO_PART_NO, PO_PART_NAME, PR_TYPE, PO_UOM, PO_HSNCODE, PO_QTY, PO_QTY,PO_BALQTY, PO_RATE, PO_SGST_PER, PO_CGST_PER, PO_IGST_PER From [PURCHASE_ORDERDETAILS]  Where [PO_NO] ='" + pono + "' ", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                System.Data.DataSet ds = new System.Data.DataSet();
                da.Fill(ds);
                con.Close();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Gridpop.DataSource = ds;
                    Gridpop.DataBind();
                    Gridpop.Visible = true;
                    savePrint.Visible = true;
                    Preview.Visible = true;
                }
                else
                {
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    Gridpop.DataSource = ds;
                    Gridpop.DataBind();
                    int columncount = Gridpop.Rows[0].Cells.Count;
                    Gridpop.Rows[0].Cells.Clear();
                    Gridpop.Rows[0].Cells.Add(new TableCell());
                    Gridpop.Rows[0].Cells[0].ColumnSpan = columncount;
                    Gridpop.Rows[0].Cells[0].Text = "No Records Found";
                }
            }
        }
        private void GridRefresh()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select TOP 100  d.[DC_NO], d.[PO_NO], d.[PR_NO], d.[PO_TYPE], d.[PR_TYPE] , d.[COMPANY_ID],d.[NET_AMT], p.[PO_COMPANYNAME]  From [DC] as d INNER JOIN [PURCHASE_ORDER] as p ON p.[PO_NO] =  d.[PO_NO] where d.[STATUS] ='SERVICE DC' ORDER BY d.[ID] DESC", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GridViewDisplay.DataSource = ds;
                GridViewDisplay.DataBind();
                GridViewDisplay.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridViewDisplay.DataSource = ds;
                GridViewDisplay.DataBind();
                int columncount = GridViewDisplay.Rows[0].Cells.Count;
                GridViewDisplay.Rows[0].Cells.Clear();
                GridViewDisplay.Rows[0].Cells.Add(new TableCell());
                GridViewDisplay.Rows[0].Cells[0].ColumnSpan = columncount;
                GridViewDisplay.Rows[0].Cells[0].Text = "No Records Found";
            }
            GridViewDisplay.UseAccessibleHeader = true;
            GridViewDisplay.HeaderRow.TableSection = TableRowSection.TableHeader;
            return;
        }



        protected void Save_Click(object sender, EventArgs e)
        {
            
            try
            {
                string pono = txtpono.Text.Trim();

                // First check if both grids have no data or no valid rows
                bool isGrid2Empty = true;
                bool isGrid4Empty = true;

                // Check GridView2
                foreach (GridViewRow row in GridView2.Rows)
                {
                    // TextBox txtBatch = row.FindControl("txtbatch") as TextBox;
                    System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;

                    if (txtBatch != null && !string.IsNullOrWhiteSpace(txtBatch.Text))
                    {
                        isGrid2Empty = false;
                        break;
                    }
                }

                // Check GridView4
                foreach (GridViewRow row in GridView4.Rows)
                {
                    System.Web.UI.WebControls.TextBox txtinputpartno1 = row.FindControl("txtinputpartno1") as System.Web.UI.WebControls.TextBox;
                    if (txtinputpartno1 != null && !string.IsNullOrWhiteSpace(txtinputpartno1.Text))
                    {
                        isGrid4Empty = false;
                        break;
                    }
                }
                if (isGrid2Empty && isGrid4Empty)
                {
                    lbladd.Visible = true;
                    lbladd.Text = "No data found to save!";
                    lbladd.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                    return;
                }
                GetRecordCountAndUpdateLabel(pono);


                // Decide which grid to use based on batch textbox presence
                bool hasBatch = false;

               
                foreach (GridViewRow row in GridView2.Rows)
                {
                    System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;
                    if (txtBatch != null && !string.IsNullOrWhiteSpace(txtBatch.Text))
                    {
                        hasBatch = true;
                        break;
                    }
                }


                if (hasBatch)
                {
                    bool hasError = false;
                    List<string> skipped = new List<string>();
                    List<GridViewRow> allRows = new List<GridViewRow>();
                    List<(GridViewRow row, decimal totalWeight, decimal totalKg)> validatedRows = new List<(GridViewRow, decimal, decimal)>();

                    string mainPartNo = txtPartNo.Text.Trim(); // You want to use this for DB check
                    string PONo = txtpono.Text.Trim();

                    foreach (GridViewRow row in GridView2.Rows)
                    {
                      
                        System.Web.UI.WebControls.TextBox txtInputPartNo = row.FindControl("txtinputpartno") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtPartName = row.FindControl("txtpartname") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyEn = row.FindControl("txtqtyen") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyKgEn = row.FindControl("txtqtykgen") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;

                        string _sinputpartno = txtInputPartNo?.Text.Trim() ?? "";
                        string _sweighten = txtQtyEn?.Text.Trim() ?? "0";
                        string _sweightkgen = txtQtyKgEn?.Text.Trim() ?? "0";
                        string batch = txtBatch?.Text.Trim() ?? "";

                        decimal qtyEn = Convert.ToDecimal(_sweighten);
                        decimal qtyKgEn = Convert.ToDecimal(_sweightkgen);

                        if (!string.IsNullOrEmpty(batch))
                        {
                            allRows.Add(row); // Save for later insert if valid

                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                con.Open();

                                // 🔴 Check if batch already exists
                                string batchQry = "SELECT COUNT(*) FROM SERVICEDC_INPUTPART WHERE BATCH_NO = @BatchNo";
                                using (SqlCommand cmd = new SqlCommand(batchQry, con))
                                {
                                    cmd.Parameters.AddWithValue("@BatchNo", batch);
                                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                                    if (count > 0)
                                    {
                                        skipped.Add($"Batch No '{batch}' already exists.");
                                        hasError = true;
                                        continue;
                                    }
                                }

                                string query = "SELECT WEIGHT, ATTR1 FROM SERVICEDC_INPUTPART WHERE INPUT_PARTNO = @PartNo AND PO_NO = @PONo AND BATCH_NO = @BATCH_NO";

                                decimal weight = 0;
                                decimal attr1 = 0;

                                using (SqlCommand cmd = new SqlCommand(query, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", _sinputpartno);
                                    cmd.Parameters.AddWithValue("@PONo", PONo);
                                    cmd.Parameters.AddWithValue("@BATCH_NO", batch);
                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            // Data found — convert values
                                            weight = reader["WEIGHT"] != DBNull.Value ? Convert.ToDecimal(reader["WEIGHT"]) : 0;
                                            attr1 = reader["ATTR1"] != DBNull.Value ? Convert.ToDecimal(reader["ATTR1"]) : 0;
                                        }

                                    }
                                }

                                // 🔴 3. Get stock and compare
                                decimal stockQty = 0, stockQtyKg = 0;
                                string stockQry = "SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(stockQry, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", _sinputpartno);
                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            stockQty = reader["QTY"] != DBNull.Value ? Convert.ToDecimal(reader["QTY"]) : 0;
                                            stockQtyKg = reader["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(reader["QTY_KG"]) : 0;
                                        }
                                    }
                                }

                                decimal totalWeight = weight + qtyEn;
                                decimal totalKg = attr1 + qtyKgEn;

                                if (totalWeight > stockQty)
                                {
                                    lbladd.Visible = true;
                                    lbladd.ForeColor = System.Drawing.Color.Red;
                                    lbladd.Text = $"Validation Failed:<br/>Part No '{_sinputpartno}': Total Qty {totalWeight} exceeds Stock Qty {stockQty}";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                    return; // ❌ Stop loop right here
                                }

                                if (stockQtyKg > 0 && totalKg > stockQtyKg)
                                {
                                    lbladd.Visible = true;
                                    lbladd.ForeColor = System.Drawing.Color.Red;
                                    lbladd.Text = $"Validation Failed:<br/>Part No '{_sinputpartno}': Total Kg {totalKg} exceeds Stock Kg {stockQtyKg}";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                    return; // ❌ Stop loop right here
                                }

                                // ✅ Passed validation — store for later insert
                                validatedRows.Add((row, totalWeight, totalKg));

                            }
                        }

                    }

                    if (skipped.Count > 0)
                    {
                        lbladd.Visible = true;
                        lbladd.ForeColor = System.Drawing.Color.Red;
                        lbladd.Text = "Already existing rows found:<br/>" + string.Join("<br/>", skipped);
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                        return;
                    }
                    // 🔴 If any error found, stop and show message
                    if (hasError)
                    {
                        lbladd.Visible = true;
                        lbladd.ForeColor = System.Drawing.Color.Red;
                        lbladd.Text = "Validation Failed:<br/>" + string.Join("<br/>", skipped);
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                        return;
                    }

                    List<string> inserted = new List<string>();
                    foreach (var item in validatedRows)
                    {
                        GridViewRow row = item.row;
                        decimal totalWeight = item.totalWeight;
                        decimal totalKg = item.totalKg;

                        System.Web.UI.WebControls.TextBox txtInputPartNo = row.FindControl("txtinputpartno") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtPartName = row.FindControl("txtpartname") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyEn = row.FindControl("txtqtyen") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyKgEn = row.FindControl("txtqtykgen") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;

                        string _sinputpartno = txtInputPartNo?.Text.Trim() ?? "";
                        string _sweighten = txtQtyEn?.Text.Trim() ?? "";
                        string _sweightkgen = txtQtyKgEn?.Text.Trim() ?? "";
                        string batch = txtBatch?.Text.Trim() ?? "";

                        // Your original insert query style (concatenated string)
                        string qry = "Insert into [SERVICEDC_INPUTPART] ([PO_NO],[PR_NO],[PART_NO],[INPUT_PARTNO],[WEIGHT],[RATE],[SGST_PER],[CGST_PER],[IGST_PER],BATCH_NO,ATTR1) " +
                                     "Values ('" + txtpono.Text.Trim() + "','" + txtprno.Text.Trim() + "','" + mainPartNo + "','" + _sinputpartno + "','" + totalWeight + "','" + txtrate.Text.Trim() + "','" + txtsgstPer.Text.Trim() + "','" + txtcgstPer.Text.Trim() + "','" + txtigstPer.Text.Trim() + "','" + batch + "','" + totalKg + "')";

                        // Use your own method to execute this insert (assuming Utilities.executeNonQuery(string))
                        bool insertSuccess = Utilities.executeNonQuery(qry);
                        if (insertSuccess)
                        {
                            inserted.Add($"Inserted Batch: {batch}");
                        }
                    }

                    lbladd.Visible = true;
                    lbladd.ForeColor = System.Drawing.Color.Black;
                    lbladd.Text = "Inserted:<br/>" + string.Join("<br/>", inserted);
                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);

                    // Clear GridView
                    Session.Remove("GridView2Data");
                    GridView2.DataSource = null;
                    GridView2.DataBind();
                   
                }
                else
                {
                    bool hasError = false;
                    List<string> skipped = new List<string>();
                    List<GridViewRow> allRows = new List<GridViewRow>();
                    List<(GridViewRow row, decimal totalWeight, decimal totalKg)> validatedRows = new List<(GridViewRow, decimal, decimal)>();
                    HashSet<string> partNumbers = new HashSet<string>();
                    // --- GridView4 Insertion ---
                    foreach (GridViewRow row in GridView4.Rows)
                    {
                      
                        System.Web.UI.WebControls.TextBox txtInputPartNo = row.FindControl("txtinputpartno1") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtPartName = row.FindControl("txtpartname1") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyEn = row.FindControl("txtqtyen1") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyKgEn = row.FindControl("txtqtykgen1") as System.Web.UI.WebControls.TextBox;
                        //System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;

                        string _sinputpartno = txtInputPartNo?.Text.Trim() ?? "";
                        string _sweighten = txtQtyEn?.Text.Trim() ?? "0";
                        string _sweightkgen = txtQtyKgEn?.Text.Trim() ?? "0";
                        //string batch = txtBatch?.Text.Trim() ?? "";

                        decimal qtyEn = Convert.ToDecimal(_sweighten);
                        decimal qtyKgEn = Convert.ToDecimal(_sweightkgen);

                        if (!string.IsNullOrEmpty(_sinputpartno))
                        {
                            if (partNumbers.Contains(_sinputpartno))
                            {
                                lbladd.Visible = true;
                                lbladd.ForeColor = System.Drawing.Color.Red;
                                lbladd.Text = $"Validation Failed:<br/>Part No '{_sinputpartno}' is duplicated. Please delete the duplicate row.";
                                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                return; // ❌ Stop loop right here
                            }
                            else
                            {
                                partNumbers.Add(_sinputpartno); // Add to HashSet if not a duplicate
                            }
                            allRows.Add(row); // Save for later insert if valid

                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                con.Open();



                                string query = "SELECT WEIGHT, ATTR1 FROM SERVICEDC_INPUTPART WHERE INPUT_PARTNO = @PartNo AND PO_NO = @PONo";

                                decimal weight = 0;
                                decimal attr1 = 0;

                                using (SqlCommand cmd = new SqlCommand(query, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", _sinputpartno);
                                    cmd.Parameters.AddWithValue("@PONo", pono);

                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            // Data found — convert values
                                            weight = reader["WEIGHT"] != DBNull.Value ? Convert.ToDecimal(reader["WEIGHT"]) : 0;
                                            attr1 = reader["ATTR1"] != DBNull.Value ? Convert.ToDecimal(reader["ATTR1"]) : 0;
                                        }

                                    }
                                }

                                // 🔴 3. Get stock and compare
                                decimal stockQty = 0, stockQtyKg = 0;
                                string stockQry = "SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(stockQry, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", _sinputpartno);
                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            stockQty = reader["QTY"] != DBNull.Value ? Convert.ToDecimal(reader["QTY"]) : 0;
                                            stockQtyKg = reader["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(reader["QTY_KG"]) : 0;
                                        }
                                    }
                                }

                                decimal totalWeight = weight + qtyEn;
                                decimal totalKg = attr1 + qtyKgEn;

                                if (totalWeight > stockQty)
                                {
                                    lbladd.Visible = true;
                                    lbladd.ForeColor = System.Drawing.Color.Red;
                                    lbladd.Text = $"Validation Failed:<br/>Part No '{_sinputpartno}': Total Qty {totalWeight} exceeds Stock Qty {stockQty}";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                    return; // ❌ Stop loop right here
                                }

                                if (stockQtyKg > 0 && totalKg > stockQtyKg)
                                {
                                    lbladd.Visible = true;
                                    lbladd.ForeColor = System.Drawing.Color.Red;
                                    lbladd.Text = $"Validation Failed:<br/>Part No '{_sinputpartno}': Total Kg {totalKg} exceeds Stock Kg {stockQtyKg}";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                    return; // ❌ Stop loop right here
                                }

                                // ✅ Passed validation — store for later insert
                                validatedRows.Add((row, totalWeight, totalKg));

                            }
                        }

                    }
                    if (hasError)
                    {
                        lbladd.Visible = true;
                        lbladd.ForeColor = System.Drawing.Color.Red;
                        lbladd.Text = "Validation Failed:<br/>" + string.Join("<br/>", skipped);
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                        return;
                    }
                    List<string> inserted = new List<string>();

                    // Ensure the connection string is valid (replace with your actual connection string)

                    foreach (var item in validatedRows)
                    {
                        GridViewRow row = item.row;
                        decimal totalWeight = item.totalWeight;
                        decimal totalKg = item.totalKg;

                        System.Web.UI.WebControls.TextBox txtInputPartNo = row.FindControl("txtinputpartno1") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtPartName = row.FindControl("txtpartname1") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyEn = row.FindControl("txtqtyen1") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtQtyKgEn = row.FindControl("txtqtykgen1") as System.Web.UI.WebControls.TextBox;

                        string _sinputpartno = txtInputPartNo?.Text.Trim() ?? "";
                        string _sweighten = txtQtyEn?.Text.Trim() ?? "";
                        string _sweightkgen = txtQtyKgEn?.Text.Trim() ?? "";

                        // Convert input quantities to decimal for comparison
                        decimal inputWeight = decimal.TryParse(_sweighten, out decimal w) ? w : 0;
                        decimal inputWeightKg = decimal.TryParse(_sweightkgen, out decimal wkg) ? wkg : 0;

                        // Open a new connection for this iteration
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            try
                            {
                                con.Open(); // Explicitly open the connection

                                // Get stock quantities
                                decimal stockQty = 0, stockQtyKg = 0;
                                string stockQry = "SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PartNo";
                                using (SqlCommand cmd = new SqlCommand(stockQry, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", _sinputpartno);
                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            stockQty = reader["QTY"] != DBNull.Value ? Convert.ToDecimal(reader["QTY"]) : 0;
                                            stockQtyKg = reader["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(reader["QTY_KG"]) : 0;
                                        }
                                    }
                                }

                                // Get sum of WEIGHT and ATTR1 from SERVICEDC_INPUTPART for the given INPUT_PARTNO
                                decimal existingWeight = 0, existingWeightKg = 0;
                                string sumQry = "SELECT SUM(CAST(WEIGHT AS DECIMAL(18,2))) AS TotalWeight, SUM(CAST(ATTR1 AS DECIMAL(18,2))) AS TotalWeightKg " +
                                                "FROM SERVICEDC_INPUTPART WHERE INPUT_PARTNO = @InputPartNo";
                                using (SqlCommand cmd = new SqlCommand(sumQry, con))
                                {
                                    cmd.Parameters.AddWithValue("@InputPartNo", _sinputpartno);
                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            existingWeight = reader["TotalWeight"] != DBNull.Value ? Convert.ToDecimal(reader["TotalWeight"]) : 0;
                                            existingWeightKg = reader["TotalWeightKg"] != DBNull.Value ? Convert.ToDecimal(reader["TotalWeightKg"]) : 0;
                                        }
                                    }
                                }

                                // Check if inserting the new values would exceed stock quantities
                                if ((existingWeight + inputWeight) > stockQty || (existingWeightKg + inputWeightKg) > stockQtyKg)
                                {
                                    lbladd.Visible = true;
                                    lbladd.Text = $"Cannot insert: Total weight ({existingWeight + inputWeight}) or weight in kg ({existingWeightKg + inputWeightKg}) exceeds stock quantities (QTY: {stockQty}, QTY_KG: {stockQtyKg}) for Part No: {_sinputpartno}.";
                                    lbladd.ForeColor = System.Drawing.Color.Red;
                                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                    return; // Exit if validation fails
                                }

                                // Proceed with the insert if the check passes
                                string qry = "INSERT INTO [SERVICEDC_INPUTPART] ([PO_NO], [PR_NO], [PART_NO], [INPUT_PARTNO], " +
                                             "[WEIGHT], [RATE], [SGST_PER], [CGST_PER], [IGST_PER], [ATTR1]) " +
                                             "VALUES (@PoNo, @PrNo, @PartNo, @InputPartNo, @Weight, @Rate, @SgstPer, @CgstPer, @IgstPer, @Attr1)";

                                using (SqlCommand cmd = new SqlCommand(qry, con))
                                {
                                    cmd.Parameters.AddWithValue("@PoNo", txtpono.Text.Trim());
                                    cmd.Parameters.AddWithValue("@PrNo", txtprno.Text.Trim());
                                    cmd.Parameters.AddWithValue("@PartNo", txtPartNo.Text.Trim());
                                    cmd.Parameters.AddWithValue("@InputPartNo", _sinputpartno);
                                    cmd.Parameters.AddWithValue("@Weight", _sweighten); // Using totalWeight from validatedRows
                                    cmd.Parameters.AddWithValue("@Rate", txtrate.Text.Trim());
                                    cmd.Parameters.AddWithValue("@SgstPer", txtsgstPer.Text.Trim());
                                    cmd.Parameters.AddWithValue("@CgstPer", txtcgstPer.Text.Trim());
                                    cmd.Parameters.AddWithValue("@IgstPer", txtigstPer.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Attr1", _sweightkgen); // Using totalKg from validatedRows

                                    bool servicedc_qry = cmd.ExecuteNonQuery() > 0;

                                    if (servicedc_qry)
                                    {
                                        lbladd.Visible = true;
                                        lbladd.Text = "Data inserted successfully!";
                                        lbladd.ForeColor = System.Drawing.Color.Green;
                                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                        inserted.Add(_sinputpartno);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                lbladd.Visible = true;
                                lbladd.Text = $"Error: {ex.Message}";
                                lbladd.ForeColor = System.Drawing.Color.Red;
                                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                            }
                        } // Connection is automatically closed here
                    }

                    // Clear GridView
                    Session.Remove("GridView4Data");
                    Session["GridView4Data"] = null;
                    GridView4.DataSource = null;
                    GridView4.DataBind();
                }
               
                // Update record count again
                GetRecordCountAndUpdateLabel(pono);


            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
       

        protected void vi_Command(object sender, CommandEventArgs e)
        {
            lbladd.Visible = false;
            LinkButton lb = sender as LinkButton;
            GridViewRow gr = lb.NamingContainer as GridViewRow;
            lblInputPartNo.Text = gr.Cells[3].Text.Trim();
            string pono = dd_ponumber.SelectedValue;
            GetRecordCountAndUpdateLabel(pono);

            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From [SERVICEDC_INPUTPART]  Where [PART_NO] ='" + lblInputPartNo.Text.ToString() + "' AND PO_NO= '" + pono + "' ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();
                GridView1.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridView1.DataSource = ds;
                GridView1.DataBind();
                int columncount = GridView1.Rows[0].Cells.Count;
                GridView1.Rows[0].Cells.Clear();
                GridView1.Rows[0].Cells.Add(new TableCell());
                GridView1.Rows[0].Cells[0].ColumnSpan = columncount;
                GridView1.Rows[0].Cells[0].Text = "No Records Found";
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showviewModal();", true);
        }

        protected void dd_inputPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string inputPartNo = dd_inputPartNo.SelectedValue;
            string[] str = dd_inputPartNo.SelectedItem.ToString().Split('|');
            string PartNo = str[0].Trim();
            string PartName = str[1].Trim();
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from STORE_TRANSACTION where PART_NO = '" + PartNo + "' AND STATUS = 'OPEN'  ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvDetails.DataSource = ds;
                gvDetails.DataBind();
                //gvDetails.Visible = true;
                //savePrint.Visible = true;
                //clear.Visible = true;
            }
            else
            {
                //lbalert.Visible = true;
                //lbalert.Text = Alerts.Notfound;
                gvDetails.Visible = false;
            }

            //ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }
        protected void savePrint_Click(object sender, EventArgs e)
        {
            if (dd_ponumber.SelectedItem.Text.Trim() == "Select PO Number")
            {
                lblValidationMessage.Visible = true;
                lblValidationMessage.Text = "Select PO Number!";
                dd_ponumber.Focus();
                return;
            }

            if (txtvehiclenumber.Text == "")
            {
                lblValidationMessage.Visible = true;
                lblValidationMessage.Text = "Enter Vehicle Number!";
                txtvehiclenumber.Focus();
                return;
            }

            txtvehiclenumber.Text = txtvehiclenumber.Text.ToUpper();

            if (txtpreparedby.Text == "")
            {
                lblValidationMessage.Visible = true;
                lblValidationMessage.Text = "Enter Prepered By Number!";
                txtpreparedby.Focus();
                return;
            }

            string pono = dd_ponumber.SelectedValue;
            string preparedby = txtpreparedby.Text.Trim();

            string DC_Type = string.Empty;
            string DC_No = "";
            string row_count = "";
            string InputPartNo = "";

            DC_Type = "SERVICE";
            decimal sgstamnt;
            decimal cgstamnt;
            decimal igstamnt;
            string qry = "SELECT COUNT(*) AS count FROM [DC_DETAILS]";
            SqlDataReader rdrc = Utilities.executeQuery(qry);
            if (rdrc.Read())
            {
                row_count = rdrc["count"].ToString();
            }
            rdrc.Close();

            if (row_count == "0")
            {
                DC_No = "2500000001";  // Starting number without "DC"
            }
            else
            {
                string qry1 = "SELECT TOP 1 * FROM [DC_DETAILS] ORDER BY [DC_NO] DESC";
                SqlDataReader rdr1 = Utilities.executeQuery(qry1);
                if (rdr1.Read())
                {
                    decimal DocNo = Convert.ToDecimal(rdr1["DC_NO"].ToString()); // No need to remove "DC1"
                    DC_No = (DocNo + 1).ToString();
                }
                rdr1.Close();
            }

            string formattedWeight = "";
            string Weightkg = "";


            string partno = "";
            string prno = "";

            // ******************* Service - DC_Details Insertion ********************//
            try
            {
                foreach (GridViewRow row in Gridpop.Rows)
                {
                    pono = row.Cells[1].Text;
                    prno = row.Cells[2].Text;
                    partno = row.Cells[3].Text;
                    string partname = row.Cells[4].Text;
                    string prType = row.Cells[5].Text;
                    string uom = row.Cells[6].Text;
                    string hsncode = row.Cells[7].Text;
                    decimal quantity = decimal.Parse(row.Cells[8].Text);
                    decimal rate = decimal.Parse(row.Cells[9].Text);
                    decimal sgst = decimal.Parse(row.Cells[10].Text);
                    decimal cgst = decimal.Parse(row.Cells[11].Text);
                    decimal igst = decimal.Parse(row.Cells[12].Text);




                    GetRecordCountAndUpdateLabel(pono);
                    //decimal assvalue = quantity * rate;
                    String batch = "";

                    string _qry = "Select * From [SERVICEDC_INPUTPART] Where [PO_NO]='" + pono + "' and [PR_NO]='" + prno + "' and [PART_NO]='" + partno + "'";
                    SqlDataReader rdr = Utilities.executeQuery(_qry);
                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            InputPartNo = rdr["INPUT_PARTNO"].ToString();
                            batch = rdr["BATCH_NO"].ToString();

                            if (decimal.TryParse(rdr["ATTR1"].ToString(), out decimal Weightkgs))// KG
                            {
                                Weightkg = Weightkgs.ToString("0.00");
                            }
                            else
                            {
                                Weightkg = "0.00";
                            }

                            if (decimal.TryParse(rdr["WEIGHT"].ToString(), out decimal issueWeight)) //NO
                            {
                                formattedWeight = issueWeight.ToString("0.00");
                            }
                            else
                            {
                                formattedWeight = "0.00";
                            }

                            decimal pri = 0;
                            string PRM = "SELECT * FROM PRICE_MASTER WHERE PART_NO = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(PRM, con))
                                {
                                    cmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = InputPartNo; // Adjust type if needed
                                    con.Open();

                                    using (SqlDataReader rdr2 = cmd.ExecuteReader())
                                    {
                                        if (rdr2.Read())
                                        {
                                            pri = rdr2["PRICE"] != DBNull.Value ? Convert.ToDecimal(rdr2["PRICE"]) : 0;
                                        }
                                        else
                                        {
                                            lblValidationMessage.Visible = true;
                                            lblValidationMessage.Text = "Need Price for the Part Number!";
                                            return;
                                        }
                                    }
                                }
                            }
                            decimal assvalue = Convert.ToDecimal(Weightkg) * pri;

                            sgstamnt = Convert.ToDecimal(((assvalue * Convert.ToDecimal(sgst)) / 100).ToString("0.00"));
                            cgstamnt = Convert.ToDecimal(((assvalue * Convert.ToDecimal(cgst)) / 100).ToString("0.00"));
                            igstamnt = Convert.ToDecimal(((assvalue * Convert.ToDecimal(igst)) / 100).ToString("0.00"));
                            //decimal netamount = sgst + cgst + igst + assvalue;
                            decimal netamount = sgstamnt + cgstamnt + igstamnt + assvalue;
                            //string sdc_qry = "Insert into [DC_DETAILS] ([DC_NO],[DC_DATE],[PART_NO],[INPART_NO],[PART_NAME],[UOM],[RATE],[QTY],[HSN_CODE],[ASS_VALUE],[ISSUE_WT],[SGST_PER],[CGST_PER],[IGST_PER],[SGST_RATE],[CGST_RATE],[IGST_RATE],[TOTAL_AMT],[NET_AMT],[DELIVERED_QTY],[BAL_QTY],[STATUS],[USERSTAMP],[TIMESTAMP],[CREATEDBY],ATTR1,ATTR2,PONO) " +
                            //"Values('" + DC_No + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "','" + partno + "','" + InputPartNo + "','" + partname + "','" + uom + "','" + pri + "','" + quantity + "','" + hsncode + "','" + assvalue + "','" + formattedWeight + "','" + sgst + "','" + cgst + "','" + igst + "','" + sgstamnt + "','" + cgstamnt + "','" + igstamnt + "','" + assvalue + "','" + netamount + "','" + quantity + "','" + quantity + "','SERVICE DC','" + lbusername.Text + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "','" + lbusername.Text + "','" + batch + "','" + Weightkg + "','" + pono + "')";

                            string sdc_qry = "Insert into [DC_DETAILS] ([DC_NO],[DC_DATE],[PART_NO],[INPART_NO],[PART_NAME],[UOM],[RATE],[QTY],[HSN_CODE],[ASS_VALUE],[ISSUE_WT],[SGST_PER],[CGST_PER],[IGST_PER],[SGST_RATE],[CGST_RATE],[IGST_RATE],[TOTAL_AMT],[NET_AMT],[DELIVERED_QTY],[BAL_QTY],[STATUS],[USERSTAMP],[TIMESTAMP],[CREATEDBY],ATTR1,ATTR2,PONO) " +
                                             "Values('" + DC_No + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "','" + partno + "','" + InputPartNo + "','" + partname + "','" + uom + "','" + pri + "','" + quantity + "','" + hsncode + "','" + assvalue + "','" + formattedWeight + "','" + sgst + "','" + cgst + "','" + igst + "','" + sgstamnt + "','" + cgstamnt + "','" + igstamnt + "','" + assvalue + "','" + netamount + "','" + Weightkg + "','" + Weightkg + "','SERVICE DC','" + lbusername.Text + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "','" + lbusername.Text + "','" + batch + "','" + Weightkg + "','" + pono + "')";

                            GetRecordCountAndUpdateLabel(pono);
                            bool servicedc_qry = Utilities.executeNonQuery(sdc_qry);
                            if (servicedc_qry)
                            {

                            }


                            //get rm value
                            decimal rm = 0, SCRAP_WEIGHT = 0, YIELD_QUANTITY = 0; string mattype = "";
                            string PM = "SELECT * FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(PM, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                                    con.Open();
                                    SqlDataReader rdr2 = cmd.ExecuteReader();
                                    if (rdr2.Read())
                                    {
                                        mattype = rdr2["MATERIAL_TYPE"].ToString();
                                        rm = rdr2["RM_WEIGHT"] != DBNull.Value && !string.IsNullOrEmpty(rdr2["RM_WEIGHT"].ToString())
                                         ? Convert.ToDecimal(rdr2["RM_WEIGHT"]) : 0;

                                        SCRAP_WEIGHT = rdr2["SCRAP_WEIGHT"] != DBNull.Value && !string.IsNullOrEmpty(rdr2["SCRAP_WEIGHT"].ToString())
                                                       ? Convert.ToDecimal(rdr2["SCRAP_WEIGHT"]) : 0;

                                        YIELD_QUANTITY = rdr2["YIELD_QUANTITY"] != DBNull.Value && !string.IsNullOrEmpty(rdr2["YIELD_QUANTITY"].ToString())
                                                         ? Convert.ToDecimal(rdr2["YIELD_QUANTITY"]) : 0;
                                    }
                                    rdr2.Close();
                                }
                            }
                            con.Close();

                            decimal decscar = 0, decyield = 0;
                            decimal scar = 0;
                            scar = rm - SCRAP_WEIGHT;
                            decscar = Convert.ToDecimal(formattedWeight) * scar;
                            decyield = Convert.ToDecimal(formattedWeight) * YIELD_QUANTITY;

                            string VTP = "SELECT type FROM PART_MASTER WHERE PART_ID = @InputPartNo";

                            string partType = null;  // Initialize partType outside of the database call

                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(VTP, con))
                                {
                                    // Ensure parameter name is consistent with the SQL query
                                    cmd.Parameters.AddWithValue("@InputPartNo", InputPartNo);
                                    con.Open();

                                    using (SqlDataReader rdr2 = cmd.ExecuteReader())
                                    {
                                        if (rdr2.Read())
                                        {
                                            partType = rdr2["type"].ToString();  // Access the "type" column from the reader
                                        }
                                    }
                                }
                            }  // Connection will automatically be closed due to the 'using' block

                            //string updqry3 = "UPDATE DC_DETAILS SET SCRAP = @decscar,ATTR3=@decyield WHERE INPART_NO = @PartNo and ATTR1=@BATCH";
                            //using (SqlConnection _con = new SqlConnection(connectionString))
                            //{
                            //    using (SqlCommand _cmd = new SqlCommand(updqry3, _con))
                            //    {
                            //        _cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                            //        _cmd.Parameters.AddWithValue("@BATCH", batch);
                            //        _cmd.Parameters.AddWithValue("@decscar", decscar);
                            //        _cmd.Parameters.AddWithValue("@decyield", decyield);
                            //        _con.Open();
                            //        _cmd.ExecuteNonQuery();
                            //        _con.Close();
                            //    }
                            //}
                            ///////
                            if (partType == "RAW MATERIAL")
                            {
                                string updqry3 = "UPDATE DC_DETAILS SET SCRAP = @decscar,ATTR3=@decyield WHERE INPART_NO = @PartNo and ATTR1=@BATCH";
                                using (SqlConnection _con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand _cmd = new SqlCommand(updqry3, _con))
                                    {
                                        _cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                                        _cmd.Parameters.AddWithValue("@BATCH", batch);
                                        _cmd.Parameters.AddWithValue("@decscar", decscar);
                                        _cmd.Parameters.AddWithValue("@decyield", decyield);
                                        _con.Open();
                                        _cmd.ExecuteNonQuery();
                                        _con.Close();
                                    }
                                }
                            }
                            else if (partType == "SUBPART" || partType == "PART")
                            {
                                string updqry3 = "UPDATE DC_DETAILS SET SCRAP = @decscar,ATTR3=@decyield WHERE INPART_NO = @PartNo";
                                using (SqlConnection _con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand _cmd = new SqlCommand(updqry3, _con))
                                    {
                                        _cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                                        _cmd.Parameters.AddWithValue("@BATCH", batch);
                                        _cmd.Parameters.AddWithValue("@decscar", decscar);
                                        _cmd.Parameters.AddWithValue("@decyield", decyield);
                                        _con.Open();
                                        _cmd.ExecuteNonQuery();
                                        _con.Close();
                                    }
                                }
                            }
                            decimal qtynos1 = 0, qtykgs = 0;
                            string PM1 = "SELECT * FROM STORE_TRANSACTION WHERE PART_NO = @PartNo  AND BATCH_NO = @BATCH";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(PM1, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                                    cmd.Parameters.AddWithValue("@BATCH", batch);
                                    con.Open();
                                    SqlDataReader rdr2 = cmd.ExecuteReader();
                                    if (rdr2.Read())
                                    {

                                        qtynos1 = rdr2["QTY"] != DBNull.Value && !string.IsNullOrEmpty(rdr2["QTY"].ToString())
                                                       ? Convert.ToDecimal(rdr2["QTY"]) : 0;

                                        qtykgs = rdr2["QTYKGS"] != DBNull.Value && !string.IsNullOrEmpty(rdr2["QTYKGS"].ToString())
                                                         ? Convert.ToDecimal(rdr2["QTYKGS"]) : 0;
                                    }
                                    rdr2.Close();
                                }
                            }

                            decimal upqtynos, upqtykgs = 0;
                           
                            //stock reduce

                            decimal stockqty = 0, actqtys = 0, totqty = 0; decimal qtykg = 0; decimal inputqty = 0; decimal totinputqty = 0;
                            string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(stockpart, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                                    con.Open();
                                    SqlDataReader rdr1 = cmd.ExecuteReader();
                                    if (rdr1.Read())
                                    {
                                        //stockqty = Convert.ToDecimal(rdr["QTY"]);
                                        //qtykg  = Convert.ToDecimal(rdr["QTY_KG"]);

                                        stockqty = rdr1["QTY"] != DBNull.Value && !string.IsNullOrEmpty(rdr1["QTY"].ToString())
                          ? Convert.ToDecimal(rdr1["QTY"]) : 0;

                                        qtykg = rdr1["QTY_KG"] != DBNull.Value && !string.IsNullOrEmpty(rdr1["QTY_KG"].ToString())
                                                ? Convert.ToDecimal(rdr1["QTY_KG"]) : 0;

                                        //actqtys = Convert.ToDecimal(formattedWeight);


                                        actqtys = Math.Round(Convert.ToDecimal(formattedWeight), 0);  // no 
                                        inputqty = Convert.ToDecimal(Weightkg);//kg



                                        if (mattype == "SHEET")
                                        {

                                            totinputqty = qtykg - inputqty; // in kgs
                                            totqty = stockqty - actqtys;//in numbers
                                        }

                                        if (mattype == "COIL")
                                        {
                                            if (upqtykgs == 0 || upqtykgs == 0.00m)
                                            {
                                                totinputqty = qtykg - inputqty; // in kgs
                                                totqty = stockqty - 1;//in numbers
                                            }
                                            else
                                            {
                                                totinputqty = qtykg - inputqty; // in kgs
                                                totqty = stockqty;//in numbers
                                            }

                                        }
                                        if (mattype == "OTHERS")
                                        {

                                            totinputqty = qtykg - inputqty; // in kgs
                                            totqty = stockqty - actqtys;//in numbers
                                        }
                                        if (partType == "SUBPART" || partType == "PART")
                                        {
                                            totinputqty = qtykg - inputqty; // in kgs
                                            totqty = stockqty - actqtys;//in numbers
                                        }
                                        //upqtynos = Convert.ToDecimal(qtynos1) - Convert.ToDecimal(formattedWeight);//NO

                                        //upqtykgs = Convert.ToDecimal(qtykgs) - Convert.ToDecimal(Weightkg);//KG

                                        string status, stqtyno, stqtykgsno;

                                        if (mattype == "COIL")
                                        {
                                            upqtynos = Convert.ToDecimal(qtynos1);//NO

                                            upqtykgs = Convert.ToDecimal(qtykgs) - Convert.ToDecimal(Weightkg);//KG
                                        }
                                        else
                                        {
                                            upqtynos = Convert.ToDecimal(qtynos1) - Convert.ToDecimal(formattedWeight);//NO

                                            upqtykgs = Convert.ToDecimal(qtykgs) - Convert.ToDecimal(Weightkg);//KG
                                        }


                                        if (upqtykgs == 0 || upqtykgs == 0.00m)
                                        {

                                            status = "CLOSE"; stqtyno = "0"; stqtykgsno = "0";
                                        }
                                        else
                                        {

                                            status = "OPEN"; stqtyno = upqtynos.ToString(); stqtykgsno = upqtykgs.ToString();
                                        }

                                        if (partType == "RAW MATERIAL")
                                        {
                                            string updqry1 = "UPDATE STORE_TRANSACTION SET STATUS = '" + status + "' ,QTY='" + stqtyno + "',QTYKGS='" + stqtykgsno + "'  WHERE PART_NO = @PartNo  AND BATCH_NO = @BATCH ";
                                            using (SqlConnection _con = new SqlConnection(connectionString))
                                            {
                                                using (SqlCommand _cmd = new SqlCommand(updqry1, _con))
                                                {
                                                    _cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                                                    _cmd.Parameters.AddWithValue("@BATCH", batch);
                                                    _con.Open();
                                                    _cmd.ExecuteNonQuery();
                                                    _con.Close();
                                                }
                                            }
                                        }
                                        

                                        string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG = @totQty WHERE PART_ID = @PartNo";
                                        using (SqlConnection _con = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                            {
                                                _cmd.Parameters.AddWithValue("@PartNo", InputPartNo);
                                                _cmd.Parameters.AddWithValue("@Qty", totqty);
                                                _cmd.Parameters.AddWithValue("@totQty", totinputqty);
                                                _con.Open();
                                                _cmd.ExecuteNonQuery();
                                                _con.Close();
                                            }
                                        }
                                    }
                                    rdr1.Close();
                                }

                            }


                        }
                        rdr.Close();


                        decimal existingWeight = 0;
                        string sumQuery = "SELECT SUM(CAST(ATTR2 AS DECIMAL(18,2))) FROM DC_DETAILS WHERE PART_NO = @InPartNo AND DC_NO = @DcNo AND PONO = @PoNo";

                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(sumQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@InPartNo", partno);
                                cmd.Parameters.AddWithValue("@DcNo", DC_No);
                                cmd.Parameters.AddWithValue("@PoNo", pono);

                                con.Open();
                                object result = cmd.ExecuteScalar();
                                if (result != DBNull.Value && result != null)
                                {
                                    existingWeight = Convert.ToDecimal(result);
                                }
                            }
                        }
                        GetRecordCountAndUpdateLabel(pono);

                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

            // ******************* Service - DC Insertion ********************//

            string pocompanyid = "";
            string podepartment = "";
            string podivision = "";
            string potype = "";
            string prtype = "";

            decimal cgstValue = 0;
            decimal sgstValue = 0;
            decimal igstValue = 0;
            decimal totalamount = 0;
            decimal totalnetamount = 0;
            try
            {
                string query = "Select [PO_COMPANYID], [PO_DEPARTMENT], [PO_DIVISION] , [PR_TYPE],[PO_TYPE] From [PURCHASE_ORDER] Where [PO_NO] ='" + pono + "' ";
                SqlDataReader rdr1 = Utilities.executeQuery(query);
                if (rdr1.Read())
                {
                    pocompanyid = rdr1["PO_COMPANYID"].ToString();
                    podepartment = rdr1["PO_DEPARTMENT"].ToString();
                    podivision = rdr1["PO_DIVISION"].ToString();
                    prtype = rdr1["PR_TYPE"].ToString();
                    potype = rdr1["PO_TYPE"].ToString();
                }
                rdr1.Close();

                string qry2 = "Select Sum([SGST_RATE]) as sgstRate, Sum([CGST_RATE]) as cgst" +
                    "Rate, Sum([IGST_RATE]) as igstRate, Sum([TOTAL_AMT]) as totalamount, Sum([NET_AMT]) as netamount From [DC_DETAILS] where [DC_NO] ='" + DC_No + "' ";
                SqlDataReader rdr2 = Utilities.executeQuery(qry2);
                if (rdr2.Read())
                {
                    sgstValue = rdr2["sgstRate"] != DBNull.Value ? Convert.ToDecimal(rdr2["sgstRate"]) : 0;
                    cgstValue = rdr2["cgstRate"] != DBNull.Value ? Convert.ToDecimal(rdr2["cgstRate"]) : 0;
                    igstValue = rdr2["igstRate"] != DBNull.Value ? Convert.ToDecimal(rdr2["igstRate"]) : 0;
                    totalamount = rdr2["totalamount"] != DBNull.Value ? Convert.ToDecimal(rdr2["totalamount"]) : 0;
                    totalnetamount = rdr2["netamount"] != DBNull.Value ? Convert.ToDecimal(rdr2["netamount"]) : 0;
                }
                rdr2.Close();


                string service_dc = " Insert into [DC] ([DC_TYPE], [DC_NO],[DC_DATE],[COMPANY_ID],[VEHICLE_NO],[DEPARTMENT],[DIVISION],[CGST_AMT],[SGST_AMT],[IGST_AMT],[TOTAL_AMT],[NET_AMT],[STATUS],[USERSTAMP],[TIMESTAMP],[CREATEDBY],[PO_NO],[PR_NO],[PR_TYPE],[PO_TYPE],[PREPAREDBY])" +
                                     " Values('" + DC_Type + "','" + DC_No + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "','" + pocompanyid + "','" + txtvehiclenumber.Text.ToString().Trim() + "','" + podepartment + "', '" + podivision + "','" + cgstValue + "','" + sgstValue + "','" + igstValue + "','" + totalamount + "','" + totalnetamount + "','SERVICE DC','USER','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "','USER','" + pono + "','" + prno + "','" + prtype + "','" + potype + "','" + preparedby + "') ";

                bool servicedc_qry = Utilities.executeNonQuery(service_dc);
                if (servicedc_qry)
                {

                }

                con.Open();
                SqlCommand cmd = new SqlCommand("delete from [SERVICEDC_INPUTPART] Where [PO_NO]='" + pono + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                GetRecordCountAndUpdateLabel(pono);
                Template(DC_No.ToString().Trim(), pocompanyid);

                DataTable dataTable = ViewState["Data"] as DataTable;

                if (dataTable != null)
                {
                    dataTable.Rows.Clear(); // Clear all rows in the DataTable
                    ViewState["Data"] = dataTable; // Update ViewState if needed
                }

                // Rebind the GridView with the empty DataTable 
                //GridDefault.DataSource = dataTable;
                //GridDefault.DataBind();

                Gridpop.Visible = false;
                txtvehiclenumber.Text = "";
                txtpreparedby.Text = "";
                dd_ponumber.SelectedIndex = 0;

                GridRefresh();

                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

            savePrint.Visible = true;
            Preview.Visible = true;
        }

        private void BindGridView()
        {
            EditGridView.DataSource = ViewState["Data"] as DataTable;
            EditGridView.DataBind();
        }

        protected void Grid_View_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = ViewState["Data"] as DataTable;
            if (dt != null)
            {
                dt.Rows[e.RowIndex].Delete();
                ViewState["Data"] = dt;
                BindGridView();
            }

        }

        protected void EditGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = ViewState["Data"] as DataTable;
            if (dt != null)
            {
                dt.Rows[e.RowIndex].Delete();
                ViewState["Data"] = dt;
                BindGridView();
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }


        // ***************** Dynamic Template - Multiparts ********************* //

        public void Template(string docno, string compid)
        {
            try
            {
                string[] pc = new string[5];
                //// create a new data set.
                this.DsReport = new System.Data.DataSet();
                //// create a new table with two columns and add the table to the dataset
                DataTable InvoiceTable = new DataTable("MUL_INV_HMI");

                InvoiceTable.Columns.Add(new DataColumn("INV_NO_1", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("RANGE_OFF", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("DIVISION_OFF", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("CST_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TNGST_NO", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("COMP_NAME", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX11", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX12", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX14", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX15", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX16", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("EX17", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX18", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX19", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX20", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX21", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX22", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX23", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("EX24", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("SNO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("ProductNO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Description", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PO_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("QTY", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Size", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("HSNCode", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("GrossWgt", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("Specification", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("NetWgt", typeof(string)));


                InvoiceTable.Columns.Add(new DataColumn("INV_NO_2", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_3", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("INV_NO_4", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("RATE", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("TotalTaxableValue", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("TotalCGSTAmout", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalSGSTAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalIGSTAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TotalInvoiceAmount", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TARIFF_HEAD", typeof(string)));

                InvoiceTable.Columns.Add(new DataColumn("ECC_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("TIN_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("noc1", typeof(string)));

                string fromcompanyname = "";
                string range = "";
                string division = "";
                string commisionerate = "";
                string fromgstin = "";

                string compname = "";
                string noc = "";
                string noc1 = "";
                string ex11 = "";
                string ex12 = "";
                string ex14 = "";
                string ex15 = "";
                string ex16 = "";

                string ex17 = "";
                string ex18 = "";
                string ex19 = "";
                string ex20 = "";
                string ex21 = "";
                string ex22 = "";
                string ex23 = "";
                string ex24 = "";

                int serialno = 0;
                string ProductNo = "";
                string Description = "";
                string InpartPoNo = "";
                string Qty = "";
                string Size = "";
                string HSNCode = "";
                string Rate = "";
                string sgstper = "";
                string cgstper = "";
                string igstper = "";
                string Specification = "";
                string netweight = "";
                string GrossWgt = "";

                string TotalAmount = "";
                string TotalCGSTAmout = "";
                string TotalSGSTAmount = "";
                string TotalIGSTAmount = "";
                string TotalNetAmount = "";
                string ECC_NO = "";
                string TIN_NO = "";
                string DIVISION_OFF = "";
                string TARIFF_HEAD = "";


                this.DsReport.Tables.Add(InvoiceTable);

                string from_qry = "Select [COMP_NAME],[RANGE],[DIVISION],[COMMISSIONARATE],[TNGST_NO],[Del_COMP_NAME],[del_add1],[del_add2],[del_add3],[del_add4],[Del_Pincode],[D_GST]  From [CUSTOMER_MASTER] where [COMP_ID] = '" + compid + "' ";
                SqlDataReader from_rdr = Utilities.executeQuery(from_qry);
                if (from_rdr.Read())
                {
                    fromcompanyname = from_rdr["COMP_NAME"].ToString();
                    range = from_rdr["RANGE"].ToString();
                    division = from_rdr["DIVISION"].ToString();
                    commisionerate = from_rdr["COMMISSIONARATE"].ToString();
                    fromgstin = from_rdr["TNGST_NO"].ToString();

                    compname = from_rdr["Del_COMP_NAME"].ToString();
                    ex11 = from_rdr["del_add1"].ToString() + " " + from_rdr["del_add2"].ToString();
                    ex12 = from_rdr["del_add3"].ToString() + " " + from_rdr["del_add4"].ToString();
                    ex14 = from_rdr["Del_Pincode"].ToString();
                    ex15 = from_rdr["D_GST"].ToString();
                }


                //

                //string SCRABB = "SELECT SUM(CAST(ISSUE_WT AS DECIMAL(10,2))) AS ISSUEWT,SUM(CAST(SCRAP AS DECIMAL(10,2))) AS SCRAP FROM DC_DETAILS WHERE DC_NO = '" + docno + "' ";

                //SqlDataReader dc_rdr1 = Utilities.executeQuery(SCRABB);
                //while (dc_rdr1.Read())
                //{

                //    ECC_NO = dc_rdr1["ISSUEWT"].ToString();
                //    TIN_NO = dc_rdr1["SCRAP"].ToString();                  

                //}
                //dc_rdr1.Close();



                //// Tax Calculation 

                string taxCal_qry = "Select [DC_NO],[CHALLAN_DATE],[TIMESTAMP],[VEHICLE_NO],[TOTAL_AMT],CGST_AMT, SGST_AMT, IGST_AMT, [NET_AMT], [PO_NO]  From [DC] where [DC_NO] = '" + docno + "' ";

                SqlDataReader dc_rdr = Utilities.executeQuery(taxCal_qry);

                while (dc_rdr.Read())
                {
                    ex16 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd HH:mm:ss:fff");

                    ex17 = dc_rdr["DC_NO"].ToString();
                    ex18 = dc_rdr["TIMESTAMP"].ToString();
                    ex20 = Convert.ToDateTime(dc_rdr["TIMESTAMP"]).ToString("yyyy-MM-dd");
                    ex21 = dc_rdr["DC_NO"].ToString();
                    ex22 = dc_rdr["TIMESTAMP"].ToString();
                    ex23 = dc_rdr["PO_NO"].ToString();
                    ex24 = dc_rdr["VEHICLE_NO"].ToString();
                    TotalCGSTAmout = dc_rdr["CGST_AMT"].ToString();
                    TotalSGSTAmount = dc_rdr["SGST_AMT"].ToString();
                    TotalIGSTAmount = dc_rdr["IGST_AMT"].ToString();
                    TotalAmount = dc_rdr["TOTAL_AMT"].ToString();
                    TotalNetAmount = dc_rdr["NET_AMT"].ToString();

                }
                dc_rdr.Close();


                //string calculation = "Select [PART_NO], [INPART_NO],(SELECT TOP 1  PART_NAME FROM PART_MASTER  WHERE PART_NO= INPART_NO ) AS [PART_NAME], ISSUE_WT, [QTY], [UOM], [HSN_CODE], [RATE], [ASS_VALUE], [SGST_PER], [CGST_PER],[IGST_PER],ATTR1,(SELECT GR_NO FROM STORE_TRANSACTION WHERE BATCH_NO=ATTR1 ) as GR_NO,(SELECT INV_DC_NO FROM GOODS_RECEIPT WHERE GR_NO=GR_NO) as GR_NO, SCRAP,ATTR2,ATTR3 From [DC_Details] where [DC_NO] = '" + docno + "' ";

                string calculation = "SELECT PART_NO,INPART_NO,(SELECT TOP 1 PART_NAME FROM PART_MASTER WHERE PART_NO = D.INPART_NO) AS PART_NAME,ISSUE_WT,QTY,UOM,HSN_CODE,RATE,ASS_VALUE,SGST_PER,CGST_PER,IGST_PER,ATTR1,(SELECT TOP 1 GR_NO FROM STORE_TRANSACTION WHERE BATCH_NO = D.ATTR1 ORDER BY GR_NO DESC) AS GR_NO,(SELECT TOP 1 INV_DC_NO FROM GOODS_RECEIPT WHERE GR_NO = (SELECT TOP 1 GR_NO FROM STORE_TRANSACTION WHERE BATCH_NO = D.ATTR1 ORDER BY GR_NO DESC) ORDER BY INV_DC_NO DESC) AS INV_NO,SCRAP,ATTR2,ATTR3 FROM DC_Details D WHERE DC_NO  = '" + docno + "' ";


                SqlDataReader rdr2 = Utilities.executeQuery(calculation);
                int serialNumber = 1;
                while (rdr2.Read())
                {
                    serialno = serialNumber++;
                    ProductNo = rdr2["PART_NO"].ToString().Trim();
                    Description = rdr2["PART_NAME"].ToString();
                    InpartPoNo = rdr2["INPART_NO"].ToString();
                    //Qty = rdr2["QTY"].ToString().Trim();
                    Qty = rdr2["ISSUE_WT"].ToString().Trim();
                    Size = rdr2["UOM"].ToString().Trim();
                    HSNCode = rdr2["HSN_CODE"].ToString().Trim();
                    Rate = rdr2["RATE"].ToString().Trim();
                    GrossWgt = rdr2["ASS_VALUE"].ToString().Trim();
                    Specification = rdr2["ISSUE_WT"].ToString().Trim();
                    sgstper = rdr2["SGST_PER"].ToString().Trim() + "%";
                    cgstper = rdr2["CGST_PER"].ToString().Trim() + "%";
                    igstper = rdr2["IGST_PER"].ToString().Trim() + "%";
                    netweight = rdr2["SCRAP"].ToString().Trim(); // scrap wt
                    ECC_NO = rdr2["ATTR1"].ToString().Trim(); // batch no
                    TIN_NO = rdr2["ATTR2"].ToString().Trim(); // weight in kg
                    TARIFF_HEAD = rdr2["ATTR3"].ToString().Trim(); // yield wt

                    noc = rdr2["GR_NO"].ToString().Trim();
                    noc1 = rdr2["INV_NO"].ToString().Trim();

                    InvoiceTable.Rows.Add(fromcompanyname.ToString().Trim(), range.ToString().Trim(), division.ToString().Trim(), commisionerate.ToString().Trim(), fromgstin.ToString().Trim(), compname.ToString().Trim(), ex11.ToString().Trim(), ex12.ToString().Trim(), ex14.ToString().Trim(), ex15.ToString().Trim(), ex16.ToString().Trim(), ex17.ToString().Trim(), ex18.ToString().Trim(), ex19.ToString().Trim(), ex20.ToString().Trim(), ex21.ToString().Trim(), ex22.ToString().Trim(), ex23.ToString().Trim(), ex24.ToString().Trim(), serialno.ToString().Trim(), ProductNo.ToString().Trim(), Description.ToString().Trim(), InpartPoNo.ToString().Trim(), Qty.ToString().Trim(), Size.ToString().Trim(), HSNCode.ToString().Trim(), Rate.ToString().Trim(), Specification.ToString().Trim(), netweight.ToString().Trim(), sgstper.ToString().Trim(), cgstper.ToString().Trim(), igstper.ToString().Trim(), GrossWgt.ToString().Trim(), TotalAmount.ToString().Trim(), TotalCGSTAmout.ToString().Trim(), TotalSGSTAmount.ToString().Trim(), TotalIGSTAmount.ToString().Trim(), TotalNetAmount.ToString().Trim(), ECC_NO.ToString().Trim(), TIN_NO.ToString().Trim(), TARIFF_HEAD.ToString().Trim(), noc.ToString().Trim(), noc1.ToString().Trim());
               
                }
                rdr2.Close();

                ReportDataSource datasource1 = new ReportDataSource("MUL_INV_HMI", this.DsReport.Tables[0].Copy());
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/ServiceDC.rdlc");
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource1);
                ReportViewer1.LocalReport.Refresh();
                byte[] bytes1 = ReportViewer1.LocalReport.Render("PDF");

            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        public string companyid = "";
        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string docno = Convert.ToString(e.CommandArgument);

            string compid_qry = "Select [COMPANY_ID] From [DC] where [DC_NO] = '" + docno + "' ";
            SqlDataReader rdr = Utilities.executeQuery(compid_qry);
            if (rdr.Read())
            {
                companyid = rdr["COMPANY_ID"].ToString();
            }
            rdr.Close();

            Template(docno.ToString().Trim(), companyid.ToString().Trim());

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            txtWeight.Text = "";
            dd_inputPartNo.SelectedIndex = 0;

            gvDetails.DataSource = null;
            gvDetails.DataBind();

            GridView2.DataSource = null;
            GridView2.DataBind();

            gvDetails1.DataSource = null;
            gvDetails1.DataBind();

            GridView4.DataSource = null;
            GridView4.DataBind();

            Session.Remove("GridView4Data");
            Session["GridView4Data"] = null;

            Session.Remove("GridView2Data");
            Session["GridView2Data"] = null;

            lbladd.Visible = false;

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }

        //Reprint

        public void GridViewRefresh(string docno, string compid)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select [DC_NO],[PART_NO], [PART_NAME], [HSN_CODE], [UOM],[RATE],[QTY]  From [DC_DETAILS] where [DC_NO] ='" + docno + "' ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                EditGridView.DataSource = ds;
                EditGridView.DataBind();
                EditGridView.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                EditGridView.DataSource = ds;
                EditGridView.DataBind();
                int columncount = EditGridView.Rows[0].Cells.Count;
                EditGridView.Rows[0].Cells.Clear();
                EditGridView.Rows[0].Cells.Add(new TableCell());
                EditGridView.Rows[0].Cells[0].ColumnSpan = columncount;
                EditGridView.Rows[0].Cells[0].Text = "No Records Found";
            }
            EditGridView.UseAccessibleHeader = true;
            EditGridView.HeaderRow.TableSection = TableRowSection.TableHeader;

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }

        protected void Add_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(dd_inputPartNo.SelectedItem.Text))
            {
                // Optionally alert the user
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please select a valid part.');", true);
                return;
            }


            string[] str = dd_inputPartNo.SelectedItem.ToString().Split('|');
            string PartNo = str[0].Trim();
            string PartName = str[1].Trim();
            string partType = "";

            // Get part type
            //string typeQuery = "select type from PART_MASTER where PART_NO = @PartNo AND type != 'PART'";
            //using (SqlCommand typeCmd = new SqlCommand(typeQuery, con))
            //{
            //    typeCmd.Parameters.AddWithValue("@PartNo", PartNo);
            //    con.Open();
            //    object result = typeCmd.ExecuteScalar();
            //    con.Close();

            //    if (result != null)
            //    {
            //        partType = result.ToString().Trim().ToUpper();
            //    }
            //}
            bool hasBatch = false;
            string batchCheckQuery = "SELECT COUNT(*) FROM STORE_TRANSACTION WHERE PART_NO = @PartNo AND BATCH_NO IS NOT NULL AND BATCH_NO != ''";
            using (SqlCommand batchCmd = new SqlCommand(batchCheckQuery, con))
            {
                batchCmd.Parameters.AddWithValue("@PartNo", PartNo);
                con.Open();
                int batchCount = Convert.ToInt32(batchCmd.ExecuteScalar());
                con.Close();

                if (batchCount > 0)
                {
                    hasBatch = true;
                }
            }
            // Prepare query
            string query = "";
            if (hasBatch)
            {
                DataTable dt;

                // Initialize DataTable with columns if not already in session
                if (Session["GridView2Data"] == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("PART_NO");
                    dt.Columns.Add("PART_NAME");
                    dt.Columns.Add("BATCH_NO");
                    dt.Columns.Add("QTY");
                    dt.Columns.Add("QTYKGS");
                    dt.Columns.Add("QTYEN");
                    dt.Columns.Add("QTYKGSEN");
                }
                else
                {
                    dt = (DataTable)Session["GridView2Data"];
                }

                foreach (GridViewRow row in gvDetails.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chk = row.FindControl("chkSelect") as System.Web.UI.WebControls.CheckBox;
                    if (chk != null && chk.Checked)
                    {
                        System.Web.UI.WebControls.TextBox txtinPartNo = row.FindControl("txtinputpartno") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtPartName = row.FindControl("txtpartname") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtWeight = row.FindControl("txtqty") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtWeightkg = row.FindControl("txtqtykg") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtWeighten = row.FindControl("txtqtyen") as System.Web.UI.WebControls.TextBox;
                        System.Web.UI.WebControls.TextBox txtWeightkgen = row.FindControl("txtqtykgen") as System.Web.UI.WebControls.TextBox;


                        string partNo = txtinPartNo?.Text.Trim() ?? "";
                        string partName = txtPartName?.Text.Trim() ?? "";
                        string batchNo = txtBatch?.Text.Trim() ?? "";
                        string qty = txtWeight?.Text.Trim() ?? "0";
                        string qtyKgs = txtWeightkg?.Text.Trim() ?? "0";
                        string issueQty = txtWeighten?.Text.Trim() ?? "0";
                        string issueQtyKgs = txtWeightkgen?.Text.Trim() ?? "0";

                        // Convert values safely
                        decimal.TryParse(qty, out decimal actualQty);
                        decimal.TryParse(qtyKgs, out decimal actualQtyKgs);
                        decimal.TryParse(issueQty, out decimal issuedQty);
                        decimal.TryParse(issueQtyKgs, out decimal issuedQtyKgs);




                        // Fetch material type details
                        string MATTYPE = "", RMWEIGHT = "", parttype = "";
                        string GRD_qry = "SELECT TOP 1 MATERIAL_TYPE, RM_WEIGHT, TYPE FROM PART_MASTER WHERE PART_NO = @Partno";

                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                            {
                                cmd.Parameters.AddWithValue("@Partno", partNo);
                                con.Open();
                                SqlDataReader rdr = cmd.ExecuteReader();

                                if (rdr.Read())
                                {
                                    MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                                    RMWEIGHT = rdr["RM_WEIGHT"].ToString();
                                    parttype = rdr["TYPE"].ToString();
                                }
                                rdr.Close();
                            }
                        }



                        decimal inputqty = 0;
                        decimal inputqty1 = 0;

                        //if (parttype == "RAW MATERIAL")
                        //{
                        //    if (MATTYPE == "COIL")
                        //    {
                        //        inputqty = Convert.ToDecimal(issueQtyKgs);
                        //    }
                        //    else if (MATTYPE == "SHEET")
                        //    {
                        //        inputqty = Convert.ToDecimal(issueQty) * Convert.ToDecimal(RMWEIGHT);
                        //    }
                        //    else if (MATTYPE == "OTHERS")
                        //    {
                        //        inputqty = Convert.ToDecimal(issueQty);
                        //        issuedQtyKgs = Convert.ToDecimal(inputqty);
                        //    }
                        //    else
                        //    {
                        //        inputqty1 = Convert.ToDecimal(txtWeighten.Text);
                        //    }
                        //}
                        //else
                        //{
                        //    // For non-RAW MATERIAL, use the same logic as RAW MATERIAL
                        //    inputqty = Convert.ToDecimal(issueQty); // Adjust logic as per your requirements
                        //    issuedQtyKgs = Convert.ToDecimal(inputqty);
                        //}
                        if (MATTYPE == "COIL")
                        {
                            inputqty = Convert.ToDecimal(issueQtyKgs);
                        }
                        else if (MATTYPE == "SHEET")
                        {
                            inputqty = Convert.ToDecimal(issueQty) * Convert.ToDecimal(RMWEIGHT);
                        }
                        else if (MATTYPE == "OTHERS")
                        {
                            inputqty = Convert.ToDecimal(issueQty);
                            issuedQtyKgs = Convert.ToDecimal(inputqty);
                        }
                        else
                        {
                            inputqty1 = Convert.ToDecimal(txtWeighten.Text);
                        }
                        // Assign calculated values
                        txtWeightkgen.Text = Math.Round(inputqty > 0 ? inputqty : inputqty1).ToString();
                        issuedQty = Convert.ToDecimal(txtWeighten.Text);
                        issuedQtyKgs = Convert.ToDecimal(txtWeightkgen.Text);

                        string pono = dd_ponumber.SelectedValue;

                        // Check if the item already exists in GridView2 before adding
                        // bool itemExists = dt.AsEnumerable().Any(rowItem => rowItem.Field<string>("BATCH_NO") == batchNo);

                        //if (!itemExists)
                        //{
                        //    dt.Rows.Add(partNo, partName, batchNo, actualQty, actualQtyKgs, issuedQty, issuedQtyKgs);
                        //}

                        //if (parttype == "RAW MATERIAL")
                        //{
                        //    bool itemExists = dt.AsEnumerable().Any(rowItem => rowItem.Field<string>("BATCH_NO") == batchNo);


                        //    if (!itemExists)
                        //    {
                        //        dt.Rows.Add(partNo, partName, batchNo, actualQty, actualQtyKgs, issuedQty, issuedQtyKgs);
                        //    }
                        //}
                        //else
                        //{
                        //    dt.Rows.Add(partNo, partName, batchNo, actualQty, actualQtyKgs, issuedQty, issuedQtyKgs);
                        //}
                        if (hasBatch)
                        {
                            bool itemExists = dt.AsEnumerable().Any(rowItem => rowItem.Field<string>("BATCH_NO") == batchNo);


                            if (!itemExists)
                            {
                                dt.Rows.Add(partNo, partName, batchNo, actualQty, actualQtyKgs, issuedQty, issuedQtyKgs);
                            }
                        }
                        //else
                        //{
                        //    dt.Rows.Add(partNo, partName, batchNo, actualQty, actualQtyKgs, issuedQty, issuedQtyKgs);
                        //}

                    }
                }
                // Store updated DataTable in session and bind to GridView2
                Session["GridView2Data"] = dt;

                GridView2.DataSource = dt;
                GridView2.DataBind();
                Save.Enabled = true;

                // Hide gvDetails and show modal
                gvDetails.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            /////////////////////////////////////////////
            else if (!hasBatch)
            {
                DataTable dt;


                // Initialize DataTable with columns if not already in session
                if (Session["GridView4Data"] == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("PART_ID");
                    dt.Columns.Add("PART_NAME");
                    dt.Columns.Add("QTY");
                    dt.Columns.Add("QTY_KG");
                    dt.Columns.Add("QTYES");
                    dt.Columns.Add("QTYS");

                }
                else
                {
                    dt = (DataTable)Session["GridView4Data"];
                }

                foreach (GridViewRow row in gvDetails1.Rows)
                {



                    System.Web.UI.WebControls.TextBox txtinPartNo1 = row.FindControl("txtinputpartno1") as System.Web.UI.WebControls.TextBox;
                    System.Web.UI.WebControls.TextBox txtPartName1 = row.FindControl("txtpartname1") as System.Web.UI.WebControls.TextBox;
                    System.Web.UI.WebControls.TextBox txtqty1 = row.FindControl("txtqty1") as System.Web.UI.WebControls.TextBox;
                    System.Web.UI.WebControls.TextBox txtkg1 = row.FindControl("txtkg1") as System.Web.UI.WebControls.TextBox;
                    System.Web.UI.WebControls.TextBox txtqtyen1 = row.FindControl("txtqtyen1") as System.Web.UI.WebControls.TextBox;
                    System.Web.UI.WebControls.TextBox txtqtykg1 = row.FindControl("txtqtykg1") as System.Web.UI.WebControls.TextBox;
                    //System.Web.UI.WebControls.TextBox txtWeightkgen = row.FindControl("txtqtykgen") as System.Web.UI.WebControls.TextBox;


                    string partNo = txtinPartNo1?.Text.Trim() ?? "";
                    string partName = txtPartName1?.Text.Trim() ?? "";
                    string qty = txtqty1?.Text.Trim() ?? "";
                    string kg = txtkg1?.Text.Trim() ?? "0";
                    string qtyKgs = txtqtyen1?.Text.Trim() ?? "0";
                    string issueQty = txtqtykg1?.Text.Trim() ?? "0";


                    // Convert values safely
                    decimal.TryParse(qty, out decimal actualQty);
                    decimal.TryParse(kg, out decimal issuedQtyKgs);
                    decimal.TryParse(qtyKgs, out decimal actualQtyKgs);
                    decimal.TryParse(issueQty, out decimal issuedQty);

                    //dt.Rows.Add(partNo, partName, qty, kg, qtyKgs, issueQty);
                    // Fetch material type details
                    string RMWEIGHT = "";
                    //string GRD_qry = "SELECT TOP 1 RM_WEIGHT FROM PART_MASTER WHERE PART_NO = @Partno ";
                    string GRD_qry = "SELECT TOP 1 RM_WEIGHT FROM PART_MASTER WHERE PART_NO = @Partno ";

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@Partno", partNo);
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader();

                            if (rdr.Read())
                            {
                                //MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                                RMWEIGHT = rdr["RM_WEIGHT"].ToString();
                                //parttype = rdr["TYPE"].ToString();
                            }
                            rdr.Close();
                        }
                    }

                    // Safely convert txtqtyen1 and RMWEIGHT to decimals
                    decimal.TryParse(txtqtyen1?.Text.Trim(), out decimal qtyEn1);
                    decimal.TryParse(RMWEIGHT, out decimal rmWeight);

                    // Multiply: txtqtyen1 * RM_WEIGHT
                    decimal calculatedIssueQty = qtyEn1 * rmWeight;

                    // Set it back to the issueQty TextBox
                    txtqtykg1.Text = calculatedIssueQty.ToString("0.###"); // Format to 3 decimal places

                    // Add to DataTable
                    dt.Rows.Add(partNo, partName, qty, kg, qtyKgs, calculatedIssueQty.ToString());


                    // dt.Rows.Add(partNo, partName, qty, kg, qtyKgs, issueQty);

                }
                // Store updated DataTable in session and bind to GridView2
                Session["GridView4Data"] = dt;

                GridView4.DataSource = dt;
                GridView4.DataBind();
                Save.Enabled = true;


                // Hide gvDetails and show modal
                gvDetails1.Visible = false;
                GridView4.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);

            }



        }

        //protected void Add_Click(object sender, EventArgs e)
        //{


        //    DataTable dt;

        //    // Initialize DataTable with columns if not already in session
        //    if (Session["GridView2Data"] == null)
        //    {
        //        dt = new DataTable();
        //        dt.Columns.Add("PART_NO");
        //        dt.Columns.Add("PART_NAME");
        //        dt.Columns.Add("BATCH_NO");
        //        dt.Columns.Add("QTY");
        //        dt.Columns.Add("QTYKGS");
        //        dt.Columns.Add("QTYEN");
        //        dt.Columns.Add("QTYKGSEN");
        //    }
        //    else
        //    {
        //        dt = (DataTable)Session["GridView2Data"];
        //    }

        //    foreach (GridViewRow row in gvDetails.Rows)
        //    {
        //        System.Web.UI.WebControls.CheckBox chk = row.FindControl("chkSelect") as System.Web.UI.WebControls.CheckBox;
        //        if (chk != null && chk.Checked)
        //        {
        //            System.Web.UI.WebControls.TextBox txtinPartNo = row.FindControl("txtinputpartno") as System.Web.UI.WebControls.TextBox;
        //            System.Web.UI.WebControls.TextBox txtPartName = row.FindControl("txtpartname") as System.Web.UI.WebControls.TextBox;
        //            System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;
        //            System.Web.UI.WebControls.TextBox txtWeight = row.FindControl("txtqty") as System.Web.UI.WebControls.TextBox;
        //            System.Web.UI.WebControls.TextBox txtWeightkg = row.FindControl("txtqtykg") as System.Web.UI.WebControls.TextBox;
        //            System.Web.UI.WebControls.TextBox txtWeighten = row.FindControl("txtqtyen") as System.Web.UI.WebControls.TextBox;
        //            System.Web.UI.WebControls.TextBox txtWeightkgen = row.FindControl("txtqtykgen") as System.Web.UI.WebControls.TextBox;


        //            string partNo = txtinPartNo?.Text.Trim() ?? "";
        //            string partName = txtPartName?.Text.Trim() ?? "";
        //            string batchNo = txtBatch?.Text.Trim() ?? "";
        //            string qty = txtWeight?.Text.Trim() ?? "0";
        //            string qtyKgs = txtWeightkg?.Text.Trim() ?? "0";
        //            string issueQty = txtWeighten?.Text.Trim() ?? "0";
        //            string issueQtyKgs = txtWeightkgen?.Text.Trim() ?? "0";

        //            // Convert values safely
        //            decimal.TryParse(qty, out decimal actualQty);
        //            decimal.TryParse(qtyKgs, out decimal actualQtyKgs);
        //            decimal.TryParse(issueQty, out decimal issuedQty);
        //            decimal.TryParse(issueQtyKgs, out decimal issuedQtyKgs);



        //            // Validate Issue Quantities
        //            //if (issuedQty > actualQty)
        //            //{
        //            //    lbladd.Visible = true;
        //            //    lbladd.Text = "Issue Quantity (NOS) cannot be greater than Actual Quantity!";
        //            //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //            //    return;
        //            //}
        //            //if (issuedQtyKgs > actualQtyKgs)
        //            //{
        //            //    lbladd.Visible = true;
        //            //    lbladd.Text = "Issue Quantity (KGS) cannot be greater than Actual Quantity!";
        //            //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //            //    return;
        //            //}



        //            // Fetch material type details
        //            string MATTYPE = "", RMWEIGHT = "", parttype = "";
        //            string GRD_qry = "SELECT TOP 1 MATERIAL_TYPE, RM_WEIGHT, TYPE FROM PART_MASTER WHERE PART_NO = @Partno";

        //            using (SqlConnection con = new SqlConnection(connectionString))
        //            {
        //                using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
        //                {
        //                    cmd.Parameters.AddWithValue("@Partno", partNo);
        //                    con.Open();
        //                    SqlDataReader rdr = cmd.ExecuteReader();

        //                    if (rdr.Read())
        //                    {
        //                        MATTYPE = rdr["MATERIAL_TYPE"].ToString();
        //                        RMWEIGHT = rdr["RM_WEIGHT"].ToString();
        //                        parttype = rdr["TYPE"].ToString();
        //                    }
        //                    rdr.Close();
        //                }
        //            }

        //            // Adjust issue quantities based on material type
        //            //if (parttype == "RAW MATERIAL")
        //            //{
        //            //    decimal adjustedQty = 0;
        //            //    if (MATTYPE == "COIL")
        //            //    {
        //            //        adjustedQty = Convert.ToDecimal(issueQtyKgs);
        //            //        txtWeightkgen.Text = Math.Round(adjustedQty).ToString();


        //            //        issueQty = Convert.ToDecimal(txtWeighten.Text).ToString();
        //            //        issueQtyKgs = Math.Round(adjustedQty).ToString();
        //            //    }
        //            //    else if (MATTYPE == "SHEET")
        //            //    {

        //            //        adjustedQty = Convert.ToDecimal(issueQty) * Convert.ToDecimal(RMWEIGHT);
        //            //        txtWeightkgen.Text = Math.Round(adjustedQty).ToString();


        //            //        issueQty = Convert.ToDecimal(issueQty).ToString();
        //            //        issueQtyKgs = Math.Round(adjustedQty).ToString();
        //            //    }
        //            //}



        //            //if (parttype == "RAW MATERIAL")
        //            //{
        //            //    decimal inputqty = 0;
        //            //    if (MATTYPE == "COIL")
        //            //    {
        //            //        //txtinputqty.Text = inputqty.ToString();
        //            //        inputqty = (Convert.ToDecimal(issueQtyKgs));
        //            //        txtWeightkgen.Text = Math.Round(inputqty).ToString();


        //            //    }

        //            //    if (MATTYPE == "SHEET")
        //            //    {
        //            //        //inputqty = ((Convert.ToDecimal(_sweighten)) / (Convert.ToDecimal(RMWEIGHT)));
        //            //        //txtWeightkgen.Text = Math.Round(inputqty).ToString();

        //            //        inputqty = ((Convert.ToDecimal(issueQty)) * (Convert.ToDecimal(RMWEIGHT)));
        //            //        txtWeightkgen.Text = Math.Round(inputqty).ToString();

        //            //        if (MATTYPE == "OTHERS")
        //            //        {
        //            //            //inputqty = ((Convert.ToDecimal(_sweighten)) / (Convert.ToDecimal(RMWEIGHT)));
        //            //            //txtWeightkgen.Text = Math.Round(inputqty).ToString();

        //            //            inputqty = (Convert.ToDecimal(issueQtyKgs));
        //            //            txtWeightkgen.Text = Math.Round(inputqty).ToString();
        //            //        }
        //            //    }
        //            //    else
        //            //    {
        //            //        decimal inputqty1 = 0;
        //            //        inputqty1 = (Convert.ToDecimal(txtWeighten.Text));
        //            //        txtWeightkgen.Text = Math.Round(inputqty1).ToString();
        //            //    }

        //            //    issuedQty = Convert.ToDecimal(txtWeighten.Text) ; 
        //            //    issuedQtyKgs = Convert.ToDecimal(txtWeightkgen.Text);

        //            //    // Check if the item already exists in GridView2 before adding

        //            //    // Check if the item already exists in GridView2 before adding
        //            //    bool itemExists = dt.AsEnumerable().Any(rowItem => rowItem.Field<string>("BATCH_NO") == batchNo);

        //            //    if (!itemExists)
        //            //    {
        //            //        dt.Rows.Add(partNo, partName, batchNo, actualQty, actualQtyKgs, issuedQty, issuedQtyKgs);
        //            //    }
        //            //}


        //            decimal inputqty = 0;
        //            decimal inputqty1 = 0;

        //            if (parttype == "RAW MATERIAL")
        //            {
        //                if (MATTYPE == "COIL")
        //                {
        //                    inputqty = Convert.ToDecimal(issueQtyKgs);
        //                }
        //                else if (MATTYPE == "SHEET")
        //                {
        //                    inputqty = Convert.ToDecimal(issueQty) * Convert.ToDecimal(RMWEIGHT);
        //                }
        //                else if (MATTYPE == "OTHERS")
        //                {
        //                    inputqty = Convert.ToDecimal(issueQty);
        //                    issuedQtyKgs = Convert.ToDecimal(inputqty);
        //                }
        //                else
        //                {
        //                    inputqty1 = Convert.ToDecimal(txtWeighten.Text);
        //                }
        //            }
        //            else
        //            {
        //                // For non-RAW MATERIAL, use the same logic as RAW MATERIAL
        //                inputqty = Convert.ToDecimal(issueQty); // Adjust logic as per your requirements
        //                issuedQtyKgs = Convert.ToDecimal(inputqty);
        //            }

        //            // Assign calculated values
        //            txtWeightkgen.Text = Math.Round(inputqty > 0 ? inputqty : inputqty1).ToString();
        //            issuedQty = Convert.ToDecimal(txtWeighten.Text);
        //            issuedQtyKgs = Convert.ToDecimal(txtWeightkgen.Text);

        //            string pono = dd_ponumber.SelectedValue;
        //            GetRecordCountAndUpdateLabel(pono);

        //            //decimal cumulativeIssuedQtyKgs = 0; // Initialize sum

        //            //// Step 1: Loop through GridView2 and sum the existing ISSUED_QTY_KGS
        //            //foreach (GridViewRow gvRow in GridView2.Rows) // Rename 'row' to 'gvRow'
        //            //{
        //            //    System.Web.UI.WebControls.TextBox txtQtyKgsEn = (System.Web.UI.WebControls.TextBox)gvRow.FindControl("txtqtykgen"); // Get the textbox
        //            //    if (txtQtyKgsEn != null && !string.IsNullOrEmpty(txtQtyKgsEn.Text))
        //            //    {
        //            //        cumulativeIssuedQtyKgs += Convert.ToDecimal(txtQtyKgsEn.Text); // Add to total
        //            //    }
        //            //}

        //            //// Step 2: Add the newly entered issuedQtyKgs
        //            //cumulativeIssuedQtyKgs += issuedQtyKgs;

        //            //// Step 3: Fetch PO_BALQTY from the database
        //            //decimal balq = 0;
        //            //string GRD_qry1 = "SELECT PO_BALQTY FROM PURCHASE_ORDERDETAILS WHERE PO_PART_NO = @Partno AND PO_NO=@Pono";

        //            //using (SqlConnection con = new SqlConnection(connectionString))
        //            //{
        //            //    using (SqlCommand cmd = new SqlCommand(GRD_qry1, con))
        //            //    {
        //            //        cmd.Parameters.AddWithValue("@Partno", txtPartNo.Text);
        //            //        cmd.Parameters.AddWithValue("@Pono", pono);
        //            //        con.Open();
        //            //        using (SqlDataReader rdr = cmd.ExecuteReader())
        //            //        {
        //            //            if (rdr.Read() && rdr["PO_BALQTY"] != DBNull.Value)
        //            //            {
        //            //                balq = Convert.ToDecimal(rdr["PO_BALQTY"]);
        //            //            }
        //            //        }
        //            //    }
        //            //}

        //            //// Step 4: Check if cumulative issued quantity exceeds the PO_BALQTY
        //            //if (cumulativeIssuedQtyKgs > balq)
        //            //{
        //            //    lbladd.Visible = true;
        //            //    lbladd.Text = "Total issued quantity exceeds the available PO quantity!";
        //            //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //            //    return;
        //            //}



        //            // Check if the item already exists in GridView2 before adding
        //            bool itemExists = dt.AsEnumerable().Any(rowItem => rowItem.Field<string>("BATCH_NO") == batchNo);

        //            if (!itemExists)
        //            {
        //                dt.Rows.Add(partNo, partName, batchNo, actualQty, actualQtyKgs, issuedQty, issuedQtyKgs);
        //            }
        //        }
        //    }
        //    // Store updated DataTable in session and bind to GridView2
        //    Session["GridView2Data"] = dt;

        //    GridView2.DataSource = dt;
        //    GridView2.DataBind();
        //    Save.Enabled = true;

        //    // Hide gvDetails and show modal
        //    gvDetails.Visible = false;
        //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //}




        protected void ed_Command(object sender, CommandEventArgs e)
        {
            txtWeight.Text = "";
            dd_inputPartNo.Items.Clear();
            //dd_inputPartNo.SelectedIndex = 0;

            lbladd.Visible = false;

            EditGridView.DataSource = "";
            EditGridView.DataBind();


            LinkButton lb = sender as LinkButton;
            GridViewRow row1 = lb.NamingContainer as GridViewRow;

            txtpono.Text = row1.Cells[1].Text.Trim();        // PO NO
            GetRecordCountAndUpdateLabel(txtpono.Text);
            txtprno.Text = row1.Cells[2].Text.Trim();        // PR NO
            txtPartNo.Text = row1.Cells[3].Text.Trim();      // INPUT PART NO
            txtQuantity.Text = row1.Cells[8].Text.Trim();    // Quantity
            txtrate.Text = row1.Cells[9].Text.Trim();        // Rate
            txtsgstPer.Text = row1.Cells[10].Text.Trim();    // SGST
            txtcgstPer.Text = row1.Cells[11].Text.Trim();    // CGST
            txtigstPer.Text = row1.Cells[12].Text.Trim();    // IGST

            string inputpartno = dd_inputPartNo.SelectedValue;

            //string qry = "Select DISTINCT [PART_NO] From [PART_MASTER] ";
            //SqlDataReader rdr = Utilities.executeQuery(qry);
            //if (rdr.HasRows)
            //{
            //    dd_inputPartNo.DataSource = rdr;
            //    dd_inputPartNo.DataTextField = "PART_NO";
            //    dd_inputPartNo.DataValueField = "PART_NO";
            //    dd_inputPartNo.DataBind();
            //}

            ddlinput();
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }

        protected void EditGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {

        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                foreach (GridViewRow row in gvDetails.Rows) // Ensure you are iterating the correct GridView
                {
                    lbladd.Visible = false;
                    System.Web.UI.WebControls.CheckBox chk = row.FindControl("chkSelect") as System.Web.UI.WebControls.CheckBox; // ✅ Explicitly find CheckBox inside EditGridView

                    if (chk != null && chk.Checked)
                    {
                        System.Web.UI.WebControls.TextBox txtinPartNo = row.FindControl("txtinputpartno") as System.Web.UI.WebControls.TextBox;
                        string _sinputpartno = txtPartNo != null ? txtinPartNo.Text.Trim() : "";
                        // ✅ Get Part Name
                        System.Web.UI.WebControls.TextBox txtPartName = row.FindControl("txtpartname") as System.Web.UI.WebControls.TextBox;
                        string _spartname = txtPartName != null ? txtPartName.Text.Trim() : "";

                        // ✅ Get Batch No
                        System.Web.UI.WebControls.TextBox txtBatch = row.FindControl("txtbatch") as System.Web.UI.WebControls.TextBox;
                        string batch = txtBatch != null ? txtBatch.Text.Trim() : "";

                        // ✅ Get Weight (QTY column in your GridView)
                        System.Web.UI.WebControls.TextBox txtWeight = row.FindControl("txtqty") as System.Web.UI.WebControls.TextBox;
                        string _sweight = txtWeight != null ? txtWeight.Text.Trim() : "";

                        // ✅ Get Weight (QTY column in your GridView)
                        System.Web.UI.WebControls.TextBox txtWeightkg = row.FindControl("txtqtykg") as System.Web.UI.WebControls.TextBox;
                        string _sweightkg = txtWeightkg != null ? txtWeightkg.Text.Trim() : "";


                        // ✅ Get Weight (QTY column in your GridView)
                        System.Web.UI.WebControls.TextBox txtWeighten = row.FindControl("txtqtyen") as System.Web.UI.WebControls.TextBox;
                        string _sweighten = txtWeighten != null ? txtWeighten.Text.Trim() : "";

                        // ✅ Get Weight (QTY column in your GridView)
                        System.Web.UI.WebControls.TextBox txtWeightkgen = row.FindControl("txtqtykgen") as System.Web.UI.WebControls.TextBox;
                        string _sweightkgen = txtWeightkgen != null ? txtWeightkgen.Text.Trim() : "";




                        //if (!string.IsNullOrEmpty(_sweight) && !string.IsNullOrEmpty(_sweighten))
                        //{
                        //    if (Convert.ToDecimal(_sweighten) > Convert.ToDecimal(_sweight))
                        //    {
                        //        // Show an error message or handle the condition
                        //        //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Issue Weight cannot be greater than Actual Weight!');", true);
                        //        chk.Checked = false;
                        //        lbladd.Visible = true;
                        //        lbladd.Text = "Issue Weight cannot be greater than Actual Weight";
                        //        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                        //        return;
                        //    }
                        //}

                        //if (!string.IsNullOrEmpty(_sweightkg) && !string.IsNullOrEmpty(_sweightkgen))
                        //{
                        //    if (Convert.ToDecimal(_sweightkgen) > Convert.ToDecimal(_sweightkg))
                        //    {
                        //        // Show an error message or handle the condition
                        //        //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Issue Nos cannot be greater than Actual Nos!');", true);
                        //        chk.Checked = false;
                        //        lbladd.Visible = true;

                        //        lbladd.Text = "Issue Nos cannot be greater than Actual Nos";
                        //        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                        //        return;
                        //    }
                        //}

                        // STOCK 

                        String MATTYPE = ""; String RMWEIGHT = ""; String parttype = "";
                        string GRD_qry = "SELECT top 1  *   FROM PART_MASTER WHERE  PART_NO = @Partno";
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(GRD_qry, con))
                            {
                                cmd.Parameters.AddWithValue("@Partno", _sinputpartno);

                                con.Open();
                                SqlDataReader rdr = cmd.ExecuteReader();

                                while (rdr.Read())
                                {
                                    MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                                    RMWEIGHT = rdr["RM_WEIGHT"].ToString();
                                    parttype = rdr["type"].ToString();
                                    //SCARBWT = rdr["SCRAP_WEIGHT"].ToString();
                                    //YIELD = rdr["YIELD_QUANTITY"].ToString();
                                }
                                rdr.Close();
                            }
                        }

                        if (parttype == "RAW MATERIAL")
                        {
                            decimal inputqty = 0;
                            if (MATTYPE == "COIL")
                            {
                                //txtinputqty.Text = inputqty.ToString();
                                inputqty = (Convert.ToDecimal(_sweightkgen));
                                txtWeightkgen.Text = Math.Round(inputqty).ToString();
                            }
                            decimal inputqty1 = 0;
                            if (MATTYPE == "SHEET")
                            {
                                //inputqty = ((Convert.ToDecimal(_sweighten)) / (Convert.ToDecimal(RMWEIGHT)));
                                //txtWeightkgen.Text = Math.Round(inputqty).ToString();

                                inputqty1 = ((Convert.ToDecimal(_sweighten)) * (Convert.ToDecimal(RMWEIGHT)));
                                txtWeightkgen.Text = Math.Round(inputqty1).ToString();
                            }
                            if (MATTYPE == "OTHERS")
                            {
                                //inputqty = ((Convert.ToDecimal(_sweighten)) / (Convert.ToDecimal(RMWEIGHT)));
                                //txtWeightkgen.Text = Math.Round(inputqty).ToString();

                                inputqty = (Convert.ToDecimal(_sweighten));
                                txtWeightkgen.Text = Math.Round(inputqty).ToString();
                            }
                        }
                        else
                        {
                            decimal inputqty = 0;
                            inputqty = (Convert.ToDecimal(_sweighten));
                            txtWeightkgen.Text = Math.Round(inputqty).ToString();
                        }
                        if (!string.IsNullOrEmpty(_sweight) && !string.IsNullOrEmpty(_sweighten))
                        {
                            if (Convert.ToDecimal(_sweighten) > Convert.ToDecimal(_sweight))
                            {
                                // Show an error message or handle the condition
                                //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Issue Weight cannot be greater than Actual Weight!');", true);
                                chk.Checked = false;
                                lbladd.Visible = true;
                                lbladd.Text = "Issue Weight cannot be greater than Actual Weight";
                                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                return;
                            }
                        }

                        if (!string.IsNullOrEmpty(_sweightkg) && !string.IsNullOrEmpty(_sweightkgen))
                        {
                            if (Convert.ToDecimal(_sweightkgen) > Convert.ToDecimal(_sweightkg))
                            {
                                // Show an error message or handle the condition
                                //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('Issue Nos cannot be greater than Actual Nos!');", true);
                                chk.Checked = false;
                                lbladd.Visible = true;

                                lbladd.Text = "Issue Nos cannot be greater than Actual Nos";
                                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                                return;
                            }
                        }
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                        //Save.Enabled = true;
                    }
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }

        }


        protected void dd_inputPartNo_SelectedIndexChanged1(object sender, EventArgs e)
        {
            lbladd.Visible = false;
            gvDetails.Visible = false;
            GridView4.Visible = false;

            if (dd_inputPartNo.SelectedItem.Text.Trim() == "Select Part No")
            {
                lbladd.Text = "Select Input Part No!";
                dd_inputPartNo.Focus();
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                return;
            }

            string[] str = dd_inputPartNo.SelectedItem.ToString().Split('|');
            string PartNo = str[0].Trim();
            string PartName = str[1].Trim();
            string partType = "";

            // Get part type
            //string typeQuery = "select type from PART_MASTER where PART_NO = @PartNo";
            //using (SqlCommand typeCmd = new SqlCommand(typeQuery, con))
            //{
            //    typeCmd.Parameters.AddWithValue("@PartNo", PartNo);
            //    con.Open();
            //    object result = typeCmd.ExecuteScalar();
            //    con.Close();

            //    if (result != null)
            //    {
            //        partType = result.ToString().Trim().ToUpper();
            //    }
            //}
            // Check if batch exists for the part
            bool hasBatch = false;
            string batchCheckQuery = "SELECT COUNT(*) FROM STORE_TRANSACTION WHERE PART_NO = @PartNo AND BATCH_NO IS NOT NULL AND BATCH_NO != ''";
            using (SqlCommand batchCmd = new SqlCommand(batchCheckQuery, con))
            {
                batchCmd.Parameters.AddWithValue("@PartNo", PartNo);
                con.Open();
                int batchCount = Convert.ToInt32(batchCmd.ExecuteScalar());
                con.Close();

                if (batchCount > 0)
                {
                    hasBatch = true;
                }
            }
            // Prepare query
            string query = "";
            if (hasBatch)
            {
                // If batch exists, fetch from STORE_TRANSACTION
                query = "SELECT * FROM STORE_TRANSACTION WHERE PART_NO = @PartNo AND STATUS = 'OPEN' AND QTY != '0' AND BATCH_NO IS NOT NULL";
            }
            else
            {
                // If no batch, proceed with existing part type logic
                query = "SELECT s.PART_ID, pm.PART_NAME, s.QTY, s.QTY_KG ,s.QTY AS QTYES, s.QTY_KG AS QTYS FROM STOCK s " +
        "JOIN PART_MASTER pm ON s.PART_ID = pm.PART_NO " +
        "WHERE s.PART_ID = @PartNo AND pm.PART_NAME = @PART_NAME AND s.QTY != '0'";
            }

            // Load and bind data
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PartNo", PartNo);
                cmd.Parameters.AddWithValue("@PART_NAME", PartName);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbladd.Visible = false; // Hide if data is available
                    lbladd.Text = "";

                    if (hasBatch)
                    {
                        gvDetails.DataSource = ds;
                        gvDetails.DataBind();
                        gvDetails.Visible = true;
                        gvDetails1.Visible = false;
                    }
                    else if (!hasBatch)
                    {
                        gvDetails1.DataSource = ds;
                        gvDetails1.DataBind();
                        gvDetails1.Visible = true;
                        gvDetails.Visible = false;
                    }
                }
                else
                {
                    lbladd.Visible = true;
                    lbladd.Text = "No data found.";
                }
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        }

        //protected void dd_inputPartNo_SelectedIndexChanged1(object sender, EventArgs e)
        //{
        //    lbladd.Visible = true;

        //    if (dd_inputPartNo.SelectedItem.Text.Trim() == "Select Part No")
        //    {
        //        lbladd.Text = "Select Input Part No!";
        //        dd_inputPartNo.Focus();
        //        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //        return;
        //    }


        //    string inputPartNo = dd_inputPartNo.SelectedValue;
        //    string[] str = dd_inputPartNo.SelectedItem.ToString().Split('|');
        //    string PartNo = str[0].Trim();
        //    string PartName = str[1].Trim();
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("select * from STORE_TRANSACTION where PART_NO = '" + PartNo + "' AND STATUS = 'OPEN' and QTY != '0'  ", con);
        //    SqlDataAdapter da = new SqlDataAdapter(cmd);
        //    DataSet ds = new DataSet();
        //    da.Fill(ds);
        //    con.Close();
        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        gvDetails.DataSource = ds;
        //        gvDetails.DataBind();
        //        gvDetails.Visible = true;
        //        //savePrint.Visible = true;
        //        //clear.Visible = true;

        //    }
        //    else
        //    {
        //        //lbalert.Visible = true;
        //        //lbalert.Text = Alerts.Notfound;
        //        gvDetails.Visible = false;
        //    }


        //    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
        //}

        protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                // Retrieve DataTable from Session
                DataTable dt = Session["GridView2Data"] as DataTable;
                if (dt != null && rowIndex >= 0 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex); // Remove the row
                    Session["GridView2Data"] = dt; // Update Session

                    GridView2.DataSource = dt;
                    GridView2.DataBind(); // Rebind GridView2
                }
                Save.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
            }
        }

        protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Retrieve the part type (MATTYPE) from your data source

                string PartNo = DataBinder.Eval(e.Row.DataItem, "PART_NO")?.ToString();

                string GRD_qry = "SELECT top 1  *   FROM PART_MASTER WHERE  PART_NO = @Partno";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd1 = new SqlCommand(GRD_qry, con))
                    {
                        cmd1.Parameters.AddWithValue("@Partno", PartNo);

                        con.Open();
                        SqlDataReader rdr = cmd1.ExecuteReader();

                        while (rdr.Read())
                        {
                            partype.Text = rdr["MATERIAL_TYPE"].ToString();

                        }
                        rdr.Close();
                    }
                }


                // Find the textboxes
                System.Web.UI.WebControls.TextBox txtqtyen = (System.Web.UI.WebControls.TextBox)e.Row.FindControl("txtqtyen");  // Issue in NOS
                System.Web.UI.WebControls.TextBox txtqtykgen = (System.Web.UI.WebControls.TextBox)e.Row.FindControl("txtqtykgen"); // Issue in KGS

                // Enable/disable based on material type
                if (partype.Text == "COIL")
                {
                    txtqtykgen.Enabled = true;
                    txtqtyen.Enabled = false;
                }
                else
                {
                    txtqtykgen.Enabled = false;
                    txtqtyen.Enabled = true;
                }
            }
        }

        protected void gvDetails_RowDataBound1(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                System.Web.UI.WebControls.TextBox txtqtyen1 = (System.Web.UI.WebControls.TextBox)e.Row.FindControl("txtqtyen1");

                //TextBox txtqtyen1 = (TextBox)e.Row.FindControl("txtqtyen1");

                txtqtyen1.Enabled = true;

            }

        }
        protected void GridView2_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                // Retrieve DataTable from Session
                DataTable dt = Session["GridView4Data"] as DataTable;
                if (dt != null && rowIndex >= 0 && rowIndex < dt.Rows.Count)
                {


                    dt.Rows.RemoveAt(rowIndex); // Remove the row
                    Session["GridView4Data"] = dt; // Update Session

                    GridView4.DataSource = dt;
                    GridView4.DataBind(); // Rebind GridView2



                }
                Save.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);

            }
        }
        protected void viewgrid()
        {

            string pono = dd_ponumber.SelectedValue;
            GetRecordCountAndUpdateLabel(pono);

            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From [SERVICEDC_INPUTPART]  Where [PART_NO] ='" + lblInputPartNo.Text.ToString() + "' AND PO_NO= '" + pono + "' ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();
                GridView1.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridView1.DataSource = ds;
                GridView1.DataBind();
                int columncount = GridView1.Rows[0].Cells.Count;
                GridView1.Rows[0].Cells.Clear();
                GridView1.Rows[0].Cells.Add(new TableCell());
                GridView1.Rows[0].Cells[0].ColumnSpan = columncount;
                GridView1.Rows[0].Cells[0].Text = "No Records Found";
            }
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string BATCHNO = GridView1.DataKeys[e.RowIndex]["BATCH_NO"]?.ToString();
            string INPUT_PARTNO = GridView1.DataKeys[e.RowIndex]["INPUT_PARTNO"]?.ToString();
            string pono = dd_ponumber.SelectedValue;


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query;

                // Check if BATCHNO is null or empty
                if (!string.IsNullOrEmpty(BATCHNO))
                {
                    // If BATCHNO is present, use this query
                    query = "DELETE FROM SERVICEDC_INPUTPART WHERE PO_NO = @PO_NO AND BATCH_NO = @inpart";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@inpart", BATCHNO);
                        cmd.Parameters.AddWithValue("@PO_NO", pono);

                        try
                        {
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            viewgrid();
                            GetRecordCountAndUpdateLabel(pono); // Update record count label
                            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showviewModal();", true);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                            // Optionally show error on UI
                        }
                    }
                }
                else
                {
                    // If BATCHNO is empty, use this query
                    query = "DELETE FROM SERVICEDC_INPUTPART WHERE PO_NO = @PO_NO AND INPUT_PARTNO = @inpart";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@inpart", INPUT_PARTNO);
                        cmd.Parameters.AddWithValue("@PO_NO", pono);

                        try
                        {
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            viewgrid();
                            GetRecordCountAndUpdateLabel(pono); // Update record count label
                            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showviewModal();", true);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                            // Optionally show error on UI
                        }
                    }
                }


            }
        }
        //protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    string BATCHNO = GridView1.DataKeys[e.RowIndex].Value.ToString();
        //    string pono = dd_ponumber.SelectedValue;
        //    GetRecordCountAndUpdateLabel(pono);

        //    // Connection string from Web.config
        //    //string connectionString = ConfigurationManager.ConnectionStrings["YourConnectionString"].ConnectionString;

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        string query = "DELETE FROM SERVICEDC_INPUTPART WHERE PO_NO = @PO_NO and BATCH_NO=@inpart";

        //        using (SqlCommand cmd = new SqlCommand(query, conn))
        //        {
        //            cmd.Parameters.AddWithValue("@inpart", BATCHNO);
        //            cmd.Parameters.AddWithValue("@PO_NO", pono);

        //            try
        //            {
        //                conn.Open();
        //                int rowsAffected = cmd.ExecuteNonQuery();

        //                viewgrid();

        //                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showviewModal();", true);
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle error (logging, showing a message, etc.)
        //                Console.WriteLine("Error: " + ex.Message);
        //            }
        //            GetRecordCountAndUpdateLabel(pono);
        //        }
        //    }
        //}

        protected void Preview_Click(object sender, EventArgs e)
        {
            string pono = dd_ponumber.SelectedValue;
            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From [SERVICEDC_INPUTPART]  Where  PO_NO= '" + pono + "' ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                previewgrid.DataSource = ds;
                previewgrid.DataBind();
                previewgrid.Visible = true;
            }
            else
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                previewgrid.DataSource = ds;
                previewgrid.DataBind();
                int columncount = previewgrid.Rows[0].Cells.Count;
                previewgrid.Rows[0].Cells.Clear();
                previewgrid.Rows[0].Cells.Add(new TableCell());
                previewgrid.Rows[0].Cells[0].ColumnSpan = columncount;
                previewgrid.Rows[0].Cells[0].Text = "No Records Found";
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showpreviewModal();", true);
        }

        protected void btnModalCloseClear_Click(object sender, EventArgs e)
        {
            gvDetails.DataSource = null;
            gvDetails.DataBind();

            GridView2.DataSource = null;
            GridView2.DataBind();

            gvDetails1.DataSource = null;
            gvDetails1.DataBind();

            GridView4.DataSource = null;
            GridView4.DataBind();

            Session.Remove("GridView4Data");
            Session["GridView4Data"] = null;

            Session.Remove("GridView2Data");
            Session["GridView2Data"] = null;

            dd_inputPartNo.ClearSelection();
            lbladd.Text = "";

            // Hide blinking message when closing modal
            lbladd.Visible = false;
        }
    }
}