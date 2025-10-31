using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace IERP
{
    public partial class STOCK_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            if (!IsPostBack)
            {
                BindPartTypes();
                BindPartNoName();

            }
            lbalert.Visible = false;
        }
        private void BindPartTypes()
        {
            string query = "SELECT DISTINCT TYPE FROM PART_MASTER WHERE type IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Bind Department Dropdown
                    ddlparttype.DataSource = dt;
                    ddlparttype.DataTextField = "type";
                    ddlparttype.DataValueField = "type";
                    ddlparttype.DataBind();
                    // Optionally, add a default "Select" item
                    ddlparttype.Items.Insert(0, new ListItem("Select Type", ""));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private void BindPartNoName()
        {
            string query = "SELECT DISTINCT PART_NO, PART_NAME FROM PART_MASTER WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                    // Bind the concatenated string to the DropDownList
                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlPartNoName.DataValueField = "PART_NO";    // Use PART_ID as the value for each item in the dropdown
                    ddlPartNoName.DataBind();
                    // Insert a default "Select" option at the top of the dropdown
                    ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            List<string> filters = new List<string>();
            string prNo = ddlPartNoName.SelectedValue.Trim();
            string partType = ddlparttype.SelectedValue.Trim();
            string stockType = ddlStockType.SelectedValue.Trim();
            string query = "";

            if (stockType == "Purchase")
            {
                // Existing purchase stock query
                query = @"
WITH PM AS (
    SELECT * FROM (
        SELECT PART_NO, PART_NAME, UOM, TYPE,
               ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY PART_NO) AS rn
        FROM PART_MASTER
    ) t
    WHERE rn = 1
)
SELECT S.PART_ID, S.QTY, P.PART_NAME AS PARTNAME, P.UOM, P.TYPE
FROM STOCK S
LEFT JOIN PM P ON P.PART_NO = S.PART_ID
WHERE P.TYPE != 'CONSUMABLE'";
            }
            else if (stockType == "Production")
            {
                // Production stock query with SUM of ISSUED_QTY
                query = @"
    WITH PM AS (
        SELECT * FROM (
            SELECT PART_NO, PART_NAME, UOM, TYPE,
                   ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY PART_NO) AS rn
            FROM PART_MASTER
        ) t
        WHERE rn = 1
    )
    SELECT 
        M.PART_NO AS PART_ID, 
        SUM(CAST(M.ISSUED_QTY AS DECIMAL(18,2))) AS QTY,  
        P.PART_NAME AS PARTNAME, 
        P.UOM, 
        P.TYPE
    FROM [MATERIAL_ISSUE] M
    LEFT JOIN PM P ON P.PART_NO = M.PART_NO
    WHERE M.WO_NO IS NOT NULL AND P.TYPE != 'CONSUMABLE'";  // <-- stop here, don't put GROUP BY yet
            }
            else
            {
                // No selection
                lbalert.Visible = true;
                lbalert.Text = "Please select Stock Type!";
                return;
            }

            // Filters
            if (!string.IsNullOrEmpty(prNo))
            {
                filters.Add("P.PART_NO = @PartNo");
            }
            if (!string.IsNullOrEmpty(partType))
            {
                filters.Add("P.TYPE = @PartType");
            }

            if (filters.Count > 0)
            {
                // If Production already has WHERE M.WO_NO IS NOT NULL, append AND
                if (stockType == "Production")
                    query += " AND " + string.Join(" AND ", filters);
                else
                    query += " AND " + string.Join(" AND ", filters);
            }

            // ✅ Always append GROUP BY at the end for Production
            if (stockType == "Production")
            {
                query += " GROUP BY M.PART_NO, P.PART_NAME, P.UOM, P.TYPE";
            }


            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(prNo))
                {
                    cmd.Parameters.AddWithValue("@PartNo", prNo);
                }
                if (!string.IsNullOrEmpty(partType))
                {
                    cmd.Parameters.AddWithValue("@PartType", partType);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridDetail.DataSource = ds;
                    GridDetail.DataBind();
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
        }


        //protected void btnSearch_Click(object sender, EventArgs e)
        //{
        //    //string prNo = ddlPartNoName.Text.Trim();
        //    //string partType = ddlparttype.SelectedValue;
        //    //string query = "SELECT DISTINCT s.PART_ID,  s.QTY, s.F_USER_STAMP,s.QTY_KG, pm.PART_NAME,  pm.SPECIFICATION,  pm.TYPE,  pm.UOM FROM  STOCK s JOIN  PART_MASTER pm  ON pm.PART_NO = s.PART_ID WHERE pm.TIME_STAMP = (SELECT MAX(TIME_STAMP) FROM PART_MASTER pm_sub WHERE pm_sub.PART_NO = pm.PART_NO)";
        //    string query = " SELECT S.*, P.PART_NAME AS PARTNAME,  P.UOM FROM STOCK S LEFT JOIN PART_MASTER P ON P.PART_NO = S.PART_ID;  ";

        //    // Add conditions based on the filters
        //    //if (!string.IsNullOrEmpty(prNo))
        //    //{
        //    //    query += " AND s.PART_ID = '" + prNo + "'";
        //    //}
        //    //if (!string.IsNullOrEmpty(partType))
        //    //{
        //    //    query += " AND pm.TYPE = '" + partType + "'"; // Assuming `partType` is part of `STOCK` table
        //    //}
        //    // Create a command and add parameters
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //            con.Open();
        //            SqlDataAdapter da = new SqlDataAdapter(cmd);
        //            System.Data.DataSet ds = new System.Data.DataSet();
        //            da.Fill(ds);

        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                GridDetail.DataSource = ds;
        //                GridDetail.DataBind();
        //            }
        //            else
        //            {
        //                // No records found, show message
        //                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
        //                GridDetail.DataSource = ds;
        //                GridDetail.DataBind();
        //                // Merge cells to show "No Records Found" message
        //                int columncount = GridDetail.Rows[0].Cells.Count;
        //                GridDetail.Rows[0].Cells.Clear();
        //                GridDetail.Rows[0].Cells.Add(new TableCell());
        //                GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
        //                GridDetail.Rows[0].Cells[0].Text = "No Records Found";
        //            }
        //            GridDetail.UseAccessibleHeader = true;
        //            GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;                
        //    }
        //}
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("STOCK_REPORT.aspx");
        }
    }
}