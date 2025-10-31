using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.PURCHASE
{
    public partial class Po_Amendment : System.Web.UI.Page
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
            }
        }
        protected void btnsearch_Click(object sender, EventArgs e)
        {
            string poNumber = txtponumber.Text.Trim();
            if (lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "ADMINISTRATOR" || lbusername.Text == "HRTEAM")
            {
                if (string.IsNullOrEmpty(poNumber))
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Please enter a PO number.";
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                    return;
                }

                try
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "SELECT PO_NO, PO_PART_NO, PO_PART_NAME, PO_BALQTY,PO_QTY,PO_RATE FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PO_NO AND PR_TYPE='JOBWORK'";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@PO_NO", poNumber);
                            using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                sda.Fill(dt);

                                if (dt.Rows.Count > 0)
                                {
                                    GridDetail.DataSource = dt;
                                    GridDetail.DataBind();
                                    lbalert.Text = "";
                                    updateDate.Visible = true;
                                    txtRemarks.Visible = true;
                                }
                                else
                                {
                                    lbalert.Visible = true;

                                    lbalert.Text = "No data found for the entered PO number.";
                                    GridDetail.DataSource = null;
                                    GridDetail.DataBind();
                                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lbalert.Visible = true;

                    lbalert.Text = "Error: " + ex.Message;
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                }
            }
            else
            {
                lbalert.Visible = true;
                lbalert.Text = "You dont have permission to Po Amendment!";
                return;
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
        
            try
            {

                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    bool hasValidData = false;
                    string poNo = txtponumber.Text.Trim();

                    if (string.IsNullOrEmpty(poNo))
                    {
                        lbalert.Visible = true;

                        lbalert.Text = "Please enter a PO number before updating.";
                        ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                        return;
                    }
                    string remarks = txtRemarks.Text.Trim();

                    if(string.IsNullOrEmpty(remarks) || string.IsNullOrWhiteSpace(remarks))
                    {
                        lbalert.Visible = true;

                        lbalert.Text = "Please enter the Remarks.";
                        return;
                    }

                    decimal totalBalanceQty = 0;
                    decimal cgstPer = 0;
                    decimal sgstPer = 0;

                    foreach (GridViewRow row in GridDetail.Rows)
                    {
                        string poNumber = GridDetail.DataKeys[row.RowIndex]["PO_NO"].ToString();
                        string partNo = GridDetail.DataKeys[row.RowIndex]["PO_PART_NO"].ToString();
                        string partName = GridDetail.DataKeys[row.RowIndex]["PO_PART_NAME"].ToString();
                        string rate = GridDetail.DataKeys[row.RowIndex]["PO_RATE"].ToString();
                        TextBox txtBalanceQty = (TextBox)row.FindControl("txtBalanceQty");
                        string txtQtyy = GridDetail.DataKeys[row.RowIndex]["PO_QTY"].ToString();
                        string txtbalQtyy = GridDetail.DataKeys[row.RowIndex]["PO_BALQTY"].ToString();

                        if (!decimal.TryParse(txtBalanceQty.Text, out decimal balanceQty) || balanceQty < 0)
                        {
                            lbalert.Visible = true;

                            lbalert.Text = $"Invalid balance quantity entered for Part No: {partNo}";
                            ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                            return;
                        }

                        // Fetch PO_CGST_PER and PO_SGST_PER
                        string fetchTaxQuery = "SELECT PO_CGST_PER, PO_SGST_PER FROM PURCHASE_ORDERDETAILS WHERE PO_NO = @PO_NO AND PO_PART_NO = @PO_PART_NO AND PO_PART_NAME = @PO_PART_NAME";
                        using (SqlCommand cmdFetch = new SqlCommand(fetchTaxQuery, con))
                        {
                            cmdFetch.Parameters.AddWithValue("@PO_NO", poNumber);
                            cmdFetch.Parameters.AddWithValue("@PO_PART_NO", partNo);
                            cmdFetch.Parameters.AddWithValue("@PO_PART_NAME", partName);
                            using (SqlDataReader reader = cmdFetch.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    cgstPer = reader.IsDBNull(0) ? 0 : Convert.ToDecimal(reader[0]);
                                    sgstPer = reader.IsDBNull(1) ? 0 : Convert.ToDecimal(reader[1]);
                                }
                            }
                        }
                        decimal shiPoAm = Math.Round(Convert.ToDecimal(txtQtyy) + balanceQty, 2);
                        decimal shiPoAm1 = Math.Round(Convert.ToDecimal(txtbalQtyy) + balanceQty, 2);
                        // Update PURCHASE_ORDERDETAILS with new balance quantity
                        string updateDetailQuery = "UPDATE PURCHASE_ORDERDETAILS SET PO_QTY = @PO_QTY,PO_BALQTY=@PO_QTY1,PO_USERSTAMP = @PO_USERSTAMP,PO_TIMESTAMP = @Timestamp WHERE PO_NO = @PO_NO AND PO_PART_NO = @PO_PART_NO AND PO_PART_NAME = @PO_PART_NAME";
                      
                        using (SqlCommand cmd = new SqlCommand(updateDetailQuery, con))
                        {
                            //cmd.Parameters.AddWithValue("@PO_BALQTY", balanceQty);
                            cmd.Parameters.AddWithValue("@PO_QTY", shiPoAm);
                            cmd.Parameters.AddWithValue("@PO_QTY1", shiPoAm1);
                            cmd.Parameters.AddWithValue("@PO_NO", poNumber);
                            cmd.Parameters.AddWithValue("@PO_PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@PO_PART_NAME", partName);
                            cmd.Parameters.AddWithValue("@PO_USERSTAMP", lbusername.Text);
                            cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                            cmd.ExecuteNonQuery();
                        }



                        totalBalanceQty += (shiPoAm * Convert.ToDecimal(rate));
                        hasValidData = true;

                        decimal assValue = Math.Round(Convert.ToDecimal(rate) * shiPoAm, 2);
                        decimal sgstAmt1 = (assValue * sgstPer / 100);
                        decimal cgstAmt1 = (assValue * cgstPer / 100);
                        string updateDetailQuery1 = "UPDATE PURCHASE_ORDERDETAILS SET PO_ASS_VALUE = @PO_ASS_VALUE,PO_SGST_RATE = @PO_SGST_RATE,PO_CGST_RATE = @PO_CGST_RATE WHERE PO_NO = @PO_NO AND PO_PART_NO = @PO_PART_NO AND PO_PART_NAME = @PO_PART_NAME";
                       
                        using (SqlCommand cmd = new SqlCommand(updateDetailQuery1, con))
                        {
                            //cmd.Parameters.AddWithValue("@PO_BALQTY", balanceQty);
                            cmd.Parameters.AddWithValue("@PO_ASS_VALUE", assValue);
                            cmd.Parameters.AddWithValue("@PO_SGST_RATE", sgstAmt1);
                            cmd.Parameters.AddWithValue("@PO_CGST_RATE", cgstAmt1);
                            cmd.Parameters.AddWithValue("@PO_NO", poNumber);
                            cmd.Parameters.AddWithValue("@PO_PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@PO_PART_NAME", partName);
                            cmd.ExecuteNonQuery();
                        }

                    }

                    // Update total amount in PURCHASE_ORDER
                    if (hasValidData)
                    {
                        decimal sgstAmt = (totalBalanceQty * sgstPer / 100);
                        decimal cgstAmt = (totalBalanceQty * cgstPer / 100);
                        decimal taxAmt = sgstAmt + cgstAmt;
                        decimal netAmt = totalBalanceQty + taxAmt;
                        string invoicewords = ConvertAmountToWords(netAmt);

                        string updateTotalQuery = @"UPDATE PURCHASE_ORDER 
                                            SET PO_TOTAL_AMT = @PO_TOTAL_AMT,
                                                PO_SGST_AMT = @SGST,
                                               PO_CGST_AMT = @CGST,
                                                PO_TAX_AMT = @PO_TAX_AMT,
                                                PO_NET_AMT = @PO_NET_AMT,
                                                PO_TOTAL_AMOUNT_WORDS = @PO_TOTAL_AMOUNT_WORDS,
                                                ATTR2 = @ATTR2
                                            WHERE PO_NO = @PO_NO";

                        using (SqlCommand cmd = new SqlCommand(updateTotalQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@PO_TOTAL_AMT", totalBalanceQty);
                            cmd.Parameters.AddWithValue("@SGST", sgstAmt);
                            cmd.Parameters.AddWithValue("@CGST", cgstAmt);
                            cmd.Parameters.AddWithValue("@PO_TAX_AMT", taxAmt);
                            cmd.Parameters.AddWithValue("@PO_NET_AMT", netAmt);
                            cmd.Parameters.AddWithValue("@PO_TOTAL_AMOUNT_WORDS", invoicewords);
                            cmd.Parameters.AddWithValue("@ATTR2", remarks);
                            cmd.Parameters.AddWithValue("@PO_NO", poNo);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = $"No record found in PURCHASE_ORDER for PO_NO: {poNo}";
                                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                                return;
                            }
                        }
                        lbalert.Visible = true;
                        lbalert.Text = "Balance quantities and total amount updated successfully.";
                        GridDetail.DataSource = null;
                        GridDetail.DataBind();
                        updateDate.Visible = false;
                        txtRemarks.Visible = false;
                        txtRemarks.Text = "";



                    }
                    else
                    {
                        lbalert.Visible = true;
                        lbalert.Text = "No data to update.";
                    }

                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
                }
            }
            catch (Exception ex)
            {
                lbalert.Visible = true;
                lbalert.Text = "Error: " + ex.Message;
                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "$('#<%= lbalert.ClientID %>').show();", true);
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
