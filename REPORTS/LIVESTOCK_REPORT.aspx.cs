using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class LIVESTOCK_REPORT : System.Web.UI.Page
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
                BindPartType();
            }
        }
        // 👈 NEW: Bind distinct Part Type values from PART_MASTER
        private void BindPartType()
        {
            string query = @"SELECT DISTINCT type 
                     FROM PART_MASTER 
                     WHERE type IS NOT NULL AND type <> ''";

            using (SqlConnection conType = new SqlConnection(
                ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conType))
            {
                conType.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                ddlPartType.DataSource = dt;
                ddlPartType.DataTextField = "type";
                ddlPartType.DataValueField = "type";
                ddlPartType.DataBind();

                ddlPartType.Items.Insert(0, new ListItem("All Types", ""));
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

        //        private void BindStockGrid()
        //        {
        //            DataTable dt = new DataTable();
        //            string partNo = ddlPartNoName.SelectedValue ?? "";
        //            string dept = ddlDepartment.SelectedValue ?? "";

        //            DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Text)
        //                ? (DateTime?)null
        //                : Convert.ToDateTime(txtFromDate.Text);

        //            DateTime? toDate = string.IsNullOrEmpty(txtToDate.Text)
        //                ? (DateTime?)null
        //                : Convert.ToDateTime(txtToDate.Text).AddDays(1).AddSeconds(-1);

        //            string query;
        //            string commonCTE = @"
        //    WITH LatestGRN AS (
        //        SELECT PART_NO,
        //               TRY_CAST(RATE AS DECIMAL(18,2)) AS RATE,
        //               ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
        //        FROM GOODS_RECEIPT_DETAILS
        //    ),
        //    SubFgRate AS (
        //        SELECT B.FGINPART_NO,
        //               SUM(
        //                    TRY_CONVERT(decimal(18,4), LG.RATE) *
        //                    TRY_CONVERT(decimal(18,4), B.USAGE)
        //               ) AS TotalInpartRate
        //        FROM BOM B
        //        LEFT JOIN LatestGRN LG 
        //            ON B.INPART_NO = LG.PART_NO 
        //            AND LG.RN = 1
        //        GROUP BY B.FGINPART_NO
        //    ) ";

        //            // ================= REJECTED =================
        //            if (dept == "Rejected")
        //            {
        //                query = @"
        //WITH LatestGRN AS (
        //    SELECT PART_NO,
        //           TRY_CAST(RATE AS DECIMAL(18,2)) AS RATE,
        //           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
        //    FROM GOODS_RECEIPT_DETAILS
        //),
        //SubFgRate AS (
        //    SELECT B.FGINPART_NO,
        //           SUM(
        //                TRY_CONVERT(decimal(18,4), LG.RATE) *
        //                TRY_CONVERT(decimal(18,4), B.USAGE)
        //           ) AS TotalInpartRate
        //    FROM BOM B
        //    LEFT JOIN LatestGRN LG
        //        ON B.INPART_NO = LG.PART_NO
        //        AND LG.RN = 1
        //    GROUP BY B.FGINPART_NO
        //)
        //SELECT
        //    PM.PART_NO AS PART_ID,
        //    PM.PART_NAME AS PARTNAME,
        //    PM.UOM,
        //    ISNULL(SUM(TRY_CAST(FQI.QTY AS DECIMAL(18,2))), 0) AS QTY,
        //    ISNULL(SUM(TRY_CAST(FQI.QTY AS DECIMAL(18,2))), 0)
        //        * COALESCE(SFR.TotalInpartRate, LGR.RATE, TRY_CAST(PM.BASIC AS DECIMAL(18,2))) AS Value
        //FROM FG_QUALITY_INSPECTION FQI
        //INNER JOIN PART_MASTER PM ON FQI.PART_ID = PM.PART_NO
        //LEFT JOIN LatestGRN LGR ON PM.PART_NO = LGR.PART_NO AND LGR.RN = 1
        //LEFT JOIN SubFgRate SFR ON PM.PART_NO = SFR.FGINPART_NO
        //WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
        //  AND (@FromDate IS NULL OR FQI.F_TIME_STAMP >= @FromDate)
        //  AND (@ToDate IS NULL OR FQI.F_TIME_STAMP <= @ToDate)
        //GROUP BY PM.PART_NO, PM.PART_NAME, PM.UOM, PM.BASIC, SFR.TotalInpartRate, LGR.RATE
        //HAVING ISNULL(SUM(TRY_CAST(FQI.QTY AS DECIMAL(18,2))), 0) > 0";
        //            }
        //            else if (dept == "CUTTING")
        //            {
        //                query = @"
        //WITH LatestGRN AS (
        //    SELECT PART_NO,
        //           TRY_CAST(RATE AS DECIMAL(18,2)) AS RATE,
        //           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
        //    FROM GOODS_RECEIPT_DETAILS
        //),
        //SubFgRate AS (
        //    SELECT B.FGINPART_NO,
        //           SUM(
        //                TRY_CONVERT(decimal(18,4), LG.RATE) *
        //                TRY_CONVERT(decimal(18,4), B.USAGE)
        //           ) AS TotalInpartRate
        //    FROM BOM B
        //    LEFT JOIN LatestGRN LG
        //        ON B.INPART_NO = LG.PART_NO
        //        AND LG.RN = 1
        //    GROUP BY B.FGINPART_NO
        //)
        //SELECT
        //    WO.WO_NO,
        //    WO.BOM_NO,
        //    WO.Item_No AS PART_ID,
        //    WO.item_name AS PARTNAME,
        //    PM.UOM,
        //    (
        //        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //        -
        //        (
        //            ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //        )
        //    ) AS QTY,
        //    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
        //    (
        //        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //        -
        //        (
        //            ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //        )
        //    ) * COALESCE(SFR.TotalInpartRate, LGR.RATE, TRY_CAST(PM.BASIC AS DECIMAL(18,2))) AS Value
        //FROM tbl_WorkOrder WO
        //LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
        //LEFT JOIN PART_MASTER PM ON PM.PART_NO = WO.Item_No
        //LEFT JOIN LatestGRN LGR ON PM.PART_NO = LGR.PART_NO AND LGR.RN = 1
        //LEFT JOIN SubFgRate SFR ON PM.PART_NO = SFR.FGINPART_NO
        //WHERE UPPER(WO.WO_Department) = UPPER(@Department)
        //  AND (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
        //  AND (@PartNo = '' OR WO.Item_No = @PartNo)
        //  AND (@FromDate IS NULL OR WO.TimeStamp >= @FromDate)
        //  AND (@ToDate IS NULL OR WO.TimeStamp <= @ToDate)
        //  AND
        //  (
        //      ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //      -
        //      (
        //          ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //      )
        //  ) > 0";
        //            }
        //            // ================= CUTTING / STITCHING =================
        //            else if (dept == "STITCHING")
        //            {
        //                query = @"
        //        SELECT
        //            WO.WO_NO,
        //            WO.BOM_NO,
        //            WO.Item_No AS PART_ID,
        //            WO.item_name AS PARTNAME,
        //            PM.UOM,

        //            (
        //                ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //                -
        //                (
        //                    ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //                )
        //            ) AS QTY,

        //            CAST(0 AS DECIMAL(18,2)) AS RejectedQty,

        //            (
        //                ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //                -
        //                (
        //                    ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //                )
        //            ) * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value

        //        FROM tbl_WorkOrder WO
        //        LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
        //        LEFT JOIN PART_MASTER PM ON PM.PART_NO = WO.Item_No

        //        WHERE UPPER(WO.WO_Department) = UPPER(@Department)
        //          AND (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
        //          AND (@PartNo = '' OR WO.Item_No = @PartNo)
        //          AND (@FromDate IS NULL OR WO.TimeStamp >= @FromDate)
        //          AND (@ToDate IS NULL OR WO.TimeStamp <= @ToDate)

        //          AND
        //          (
        //              ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        //              -
        //              (
        //                  ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
        //              )
        //          ) > 0";
        //            }

        //            // ================= PACKING =================
        //            else if (dept == "Packing")
        //            {
        //                query = @"
        //        SELECT
        //            PM.PART_NO AS PART_ID,
        //            PM.PART_NAME AS PARTNAME,
        //            PM.UOM,
        //            TRY_CAST(ST.PACKING_QTY AS DECIMAL(18,2)) AS QTY,
        //            CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
        //            TRY_CAST(ST.PACKING_QTY AS DECIMAL(18,2))
        //                * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value
        //        FROM STOCK ST
        //        INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
        //        WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
        //          AND (@FromDate IS NULL OR ST.F_TIME_STAMP >= @FromDate)
        //          AND (@ToDate IS NULL OR ST.F_TIME_STAMP <= @ToDate)
        //          AND TRY_CAST(ST.PACKING_QTY AS DECIMAL(18,2)) > 0
        //AND PM.type IN('FINISHED GOODS');";
        //            }

        //            // ================= STORE =================
        //            else if(dept == "FINISHED GOODS")
        //            {
        //                query = @"
        //        SELECT
        //            PM.PART_NO AS PART_ID,
        //            PM.PART_NAME AS PARTNAME,
        //            PM.UOM,
        //            TRY_CAST(ST.QTY AS DECIMAL(18,2)) AS QTY,
        //            CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
        //            TRY_CAST(ST.QTY AS DECIMAL(18,2))
        //                * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value
        //        FROM STOCK ST
        //        INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
        //        WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
        //          AND (@FromDate IS NULL OR ST.F_TIME_STAMP >= @FromDate)
        //          AND (@ToDate IS NULL OR ST.F_TIME_STAMP <= @ToDate)
        //          AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
        //AND PM.type IN('FINISHED GOODS')";
        //            }
        //            else
        //            {
        //                query = @"
        //WITH LatestGRN AS (
        //    SELECT PART_NO,
        //           TRY_CAST(RATE AS DECIMAL(18,2)) AS RATE,
        //           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
        //    FROM GOODS_RECEIPT_DETAILS
        //),
        //SubFgRate AS (
        //    SELECT B.FGINPART_NO,
        //           SUM(
        //                TRY_CONVERT(decimal(18,4), LG.RATE) *
        //                TRY_CONVERT(decimal(18,4), B.USAGE)
        //           ) AS TotalInpartRate
        //    FROM BOM B
        //    LEFT JOIN LatestGRN LG
        //        ON B.INPART_NO = LG.PART_NO
        //        AND LG.RN = 1
        //    GROUP BY B.FGINPART_NO
        //)
        //SELECT
        //    PM.PART_NO AS PART_ID,
        //    PM.PART_NAME AS PARTNAME,
        //    PM.UOM,
        //    TRY_CAST(ST.QTY AS DECIMAL(18,2)) AS QTY,
        //    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
        //    TRY_CAST(ST.QTY AS DECIMAL(18,2))
        //        * COALESCE(SFR.TotalInpartRate, LGR.RATE, TRY_CAST(PM.BASIC AS DECIMAL(18,2))) AS Value
        //FROM STOCK ST
        //INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
        //LEFT JOIN LatestGRN LGR ON PM.PART_NO = LGR.PART_NO AND LGR.RN = 1
        //LEFT JOIN SubFgRate SFR ON PM.PART_NO = SFR.FGINPART_NO
        //WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
        //  AND (@FromDate IS NULL OR ST.F_TIME_STAMP >= @FromDate)
        //  AND (@ToDate IS NULL OR ST.F_TIME_STAMP <= @ToDate)
        //  AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
        //AND PM.type NOT IN('FINISHED GOODS')";
        //            }

        //            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //            using (SqlCommand cmd = new SqlCommand(query, con))
        //            {
        //                cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                cmd.Parameters.AddWithValue("@Department", dept);
        //                cmd.Parameters.AddWithValue("@FromDate", (object)fromDate ?? DBNull.Value);
        //                cmd.Parameters.AddWithValue("@ToDate", (object)toDate ?? DBNull.Value);

        //                SqlDataAdapter da = new SqlDataAdapter(cmd);
        //                da.Fill(dt);
        //            }

        //            GridDetail.DataSource = dt;
        //            GridDetail.DataBind();
        //        }
        private void BindStockGrid()
        {
            DataTable dt = new DataTable();
            string partNo = ddlPartNoName.SelectedValue ?? "";
            string dept = ddlDepartment.SelectedValue ?? "";
            string partType = ddlPartType.SelectedValue ?? ""; // 👈 NEW

            DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Text)
                ? (DateTime?)null
                : Convert.ToDateTime(txtFromDate.Text);

            DateTime? toDate = string.IsNullOrEmpty(txtToDate.Text)
                ? (DateTime?)null
                : Convert.ToDateTime(txtToDate.Text).AddDays(1).AddSeconds(-1);

            string query;

            string commonCTE = @"
WITH LatestGRN AS (
    SELECT PART_NO,
           TRY_CAST(RATE AS DECIMAL(18,2)) AS RATE,
           ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY ID DESC) AS RN
    FROM GOODS_RECEIPT_DETAILS
    WHERE (GR_NO LIKE 'SUFGRN%' OR GR_NO LIKE 'SUFDCGRN%')
),
SubFgRate AS (
    SELECT B.FGINPART_NO,
           SUM(
                TRY_CONVERT(decimal(18,4), LG.RATE) *
                TRY_CONVERT(decimal(18,4), B.USAGE)
           ) AS TotalInpartRate
    FROM BOM B
    LEFT JOIN LatestGRN LG
        ON B.INPART_NO = LG.PART_NO
        AND LG.RN = 1
    GROUP BY B.FGINPART_NO
) ";

            // ================= REJECTED =================
            if (dept == "Rejected")
            {
                query = commonCTE + @"
SELECT
    PM.PART_NO AS PART_ID,
    PM.PART_NAME AS PARTNAME,
    PM.UOM,
    PM.type AS TYPE,
    ISNULL(SUM(TRY_CAST(FQI.QTY AS DECIMAL(18,2))), 0) AS QTY,
    ISNULL(SUM(TRY_CAST(FQI.QTY AS DECIMAL(18,2))), 0)
        * COALESCE(SFR.TotalInpartRate, LGR.RATE, TRY_CAST(PM.BASIC AS DECIMAL(18,2))) AS Value
FROM FG_QUALITY_INSPECTION FQI
INNER JOIN PART_MASTER PM ON FQI.PART_ID = PM.PART_NO
LEFT JOIN LatestGRN LGR ON PM.PART_NO = LGR.PART_NO AND LGR.RN = 1
LEFT JOIN SubFgRate SFR ON PM.PART_NO = SFR.FGINPART_NO
WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
  AND (@FromDate IS NULL OR FQI.F_TIME_STAMP >= @FromDate)
  AND (@ToDate IS NULL OR FQI.F_TIME_STAMP <= @ToDate)
  AND (@PartType = '' OR PM.type = @PartType)
GROUP BY PM.PART_NO, PM.PART_NAME, PM.UOM, PM.type, PM.BASIC, SFR.TotalInpartRate, LGR.RATE
HAVING ISNULL(SUM(TRY_CAST(FQI.QTY AS DECIMAL(18,2))), 0) > 0";
            }
            // ================= CUTTING =================
            else if (dept == "CUTTING")
            {
                query = commonCTE + @"
SELECT
    WO.WO_NO,
    WO.BOM_NO,
    WO.Item_No AS PART_ID,
    WO.item_name AS PARTNAME,
    PM.UOM,
    PM.type AS TYPE,
    (
        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
    ) AS QTY,
    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
    (
        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
    ) * COALESCE(SFR.TotalInpartRate, LGR.RATE, TRY_CAST(PM.BASIC AS DECIMAL(18,2))) AS Value
FROM tbl_WorkOrder WO
LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
LEFT JOIN PART_MASTER PM ON PM.PART_NO = WO.Item_No
LEFT JOIN LatestGRN LGR ON PM.PART_NO = LGR.PART_NO AND LGR.RN = 1
LEFT JOIN SubFgRate SFR ON PM.PART_NO = SFR.FGINPART_NO
WHERE UPPER(WO.WO_Department) = UPPER(@Department)
  AND (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
  AND (@PartNo = '' OR WO.Item_No = @PartNo)
  AND (@FromDate IS NULL OR WO.TimeStamp >= @FromDate)
  AND (@ToDate IS NULL OR WO.TimeStamp <= @ToDate)
  AND (@PartType = '' OR PM.type = @PartType)
  AND (
        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
      ) > 0";
            }
            // ================= STITCHING =================
            else if (dept == "STITCHING")
            {
                query = @"
SELECT
    WO.WO_NO,
    WO.BOM_NO,
    WO.Item_No AS PART_ID,
    WO.item_name AS PARTNAME,
    PM.UOM,
    PM.type AS TYPE,
    (
        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
    ) AS QTY,
    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
    (
        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
    ) * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value
FROM tbl_WorkOrder WO
LEFT JOIN WORKORDER_DETAILS WD ON WD.WO_NO = WO.WO_NO
LEFT JOIN PART_MASTER PM ON PM.PART_NO = WO.Item_No
WHERE UPPER(WO.WO_Department) = UPPER(@Department)
  AND (WO.STATUS = 'Closed' OR WO.STATUS = 'Pending')
  AND (@PartNo = '' OR WO.Item_No = @PartNo)
  AND (@FromDate IS NULL OR WO.TimeStamp >= @FromDate)
  AND (@ToDate IS NULL OR WO.TimeStamp <= @ToDate)
  AND (@PartType = '' OR PM.type = @PartType)
  AND (
        ISNULL(TRY_CAST(WO.QuantitytoProduce AS DECIMAL(18,2)), 0)
        - ISNULL(TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)), 0)
      ) > 0";
            }
            // ================= PACKING =================
            else if (dept == "Packing")
            {
                query = @"
SELECT
    PM.PART_NO AS PART_ID,
    PM.PART_NAME AS PARTNAME,
    PM.UOM,
    PM.type AS TYPE,
    TRY_CAST(ST.PACKING_QTY AS DECIMAL(18,2)) AS QTY,
    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
    TRY_CAST(ST.PACKING_QTY AS DECIMAL(18,2))
        * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value
FROM STOCK ST
INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
  AND (@FromDate IS NULL OR ST.F_TIME_STAMP >= @FromDate)
  AND (@ToDate IS NULL OR ST.F_TIME_STAMP <= @ToDate)
  AND TRY_CAST(ST.PACKING_QTY AS DECIMAL(18,2)) > 0
  AND PM.type IN ('FINISHED GOODS')
  AND (@PartType = '' OR PM.type = @PartType)";
            }
            // ================= FINISHED GOODS =================
            else if (dept == "FINISHED GOODS")
            {
                query = @"
SELECT
    PM.PART_NO AS PART_ID,
    PM.PART_NAME AS PARTNAME,
    PM.UOM,
    PM.type AS TYPE,
    TRY_CAST(ST.QTY AS DECIMAL(18,2)) AS QTY,
    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
    TRY_CAST(ST.QTY AS DECIMAL(18,2))
        * ISNULL(TRY_CAST(PM.BASIC AS DECIMAL(18,2)), 0) AS Value
FROM STOCK ST
INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
  AND (@FromDate IS NULL OR ST.F_TIME_STAMP >= @FromDate)
  AND (@ToDate IS NULL OR ST.F_TIME_STAMP <= @ToDate)
  AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
  AND PM.type IN ('FINISHED GOODS')
  AND (@PartType = '' OR PM.type = @PartType)";
            }
            // ================= STORE (Default) =================
            else
            {
                query = commonCTE + @"
SELECT
    PM.PART_NO AS PART_ID,
    PM.PART_NAME AS PARTNAME,
    PM.UOM,
    PM.type AS TYPE,
    TRY_CAST(ST.QTY AS DECIMAL(18,2)) AS QTY,
    CAST(0 AS DECIMAL(18,2)) AS RejectedQty,
    TRY_CAST(ST.QTY AS DECIMAL(18,2))
        * COALESCE(SFR.TotalInpartRate, LGR.RATE, TRY_CAST(PM.BASIC AS DECIMAL(18,2))) AS Value
FROM STOCK ST
INNER JOIN PART_MASTER PM ON ST.PART_ID = PM.PART_NO
LEFT JOIN LatestGRN LGR ON PM.PART_NO = LGR.PART_NO AND LGR.RN = 1
LEFT JOIN SubFgRate SFR ON PM.PART_NO = SFR.FGINPART_NO
WHERE (@PartNo = '' OR PM.PART_NO = @PartNo)
  AND (@FromDate IS NULL OR ST.F_TIME_STAMP >= @FromDate)
  AND (@ToDate IS NULL OR ST.F_TIME_STAMP <= @ToDate)
  AND TRY_CAST(ST.QTY AS DECIMAL(18,2)) > 0
  AND PM.type NOT IN ('FINISHED GOODS')
  AND (@PartType = '' OR PM.type = @PartType)";
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                cmd.Parameters.AddWithValue("@Department", dept);
                cmd.Parameters.AddWithValue("@FromDate", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ToDate", (object)toDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PartType", partType); // 👈 NEW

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
            ddlPartType.SelectedIndex = 0; // 👈 NEW
            GridDetail.DataSource = null;
            GridDetail.DataBind();
        }

    }
}