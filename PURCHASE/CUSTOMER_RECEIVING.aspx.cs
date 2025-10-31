using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class CUSTOMER_RECEIVING : System.Web.UI.Page
    {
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
                DetailGrid();
                lbusername.Text = Session["disname"].ToString();
                string _userId = Session["id"]?.ToString();
                if (!string.IsNullOrEmpty(_userId))
                {
                    string[] privileges = GetPrivileges(_userId);
                    SetVisibility(privileges);
                }
            }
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
            if (arr.Length < 108)
            {
                return;
            }
            string permission = arr[61];
            if (permission == "2")
            {
                btnReceive.Visible = true;
            }
            else
            {
                btnReceive.Visible = false;
            }
        }

        private void DetailGrid()
        {
            try
            {
                con.Open();
                string query = @"
                    SELECT DISTINCT
    d.ID,
    d.DC_NO,
    d.DC_DATE,
    d.COMPANY_ID,
    cm.COMP_NAME AS COMPANY_NAME,
    d.DC_TYPE,
    d.TAX_TYPE,
    DC.FG_NO,
    DC.PONO
FROM [DC] d
LEFT JOIN DC_DETAILS DC 
    ON d.DC_NO = DC.DC_NO
LEFT JOIN [CUSTOMER_MASTER] cm
    ON d.COMPANY_ID = cm.COMP_ID
WHERE d.STATUS = 'MDC'
ORDER BY d.ID DESC;
";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        protected void View_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                try
                {
                    string[] args = e.CommandArgument.ToString().Split('|');
                    if (args.Length < 4)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid command arguments.');", true);
                        return;
                    }
                    string dcNo = args[0];
                    string companyId = args[1];
                    string dcType = args[2];
                    string fgNo = args[3];
                    string poNo = args[4];
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        // Populate header fields
                        txtdcno.Text = dcNo;
                        txtcompanyid.Text = companyId;
                        txtdctype.Text = dcType;
                        txtfgno.Text = fgNo;
                        txtpono.Text = poNo;
                        // Query DC_DETAILS for grid
                        string query = @"
                            SELECT
                                PART_NO,
                                PART_NAME,
                                QTY,
                                BAL_QTY
                            FROM [DC_DETAILS]
                            WHERE DC_NO = @DC_NO AND STATUS = 'MDC'";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@DC_NO", dcNo);
                            con.Open();
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                da.Fill(dt);
                                gvDetails.DataSource = dt;
                                gvDetails.DataBind();
                            }
                            con.Close();
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", "showModal();", true);
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
                }
            }
        }

        protected void btnReceive_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string dcNo = txtdcno.Text;
                    string fgNo = txtfgno.Text;
                    string poNo = txtpono.Text;
                    foreach (GridViewRow row in gvDetails.Rows)
                    {
                        string partNo = row.Cells[1].Text; // PART_NO
                        string partName = row.Cells[2].Text; // PART_NAME
                        decimal qty = Convert.ToDecimal(row.Cells[3].Text); // QTY
                        decimal balQty = Convert.ToDecimal(row.Cells[4].Text); // BAL_QTY
                        string insertQuery = @"
                            INSERT INTO [CUSTOMER_RECEIVING] (
                                DC_NO, DC_DATE, COMPANY_ID, DC_TYPE, PART_NO, PART_NAME,
                                STATUS, USERSTAMP, CREATEDBY, RECEIVED_QTY,
                                FG_PART_NO, PO_NO,TIMESTAMP
                            )
                            VALUES (
                                @DC_NO, @DC_DATE, @COMPANY_ID, @DC_TYPE, @PART_NO, @PART_NAME,
                                @STATUS, @USERSTAMP, @CREATEDBY, @RECEIVED_QTY,
                                @FG_PART_NO, @PO_NO,@TIMESTAMP
                            )";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@DC_NO", dcNo);
                            cmd.Parameters.AddWithValue("@DC_DATE", DateTime.Now);
                            cmd.Parameters.AddWithValue("@COMPANY_ID", txtcompanyid.Text);
                            cmd.Parameters.AddWithValue("@DC_TYPE", txtdctype.Text);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@PART_NAME", partName);
                            //cmd.Parameters.AddWithValue("@QTY", qty);
                            //cmd.Parameters.AddWithValue("@BAL_QTY", balQty);
                            cmd.Parameters.AddWithValue("@STATUS", "Received");
                            cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@CREATEDBY", lbusername.Text.Trim().ToUpper());
                            cmd.Parameters.AddWithValue("@RECEIVED_QTY", qty); // Assuming full quantity is received
                            cmd.Parameters.AddWithValue("@FG_PART_NO", fgNo);
                            cmd.Parameters.AddWithValue("@PO_NO", poNo);
                            cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                        // Update DC_DETAILS status
                        string updateQuery = @"
                            UPDATE [DC_DETAILS]
                            SET STATUS = 'DC', TIMESTAMP = @TIMESTAMP, USERSTAMP = @USERSTAMP
                            WHERE DC_NO = @DC_NO AND PART_NO = @PART_NO AND STATUS = 'MDC'";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@DC_NO", dcNo);
                            cmd.Parameters.AddWithValue("@PART_NO", partNo);
                            cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                            cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    // Update DC status
                    string updateDCQuery = @"
                        UPDATE [DC]
                        SET STATUS = 'DC', TIMESTAMP = @TIMESTAMP, USERSTAMP = @USERSTAMP
                        WHERE DC_NO = @DC_NO AND STATUS = 'MDC'";
                    using (SqlCommand cmd = new SqlCommand(updateDCQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DC_NO", dcNo);
                        cmd.Parameters.AddWithValue("@TIMESTAMP", DateTime.Now);
                        cmd.Parameters.AddWithValue("@USERSTAMP", lbusername.Text.Trim().ToUpper());
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                    DetailGrid();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Data received successfully.'); hideModal();", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
            }
        }
    }
}