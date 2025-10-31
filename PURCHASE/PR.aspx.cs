using HSMI_E2MS;
using Microsoft.Reporting.WebForms;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace IERP
{
    public partial class PR : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        private System.Data.DataSet DsReport;
        private object SqlServerTypes;
        private string barcode_value;
        private Bitmap barcodeInBitmap;

        LocalReport viewer = new LocalReport();

        public byte[] barcodeInBytes;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
            btnSave.Visible = false;
            if (!IsPostBack)
            {
                prtype();
                LoadPartNo();
                ViewState["GridData"] = CreateTable();
                //DetailGrid();
                ddlPartno_name.Focus();
                //monthbudget();
                budgetfin();
                currency();

            }
            //if (lbusedbudget.Text == "")
            //{
            //    Add.Visible = false;
            //    lbl_dcerror.Text = "No amount is available to generate PR";
            //}
            if (ddlPartno_name.SelectedIndex == 0)
            {
                Add.Visible = false;
                clear.Visible = false;
            }
            Add.Visible = true;
            lblval.Visible = false;
            lbl_dcerror.Visible = false;
            prser();

            DetailGrid();
        }
        public void currency()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,(CURRENCY + ' | ' + SYMBOL) as CURR_SYM   from CURRENCY_LIST", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlcur.DataSource = dt2;
            ddlcur.DataBind();
            con.Close();
        }

        private void budgetfin()
        {
            if (!IsPostBack)
            {
                try
                {
                    string query = "SELECT DIVISION FROM BUDGET_DETAILS where DEPARTMENT='" + lbldep.Text + "' ";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader();
                           fin.DataSource = rdr;
                            fin.DataTextField = "DIVISION";
                            fin.DataValueField = "DIVISION";
                            fin.DataBind();
                            rdr.Close();
                        }
                    }
                    fin.Items.Insert(0, new ListItem("Select Division", ""));
                }
                catch (Exception ex)
                {

                }
            }
        }

        public void monthbudget()
        {
            string currentmonth = DateTime.Now.ToString("MMM");

            string FINBUD = fin.SelectedItem.ToString();

            if (currentmonth == "Jan")
            {
                string totalbudget_qry = "SELECT JAN_PLAN,JAN_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["JAN_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["JAN_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Feb")
            {
                string totalbudget_qry = "SELECT FEB_PLAN,FEB_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["FEB_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["FEB_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Mar")
            {
                string totalbudget_qry = "SELECT MAR_PLAN,MAR_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["MAR_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["MAR_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Apr")
            {
                string totalbudget_qry = "SELECT APRIL_PLAN,APRIL_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["APRIL_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["APRIL_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "May")
            {
                string totalbudget_qry = "SELECT MAY_PLAN,MAY_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["MAY_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["MAY_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Jun")
            {
                string totalbudget_qry = "SELECT JUNE_PLAN,JUNE_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["JUNE_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["JUNE_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Jul")
            {
                string totalbudget_qry = "SELECT JULY_PLAN,JULY_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["JULY_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["JULY_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Aug")
            {
                string totalbudget_qry = "SELECT AUG_PLAN,AUG_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["AUG_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["AUG_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Sep")
            {
                string totalbudget_qry = "SELECT SEP_PLAN,SEP_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["SEP_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["SEP_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Oct")
            {
                string totalbudget_qry = "SELECT OCT_PLAN,OCT_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["OCT_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["OCT_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Nov")
            {
                string totalbudget_qry = "SELECT NOV_PLAN,NOV_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["NOV_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["NOV_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
            else if (currentmonth == "Dec")
            {
                string totalbudget_qry = "SELECT DEC_PLAN,DEC_ACTUAL FROM BUDGET_DETAILS WHERE DEPARTMENT ='" + lbldep.Text + "'  and DIVISION = '" + FINBUD + "' ";
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, sqlcon))
                    {
                        sqlcon.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lbtotalbudget.Text = reader["DEC_PLAN"].ToString();
                            decimal totalbudget = Convert.ToDecimal(lbtotalbudget.Text);
                            lbusedbudget.Text = reader["DEC_ACTUAL"].ToString();
                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            decimal actualbudget = (totalbudget - usedbudget);
                            lbavlbudget.Text = actualbudget.ToString();
                        }
                        sqlcon.Close();
                    }
                }
            }
        }
        public void prtype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,PR_TYPE  from TYPES_DETAIL WHERE  PR_TYPE IS NOT NULL ", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlPRType.DataSource = dt2;
            ddlPRType.DataBind();
            con.Close();
        }

        private void LoadPartNo()
        {
            if (!IsPostBack)
            {
                try
                {
                    string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER where type!='PART'";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader();
                            ddlPartno_name.DataSource = rdr;
                            ddlPartno_name.DataTextField = "Part_No_Name";
                            ddlPartno_name.DataValueField = "Part_No_Name";
                            ddlPartno_name.DataBind();
                            rdr.Close();
                        }
                    }
                    ddlPartno_name.Items.Insert(0, new ListItem("Select Part No", ""));
                }
                catch (Exception ex)
                {

                }
            }
        }

        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            string part_type = ddlPRType.SelectedItem.ToString();
            string[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
            string PartNo = str[0].Trim();
            string PartName = str[1].Trim();

            //string PartNo = ddlPartno_name.SelectedValue;
            if (!string.IsNullOrEmpty(PartNo))
            {
                //if (part_type == "REGULAR")
                //{

                string query = "SELECT DISTINCT PRICE,UOM,CHAPTER_HEADING,type FROM PART_MASTER part join PRICE_MASTER price on part.PART_NO = price.PART_NO WHERE part.PART_NO= @PartNo AND part.type!='PART' AND EXPIRY_TO >= convert(varchar, getdate(), 23)";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", PartNo);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            //if (part_type != "SERVICE")
                            //{
                            //    txtrate.Text = reader["PRICE"].ToString();
                            //}
                            //else
                            //{
                            //    txtrate.Text = string.Empty;
                            //}
                            //txtrate.Text = (part_type != "SERVICE") ? reader["PRICE"].ToString() : string.Empty;
                            string ty = reader["type"].ToString();
                            txtrate.Text = reader["PRICE"].ToString();
                            txtuom.Text = reader["UOM"].ToString();
                            txthsncode.Text = reader["CHAPTER_HEADING"].ToString();

                            // Set ReadOnly property based on part type
                            //txtrate.ReadOnly = !(part_type == "SERVICE" || (part_type == "JOBWORK" && ty == "RAW MATERIAL"));
                        }
                        else
                        {
                            // Clear textboxes if no data is found
                            txtrate.Text = string.Empty;
                            txtuom.Text = string.Empty;
                            txthsncode.Text = string.Empty;
                            lbl_dcerror.Visible = true;
                            lbl_dcerror.Text = $"The Given Part No:{PartNo}, Part Name:{PartName} is Expired";

                        }
                        con.Close();
                    }
                }
                //}
                //else
                //{
                //    string query = "SELECT UOM,CHAPTER_HEADING FROM PART_MASTER  WHERE PART_NO= @PartNo";
                //    using (SqlConnection con = new SqlConnection(connectionString))
                //    {
                //        using (SqlCommand cmd = new SqlCommand(query, con))
                //        {
                //            cmd.Parameters.AddWithValue("@PartNo", PartNo);
                //            con.Open();
                //            SqlDataReader reader = cmd.ExecuteReader();

                //            if (reader.Read())
                //            {
                //                //if (part_type != "SERVICE")
                //                //{
                //                //    txtrate.Text = reader["PRICE"].ToString();
                //                //}
                //                //else
                //                //{
                //                //    txtrate.Text = string.Empty;
                //                //}
                //                //txtrate.Text = (part_type != "SERVICE") ? reader["PRICE"].ToString() : string.Empty;




                //                txtrate.ReadOnly = false;
                //                txtuom.Text = reader["UOM"].ToString();
                //                txthsncode.Text = reader["CHAPTER_HEADING"].ToString();

                //                // Set ReadOnly property based on part type
                //                //txtrate.ReadOnly = part_type != "SERVICE";
                //            }
                //            else
                //            {
                //                // Clear textboxes if no data is found
                //                txtrate.Text = string.Empty;
                //                txtuom.Text = string.Empty;
                //                txthsncode.Text = string.Empty;
                //            }

                //            con.Close();

                //        }
                //    }
                //}
            }
            else
            {
                txtrate.Text = string.Empty;
                txtuom.Text = string.Empty;
                txthsncode.Text = string.Empty;
            }


            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }

        }

        protected void btn_clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PR.aspx");
        }

        private DataTable CreateTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PartNo");
            dt.Columns.Add("PartName");
            dt.Columns.Add("PRType");
            //dt.Columns.Add("Document");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("UOM");
            dt.Columns.Add("HSNCode");
            dt.Columns.Add("TotalAmount");
            return dt;
        }

        protected void Add_Click(object sender, EventArgs e)
        {
            if (lbusedbudget.Text == "")
            {
                Add.Visible = false;
                lbl_dcerror.Text = "No amount is available to generate PR";
            }
            if (string.IsNullOrWhiteSpace(txtdate.Text))
            {
                lbl_dcerror.Visible = true;
                lbl_dcerror.Text = "Please Enter Date ";
                lbl_dcerror.Focus();
                return;
            }

            if (ddlPRType.SelectedItem.Text.Trim() == "Select PR Type")
            {
                lbl_dcerror.Text = "Select PR Type!";
                ddlPRType.Focus();
                return;
            }
            if (qty.Text == "")
            {
                lbl_dcerror.Text = "Enter the Quantity!";
                qty.Focus();
                return;
            }
            string curcoun = ""; string cursym = "";

            String[] str1 = ddlcur.SelectedItem.ToString().Split('|');
            curcoun = str1[0].Trim(); //COUNTRY
            cursym = str1[1].Trim(); //SYMBOL 

            // Retrieve data from ViewState
            DataTable dt = (DataTable)ViewState["GridData"];
            String PartNo = "", PartName = "";

            string prtype = ddlPRType.SelectedItem.Text;
            if (prtype == "SERVICE" || prtype == "CASH")
            {
                PartNo = txtman.Text.ToUpper();
                PartName = txtman.Text.ToUpper();

            }
            else
            {

                String[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
                PartNo = str[0].Trim();
                PartName = str[1].Trim();

            }
            decimal quantity = Convert.ToDecimal(qty.Text);
            decimal rate = Convert.ToDecimal(txtrate.Text);
            decimal curprice = Convert.ToDecimal(txtcurvalue.Text); 
            decimal price = rate * quantity * curprice;

            decimal actualavailablebudget;

            decimal totval = Convert.ToDecimal(lbtotalbudget.Text);


            if (decimal.TryParse(lbavlbudget.Text, out actualavailablebudget))
            {
                decimal totalExistingPrice = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalExistingPrice += Convert.ToDecimal(row["TotalAmount"]);
                }

                // Check if adding the new price exceeds the available budget
                decimal newTotal = totalExistingPrice + price;

                string prtype1 = ddlPRType.SelectedItem.Text;
                if (prtype != "JOBWORK")
                {
                    if (newTotal > totval)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('You cannot exceed the total budget.');", true);
                        //return;
                    }

                    if (newTotal > actualavailablebudget)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('You cannot exceed the available budget.');", true);
                        //return;
                    }
                }

                //else
                //{
                    if (dt.Rows.Count > 0)
                    {
                        // Get the PRType of the first row
                        string firstPRType = dt.Rows[0]["PRType"].ToString();

                        // Validate that the new PRType matches the first row's PRType
                        if (ddlPRType.SelectedItem.Text != firstPRType)
                        {
                            // Show error message and stop adding new row
                            ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('PRType must be the same for all rows!');", true);
                            return;
                        }
                    }

                    // Add new row
                    DataRow dr = dt.NewRow();

                if (fin.SelectedItem.Text == "RMH")
                {
                    // rmh should allow duplicate entries
                }
                else
                {
                    bool isDuplicate = dt.AsEnumerable().Any(row => row["PartNo"].ToString().Equals(PartNo, StringComparison.OrdinalIgnoreCase));

                    if (isDuplicate)
                    {
                        if (GridView1.Rows.Count > 0)
                        {
                            btnSave.Visible = true;
                        }
                        else
                        {
                            btnSave.Visible = false;
                        }
                        ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert('This PartNo already exists in the list.');", true);
                        return;
                    }
                }


                //dr["PartNoName"] = ddlPartno_name.SelectedItem.Text;
                dr["PartNo"] = PartNo;
                    dr["PartName"] = PartName;
                    dr["PRType"] = ddlPRType.SelectedItem.Text;
                    //dr["Document"] = hexValue; 
                    dr["Quantity"] = qty.Text;
                    dr["Rate"] = txtrate.Text;
                    dr["UOM"] = txtuom.Text;
                    dr["HSNCode"] = txthsncode.Text;
                    dr["TotalAmount"] = price;
                    dt.Rows.Add(dr);

                    // Bind to GridView and update ViewState
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    ViewState["GridData"] = dt;

                    // Clear input fields after adding
                    //ddlPRType.SelectedIndex = 0;
                    ddlPartno_name.SelectedIndex = 0;
                    qty.Text = string.Empty;
                    txtuom.Text = string.Empty;
                    txtrate.Text = string.Empty;
                    txthsncode.Text = string.Empty;
                    txtman.Text = string.Empty;

                //}
            }
            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }

        private string ConvertPdfToHex(HttpPostedFile file)
        {
            using (var stream = file.InputStream)
            {
                using (var binaryReader = new BinaryReader(stream))
                {
                    byte[] fileBytes = binaryReader.ReadBytes((int)stream.Length);
                    return BitConverter.ToString(fileBytes).Replace("-", "");
                }
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {

            btnSave.Visible = true;
            GridView1.EditIndex = e.NewEditIndex;
            Detail_Grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {

            GridView1.EditIndex = -1;
            Detail_Grid();

            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            btnSave.Visible = true;

            //if (ViewState["GridData"] is DataTable dt)
            //{
            //    // Get the row index being edited
            //    int rowIndex = e.RowIndex;

            //    // Get the updated value from the Quantity TextBox
            //    GridViewRow row = GridView1.Rows[rowIndex];
            //    System.Web.UI.WebControls.TextBox txtQuantity = (System.Web.UI.WebControls.TextBox)row.FindControl("TextBoxQuantity");

            //    if (txtQuantity != null && int.TryParse(txtQuantity.Text, out int updatedQuantity))
            //    {
            //        // Update the DataTable with the new Quantity value
            //        dt.Rows[rowIndex]["Quantity"] = updatedQuantity;

            //        // Reset edit mode
            //        GridView1.EditIndex = -1;

            //        // Save updated DataTable back to ViewState
            //        ViewState["GridData"] = dt;

            //        // Rebind the GridView to reflect changes
            //        Detail_Grid();
            //    }
            //}
            if (ViewState["GridData"] is DataTable dt)
            {
                // Get the row index being edited
                int rowIndex = e.RowIndex;

                // Get the GridViewRow
                GridViewRow row = GridView1.Rows[rowIndex];

                // Find the Quantity TextBox
                //TextBox txtQuantity = (TextBox)row.FindControl("TextBoxQuantity");
                System.Web.UI.WebControls.TextBox txtQuantity = (System.Web.UI.WebControls.TextBox)row.FindControl("TextBoxQuantity");

                if (txtQuantity != null && int.TryParse(txtQuantity.Text, out int updatedQuantity))
                {
                    // Retrieve the Rate value from the DataTable
                    decimal rate = Convert.ToDecimal(dt.Rows[rowIndex]["Rate"]);

                    // Calculate the updated TotalAmount
                    decimal updatedTotalAmount = updatedQuantity * rate;

                    // Update the DataTable
                    dt.Rows[rowIndex]["Quantity"] = updatedQuantity;
                    dt.Rows[rowIndex]["TotalAmount"] = updatedTotalAmount;

                    // Reset edit mode
                    GridView1.EditIndex = -1;

                    // Save updated DataTable back to ViewState
                    ViewState["GridData"] = dt;

                    // Rebind the GridView to reflect changes
                    Detail_Grid();
                }
            }
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["GridData"] is DataTable dt)
            {
                // Delete the row from the DataTable
                dt.Rows[e.RowIndex].Delete();

                // Save updated DataTable back to ViewState
                ViewState["GridData"] = dt;

                // Rebind the GridView to reflect changes
                Detail_Grid();
            }

            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }

        }

        private void Detail_Grid()
        {
            if (ViewState["GridData"] is DataTable dt)
            {
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string nextPRNumber = "";
                //if (FileUpload2.HasFile)
                //{
                // Get the file extension of the uploaded file
                string fileExtension = Path.GetExtension(FileUpload2.FileName).ToLower();

                string hexValue = ConvertPdfToHex(FileUpload2.PostedFile);
                DataTable dt = (DataTable)ViewState["GridData"];

                string curcoun = ""; string cursym = "";

                String[] str1 = ddlcur.SelectedItem.ToString().Split('|');
                curcoun = str1[0].Trim(); //COUNTRY
                cursym = str1[1].Trim(); //SYMBOL 

                if (dt.Rows.Count > 0)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string invdate = txtdate.Text;

                        nextPRNumber = GenerateNextPRNumber(con);
                        foreach (DataRow row in dt.Rows)
                        {
                            string query = "INSERT INTO PR (PR_TYPE, PR_NO, PR_PART_NO, PR_PART_NAME, PR_QTY,PR_BALQTY, PR_UOM, PR_RATE, PR_HSNCODE, PR_ASSAMT, PR_STATUS, PR_DOCUPLOAD, PR_USERSTAMP, PR_TIMESTAMP,PR_CREATEDBY,PR_DEPARTMENT,PR_DIVISION,PR_DATE,PR_CURSYM,PR_CURVALUE) " +
                                           "VALUES (@PRType, @PRNo, @PartNo, @PartName, @Quantity,@Quantity, @UOM, @Rate, @HSNCode, @Total, @Status, @DocumentHex, @Userstamp, @Timestamp, @Userstamp,@DEPARTMENT,@DIVISION,@prdate,@PRCURSYM,@PRCURVALUE)";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@PRType", row["PRType"]);
                                cmd.Parameters.AddWithValue("@PRNo", nextPRNumber);
                                cmd.Parameters.AddWithValue("@PartNo", row["PartNo"]);
                                cmd.Parameters.AddWithValue("@PartName", row["PartName"]);
                                cmd.Parameters.AddWithValue("@DocumentHex", hexValue);
                                cmd.Parameters.AddWithValue("@Quantity", row["Quantity"]);
                                cmd.Parameters.AddWithValue("@UOM", row["UOM"].ToString().ToUpper());
                                cmd.Parameters.AddWithValue("@Rate", row["Rate"]);
                                cmd.Parameters.AddWithValue("@HSNCode", row["HSNCode"]);
                                //cmd.Parameters.AddWithValue("@Total", total);
                                cmd.Parameters.AddWithValue("@Total", row["TotalAmount"]);
                                cmd.Parameters.AddWithValue("@Status", "OPEN");
                                cmd.Parameters.AddWithValue("@DEPARTMENT", lbldep.Text.ToString().Trim());
                                cmd.Parameters.AddWithValue("@DIVISION", fin.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text.ToString().Trim());
                                cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                 cmd.Parameters.AddWithValue("@prdate", invdate); 
                                    cmd.Parameters.AddWithValue("@PRCURSYM", curcoun);
                                cmd.Parameters.AddWithValue("@PRCURVALUE", txtcurvalue.Text);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        con.Close();
                        decimal prAssamt = 0;
                        string chk_qry = "SELECT SUM(PR_ASSAMT) AS TotalAmount FROM PR WHERE PR_NO = @PRNo";

                        using (SqlConnection sqlcon = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(chk_qry, sqlcon))
                            {
                                cmd.Parameters.AddWithValue("@PRNo", nextPRNumber);
                                sqlcon.Open();

                                SqlDataReader rdr = cmd.ExecuteReader();
                                if (rdr.Read())
                                {
                                    // Use alias or index to get the aggregated value
                                    prAssamt = rdr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalAmount"]) : 0;
                                }
                                sqlcon.Close();
                            }


                            if (prAssamt == 0)
                            {
                                string del = "DELETE FROM PR WHERE PR_NO = @PRNo";
                                using (SqlCommand delCmd = new SqlCommand(del, sqlcon))
                                {
                                    delCmd.Parameters.AddWithValue("@PRNo", nextPRNumber);
                                    sqlcon.Open();
                                    delCmd.ExecuteNonQuery();
                                    sqlcon.Close();
                                }
                            }
                            else
                            {

                                // Update query to set PR_TOTAL_AMT
                                string updtotalamt = "UPDATE PR SET PR_TOTAL_AMT = @PR_TOTAL_AMT WHERE PR_NO = @PRNo";

                                using (SqlCommand up_cmd = new SqlCommand(updtotalamt, sqlcon))
                                {
                                    up_cmd.Parameters.AddWithValue("@PR_TOTAL_AMT", prAssamt);
                                    up_cmd.Parameters.AddWithValue("@PRNo", nextPRNumber);

                                    sqlcon.Open();
                                    up_cmd.ExecuteNonQuery();
                                    sqlcon.Close();
                                }
                            }
                        }
                        string part_type = ddlPRType.SelectedItem.ToString();
                        if (part_type != "JOBWORK")
                        {
                            string currentmonth = DateTime.Now.ToString("MMM");

                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            //decimal usedbudget = Convert.ToDecimal(lbavlbudget.Text);
                            decimal actualbudget = usedbudget + prAssamt;

                            using (SqlConnection con1 = new SqlConnection(connectionString))
                            {
                                con.Open();

                                string totalbudget_qry = "";
                                if (currentmonth == "Jan")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET JAN_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Feb")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET FEB_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Mar")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAR_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Apr")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET APRIL_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "May")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Jun")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET JUNE_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Jul")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET JULY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Aug")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET AUG_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Sep")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET SEP_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Oct")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET OCT_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Nov")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET NOV_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Dec")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET DEC_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                if (!string.IsNullOrEmpty(totalbudget_qry))
                                {
                                   
                                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, con))
                                    {
                                        cmd.Parameters.AddWithValue("@ActualBudget", actualbudget);
                                        cmd.Parameters.AddWithValue("@Department", lbldep.Text);
                                        cmd.Parameters.AddWithValue("@Division", fin.SelectedItem.ToString());
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                        monthbudget();
                        Template(nextPRNumber);
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
                    }
                }
                // Clear ViewState and GridView after saving
                ViewState["GridData"] = CreateTable();
                GridView1.DataSource = null;
                GridView1.DataBind();



                //}
                //else
                //{
                //    btnSave.Visible = true;
                //}
                DetailGrid();
                btnSave.Visible = false;
            }
            catch (Exception ex)

            {
                Utilities.LogErrors(ex);
            }

        }

        private string GenerateNextPRNumber(SqlConnection con)
        {
            string lastPRNumber = null;

            // Fetch the last PR number from the database
            string query = "SELECT TOP 1 PR_NO FROM PR ORDER BY PR_NO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastPRNumber = result != null ? result.ToString() : null;
            }

            // Generate the next PR number
            if (!string.IsNullOrEmpty(lastPRNumber))
            {
                long lastNumber = long.Parse(lastPRNumber); // Convert to long
                return (lastNumber + 1).ToString(); // Increment and return
            }
            else
            {
                return "13000000001"; // Default for the first entry
            }
        }

        private void DetailGrid()
        {
            try
            {
                GridDetail.DataSource = null;
                con.Open();
                //SqlCommand cmd = new SqlCommand("SELECT DISTINCT PR_TYPE,PR_NO,PR_TOTAL_AMT,PR_STATUS, ( select  TOP 1 PR_TIMESTAMP from  PR where PR_NO=PR_NO) as PR_TIMESTAMP from  PR WHERE PR_STATUS != 'CLOSE' ", con);
                SqlCommand cmd = new SqlCommand("WITH CTE AS (SELECT PR_TYPE,PR_DIVISION,PR_NO,PR_TOTAL_AMT,PR_STATUS,PR_TIMESTAMP,ROW_NUMBER() OVER (PARTITION BY PR_NO ORDER BY PR_TIMESTAMP DESC) AS RowNum FROM PR WHERE PR_STATUS = 'OPEN' AND PR_DEPARTMENT='" + lbldep.Text+ "') SELECT PR_TYPE,PR_NO,PR_TOTAL_AMT,PR_DIVISION,PR_STATUS,PR_TIMESTAMP FROM CTE WHERE RowNum = 1 order by  PR_NO  desc", con);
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
            catch (Exception ex)
            {

            }
        }

        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditRow")
            {
                //int rowIndex = Convert.ToInt32(e.CommandArgument);

                //if (rowIndex >= 0 && rowIndex < GridDetail.Rows.Count)
                //{
                //    int id = Convert.ToInt32(GridDetail.DataKeys[rowIndex].Value);

                //    // Assuming PR_NO is the second column
                //    string prNo = GridDetail.Rows[rowIndex].Cells[1].Text;

                //Fetch data based on ID and PR_NO
                //LoadDropdownData(id, prNo);

                //string prNo = (e.CommandArgument).ToString();
                string prNo = (e.CommandArgument).ToString();
                LoadGridData(prNo);

                // Show modal
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEditModal", "setTimeout(function() { $('#editModal').modal('show'); }, 100);", true);
            }

            //}

            else if (e.CommandName == "DeleteRow")
            {
                //int index = Convert.ToInt32(e.CommandArgument);
                //string id = GridDetail.DataKeys[index].Value.ToString();

                string id = (e.CommandArgument).ToString();

                // Store the ID in ViewState for later use
                //ViewState["DeleteID"] = id;
                ViewState["DeleteID"] = id;

                // Show the modal using JavaScript
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowDeleteModal", "setTimeout(function() { $('#deleteModal').modal('show'); }, 100);", true);
            }

            else if (e.CommandName == "View")
            {
                // Get PR_NO from the command argument
                string prNo = e.CommandArgument.ToString();

                // Fetch the hexadecimal PDF data from the database
                string hexData = GetHexFromDatabase(prNo);

                if (!string.IsNullOrEmpty(hexData))
                {
                    byte[] pdfBytes = ConvertHexToBytes(hexData);
                    string base64Pdf = Convert.ToBase64String(pdfBytes);
                    ShowPdfInNewTab(base64Pdf);

                }
            }
        }

        private string GetHexFromDatabase(string prNo)
        {
            string hexData = "";
            // string connectionString = "your_connection_string_here";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT PR_DOCUPLOAD FROM PR WHERE PR_NO = @PR_NO";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PR_NO", prNo);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        hexData = result.ToString();
                    }
                }
            }

            return hexData;
        }

        private byte[] ConvertHexToBytes(string hex)
        {
            int length = hex.Length / 2;
            byte[] data = new byte[length];

            for (int i = 0; i < length; i++)
            {
                data[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }

            return data;
        }

        private void ShowPdfInNewTab(string base64Pdf)
        {
            string script = $@"
        var pdfWindow = window.open('', '_blank');
        pdfWindow.document.write('<html><body><iframe width=""100%"" height=""100%"" src=""data:application/pdf;base64,{base64Pdf}""></iframe></body></html>');
        pdfWindow.document.close();
    ";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenPdf", script, true);
        }



        private void LoadGridData(string prNo)
        {
            try
            {
                gvEditDetails.DataSource = null;
                string comp_name = "SELECT top 1  PR_TYPE  FROM PR WHERE PR_NO  = @PR_NO";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(comp_name, con))
                    {
                        cmd.Parameters.AddWithValue("@PR_NO", prNo);
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.Read())
                        {
                            ddlEditOptions.SelectedItem.Text = rdr["PR_TYPE"].ToString();

                        }
                        rdr.Close();  // Close the reader here before executing another query
                    }
                }

                con.Open();
                string qry = "SELECT PR_NO, PR_PART_NO, PR_PART_NAME,PR_TYPE,PR_QTY,PR_RATE FROM PR WHERE PR_NO = @PR_NO";
                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    //cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@PR_NO", prNo);

                    SqlDataReader rdr = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(rdr);

                    gvEditDetails.DataSource = dt;
                    gvEditDetails.DataBind();
                }
            }
            catch (Exception ex)
            {
                // Handle exception (log it)
            }
            finally
            {
                con.Close();
            }
        }

        protected void btneditSave_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedPRType = ddlEditOptions.SelectedValue;
                List<UpdatedPRDetail> updatedDetails = new List<UpdatedPRDetail>();

                foreach (GridViewRow row in gvEditDetails.Rows)
                {
                    string prNo = gvEditDetails.DataKeys[row.RowIndex].Value.ToString(); // Get PR_NO from DataKey
                    string partNo = gvEditDetails.DataKeys[row.RowIndex]["PR_PART_NO"].ToString();
                    System.Web.UI.WebControls.TextBox txtQuantity = (System.Web.UI.WebControls.TextBox)row.FindControl("txtQuantity");

                    // Use decimal.Parse to handle numeric values with decimal points
                    decimal quantity = decimal.Parse(txtQuantity.Text);

                    updatedDetails.Add(new UpdatedPRDetail
                    {
                        PR_NO = prNo,
                        PartNo = partNo,
                        Quantity = quantity,
                        PRType = selectedPRType
                    });
                }
                UpdatePRDetailsInDatabase(updatedDetails);

            }
            catch (Exception ex)

            {
                Utilities.LogErrors(ex);
            }
        }

        public class UpdatedPRDetail
        {
            public string PR_NO { get; set; }
            public string PartNo { get; set; }
            public decimal Quantity { get; set; }
            public string PRType { get; set; }
        }


        private void UpdatePRDetailsInDatabase(List<UpdatedPRDetail> details)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    foreach (var detail in details)
                    {
                        decimal rate = 0;
                        decimal PRrate = 0;
                        decimal PRTotalAmount = 0;

                        string qry = "Select [PR_RATE] From [PR] where [PR_NO] ='" + detail.PR_NO + "' and [PR_PART_NO]='" + detail.PartNo + "' ";
                        SqlDataReader rdr = Utilities.executeQuery(qry);
                        while (rdr.Read())
                        {
                            rate = Convert.ToDecimal(rdr["PR_RATE"]);
                        }

                        PRrate = detail.Quantity * rate;

                        if (detail.PRType != "")
                        {
                            //string query = "UPDATE [PR] SET PR_QTY = @Quantity, PR_TYPE = @PRType WHERE PR_NO = @PR_NO AND PR_PART_NO = @PartNo";
                            string query = "UPDATE [PR] SET PR_QTY = @Quantity,PR_BALQTY=@Quantity, PR_TYPE = @PRType, [PR_ASSAMT] = '" + PRrate + "' WHERE PR_NO = @PR_NO AND PR_PART_NO = @PartNo";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                                cmd.Parameters.AddWithValue("@PRType", detail.PRType);
                                cmd.Parameters.AddWithValue("@PR_NO", detail.PR_NO);
                                cmd.Parameters.AddWithValue("@PartNo", detail.PartNo);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string query = "UPDATE [PR] SET PR_QTY = @Quantity,PR_BALQTY=@Quantity, [PR_ASSAMT] = '" + PRrate + "' WHERE PR_NO = @PR_NO AND PR_PART_NO = @PartNo";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                                cmd.Parameters.AddWithValue("@PR_NO", detail.PR_NO);
                                cmd.Parameters.AddWithValue("@PartNo", detail.PartNo);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        string qry1 = "Select SUM([PR_ASSAMT]) as TotalAmount From [PR] WHERE PR_NO = '" + detail.PR_NO + "'  ";
                        SqlDataReader rdr1 = Utilities.executeQuery(qry1);
                        if (rdr1.Read())
                        {
                            PRTotalAmount = Convert.ToDecimal(rdr1["TotalAmount"]);

                            string qry3 = "Update [PR] set [PR_TOTAL_AMT] = '" + PRTotalAmount + "' Where PR_NO = '" + detail.PR_NO + "'  ";
                            SqlDataReader dr3 = Utilities.executeQuery(qry3);
                            if (dr3.Read())
                            {
                            }
                        }
                    }
                }
            }
            catch (Exception ex)

            {
                Utilities.LogErrors(ex);
            }
        }


        protected void btnSaveDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string fins = fin.SelectedItem.ToString();

                if ((string.IsNullOrEmpty(fins)) || (fins == "Select Division"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert(' Please select Division!');", true);
                    return;

                }

                //string FINBUD = fin.SelectedItem.ToString();


                string remarks = txtRemarks.Text.Trim();
                string id = ViewState["DeleteID"]?.ToString();
                string reject = rbreject.Checked.ToString();
                string cancel = rbcancel.Checked.ToString();
                string status = "";

                if (rbcancel.Checked == true)
                {
                    status = "CANCEL";
                }
                else
                {
                    status = "REJECT";
                }
                if ((txtRemarks.Text == "" || (string.IsNullOrEmpty(txtRemarks.Text)) || (string.IsNullOrWhiteSpace(txtRemarks.Text))))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert(' Please enter remarks !');", true);
                    return;

                }

                if (id != null)
                {
                   
                    // reterive the value of net amt

                    decimal prAssamt = 0; string part_type = "";string div = "";
                    string chk_qry = "SELECT top 1  PR_TOTAL_AMT,PR_TYPE,PR_DIVISION FROM PR WHERE PR_NO = @PRNo";

                    using (SqlConnection sqlcon = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(chk_qry, sqlcon))
                        {
                            cmd.Parameters.AddWithValue("@PRNo", id);
                            sqlcon.Open();

                            SqlDataReader rdr = cmd.ExecuteReader();
                            if (rdr.Read())
                            {
                                // Use alias or index to get the aggregated value
                                prAssamt = rdr["PR_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr["PR_TOTAL_AMT"]) : 0;
                                part_type = rdr["PR_TYPE"].ToString();
                                div = rdr["PR_DIVISION"].ToString();
                            }
                            sqlcon.Close();
                        }


                        if (div != fins)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alert(' Selected  Division is different from deleting PR!');", true);
                            return;
                        }


                        if (part_type != "JOBWORK")
                        {

                            // revet the amt

                            string currentmonth = DateTime.Now.ToString("MMM");

                            decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                            //decimal usedbudget = Convert.ToDecimal(lbavlbudget.Text);
                            decimal actualbudget = usedbudget - prAssamt;

                            using (SqlConnection con1 = new SqlConnection(connectionString))
                            {
                                con.Open();

                                string totalbudget_qry = "";
                                if (currentmonth == "Jan")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET JAN_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Feb")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET FEB_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Mar")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAR_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Apr")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET APRIL_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "May")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Jun")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET JUNE_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Jul")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET JULY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Aug")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET AUG_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Sep")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET SEP_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Oct")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET OCT_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                else if (currentmonth == "Nov")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET NOV_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }
                                else if (currentmonth == "Dec")
                                {
                                    totalbudget_qry = "UPDATE BUDGET_DETAILS SET DEC_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                                }

                                if (!string.IsNullOrEmpty(totalbudget_qry))
                                {
                                    using (SqlCommand cmd = new SqlCommand(totalbudget_qry, con))
                                    {
                                        cmd.Parameters.AddWithValue("@ActualBudget", actualbudget);
                                        cmd.Parameters.AddWithValue("@Department", lbldep.Text);
                                        cmd.Parameters.AddWithValue("@Division", fins);
                                        cmd.ExecuteNonQuery();
                                        DetailGrid();
                                        monthbudget();
                                    }
                                }
                                con.Close();
                            }
                        }
                    }

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE PR SET PR_STATUS = @Status, PR_REMARKS = @Remarks WHERE PR_NO = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ID", id);
                            cmd.Parameters.AddWithValue("@Remarks", remarks);
                            cmd.Parameters.AddWithValue("@Status", status);
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    DetailGrid();
                    monthbudget();
                    // Refresh the grid

                }
            }
            catch (Exception ex)

            {
                Utilities.LogErrors(ex);
            }
        }


        public void Template(string id)
        {
            try
            {
                this.DsReport = new System.Data.DataSet();
                //// create a new table with two columns and add the table to the dataset
                DataTable InvoiceTable = new DataTable("DataSet1");

                InvoiceTable.Columns.Add(new DataColumn("PR_TIMESTAMP", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_DEPARTMENT", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_TOTAL_AMT", typeof(decimal)));

                InvoiceTable.Columns.Add(new DataColumn("ID", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_PART_NO", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_PART_NAME", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_QTY", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_UOM", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_RATE", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_ASSAMT", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_STATUS", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_DOC_STATUS", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_REMARKS", typeof(string)));
                InvoiceTable.Columns.Add(new DataColumn("PR_TYPE", typeof(string)));


                string prDate = "";
                string Department = "";
                decimal TotalAmount;

                int serialno = 0;
                string prNo = "";
                string MaterialCode = "";
                string Description = "";
                string Quantity = "";
                string UOM = "";
                string Rate = "";
                string Amount = "";
                string TotalStock = "";
                string ReqOn = "";
                string LastPo = "";
                string PRTYPE = "";

                this.DsReport.Tables.Add(InvoiceTable);

                string qry = "Select [PR_TIMESTAMP], [PR_DEPARTMENT], [PR_TOTAL_AMT], [PR_NO],[PR_PART_NO], [PR_PART_NAME], [PR_QTY], [PR_UOM], [PR_RATE], [PR_ASSAMT],PR_CURSYM,PR_DATE,PR_TYPE From [PR] Where [PR_NO]='" + id + "' ";
                SqlDataReader rdr = Utilities.executeQuery(qry);

                int serialNumber = 1;
                while (rdr.Read())
                {
                    prDate = Convert.ToDateTime(rdr["PR_TIMESTAMP"]).ToString("dd-MM-yyyy");
                    Department = rdr["PR_DEPARTMENT"].ToString();
                    TotalAmount = Convert.ToDecimal(rdr["PR_TOTAL_AMT"]);
                    //TotalAmount = rdr["PR_TOTAL_AMT"] != DBNull.Value ? Convert.ToDecimal(rdr["PR_TOTAL_AMT"]) : 0;
                    serialno = serialNumber++;
                    prNo = rdr["PR_NO"].ToString();
                    MaterialCode = rdr["PR_PART_NO"].ToString();
                    Description = rdr["PR_PART_NAME"].ToString();

                    Quantity = rdr["PR_QTY"].ToString();
                    UOM = rdr["PR_UOM"].ToString();
                    //UOM = "20";

                    string cure = rdr["PR_CURSYM"].ToString();

                    if(cure == "IND")
                    {
                        Rate = rdr["PR_RATE"].ToString();
                    }
                    else
                    {
                        Rate = rdr["PR_RATE"] != DBNull.Value ? Convert.ToDecimal(rdr["PR_RATE"]).ToString("F2") : "0.00";
                    }

                    
                    Amount = rdr["PR_ASSAMT"].ToString();
                    //TotalStock = rdr["PR_RATE"].ToString();
                    ReqOn = string.IsNullOrWhiteSpace(rdr["PR_DATE"]?.ToString())
    ? Convert.ToDateTime(rdr["PR_TIMESTAMP"]).ToString("dd-MM-yyyy")
    : Convert.ToDateTime(rdr["PR_DATE"]).ToString("dd-MM-yyyy"); 
                   
                    LastPo = rdr["PR_TYPE"].ToString();


                    InvoiceTable.Rows.Add(prDate.ToString(), Department.ToString(), TotalAmount, serialno, prNo.ToString(), MaterialCode.ToString(), Description.ToString(), Quantity.ToString(), UOM.ToString(), Rate.ToString(), Amount.ToString(), TotalStock.ToString(), ReqOn.ToString(), LastPo.ToString());


                }
                rdr.Close();

                ReportDataSource datasource = new ReportDataSource("DataSet1", this.DsReport.Tables[0].Copy());
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Account/PURCHASE_REQUEST.rdlc");
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource);
                ReportViewer1.LocalReport.Refresh();
                byte[] bytes1 = ReportViewer1.LocalReport.Render("PDF");
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
        protected void Reprint_Command(object sender, CommandEventArgs e)
        {
            string id = Convert.ToString(e.CommandArgument);

            Template(id.ToString().Trim());

            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
        }

        public void prser()
        {
            string prtype = ddlPRType.SelectedItem.Text;
            if (prtype == "SERVICE" || prtype == "CASH" )
            {
                ddlPartno_name.Visible = false;
                txtman.Visible = true;
                txtuom.ReadOnly = false;
                txtrate.ReadOnly = false;
                txthsncode.ReadOnly = false;
                //txthsncode.Text = "111";
                //txtuom.Text = "NOS";

            }
            else
            {
                ddlPartno_name.Visible = true;
                txtman.Visible = false;
                txtuom.ReadOnly = false;
                //txtrate.ReadOnly = false;
                txthsncode.ReadOnly = false;
            }
        }

        protected void ddlPRType_SelectedIndexChanged(object sender, EventArgs e)
        {
            prser();

        }

        protected void Excelsave_Click(object sender, EventArgs e)
        {
            if (lbusedbudget.Text == "")
            {
                Add.Visible = false;
                lbl_dcerror.Visible = true;
                lbl_dcerror.Text = "No amount is available to generate PR";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtdate.Text))
            {
                lbl_dcerror.Visible = true;
                lbl_dcerror.Text = "Please Enter Date ";
                lbl_dcerror.Focus();
                return;
            }

            string _sfilePath = "";
            string _sfileExtension = "";
            string _suploadDirectory = "";
            if (FileUpload3.HasFile)
            {
                try
                {

                    _sfileExtension = Path.GetExtension(FileUpload3.FileName);
                    if (_sfileExtension.Equals(".xls", StringComparison.OrdinalIgnoreCase) || _sfileExtension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        _suploadDirectory = Server.MapPath("~/PRUPLOAD/");
                        if (!Directory.Exists(_suploadDirectory))
                        {
                            Directory.CreateDirectory(_suploadDirectory);
                        }
                        _sfilePath = Server.MapPath("~/PRUPLOAD/") + Path.GetFileName(FileUpload3.PostedFile.FileName);
                        FileUpload3.SaveAs(_sfilePath);
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                        //DataTable dt = new DataTable();
                        DataTable dt = ReadExcel(_sfilePath);

                        // Validate and insert data
                        ValidateAndInsertData(dt);
                  

                    }
                    else
                    {
                        lblval.Visible = true;
                        lblval.Text = "Invalid file! Please upload an Excel file.";
                    }
                }
                catch (Exception ex)
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from PR where PR_NO = '" + Session["prno"].ToString() + "'", con); 
                    cmd.ExecuteNonQuery();
                    con.Close();
                    lblval.Visible = true;
                    lblval.Text = "Error: " + ex.Message;
                }
                DetailGrid();
            }
            else
            {
                lbl_dcerror.Visible = true;
                lbl_dcerror.Text = Alerts.Upload;
            }
   
        }
        private DataTable ReadExcel(string filePath)
        {
            using (var package = new OfficeOpenXml.ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                DataTable dt = new DataTable();

                // Add columns from the header row
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    dt.Columns.Add(worksheet.Cells[1, col].Text);
                }

                // Add rows
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    DataRow dr = dt.NewRow();
                    for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                    {
                        dr[col - 1] = worksheet.Cells[row, col].Text;
                    }
                    dt.Rows.Add(dr);
                }
                return dt;
            }
        }


        private bool HasDuplicatePartNos(DataTable dt, out string duplicatePartNos)
        {
            var duplicateGroups = dt.AsEnumerable()
                .GroupBy(r => r["PARTNO"].ToString().Trim().ToUpper())
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateGroups.Any())
            {
                duplicatePartNos = string.Join(", ", duplicateGroups);
                return true;
            }
            else
            {
                duplicatePartNos = string.Empty;
                return false;
            }
        }


        private void ValidateAndInsertData(DataTable dt)
        {

            string duplicatePartNos;
            if (fin.SelectedItem.Text == "RMH")
            {
                // rmh should allow duplicate entries
            }
            else
            {
                if (HasDuplicatePartNos(dt, out duplicatePartNos))
                {
                    // Abort process and show error
                    lbl_dcerror.Visible = true;
                    lbl_dcerror.Text = "Duplicate PartNos found in Excel: " + duplicatePartNos;

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Duplicate PartNos found in Excel: {duplicatePartNos}. Process aborted.');", true);
                    return;
                }
            }

            string nextPRNumber = "";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                nextPRNumber = GenerateNextPRNumber(con);
                Session["prno"] = nextPRNumber;
                con.Close();
            }

            List<string> errors = new List<string>();
            foreach (DataRow row in dt.Rows)
            {

                string partNo = row["PARTNO"].ToString();
                string qty = row["QTY"].ToString();
                string hnscode = row["HSN CODE"].ToString();

                // Check for empty fields
                if (string.IsNullOrWhiteSpace(partNo) || string.IsNullOrWhiteSpace(qty))
                {
                    errors.Add($"Row {dt.Rows.IndexOf(row) + 2}: All fields must be filled.");
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from PR where PR_NO = '" + nextPRNumber + "'", con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    return;
                }

                else
                {
                    string rate = ""; string uom = ""; string partname = ""; string tot = "";
                    //string rate = ""; string uom = ""; string hnscode = "";string partname = ""; string tot = "";
                    string query = "SELECT DISTINCT PRICE,UOM,CHAPTER_HEADING,PART_NAME FROM PART_MASTER part join PRICE_MASTER price on part.PART_NO = price.PART_NO WHERE part.PART_NO= @PartNo AND part.type!='PART'  AND EXPIRY_TO >= convert(varchar, getdate(), 23)";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                            con.Open();
                            SqlDataReader reader = cmd.ExecuteReader();

                            if (reader.Read())
                            {
                                partname = reader["PART_NAME"].ToString();
                                rate = reader["PRICE"].ToString();
                                uom = reader["UOM"].ToString();
                                //hnscode = reader["CHAPTER_HEADING"].ToString();
                            }

                            con.Close();
                        }
                    }
                    decimal quantitys = Convert.ToDecimal(qty);
                    decimal rates = Convert.ToDecimal(rate);
                    decimal price = rates * quantitys;
                    tot = price.ToString();



                    decimal actualavailablebudget;
                    if (decimal.TryParse(lbavlbudget.Text, out actualavailablebudget))
                    {
                        decimal totalExistingPrice = 0;

                        totalExistingPrice += price;

                        string prtype = ddlPRType.SelectedItem.Text;
                        if (prtype != "JOBWORK")
                        {

                            // Check if adding the new price exceeds the available budget
                            decimal newTotal = totalExistingPrice + price;
                            if (newTotal > actualavailablebudget)
                            {
                                con.Open();
                                SqlCommand cmd = new SqlCommand("delete from PR where PR_NO = '" + nextPRNumber + "'", con);
                                cmd.ExecuteNonQuery();
                                con.Close();
                                lbl_dcerror.Visible = false;
                                lbl_dcerror.Text = "alert";
                                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('You cannot exceed the available budget.');", true);
                                return;
                            }
                        }
                        //else
                        //{
                            // Insert into PR
                            if ((string.IsNullOrEmpty(partname)) || (string.IsNullOrEmpty(qty)) || (string.IsNullOrEmpty(rate)) || (string.IsNullOrEmpty(tot)))
                            {
                                lbl_dcerror.Visible = true;

                                lbl_dcerror.Text = "Values should not empty";
                                return;
                            }
                            else
                            {
                                InsertPriceMaster(nextPRNumber, partNo, partname, qty, uom, hnscode, rate, tot);
                            }

                        //}
                    }
                }

                //if ((errors.Count > 0) && (lbl_dcerror.Text == "alert"))
                if ((errors.Count > 0))
                {
                    //lblMessage.Text = string.Join("<br/>", errors);
                    lblval.Text = string.Join("<br/>", errors);
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from PR where PR_NO = '" + nextPRNumber + "'", con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    return;
                }
                //else
                //{
                //    lbl_dcerror.Visible = true;

                //    lbl_dcerror.Text = Alerts.Saved;
                //}
            }
            decimal prAssamt = 0;
            string chk_qry = "SELECT SUM(PR_ASSAMT) AS TotalAmount FROM PR WHERE PR_NO = @PRNo";

            using (SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(chk_qry, sqlcon))
                {
                    cmd.Parameters.AddWithValue("@PRNo", nextPRNumber);
                    sqlcon.Open();

                    SqlDataReader rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {
                        // Use alias or index to get the aggregated value
                        prAssamt = rdr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalAmount"]) : 0;
                    }
                    sqlcon.Close();
                }

                if (prAssamt == 0)
                {
                    string del = "DELETE FROM PR WHERE PR_NO = @PRNo";
                    using (SqlCommand delCmd = new SqlCommand(del, sqlcon))
                    {
                        delCmd.Parameters.AddWithValue("@PRNo", nextPRNumber);
                        sqlcon.Open();
                        delCmd.ExecuteNonQuery();
                        sqlcon.Close();
                    }
                }
                else
                {
                    // Update query to set PR_TOTAL_AMT
                    string updtotalamt = "UPDATE PR SET PR_TOTAL_AMT = @PR_TOTAL_AMT WHERE PR_NO = @PRNo";

                    using (SqlCommand up_cmd = new SqlCommand(updtotalamt, sqlcon))
                    {
                        up_cmd.Parameters.AddWithValue("@PR_TOTAL_AMT", prAssamt);
                        up_cmd.Parameters.AddWithValue("@PRNo", nextPRNumber);

                        sqlcon.Open();
                        up_cmd.ExecuteNonQuery();
                        sqlcon.Close();
                    }
                }
            }
            string part_type = ddlPRType.SelectedItem.ToString();
            if (part_type != "JOBWORK")
            {
                string currentmonth = DateTime.Now.ToString("MMM");

                decimal usedbudget = Convert.ToDecimal(lbusedbudget.Text);
                decimal actualbudget = usedbudget + prAssamt;

                using (SqlConnection con1 = new SqlConnection(connectionString))
                {
                    con.Open();

                    string totalbudget_qry = "";
                    if (currentmonth == "Jan")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET JAN_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }
                    else if (currentmonth == "Feb")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET FEB_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }
                    else if (currentmonth == "Mar")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAR_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }

                    else if (currentmonth == "Apr")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET APRIL_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }
                    else if (currentmonth == "May")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET MAY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }

                    else if (currentmonth == "Jun")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET JUNE_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }
                    else if (currentmonth == "Jul")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET JULY_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }
                    else if (currentmonth == "Aug")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET AUG_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }

                    else if (currentmonth == "Sep")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET SEP_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }

                    else if (currentmonth == "Oct")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET OCT_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }

                    else if (currentmonth == "Nov")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET NOV_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }
                    else if (currentmonth == "Dec")
                    {
                        totalbudget_qry = "UPDATE BUDGET_DETAILS SET DEC_ACTUAL = @ActualBudget WHERE DEPARTMENT = @Department AND DIVISION = @Division";
                    }

                    if (!string.IsNullOrEmpty(totalbudget_qry))
                    {
                        using (SqlCommand cmd = new SqlCommand(totalbudget_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@ActualBudget", actualbudget);
                            cmd.Parameters.AddWithValue("@Department", lbldep.Text);
                            cmd.Parameters.AddWithValue("@Division", fin.SelectedItem.ToString());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    lbl_dcerror.Visible = true;
                    lbl_dcerror.Text = Alerts.Saved;
                    Session["prno"] = "";
                }
            }
            monthbudget();
            Template(nextPRNumber);
          
            ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal1();", true);
            DetailGrid();

            // Clear ViewState and GridView after saving
        }
        private void ExecuteNonQuery(string query, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))

            using (SqlCommand command = new SqlCommand(query, con))
            {
                command.Parameters.AddRange(parameters);
                con.Open();
                command.ExecuteNonQuery();
            }
        }
        private bool CheckExists(string query, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    con.Open();
                    return cmd.ExecuteScalar() != null;
                }
            }
        }
        private void InsertPriceMaster(string nextPRNumber, string partNo, string partname, string qty, string uom, string hnscode, string rates, string tot)
        {
            string prtype = ddlPRType.SelectedItem.Text;
  
            string invdate = txtdate.Text;


            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                string query = "INSERT INTO PR (PR_TYPE, PR_NO, PR_PART_NO, PR_PART_NAME, PR_QTY,PR_BALQTY, PR_UOM, PR_RATE, PR_HSNCODE, PR_ASSAMT, PR_STATUS,  PR_USERSTAMP, PR_TIMESTAMP,PR_CREATEDBY,PR_DEPARTMENT,PR_DIVISION,PR_DATE) " +
                                       "VALUES (@PRType, @PRNo, @PartNo, @PartName, @Quantity,@Quantity, @UOM, @Rate, @HSNCode, @Total, @Status,  @Userstamp, @Timestamp, @Userstamp,@DEPARTMENT,@DIVISION,@prdate)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PRType", prtype);
                    cmd.Parameters.AddWithValue("@PRNo", nextPRNumber);
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@PartName", partname);
                    //cmd.Parameters.AddWithValue("@DocumentHex", hexValue);
                    cmd.Parameters.AddWithValue("@Quantity", qty);
                    cmd.Parameters.AddWithValue("@UOM", uom);
                    cmd.Parameters.AddWithValue("@Rate", rates);
                    cmd.Parameters.AddWithValue("@HSNCode", hnscode);
                    //cmd.Parameters.AddWithValue("@Total", total);
                    cmd.Parameters.AddWithValue("@Total", tot);
                    cmd.Parameters.AddWithValue("@Status", "OPEN");
                    cmd.Parameters.AddWithValue("@DEPARTMENT", lbldep.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@DIVISION", fin.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@Userstamp", lbusername.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                    cmd.Parameters.AddWithValue("@prdate", invdate);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        protected void Download_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = "PR_" + DateTime.Now.ToString("yyyyMMddHHmm") + ".xlsx";

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Adjust based on your usage

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("PRDETAIL");

                    // Set headers
                    ws.Cells["A1"].Value = "PARTNO";
                    ws.Cells["B1"].Value = "QTY";
                    ws.Cells["C1"].Value = "HSN CODE"; // New column added

                    // Prepare the response for download
                    var excelData = package.GetAsByteArray();
                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
                    Response.BinaryWrite(excelData);

                    // Use CompleteRequest instead of Response.End
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        protected void fin_SelectedIndexChanged(object sender, EventArgs e)
        {
            monthbudget();
        }
    }
}