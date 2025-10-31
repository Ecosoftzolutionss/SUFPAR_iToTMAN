using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class PRODUCTION_CHILD_REPORT : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulatePartNoNameDropdown();
                btnSearch_Click(null, null); // Load all records initially
            }
        }

        private void PopulatePartNoNameDropdown()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT PART_NO, PART_NAME FROM MATERIAL_ISSUE WHERE WO_NO IS NOT NULL";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        ddlPartNoName.Items.Clear();
                        ddlPartNoName.Items.Add(new ListItem("Select Part No/Name", ""));
                        while (dr.Read())
                        {
                            string partNo = dr["PART_NO"].ToString();
                            string partName = dr["PART_NAME"].ToString();
                            ddlPartNoName.Items.Add(new ListItem($"{partNo} - {partName}", partNo));
                        }
                    }
                    con.Close();
                }
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string selectedPartNo = ddlPartNoName.SelectedValue; // Get selected Part No
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"
;WITH WO_BOM AS (
    SELECT
        B.INPART_NO AS PART_NO,
        W.WO_NO,
        W.Item_No AS FG_PART_NO,
        W.QuantitytoProduce,
        B.USAGE,
        W.QuantitytoProduce * CAST(B.USAGE AS DECIMAL(18,2)) AS REQUIRED_QTY
    FROM tbl_WorkOrder W
    INNER JOIN (
        SELECT DISTINCT FGINPART_NO, INPART_NO, USAGE
        FROM BOM
        WHERE INPART_NO IS NOT NULL
    ) B
        ON B.FGINPART_NO = W.Item_No
),
PROD_WO AS (
    SELECT
        B.INPART_NO AS PART_NO,
        WD.WO_NO,
        SUM(CAST(ISNULL(WD.PRODUCED_QTY, 0) AS DECIMAL(18,2)) * CAST(B.USAGE AS DECIMAL(18,2))) AS PRODUCED_QTY
    FROM WORKORDER_DETAILS WD
    INNER JOIN (
        SELECT DISTINCT FGINPART_NO, INPART_NO, USAGE
        FROM BOM
        WHERE INPART_NO IS NOT NULL
    ) B
        ON B.FGINPART_NO = WD.PART_NO
    GROUP BY B.INPART_NO, WD.WO_NO
),
REQ_AGG AS (
    SELECT
        PART_NO,
        SUM(REQUIRED_QTY) AS WORK_ORDER_QTY
    FROM WO_BOM
    GROUP BY PART_NO
),
PROD_AGG AS (
    SELECT
        PART_NO,
        SUM(PRODUCED_QTY) AS PRODUCED_QTY
    FROM PROD_WO
    GROUP BY PART_NO
),
REJ_AGG AS (
    SELECT
        SUBPART_NO AS PART_NO,
        SUM(CAST(ISNULL(REJECTED_QTY, 0) AS DECIMAL(18,2))) AS REJECTED_QTY
    FROM PRODUCTION_REJECT
    GROUP BY SUBPART_NO
),
MI_AGG AS (
    SELECT
        PART_NO,
        PART_NAME,
        SUM(CAST(ISNULL(ISSUED_QTY, 0) AS DECIMAL(18,2))) AS ISSUED_QTY
    FROM MATERIAL_ISSUE
    WHERE WO_NO IS NOT NULL
    GROUP BY PART_NO, PART_NAME
),
CHILD_PARTS AS (
    SELECT
        B.INPART_NO AS PART_NO,
        B.OUTPART_NO AS CHILD_PART_NO,
        B.OUTPART_NAME AS CHILD_PART_NAME,
        B.OUTPUT_USAGE AS OUTPUT_USAGE
    FROM BOM B
),
CHILD_ISSUE AS (
    SELECT
        CP.PART_NO,
        CP.CHILD_PART_NO,
        CP.CHILD_PART_NAME,
        CP.OUTPUT_USAGE,
        SUM(CAST(ISNULL(PI.ISSUED_QTY, 0) AS DECIMAL(18,2))) AS CHILD_ISSUED_QTY
    FROM CHILD_PARTS CP
    LEFT JOIN [PRODUCTION_ISSUE] PI
        ON CP.CHILD_PART_NO = PI.PART_NO
    GROUP BY CP.PART_NO, CP.CHILD_PART_NO, CP.CHILD_PART_NAME, CP.OUTPUT_USAGE
)
SELECT
    MI.PART_NO AS PART_ID,
    MI.PART_NAME AS PARTNAME,
    ISNULL(R.WORK_ORDER_QTY, 0) AS WORK_ORDER_QTY,
    ISNULL(P.PRODUCED_QTY, 0) AS PRODUCED_QTY,
    ISNULL(R.WORK_ORDER_QTY, 0) - ISNULL(P.PRODUCED_QTY, 0) AS AVAILABLE_QTY,
    ISNULL(MI.ISSUED_QTY, 0) AS ISSUED_QTY,
    0 AS USAGE_QTY,
    ISNULL(RJ_REJ.REJECTED_QTY, 0) AS REJECTED_QTY,
    ISNULL(MI.ISSUED_QTY, 0) - ISNULL(RJ_REJ.REJECTED_QTY, 0) AS ProductionAvailableQty,
    ISNULL(CHILD.CHILD_PART_NO, '') AS ChildPartNo,
    ISNULL(CHILD.CHILD_PART_NAME, '') AS ChildPartName,
    ISNULL(CHILD.CHILD_ISSUED_QTY, 0) AS ChildIssuedQty,
    ISNULL(CHILD.CHILD_ISSUED_QTY, 0) - ISNULL(RJ_CHILD.REJECTED_QTY, 0) AS ProductionchkdAvailableQty
FROM REQ_AGG R
INNER JOIN MI_AGG MI ON MI.PART_NO = R.PART_NO
LEFT JOIN PROD_AGG P ON P.PART_NO = R.PART_NO
LEFT JOIN REJ_AGG RJ_REJ ON RJ_REJ.PART_NO = R.PART_NO
LEFT JOIN CHILD_ISSUE CHILD ON CHILD.PART_NO = R.PART_NO
LEFT JOIN REJ_AGG RJ_CHILD ON RJ_CHILD.PART_NO = CHILD.CHILD_PART_NO

";
                // Add filter if Part No is selected
                if (!string.IsNullOrEmpty(selectedPartNo))
                {
                    query += " WHERE MI.PART_NO = @PartNo";
                }
                query += @"
ORDER BY MI.PART_NO;
";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(selectedPartNo))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", selectedPartNo);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        GridDetail.DataSource = dt;
                        GridDetail.DataBind();
                    }
                    else
                    {
                        dt.Rows.Add(dt.NewRow());
                        GridDetail.DataSource = dt;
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
            }
        }






        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlPartNoName.SelectedIndex = 0;
            GridDetail.DataSource = null;
            GridDetail.DataBind();
            lbalert.Text = "";
        }
    }
}