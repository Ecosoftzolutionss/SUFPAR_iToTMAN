using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace IERP
{
    public partial class WIP_Stock_Report : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
                Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
            {
                lbusername.Text = Session["Username"]?.ToString();
                BindPartDropdown();   // load PART_ID
                gvWIPStock.DataSource = null; // grid empty initially
                gvWIPStock.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadReport();   // load selected PART_ID data
        }

        // ================== DROPDOWN ==================
        private void BindPartDropdown()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    SELECT DISTINCT
                        S.PART_ID
                    FROM STOCK S
                    INNER JOIN PART_MASTER PM
                        ON S.PART_ID = PM.PART_NO
                    WHERE PM.type = 'RAW MATERIAL'
                    ORDER BY S.PART_ID";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                ddlPart.DataSource = cmd.ExecuteReader();
                ddlPart.DataTextField = "PART_ID";
                ddlPart.DataValueField = "PART_ID";
                ddlPart.DataBind();
            }

            ddlPart.Items.Insert(0,
                new System.Web.UI.WebControls.ListItem("-- Select Part ID --", ""));
        }

        // ================== GRID LOAD donedd ==================
        private void LoadReport()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
       SELECT
    PM.PART_NO,
    PM.PART_NAME,

    -- STOCK
    ISNULL(TRY_CAST(S.QTY AS DECIMAL(18,2)), 0) AS STOCK_QTY,

    -- CUTTING ISSUED
    ISNULL(SUM(
        CASE 
            WHEN WO.WO_Department = 'Cutting'
            THEN TRY_CAST(MI.ISSUED_QTY AS DECIMAL(18,2))
            ELSE 0
        END
    ), 0) AS CUTTING_QTY,

    -- PRODUCTION ISSUED
    ISNULL(SUM(
        CASE 
            WHEN WO.WO_Department = 'Production'
            THEN TRY_CAST(MI.ISSUED_QTY AS DECIMAL(18,2))
            ELSE 0
        END
    ), 0) AS PROD_QTY,

    0 AS FG_QTY

FROM PART_MASTER PM
INNER JOIN STOCK S
    ON S.PART_ID = PM.PART_NO
    AND PM.type = 'RAW MATERIAL'

LEFT JOIN MATERIAL_ISSUE MI
    ON MI.PART_NO = PM.PART_NO

LEFT JOIN tbl_WorkOrder WO
    ON WO.WO_NO = MI.WO_NO

WHERE
    (@PARTNO = '' OR PM.PART_NO = @PARTNO)

GROUP BY
    PM.PART_NO,
    PM.PART_NAME,
    S.QTY

ORDER BY
    PM.PART_NO;


        ";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PARTNO", ddlPart.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvWIPStock.DataSource = dt;
                gvWIPStock.DataBind();
            }
        }

    }
}
