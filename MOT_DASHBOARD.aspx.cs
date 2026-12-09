using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class MOT_DASHBOARD : System.Web.UI.Page
    {
        /* -----------------------------
           VIEWSTATE FILTER VARIABLES
        ------------------------------*/

        private string SelectedPartNo
        {
            get { return ViewState["SelectedPartNo"] != null ? ViewState["SelectedPartNo"].ToString() : ""; }
            set { ViewState["SelectedPartNo"] = value; }
        }
        //private string SelectedPeriod
        //{
        //    get { return ViewState["SelectedPeriod"] != null ? ViewState["SelectedPeriod"].ToString() : ""; }
        //    set { ViewState["SelectedPeriod"] = value; }
        //}

        private string SelectedPeriod
        {
            get { return ViewState["SelectedPeriod"] != null ? ViewState["SelectedPeriod"].ToString() : "M"; } // 🔥 default "M"
            set { ViewState["SelectedPeriod"] = value; }
        }
        //radio

        private string SelectedPurchaseMetric
        {
            get { return ViewState["SelectedPurchaseMetric"] != null ? ViewState["SelectedPurchaseMetric"].ToString() : "Qty"; } // default Qty
            set { ViewState["SelectedPurchaseMetric"] = value; }
        }
        protected void PurchaseMetric_Changed(object sender, EventArgs e)
        {
            SelectedPurchaseMetric = rdoPurchaseValue.Checked ? "Value" : "Qty";
            BindAllFiltered();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // default selection
                //SelectedPurchaseMetric = "Qty";
                //rdoPurchaseQty.Checked = true;
                //rdoPurchaseValue.Checked = false;
                SelectedPurchaseMetric = "Value";
                rdoPurchaseQty.Checked = false;
                rdoPurchaseValue.Checked = true;
                SelectedPeriod = "M";
                BindPartNos();

                // Make UI reflect the default SelectedPeriod on first load
                try
                {
                    if (ddlPeriod.Items.FindByValue(SelectedPeriod) != null)
                    {
                        ddlPeriod.SelectedValue = SelectedPeriod;
                    }
                }
                catch
                {
                    // ignore if item missing
                }

                BindAllFiltered();
            }
        }


        /* ----------------------------------
           MAIN FILTER REFRESH FUNCTION
        ------------------------------------*/
        //start
        private void BindAllFiltered()
        {
            BindKpis();
            //BindPurchaseGrid();
            BindDepartmentProductionChart(); // 👈 ADD THIS
            BindCustomerSalesChart();
        }

        /* ----------------------------------
          GET SQL DATE FILTER BY PERIOD
        ------------------------------------*/

        protected void ddlPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedPartNo = ddlPartNo.SelectedValue;
            BindAllFiltered();
        }

        protected void ddlPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedPeriod = ddlPeriod.SelectedValue;
            BindAllFiltered();
        }

        /* ----------------------------------
                BIND PART NO LIST
        ------------------------------------*/

        private void BindPartNos()
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT DISTINCT PART_NO
        FROM PART_MASTER
        WHERE ISNULL(PART_NO, '') <> ''
        ORDER BY PART_NO
    ";

            using (SqlConnection con = new SqlConnection(
                System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        dt.Load(dr);
                    }
                }
            }

            ddlPartNo.DataSource = dt;
            ddlPartNo.DataTextField = "PART_NO";
            ddlPartNo.DataValueField = "PART_NO";
            ddlPartNo.DataBind();

            // Default selection
            ddlPartNo.Items.Insert(0, new ListItem("Select Part No", ""));
        }





        //        private void BindKpis()
        //        {
        //            decimal totalStockQty = 0m;
        //            decimal fgPartStock = 0m;           // Not used currently, kept as per original
        //            decimal fgStockValue = 0m;          // Not used currently, kept as per original
        //            decimal totalStockValue = 0m;
        //            decimal totalPurchaseQty = 0m;
        //            decimal totalPurchaseValue = 0m;
        //            decimal totalSalesQty = 0m;         // ✅ NOT CHANGED
        //            decimal totalSalesValue = 0m;       // ✅ NOT CHANGED
        //            decimal inwardQty = 0m;
        //            decimal inwardValue = 0m;
        //            decimal issuedQty = 0m;
        //            decimal issuedValue = 0m;

        //            SelectedPartNo = ddlPartNo.SelectedValue ?? "";

        //            /* ================= STOCK QUERY (USING LATEST GRN RATE) ================= */
        //            string stockQuery = $@"
        //WITH StockAgg AS
        //(
        //    SELECT PART_ID,
        //           SUM(TRY_CAST(QTY AS DECIMAL(18,2))) AS StockQty
        //    FROM STOCK
        //    WHERE (@PartNo = '' OR PART_ID = @PartNo)
        //      AND {GetDateFilter("F_TIME_STAMP")}
        //    GROUP BY PART_ID
        //),
        //LatestGRN AS
        //(
        //    SELECT PART_NO,
        //           RATE,
        //           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
        //    FROM GOODS_RECEIPT_DETAILS 
        //    WHERE (GR_NO LIKE 'SUFGRN%' OR GR_NO LIKE 'SUFDCGRN%')
        //),
        //SubFgRate AS
        //(
        //    SELECT
        //        B.FGINPART_NO,
        //        SUM(
        //            TRY_CONVERT(decimal(18,4), LG.RATE) * TRY_CONVERT(decimal(18,4), B.USAGE)
        //        ) AS TotalInpartRate
        //    FROM BOM B
        //    LEFT JOIN LatestGRN LG ON B.INPART_NO = LG.PART_NO AND LG.RN = 1
        //    GROUP BY B.FGINPART_NO
        //)
        //SELECT
        //    ISNULL(SUM(SA.StockQty), 0) AS TotalStockQty,

        //    /* Total Stock Value */
        //    ISNULL(SUM(
        //        CASE
        //            WHEN PM.TYPE = 'SUB-FG' 
        //                THEN SA.StockQty * ISNULL(SFR.TotalInpartRate, 0)
        //            WHEN PM.TYPE = 'FINISHED GOODS' 
        //                THEN SA.StockQty * ISNULL(TRY_CONVERT(decimal(18,4), PM.BASIC), 0)
        //            ELSE SA.StockQty * ISNULL(LG.RATE, 0)
        //        END
        //    ), 0) AS TotalStockValue,

        //    /* FG Stock Qty & Value - FIXED */
        //    ISNULL(SUM(CASE WHEN PM.TYPE = 'FINISHED GOODS' 
        //                    THEN SA.StockQty ELSE 0 END), 0) AS FGStockQty,

        //    ISNULL(SUM(CASE WHEN PM.TYPE = 'FINISHED GOODS' 
        //                    THEN SA.StockQty * ISNULL(TRY_CONVERT(decimal(18,4), PM.BASIC), 0) 
        //                    ELSE 0 END), 0) AS FGStockValue

        //FROM StockAgg SA
        //LEFT JOIN PART_MASTER PM ON SA.PART_ID = PM.PART_NO
        //LEFT JOIN LatestGRN LG ON SA.PART_ID = LG.PART_NO AND LG.RN = 1
        //LEFT JOIN SubFgRate SFR ON SA.PART_ID = SFR.FGINPART_NO
        //";

        //            /* ================= INWARD ================= */
        //            string inwardQuery = $@"
        //SELECT
        //    ISNULL(SUM(TRY_CONVERT(decimal(18,2), ACTUAL_QTY)), 0) AS InwardQty,
        //    ISNULL(SUM(TOTAL_AMT), 0) AS InwardValue
        //FROM GOODS_RECEIPT_DETAILS
        //WHERE {GetDateFilter("TIMESTAMP")}
        //  AND (@PartNo = '' OR PART_NO = @PartNo)
        //  AND ISNULL(PO_NO, '') <> ''";

        //            /* ================= ISSUED (USING LATEST GRN RATE) ================= */
        //            string issuedQuery = $@"
        //WITH LatestGRN AS
        //(
        //    SELECT PART_NO,
        //           RATE,
        //           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
        //    FROM GOODS_RECEIPT_DETAILS 
        //    WHERE (GR_NO LIKE 'SUFGRN%' OR GR_NO LIKE 'SUFDCGRN%')
        //)
        //SELECT
        //    ISNULL(SUM(TRY_CAST(MI.ISSUED_QTY AS DECIMAL(18,2))), 0) AS IssuedQty,
        //    ISNULL(SUM(TRY_CAST(MI.ISSUED_QTY AS DECIMAL(18,2)) * ISNULL(LG.RATE, 0)), 0) AS IssuedValue
        //FROM MATERIAL_ISSUE MI
        //LEFT JOIN LatestGRN LG ON MI.PART_NO = LG.PART_NO AND LG.RN = 1
        //WHERE {GetDateFilter("MI.TIME_STAMP")}
        //  AND (@PartNo = '' OR MI.PART_NO = @PartNo)";

        //            using (SqlConnection con = new SqlConnection(
        //                ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //            {
        //                con.Open();

        //                /* ---------- STOCK ---------- */
        //                using (SqlCommand cmd = new SqlCommand(stockQuery, con))
        //                {
        //                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
        //                    using (SqlDataReader dr = cmd.ExecuteReader())
        //                    {
        //                        if (dr.Read())
        //                        {
        //                            totalStockQty = dr["TotalStockQty"] != DBNull.Value ? Convert.ToDecimal(dr["TotalStockQty"]) : 0m;
        //                            totalStockValue = dr["TotalStockValue"] != DBNull.Value ? Convert.ToDecimal(dr["TotalStockValue"]) : 0m;
        //                            // FG values are now available if you want to use them later
        //                            // decimal fgStockQty = dr["FGStockQty"] != DBNull.Value ? Convert.ToDecimal(dr["FGStockQty"]) : 0m;
        //                            // fgStockValue = dr["FGStockValue"] != DBNull.Value ? Convert.ToDecimal(dr["FGStockValue"]) : 0m;
        //                        }
        //                    }
        //                }

        //                /* ---------- PURCHASE QTY ---------- */
        //                using (SqlCommand cmd = new SqlCommand(@"
        //            SELECT ISNULL(SUM(TRY_CONVERT(decimal(18,2), ACTUAL_QTY)), 0)
        //            FROM GOODS_RECEIPT_DETAILS
        //            WHERE ISNULL(PO_NO, '') <> ''
        //              AND (@PartNo = '' OR PART_NO = @PartNo)
        //              AND " + GetDateFilter("TIMESTAMP"), con))
        //                {
        //                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
        //                    totalPurchaseQty = Convert.ToDecimal(cmd.ExecuteScalar());
        //                }

        //                /* ---------- PURCHASE VALUE ---------- */
        //                using (SqlCommand cmd = new SqlCommand(@"
        //            SELECT ISNULL(SUM(TOTAL_AMT), 0)
        //            FROM GOODS_RECEIPT_DETAILS
        //            WHERE ISNULL(PO_NO, '') <> ''
        //              AND (@PartNo = '' OR PART_NO = @PartNo)
        //              AND " + GetDateFilter("TIMESTAMP"), con))
        //                {
        //                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
        //                    totalPurchaseValue = Convert.ToDecimal(cmd.ExecuteScalar());
        //                }

        //                /* ---------- SALES (UNCHANGED) ---------- */
        //                using (SqlConnection con7 = new SqlConnection(
        //                    ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
        //                {
        //                    con7.Open();

        //                    using (SqlCommand cmd = new SqlCommand(@"
        //                SELECT SUM(CAST(REPLACE(QTY, ',', '') AS DECIMAL(18,2)))
        //                FROM MULTI_PART_DETAILS
        //                WHERE (@PartNo = '' OR PART_NO = @PartNo)
        //                  AND " + GetDateFilter("INVOICE_DATE"), con7))
        //                    {
        //                        cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
        //                        object res = cmd.ExecuteScalar();
        //                        totalSalesQty = res != DBNull.Value ? Convert.ToDecimal(res) : 0m;
        //                    }

        //                    using (SqlCommand cmd = new SqlCommand(@"
        //                SELECT SUM(
        //                    CASE WHEN ISNUMERIC(REPLACE(TOTAL_PRICE, ',', '')) = 1
        //                         THEN CAST(REPLACE(TOTAL_PRICE, ',', '') AS DECIMAL(18,2))
        //                         ELSE 0 END)
        //                FROM MULTI_PART_DETAILS
        //                WHERE (@PartNo = '' OR PART_NO = @PartNo)
        //                  AND " + GetDateFilter("INVOICE_DATE"), con7))
        //                    {
        //                        cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
        //                        object res = cmd.ExecuteScalar();
        //                        totalSalesValue = res != DBNull.Value ? Convert.ToDecimal(res) : 0m;
        //                    }
        //                }

        //                /* ---------- INWARD ---------- */
        //                using (SqlCommand cmd = new SqlCommand(inwardQuery, con))
        //                {
        //                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
        //                    using (SqlDataReader dr = cmd.ExecuteReader())
        //                    {
        //                        if (dr.Read())
        //                        {
        //                            inwardQty = Convert.ToDecimal(dr["InwardQty"]);
        //                            inwardValue = Convert.ToDecimal(dr["InwardValue"]);
        //                        }
        //                    }
        //                }

        //                /* ---------- ISSUED ---------- */
        //                using (SqlCommand cmd = new SqlCommand(issuedQuery, con))
        //                {
        //                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
        //                    using (SqlDataReader dr = cmd.ExecuteReader())
        //                    {
        //                        if (dr.Read())
        //                        {
        //                            issuedQty = Convert.ToDecimal(dr["IssuedQty"]);
        //                            issuedValue = Convert.ToDecimal(dr["IssuedValue"]);
        //                        }
        //                    }
        //                }
        //            }

        //            /* ---------- DISPLAY ---------- */
        //            CultureInfo india = new CultureInfo("en-IN");

        //            if (SelectedPurchaseMetric == "Value")
        //            {
        //                lblTotalStock.Text = totalStockValue.ToString("C2", india);
        //                lblTotalPurchase.Text = totalPurchaseValue.ToString("C2", india);
        //                lblTotalSales.Text = totalSalesValue.ToString("C2", india);
        //                litInwardCount.Text = inwardValue.ToString("C2", india);
        //                litIssuedCount.Text = issuedValue.ToString("C2", india);
        //            }
        //            else
        //            {
        //                lblTotalStock.Text = totalStockQty.ToString("N2", india);
        //                lblTotalPurchase.Text = totalPurchaseQty.ToString("N2", india);
        //                lblTotalSales.Text = totalSalesQty.ToString("N2", india);
        //                litInwardCount.Text = inwardQty.ToString("N2", india);
        //                litIssuedCount.Text = issuedQty.ToString("N2", india);
        //            }
        //        }






        //        private void BindDepartmentProductionChart()
        //        {
        //            DataTable dt = new DataTable();

        //            string metricFlag = SelectedPurchaseMetric == "Value" ? "Value" : "Qty";

        //            string query = $@"

        //WITH LatestGRN AS
        //(
        //    SELECT PART_NO,
        //           TRY_CAST(RATE AS DECIMAL(18,2)) AS RATE,
        //           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
        //    FROM GOODS_RECEIPT_DETAILS
        //),

        //SubFgRate AS
        //(
        //    SELECT 
        //        B.FGINPART_NO,
        //        SUM(
        //            TRY_CONVERT(decimal(18,4), LG.RATE)
        //            *
        //            TRY_CONVERT(decimal(18,4), B.USAGE)
        //        ) AS TotalInpartRate
        //    FROM BOM B
        //    LEFT JOIN LatestGRN LG
        //        ON B.INPART_NO = LG.PART_NO 
        //        AND LG.RN = 1
        //    GROUP BY B.FGINPART_NO
        //)

        //SELECT Department,
        //       SUM(MetricValue) AS MetricValue
        //FROM
        //(

        //    /* ================= FINISHED GOODS ================= */
        //    SELECT
        //        'FINISHED GOODS' AS Department,
        //        CASE 
        //            WHEN @Metric = 'Value' THEN
        //                TRY_CAST(ST.QTY AS DECIMAL(18,2)) *
        //                TRY_CAST(ISNULL(PM.BASIC,0) AS DECIMAL(18,2))
        //            ELSE TRY_CAST(ST.QTY AS DECIMAL(18,2))
        //        END AS MetricValue
        //    FROM STOCK ST
        //    INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
        //    WHERE PM.TYPE = 'FINISHED GOODS'
        //      AND (@PartNo = '' OR PM.PART_NO = @PartNo)
        //      AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
        //      AND {GetDateFilter("ST.F_TIME_STAMP")}

        //    UNION ALL

        //    /* ================= STORE ================= */
        //    SELECT
        //        'STORE' AS Department,
        //        CASE 
        //            WHEN @Metric = 'Value' THEN
        //                CASE 
        //                    WHEN PM.TYPE = 'SUB-FG'
        //                        THEN TRY_CAST(ST.QTY AS DECIMAL(18,2)) * ISNULL(SFR.TotalInpartRate,0)
        //                    ELSE TRY_CAST(ST.QTY AS DECIMAL(18,2)) * ISNULL(LG.RATE,0)
        //                END
        //            ELSE TRY_CAST(ST.QTY AS DECIMAL(18,2))
        //        END AS MetricValue
        //    FROM STOCK ST
        //    INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
        //    LEFT JOIN LatestGRN LG 
        //        ON ST.PART_ID = LG.PART_NO AND LG.RN = 1
        //    LEFT JOIN SubFgRate SFR 
        //        ON ST.PART_ID = SFR.FGINPART_NO
        //    WHERE PM.TYPE <> 'FINISHED GOODS'
        //      AND (@PartNo = '' OR PM.PART_NO = @PartNo)
        //      AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
        //      AND {GetDateFilter("ST.F_TIME_STAMP")}

        //    UNION ALL

        //    /* ================= CUTTING (UPDATED) ================= */
        //    SELECT
        //        'CUTTING' AS Department,
        //        CASE 
        //            WHEN @Metric = 'Value' THEN
        //                (
        //                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //                    - (
        //                        ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //                    )
        //                )
        //                *
        //                CASE 
        //                    WHEN PM.TYPE = 'SUB-FG' THEN ISNULL(SFR.TotalInpartRate, 0)
        //                    ELSE TRY_CAST(ISNULL(LG.RATE, 0) AS DECIMAL(18,2))
        //                END
        //            ELSE
        //                (
        //                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //                    - (
        //                        ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //                    )
        //                )
        //        END AS MetricValue
        //    FROM tbl_WorkOrder WO
        //    LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
        //    INNER JOIN PART_MASTER PM ON WO.Item_No = PM.PART_NO
        //    LEFT JOIN SubFgRate SFR ON WO.Item_No = SFR.FGINPART_NO
        //    LEFT JOIN LatestGRN LG 
        //        ON WO.Item_No = LG.PART_NO AND LG.RN = 1
        //    WHERE (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
        //      AND WO.WO_Department = 'CUTTING'
        //      AND (@PartNo = '' OR WO.Item_No = @PartNo)
        //      AND {GetDateFilter("WO.TimeStamp")}
        //      AND (
        //            ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //            - (
        //                ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //            )
        //          ) > 0

        //    UNION ALL

        //    /* ================= STITCHING (UPDATED) ================= */
        //    SELECT
        //        'STITCHING' AS Department,
        //        CASE 
        //            WHEN @Metric = 'Value' THEN
        //                (
        //                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0)
        //                    - (
        //                        ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
        //                    )
        //                )
        //                * TRY_CAST(ISNULL(PM.BASIC, 0) AS DECIMAL(18,4))
        //            ELSE
        //                (
        //                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0)
        //                    - (
        //                        ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
        //                    )
        //                )
        //        END AS MetricValue
        //    FROM tbl_WorkOrder WO
        //    LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
        //    INNER JOIN PART_MASTER PM ON WO.Item_No = PM.PART_NO
        //    WHERE (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
        //      AND WO.WO_Department = 'STITCHING'
        //      AND (@PartNo = '' OR WO.Item_No = @PartNo)
        //      AND {GetDateFilter("WO.TimeStamp")}
        //      AND (
        //            ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0)
        //            - (
        //                ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
        //            )
        //          ) > 0

        //) X
        //GROUP BY Department
        //HAVING SUM(MetricValue) > 0
        //ORDER BY Department
        //";

        //            using (SqlConnection con = new SqlConnection(
        //                ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //            {
        //                using (SqlCommand cmd = new SqlCommand(query, con))
        //                {
        //                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo ?? "");
        //                    cmd.Parameters.AddWithValue("@Metric", metricFlag);

        //                    con.Open();

        //                    using (SqlDataReader dr = cmd.ExecuteReader())
        //                    {
        //                        dt.Load(dr);
        //                    }
        //                }
        //            }

        //            StringBuilder labels = new StringBuilder("[");
        //            StringBuilder values = new StringBuilder("[");

        //            for (int i = 0; i < dt.Rows.Count; i++)
        //            {
        //                labels.Append($"'{dt.Rows[i]["Department"]}'");
        //                values.Append(Convert.ToDecimal(dt.Rows[i]["MetricValue"])
        //                    .ToString(CultureInfo.InvariantCulture));

        //                if (i < dt.Rows.Count - 1)
        //                {
        //                    labels.Append(",");
        //                    values.Append(",");
        //                }
        //            }

        //            labels.Append("]");
        //            values.Append("]");

        //            string script = $@"
        //window.deptChartData = {{
        //    labels: {labels},
        //    values: {values},
        //    metric: '{metricFlag}'
        //}};";

        //            ClientScript.RegisterStartupScript(this.GetType(), "deptChartData", script, true);
        //        }

        private void BindKpis()
        {
            decimal totalStockQty = 0m;
            decimal fgPartStock = 0m;
            decimal fgStockValue = 0m;
            decimal totalStockValue = 0m;

            decimal wipPendingValue = 0m;      // WIP VALUE
            decimal wipPendingQty = 0m;        // 👈 NEW WIP QTY

            decimal totalStockWithWipValue = 0m;
            decimal totalStockWithWipQty = 0m; // 👈 NEW COMBINED QTY

            decimal totalPurchaseQty = 0m;
            decimal totalPurchaseValue = 0m;
            decimal totalSalesQty = 0m;
            decimal totalSalesValue = 0m;
            decimal inwardQty = 0m;
            decimal inwardValue = 0m;
            decimal issuedQty = 0m;
            decimal issuedValue = 0m;

            SelectedPartNo = ddlPartNo.SelectedValue ?? "";

            /* ================= STOCK QUERY (USING LATEST GRN RATE) ================= */
            string stockQuery = $@"
WITH StockAgg AS
(
    SELECT PART_ID,
           SUM(TRY_CAST(QTY AS DECIMAL(18,2))) AS StockQty
    FROM STOCK
    WHERE (@PartNo = '' OR PART_ID = @PartNo)
      AND {GetYearFilter("F_TIME_STAMP")}
    GROUP BY PART_ID
),
LatestGRN AS
(
    SELECT PART_NO,
           RATE,
           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
    FROM GOODS_RECEIPT_DETAILS 
    WHERE (GR_NO LIKE 'SUFGRN%' OR GR_NO LIKE 'SUFDCGRN%')
),
SubFgRate AS
(
    SELECT
        B.FGINPART_NO,
        SUM(
            TRY_CONVERT(decimal(18,4), LG.RATE) * TRY_CONVERT(decimal(18,4), B.USAGE)
        ) AS TotalInpartRate
    FROM BOM B
    LEFT JOIN LatestGRN LG ON B.INPART_NO = LG.PART_NO AND LG.RN = 1
    GROUP BY B.FGINPART_NO
)
SELECT
    ISNULL(SUM(SA.StockQty), 0) AS TotalStockQty,

    ISNULL(SUM(
        CASE
            WHEN PM.TYPE = 'SUB-FG' 
                THEN SA.StockQty * ISNULL(SFR.TotalInpartRate, 0)
            WHEN PM.TYPE = 'FINISHED GOODS' 
                THEN SA.StockQty * ISNULL(TRY_CONVERT(decimal(18,4), PM.BASIC), 0)
            ELSE SA.StockQty * ISNULL(LG.RATE, 0)
        END
    ), 0) AS TotalStockValue,

    ISNULL(SUM(CASE WHEN PM.TYPE = 'FINISHED GOODS' 
                    THEN SA.StockQty ELSE 0 END), 0) AS FGStockQty,

    ISNULL(SUM(CASE WHEN PM.TYPE = 'FINISHED GOODS' 
                    THEN SA.StockQty * ISNULL(TRY_CONVERT(decimal(18,4), PM.BASIC), 0) 
                    ELSE 0 END), 0) AS FGStockValue

FROM StockAgg SA
LEFT JOIN PART_MASTER PM ON SA.PART_ID = PM.PART_NO
LEFT JOIN LatestGRN LG ON SA.PART_ID = LG.PART_NO AND LG.RN = 1
LEFT JOIN SubFgRate SFR ON SA.PART_ID = SFR.FGINPART_NO
";

            /* ================= WIP PENDING QUERY ================= */
            string wipPendingQuery = $@"
WITH LatestGRN AS
(
    SELECT PART_NO,
           RATE,
           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
    FROM GOODS_RECEIPT_DETAILS 
    WHERE (GR_NO LIKE 'SUFGRN%' OR GR_NO LIKE 'SUFDCGRN%')
),
SubFgRate AS
(
    SELECT
        B.FGINPART_NO,
        SUM(
            TRY_CONVERT(decimal(18,4), LG.RATE) * TRY_CONVERT(decimal(18,4), B.USAGE)
        ) AS TotalInpartRate
    FROM BOM B
    LEFT JOIN LatestGRN LG ON B.INPART_NO = LG.PART_NO AND LG.RN = 1
    GROUP BY B.FGINPART_NO
)
SELECT

    /* 👇 WIP QTY */
    ISNULL(SUM(
        (
            ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0) 
            - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
        )
    ), 0) AS WIPPendingQty,

    /* 👇 WIP VALUE */
    ISNULL(SUM(
        CASE
            WHEN WO.WO_Department = 'CUTTING' THEN
                (
                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0) 
                    - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
                ) 
                * CASE
                    WHEN PM.TYPE = 'SUB-FG' THEN ISNULL(SFR.TotalInpartRate, 0)
                    ELSE TRY_CAST(ISNULL(LG.RATE, 0) AS DECIMAL(18,2))
                  END

            WHEN WO.WO_Department = 'STITCHING' THEN
                (
                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0) 
                    - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
                ) 
                * TRY_CAST(ISNULL(PM.BASIC, 0) AS DECIMAL(18,4))

            ELSE 0
        END
    ), 0) AS WIPPendingValue

FROM tbl_WorkOrder WO
LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
INNER JOIN PART_MASTER PM ON WO.Item_No = PM.PART_NO
LEFT JOIN SubFgRate SFR ON WO.Item_No = SFR.FGINPART_NO
LEFT JOIN LatestGRN LG ON WO.Item_No = LG.PART_NO AND LG.RN = 1

WHERE (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
  AND (WO.WO_Department = 'CUTTING' OR WO.WO_Department = 'STITCHING')
  AND (@PartNo = '' OR WO.Item_No = @PartNo)
  AND {GetYearFilter("WO.TimeStamp")}
  AND (
        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0) 
        - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
      ) > 0
";

            /* ================= INWARD ================= */
            string inwardQuery = $@"
SELECT
    ISNULL(SUM(TRY_CONVERT(decimal(18,2), ACTUAL_QTY)), 0) AS InwardQty,
    ISNULL(SUM(TOTAL_AMT), 0) AS InwardValue
FROM GOODS_RECEIPT_DETAILS
WHERE {GetDateFilter("TIMESTAMP")}
  AND (@PartNo = '' OR PART_NO = @PartNo)
  AND ISNULL(PO_NO, '') <> ''";

            /* ================= ISSUED ================= */
            string issuedQuery = $@"
WITH LatestGRN AS
(
    SELECT PART_NO,
           RATE,
           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
    FROM GOODS_RECEIPT_DETAILS 
    WHERE (GR_NO LIKE 'SUFGRN%' OR GR_NO LIKE 'SUFDCGRN%')
)
SELECT
    ISNULL(SUM(TRY_CAST(MI.ISSUED_QTY AS DECIMAL(18,2))), 0) AS IssuedQty,
    ISNULL(SUM(TRY_CAST(MI.ISSUED_QTY AS DECIMAL(18,2)) * ISNULL(LG.RATE, 0)), 0) AS IssuedValue
FROM MATERIAL_ISSUE MI
LEFT JOIN LatestGRN LG ON MI.PART_NO = LG.PART_NO AND LG.RN = 1
WHERE {GetDateFilter("MI.TIME_STAMP")}
  AND (@PartNo = '' OR MI.PART_NO = @PartNo)";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                con.Open();

                /* ---------- STOCK ---------- */
                using (SqlCommand cmd = new SqlCommand(stockQuery, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            totalStockQty = dr["TotalStockQty"] != DBNull.Value
                                ? Convert.ToDecimal(dr["TotalStockQty"])
                                : 0m;

                            totalStockValue = dr["TotalStockValue"] != DBNull.Value
                                ? Convert.ToDecimal(dr["TotalStockValue"])
                                : 0m;
                        }
                    }
                }

                /* ---------- WIP ---------- */
                using (SqlCommand cmd = new SqlCommand(wipPendingQuery, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            wipPendingQty = dr["WIPPendingQty"] != DBNull.Value
                                ? Convert.ToDecimal(dr["WIPPendingQty"])
                                : 0m;

                            wipPendingValue = dr["WIPPendingValue"] != DBNull.Value
                                ? Convert.ToDecimal(dr["WIPPendingValue"])
                                : 0m;
                        }
                    }
                }

                // 👇 COMBINED TOTALS
                totalStockWithWipQty = totalStockQty + wipPendingQty;
                totalStockWithWipValue = totalStockValue + wipPendingValue;

                /* ---------- PURCHASE QTY ---------- */
                using (SqlCommand cmd = new SqlCommand(@"
        SELECT ISNULL(SUM(TRY_CONVERT(decimal(18,2), ACTUAL_QTY)), 0)
        FROM GOODS_RECEIPT_DETAILS
        WHERE ISNULL(PO_NO, '') <> ''
          AND (@PartNo = '' OR PART_NO = @PartNo)
          AND " + GetDateFilter("TIMESTAMP"), con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
                    totalPurchaseQty = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                /* ---------- PURCHASE VALUE ---------- */
                using (SqlCommand cmd = new SqlCommand(@"
        SELECT ISNULL(SUM(TOTAL_AMT), 0)
        FROM GOODS_RECEIPT_DETAILS
        WHERE ISNULL(PO_NO, '') <> ''
          AND (@PartNo = '' OR PART_NO = @PartNo)
          AND " + GetDateFilter("TIMESTAMP"), con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);
                    totalPurchaseValue = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                /* ---------- SALES ---------- */
                using (SqlConnection con7 = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
                {
                    con7.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
            SELECT SUM(CAST(REPLACE(QTY, ',', '') AS DECIMAL(18,2)))
            FROM MULTI_PART_DETAILS
            WHERE (@PartNo = '' OR PART_NO = @PartNo)
              AND " + GetDateFilter("INVOICE_DATE"), con7))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);

                        object res = cmd.ExecuteScalar();

                        totalSalesQty = res != DBNull.Value
                            ? Convert.ToDecimal(res)
                            : 0m;
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
            SELECT SUM(
                CASE WHEN ISNUMERIC(REPLACE(TOTAL_PRICE, ',', '')) = 1
                     THEN CAST(REPLACE(TOTAL_PRICE, ',', '') AS DECIMAL(18,2))
                     ELSE 0 END)
            FROM MULTI_PART_DETAILS
            WHERE (@PartNo = '' OR PART_NO = @PartNo)
              AND " + GetDateFilter("INVOICE_DATE"), con7))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);

                        object res = cmd.ExecuteScalar();

                        totalSalesValue = res != DBNull.Value
                            ? Convert.ToDecimal(res)
                            : 0m;
                    }
                }

                /* ---------- INWARD ---------- */
                using (SqlCommand cmd = new SqlCommand(inwardQuery, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            inwardQty = Convert.ToDecimal(dr["InwardQty"]);
                            inwardValue = Convert.ToDecimal(dr["InwardValue"]);
                        }
                    }
                }

                /* ---------- ISSUED ---------- */
                using (SqlCommand cmd = new SqlCommand(issuedQuery, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            issuedQty = Convert.ToDecimal(dr["IssuedQty"]);
                            issuedValue = Convert.ToDecimal(dr["IssuedValue"]);
                        }
                    }
                }
            }

            /* ---------- DISPLAY ---------- */
            CultureInfo india = new CultureInfo("en-IN");

            if (SelectedPurchaseMetric == "Value")
            {
                lblTotalStock.Text = totalStockWithWipValue.ToString("C2", india);
                lblTotalPurchase.Text = totalPurchaseValue.ToString("C2", india);
                lblTotalSales.Text = totalSalesValue.ToString("C2", india);
                litInwardCount.Text = inwardValue.ToString("C2", india);
                litIssuedCount.Text = issuedValue.ToString("C2", india);
            }
            else
            {
                // 👇 NOW STOCK QTY + WIP QTY BOTH COMING
                lblTotalStock.Text = totalStockWithWipQty.ToString("N2", india);

                lblTotalPurchase.Text = totalPurchaseQty.ToString("N2", india);
                lblTotalSales.Text = totalSalesQty.ToString("N2", india);
                litInwardCount.Text = inwardQty.ToString("N2", india);
                litIssuedCount.Text = issuedQty.ToString("N2", india);
            }
        }
        private void BindDepartmentProductionChart()
        {
            DataTable dt = new DataTable();
            string metricFlag = SelectedPurchaseMetric == "Value" ? "Value" : "Qty";

            string query = $@"
WITH LatestGRN AS
(
    SELECT PART_NO,
           TRY_CAST(RATE AS DECIMAL(18,2)) AS RATE,
           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
    FROM GOODS_RECEIPT_DETAILS 
    WHERE (GR_NO LIKE 'SUFGRN%' OR GR_NO LIKE 'SUFDCGRN%')
),
SubFgRate AS
(
    SELECT
        B.FGINPART_NO,
        SUM(
            TRY_CONVERT(decimal(18,4), LG.RATE) * TRY_CONVERT(decimal(18,4), B.USAGE)
        ) AS TotalInpartRate
    FROM BOM B
    LEFT JOIN LatestGRN LG 
        ON B.INPART_NO = LG.PART_NO AND LG.RN = 1
    GROUP BY B.FGINPART_NO
)
SELECT 
    Department,
    SUM(MetricValue) AS MetricValue
FROM
(
    /* ================= FINISHED GOODS ================= */
    SELECT
        'FINISHED GOODS' AS Department,
        CASE
            WHEN @Metric = 'Value' THEN
                TRY_CAST(ST.QTY AS DECIMAL(18,2)) * 
                TRY_CAST(ISNULL(PM.BASIC, 0) AS DECIMAL(18,2))
            ELSE 
                TRY_CAST(ST.QTY AS DECIMAL(18,2))
        END AS MetricValue
    FROM STOCK ST
    INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
    WHERE PM.TYPE = 'FINISHED GOODS'
      AND (@PartNo = '' OR PM.PART_NO = @PartNo)
      AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
      AND {GetYearFilter("ST.F_TIME_STAMP")}

    UNION ALL

    /* ================= STORE ================= */
    SELECT
        'STORE' AS Department,
        CASE
            WHEN @Metric = 'Value' THEN
                CASE
                    WHEN PM.TYPE = 'SUB-FG' 
                        THEN TRY_CAST(ST.QTY AS DECIMAL(18,2)) * ISNULL(SFR.TotalInpartRate, 0)
                    ELSE 
                        TRY_CAST(ST.QTY AS DECIMAL(18,2)) * ISNULL(LG.RATE, 0)
                END
            ELSE 
                TRY_CAST(ST.QTY AS DECIMAL(18,2))
        END AS MetricValue
    FROM STOCK ST
    INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
    LEFT JOIN LatestGRN LG ON ST.PART_ID = LG.PART_NO AND LG.RN = 1
    LEFT JOIN SubFgRate SFR ON ST.PART_ID = SFR.FGINPART_NO
    WHERE PM.TYPE <> 'FINISHED GOODS'
      AND (@PartNo = '' OR PM.PART_NO = @PartNo)
      AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
      AND {GetYearFilter("ST.F_TIME_STAMP")}

    UNION ALL

    /* ================= CUTTING (UPDATED) ================= */
    SELECT
        'CUTTING' AS Department,
        CASE
            WHEN @Metric = 'Value' THEN
                (
                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0) 
                    - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
                ) 
                * CASE
                    WHEN PM.TYPE = 'SUB-FG' THEN ISNULL(SFR.TotalInpartRate, 0)
                    ELSE TRY_CAST(ISNULL(LG.RATE, 0) AS DECIMAL(18,2))
                  END
            ELSE
                (
                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0) 
                    - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
                )
        END AS MetricValue
    FROM tbl_WorkOrder WO
    LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
    INNER JOIN PART_MASTER PM ON WO.Item_No = PM.PART_NO
    LEFT JOIN SubFgRate SFR ON WO.Item_No = SFR.FGINPART_NO
    LEFT JOIN LatestGRN LG ON WO.Item_No = LG.PART_NO AND LG.RN = 1
    WHERE (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
      AND WO.WO_Department = 'CUTTING'
      AND (@PartNo = '' OR WO.Item_No = @PartNo)
      AND {GetYearFilter("WO.TimeStamp")}
      AND (
            ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0) 
            - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
          ) > 0

    UNION ALL

    /* ================= STITCHING (UPDATED) ================= */
    SELECT
        'STITCHING' AS Department,
        CASE
            WHEN @Metric = 'Value' THEN
                (
                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0) 
                    - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
                ) 
                * TRY_CAST(ISNULL(PM.BASIC, 0) AS DECIMAL(18,4))
            ELSE
                (
                    ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0) 
                    - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
                )
        END AS MetricValue
    FROM tbl_WorkOrder WO
    LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
    INNER JOIN PART_MASTER PM ON WO.Item_No = PM.PART_NO
    WHERE (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
      AND WO.WO_Department = 'STITCHING'
      AND (@PartNo = '' OR WO.Item_No = @PartNo)
      AND {GetYearFilter("WO.TimeStamp")}
      AND (
            ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,4)), 0) 
            - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,4)), 0)
          ) > 0
) X
GROUP BY Department
HAVING SUM(MetricValue) > 0
ORDER BY Department
";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo ?? "");
                    cmd.Parameters.AddWithValue("@Metric", metricFlag);
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        dt.Load(dr);
                    }
                }
            }

            /* ---------- Build Chart Data ---------- */
            StringBuilder labels = new StringBuilder("[");
            StringBuilder values = new StringBuilder("[");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                labels.Append($"'{dt.Rows[i]["Department"]}'");
                values.Append(Convert.ToDecimal(dt.Rows[i]["MetricValue"])
                                .ToString(CultureInfo.InvariantCulture));

                if (i < dt.Rows.Count - 1)
                {
                    labels.Append(",");
                    values.Append(",");
                }
            }

            labels.Append("]");
            values.Append("]");

            string script = $@"
window.deptChartData = {{
    labels: {labels},
    values: {values},
    metric: '{metricFlag}'
}};";

            ClientScript.RegisterStartupScript(this.GetType(), "deptChartData", script, true);
        }










        /* ----------------------------------
              BIND CUSTOMER SALES CHART done 
        ------------------------------------*/
        private void BindCustomerSalesChart()
        {
            DataTable dt = new DataTable();

            // Build SQL depending on selected metric (Qty or Value)
            string metricColumnSql;
            if (SelectedPurchaseMetric == "Value")
            {
                // Use TOTAL_PRICE (convert to numeric safely)
                //metricColumnSql = "SUM(TRY_CONVERT(DECIMAL(18,2), MPD.TOTAL_PRICE)) AS MetricValue";
                metricColumnSql = "SUM(TRY_CAST(MPD.TOTAL_PRICE AS DECIMAL(18,2))\r\n) AS MetricValue";
                //
            }
            else
            {
                // Use QTY: remove commas then convert
                metricColumnSql = "SUM(CAST(REPLACE(MPD.QTY, ',', '') AS DECIMAL(18,2))) AS MetricValue";
            }

            // Note: date filter not applied (keeps original behaviour)
            //        string query = $@"
            //    SELECT 
            //        I.COMP_NAME AS Customer,
            //        {metricColumnSql}
            //    FROM MULTI_PART_DETAILS MPD
            //    INNER JOIN INVOICE I ON MPD.INVOICE_NO = I.INVOICE_NO
            //    WHERE (@PartNo = '' OR MPD.PART_NO = @PartNo)
            //    GROUP BY I.COMP_NAME
            //    ORDER BY I.COMP_NAME
            //";
            string query = $@"
    SELECT 
        I.COMP_NAME AS Customer,
        {metricColumnSql}
    FROM MULTI_PART_DETAILS MPD
    INNER JOIN INVOICE I ON MPD.INVOICE_NO = I.S_INVOICE_NO AND MPD.INVOICE_DATE = I.INVOICE_DATE
    WHERE (@PartNo = '' OR MPD.PART_NO = @PartNo)
      AND {GetDateFilter("MPD.INVOICE_DATE")}
    GROUP BY I.COMP_NAME
    ORDER BY I.COMP_NAME
";

            // Use the strcon7 (sales/invoice) connection just like other sales queries
            using (SqlConnection con7 = new SqlConnection(
                System.Configuration.ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con7))
                {
                    cmd.Parameters.AddWithValue("@PartNo", SelectedPartNo ?? "");
                    con7.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        dt.Load(dr);
                    }
                }
            }

            /* Build JS arrays  */
            StringBuilder labels = new StringBuilder();
            StringBuilder values = new StringBuilder();

            labels.Append("[");
            values.Append("[");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string cust = dt.Rows[i]["Customer"].ToString().Replace("'", "\\'"); // escape single quote
                labels.Append("'" + cust + "'");

                object mv = dt.Rows[i]["MetricValue"];
                string v = (mv != null && mv != DBNull.Value) ? Convert.ToDecimal(mv).ToString(CultureInfo.InvariantCulture) : "0";
                values.Append(v);

                if (i < dt.Rows.Count - 1)
                {
                    labels.Append(",");
                    values.Append(",");
                }
            }

            labels.Append("]");
            values.Append("]");

            // Pass also which metric was used so client can format axis/label
            string metricFlag = SelectedPurchaseMetric == "Value" ? "Value" : "Qty";

            string script = $@"
        window.customerChartData = {{
            labels: {labels},
            values: {values},
            metric: '{metricFlag}'
        }};
    ";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "customerChartData",
                script,
                true
            );
        }

        // ---------------------- CHANGES END: BindCustomerSalesChart ----------------------


        /* ----------------------------------
            INWARD / ISSUED LINK CLICKS
        ------------------------------------*/

        protected void lnkInward_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            string todayValue = today.ToString("yyyy-MM-dd");

            Session["RptFromDate"] = todayValue;
            Session["RptToDate"] = todayValue;
            Session["RptYear"] = today.Year.ToString();
            Session["RptMonth"] = today.Month.ToString();

            //Response.Redirect($"~/REPORTS/GOODS_RECEIPT_REPORT.aspx?fromDate={todayValue}&toDate={todayValue}", false);
        }

        protected void lnkIssued_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            string todayValue = today.ToString("yyyy-MM-dd");

            Session["RptFromDate"] = todayValue;
            Session["RptToDate"] = todayValue;
            Session["RptYear"] = today.Year.ToString();
            Session["RptMonth"] = today.Month.ToString();

            //Response.Redirect($"~/REPORTS/MATERIAL_ISSUE_REPORT.aspx?fromDate={todayValue}&toDate={todayValue}", false);
        }

        //private string GetDateFilter(string columnName)
        //{
        //    switch (SelectedPeriod)
        //    {
        //        case "DMY":
        //            return $"CAST({columnName} AS DATE) = CAST(GETDATE() AS DATE)";

        //        case "M":
        //            return $"YEAR({columnName}) = YEAR(GETDATE()) AND MONTH({columnName}) = MONTH(GETDATE())";

        //        case "Y":
        //            return $"YEAR({columnName}) = YEAR(GETDATE())";

        //        default:
        //            return $"CAST({columnName} AS DATE) = CAST(GETDATE() AS DATE)";
        //    }
        //}
        private string GetDateFilter(string columnName)
        {
            switch (SelectedPeriod)
            {
                case "DMY":
                    return $"CAST({columnName} AS DATE) = CAST(GETDATE() AS DATE)";

                case "M":
                    return $"YEAR({columnName}) = YEAR(GETDATE()) AND MONTH({columnName}) = MONTH(GETDATE())";

                case "Y":
                    return $@"
        {columnName} >= 
            CASE 
                WHEN MONTH(GETDATE()) >= 4 
                    THEN DATEFROMPARTS(YEAR(GETDATE()), 4, 1)
                ELSE 
                    DATEFROMPARTS(YEAR(GETDATE()) - 1, 4, 1)
            END
        AND 
        {columnName} < 
            CASE 
                WHEN MONTH(GETDATE()) >= 4 
                    THEN DATEFROMPARTS(YEAR(GETDATE()) + 1, 4, 1)
                ELSE 
                    DATEFROMPARTS(YEAR(GETDATE()), 4, 1)
            END";

                default:
                    return $"CAST({columnName} AS DATE) = CAST(GETDATE() AS DATE)";
            }
        }
        private string GetYearFilter(string columnName)
        {
            return $@"
        {columnName} >= 
            CASE 
                WHEN MONTH(GETDATE()) >= 4 
                    THEN DATEFROMPARTS(YEAR(GETDATE()), 4, 1)
                ELSE 
                    DATEFROMPARTS(YEAR(GETDATE()) - 1, 4, 1)
            END
        AND 
        {columnName} < 
            CASE 
                WHEN MONTH(GETDATE()) >= 4 
                    THEN DATEFROMPARTS(YEAR(GETDATE()) + 1, 4, 1)
                ELSE 
                    DATEFROMPARTS(YEAR(GETDATE()), 4, 1)
            END
    ";
        }
        //        private string GetDateFilter(string columnName)
        //        {
        //            switch (SelectedPeriod)
        //            {
        //                case "DMY":
        //                    return $@"
        //{columnName} < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))";

        //                case "M":
        //                    return $@"
        //{columnName} < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))";

        //                case "Y":
        //                    return $@"
        //{columnName} >= 
        //    CASE 
        //        WHEN MONTH(GETDATE()) >= 4 
        //            THEN DATEFROMPARTS(YEAR(GETDATE()), 4, 1)
        //        ELSE 
        //            DATEFROMPARTS(YEAR(GETDATE()) - 1, 4, 1)
        //    END
        //AND 
        //{columnName} < 
        //    CASE 
        //        WHEN MONTH(GETDATE()) >= 4 
        //            THEN DATEFROMPARTS(YEAR(GETDATE()) + 1, 4, 1)
        //        ELSE 
        //            DATEFROMPARTS(YEAR(GETDATE()), 4, 1)
        //    END";

        //                default:
        //                    return $"CAST({columnName} AS DATE) = CAST(GETDATE() AS DATE)";
        //            }
        //        }
        //start done
    }
}

