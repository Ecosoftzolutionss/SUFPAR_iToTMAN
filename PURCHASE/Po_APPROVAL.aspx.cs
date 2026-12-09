using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;

namespace IERP.PURCHASE
{
    public partial class Po_APPROVAL : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                lbalert.Text = "";
                lbusername.Text = Session["Username"]?.ToString() ?? "User"; // Set username from session
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
            LoadPOApprovalData();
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
            if (arr.Length < 100)
            {
                return;
            }
            string permission = arr[45];
            if (permission == "2")
            {
                btnApprove.Visible = true;
                btnReject.Visible = true;
            }
            else
            {
                btnApprove.Visible = false;
                btnReject.Visible = false;
            }
        }

        private void LoadPOApprovalData()
        {
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"SELECT ROW_NUMBER() OVER (ORDER BY PO_NO DESC) AS SNo,
                                    PO_NO AS PONumber,
                                    PO_COMPANYID AS CompanyID,
                                    PO_DIVISION,
                                    PO_COMPANYNAME AS CompanyName,
                                    PO_EXPIRYDATE AS ExpiryDate,
                                    PO_TYPE AS POType,
                                    PO_TOTAL_AMT AS TotalAmount,
                                    PO_USERSTAMP AS UserName
                             FROM PURCHASE_ORDER WHERE PO_STATUS='WFA' ORDER BY PO_NO DESC"; // Replace with actual table name
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvPOApproval.DataSource = dt;
                    gvPOApproval.DataBind();
                }
            }
        }

        protected void gvPOList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                string poNumber = e.CommandArgument.ToString();
                // Store PO number in ViewState
                ViewState["SelectedPONumber"] = poNumber;
                LoadPODetails(poNumber);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowPopup", "$('#poDetailsModal').modal('show');", true);
            }
        }

        private void LoadPODetails(string poNumber)
        {
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"SELECT ROW_NUMBER() OVER (ORDER BY POD.PO_PART_NO) AS SNO,
                                POD.PO_PART_NO, POD.PO_PART_NAME, POD.PO_QTY,POD.PO_RATE
                         FROM PURCHASE_ORDERDETAILS POD JOIN PART_MASTER PM ON POD.PO_PART_NO = PM.PART_NO
                         WHERE POD.PO_NO = @PONumber AND POD.ATTR1 IS NULL";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PONumber", poNumber);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvPODetails.DataSource = dt;
                        gvPODetails.DataBind();
                    }
                }
            }
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            if (ViewState["SelectedPONumber"] != null)
            {
                string poNumber = ViewState["SelectedPONumber"].ToString();
                string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();
                    try
                    {
                        // 1. Update PO_Master
                        string updatePOMaster = @"UPDATE PURCHASE_ORDERDETAILS
                                          SET ATTR1 = 'Approved', PO_STATUS = 'Open'
                                          WHERE PO_NO = @PONumber";
                        using (SqlCommand cmd1 = new SqlCommand(updatePOMaster, con, transaction))
                        {
                            cmd1.Parameters.AddWithValue("@PONumber", poNumber);
                            int rowsAffected = cmd1.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                // 2. If successful, update second table (e.g., PO_Log)
                                string updatePOLog = @"UPDATE PURCHASE_ORDER SET ATTR1 = 'Approved', PO_STATUS = 'Open'
                                               WHERE PO_NO = @PONumber";
                                using (SqlCommand cmd2 = new SqlCommand(updatePOLog, con, transaction))
                                {
                                    cmd2.Parameters.AddWithValue("@PONumber", poNumber);
                                    cmd2.ExecuteNonQuery();
                                }
                                transaction.Commit();
                            }
                            else
                            {
                                transaction.Rollback();
                                // Optionally show error message here
                                return;
                            }
                        }
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "HideModal", "$('#poDetailsModal').modal('hide');", true);
                        LoadPOApprovalData(); // Reload Grid
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        // Log exception or show error
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Error", "alert('Error: " + ex.Message + "');", true);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            if (ViewState["SelectedPONumber"] != null)
            {
                string poNumber = ViewState["SelectedPONumber"].ToString();
                string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();
                    try
                    {
                        // 1. Update PO_Master
                        string updatePOMaster = @"UPDATE PURCHASE_ORDERDETAILS
                                          SET ATTR1 = 'Rejected', PO_STATUS = 'Deactivated'
                                          WHERE PO_NO = @PONumber";
                        using (SqlCommand cmd1 = new SqlCommand(updatePOMaster, con, transaction))
                        {
                            cmd1.Parameters.AddWithValue("@PONumber", poNumber);
                            int rowsAffected = cmd1.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                // 2. If successful, update second table (e.g., PO_Log)
                                string updatePOLog = @"UPDATE PURCHASE_ORDER SET ATTR1 = 'Rejected', PO_STATUS = 'Deactivated'
                                               WHERE PO_NO = @PONumber";
                                using (SqlCommand cmd2 = new SqlCommand(updatePOLog, con, transaction))
                                {
                                    cmd2.Parameters.AddWithValue("@PONumber", poNumber);
                                    cmd2.ExecuteNonQuery();
                                }
                                transaction.Commit();
                            }
                            else
                            {
                                transaction.Rollback();
                                // Optionally show error message here
                                return;
                            }
                        }
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "HideModal", "$('#poDetailsModal').modal('hide');", true);
                        LoadPOApprovalData(); // Reload Grid
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        // Log exception or show error
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Error", "alert('Error: " + ex.Message + "');", true);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Value.Trim(); // use .Value if it's HTML input with runat="server"
            string connStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
           SELECT ROW_NUMBER() OVER (ORDER BY PO_NO DESC) AS SNo,
                                    PO_NO AS PONumber,
                                    PO_COMPANYID AS CompanyID,
                                    PO_DIVISION,
                                    PO_COMPANYNAME AS CompanyName,
                                    PO_EXPIRYDATE AS ExpiryDate,
                                    PO_TYPE AS POType,
                                    PO_TOTAL_AMT AS TotalAmount,
                                    PO_USERSTAMP AS UserName
                             FROM PURCHASE_ORDER
            WHERE PO_COMPANYNAME LIKE @Search AND PO_STATUS = 'WFA' 
            ORDER BY PO_NO DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    gvPOApproval.DataSource = dt;
                    gvPOApproval.DataBind();
                }
                else
                {
                    gvPOApproval.DataSource = null;
                    gvPOApproval.DataBind();
                    // Optionally show "No records found" message
                }
            }
        }

        public static string ConvertAmountToWords(decimal number)
        {
            if (number < 0)
                return "minus " + ConvertAmountToWords(Math.Abs(number));
            if (number == 0)
                return "zero";
            string words = "";
            // Convert whole number part
            long wholeNumber = (long)number;
            words += ConvertWholeNumberToWords(wholeNumber);
            // Convert decimal part if it exists
            decimal fractionalPart = number - wholeNumber;
            if (fractionalPart > 0)
            {
                words += " point ";
                foreach (char digit in fractionalPart.ToString().Substring(2)) // Skip "0."
                {
                    words += ConvertDigitToWord(digit) + " ";
                }
            }
            return words.Trim();
            //return words.Trim() + " Rupees only";
        }

        private static string ConvertWholeNumberToWords(long number)
        {
            if (number == 0) return "zero";
            if (number < 0) return "minus " + ConvertWholeNumberToWords(Math.Abs(number));
            string words = "";
            if ((number / 10000000) > 0)
            {
                words += ConvertWholeNumberToWords(number / 10000000) + " Crore ";
                number %= 10000000;
            }
            if ((number / 100000) > 0)
            {
                words += ConvertWholeNumberToWords(number / 100000) + " Lakh ";
                number %= 100000;
            }
            if ((number / 1000) > 0)
            {
                words += ConvertWholeNumberToWords(number / 1000) + " Thousand ";
                number %= 1000;
            }
            if ((number / 100) > 0)
            {
                words += ConvertWholeNumberToWords(number / 100) + " Hundred ";
                number %= 100;
            }
            if (number > 0)
            {
                if (words != "") words += "and ";
                string[] unitsMap = { "zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine",
                              "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
                              "Seventeen", "Eighteen", "Nineteen" };
                string[] tensMap = { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += " " + unitsMap[number % 10];
                }
            }
            return words;
        }

        private static string ConvertDigitToWord(char digit)
        {
            string[] digitsMap = { "zero", "One", "two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
            return digitsMap[int.Parse(digit.ToString())];
        }
    }
}