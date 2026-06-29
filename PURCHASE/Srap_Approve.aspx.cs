using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class Srap_Approve : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
                Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
            {
                BindMainGrid();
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
            string permission = arr[93];
            if (permission == "2")
            {
                btnApproveAll.Visible = true;
            }
            else
            {
                btnApproveAll.Visible = false;
            }
        }

        private void BindMainGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"
                    SELECT DISTINCT ISSUE_NO
                    FROM FG_ISSUE 
                    WHERE STATUS = 'PENDING' 
                    ORDER BY ISSUE_NO DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvIssues.DataSource = dt;
                gvIssues.DataBind();
            }
        }

        protected void gvIssues_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewParts")
            {
                string issueNo = e.CommandArgument.ToString();
                LoadPartsGrid(issueNo);

                // Open modal from server
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openModal",
                    $"openPartsModal('{issueNo}');", true);
            }
        }

        private void LoadPartsGrid(string issueNo)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"
                    SELECT ISSUE_TYPE, FG_PART_NO, PART_NAME, ISSUED_QTY, REFERENCE_NO, REMARKS
                    FROM FG_ISSUE 
                    WHERE ISSUE_NO = @ISSUE_NO AND STATUS = 'PENDING'
                    ORDER BY FG_PART_NO";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ISSUE_NO", issueNo);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvParts.DataSource = dt;
                    gvParts.DataBind();
                }
            }

            hdnCurrentIssueNo.Value = issueNo;
        }

        protected void btnApproveAll_Click(object sender, EventArgs e)
        {
            string issueNo = hdnCurrentIssueNo.Value;

            if (string.IsNullOrEmpty(issueNo))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('❌ No issue selected.');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    // Get all pending parts for this issue WITH ISSUE_TYPE
                    DataTable parts = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT ISSUE_TYPE, FG_PART_NO, ISSUED_QTY FROM FG_ISSUE 
                        WHERE ISSUE_NO = @ISSUE_NO AND STATUS = 'PENDING'", con, trans))
                    {
                        cmd.Parameters.AddWithValue("@ISSUE_NO", issueNo);
                        new SqlDataAdapter(cmd).Fill(parts);
                    }

                    foreach (DataRow row in parts.Rows)
                    {
                        string issueType = row["ISSUE_TYPE"].ToString();
                        string partNo = row["FG_PART_NO"].ToString();
                        decimal issuedQty = Convert.ToDecimal(row["ISSUED_QTY"]);

                        // ✅ Check issue type and process accordingly
                        if (issueType == "FG")
                        {
                            ApproveFGIssue(con, trans, partNo, issuedQty, issueNo);
                        }
                        else if (issueType == "RM")
                        {
                            ApproveRMIssue(con, trans, partNo, issuedQty, issueNo);
                        }
                    }

                    trans.Commit();
                    ScriptManager.RegisterStartupScript(this, GetType(), "success",
                        $"alert('✅ All parts for Issue {issueNo} approved successfully! Stock deducted.');", true);
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    ScriptManager.RegisterStartupScript(this, GetType(), "error",
                        $"alert('❌ Approval failed: {ex.Message.Replace("'", "\\'")}');", true);
                }
            }

            BindMainGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "hideModal", "$('#partsModal').modal('hide');", true);
        }

        // ✅ NEW METHOD: Handle FG (Finished Goods) approval
        private void ApproveFGIssue(SqlConnection con, SqlTransaction trans, string partNo, decimal issuedQty, string issueNo)
        {
            try
            {
                // FIFO Deduction from FG_QUALITY_INSPECTION
                DataTable batches = new DataTable();
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT ID, QTY FROM FG_QUALITY_INSPECTION 
                    WHERE PART_ID = @PartId AND QTY > 0 
                    ORDER BY FG_QC_NO ASC", con, trans))
                {
                    cmd.Parameters.AddWithValue("@PartId", partNo);
                    new SqlDataAdapter(cmd).Fill(batches);
                }

                decimal remaining = issuedQty;
                foreach (DataRow b in batches.Rows)
                {
                    if (remaining <= 0) break;
                    decimal deduct = Math.Min(Convert.ToDecimal(b["QTY"]), remaining);

                    // Update FG_QUALITY_INSPECTION
                    using (SqlCommand upd = new SqlCommand(@"
                        UPDATE FG_QUALITY_INSPECTION 
                        SET QTY = QTY - @Deduct, F_USER_STAMP = @User, F_TIME_STAMP = GETDATE()
                        WHERE ID = @ID", con, trans))
                    {
                        upd.Parameters.AddWithValue("@Deduct", deduct);
                        upd.Parameters.AddWithValue("@ID", b["ID"]);
                        upd.Parameters.AddWithValue("@User", Session["disname"]?.ToString() ?? "Admin");
                        upd.ExecuteNonQuery();
                    }
                    remaining -= deduct;
                }

                if (remaining > 0)
                {
                    throw new Exception($"Insufficient FG stock for part {partNo}. Available was less than required.");
                }

                // Mark as ISSUED
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE FG_ISSUE 
                    SET STATUS = 'ISSUED', APPROVED_BY = @User, APPROVED_TIME = GETDATE()
                    WHERE ISSUE_NO = @ISSUE_NO AND FG_PART_NO = @PART_NO", con, trans))
                {
                    cmd.Parameters.AddWithValue("@User", Session["disname"]?.ToString() ?? "Admin");
                    cmd.Parameters.AddWithValue("@ISSUE_NO", issueNo);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error approving FG part {partNo}: {ex.Message}");
            }
        }

        // ✅ NEW METHOD: Handle RM (Raw Material) approval
        private void ApproveRMIssue(SqlConnection con, SqlTransaction trans, string partNo, decimal issuedQty, string issueNo)
        {
            try
            {
                // FIFO Deduction from QUALITY_TRANSACTION rejected RM stock
                DataTable batches = new DataTable();

                using (SqlCommand cmd = new SqlCommand(@"
            SELECT 
                ID,
                ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0) AS REJECTED_QTY
            FROM QUALITY_TRANSACTION
            WHERE PART_NO = @PartNo
              AND ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0) > 0
            ORDER BY ID ASC", con, trans))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(batches);
                    }
                }

                decimal remaining = issuedQty;

                foreach (DataRow b in batches.Rows)
                {
                    if (remaining <= 0)
                        break;

                    decimal batchQty = Convert.ToDecimal(b["REJECTED_QTY"]);
                    decimal deduct = Math.Min(batchQty, remaining);

                    using (SqlCommand upd = new SqlCommand(@"
                UPDATE QUALITY_TRANSACTION
                SET REJECTED_QTY = 
                    CONVERT(varchar(250), 
                        ISNULL(TRY_CONVERT(decimal(18,2), REJECTED_QTY), 0) - @Deduct
                    )
                WHERE ID = @ID", con, trans))
                    {
                        upd.Parameters.AddWithValue("@Deduct", deduct);
                        upd.Parameters.AddWithValue("@ID", Convert.ToInt32(b["ID"]));
                        upd.ExecuteNonQuery();
                    }

                    remaining -= deduct;
                }

                if (remaining > 0)
                {
                    throw new Exception("Insufficient RM stock for part " + partNo + ". Available rejected qty was less than required.");
                }

                // Mark RM issue as ISSUED
                using (SqlCommand cmd = new SqlCommand(@"
            UPDATE FG_ISSUE
            SET 
                STATUS = 'ISSUED',
                APPROVED_BY = @User,
                APPROVED_TIME = GETDATE()
            WHERE ISSUE_NO = @ISSUE_NO
              AND FG_PART_NO = @PART_NO", con, trans))
                {
                    cmd.Parameters.AddWithValue("@User", Session["disname"]?.ToString() ?? "Admin");
                    cmd.Parameters.AddWithValue("@ISSUE_NO", issueNo);
                    cmd.Parameters.AddWithValue("@PART_NO", partNo);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error approving RM part " + partNo + ": " + ex.Message);
            }
        }
    }
}