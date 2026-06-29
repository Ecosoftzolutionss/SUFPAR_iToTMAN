using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class RMC_REPORT : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;   // BOM & PART_MASTER
        string connectionString7 = ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString; // PO_MASTER

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulatePartDropdown();

                // 🔹 LOAD ALL RECORDS INITIALLY
                DataTable dt = GetRMCDataForAllFinishedGoods();
                BindGrid(dt);
            }
        }

        private void PopulatePartDropdown()
        {
            string query = @"SELECT PART_NO,
                                    (PART_NO + ' | ' + PART_NAME) AS Part_No_Name
                             FROM PART_MASTER
                             WHERE TYPE = 'FINISHED GOODS'
                             ORDER BY PART_NO";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    ddlPartNoName.Items.Clear();
                    ddlPartNoName.Items.Add(new ListItem("-- Select Part No / Name -- (All)", ""));

                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "Part_No_Name";
                    ddlPartNoName.DataValueField = "PART_NO";
                    ddlPartNoName.DataBind();
                }
                catch (Exception ex)
                {
                    lbalert.Visible = true;
                    lbalert.Text = "Error loading parts : " + ex.Message;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string selectedPartNo = ddlPartNoName.SelectedValue?.Trim();
            DataTable resultTable;

            if (string.IsNullOrEmpty(selectedPartNo))
            {
                // 🔹 ALL RECORDS
                resultTable = GetRMCDataForAllFinishedGoods();
                lbalert.Visible = true;
                lbalert.Text = "Showing latest Purchase Orders for <strong>ALL Finished Goods</strong> parts.";
            }
            else
            {
                // 🔹 SELECTED PART ONLY
                resultTable = GetRMCData(selectedPartNo);

                if (resultTable.Rows.Count == 0)
                {
                    lbalert.Visible = true;
                    lbalert.Text = $"No PO data found for <strong>{selectedPartNo}</strong>";
                }
                else
                {
                    lbalert.Visible = true;
                    lbalert.Text = $"Showing data for <strong>{ddlPartNoName.SelectedItem.Text}</strong>";
                }
            }

            BindGrid(resultTable);
        }

        private void BindGrid(DataTable dt)
        {
            if (dt != null && dt.Rows.Count > 0)
            {
                GridDetail.DataSource = dt;
                GridDetail.DataBind();
            }
            else
            {
                // Create empty structure
                DataTable emptyDt = new DataTable();
                emptyDt.Columns.Add("PART_NO");
                emptyDt.Columns.Add("PART_NAME");
                emptyDt.Columns.Add("BOM_VALUE", typeof(decimal));
                emptyDt.Columns.Add("PO_QTY", typeof(decimal));
                emptyDt.Columns.Add("PERCENTAGE");

                emptyDt.Rows.Add(emptyDt.NewRow());

                GridDetail.DataSource = emptyDt;
                GridDetail.DataBind();

                // Clear dummy row and show message
                GridDetail.Rows[0].Cells.Clear();
                GridDetail.Rows[0].Cells.Add(new TableCell
                {
                    Text = "No Records Found",
                    ColumnSpan = GridDetail.Columns.Count,
                    HorizontalAlign = HorizontalAlign.Center,
                    ForeColor = System.Drawing.Color.Red,
                    Font = { Bold = true }
                });
            }

            // Accessibility
            GridDetail.UseAccessibleHeader = true;
            if (GridDetail.HeaderRow != null)
            {
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        private DataTable GetRMCData(string partNo)
        {
            DataTable dt = new DataTable();
            decimal bomValue = GetBomValueForPart(partNo);

            // If no BOM, still show if there's PO (as per your new requirement)
            string query = @"SELECT TOP 1
                        PART_ID AS PART_NO,
                        PART_NAME,
                        BASIC AS PO_QTY
                     FROM PO_MASTER
                     WHERE PART_ID = @PartNo
                       AND STATUS <> 'DEACTIVE'
                     ORDER BY TIME_STAMP DESC";  // Latest PO first

            using (SqlConnection con = new SqlConnection(connectionString7))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }

            if (dt.Rows.Count > 0)
            {
                dt.Columns.Add("BOM_VALUE", typeof(decimal));
                dt.Columns.Add("PERCENTAGE", typeof(string));

                DataRow row = dt.Rows[0];
                decimal qty = Convert.ToDecimal(row["PO_QTY"]);

                row["BOM_VALUE"] = bomValue;
                row["PERCENTAGE"] = qty > 0
                    ? Math.Round((bomValue / qty) * 100, 2) + "%"
                    : "N/A";
            }

            return dt;
        }

        private DataTable GetRMCDataForAllFinishedGoods()
        {
            DataTable result = new DataTable();
            result.Columns.Add("PART_NO");
            result.Columns.Add("PART_NAME");
            result.Columns.Add("BOM_VALUE", typeof(decimal));
            result.Columns.Add("PO_QTY", typeof(decimal));
            result.Columns.Add("PERCENTAGE", typeof(string));

            // Get all Finished Goods parts
            List<string> parts = new List<string>();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT PART_NO FROM PART_MASTER WHERE TYPE = 'FINISHED GOODS' ORDER BY PART_NO", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                    parts.Add(dr["PART_NO"].ToString());
            }

            if (parts.Count == 0) return result;

            // Process each part one by one
            int serialNo = 1;
            foreach (string partNo in parts)
            {
                decimal bomValue = GetBomValueForPart(partNo);

                // Get latest PO for this part
                string query = @"SELECT TOP 1 PART_NAME, BASIC AS PO_QTY
                         FROM PO_MASTER
                         WHERE PART_ID = @PartNo
                           AND STATUS <> 'DEACTIVE'
                         ORDER BY PO_DATE DESC";

                decimal poQty = 0;
                string partName = partNo;

                using (SqlConnection con = new SqlConnection(connectionString7))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            poQty = Convert.ToDecimal(reader["PO_QTY"]);
                            partName = reader["PART_NAME"].ToString();
                        }
                    }
                }

                // Add row only if there's PO or BOM (as per your "either one" logic)
                if (poQty > 0 || bomValue > 0)
                {
                    string percentage = poQty > 0
                        ? Math.Round((bomValue / poQty) * 100, 2) + "%"
                        : "N/A";

                    result.Rows.Add(partNo, partName, bomValue, poQty, percentage);
                }

                serialNo++;
            }

            return result;
        }

        //    private decimal GetBomValueForPart(string partNo)
        //    {
        //        decimal bomValue = 0;

        //        string query = @"
        //WITH RecursiveBOM AS
        //(
        //    SELECT FGINPART_NO, INPART_NO
        //    FROM BOM
        //    WHERE FGINPART_NO = @PartNo

        //    UNION ALL

        //    SELECT B.FGINPART_NO, B.INPART_NO
        //    FROM BOM B
        //    INNER JOIN RecursiveBOM RB ON B.FGINPART_NO = RB.INPART_NO
        //),
        //RawMaterials AS
        //(
        //    SELECT DISTINCT RB.INPART_NO
        //    FROM RecursiveBOM RB
        //    INNER JOIN PART_MASTER PM 
        //        ON PM.PART_NO = RB.INPART_NO
        //    WHERE PM.TYPE = 'RAW MATERIAL'
        //),
        //LatestPO AS
        //(
        //    SELECT 
        //        POD.PO_PART_NO,
        //        POD.PO_RATE,
        //        ROW_NUMBER() OVER 
        //        (
        //            PARTITION BY POD.PO_PART_NO 
        //            ORDER BY POD.PO_TIMESTAMP DESC
        //        ) AS RN
        //    FROM PURCHASE_ORDERDETAILS POD
        //    WHERE POD.PO_STATUS = 'OPEN'
        //)
        //SELECT ISNULL(SUM(LP.PO_RATE), 0)
        //FROM RawMaterials RM
        //INNER JOIN LatestPO LP 
        //    ON LP.PO_PART_NO = RM.INPART_NO
        //WHERE LP.RN = 1;
        //";

        //        using (SqlConnection con = new SqlConnection(connectionString))
        //        using (SqlCommand cmd = new SqlCommand(query, con))
        //        {
        //            cmd.Parameters.AddWithValue("@PartNo", partNo);
        //            con.Open();
        //            bomValue = Convert.ToDecimal(cmd.ExecuteScalar());
        //        }

        //        return bomValue;
        //    }

        private decimal GetBomValueForPart(string partNo)
        {
            decimal bomValue = 0;

            string query = @"
WITH RecursiveBOM AS
(
    -- Level 1
    SELECT 
        FGINPART_NO, 
        INPART_NO, 
        [USAGE]
    FROM BOM
    WHERE FGINPART_NO = @PartNo

    UNION ALL

    -- Multi level
    SELECT 
        B.FGINPART_NO, 
        B.INPART_NO, 
        B.[USAGE]
    FROM BOM B
    INNER JOIN RecursiveBOM RB 
        ON B.FGINPART_NO = RB.INPART_NO
),
RawMaterials AS
(
    SELECT 
        RB.INPART_NO,
        RB.[USAGE]
    FROM RecursiveBOM RB
    INNER JOIN PART_MASTER PM 
        ON PM.PART_NO = RB.INPART_NO
    WHERE PM.TYPE = 'RAW MATERIAL'
),
LatestPO AS
(
    SELECT 
        POD.PO_PART_NO,
        POD.PO_RATE,
        ROW_NUMBER() OVER 
        (
            PARTITION BY POD.PO_PART_NO 
            ORDER BY POD.PO_TIMESTAMP DESC
        ) AS RN
    FROM PURCHASE_ORDERDETAILS POD
    WHERE POD.PO_STATUS = 'OPEN'
)
SELECT 
    ISNULL(SUM(LP.PO_RATE * RM.[USAGE]), 0)
FROM RawMaterials RM
INNER JOIN LatestPO LP 
    ON LP.PO_PART_NO = RM.INPART_NO
WHERE LP.RN = 1;
";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PartNo", partNo);
                con.Open();
                bomValue = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            return bomValue;
        }

        private decimal GetLatestOpenPoRate(string inPartNo)
        {
            decimal poRate = 0;

            string query = @"
        SELECT TOP 1 PO_RATE
        FROM PURCHASE_ORDERDETAILS
        WHERE PO_PART_NO = @PartNo
          AND PO_STATUS = 'Open'
        ORDER BY PO_TIMESTAMP DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PartNo", inPartNo);
                con.Open();

                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    poRate = Convert.ToDecimal(result);
                }
            }

            return poRate;
        }

        private void AddBomAndPercentageColumns(DataTable dt, decimal bomValue)
        {
            dt.Columns.Add("BOM_VALUE", typeof(decimal));
            dt.Columns.Add("PERCENTAGE", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                decimal qty = Convert.ToDecimal(row["PO_QTY"]);
                row["BOM_VALUE"] = bomValue;

                if (qty > 0)
                {
                    row["PERCENTAGE"] = Math.Round((bomValue / qty) * 100, 2) + "%";
                }
                else
                {
                    row["PERCENTAGE"] = "N/A";
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlPartNoName.SelectedIndex = 0;

            DataTable dt = GetRMCDataForAllFinishedGoods();
            BindGrid(dt);

            lbalert.Visible = true;
            lbalert.Text = "Showing latest Purchase Orders for <strong>ALL Finished Goods</strong> parts.";
        }
    }
}
