using Microsoft.Reporting.Map.WebForms.BingMaps;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class COMPANY_MASTER : System.Web.UI.Page
    {
        private string[] privileges;

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        SqlConnection con1 = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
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
                LoadDeliveryCompanyID();

                LoadDigitalSign();

                var states = new Dictionary<string, string>
        {
            { "Andhra Pradesh", "37" },
            { "Arunachal Pradesh", "12" },
            { "Assam", "18" },
            { "Bihar", "10" },
            { "Chhattisgarh", "22" },
            { "Goa", "30" },
            { "Gujarat", "24" },
            { "Haryana", "06" },
            { "Himachal Pradesh", "02" },
            { "Jharkhand", "20" },
            { "Karnataka", "29" },
            { "Kerala", "32" },
            { "Madhya Pradesh", "23" },
            { "Maharashtra", "27" },
            { "Manipur", "14" },
            { "Meghalaya", "17" },
            { "Mizoram", "15" },
            { "Nagaland", "13" },
            { "Odisha", "21" },
            { "Punjab", "03" },
            { "Rajasthan", "08" },
            { "Sikkim", "11" },
            { "Tamil Nadu", "33" },
            { "Telangana", "36" },
            { "Tripura", "16" },
            { "Uttar Pradesh", "09" },
            { "Uttarakhand", "05" },
            { "West Bengal", "19" },
            { "Delhi", "07" },
            { "OTHERS", "00" }
        };


                //ddlState.DataSource = states;
                //ddlState.DataTextField = "Key";
                //ddlState.DataValueField = "Value";
                //ddlState.DataBind();

                //ddlState.Items.Insert(0, new ListItem("Select State", ""));

                ddlState.Items.Clear();
                ddlState.Items.Add(new ListItem("Select State", ""));  // Add default item
                foreach (var state in states)
                {
                    ddlState.Items.Add(new ListItem(state.Key, state.Value));
                }

                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);

                    SetVisibility(privileges);

                }
            }
            DetailGrid();

            lbalert.Visible = false;

            if (cbimport.Checked == true)
            {
                txtstatecode.ReadOnly = false;
            }
            else
            {
                txtstatecode.ReadOnly = true;
            }

               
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
            if (arr.Length < 108)
            {
                //Response.Write("Invalid privilege array length: " + arr.Length);
                return;
            }


            string permission = arr[9];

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

                if (privileges.Length < 108)
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid privilege array length for USER_ID {userId}: {privileges.Length}");
                    return;
                }

                string permission1 = privileges[10]; // Assuming permission is at index 0
                string permission2 = privileges[11]; // Assuming permission is at index 0

                // Access the ACTION column (index 4)
                TableCell actionCell = e.Row.Cells[6];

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
                accessRight = privilege[0];
            }
            rdr.Close();
            con.Close();
            return accessRight;
        }
        private void LoadDeliveryCompanyID()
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
                        ddldeliverycompid.DataSource = rdr;
                        ddldeliverycompid.DataTextField = "COMP_ID";
                        ddldeliverycompid.DataValueField = "COMP_ID";
                        ddldeliverycompid.DataBind();
                        rdr.Close();
                    }
                }
                ddldeliverycompid.Items.Insert(0, new ListItem("Select ID", ""));
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        private void LoadDigitalSign()
        {
            try
            {
                string query = "SELECT KEY_NAME FROM DS_MASTER";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        ddldigitalsign.DataSource = rdr;
                        ddldigitalsign.DataTextField = "KEY_NAME";
                        ddldigitalsign.DataValueField = "KEY_NAME";
                        ddldigitalsign.DataBind();
                        rdr.Close();
                    }
                }
                ddldigitalsign.Items.Insert(0, new ListItem("Select Digital Signature", ""));
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtstatecode.Text = ddlState.SelectedValue.ToUpper();
        }

        protected void btn_Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtcompanyid.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Company ID ";
                txtcompanyid.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtcompanyname.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Company Name ";
                txtcompanyname.Focus();
                return;
            }
            else if (ddlcompanytype.SelectedItem.Text.Trim() == "Select Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Company Type ";
                ddlcompanytype.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtvendorcode.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vendor Code ";
                txtvendorcode.Focus();
                return;
            }


            else if (string.IsNullOrWhiteSpace(txtaddress1.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Address 1 ";
                txtaddress1.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtcompanyid.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Company ID ";
                txtcompanyid.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtcompanyname.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Company Name ";
                txtcompanyname.Focus();
                return;
            }
            else if (ddlcompanytype.SelectedItem.Text.Trim() == "Select Type")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select Company Type ";
                ddlcompanytype.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtvendorcode.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Vendor Code ";
                txtvendorcode.Focus();
                return;
            }


            else if (string.IsNullOrWhiteSpace(txtaddress1.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Address 1 ";
                txtaddress1.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtaddress2.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Address 2 ";
                txtaddress2.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtaddress3.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Address 3 ";
                txtaddress3.Focus();
                return;
            }
            else if (ddlState.SelectedItem.Text.Trim() == "Select State")
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Select State ";
                ddlState.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtstatecode.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter State Code";
                txtstatecode.Focus();  // Focus on the textbox
                return;  // Exit the method
            }
            else if (string.IsNullOrWhiteSpace(txtpincode.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Pincode ";
                txtpincode.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtcontactno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Contact Number ";
                txtcontactno.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtcontactperson.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Contact Person ";
                txtcontactperson.Focus();
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtpanno.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter PAN Number ";
                txtpanno.Focus();
                return;
            }


            else if (string.IsNullOrWhiteSpace(termsconditions.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Terms & Conditions";
                txtlocation.Focus();
                return;
            }

            else if (string.IsNullOrWhiteSpace(txtemailid.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter Email ID ";
                txtemailid.Focus();
                return;
            }
            else if (ddlState.SelectedItem.Text.Trim() != "OTHERS" && string.IsNullOrWhiteSpace(txtgstn.Text))
            {
                lbalert.Visible = true;
                lbalert.Text = "Please Enter GSTN ";
                txtgstn.Focus();
                return;
            }
            else if (ddlState.SelectedItem.Text.Trim() != "OTHERS" && txtgstn.Text.Length >= 2 && txtstatecode.Text.Length >= 2)
            {
                // Compare the first two characters of GSTN and State Code only if State is not "Others"
                string gstnPrefix = txtgstn.Text.Substring(0, 2);
                string stateCode = txtstatecode.Text.Substring(0, 2);
                if (gstnPrefix != stateCode)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "GSTN and State Code do not match.";
                    txtgstn.Focus();
                    return;
                }
            }


            txtcompanyid.Text = txtcompanyid.Text.Trim().ToUpper();
            string del_com_id = ddldeliverycompid.SelectedValue.ToUpper();
            string delcomp_name = "";
            string delcomp_addr1 = "";
            string delcomp_addr2 = "";
            string delcomp_addr3 = "";
            string delcomp_addr4 = "";
            string delcomp_pincode = "";
            string delcomp_gst = "";
            string delcomp_Location = "";
            string COMP_TY = "";
            if (!string.IsNullOrEmpty(del_com_id))
            {
                string comp_name = "SELECT COMP_NAME,ADDRESS_1,ADDRESS_2,ADDRESS_3,ADDRESS_4,Pincode,TNGST_NO, [Location] FROM CUSTOMER_MASTER WHERE COMP_ID = @CompID";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(comp_name, con))
                    {
                        cmd.Parameters.AddWithValue("@CompID", del_com_id);
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.Read())
                        {
                            delcomp_name = rdr["COMP_NAME"].ToString();
                            delcomp_addr1 = rdr["ADDRESS_1"].ToString();
                            delcomp_addr2 = rdr["ADDRESS_2"].ToString();
                            delcomp_addr3 = rdr["ADDRESS_3"].ToString();
                            delcomp_addr4 = rdr["ADDRESS_4"].ToString();
                            delcomp_pincode = rdr["Pincode"].ToString();
                            delcomp_gst = rdr["TNGST_NO"].ToString();
                            delcomp_Location = rdr["Location"].ToString();
                        }
                        rdr.Close();
                    }
                }
            }
            else
            {
                delcomp_name = txtcompanyname.Text.Trim().ToUpper();
                delcomp_gst = txtgstn.Text.Trim().ToUpper();
                delcomp_addr1 = txtaddress1.Text.Trim().ToUpper();
                delcomp_addr2 = txtaddress2.Text.Trim().ToUpper();
                delcomp_addr3 = txtaddress3.Text.Trim().ToUpper();
                delcomp_pincode = txtpincode.Text.Trim().ToUpper();
                delcomp_Location = txtlocation.Text.Trim().ToUpper();
                delcomp_addr4 = txtlocation.Text.Trim().ToUpper() + ' ' + txtpincode.Text.Trim().ToUpper();
            }
            if (ddldeliverycompid.SelectedItem.Text == "Select ID")
            {
                COMP_TY = txtcompanyid.Text;
            }
            else
            {
                COMP_TY = ddldeliverycompid.SelectedItem.ToString().Trim();
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    if (btn_Save.Text == "Save")
                    {
                        string chkcompid = "SELECT * FROM CUSTOMER_MASTER WHERE COMP_ID = @CompID AND COMP_NAME = @CompName";
                        using (SqlCommand _cmd = new SqlCommand(chkcompid, con))
                        {
                            _cmd.Parameters.AddWithValue("@CompID", txtcompanyid.Text.Trim().ToUpper());
                            _cmd.Parameters.AddWithValue("@CompName", txtcompanyname.Text.Trim().ToUpper());
                            SqlDataReader _rdr = _cmd.ExecuteReader();
                            if (_rdr.Read())
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "A record already exists for the given Company ID and Name.";
                                txtcompanyid.Text = "";
                                txtcompanyname.Text = "";
                                ddlcompanytype.SelectedIndex = -1;
                                txtvendorcode.Text = "";
                                txtaddress1.Text = "";
                                txtaddress2.Text = "";
                                txtaddress3.Text = "";
                                ddlState.SelectedIndex = -1;
                                txtstatecode.Text = "";
                                txtpincode.Text = "";
                                txtcontactno.Text = "";
                                txtcontactperson.Text = "";
                                txtemailid.Text = "";
                                txtgstn.Text = "";
                                txteccno.Text = "";
                                txtpanno.Text = "";
                                txtcstno.Text = "";
                                txttinno.Text = "";
                                termsconditions.Text = "";
                                delcomp_addr1 = "";
                                delcomp_addr2 = "";
                                delcomp_addr3 = "";
                                delcomp_addr4 = "";
                                delcomp_pincode = "";
                                delcomp_gst = "";
                                delcomp_name = "";
                                return;
                            }
                            _rdr.Close();
                        }
                        // Insert into CUSTOMER_MASTER
                        string ins_qry = "INSERT INTO CUSTOMER_MASTER (COMP_NAME, COMP_ID, FAX_1, FAX_2, ADDRESS_1, ADDRESS_2, ADDRESS_3, RANGE, DIVISION, Pincode, " +
                                        "CONTACT_NO, CONTACT_PERSON, E_MAIL, TNGST_NO, ECC_NO, PAN_NO, CST_NO, TIN_NO, USER_STAMP, TIME_STAMP, del_add1, del_add2, " +
                                        "del_add3, del_add4, Del_Pincode, D_GST, Del_COMP_NAME, COMP_TYPE, [Location], Del_Location, ADDRESS_4, TERMS_CONDITIONS) " +
                                        "VALUES (@CompName, @CompID, @Fax1, @Fax2, @Address1, @Address2, @Address3, @Range, @Division, @Pincode, @ContactNo, " +
                                        "@ContactPerson, @Email, @GSTNo, @ECCNo, @PANNo, @CSTNo, @TINNo, @UserStamp, @Timestamp, @DelAdd1, @DelAdd2, @DelAdd3, " +
                                        "@DelAdd4, @DelPincode, @DGST, @DelCompName, @Delcompid, @Location, @DelLocation, @Address4, @TermsConditions)";
                        using (SqlCommand Icmd = new SqlCommand(ins_qry, con))
                        {
                            Icmd.Parameters.AddWithValue("@CompName", txtcompanyname.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@CompID", txtcompanyid.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Fax1", ddlcompanytype.SelectedValue.ToString().Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Fax2", txtvendorcode.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Address1", txtaddress1.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Address2", txtaddress2.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Address3", txtaddress3.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Address4", delcomp_addr4);
                            Icmd.Parameters.AddWithValue("@Range", ddlState.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Division", txtstatecode.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Pincode", txtpincode.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@ContactNo", txtcontactno.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@ContactPerson", txtcontactperson.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Email", txtemailid.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@GSTNo", txtgstn.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@ECCNo", txteccno.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@PANNo", txtpanno.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@CSTNo", txtcstno.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@TINNo", txttinno.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim().ToUpper());
                            Icmd.Parameters.AddWithValue("@Delcompid", COMP_TY);
                            Icmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            Icmd.Parameters.AddWithValue("@DelAdd1", delcomp_addr1);
                            Icmd.Parameters.AddWithValue("@DelAdd2", delcomp_addr2);
                            Icmd.Parameters.AddWithValue("@DelAdd3", delcomp_addr3);
                            Icmd.Parameters.AddWithValue("@DelAdd4", delcomp_addr4);
                            Icmd.Parameters.AddWithValue("@DelPincode", delcomp_pincode);
                            Icmd.Parameters.AddWithValue("@DGST", delcomp_gst);
                            Icmd.Parameters.AddWithValue("@DelCompName", delcomp_name);
                            Icmd.Parameters.AddWithValue("@Location", delcomp_Location);
                            Icmd.Parameters.AddWithValue("@DelLocation", delcomp_Location);
                            Icmd.Parameters.AddWithValue("@TermsConditions", termsconditions.Text.Trim());
                            Icmd.ExecuteNonQuery();
                        }
             
                        lbalert.Visible = true;
                        lbalert.Text = "Data saved successfully";
                        CLEAR();
               
                    }
                    else
                    {
                        if (ddldeliverycompid.SelectedItem.Text == "SELECT ID")
                        {
                            COMP_TY = txtcompanyid.Text;
                        }
                        else
                        {
                            COMP_TY = ddldeliverycompid.SelectedItem.ToString().Trim();
                        }
                        string upd_qry = "UPDATE CUSTOMER_MASTER SET COMP_NAME = @CompName, COMP_ID = @CompID, FAX_1 = @Fax1, FAX_2 = @Fax2, " +
                                       "ADDRESS_1 = @Address1, ADDRESS_2 = @Address2, ADDRESS_3 = @Address3, RANGE = @Range, DIVISION = @Division, " +
                                       "Pincode = @Pincode, CONTACT_NO = @ContactNo, CONTACT_PERSON = @ContactPerson, E_MAIL = @Email, TNGST_NO = @GSTNo, " +
                                       "ECC_NO = @ECCNo, PAN_NO = @PANNo, CST_NO = @CSTNo, TIN_NO = @TINNo, USER_STAMP = @UserStamp, " +
                                       "TIME_STAMP = @Timestamp, del_add1 = @DelAdd1, del_add2 = @DelAdd2, del_add3 = @DelAdd3, del_add4 = @DelAdd4, " +
                                       "Del_Pincode = @DelPincode, D_GST = @DGST, Del_COMP_NAME = @DelCompName, COMP_TYPE = @CompType, " +
                                       "[Location] = @Location, Del_Location = @DelLocation, ADDRESS_4 = @Address4, TERMS_CONDITIONS = @TermsConditions " +
                                       "WHERE COMP_ID = @CompID";
                        using (SqlCommand cmd = new SqlCommand(upd_qry, con))
                        {
                            cmd.Parameters.AddWithValue("@CompName", txtcompanyname.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@CompID", txtcompanyid.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Fax1", ddlcompanytype.SelectedValue.ToString().Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Fax2", txtvendorcode.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Address1", txtaddress1.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Address2", txtaddress2.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Address3", txtaddress3.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Address4", delcomp_addr4);
                            cmd.Parameters.AddWithValue("@Range", ddlState.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Division", txtstatecode.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Pincode", txtpincode.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@ContactNo", txtcontactno.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@ContactPerson", txtcontactperson.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Email", txtemailid.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@GSTNo", txtgstn.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@ECCNo", txteccno.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@PANNo", txtpanno.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@CSTNo", txtcstno.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@TINNo", txttinno.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@UserStamp", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmd.Parameters.AddWithValue("@DelAdd1", delcomp_addr1);
                            cmd.Parameters.AddWithValue("@DelAdd2", delcomp_addr2);
                            cmd.Parameters.AddWithValue("@DelAdd3", delcomp_addr3);
                            cmd.Parameters.AddWithValue("@DelAdd4", delcomp_addr4);
                            cmd.Parameters.AddWithValue("@DelPincode", delcomp_pincode);
                            cmd.Parameters.AddWithValue("@DGST", delcomp_gst);
                            cmd.Parameters.AddWithValue("@DelCompName", delcomp_name);
                            cmd.Parameters.AddWithValue("@CompType", COMP_TY);
                            cmd.Parameters.AddWithValue("@Location", txtlocation.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@DelLocation", txtlocation.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@TermsConditions", termsconditions.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    
                        lbalert.Visible = true;
                        lbalert.Text = "Data updated successfully";
                        btn_Save.Text = "Save";
               

                    }
                }
                DetailGrid();
                CLEAR();
                lbalert.Text = Alerts.Saved;
            }
            catch (Exception ex)
            {
                lbalert.Text = "Error: " + ex.Message;
            }
        }

        public void CLEAR()
        {
            txtcompanyid.Text = "";
            txtcompanyname.Text = "";
            ddlcompanytype.SelectedIndex = -1;
            txtvendorcode.Text = "";
            txtaddress1.Text = "";
            txtaddress2.Text = "";
            txtaddress3.Text = "";
            ddlState.SelectedIndex = -1;
            txtstatecode.Text = "";
            txtpincode.Text = "";
            txtcontactno.Text = "";
            txtcontactperson.Text = "";
            txtemailid.Text = "";
            txtgstn.Text = "";
            txteccno.Text = "";
            txtpanno.Text = "";
            txtcstno.Text = "";
            txttinno.Text = "";
            txtlocation.Text = "";
            ddldeliverycompid.SelectedIndex = -1;           // Delivery Company ID
            termsconditions.Text = "";
            txtcompanyid.ReadOnly = false;
            txtcompanyname.ReadOnly = false;
        }

        private void DetailGrid()
        {
            try
            {
                GridDetail.DataSource = null;

                string department = Session["department"] != null ? Session["department"].ToString().ToUpper() : "";
                string division = Session["division"] != null ? Session["division"].ToString().ToUpper() : "";

                string qry = "";


                    qry = "SELECT ID, COMP_ID, COMP_NAME, TNGST_NO, Del_COMP_NAME, D_GST, FAX_1 " +
                          "FROM CUSTOMER_MASTER";
         

                using (SqlDataAdapter da = new SqlDataAdapter(qry, con))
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
            catch (Exception ex)
            {
                // Optional: log the exception
                // Example: Logger.LogError("Error in DetailGrid: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        protected void edit_Command1(object sender, CommandEventArgs e)
        {

                try
                {
                    #region Query Process
                    try
                    {
                        var states = new Dictionary<string, string>
                        {
                            { "Andhra Pradesh", "37" },
                            { "Arunachal Pradesh", "12" },
                            { "Assam", "18" },
                            { "Bihar", "10" },
                            { "Chhattisgarh", "22" },
                            { "Goa", "30" },
                            { "Gujarat", "24" },
                            { "Haryana", "06" },
                            { "Himachal Pradesh", "02" },
                            { "Jharkhand", "20" },
                            { "Karnataka", "29" },
                            { "Kerala", "32" },
                            { "Madhya Pradesh", "23" },
                            { "Maharashtra", "27" },
                            { "Manipur", "14" },
                            { "Meghalaya", "17" },
                            { "Mizoram", "15" },
                            { "Nagaland", "13" },
                            { "Odisha", "21" },
                            { "Punjab", "03" },
                            { "Rajasthan", "08" },
                            { "Sikkim", "11" },
                            { "Tamil Nadu", "33" },
                            { "Telangana", "36" },
                            { "Tripura", "16" },
                            { "Uttar Pradesh", "09" },
                            { "Uttarakhand", "05" },
                            { "West Bengal", "19" }
                        };


                        string Id = e.CommandArgument.ToString();

                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            con.Open();
                            string query = "SELECT * FROM CUSTOMER_MASTER WHERE ID = @ID";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@ID", Id);
                            SqlDataReader rdr = cmd.ExecuteReader();
                            if (rdr.Read())
                            {
                                txtcompanyid.Text = rdr["COMP_ID"].ToString().Trim().ToUpper();
                                txtaddress1.Text = rdr["ADDRESS_1"].ToString().Trim().ToUpper();
                                txtstatecode.Text = rdr["DIVISION"].ToString().Trim().ToUpper();
                                txtemailid.Text = rdr["E_MAIL"].ToString().Trim().ToUpper();
                                txtcstno.Text = rdr["CST_NO"].ToString().Trim().ToUpper();
                                txtcompanyname.Text = rdr["COMP_NAME"].ToString().Trim().ToUpper();
                                txtaddress2.Text = rdr["ADDRESS_2"].ToString().Trim().ToUpper();
                                txtpincode.Text = rdr["Pincode"].ToString().Trim().ToUpper();
                                txtgstn.Text = rdr["TNGST_NO"].ToString().Trim().ToUpper();
                                txttinno.Text = rdr["TIN_NO"].ToString().Trim().ToUpper();
                                ddlcompanytype.Text = rdr["FAX_1"].ToString().Trim().ToUpper();
                                txtaddress3.Text = rdr["ADDRESS_3"].ToString().Trim().ToUpper();
                                txtcontactno.Text = rdr["CONTACT_NO"].ToString().Trim().ToUpper();
                                txteccno.Text = rdr["ECC_NO"].ToString().Trim().ToUpper();

                                txtlocation.Text = rdr["Location"].ToString().Trim().ToUpper();

                                txtvendorcode.Text = rdr["FAX_2"].ToString().Trim().ToUpper();
                            termsconditions.Text = rdr["TERMS_CONDITIONS"].ToString().Trim().ToUpper();
                            //ddlState.Text = rdr["RANGE"].ToString().Trim();
                            string astateName = rdr["RANGE"].ToString().Trim().ToUpper();

                                string stateCode = rdr["DIVISION"].ToString().Trim().ToUpper();

                                // Find the state name using the state code
                                string stateName = states.FirstOrDefault(x => x.Value == stateCode).Key;

                                if (!string.IsNullOrEmpty(stateName))
                                {
                                    ddlState.ClearSelection();
                                    // Find the ListItem in the dropdown that matches the state code
                                    ListItem stateItem = ddlState.Items.FindByValue(stateCode);

                                    if (stateItem != null)
                                    {
                                        // Select the item with the matching state code
                                        stateItem.Selected = true;
                                    }
                                    else
                                    {
                                        // If not found, reset to the default option
                                        ddlState.SelectedIndex = 0;  // Select "Select State"
                                    }
                                }

                                txtcontactperson.Text = rdr["CONTACT_PERSON"].ToString().Trim().ToUpper();
                                txtpanno.Text = rdr["PAN_NO"].ToString().Trim().ToUpper();

                                //ddldeliverycompid.Text = rdr["COMP_TYPE"].ToString().Trim();

                                string compType = rdr["COMP_TYPE"].ToString().Trim().ToUpper();
                                if (ddldeliverycompid.Items.FindByValue(compType) != null)
                                {
                                    ddldeliverycompid.SelectedValue = compType;
                                }
                                else
                                {
                                    // Handle the case where the value doesn't exist
                                    // e.g., log an error or set a default value
                                    ddldeliverycompid.SelectedIndex = -1;
                                }
                            }
                            rdr.Close();
                            con.Close();

                            string compid = txtcompanyid.Text;

                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                string ds_query = "SELECT D_DS_Name FROM Digital_Sign_Details WHERE D_CLIENT_ID = @ClientID";
                                SqlCommand _cmd = new SqlCommand(ds_query, conn);
                                _cmd.Parameters.AddWithValue("@ClientID", compid);
                                SqlDataReader sql_rdr = _cmd.ExecuteReader();
                                if (sql_rdr.Read())
                                {
                                    ddldigitalsign.Text = sql_rdr["D_DS_Name"].ToString();
                                }
                                conn.Close();
                            }
                            btn_Save.Text = "Update";
                            txtcompanyid.ReadOnly = true;
                            txtcompanyname.ReadOnly = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        Utilities.LogErrors(ex);
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                DetailGrid();

            
        }

        protected void delete_Command1(object sender, CommandEventArgs e)
        {

                
                    string id = Convert.ToString(e.CommandArgument);
                    try
                    {
                        string del_qry = "Delete from CUSTOMER_MASTER WHERE ID ='" + id.ToString().Trim() + "'";
                        SqlCommand cmd = new SqlCommand(del_qry, con);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                        DetailGrid();
                    }
                    catch (Exception ex)
                    {
                        Utilities.LogErrors(ex);
                    }
                
           
           
        }

        protected void btn_clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("COMPANY_MASTER.aspx");
        }

        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                string Id = e.CommandArgument.ToString();


                string query = "SELECT COMP_ID,COMP_NAME,FAX_1,ADDRESS_1,ADDRESS_2,ADDRESS_3,FAX_2,RANGE,DIVISION,TNGST_NO,ECC_NO,PAN_NO,CST_NO,TIN_NO,CONTACT_PERSON,CONTACT_NO,E_MAIL,Pincode,Del_COMP_NAME,[Location],TERMS_CONDITIONS FROM CUSTOMER_MASTER WHERE ID = @ID";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", Id);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            txt_compid.Text = reader["COMP_ID"].ToString();
                            txt_compname.Text = reader["COMP_NAME"].ToString();
                            txt_gstn.Text = reader["TNGST_NO"].ToString();
                            txt_comptype.Text = reader["FAX_1"].ToString();
                            txt_address1.Text = reader["ADDRESS_1"].ToString();
                            txt_address2.Text = reader["ADDRESS_2"].ToString();
                            txt_address3.Text = reader["ADDRESS_3"].ToString();
                            txt_contactno.Text = reader["CONTACT_NO"].ToString();
                            txt_contactperson.Text = reader["CONTACT_PERSON"].ToString();
                            txt_vendorcode.Text = reader["FAX_2"].ToString();
                            txt_statecode.Text = reader["DIVISION"].ToString();
                            txt_email.Text = reader["E_MAIL"].ToString();
                            txt_cstno.Text = reader["CST_NO"].ToString();
                            txt_tinno.Text = reader["TIN_NO"].ToString();
                            txt_eccno.Text = reader["ECC_NO"].ToString();
                            txt_panno.Text = reader["PAN_NO"].ToString();
                            txt_pincode.Text = reader["Pincode"].ToString();
                            txt_delcompname.Text = reader["Del_COMP_NAME"].ToString();
                            txt_state.Text = reader["RANGE"].ToString();
                            txt_location.Text = reader["Location"].ToString();
                            terms.Text = reader["TERMS_CONDITIONS"].ToString().Trim().ToUpper();
                        }
                        reader.Close();
                    }
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal", "showModal();", true);  
            }
            DetailGrid();
        }



        public void importvendor()
        {
           
           
           
        }

            public void Validationtextox()
        {
           

        }
    }
}