using ClosedXML.Excel;
using OfficeOpenXml;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;

namespace IERP
{
    public partial class PART_MASTER : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        private string[] privileges;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();

            if (!IsPostBack)
            {
                materialtype();
                uomtype();
                unittype();
                LoadHSNCodes();
                parttype();
                //LoadPartNo();
                LoadDeliveryCompanyID();
                BindCompanyDropdown();
                //Session["PartData"] = null;
                //{
                //    DataTable dt = Session["PartData"] as DataTable;
                //    BindGridView(dt);
                //}

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }

            }
            if (hfModalState.Value == "open")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal", "$('#companyModal').modal('show');", true);
                hfModalState.Value = string.Empty; // Reset state after handling
            }
            lbalert.Visible = false;
            //lbalert.Visible = true;
            partaddlbl.Visible = false;
            //DetailGrid();

            //string accessRight;
            //accessRight = userrights();
            //if (accessRight == "4" || accessRight == "6" || accessRight == "7" || accessRight == "0")
            //{
            //    btn_Save.Visible = false;

            //}
            //else if ((accessRight == null) || (accessRight == ""))
            //{

            ////}
            //string part = ddlPartType.SelectedItem.Text.Trim();
            //if (part == "RAW MATERIAL")
            //{
            //    divlength.Visible = true; divthick.Visible = true; divwidth.Visible = true; divspec.Visible = true; txtpartnumber.ReadOnly = true; divgravity.Visible = true; txtpartname.ReadOnly = true; txtdescription.ReadOnly = true;check.Visible=true;
            //}
            //else
            //{
            //    divlength.Visible = false; divthick.Visible = false; divwidth.Visible = false; divspec.Visible = false; divgravity.Visible = false; check.Visible = false;
            //}
            GridDetail.Visible = false;
            check.Visible = false;
        }
        protected void gridview_Click(object sender, EventArgs e)
        {
            DetailGrid();
        }
        protected string userrights()
        {
            con.Open();
            string qry = "SELECT * FROM USER_MASTER where [USER_ID]='" + Session["id"] + "' ";
            SqlDataReader rdr = Utilities.executeQuery(qry);
            string userrights = null;
            string accessRight = null;
            if (rdr.Read())
            {
                userrights = rdr["WEBPRIVILEGE"].ToString();
                string[] privilege = userrights.Split(',');
                accessRight = privilege[1];
            }
            rdr.Close();
            con.Close();
            return accessRight;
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


            string permission = arr[5];

            System.Diagnostics.Debug.WriteLine("arr[37]: " + arr[37]);
            if (permission == "2")
            {
                btn_Save.Visible = true;

            }
            else
            {
                btn_Save.Visible = false;

            }



        }
        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the USER_ID from the DataKey

                string userId = Session["id"]?.ToString();

                // Fetch privileges for the user
                string[] privileges = GetPrivileges7(userId);

                if (privileges.Length < 100)
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid privilege array length for USER_ID {userId}: {privileges.Length}");
                    return;
                }

                string permission1 = privileges[6]; // Assuming permission is at index 0
                string permission2 = privileges[7]; // Assuming permission is at index 0

                // Access the ACTION column (index 4)
                TableCell actionCell = e.Row.Cells[8];

                // Find all LinkButtons in the cell
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();

                // Identify buttons by CommandName
                LinkButton viewButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "view");
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "ed");
                LinkButton deleteButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Delete");


                // Set visibility based on permission
                if (editButton != null)
                {
                    editButton.Visible = permission1 == "3";
                }

                if (deleteButton != null)
                {
                    deleteButton.Visible = permission2 == "4";
                }

                // View button is always visible (adjust if needed)
                if (viewButton != null)
                {
                    viewButton.Visible = true;
                }
            }
        }
        //private void LoadPartNo()
        //{           
        //        try
        //        {
        //            string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER ";
        //            using (SqlConnection con = new SqlConnection(connectionString))
        //            {
        //                using (SqlCommand cmd = new SqlCommand(query, con))
        //                {
        //                    con.Open();
        //                    SqlDataReader rdr = cmd.ExecuteReader();
        //                    ddlPartno_name.DataSource = rdr;
        //                    ddlPartno_name.DataTextField = "Part_No_Name";
        //                    ddlPartno_name.DataValueField = "Part_No_Name";
        //                    ddlPartno_name.DataBind();
        //                    rdr.Close();
        //                }
        //            }
        //            ddlPartno_name.Items.Insert(0, new ListItem("Select Part No", ""));
        //        }
        //        catch (Exception ex)
        //        {

        //        }
        //    }

        public void parttype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,PART_TYPE  from TYPES_DETAIL WHERE PART_TYPE IS NOT NULL ", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlPartType.DataSource = dt2;
            ddlPartType.DataBind();
            con.Close();
        }
        public void LoadHSNCodes()
        {
            con.Open();
            SqlCommand com = new SqlCommand("SELECT ID, HSN_CODE AS HSN_CODE FROM TAX_MASTER ORDER BY ID", con);
            SqlDataAdapter sda = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ddlHSNCode.DataSource = dt;                    // your dropdown ID
            ddlHSNCode.DataTextField = "HSN_CODE";         // what user sees
            ddlHSNCode.DataValueField = "HSN_CODE";        // what gets submitted
            ddlHSNCode.DataBind();

            ddlHSNCode.Items.Insert(0, new ListItem("-- Select HSN Code --", "")); // optional

            con.Close();
        }
        public void materialtype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,MATERIAL_TYPE  from TYPES_DETAIL WHERE MATERIAL_TYPE IS NOT NULL", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlmaterialtype.DataSource = dt2;
            ddlmaterialtype.DataBind();
            con.Close();
        }
        public void uomtype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,UOM  from TYPES_DETAIL WHERE UOM IS NOT NULL", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ddlUOM.DataSource = dt2;
            ddlUOM.DataBind();
            con.Close();
        }
        public void unittype()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand("select  ID,UNIT  from TYPES_DETAIL WHERE UNIT IS NOT NULL", con);
            // table name   
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            //ddlunit.DataSource = dt2;
            //ddlunit.DataBind();
            con.Close();
        }

        private void LoadDeliveryCompanyID()
        {
            try
            {
                string query = @"
            SELECT DISTINCT 
                COMP_ID,
                (COMP_ID + ' | ' + COMP_NAME) AS DisplayText
            FROM CUSTOMER_MASTER
            WHERE COMP_ID IS NOT NULL 
              AND COMP_NAME IS NOT NULL";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();

                        SqlDataReader rdr = cmd.ExecuteReader();

                        ddlactivatestate.DataSource = rdr;
                        ddlactivatestate.DataTextField = "DisplayText";
                        ddlactivatestate.DataValueField = "COMP_ID";
                        ddlactivatestate.DataBind();

                        rdr.Close();
                    }
                }

                ddlactivatestate.Items.Insert(0, new ListItem("Select ID", ""));
            }
            catch (Exception ex)
            {
                // Optional: log exception
                // throw;
            }
        }

        protected void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate required fields (existing validations)
                if (ddlPartType.SelectedItem.Text.Trim() == "Select Part Type")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Select Part Type";
                    ddlPartType.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtpartnumber.Text.Trim()))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter Part Number";
                    txtpartnumber.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtpartname.Text.Trim()))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Enter Part Name";
                    txtpartname.Focus();
                    return;
                }
                if (ddlUOM.SelectedItem.Text.Trim() == "Select UOM")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Select UOM";
                    ddlUOM.Focus();
                    return;
                }
                if (ddlactivatestate.SelectedItem.Text.Trim() == "Select ID")
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please Select Supplier Id";
                    ddlUOM.Focus();
                    return;
                }
                //if (string.IsNullOrEmpty(txtspecification.Text.Trim()))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Please Enter Specification";
                //    txtspecification.Focus();
                //    return;
                //}
                // Validate optional fields when visible
                //if (divlength.Visible && string.IsNullOrEmpty(txtlength.Text.Trim()))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Please Enter Length";
                //    txtlength.Focus();
                //    return;
                //}
                //if (divwidth.Visible && string.IsNullOrEmpty(txtwidth.Text.Trim()))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Please Enter Width";
                //    txtwidth.Focus();
                //    return;
                //}
                //if (divthick.Visible && string.IsNullOrEmpty(txtthickness.Text.Trim()))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Please Enter Thickness";
                //    txtthickness.Focus();
                //    return;
                //}
                //if (divgravity.Visible && string.IsNullOrEmpty(txtgravity.Text.Trim()))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "Please Enter Gravity";
                //    txtgravity.Focus();
                //    return;
                //}
                // Validate numeric fields
                if (!string.IsNullOrEmpty(txtwidth.Text.Trim()) && !decimal.TryParse(txtwidth.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Width must be a valid number";
                    txtwidth.Focus();
                    return;
                }
                if (!string.IsNullOrEmpty(txtthickness.Text.Trim()) && !decimal.TryParse(txtthickness.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Thickness must be a valid number";
                    txtthickness.Focus();
                    return;
                }
                if (!string.IsNullOrEmpty(txtlength.Text.Trim()) && !decimal.TryParse(txtlength.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Length must be a valid number";
                    txtlength.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtstuffqty.Text.Trim()) || !decimal.TryParse(txtstuffqty.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Stuff Quantity must be a valid number";
                    txtstuffqty.Focus();
                    return;
                }
                if (!string.IsNullOrEmpty(txtscarpweight.Text.Trim()) && !decimal.TryParse(txtscarpweight.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Scrap Weight must be a valid number";
                    txtscarpweight.Focus();
                    return;
                }
                if (!string.IsNullOrEmpty(txtyieldqty.Text.Trim()) && !decimal.TryParse(txtyieldqty.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Yield Quantity must be a valid number";
                    txtyieldqty.Focus();
                    return;
                }
                if (!string.IsNullOrEmpty(txtbasicrate.Text.Trim()) && !decimal.TryParse(txtbasicrate.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Basic Rate must be a valid number";
                    txtbasicrate.Focus();
                    return;
                }
                //if (string.IsNullOrEmpty(txtrmweight.Text.Trim()) && !decimal.TryParse(txtrmweight.Text.Trim(), out _))
                //{
                //    lbalert.Visible = true;
                //    lbalert.Text = "RM Weight must be a valid number";
                //    txtrmweight.Focus();
                //    return;
                //}
                if (!string.IsNullOrEmpty(txtstdweight.Text.Trim()) && !decimal.TryParse(txtstdweight.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Standard Weight must be a valid number";
                    txtstdweight.Focus();
                    return;
                }
                if (!string.IsNullOrEmpty(txtgravity.Text.Trim()) && !decimal.TryParse(txtgravity.Text.Trim(), out _))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Gravity must be a valid number";
                    txtgravity.Focus();
                    return;
                }
                // Validate HSN Code selection
                if (ddlHSNCode.SelectedValue == "" || ddlHSNCode.SelectedIndex == 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please select HSN Code";
                    ddlHSNCode.Focus();
                    return;
                }
                // Validate image upload
                byte[] imageBytes = null;
                if (fuPartImage.HasFile)
                {
                    // Check file type
                    string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
                    string fileExtension = System.IO.Path.GetExtension(fuPartImage.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        lblImageError.Visible = true;
                        lblImageError.Text = "Only JPG, JPEG, PNG, or GIF files are allowed.";
                        fuPartImage.Focus();
                        return;
                    }

                    // Check file size (e.g., max 5MB)
                    int maxFileSize = 5 * 1024 * 1024; // 5MB in bytes
                    if (fuPartImage.PostedFile.ContentLength > maxFileSize)
                    {
                        lblImageError.Visible = true;
                        lblImageError.Text = "Image size must not exceed 5MB.";
                        fuPartImage.Focus();
                        return;
                    }

                    // Read the file into a byte array
                    imageBytes = fuPartImage.FileBytes;
                }
                // Optional: Make image upload mandatory
                //else
                //{
                //    lblImageError.Visible = true;
                //    lblImageError.Text = "Please upload a part image.";
                //    fuPartImage.Focus();
                //    return;
                //}

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Check for duplicate PART_NO only for insert operation
                    if (btn_Save.Text != "Update")
                    {
                        string checkQuery = "SELECT COUNT(*) FROM [PART_MASTER] WHERE PART_NO = @PartNo";
                        using (SqlCommand cmd1 = new SqlCommand(checkQuery, conn))
                        {
                            cmd1.Parameters.AddWithValue("@PartNo", txtpartnumber.Text.Trim().ToUpper());
                            int recordCount = (int)cmd1.ExecuteScalar();
                            if (recordCount > 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Part Number already exists";
                                return;
                            }
                        }
                    }

                    // Prepare SQL query based on whether it's an insert or update
                    string query;
                    if (btn_Save.Text == "Update")
                    {
                        // Update query with IMAGE_DATA
                        query = @"UPDATE [PART_MASTER] SET
                    PART_NO = @PartNo, PART_ID = @PartId, PART_NAME = @PartName, DESCRIPTION = @Description,
                    CHAPTER_HEADING = @ChapterHeading, MODEL = @Model, type = @Type, UOM = @UOM,
                    STUFF_QTY = @StuffQty, SPECIFICATION = @Specification, RM_WEIGHT = @RmWeight,
                    SCRAP_WEIGHT = @ScrapWeight, YIELD_QUANTITY = @YieldQty, BASIC = @Basic,
                    vendor_code = @VendorCode, plant = @Plant, GATE_NO = @GateNo, SHOP = @Shop,
                    SHOP_CODE = @ShopCode, PLANT_ = @Plant1, GATE_NO_ = @GateNo1, SHOP1 = @Shop1,
                    SHOP_CODE1 = @ShopCode1, COIL_NO = @CoilNo, FREIGHT = @Freight, AMORTISATION = @Amortisation,
                    CONTAINER = @Container, LOCATION = @Location, STD_WEIGHT = @StdWeight, THICKNESS = @Thickness,
                    WIDTH = @Width, OP_STOCK = @OpStock, OP_QTY = @OpQty, CATOGORY = @Category,
                    SUB_CATOGORY = @SubCategory, ACTIVATE_STATE = @ActivateState, RM_COST = @RmCost,
                    noc = @Noc, L_R = @LR, s_area = @SArea, ALC_CODE = @AlcCode, LOC_BIN = @LocBin,
                    DOM = @Dom, EUR = @Eur, GEN = @Gen, USER_STAMP = @UserStamp,
                    TIME_STAMP = @TimeStamp, LENGTH = @Length, SPEC_CODE = @SpecCode, IMAGE_DATA = @ImageData
                    WHERE ID = @ID";
                    }
                    else
                    {
                        // Insert query with IMAGE_DATA
                        query = @"INSERT INTO [PART_MASTER] (
                    PART_NO, PART_ID, PART_NAME, DESCRIPTION, CHAPTER_HEADING, MODEL, type, UOM,
                    STUFF_QTY, SPECIFICATION, RM_WEIGHT, SCRAP_WEIGHT, YIELD_QUANTITY, BASIC,
                    vendor_code, plant, GATE_NO, SHOP, SHOP_CODE, PLANT_, GATE_NO_, SHOP1,
                    SHOP_CODE1, COIL_NO, FREIGHT, AMORTISATION, CONTAINER, LOCATION, STD_WEIGHT,
                    THICKNESS, WIDTH, OP_STOCK, OP_QTY, CATOGORY, SUB_CATOGORY, ACTIVATE_STATE,
                    RM_COST, noc, L_R, s_area, ALC_CODE, LOC_BIN, DOM, EUR, GEN, USER_STAMP,
                    TIME_STAMP, LENGTH, SPEC_CODE, IMAGE_DATA
                ) VALUES (
                    @PartNo, @PartId, @PartName, @Description, @ChapterHeading, @Model, @Type, @UOM,
                    @StuffQty, @Specification, @RmWeight, @ScrapWeight, @YieldQty, @Basic,
                    @VendorCode, @Plant, @GateNo, @Shop, @ShopCode, @Plant1, @GateNo1, @Shop1,
                    @ShopCode1, @CoilNo, @Freight, @Amortisation, @Container, @Location, @StdWeight,
                    @Thickness, @Width, @OpStock, @OpQty, @Category, @SubCategory, @ActivateState,
                    @RmCost, @Noc, @LR, @SArea, @AlcCode, @LocBin, @Dom, @Eur, @Gen, @UserStamp,
                    @TimeStamp, @Length, @SpecCode, @ImageData
                )";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add existing parameters
                        cmd.Parameters.AddWithValue("@PartNo", txtpartnumber.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@PartId", txtpartid.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@PartName", txtpartname.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Description", txtdescription.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@ChapterHeading", ddlHSNCode.SelectedValue);
                        cmd.Parameters.AddWithValue("@Model", txtmodel.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Type", ddlPartType.SelectedItem.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@UOM", ddlUOM.SelectedItem.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@StuffQty", string.IsNullOrEmpty(txtstuffqty.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtstuffqty.Text.Trim()));
                        cmd.Parameters.AddWithValue("@Specification", txtspecification.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@RmWeight", string.IsNullOrEmpty(txtrmweight.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtrmweight.Text.Trim()));
                        cmd.Parameters.AddWithValue("@ScrapWeight", string.IsNullOrEmpty(txtscarpweight.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtscarpweight.Text.Trim()));
                        cmd.Parameters.AddWithValue("@YieldQty", string.IsNullOrEmpty(txtyieldqty.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtyieldqty.Text.Trim()));
                        cmd.Parameters.AddWithValue("@Basic", string.IsNullOrEmpty(txtbasicrate.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtbasicrate.Text.Trim()));
                        cmd.Parameters.AddWithValue("@VendorCode", txtvendorcode.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Plant", txtplant.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@GateNo", txtgateno.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Shop", ddlshop.SelectedValue.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@ShopCode", txtshopcode.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Plant1", txtplant1.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@GateNo1", txtgateno1.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Shop1", ddlshop1.SelectedValue.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@ShopCode1", txtshopcode1.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@CoilNo", txtcoilno.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Freight", txtfreight.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Amortisation", txtamortisation.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Container", txtcontainer.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Location", txtlocation.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@StdWeight", string.IsNullOrEmpty(txtstdweight.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtstdweight.Text.Trim()));
                        cmd.Parameters.AddWithValue("@Thickness", string.IsNullOrEmpty(txtthickness.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtthickness.Text.Trim()));
                        cmd.Parameters.AddWithValue("@Width", string.IsNullOrEmpty(txtwidth.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtwidth.Text.Trim()));
                        cmd.Parameters.AddWithValue("@OpStock", txtopstock.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@OpQty", txtopqty.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Category", txtcategory.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@SubCategory", txtsubcategory.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@ActivateState", ddlactivatestate.SelectedValue.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@RmCost", txtrmcost.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Noc", txtnoc.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@LR", txtlr.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@SArea", txtsarea.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@AlcCode", txtalccode.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@LocBin", txtlocbin.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Dom", txtdom.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Eur", txteur.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Gen", string.IsNullOrEmpty(txtgravity.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtgravity.Text.Trim()));
                        cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@TimeStamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                        cmd.Parameters.AddWithValue("@Length", string.IsNullOrEmpty(txtlength.Text.Trim()) ? (object)0 : Convert.ToDecimal(txtlength.Text.Trim()));
                        cmd.Parameters.AddWithValue("@SpecCode", txtspec.Text.Trim().ToUpper());

                        // Add image parameter
                        // Properly add IMAGE_DATA parameter (varbinary(max))
                        if (imageBytes != null && imageBytes.Length > 0)
                        {
                            cmd.Parameters.Add("@ImageData", SqlDbType.VarBinary, -1).Value = imageBytes;
                        }
                        else
                        {
                            cmd.Parameters.Add("@ImageData", SqlDbType.VarBinary, -1).Value = DBNull.Value;
                        }

                        // Add ID parameter for update operation
                        if (btn_Save.Text == "Update")
                        {
                            cmd.Parameters.AddWithValue("@ID", Session["ids"].ToString());
                        }

                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }

                    ClearFormFields();
                    lbalert.Visible = true;
                    lbalert.Text = btn_Save.Text == "Update" ? "Part updated successfully" : "Part saved successfully";
                    lblImageError.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                lbalert.Visible = true;
                lbalert.Text = "An error occurred while saving the record: " + ex.Message;
            }
        }
        // Helper function to clear all form fields
        private void ClearFormFields()
        {
            // Clear TextBoxes
            txtpartnumber.Text = string.Empty;
            txtpartnumber.Enabled = true;
            txtpartid.Text = string.Empty;
            txtpartname.Text = string.Empty;
            txtpartname.Enabled = true;
            txtdescription.Text = string.Empty;
            ddlHSNCode.SelectedIndex = 0;   // selects "-- Select HSN Code --"
            txtmodel.Text = string.Empty;
            txtstuffqty.Text = string.Empty;
            txtspecification.Text = string.Empty;
            txtrmweight.Text = string.Empty;
            txtscarpweight.Text = string.Empty;
            txtyieldqty.Text = string.Empty;
            txtbasicrate.Text = string.Empty;
            txtvendorcode.Text = string.Empty;
            txtplant.Text = string.Empty;
            txtgateno.Text = string.Empty;
            txtshopcode.Text = string.Empty;
            txtplant1.Text = string.Empty;
            txtgateno1.Text = string.Empty;
            txtshopcode1.Text = string.Empty;
            txtcoilno.Text = string.Empty;
            txtfreight.Text = string.Empty;
            txtamortisation.Text = string.Empty;
            txtcontainer.Text = string.Empty;
            txtlocation.Text = string.Empty;
            txtstdweight.Text = string.Empty;
            txtthickness.Text = string.Empty;
            txtwidth.Text = string.Empty;
            txtopstock.Text = string.Empty;
            txtopqty.Text = string.Empty;
            txtcategory.Text = string.Empty;
            txtsubcategory.Text = string.Empty;
            txtrmcost.Text = string.Empty;
            txtnoc.Text = string.Empty;
            txtlr.Text = string.Empty;
            txtsarea.Text = string.Empty;
            txtalccode.Text = string.Empty;
            txtlocbin.Text = string.Empty;
            txtdom.Text = string.Empty;
            txteur.Text = string.Empty;
            txtgravity.Text = string.Empty;
            txtlength.Text = string.Empty;
            txtspec.Text = string.Empty;

            // Reset DropDownLists to default (first item or "Select" option)
            ddlPartType.SelectedIndex = 0; // Assumes first item is "Select Part Type"
            ddlUOM.SelectedIndex = 0;      // Assumes first item is "Select UOM"
            ddlmaterialtype.SelectedIndex = 0; // Assumes first item is default
            ddlshop.SelectedIndex = 0;     // Assumes first item is default
            ddlshop1.SelectedIndex = 0;    // Assumes first item is default
            ddlactivatestate.SelectedIndex = 0; // Assumes first item is default

            // Reset any other UI elements if needed (e.g., labels, visibility)
            lbalert.Visible = false;
            lbalert.Text = string.Empty;
            btn_Save.Text = "Save"; // Reset button text to "Save" for new entry
            Session["ids"] = null;  // Clear the session variable used for updates
        }
        protected void btn_clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PART_MASTER.aspx");
        }

        //private void DetailGrid()
        //{
        //    try
        //    {
        //        GridDetail.DataSource = null;

        //        con.Open();
        //        SqlDataReader rdr = null;
        //        //string qry = "SELECT DISTINCT ID,PART_NO,PART_NAME,DESCRIPTION,SPECIFICATION,type,CHAPTER_HEADING FROM PART_MASTER  ";
        //        string qry = "SELECT ID,PART_NO,PART_NAME,DESCRIPTION,SPECIFICATION,type,CHAPTER_HEADING FROM PART_MASTER order by TIME_STAMP  desc ";

        //        SqlDataAdapter da = new SqlDataAdapter(qry, con);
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

        //    catch (Exception ex)
        //    {

        //    }
        //}
        private void DetailGrid()
        {
            try
            {
                GridDetail.Visible =true;
                GridDetail.DataSource = null;

                string department = Session["department"] != null ? Session["department"].ToString().ToUpper() : "";
                string division = Session["division"] != null ? Session["division"].ToString().ToUpper() : "";
               
                string qry = "";

                
                    qry = "SELECT ID, PART_NO, PART_NAME, DESCRIPTION, ACTIVATE_STATE,SPECIFICATION, type, CHAPTER_HEADING " +
      "FROM PART_MASTER ORDER BY TIME_STAMP DESC";
                

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(qry, con);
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
            }
            catch (Exception ex)
            {
                // Optional: handle or log error
            }
        }


        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                try
                {
                    string Id = e.CommandArgument.ToString();
                    string query = "SELECT * FROM [PART_MASTER] WHERE ID = @ID";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ID", Id);
                            con.Open();
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.Read())
                            {
                                txt_partno.Text = reader["PART_NO"].ToString().Trim();
                                txt_partname.Text = reader["PART_NAME"].ToString().Trim();
                                txt_hsnasccode.Text = reader["CHAPTER_HEADING"].ToString().Trim();
                                txt_uom.Text = reader["UOM"].ToString().Trim();
                                txt_rmweight.Text = reader["RM_WEIGHT"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["RM_WEIGHT"].ToString()) ? "0.00" : reader["RM_WEIGHT"].ToString().Trim();
                                txt_basicrate.Text = reader["BASIC"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["BASIC"].ToString()) ? "0.00" : reader["BASIC"].ToString().Trim();
                                txt_gateno.Text = reader["GATE_NO"].ToString().Trim();
                                txt_gateno1.Text = reader["GATE_NO_"].ToString().Trim();
                                txt_model.Text = reader["MODEL"].ToString().Trim();
                                txt_stuffqty.Text = reader["STUFF_QTY"].ToString().Trim();
                                txt_Scrapweight.Text = reader["SCRAP_WEIGHT"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["SCRAP_WEIGHT"].ToString()) ? "0.00" : reader["SCRAP_WEIGHT"].ToString().Trim();
                                txt_materialtype.Text = reader["MATERIAL_TYPE"].ToString().Trim();
                                txt_shopcode.Text = reader["SHOP_CODE"].ToString().Trim();
                                txt_shopcode1.Text = reader["SHOP_CODE1"].ToString().Trim();
                                txt_description.Text = reader["DESCRIPTION"].ToString().Trim();
                                txt_parttype.Text = reader["type"].ToString().Trim();
                                txt_specification.Text = reader["SPECIFICATION"].ToString().Trim();
                                txt_yieldqty.Text = reader["YIELD_QUANTITY"].ToString().Trim();
                                txt_plant.Text = reader["plant"].ToString().Trim();
                                txt_plant1.Text = reader["PLANT_"].ToString().Trim();
                                txt_shop.Text = reader["SHOP"].ToString().Trim();
                                txt_shop1.Text = reader["SHOP1"].ToString().Trim();
                                txt_unit.Text = reader["UNIT"].ToString().Trim();
                                txt_vendorcode.Text = reader["vendor_code"].ToString().Trim();
                                txt_activatestate.Text = reader["ACTIVATE_STATE"].ToString().Trim();
                                txt_length.Text = reader["LENGTH"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["LENGTH"].ToString()) ? "0.00" : reader["LENGTH"].ToString().Trim();
                                txt_speccode.Text = reader["SPEC_CODE"].ToString().Trim();
                                txt_thickness.Text = reader["THICKNESS"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["THICKNESS"].ToString()) ? "0.00" : reader["THICKNESS"].ToString().Trim();
                                txt_gravity.Text = reader["GEN"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["GEN"].ToString()) ? "0.00" : reader["GEN"].ToString().Trim();
                                txt_width.Text = reader["WIDTH"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["WIDTH"].ToString()) ? "0.00" : reader["WIDTH"].ToString().Trim();

                                // Handle image display
                                if (reader["IMAGE_DATA"] != DBNull.Value && reader["IMAGE_DATA"] != null)
                                {
                                    byte[] imageBytes = (byte[])reader["IMAGE_DATA"];
                                    if (imageBytes.Length > 0)
                                    {
                                        string base64String = Convert.ToBase64String(imageBytes);
                                        // Assuming the image is JPEG; adjust MIME type if needed
                                        imgPartImage.ImageUrl = $"data:image/jpeg;base64,{base64String}";
                                        imgPartImage.Visible = true;
                                        lblImageError.Visible = false;
                                    }
                                    else
                                    {
                                        imgPartImage.Visible = false;
                                        lblImageError.Visible = true;
                                        lblImageError.Text = "No image available";
                                    }
                                }
                                else
                                {
                                    imgPartImage.Visible = false;
                                    lblImageError.Visible = true;
                                    lblImageError.Text = "No image available";
                                }
                            }
                            reader.Close();
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                    lblImageError.Visible = true;
                    lblImageError.Text = "Error loading image: " + ex.Message;
                }
            }
        }

        private void BindCompanyDropdown()
        {
            try
            {
                string query = "SELECT COMP_ID FROM CUSTOMER_MASTER";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        ddladdcompanyid.DataSource = rdr;
                        ddladdcompanyid.DataTextField = "COMP_ID";
                        ddladdcompanyid.DataValueField = "COMP_ID";
                        ddladdcompanyid.DataBind();
                        rdr.Close();
                    }
                }
                ddladdcompanyid.Items.Insert(0, new ListItem("Select ID", ""));
            }
            catch (Exception ex)
            {

            }
        }

        protected void ddladdcompanyid_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCompId = ddladdcompanyid.SelectedValue;

            if (!string.IsNullOrEmpty(selectedCompId))
            {
                string query = "SELECT COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID = @CompId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CompId", selectedCompId);
                        conn.Open();

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            txt_compname.Text = result.ToString();
                        }
                        else
                        {
                            txt_compname.Text = string.Empty;
                        }
                    }
                }
            }
            else
            {
                txt_compname.Text = string.Empty;
            }
            hfModalState.Value = "open";
        }
        protected void edit_Command1(object sender, CommandEventArgs e)
        {

                #region Query Process
                try
                {
                btn_Save.Text = "Update";
                string Id = e.CommandArgument.ToString();
                    Session["ids"] = Id;
                    Label1.Text = Id;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "SELECT * FROM PART_MASTER WHERE ID = @ID";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@ID", Id);

                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.Read())
                        {
                            txtpartnumber.Text = rdr["PART_NO"].ToString().Trim();
                            txtpartnumber.Enabled = false;
                            txtmodel.Text = rdr["MODEL"].ToString().Trim();
                            txtspecification.Text = rdr["SPECIFICATION"].ToString().Trim();
                            txtbasicrate.Text = rdr["BASIC"] == DBNull.Value || string.IsNullOrWhiteSpace(rdr["BASIC"].ToString())
    ? "0.00"
    : rdr["BASIC"].ToString().Trim();
                            //txtbasicrate.Text = rdr["BASIC"].ToString().Trim();
                            txtplant.Text = rdr["plant"].ToString().Trim();
                            txtplant1.Text = rdr["PLANT_"].ToString().Trim();
                            
                            txtpartname.Text = rdr["PART_NAME"].ToString().Trim();
                        txtpartname.Enabled = false;
                        //txtthickness.Text = rdr["THICKNESS"].ToString().Trim();
                        //txtwidth.Text = rdr["WIDTH"].ToString().Trim();
                        //txtlength.Text = rdr["LENGTH"].ToString().Trim();
                        //txtspec.Text = rdr["SPECIFICATION"].ToString().Trim();

                        //ddlPartType.Text = rdr["type"].ToString().Trim();
                        ddlPartType.SelectedItem.Text = rdr["type"].ToString().Trim();
                            txtrmweight.Text = rdr["RM_WEIGHT"].ToString().Trim();
                            //ddlmaterialtype.Text = rdr["MATERIAL_TYPE"].ToString().Trim();
                            ddlmaterialtype.SelectedItem.Text = rdr["MATERIAL_TYPE"].ToString().Trim();
                            txtgateno.Text = rdr["GATE_NO"].ToString().Trim();
                            txtgateno1.Text = rdr["GATE_NO_"].ToString().Trim();
                            txtdescription.Text = rdr["DESCRIPTION"].ToString().Trim();
                            ddlUOM.SelectedItem.Text = rdr["UOM"].ToString().Trim();
                            txtscarpweight.Text = string.IsNullOrWhiteSpace(rdr["SCRAP_WEIGHT"].ToString()) ? "0.00" : rdr["SCRAP_WEIGHT"].ToString().Trim();
                            //txtscarpweight.Text = rdr["SCRAP_WEIGHT"].ToString().Trim();
                            //ddlunit.SelectedItem.Text = rdr["UNIT"].ToString().Trim();
                            ddlshop.Text = rdr["SHOP"].ToString().Trim();
                            ddlshop1.Text = rdr["SHOP1"].ToString().Trim();
                        string hsnCode = rdr["CHAPTER_HEADING"]?.ToString()?.Trim();

                        if (!string.IsNullOrEmpty(hsnCode))
                        {
                            // Try to select it from the active list
                            ListItem item = ddlHSNCode.Items.FindByValue(hsnCode);
                            if (item != null)
                            {
                                ddlHSNCode.SelectedValue = hsnCode;
                            }
                            else
                            {
                                // If the HSN code exists in the old record but is no longer active,
                                // still show it in the dropdown so user can see the correct value
                                ddlHSNCode.Items.Insert(1, new ListItem(hsnCode, hsnCode));
                                ddlHSNCode.SelectedValue = hsnCode;
                            }
                        }
                        else
                        {
                            ddlHSNCode.SelectedIndex = 0; // "-- Select HSN Code --"
                        }
                        txtstuffqty.Text = rdr["STUFF_QTY"].ToString().Trim();
                            txtyieldqty.Text = rdr["YIELD_QUANTITY"].ToString().Trim();
                            txtvendorcode.Text = rdr["vendor_code"].ToString().Trim();
                            txtshopcode.Text = rdr["SHOP_CODE"].ToString().Trim();
                            txtshopcode1.Text = rdr["SHOP_CODE1"].ToString().Trim();
                            txtpartid.Text = rdr["PART_ID"].ToString().Trim();
                            txtcontainer.Text = rdr["CONTAINER"].ToString().Trim();
                            txtwidth.Text = rdr["WIDTH"].ToString().Trim();
                            txtsubcategory.Text = rdr["SUB_CATOGORY"].ToString().Trim();
                            txtsarea.Text = rdr["s_area"].ToString().Trim();
                            txteur.Text = rdr["EUR"].ToString().Trim();
                            txtcoilno.Text = rdr["COIL_NO"].ToString().Trim();
                            txtlocation.Text = rdr["LOCATION"].ToString().Trim();
                            txtopstock.Text = rdr["OP_STOCK"].ToString().Trim();
                            txtrmcost.Text = rdr["RM_COST"].ToString().Trim();
                            txtalccode.Text = rdr["ALC_CODE"].ToString().Trim();
                            txtgen.Text = rdr["GEN"].ToString().Trim();
                            txtfreight.Text = rdr["FREIGHT"].ToString().Trim();
                            txtstdweight.Text = rdr["STD_WEIGHT"].ToString().Trim();
                            txtopqty.Text = rdr["OP_QTY"].ToString().Trim();
                            txtnoc.Text = rdr["noc"].ToString().Trim();
                            txtlocbin.Text = rdr["LOC_BIN"].ToString().Trim();
                            txtamortisation.Text = rdr["AMORTISATION"].ToString().Trim();
                            txtthickness.Text = rdr["THICKNESS"].ToString().Trim();
                            txtcategory.Text = rdr["CATOGORY"].ToString().Trim();
                            txtlr.Text = rdr["L_R"].ToString().Trim();
                            txtdom.Text = rdr["DOM"].ToString().Trim();
                            txtgravity.Text = rdr["GEN"].ToString().Trim();

                            txtlength.Text = rdr["LENGTH"].ToString().Trim();
                            txtspec.Text = rdr["SPEC_CODE"].ToString().Trim();

                            string part1 = ddlPartType.SelectedItem.Text.Trim();
                            if (part1 == "RAW MATERIAL")
                            {
                                ddlactivatestate.Text = "";
                            }
                            else
                            {
                                ddlactivatestate.Text = rdr["ACTIVATE_STATE"].ToString().Trim();
                            }
                            //parttypes();                        
                        }
                        rdr.Close();

                        //DetailGrid();
                    }

                    string part = ddlPartType.SelectedItem.Text.Trim();
                    if (part == "RAW MATERIAL")
                    {
                        //using (SqlConnection con = new SqlConnection(connectionString))
                        //{
                        //    con.Open();

                        //    string query_ = "SELECT * FROM SUB_PARTNO WHERE PARTNO = @partno and COMPANY_ID = @compid";

                        //    SqlCommand cmd_ = new SqlCommand(query_, con);
                        //    cmd_.Parameters.AddWithValue("@partno", txtpartnumber.Text);
                        //    cmd_.Parameters.AddWithValue("@compid", ddlactivatestate.SelectedItem.Text);

                        //    SqlDataReader rdr_ = cmd_.ExecuteReader();
                        //    if (rdr_.Read())
                        //    {
                        //        // Set values from the first row
                        //        ddlPartType.SelectedItem.Text = rdr_["PART_TYPE"].ToString().Trim();
                        //        txtpartnumber.Enabled = false;
                        //        txtpartnumber.Text = rdr_["PARTNO"].ToString().Trim();
                        //        txtthickness.Text = rdr_["THICKNESS"].ToString().Trim();
                        //        txtwidth.Text = rdr_["WIDTH"].ToString().Trim();
                        //        txtlength.Text = rdr_["LENGTH"].ToString().Trim();
                        //        txtspec.Text = rdr_["SPECIFICATION"].ToString().Trim();
                        //        txtgravity.Text = rdr_["GEN"].ToString().Trim();

                        //        // After reading the first row, close the reader for the initial values
                        //        rdr_.Close();

                        //        // Re-open the connection and use ExecuteReader to fetch multiple SUB_PARTNO values
                        //        string subquery = "SELECT SUB_PARTNO FROM SUB_PARTNO WHERE PARTNO = @partno and COMPANY_ID = @compid";
                        //        SqlCommand cmd1 = new SqlCommand(subquery, con);
                        //        cmd1.Parameters.AddWithValue("@partno", txtpartnumber.Text);
                        //        cmd1.Parameters.AddWithValue("@compid", ddlactivatestate.SelectedItem.Text);

                        //        // Execute the query and read multiple results
                        //        SqlDataReader rdr1 = cmd1.ExecuteReader();
                        //        List<string> selectedValues = new List<string>();

                        //        while (rdr1.Read())
                        //        {
                        //            selectedValues.Add(rdr1["SUB_PARTNO"].ToString().Trim());
                        //        }
                        //        rdr1.Close();

                        //        // Now, loop through each item in the dropdown and select those that match
                        //        foreach (ListItem item in ddlPartno_name.Items)
                        //        {
                        //            if (selectedValues.Contains(item.Value))
                        //            {
                        //                item.Selected = true;
                        //            }
                        //        }
                        //    }
                        //}
                        //divlength.Visible = true; divthick.Visible = true; divwidth.Visible = true; divspec.Visible = true; txtpartnumber.ReadOnly = true; divgravity.Visible = true; txtpartname.ReadOnly = true; txtdescription.ReadOnly = true; check.Visible = true;

                        //txtthickness.ReadOnly = true;
                        //txtspec.ReadOnly = true;
                        //txtwidth.ReadOnly = true;
                        //txtlength.ReadOnly = true;
                        //txtpartnumber.ReadOnly = true;

                    }


                    else
                    {
                        //divlength.Visible = false;
                        //divthick.Visible = false;
                        //divwidth.Visible = false;
                        //divspec.Visible = false;
                        //txtpartnumber.ReadOnly = false;
                        //divgravity.Visible = false;
                        //txtpartname.ReadOnly = false; txtdescription.ReadOnly = false;
                        //check.Visible = false;

                    }
                    btn_Save.Text = "Update";
                    //DetailGrid();
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                #endregion

            
            // DetailGrid();
            //Response.Redirect("PART_MASTER.aspx");
        }
        protected void delete_Command1(object sender, CommandEventArgs e)
        {
           
                    string id = Convert.ToString(e.CommandArgument);
                    try
                    {
                        string del_qry = "Delete from PART_MASTER WHERE ID ='" + id.ToString().Trim() + "'";
                        SqlCommand cmd = new SqlCommand(del_qry, con);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                        //DetailGrid();
                    }
                    catch (Exception ex)
                    {
                        Utilities.LogErrors(ex);
                    }
                    //DetailGrid();
                    Response.Redirect("PART_MASTER.aspx");
                }
            
        

        //[WebMethod]
        //public static string SaveData(List<GridData> gridData)
        //{
        //    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        //    string partname = "";
        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(connectionString))
        //        {
        //            con.Open();


        //            foreach (var row in gridData)
        //            {

        //                string p_query = "Select * from PART_MASTER where PartNo = '" + row.PartNo + "' ";
        //                using (SqlConnection conn = new SqlConnection(connectionString))
        //                {
        //                    using (SqlCommand cmd = new SqlCommand(p_query, conn))
        //                    {
        //                        con.Open();
        //                        SqlDataReader rdr = cmd.ExecuteReader();
        //                        partname = rdr[0].ToString();
        //                    }

        //                    string query = "INSERT INTO PART_MASTER (ACTIVATE_STATE, PART_NO, type) " +
        //                           "VALUES (@CompanyID, @PartNo, @PartType)";

        //                    using (SqlCommand cmd = new SqlCommand(query, con))
        //                    {
        //                        cmd.Parameters.AddWithValue("@CompanyID", row.CompanyId);
        //                        cmd.Parameters.AddWithValue("@PartNo", row.PartNo);
        //                        //cmd.Parameters.AddWithValue("@CompanyName", row.CompanyName);
        //                        cmd.Parameters.AddWithValue("@PartType", row.PartType);
        //                        cmd.ExecuteNonQuery();
        //                    }
        //                }
        //            }
        //        }
        //        return "Success";
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}

        //public class GridData
        //{
        //    public string CompanyId { get; set; }
        //    public string PartNo { get; set; }
        //    public string CompanyName { get; set; }
        //    public string PartType { get; set; }
        //}

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            // Get current DataTable from Session
            DataTable dt = Session["PartData"] as DataTable;

            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add("CompanyID");
                dt.Columns.Add("CompanyName");
                dt.Columns.Add("PartNo");
                dt.Columns.Add("PartType");
            }

            if (string.IsNullOrWhiteSpace(ddladdcompanyid.SelectedItem?.Text) || ddladdcompanyid.SelectedItem.Text == "Select ID")
            {
                partaddlbl.Text = "Company ID cannot be empty or 'Select ID'!";
                partaddlbl.Visible = true;  // Make sure the label is visible
                hfModalState.Value = "open";
            }
            else
            {

                // Add new row
                DataRow dr = dt.NewRow();
                dr["CompanyID"] = ddladdcompanyid.SelectedItem.Text;


                dr["CompanyName"] = txt_compname.Text.Trim();
                dr["PartNo"] = txt_part_no.Text.Trim();
                dr["PartType"] = txt_part_type.Text.Trim();
                dt.Rows.Add(dr);

                Session["PartData"] = dt;
                //GridView1.DataSource = dt;
                //GridView1.DataBind();
                BindGridView(dt);

                // Clear input fields
                ddladdcompanyid.SelectedIndex = 0;
                txt_compname.Text = string.Empty;
                //txt_part_no.Text = string.Empty;
                //txt_part_type.Text = string.Empty;
            }
            hfModalState.Value = "open";
        }

        private void BindGridView(DataTable dt)
        {
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            DataTable dt = Session["PartData"] as DataTable;
            string partname = ""; string partid = ""; string coilno = ""; string spec = ""; string basic = ""; string freigth = ""; string amortisation = ""; string uom = ""; string gateno = "";
            string chap_heading = ""; string desc = ""; string container = ""; string stuff_qty = ""; string location = ""; string shop = ""; string shopcode = ""; string std_weight = ""; string thickness = "";
            string width = ""; string unit = ""; string model = ""; string opstock = ""; string opqty = ""; string category = ""; string subcategory = ""; string rmcost = ""; string noc = "";
            string vendorcode = ""; string s_area = ""; string plant = ""; string userstamp = ""; string plant1 = ""; string gateno1 = ""; string shopcode1 = ""; string shop1 = ""; string lr = "";
            string alc_code = ""; string locbin = ""; string dom = ""; string eur = ""; string gen = ""; string gravity = ""; string rmweight = ""; string scrapweight = ""; string yieldqty = ""; string materialtype = "";

            if (dt != null && dt.Rows.Count > 0)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();  // Ensure the connection is open before executing any query.

                    foreach (DataRow row in dt.Rows)
                    {
                        // Use a parameterized query to avoid SQL Injection.
                        string p_query = "SELECT * FROM PART_MASTER WHERE PART_NO = @PartNo";
                        using (SqlCommand cmd = new SqlCommand(p_query, conn))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", row["PartNo"]);

                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.Read())  // Check if any row is returned.
                                {
                                    partname = rdr["PART_NAME"].ToString();
                                    partid = rdr["PART_ID"].ToString();
                                    coilno = rdr["COIL_NO"].ToString();
                                    spec = rdr["SPECIFICATION"].ToString();
                                    basic = rdr["BASIC"].ToString();
                                    freigth = rdr["FREIGHT"].ToString();
                                    amortisation = rdr["AMORTISATION"].ToString();
                                    uom = rdr["UOM"].ToString();
                                    gateno = rdr["GATE_NO"].ToString();
                                    chap_heading = rdr["CHAPTER_HEADING"].ToString();
                                    desc = rdr["DESCRIPTION"].ToString();
                                    container = rdr["CONTAINER"].ToString();
                                    stuff_qty = rdr["STUFF_QTY"].ToString();
                                    location = rdr["LOCATION"].ToString();
                                    shop = rdr["SHOP"].ToString();
                                    shopcode = rdr["SHOP_CODE"].ToString();
                                    std_weight = rdr["STD_WEIGHT"].ToString();
                                    thickness = rdr["THICKNESS"].ToString();
                                    width = rdr["WIDTH"].ToString();
                                    unit = rdr["UNIT"].ToString();
                                    model = rdr["MODEL"].ToString();
                                    opstock = rdr["OP_STOCK"].ToString();
                                    opqty = rdr["OP_QTY"].ToString();
                                    category = rdr["CATOGORY"].ToString();
                                    subcategory = rdr["SUB_CATOGORY"].ToString();
                                    rmcost = rdr["RM_COST"].ToString();
                                    noc = rdr["noc"].ToString();
                                    vendorcode = rdr["vendor_code"].ToString();
                                    s_area = rdr["s_area"].ToString();
                                    plant = rdr["plant"].ToString();
                                    userstamp = rdr["USER_STAMP"].ToString();
                                    plant1 = rdr["PLANT_"].ToString();
                                    gateno1 = rdr["GATE_NO_"].ToString();
                                    shopcode1 = rdr["SHOP_CODE1"].ToString();
                                    shop1 = rdr["SHOP1"].ToString();
                                    lr = rdr["L_R"].ToString();
                                    alc_code = rdr["ALC_CODE"].ToString();
                                    locbin = rdr["LOC_BIN"].ToString();
                                    dom = rdr["DOM"].ToString();
                                    eur = rdr["EUR"].ToString();
                                    gravity = rdr["GEN"].ToString();
                                    rmweight = rdr["RM_WEIGHT"].ToString();
                                    scrapweight = rdr["SCRAP_WEIGHT"].ToString();
                                    yieldqty = rdr["YIELD_QUANTITY"].ToString();
                                    materialtype = rdr["MATERIAL_TYPE"].ToString();
                                }
                            }
                        }

                        // Insert data into PART_MASTER table
                        string insertQuery = "INSERT INTO PART_MASTER (ACTIVATE_STATE,PART_ID,PART_NO,type,PART_NAME,PART_ID,COIL_NO,SPECIFICATION,BASIC,FREIGHT,AMORTISATION,UOM,GATE_NO,CHAPTER_HEADING,DESCRIPTION,CONTAINER,STUFF_QTY,LOCATION,SHOP,SHOP_CODE,STD_WEIGHT,THICKNESS,WIDTH,UNIT,MODEL,OP_STOCK,OP_QTY,CATOGORY,SUB_CATOGORY,RM_COST,noc,vendor_code,s_area,plant,USER_STAMP,TIME_STAMP,PLANT_,GATE_NO_,SHOP_CODE1,SHOP1,L_R,ALC_CODE,LOC_BIN,DOM,EUR,GEN,RM_WEIGHT,SCRAP_WEIGHT,YIELD_QUANTITY,MATERIAL_TYPE) " +
                            "VALUES (@CompanyID,@PartNo ,@PartNo, @PartType,@PartName,@PartID,@Coilno,@Spec,@Basic,@Freight,@Amortisation,@UOM,@Gateno,@Chapterheading,@Description,@Container,@StuffQty,@Location,@Shop,@Shopcode,@StdWeight,@Thickness,@Width,@Unit,@Model," +
                            "@OPStock,@OPQty,@Category,@SubCategory,@RMCost,@NOC,@VendorCode,@SArea,@Plant,@Userstamp,@Timestamp,@Plant1,@Gateno1,@ShopCode1,@Shop1,@LR,@ALCCode,@Locbin,@DOM,@EUR,@GEN,@RMWeight,@ScrapWeight,@YieldQty,@MaterialType)";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@CompanyID", row["CompanyID"]);
                            //insertCmd.Parameters.AddWithValue("@PartID", row["PartNo"]);
                            insertCmd.Parameters.AddWithValue("@PartNo", row["PartNo"]);
                            insertCmd.Parameters.AddWithValue("@PartType", row["PartType"]);
                            insertCmd.Parameters.AddWithValue("@PartName", partname);
                            insertCmd.Parameters.AddWithValue("@PartID", partid);
                            insertCmd.Parameters.AddWithValue("@Coilno", coilno);
                            insertCmd.Parameters.AddWithValue("@Spec", spec);
                            insertCmd.Parameters.AddWithValue("@Basic", basic);
                            insertCmd.Parameters.AddWithValue("@Freight", freigth);
                            insertCmd.Parameters.AddWithValue("@Amortisation", amortisation);
                            insertCmd.Parameters.AddWithValue("@UOM", uom);
                            insertCmd.Parameters.AddWithValue("@Gateno", gateno);
                            insertCmd.Parameters.AddWithValue("@Chapterheading", chap_heading);
                            insertCmd.Parameters.AddWithValue("@Description", desc);
                            insertCmd.Parameters.AddWithValue("@Container", container);
                            insertCmd.Parameters.AddWithValue("@StuffQty", stuff_qty);
                            insertCmd.Parameters.AddWithValue("@Location", location);
                            insertCmd.Parameters.AddWithValue("@Shop", shop);
                            insertCmd.Parameters.AddWithValue("@Shopcode", shopcode);
                            insertCmd.Parameters.AddWithValue("@StdWeight", std_weight);
                            insertCmd.Parameters.AddWithValue("@Thickness", thickness);
                            insertCmd.Parameters.AddWithValue("@Width", width);
                            insertCmd.Parameters.AddWithValue("@Unit", unit);
                            insertCmd.Parameters.AddWithValue("@Model", model);
                            insertCmd.Parameters.AddWithValue("@OPStock", opstock);
                            insertCmd.Parameters.AddWithValue("@OPQty", opqty);
                            insertCmd.Parameters.AddWithValue("@Category", category);
                            insertCmd.Parameters.AddWithValue("@SubCategory", subcategory);
                            insertCmd.Parameters.AddWithValue("@RMCost", rmcost);
                            insertCmd.Parameters.AddWithValue("@NOC", noc);
                            insertCmd.Parameters.AddWithValue("@VendorCode", vendorcode);
                            insertCmd.Parameters.AddWithValue("@SArea", s_area);
                            insertCmd.Parameters.AddWithValue("@Plant", plant);
                            insertCmd.Parameters.AddWithValue("@Userstamp", userstamp);
                            insertCmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                            insertCmd.Parameters.AddWithValue("@Plant1", plant1);
                            insertCmd.Parameters.AddWithValue("@Gateno1", gateno1);
                            insertCmd.Parameters.AddWithValue("@ShopCode1", shopcode1);
                            insertCmd.Parameters.AddWithValue("@Shop1", shop1);
                            insertCmd.Parameters.AddWithValue("@LR", lr);
                            insertCmd.Parameters.AddWithValue("@ALCCode", alc_code);
                            insertCmd.Parameters.AddWithValue("@Locbin", locbin);
                            insertCmd.Parameters.AddWithValue("@DOM", dom);
                            insertCmd.Parameters.AddWithValue("@EUR", eur);
                            insertCmd.Parameters.AddWithValue("@GEN", gravity);
                            insertCmd.Parameters.AddWithValue("@RMWeight", rmweight);
                            insertCmd.Parameters.AddWithValue("@ScrapWeight", scrapweight);
                            insertCmd.Parameters.AddWithValue("@YieldQty", yieldqty);
                            insertCmd.Parameters.AddWithValue("@MaterialType", materialtype);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }

                // Clear session and GridView after saving
                //Session["PartData"] = null;
                //GridView1.DataSource = null;
                //GridView1.DataBind();
                Response.Write("<script>alert('Data saved successfully!');</script>");
            }
            else
            {
                Response.Write("<script>alert('No data to save.');</script>");
            }
            //DetailGrid();
            // Response.Redirect("PART_MASTER.aspx");
        }


        public void rawvalidate()
        {
              if (ddlmaterialtype.SelectedItem.Text.Trim() == "Select Material Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Material Type ";
                ddlmaterialtype.Focus();
                
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtthickness.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Thickness ";
                txtthickness.Focus();
               
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtwidth.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Width ";
                txtwidth.Focus();
                
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtlength.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Length ";
                txtlength.Focus();
              
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtgravity.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Gravity ";
                txtgravity.Focus();
               
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtspecification.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Specification ";
                txtspecification.Focus();
                
                return;
            }
            else if (ddlUOM.SelectedItem.Text.Trim() == "Select UOM")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select UOM ";
                ddlUOM.Focus();
              
                return;
            }

        }

        public void Validationtextox()
        {           
             if (string.IsNullOrWhiteSpace(txtpartnumber.Text))//txt_part_no
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Part Number ";
                txtpartnumber.Focus();
                
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtpartname.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Part Name ";
                txtpartname.Focus();
               
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtdescription.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Description ";
                txtdescription.Focus();
              
                return;
            }
            if (ddlHSNCode.SelectedValue == "" || ddlHSNCode.SelectedIndex == 0)
            {
                lbalert.Visible = true;
                lbalert.Text = "Please select HSN/SAC Code";
                ddlHSNCode.Focus();
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtmodel.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Model ";
                txtmodel.Focus();
             
                return;
            }

            else if (ddlUOM.SelectedItem.Text.Trim() == "Select UOM")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select UOM ";
                ddlUOM.Focus();
               
                return;
            }
            //else if (string.IsNullOrWhiteSpace(txtstuffqty.Text))
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Enter Stuff Quantity ";
            //    txtstuffqty.Focus();
              
            //    return;
            //}

            else if (string.IsNullOrWhiteSpace(txtspecification.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Specification ";
                txtspecification.Focus();
               
                return;
            }
            //else if (string.IsNullOrWhiteSpace(txtrmweight.Text))
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Enter RM Weight ";
            //    txtrmweight.Focus();
               
            //    return;
            //}

            //else if (string.IsNullOrWhiteSpace(txtscarpweight.Text))
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Enter Scrap Weight ";
            //    txtscarpweight.Focus();
            //    DetailGrid();
            //    return;
            //}

            else if (string.IsNullOrWhiteSpace(txtyieldqty.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Yield Quantity ";
                txtyieldqty.Focus();
               
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtbasicrate.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Basic Rate ";
                txtbasicrate.Focus();
               
                return;
            }
            else if (ddlmaterialtype.SelectedItem.Text.Trim() == "Select Material Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Material Type ";
                ddlmaterialtype.Focus();
              
                return;
            }

            //else if (ddlunit.SelectedItem.Text.Trim() == "Select Unit")
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "Please Select Unit ";
            //    ddlunit.Focus();
            //    DetailGrid();
            //    return;
            //}
            else if (string.IsNullOrWhiteSpace(txtvendorcode.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vendor Code ";
                txtvendorcode.Focus();
               
                return;
            }


            else if (ddlactivatestate.SelectedItem.Text.Trim() == "Select ID")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Company Id ";
                ddlactivatestate.Focus();
               
                return;
            }
        }

        public void Validationtextox2()
        {
            if (string.IsNullOrWhiteSpace(txtplant.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Plant ";
                txtplant.Focus();
                //DetailGrid();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtgateno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Gate Number ";
                txtgateno.Focus();
                //DetailGrid();
                return;
            }
            else if (ddlshop.SelectedItem.Text.Trim() == "Select Shop")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Shop ";
                ddlshop.Focus();
                //DetailGrid();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtshopcode.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Shop Code ";
                txtshopcode.Focus();
               
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtplant1.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Plant 1 ";
                txtplant1.Focus();
              
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtgateno1.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Gate Number 1 ";
                txtgateno1.Focus();
                
                return;
            }

            else if (ddlshop1.SelectedItem.Text.Trim() == "Select Shop 1")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Shop 1 ";
                ddlshop1.Focus();
               
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtshopcode1.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Shop Code 1 ";
                txtshopcode1.Focus();
               
                return;
            }
        }


        public void parttypes()
        {
            //string part = ddlPartType.SelectedItem.Text.Trim();
            //if (part == "RAW MATERIAL") { divlength.Visible = true; divthick.Visible = true; divwidth.Visible = true; divspec.Visible = true; txtpartnumber.ReadOnly = true; divgravity.Visible = true; txtpartname.ReadOnly = true; txtdescription.ReadOnly = true; check.Visible = true; }
            //else { divlength.Visible = false; divthick.Visible = false; divwidth.Visible = false; divspec.Visible = false; txtpartnumber.ReadOnly = false; divgravity.Visible = false; txtpartname.ReadOnly = false; txtdescription.ReadOnly = false; check.Visible = false; }

        }

        protected void ddlPartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            parttypes();
        }

        //protected void txtspec_TextChanged(object sender, EventArgs e)
        //{
        //    //rawvalidate();
        //    if (lbalert.Visible)
        //    {
        //        parttypes();
        //        return;
        //    }
        //    string width = ""; string length = ""; string thickness = ""; string spec = "";

        //    string part = ddlPartType.SelectedItem.Text.Trim();
        //    if (part == "RAW MATERIAL")
        //    {
        //        string material = ddlmaterialtype.SelectedItem.Text.Trim();
        //        if (material != "COIL")
        //        {
        //            width = Regex.Replace(txtwidth.Text.Trim(), @"[ .]", "");
        //            length = Regex.Replace(txtlength.Text.Trim(), @"[ .]", "");
        //            thickness = Regex.Replace(txtthickness.Text.Trim(), @"[ .]", "");
        //            spec = Regex.Replace(txtspec.Text.Trim(), @"[ .]", "");


        //            width = width.ToString().PadLeft(4, '0');
        //            length = length.ToString().PadLeft(4, '0');
        //            thickness = thickness.ToString().PadRight(3, '0');
        //            spec = spec.ToString().PadRight(2, '0');

        //        }
        //        else
        //        {
        //            spec = Regex.Replace(txtspec.Text.Trim(), @"[ .]", "");
        //            thickness = Regex.Replace(txtthickness.Text.Trim(), @"[ .]", "");
        //            width = Regex.Replace(txtwidth.Text.Trim(), @"[ .]", "");


        //            width = width.ToString().PadLeft(4, '0');
        //            thickness = thickness.ToString().PadRight(3, '0');
        //            length = txtlength.Text.Trim();
        //            spec = spec.ToString().PadRight(2, '0');
        //        }
        //    }



        //    string combinedvalue = $"{spec}{thickness}{width}{length}";

        //    txtpartnumber.Text = combinedvalue;
        //    divlength.Visible = true; divthick.Visible = true; divwidth.Visible = true; divspec.Visible = true; txtpartnumber.ReadOnly = true; divgravity.Visible = true;
        //}

        public void Validationtexto1()
        {
            if (string.IsNullOrWhiteSpace(txtthickness.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Thickness ";
                txtthickness.Focus();
                DetailGrid();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtwidth.Text))//txt_part_no
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Width ";
                txtwidth.Focus();
                DetailGrid();
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtlength.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Length ";
                txtlength.Focus();
                DetailGrid();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtspec.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Specification ";
                txtspec.Focus();
                DetailGrid();
                return;
            }
        }

        protected void ddlmaterialtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPartType.SelectedItem.Text.Trim() == "Select Part Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Part Type ";
                ddlPartType.Focus();              
                return;
            }
            string part = ddlPartType.SelectedItem.Text.Trim();

            if (part == "RAW MATERIAL")
            {

                string material = ddlmaterialtype.SelectedItem.Text.Trim();
                if (material == "COIL")
                {
                    txtlength.Text = "COIL";
                }
                else { txtlength.Text = ""; }

                divlength.Visible = true; divthick.Visible = true; divwidth.Visible = true; divspec.Visible = true; txtpartnumber.ReadOnly = true; divgravity.Visible = true; txtpartname.ReadOnly = true; txtdescription.ReadOnly = true;

            }
            else if(part == "SUBPART")
            {
               txt_rmweight.ReadOnly=true;txt_Scrapweight.ReadOnly=true;txt_model.ReadOnly = true;txt_yieldqty.ReadOnly=true;txt_stuffqty.ReadOnly = true;
                txt_rmweight.Text = "0";txt_Scrapweight.Text = "0";txt_model.Text = "SHI"; txt_yieldqty.Text = "1";txt_stuffqty.Text="1";   


            }

            else { divlength.Visible = false; divthick.Visible = false; divwidth.Visible = false; divspec.Visible = false; txtpartnumber.ReadOnly = false; divgravity.Visible = false; txtpartname.ReadOnly = false; txtdescription.ReadOnly = false; }

        }

        //protected void txtgravity_TextChanged(object sender, EventArgs e)
        //{
        //    //rawvalidate();
        //    if (lbalert.Visible)
        //    {
        //        parttypes();
        //        return;
        //    }
        //    string width = ""; string length = ""; string thickness = ""; string spec = ""; string gravity = ""; decimal rmwt = 0;
        //    string part = ddlPartType.SelectedItem.Text.Trim();
        //    if (part == "RAW MATERIAL")
        //    {
        //        string material = ddlmaterialtype.SelectedItem.Text.Trim();
        //        if (material != "COIL")
        //        {
        //            width = txtwidth.Text.Trim();
        //            length = txtlength.Text.Trim();
        //            thickness = txtthickness.Text.Trim();
        //            gravity = txtgravity.Text.Trim();

        //            rmwt = ((Convert.ToDecimal(width) * Convert.ToDecimal(length) * Convert.ToDecimal(thickness) * Convert.ToDecimal(gravity)) / 1000000);
        //            string formatted = Math.Round(rmwt, 3).ToString("0.###");
        //            txtrmweight.Text = formatted.ToString();

        //        }
        //        else
        //        {
        //            txtrmweight.Text = "1";
        //        }
        //        divlength.Visible = true; divthick.Visible = true; divwidth.Visible = true; divspec.Visible = true; txtpartnumber.ReadOnly = true; divgravity.Visible = true; txtpartname.ReadOnly = true; txtdescription.ReadOnly = true;

        //    }

        //}

        //protected void txtspecification_TextChanged(object sender, EventArgs e)
        //{
        //    string width = ""; string length = ""; string thickness = ""; string spec = ""; string gravity = ""; decimal rmwt = 0;
        //    string part = ddlPartType.SelectedItem.Text.Trim();
        //    if (part == "RAW MATERIAL")
        //    {

        //        width = txtwidth.Text.Trim();
        //        length = txtlength.Text.Trim();
        //        thickness = txtthickness.Text.Trim();
        //        spec = txtspecification.Text.Trim();

        //        decimal value = decimal.Parse(thickness);
        //        thickness = value.ToString("0.##");

        //        string combinedvalue = $"{spec} {thickness} x {width} x {length}";

        //        txtpartname.Text = combinedvalue.ToString();
        //        txtdescription.Text = combinedvalue.ToString();


        //        divlength.Visible = true; divthick.Visible = true; divwidth.Visible = true; divspec.Visible = true; txtpartnumber.ReadOnly = true; divgravity.Visible = true; txtpartname.ReadOnly = true; txtdescription.ReadOnly = true;

        //    }
        //}

        protected void check_Click(object sender, EventArgs e)
        {

            rawmat();
        }
        public void rawmat()
        {
            string part = ddlPartType.SelectedItem.Text.Trim();
            //if (part == "RAW MATERIAL")
            //{                
            //    rawvalidate();
            //    return;
            //}
            int wid = 0; int len = 0; string width = ""; string length = ""; string thickness = ""; string thick = ""; string widths = ""; string lengths = ""; string thicknesss = ""; string gravity = ""; decimal rmwt = 0; string swidth = ""; string slength = ""; string sthickness = ""; string specs = ""; string spec = "";
            string material = ddlmaterialtype.SelectedItem.Text.Trim();


            string from_qry = "Select Spec_code  From RM_SPEC where Spec_name = '" + txtspecification.Text.Trim() + "' ";
            SqlDataReader from_rdr = Utilities.executeQuery(from_qry);
            if (from_rdr.Read())
            {
                txtspec.Text = from_rdr["Spec_code"].ToString();
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "Invalid Specification ";
                return;
            }

            if (part == "RAW MATERIAL")
            {
                //if (material == "COIL")
                //{
                //    txtlength.Text = "COIL";
                //}
                //else { txtlength.Text = ""; }

                if (material != "COIL")
                {
                    width = Regex.Replace(txtwidth.Text.Trim(), @"[ .]", "");
                    length = Regex.Replace(txtlength.Text.Trim(), @"[ .]", "");
                    thickness = Regex.Replace(txtthickness.Text.Trim(), @"[ .]", "");
                    specs = Regex.Replace(txtspec.Text.Trim(), @"[ .]", "");


                    width = width.ToString().PadLeft(4, '0');
                    length = length.ToString().PadLeft(4, '0');
                    thickness = thickness.ToString().PadRight(3, '0');
                    specs = specs.ToString().PadRight(2, '0');


                    widths = txtwidth.Text.Trim();
                    lengths = txtlength.Text.Trim();
                    thicknesss = txtthickness.Text.Trim();
                    gravity = txtgravity.Text.Trim();

                    rmwt = ((Convert.ToDecimal(widths) * Convert.ToDecimal(lengths) * Convert.ToDecimal(thicknesss) * Convert.ToDecimal(gravity)) / 1000000);
                    string formatted = Math.Round(rmwt, 3).ToString("0.###");
                    txtrmweight.Text = formatted.ToString();
                }
                else
                {
                    specs = Regex.Replace(txtspec.Text.Trim(), @"[ .]", "");
                    thickness = Regex.Replace(txtthickness.Text.Trim(), @"[ .]", "");
                    width = Regex.Replace(txtwidth.Text.Trim(), @"[ .]", "");


                    width = width.ToString().PadLeft(4, '0');
                    thickness = thickness.ToString().PadRight(3, '0');
                    length = txtlength.Text.Trim();
                    specs = specs.ToString().PadRight(2, '0');

                    txtrmweight.Text = "1";
                }



                swidth = txtwidth.Text.Trim();
                slength = txtlength.Text.Trim();
                sthickness = txtthickness.Text.Trim();
                spec = txtspecification.Text.Trim();

                decimal value = decimal.Parse(sthickness);
                sthickness = value.ToString("0.##");

                string scombinedvalue = $"{spec} {sthickness} x {swidth} x {slength}";

                txtpartname.Text = scombinedvalue.ToString();
                txtdescription.Text = scombinedvalue.ToString();
            }
            string combinedvalue = "";

            if (material != "COIL")
            {
                wid = int.Parse(width);
                len = int.Parse(length);    
                if (wid > len)
                {
                    combinedvalue = $"{specs}{thickness}{length}{width}"; // width is bigger
                }
                else if (wid < len)
                {
                    combinedvalue = $"{specs}{thickness}{width}{length}";// length is bigger
                }
                txtpartnumber.Text = combinedvalue;
            }
            else
            {
                combinedvalue = $"{specs}{thickness}{width}{length}";
                txtpartnumber.Text = combinedvalue;
            }
        }




        //protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "image")
        //    {
        //        string partId = e.CommandArgument.ToString();
        //        hfPartID.Value = partId;

        //        // Open popup
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "$('#imageModal').modal('show');", true);
        //    }
        //}
        private string GetString(DataRow row, string colName)
        {
            return row.Table.Columns.Contains(colName) ? row[colName]?.ToString().Trim() : "";
        }

        private decimal GetDecimal(DataRow row, string colName)
        {
            if (!row.Table.Columns.Contains(colName)) return 0;
            decimal val;
            return decimal.TryParse(row[colName]?.ToString(), out val) ? val : 0;
        }


        protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (ExcelPackage package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Part Master Template");

                string[] headers = new string[]
                {
            "Supplier ID","Part Number","Part Name","Description","Specification","Part Type","HSN Code",
            "Thickness","Width","Length","RM Weight (Kg)","Scrap Weight (Kg)","Stuff Quantity","Yield Quantity",
            "Basic Rate","UOM","Model","Vendor Code","Plant","Plant 1","Gate No","Gate No 1","Shop","Shop 1",
            "Shop Code","Shop Code 1","Gravity","GEN"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[1, i + 1].Value = headers[i];
                }

                using (var range = ws.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Empty data row so users see where to start typing
                ws.Cells[2, 1, 2, headers.Length].Value = "";

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                string fileName = "Part_Master_Template.xlsx";
                var excelData = package.GetAsByteArray();

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
                Response.BinaryWrite(excelData);
                Response.End();
            }
        }



        protected void btnUploadExcel_Click(object sender, EventArgs e)
        {
            if (!fuExcelUpload.HasFile)
            {
                lblUploadStatus.Text = "Please select an Excel file!";
                lblUploadStatus.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string fileName = fuExcelUpload.FileName.ToLower();
            if (!fileName.EndsWith(".xlsx") && !fileName.EndsWith(".xls"))
            {
                lblUploadStatus.Text = "Only .xlsx or .xls files are allowed!";
                lblUploadStatus.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                DataTable dt = LoadExcelToDataTable(fuExcelUpload.PostedFile.InputStream);

                if (dt.Rows.Count == 0)
                {
                    lblUploadStatus.Text = "No data found in the Excel file!";
                    lblUploadStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                Session["UploadedPartData"] = dt;
                ValidateAndSaveBulk(dt);
            }
            catch (Exception ex)
            {
                lblUploadStatus.Text = "Error reading file: " + ex.Message;
                lblUploadStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        private DataTable LoadExcelToDataTable(Stream stream)
        {
            DataTable dt = new DataTable();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (ExcelPackage package = new ExcelPackage(stream))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0];

                int colCount = ws.Dimension?.Columns ?? 0;
                int rowCount = ws.Dimension?.Rows ?? 0;

                if (colCount == 0 || rowCount == 0)
                    return dt;

                // Read headers from row 1
                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString().Trim();
                    if (!string.IsNullOrEmpty(header))
                        dt.Columns.Add(header);
                }

                // Read data rows starting at row 2
                for (int row = 2; row <= rowCount; row++)
                {
                    // Skip fully blank rows
                    bool isBlank = true;
                    for (int col = 1; col <= dt.Columns.Count; col++)
                    {
                        if (!string.IsNullOrWhiteSpace(ws.Cells[row, col].Value?.ToString()))
                        {
                            isBlank = false;
                            break;
                        }
                    }
                    if (isBlank) continue;

                    DataRow dr = dt.NewRow();
                    for (int col = 1; col <= dt.Columns.Count; col++)
                    {
                        dr[col - 1] = ws.Cells[row, col].Value?.ToString() ?? "";
                    }
                    dt.Rows.Add(dr);
                }
            }

            return dt;
        }

        private void ValidateAndSaveBulk(DataTable dt)
        {
            int total = dt.Rows.Count;
            int success = 0;
            int failed = 0;
            StringBuilder errorLog = new StringBuilder();

            string[] requiredFields = {
        "Part Type", "Part Number", "Part Name","HSN Code", "UOM", "Supplier ID"
    };

            foreach (DataRow row in dt.Rows)
            {
                // Skip completely blank rows
                if (row.ItemArray.All(f => string.IsNullOrWhiteSpace(f?.ToString()))) continue;

                // Check required fields
                var missing = new List<string>();
                foreach (string field in requiredFields)
                {
                    if (!dt.Columns.Contains(field) || string.IsNullOrWhiteSpace(row[field]?.ToString()))
                        missing.Add(field);
                }

                if (missing.Any())
                {
                    failed++;
                    errorLog.AppendLine($"Row {dt.Rows.IndexOf(row) + 2}: Missing fields → <b>{string.Join(", ", missing)}</b>");
                    continue;
                }

                // All required fields present → Save to DB
                try
                {
                    SaveSinglePart(row);
                    success++;
                }
                catch (Exception ex)
                {
                    failed++;
                    errorLog.AppendLine($"Part Number: <b>{row["Part Number"]}</b> → {ex.Message}");
                }
            }

            // Final result message
            string result = $"<b>Total Rows:</b> {total}<br/>" +
                            $"<b style='color:green'>Success:</b> {success}<br/>" +
                            $"<b style='color:red'>Failed:</b> {failed}";

            if (failed > 0)
                result += "<br/><br/><u style='color:red'>Errors:</u><br/>" + errorLog.ToString();

            lbalert.Text = result;
            lbalert.Visible = true;
            lbalert.CssClass = "blinking-text";
            lbalert.ForeColor = failed == 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void SaveSinglePart(DataRow row)
        {
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            string partNo = GetString(row, "Part Number").Trim().ToUpper();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // Check for duplicate Part Number
                string checkDup = "SELECT COUNT(*) FROM PART_MASTER WHERE PART_NO = @PartNo";
                using (SqlCommand cmdCheck = new SqlCommand(checkDup, con))
                {
                    cmdCheck.Parameters.AddWithValue("@PartNo", partNo);
                    if ((int)cmdCheck.ExecuteScalar() > 0)
                    {
                        throw new Exception($"Part Number '<b>{partNo}</b>' already exists in database!");
                    }
                }

                // FINAL INSERT – ONLY COLUMNS THAT REALLY EXIST IN YOUR TABLE
                string sql = @"
            INSERT INTO PART_MASTER (
                ACTIVATE_STATE, PART_NO, PART_NAME, DESCRIPTION, SPECIFICATION, type,
                CHAPTER_HEADING, THICKNESS, WIDTH, [LENGTH], RM_WEIGHT, SCRAP_WEIGHT,
                STUFF_QTY, YIELD_QUANTITY, BASIC, UOM, VENDOR_CODE, MODEL,
                PLANT_, GATE_NO_, SHOP1, SHOP_CODE1, GEN,
                TIME_STAMP, USER_STAMP
            ) VALUES (
                @SupplierID, @PartNo, @PartName, @Description, @Specification, @PartType,
                @HSNCode, @Thickness, @Width, @Length, @RMWeight, @ScrapWeight,
                @StuffQty, @YieldQty, @BasicRate, @UOM, @VendorCode, @Model,
                @Plant, @GateNo, @Shop1, @ShopCode1, @Gen,
                GETDATE(), @UserStamp
            )";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", GetString(row, "Supplier ID"));
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    cmd.Parameters.AddWithValue("@PartName", GetString(row, "Part Name"));
                    cmd.Parameters.AddWithValue("@PartType", GetString(row, "Part Type"));
                    cmd.Parameters.AddWithValue("@HSNCode", GetString(row, "HSN Code"));
                    cmd.Parameters.AddWithValue("@UOM", GetString(row, "UOM"));
                    cmd.Parameters.AddWithValue("@RMWeight", GetDecimal(row, "RM Weight (Kg)"));
                    cmd.Parameters.AddWithValue("@StuffQty", GetDecimal(row, "Stuff Quantity"));

                    // Optional fields that exist in DB
                    cmd.Parameters.AddWithValue("@Description", GetString(row, "Description"));
                    cmd.Parameters.AddWithValue("@Specification", GetString(row, "Specification"));
                    cmd.Parameters.AddWithValue("@Thickness", GetDecimal(row, "Thickness"));
                    cmd.Parameters.AddWithValue("@Width", GetDecimal(row, "Width"));
        
                    cmd.Parameters.AddWithValue("@Length", GetDecimal(row, "Length"));
                    cmd.Parameters.AddWithValue("@ScrapWeight", GetDecimal(row, "Scrap Weight (Kg)"));
                    cmd.Parameters.AddWithValue("@YieldQty", GetDecimal(row, "Yield Quantity"));
                    cmd.Parameters.AddWithValue("@BasicRate", GetDecimal(row, "Basic Rate"));
                    cmd.Parameters.AddWithValue("@VendorCode", GetString(row, "Vendor Code"));
                    cmd.Parameters.AddWithValue("@Model", GetString(row, "Model"));
                    cmd.Parameters.AddWithValue("@Plant", GetString(row, "Plant"));
                    cmd.Parameters.AddWithValue("@GateNo", GetString(row, "Gate No"));
                    cmd.Parameters.AddWithValue("@Shop1", GetString(row, "Shop 1"));
                    cmd.Parameters.AddWithValue("@ShopCode1", GetString(row, "Shop Code 1"));
                    cmd.Parameters.AddWithValue("@Gen", GetString(row, "GEN"));
                    cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }
        }




    }
}