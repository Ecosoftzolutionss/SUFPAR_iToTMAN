using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class PRODUCTION_REJECT : System.Web.UI.Page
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
            if (!IsPostBack)
            {



                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    privileges = GetPrivileges7(_userId);


                }
            }
            DetailGrid();
            lbusername.Text = Session["disname"].ToString();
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
                string permission1 = privileges[78]; // Assuming permission is at index 0
                TableCell actionCell = e.Row.Cells[5];
                var linkButtons = actionCell.Controls.OfType<LinkButton>().ToList();
                LinkButton editButton = linkButtons.FirstOrDefault(lb => lb.CommandName == "Reject");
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


        protected void Reject_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "Reject")
            {
                try
                {
                    // Split CommandArgument to get woNo and partNo
                    string[] args = e.CommandArgument.ToString().Split('|');
                    if (args.Length < 3)
                    {
                        // Handle invalid CommandArgument
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid command arguments.');", true);
                        return;
                    }

                    string woNo = args[0]; // Work Order No
                    string partNo = args[1]; // Part No

                    string qtyProduce = args[2]; // Work Order No
                    string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        // Query WORKORDER_DETAILS to populate TextBoxes
                        string query = @"
                    SELECT WO_NO, PART_NO, PART_NAME, WORK_ORDER_QTY, SUM(CAST(PRODUCED_QTY AS INT)) AS PRODUCED_QTY
                    FROM WORKORDER_DETAILS
                    WHERE WO_NO = @WO_NO AND PART_NO = @PART_NO AND WORK_ORDER_QTY = @WORK_ORDER_QTY 
                    AND STATUS NOT IN ('Pending', 'Open')
                    GROUP BY WO_NO, PART_NO, PART_NAME, WORK_ORDER_QTY";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@WORK_ORDER_QTY", qtyProduce);
                            con.Open();
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    txtwoid.Text = dr["WO_NO"].ToString();
                                    txtpartno.Text = dr["PART_NO"].ToString();
                                    txtpartname.Text = dr["PART_NAME"].ToString();
                                    txtqtyproduce.Text = dr["WORK_ORDER_QTY"].ToString();
                                    txtproducedqty.Text = dr["PRODUCED_QTY"].ToString();
                                    // Convert to int and calculate remaining qty
                                    int workOrderQty = Convert.ToInt32(dr["WORK_ORDER_QTY"]);
                                    int producedQty = Convert.ToInt32(dr["PRODUCED_QTY"]);
                                    int remainingQty = workOrderQty - producedQty;

                                    txtremaing.Text = remainingQty.ToString();
                                }
                                else
                                {
                                    // Handle case where no data is found
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No work order details found.');", true);
                                    return;
                                }
                            }
                            con.Close();
                        }

                        // Query tbl_WorkOrder to get BOM_NO
                        string woQuery = @"
                    SELECT WO_NO, Item_No AS PART_NO, item_name AS PART_NAME, BOM_NO
                    FROM tbl_WorkOrder
                    WHERE WO_NO = @WO_NO AND Item_No = @PART_NO";
                        string bomNo = string.Empty;
                        using (SqlCommand cmd = new SqlCommand(woQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@WO_NO", woNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            con.Open();
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    bomNo = dr["BOM_NO"].ToString();
                                }
                            }
                            con.Close();
                        }

                        // Query BOM to get subparts and bind to GridView
                        // Query BOM to get subparts and bind to GridView
                        if (!string.IsNullOrEmpty(bomNo))
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
SELECT 
    B.INPART_NO AS SubPartNo,
    B.INPART_NAME AS SubPartName,
    B.USAGE,
    ISNULL(SUM(CAST(MI.ISSUED_QTY AS INT)), 0) AS IssuedQty,
  (CAST(@REMAINING_QTY AS INT) * B.USAGE) AS AvailableQty,
  MR.MATREQ_NO AS MatReqNo
FROM BOM B
LEFT JOIN MATERIAL_REQUEST MR 
    ON MR.PART_NO = B.INPART_NO 
    AND MR.WO_NO = @WO_NO
LEFT JOIN MATERIAL_ISSUE MI
    ON MI.MATREQ_NO = MR.MATREQ_NO
    AND MI.PART_NO = B.INPART_NO
    AND MI.STATUS = 'ISSUED'
WHERE B.BOM_NO = @BOM_NO 
GROUP BY 
    B.INPART_NO, 
    B.INPART_NAME, 
    B.USAGE,
MR.MATREQ_NO
HAVING ISNULL(SUM(CAST(MI.ISSUED_QTY AS INT)), 0) > 0;", con))
                            {
                                cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                                cmd.Parameters.AddWithValue("@WO_NO", woNo);
                                //cmd.Parameters.AddWithValue("@PRODUCED_QTY", Convert.ToInt32(txtproducedqty.Text));
                                cmd.Parameters.AddWithValue("@REMAINING_QTY", Convert.ToInt32(txtremaing.Text));
                                con.Open();
                                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                                {
                                    DataTable dt = new DataTable();
                                    da.Fill(dt);
                                    gvRejection.DataSource = dt;
                                    gvRejection.DataBind();
                                }
                                con.Close();
                            }
                            // Query BOM to get output parts for all INPART_NO in gvRejection and bind to gvOutputParts
                            using (SqlCommand cmd = new SqlCommand(@"
                            SELECT
                                B.OUTPART_NO AS OutPartNo,
                                B.OUTPART_NAME AS OutPartName,
                                B.OUTPUT_USAGE AS OutputUsage,
                                B.INPART_NO AS SubPartNo,
                                ISNULL(SUM(CAST(PI.ISSUED_QTY AS INT)), 0) AS AvailableQty
                            FROM BOM B
                            LEFT JOIN PRODUCTION_ISSUE PI
                                ON PI.PART_NO = B.OUTPART_NO
                                AND PI.WO_NO = @WO_NO
                                AND PI.STATUS = 'ISSUED'
                            WHERE B.BOM_NO = @BOM_NO
                            AND B.INPART_NO IN (
                                SELECT PART_NO
                                FROM MATERIAL_REQUEST
                                WHERE WO_NO = @WO_NO
                            )
                            GROUP BY
                                B.OUTPART_NO,
                                B.OUTPART_NAME,
                                B.OUTPUT_USAGE,
                                B.INPART_NO", con))
                            {
                                cmd.Parameters.AddWithValue("@BOM_NO", bomNo);
                                cmd.Parameters.AddWithValue("@WO_NO", woNo);
                                con.Open();
                                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                                {
                                    DataTable dt = new DataTable();
                                    da.Fill(dt);
                                    if (dt.Rows.Count > 0)
                                    {
                                        gvOutputParts.DataSource = dt;
                                        gvOutputParts.DataBind();
                                    }
                                    else
                                    {
                                        gvOutputParts.DataSource = null;
                                        gvOutputParts.DataBind();
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No output parts found for the specified BOM and work order.');", true);
                                    }
                                }
                                con.Close();
                            }
                        }
                        else
                        {
                            gvRejection.DataSource = null;
                            gvRejection.DataBind();
                            gvOutputParts.DataSource = null;
                            gvOutputParts.DataBind();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No BOM found for the specified work order and part.');", true);
                        }

                    }

                    // Show modal
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", "showModal();", true);
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
                }
            }
        }
        private string GenerateNextPRRejectNo()
        {
            string newPRNo = "PRR0000000001"; // Default starting number
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                string query = "SELECT TOP 1 PR_REJECT_NO FROM PRODUCTION_REJECT ORDER BY PR_REJECT_NO DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && !string.IsNullOrEmpty(result.ToString()))
                        {
                            string lastPRNo = result.ToString(); // e.g., PRJ0000000001
                            string numericPart = lastPRNo.Substring(3); // Extract numeric part (0000000001)
                            if (long.TryParse(numericPart, out long number))
                            {
                                number++;
                                newPRNo = "PRR" + number.ToString("D10"); // PRJ + 10 digits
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
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open(); // Open connection once

                    bool anyRejectedEntered = false;
                    foreach (GridViewRow row in gvRejection.Rows)
                    {
                        TextBox txtRejectedQty = (TextBox)row.FindControl("txtrejqty");
                        if (!string.IsNullOrWhiteSpace(txtRejectedQty.Text))
                        {
                            anyRejectedEntered = true;
                            break;
                        }
                    }

                    if (!anyRejectedEntered)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            "alert('Please enter at least one rejected quantity before saving.');", true);
                        return;
                    }


                    string prRejectNo = GenerateNextPRRejectNo();
                    foreach (GridViewRow row in gvRejection.Rows)
                    {
                        // Get controls from GridView row
                        TextBox txtSubPartNo = (TextBox)row.FindControl("txtsubpartno");
                        TextBox txtSubPartName = (TextBox)row.FindControl("txtsubpartname");
                        TextBox txtUsage = (TextBox)row.FindControl("txtusage");
                        TextBox txtIssuedQty = (TextBox)row.FindControl("txtissue");
                        TextBox txtavailaleQty = (TextBox)row.FindControl("txtissuedqty");
                        TextBox txtRejectedQty = (TextBox)row.FindControl("txtrejqty");
                        TextBox txtReqNo = (TextBox)row.FindControl("materialreqno");
                        FileUpload fuImage = (FileUpload)row.FindControl("fuImage");





                        // Validate rejected quantity
                        if (!int.TryParse(txtRejectedQty.Text, out int rejectedQty) ||
                            !int.TryParse(txtavailaleQty.Text, out int available) ||
                            !int.TryParse(txtIssuedQty.Text, out int issuedQty))
                        {
                            if (!string.IsNullOrEmpty(txtRejectedQty.Text))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                    $"alert('Invalid quantity format for subpart {txtSubPartNo.Text}.');", true);
                                return;
                            }
                            continue;
                        }
                        if (rejectedQty <= 0 || rejectedQty > available)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                $"alert('Invalid rejected quantity for subpart {txtSubPartNo.Text}.');", true);
                            return;
                        }

                        // Handle image upload as binary
                        byte[] imageBytes = null;
                        if (fuImage.HasFile)
                        {
                            try
                            {
                                using (Stream stream = fuImage.PostedFile.InputStream)
                                {
                                    imageBytes = new byte[fuImage.PostedFile.ContentLength];
                                    stream.Read(imageBytes, 0, fuImage.PostedFile.ContentLength);
                                }
                            }
                            catch (Exception ex)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                    $"alert('Error uploading image for subpart {txtSubPartNo.Text}: {ex.Message}');", true);
                                return;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                $"alert('Please select the rejected part image for subpart {txtSubPartNo.Text}.');", true);
                            return;
                        }

                        // Insert into PRODUCTION_REJECT
                        string insertQuery = @"
                    INSERT INTO PRODUCTION_REJECT (
                        WORK_ORDER_NO, PART_NO, PART_NAME, EMPLOY_NO, EMPLOY_NAME,
                        QUANTITY_TO_PRODUCE, PRODUCED_QUANTITY, SUBPART_NO, SUBPART_NAME,
                        USAGE, REJECTED_QTY, AVAILABLE_QTY, STATUS, PART_IMAGE,
                        TIME_STMAP, USERSTAMP, MTR_NO, PR_REJECT_NO, ISSUED_QTY
                    )
                    VALUES (
                        @WORK_ORDER_NO, @PART_NO, @PART_NAME, @EMPLOY_NO, @EMPLOY_NAME,
                        @QUANTITY_TO_PRODUCE, @PRODUCED_QUANTITY, @SUBPART_NO, @SUBPART_NAME,
                        @USAGE, @REJECTED_QTY, @AVAILABLE_QTY, @STATUS, @PART_IMAGE,
                        @TIME_STAMP, @USERSTAMP, @MTR_NO, @PR_REJECT_NO, @ISSUED_QTY
                    )";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@WORK_ORDER_NO", txtwoid.Text);
                            cmd.Parameters.AddWithValue("@PART_NO", txtpartno.Text);
                            cmd.Parameters.AddWithValue("@PART_NAME", txtpartname.Text);
                            cmd.Parameters.AddWithValue("@EMPLOY_NO", txtempno.Text);
                            cmd.Parameters.AddWithValue("@EMPLOY_NAME", txtempname.Text);
                            cmd.Parameters.AddWithValue("@QUANTITY_TO_PRODUCE", Convert.ToInt32(txtqtyproduce.Text));
                            cmd.Parameters.AddWithValue("@PRODUCED_QUANTITY", Convert.ToInt32(txtproducedqty.Text));
                            cmd.Parameters.AddWithValue("@SUBPART_NO", txtSubPartNo.Text);
                            cmd.Parameters.AddWithValue("@SUBPART_NAME", txtSubPartName.Text);
                            cmd.Parameters.AddWithValue("@USAGE", Convert.ToDecimal(txtUsage.Text));
                            cmd.Parameters.AddWithValue("@REJECTED_QTY", rejectedQty);
                            cmd.Parameters.AddWithValue("@AVAILABLE_QTY", available);
                            cmd.Parameters.AddWithValue("@ISSUED_QTY", issuedQty);
                            cmd.Parameters.AddWithValue("@STATUS", "Partial Approve");
                            cmd.Parameters.AddWithValue("@PART_IMAGE", (object)imageBytes ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@MTR_NO", txtReqNo.Text);
                            cmd.Parameters.AddWithValue("@PR_REJECT_NO", prRejectNo);
                            cmd.ExecuteNonQuery();
                        }

                        // Update MATERIAL_ISSUE
                        string updateQuery = @"
                    UPDATE MATERIAL_ISSUE
                    SET STATUS = 'Rejected Waiting For Approval', TIME_STAMP = @TIME_STAMP, USER_STAMP = @USERSTAMP
                    WHERE PART_NO = @PART_NO AND WO_NO = @WO_NO AND STATUS = 'ISSUED'";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@PART_NO", txtSubPartNo.Text);
                            cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@WO_NO", txtwoid.Text);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                    "alert('No records updated. Check the Part No, GR No, or MatReq No.');", true);
                                continue;
                            }
                        }
                    }

                    // Update WORKORDER_DETAILS (using existing connection)
                    string workOrderUpdateQuery = @"
                UPDATE WORKORDER_DETAILS
                SET STATUS = 'Reject Pending Approval',
                    TIMESTAMP = @TIME_STAMP,
                    USERSTAMP = @USERSTAMP
                WHERE PART_NO = @PART_NO AND WO_NO = @WO_NO";
                    using (SqlCommand cmd = new SqlCommand(workOrderUpdateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@WO_NO", txtwoid.Text.Trim());
                        cmd.Parameters.AddWithValue("@PART_NO", txtpartno.Text.Trim());
                        cmd.Parameters.AddWithValue("@TIME_STAMP", DateTime.Now);
                        cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                "alert('No records updated in WORKORDER_DETAILS. Check the Part No or Work Order No.');", true);
                            return;
                        }
                    }

                    // Email Notification
                    try
                    {
                        // Fetch SMTP settings and recipient from EMAIL_MASTER
                        string smtpQuery = "SELECT TOP 1 FROM_EMAIL, [PASSWORD], [HOST], [PORT], [TO_EMAIL] FROM EMAIL_MASTER";
                        using (SqlCommand smtpCmd = new SqlCommand(smtpQuery, con))
                        {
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
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                    "alert('Invalid SMTP settings or recipient email for production reject email.');", true);
                                return;
                            }

                            // Construct email body as HTML
                            StringBuilder emailBody = new StringBuilder();
                            emailBody.Append("<html><body>");
                            emailBody.Append("<h2>Production Rejection Notification</h2>");
                            emailBody.Append("<h3>Rejection Details</h3>");
                            emailBody.Append("<table border='1' style='border-collapse: collapse; width: 100%;'>");
                            emailBody.Append("<tr style='background-color: #f2f2f2;'>");
                            emailBody.Append("<th>Work Order No</th><th>Part No</th><th>Part Name</th><th>SubPart No</th><th>SubPart Name</th><th>Rejected Quantity</th><th>User</th>");
                            emailBody.Append("</tr>");

                            // Re-loop through GridView to collect details for email
                            foreach (GridViewRow row in gvRejection.Rows)
                            {
                                TextBox txtSubPartNo = (TextBox)row.FindControl("txtsubpartno");
                                TextBox txtSubPartName = (TextBox)row.FindControl("txtsubpartname");
                                TextBox txtRejectedQty = (TextBox)row.FindControl("txtrejqty");
                                if (!string.IsNullOrEmpty(txtRejectedQty.Text) && int.TryParse(txtRejectedQty.Text, out int rejectedQty) && rejectedQty > 0)
                                {
                                    emailBody.Append("<tr>");
                                    emailBody.Append($"<td>{txtwoid.Text.Trim()}</td>");
                                    emailBody.Append($"<td>{txtpartno.Text.Trim()}</td>");
                                    emailBody.Append($"<td>{txtpartname.Text.Trim()}</td>");
                                    emailBody.Append($"<td>{txtSubPartNo.Text.Trim()}</td>");
                                    emailBody.Append($"<td>{txtSubPartName.Text.Trim()}</td>");
                                    emailBody.Append($"<td>{txtRejectedQty.Text.Trim()}</td>");
                                    emailBody.Append($"<td>{lbusername.Text.Trim().ToUpper()}</td>");
                                    emailBody.Append("</tr>");
                                }
                            }
                            emailBody.Append("</table>");
                            emailBody.Append("<p>A production rejection has been recorded. Please review the details above.</p>");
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
                                    mailMessage.Subject = "Production Rejection Approval Notification";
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
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            $"alert('Error sending email: {ex.Message}');", true);
                    }

                    DetailGrid();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "alert('Data saved successfully.'); hideModal();", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    $"alert('An error occurred: {ex.Message}');", true);
            }
        }
    }

    }
