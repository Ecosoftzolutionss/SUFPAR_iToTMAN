using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.PURCHASE
{
    public partial class Production_Return : System.Web.UI.Page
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
            DetailGrid();
            lbusername.Text = Session["disname"].ToString();
            if (!IsPostBack)
            {
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);


                }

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


        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userId = Session["id"]?.ToString();
                string[] privileges = GetPrivileges7(userId);
                if (privileges.Length < 108)
                {
                    return;
                }
                string permission1 = privileges[90]; // Assuming permission is at index 0
                TableCell actionCell = e.Row.Cells[5];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "View");
                if (editButton != null && editButton.Text != "0")
                {
                    editButton.Visible = permission1 == "3";
                }
            }
        }





        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("WITH CTE AS (SELECT *,ROW_NUMBER() OVER (PARTITION BY WO_NO ORDER BY ID ASC) AS rn FROM WORKORDER_DETAILS WHERE STATUS = 'Closed')SELECT * FROM CTE WHERE rn = 1 ORDER BY ID DESC;", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            con.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GridDetail.DataSource = ds;
                GridDetail.DataBind();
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


        protected void Return_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "Return")
            {
                try
                {
                    // Split CommandArgument to get woNo and partNo
                    string[] args = e.CommandArgument.ToString().Split('|');
                    if (args.Length < 2)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid command arguments.');", true);
                        return;
                    }
                    string woNo = args[0]; // Work Order No
                    string partNo = args[1]; // Part No
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        // Query WORKORDER_DETAILS to populate TextBoxes
                        string query = @"
                    SELECT 
    WO_NO,
    PART_NO,
    MAX(PART_NAME) AS PART_NAME,  
    MAX(CAST(WORK_ORDER_QTY AS INT)) AS TOTAL_WORK_ORDER_QTY,  
    SUM(CAST(PRODUCED_QTY AS INT)) AS TOTAL_PRODUCED_QTY
FROM WORKORDER_DETAILS
WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO AND STATUS NOT IN ('Pending', 'Open')
GROUP BY WO_NO, PART_NO;
";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            con.Open();
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    txtwoid.Text = dr["WO_NO"].ToString();
                                    txtpartno.Text = dr["PART_NO"].ToString();
                                    txtpartname.Text = dr["PART_NAME"].ToString();
                                    txtqtyproduce.Text = dr["TOTAL_WORK_ORDER_QTY"].ToString();
                                    txtproducedqty.Text = dr["TOTAL_PRODUCED_QTY"].ToString();



                                    int workOrderQty = Convert.ToInt32(dr["TOTAL_WORK_ORDER_QTY"]);
                                    int producedQty = Convert.ToInt32(dr["TOTAL_PRODUCED_QTY"]);
                                    int remainingQty = workOrderQty - producedQty;

                                    txtremaing.Text = remainingQty.ToString();
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No work order details found.');", true);
                                    return;
                                }
                            }
                            con.Close();
                        }
                        // Query tbl_WorkOrder to get BOM_NO
                    //    string woQuery = @"
                    //SELECT WO_NO, Item_No AS PART_NO, item_name AS PART_NAME, BOM_NO
                    //FROM tbl_WorkOrder
                    //WHERE WO_NO = @WO_NO AND Item_No = @PART_NO";
                    //    string bomNo = string.Empty;
                    //    using (SqlCommand cmd = new SqlCommand(woQuery, con))
                    //    {
                    //        cmd.Parameters.AddWithValue("@WO_NO", woNo);
                    //        cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    //        con.Open();
                    //        using (SqlDataReader dr = cmd.ExecuteReader())
                    //        {
                    //            if (dr.Read())
                    //            {
                    //                bomNo = dr["BOM_NO"].ToString();
                    //            }
                    //        }
                    //        con.Close();
                    //    }
                    //    // Query BOM to get subparts and bind to GridView
                    //    if (!string.IsNullOrEmpty(bomNo))
                    //    {
                    //        using (SqlCommand cmd = new SqlCommand(@"
                    //    SELECT
                    //        B.INPART_NO AS SubPartNo,
                    //        B.INPART_NAME AS SubPartName,
                    //        B.USAGE,
                    //        ISNULL(MI.ISSUED_QTY, 0) AS IssuedQty,
                    //        MR.MATREQ_NO AS MatReqNo,
                    //        MI.GR_NO As GrNo
                    //    FROM BOM B
                    //    LEFT JOIN MATERIAL_REQUEST MR
                    //        ON MR.PART_NO = B.INPART_NO
                    //        AND MR.WO_NO = @WO_NO
                    //    LEFT JOIN MATERIAL_ISSUE MI
                    //        ON MI.MATREQ_NO = MR.MATREQ_NO
                    //        AND MI.PART_NO = B.INPART_NO
                    //    WHERE B.BOM_NO = @BOM_NO AND MI.STATUS = 'ISSUED'", con))
                    //        {
                    //            cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                    //            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                    //            con.Open();
                    //            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    //            {
                    //                DataTable dt = new DataTable();
                    //                da.Fill(dt);
                    //                gvReturn.DataSource = dt;
                    //                gvReturn.DataBind();
                    //            }
                    //            con.Close();
                    //        }
                    //    }
                    //    else
                    //    {
                    //        gvReturn.DataSource = null;
                    //        gvReturn.DataBind();
                    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No BOM found for the specified work order and part.');", true);
                    //    }
                    }
                    // Show modal
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", "showModal();", true);
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
                }
            }
        }

        private string GenerateNextPRReturnNo()
        {
            string newPRNo = "PRN0000000001"; // Default starting number for returns
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                string query = "SELECT TOP 1 PR_RETURN_NO FROM PRODUCTION_RETURN ORDER BY PR_RETURN_NO DESC";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && !string.IsNullOrEmpty(result.ToString()))
                        {
                            string lastPRNo = result.ToString(); // e.g., PRN0000000001
                            string numericPart = lastPRNo.Substring(3); // Extract numeric part (0000000001)
                            if (long.TryParse(numericPart, out long number))
                            {
                                number++;
                                newPRNo = "PRN" + number.ToString("D10"); // PRN + 10 digits
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex); // Your error logging function
            }
            return newPRNo;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                // ✅ Validate Return Quantity
                if (string.IsNullOrWhiteSpace(txtreturn.Text) || txtreturn.Text.Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "alert('Please enter a valid Return Quantity before saving.');", true);
                    txtreturn.Focus();
                    return;
                }

                // Step 1: Insert Production Return
                string insertQuery = @"
            INSERT INTO PRODUCTION_RETURN
            (WORK_ORDER_NO, PART_NO, PART_NAME, QUANTITY_TO_PRODUCE, PRODUCED_QUANTITY,
             RETURNED_QTY, AVAILABLE_QTY, STATUS, TIME_STAMP, USERSTAMP, PR_RETURN_NO, REMARKS)
            VALUES
            (@WORK_ORDER_NO, @PART_NO, @PART_NAME, @QUANTITY_TO_PRODUCE, @PRODUCED_QUANTITY,
             @RETURNED_QTY, @AVAILABLE_QTY, @STATUS, GETDATE(), @USERSTAMP, @PR_RETURN_NO, @REMARKS)";

                string newPRReturnNo = GenerateNextPRReturnNo();

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@WORK_ORDER_NO", txtwoid.Text.Trim());
                    cmd.Parameters.AddWithValue("@PART_NO", txtpartno.Text.Trim());
                    cmd.Parameters.AddWithValue("@PART_NAME", txtpartname.Text.Trim());
                    cmd.Parameters.AddWithValue("@QUANTITY_TO_PRODUCE", txtqtyproduce.Text.Trim());
                    cmd.Parameters.AddWithValue("@PRODUCED_QUANTITY", txtproducedqty.Text.Trim());
                    cmd.Parameters.AddWithValue("@RETURNED_QTY", txtreturn.Text.Trim());
                    cmd.Parameters.AddWithValue("@AVAILABLE_QTY", txtremaing.Text.Trim());
                    cmd.Parameters.AddWithValue("@STATUS", "Return Pending Approval");
                    cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@PR_RETURN_NO", newPRReturnNo);
                    cmd.Parameters.AddWithValue("@REMARKS", txtRemarks.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                // Step 2: Get BOM_NO for WorkOrder
                string bomNo = string.Empty;
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT BOM_NO 
            FROM tbl_WorkOrder
            WHERE WO_NO = @WO_NO AND Item_No = @PART_NO", con))
                {
                    cmd.Parameters.AddWithValue("@WO_NO", txtwoid.Text.Trim());
                    cmd.Parameters.AddWithValue("@PART_NO", txtpartno.Text.Trim());

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null) bomNo = result.ToString();
                }

                // Step 3: Get SubParts if BOM exists
                if (!string.IsNullOrEmpty(bomNo))
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    B.INPART_NO AS SubPartNo,
                    B.INPART_NAME AS SubPartName,
                    B.USAGE
                FROM BOM B
                LEFT JOIN MATERIAL_ISSUE MI
                    ON MI.PART_NO = B.INPART_NO
                    AND MI.STATUS = 'ISSUED'
                WHERE B.BOM_NO = @BOM_NO 
                GROUP BY B.INPART_NO, B.INPART_NAME, B.USAGE", con))
                    {
                        cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                        cmd.Parameters.AddWithValue("@WO_NO", txtwoid.Text.Trim());

                        con.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        // Example: store INPART_NO and MATREQ_NO for later use
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                string inPartNo = row["SubPartNo"].ToString();
                                //string matReqNo = row["MatReqNo"].ToString();

                                using (SqlConnection con2 = new SqlConnection(connectionString))
                                using (SqlCommand cmd2 = new SqlCommand(@"
            UPDATE MATERIAL_ISSUE
            SET STATUS = 'Return Waiting For Approval',
                TIME_STAMP = @TIME_STAMP,
                USER_STAMP = @USERSTAMP
            WHERE PART_NO = @PART_NO AND WO_NO = @WO_NO AND STATUS = 'ISSUED'", con2))
                                {
                                    cmd2.Parameters.AddWithValue("@PART_NO", inPartNo);
                                    cmd2.Parameters.AddWithValue("@WO_NO", txtwoid.Text.Trim());
                                    cmd2.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                                    cmd2.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());

                                    con2.Open();
                                    cmd2.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
                        "alert", "alert('No BOM found for the specified work order and part.');", true);
                    return;
                }

                // Step 5: Update WORKORDER_DETAILS
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(@"
            UPDATE WORKORDER_DETAILS
            SET STATUS = 'Return Pending Approval',
                TIMESTAMP = @TIME_STAMP,
                USERSTAMP = @USERSTAMP
            WHERE PART_NO = @PART_NO AND WO_NO = @WO_NO", con))
                {
                    cmd.Parameters.AddWithValue("@WO_NO", txtwoid.Text.Trim());
                    cmd.Parameters.AddWithValue("@PART_NO", txtpartno.Text.Trim());
                    cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                    cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }


                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        // Fetch SMTP settings and recipient from EMAIL_MASTER
                        string smtpQuery = "SELECT TOP 1 FROM_EMAIL, [PASSWORD], [HOST], [PORT], [TO_EMAIL] FROM EMAIL_MASTER";
                        SqlCommand smtpCmd = new SqlCommand(smtpQuery, con);
                        SqlDataReader smtpReader = smtpCmd.ExecuteReader();
                        string fromEmail = null, fromPwd = null, host = null, toEmail = null;
                        int? port = null;
                        if (smtpReader.Read())
                        {
                            fromEmail = smtpReader["FROM_EMAIL"]?.ToString();
                            fromPwd = smtpReader["PASSWORD"]?.ToString();
                            host = smtpReader["HOST"]?.ToString();
                            port = smtpReader["PORT"] != DBNull.Value ? Convert.ToInt32(smtpReader["PORT"]) : (int?)null;
                            toEmail = smtpReader["TO_EMAIL"]?.ToString();
                        }
                        smtpReader.Close();

                        if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(host) || !port.HasValue || string.IsNullOrEmpty(toEmail))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(),
                                "alert", "alert('Invalid SMTP settings or recipient email for production return email.');", true);
                            return;
                        }

                        // Construct email body as HTML
                        StringBuilder emailBody = new StringBuilder();
                        emailBody.Append("<html><body>");
                        emailBody.Append("<h2>Production Return Notification</h2>");
                        emailBody.Append("<h3>Production Return Details</h3>");
                        emailBody.Append("<table border='1' style='border-collapse: collapse; width: 100%;'>");
                        emailBody.Append("<tr style='background-color: #f2f2f2;'>");
                        emailBody.Append("<th>Work Order No</th><th>Part No</th><th>Part Name</th><th>Quantity to Produce</th><th>Produced Quantity</th><th>Returned Quantity</th><th>User</th>");
                        emailBody.Append("</tr>");
                        emailBody.Append("<tr>");
                        emailBody.Append($"<td>{txtwoid.Text.Trim()}</td>");
                        emailBody.Append($"<td>{txtpartno.Text.Trim()}</td>");
                        emailBody.Append($"<td>{txtpartname.Text.Trim()}</td>");
                        emailBody.Append($"<td>{txtqtyproduce.Text.Trim()}</td>");
                        emailBody.Append($"<td>{txtproducedqty.Text.Trim()}</td>");
                        emailBody.Append($"<td>{txtreturn.Text.Trim()}</td>");
                        emailBody.Append($"<td>{lbusername.Text.Trim().ToUpper()}</td>");
                        emailBody.Append("</tr>");
                        emailBody.Append("</table>");
                        emailBody.Append("<p>A production return has been recorded. Please review the details above.</p>");
                        emailBody.Append("</body></html>");

                        // Force TLS 1.2
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        // Send email
                        using (var smtpClient = new SmtpClient(host, port.Value))
                        {
                            smtpClient.EnableSsl = true;
                            smtpClient.Credentials = new NetworkCredential(fromEmail, fromPwd);
                            using (var mailMessage = new MailMessage())
                            {
                                mailMessage.From = new MailAddress(fromEmail);
                                mailMessage.Subject = "Production Return Approval Notification";
                                mailMessage.Body = emailBody.ToString();
                                mailMessage.IsBodyHtml = true;
                                foreach (string to in toEmail.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    mailMessage.To.Add(to.Trim());
                                }
                                smtpClient.Send(mailMessage);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "alert", $"alert('Error sending email: {ex.Message}');", true);
                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                            con.Close();
                    }
                }



                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "alert", "alert('Production return saved successfully!'); hideModal();", true);
                DetailGrid();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "alert", $"alert('Error: {ex.Message}');", true);
            }
        }


    }
}