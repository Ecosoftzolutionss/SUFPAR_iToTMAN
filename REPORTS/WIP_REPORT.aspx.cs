using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class WIP_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
                Response.Redirect("~/Login.aspx");

            lbusername.Text = Session["disname"]?.ToString() ?? "";

            if (!IsPostBack)
            {
                BindRawMaterialParts();
            }
        }

        private void BindRawMaterialParts()
        {
            string query = @"
                SELECT PART_NO, (PART_NO + ' | ' + PART_NAME) AS Part_No_Name
                FROM PART_MASTER
                WHERE TYPE = 'RAW MATERIAL'
                ORDER BY PART_NO";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "Part_No_Name";
                    ddlPartNoName.DataValueField = "PART_NO";
                    ddlPartNoName.DataBind();
                    ddlPartNoName.Items.Insert(0, new ListItem("All Raw Materials", ""));
                }
                catch (Exception ex)
                {
                    // Log if needed
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            string selectedRawPart = ddlPartNoName.SelectedValue;

            string query = @"
       SELECT
    PM.PART_NO AS RAW_PART_NO,
    PM.PART_NAME,
    ISNULL(STK.QTY, 0) AS QTY,   -- CURRENT STOCK
    ISNULL(CUT_WIP.CUTTING_WIP, 0) AS CUTTING_WIP,
    ISNULL(STI_WIP.STITCHING_WIP, 0) AS STITCHING_WIP
FROM PART_MASTER PM

LEFT JOIN STOCK STK 
    ON PM.PART_NO = STK.PART_ID

LEFT JOIN (
    -- CUTTING WIP
    SELECT
        B.INPART_NO,
        SUM(
            TRY_CAST(WD.WORK_ORDER_QTY AS DECIMAL(18,2)) -
            (
                TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2))
            )
        ) AS CUTTING_WIP
    FROM WORKORDER_DETAILS WD
    INNER JOIN BOM B 
        ON WD.PART_NO = B.FGINPART_NO
    WHERE WD.DEPARTMENT = 'CUTTING'
      AND TRY_CAST(WD.WORK_ORDER_QTY AS DECIMAL(18,2)) > 0
    GROUP BY B.INPART_NO
) CUT_WIP 
    ON PM.PART_NO = CUT_WIP.INPART_NO

LEFT JOIN (
    -- STITCHING WIP
    SELECT
        B_RAW.INPART_NO,
        SUM(
            TRY_CAST(WD.WORK_ORDER_QTY AS DECIMAL(18,2)) -
            (
                TRY_CAST(WD.PRODUCED_QTY AS DECIMAL(18,2)) 
            )
        ) AS STITCHING_WIP
    FROM WORKORDER_DETAILS WD
    INNER JOIN BOM B_FINAL 
        ON WD.PART_NO = B_FINAL.FGINPART_NO
    INNER JOIN BOM B_RAW 
        ON B_FINAL.INPART_NO = B_RAW.FGINPART_NO
    WHERE WD.DEPARTMENT = 'STITCHING'
      AND TRY_CAST(WD.WORK_ORDER_QTY AS DECIMAL(18,2)) > 0
    GROUP BY B_RAW.INPART_NO
) STI_WIP 
    ON PM.PART_NO = STI_WIP.INPART_NO

WHERE PM.TYPE = 'RAW MATERIAL'
AND (
    EXISTS (
        -- CUTTING lo use ayina RAW MATERIAL
        SELECT 1
        FROM WORKORDER_DETAILS WD
        INNER JOIN BOM B 
            ON WD.PART_NO = B.FGINPART_NO
        WHERE WD.DEPARTMENT = 'CUTTING'
          AND TRY_CAST(WD.WORK_ORDER_QTY AS DECIMAL(18,2)) > 0
          AND B.INPART_NO = PM.PART_NO
    )
    OR
    EXISTS (
      
        SELECT 1
        FROM WORKORDER_DETAILS WD
        INNER JOIN BOM B_FINAL 
            ON WD.PART_NO = B_FINAL.FGINPART_NO
        INNER JOIN BOM B_RAW 
            ON B_FINAL.INPART_NO = B_RAW.FGINPART_NO
        WHERE WD.DEPARTMENT = 'STITCHING'
          AND TRY_CAST(WD.WORK_ORDER_QTY AS DECIMAL(18,2)) > 0
          AND B_RAW.INPART_NO = PM.PART_NO
    )
)";

            if (!string.IsNullOrEmpty(selectedRawPart))
            {
                query += " AND PM.PART_NO = @RawPart";
            }

            query += " ORDER BY PM.PART_NO";

            using (SqlConnection con = new SqlConnection(connectionString)) // Use your actual connection string variable
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(selectedRawPart))
                    {
                        cmd.Parameters.AddWithValue("@RawPart", selectedRawPart);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    try
                    {
                        con.Open();
                        da.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                            $"alert('Error loading data: {ex.Message}');", true);
                        return;
                    }

                    // Bind data
                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();

                    // Show "No Records Found" message if no data
                    if (dt.Rows.Count == 0)
                    {
                        DataTable emptyTable = new DataTable();
                        foreach (DataColumn col in dt.Columns)
                        {
                            emptyTable.Columns.Add(col.ColumnName);
                        }

                        // Add one empty row
                        emptyTable.Rows.Add(emptyTable.NewRow());

                        GridDetail.DataSource = emptyTable;
                        GridDetail.DataBind();

                        // Customize the "No Records Found" row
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

                    // Accessibility improvements
                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
                    {
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }
    }
}