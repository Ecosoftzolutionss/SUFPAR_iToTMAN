using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class PHYSICAL_STOCK_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            lbusername.Text = Session["disname"]?.ToString() ?? "User";

            if (!IsPostBack)
            {
                BindPartNoName();
            }
        }

        private void BindPartNoName()
        {
            string query = @"SELECT DISTINCT PART_NO, PART_NAME 
                             FROM PART_MASTER 
                             WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");

                ddlPartNoName.DataSource = dt;
                ddlPartNoName.DataTextField = "DisplayText";
                ddlPartNoName.DataValueField = "PART_NO";
                ddlPartNoName.DataBind();

                ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
                con.Close();
            }
        }

        private void BindStockGrid()
        {
            DataTable dt = new DataTable();
            string partNo = ddlPartNoName.SelectedValue ?? "";

            DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Text)
                ? (DateTime?)null
                : Convert.ToDateTime(txtFromDate.Text);

            DateTime? toDate = string.IsNullOrEmpty(txtToDate.Text)
                ? (DateTime?)null
                : Convert.ToDateTime(txtToDate.Text).AddDays(1).AddSeconds(-1);

            string query;
                query = @"
        SELECT
            PM.PART_NO AS PART_ID,
            PM.PART_NAME AS PARTNAME,
            PM.UOM,
ST.PHY_TIME_STAMP,
            TRY_CAST(ST.Physical_stock_qty AS DECIMAL(18,2)) AS QTY,
            CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
            TRY_CAST(ST.Physical_stock_qty AS DECIMAL(18,2))
                * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value
        FROM STOCK ST
        INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
        WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
          AND (@FromDate IS NULL OR ST.PHY_TIME_STAMP >= @FromDate)
          AND (@ToDate IS NULL OR ST.PHY_TIME_STAMP <= @ToDate)
          AND TRY_CAST(ST.Physical_stock_qty AS DECIMAL(18,2)) > 0";
            

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@FromDate", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ToDate", (object)toDate ?? DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            GridDetail.DataSource = dt;
            GridDetail.DataBind();
        }

        protected void GridDetail_PreRender(object sender, EventArgs e)
        {
            if (GridDetail.Rows.Count > 0)
            {
                GridDetail.UseAccessibleHeader = true;
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
        //
        //         else if (dept == "physical")
        //            {
        //                query = @"
        //SELECT
        //    PM.PART_NO AS PART_ID,
        //    PM.PART_NAME AS PARTNAME,
        //    PM.UOM,
        //    SUM(TRY_CAST(ST.QTY AS DECIMAL(18,2))) AS QTY,
        //    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
        //    SUM(TRY_CAST(ST.QTY AS DECIMAL(18,2)))
        //        * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value
        //FROM STORE_TRANSACTION ST
        //INNER JOIN PART_MASTER PM ON ST.PART_NO = PM.PART_NO
        //WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
        //  AND (@FromDate IS NULL OR ST.TIMESTAMP >= @FromDate)
        //  AND (@ToDate IS NULL OR ST.TIMESTAMP <= @ToDate)
        //  AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
        //  AND ST.STORE_NAME = 'PHYSICAL'
        //GROUP BY
        //    PM.PART_NO,
        //    PM.PART_NAME,
        //    PM.UOM,
        //    PM.BASIC;";
        //            }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindStockGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlPartNoName.SelectedIndex = 0;

            GridDetail.DataSource = null;
            GridDetail.DataBind();

            txtToDate.Text = string.Empty;
            txtFromDate.Text = string.Empty;
        }


    }
}
