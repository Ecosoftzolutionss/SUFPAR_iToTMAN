using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class LIVESTOCK_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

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
                BindCompanyCodes();
                BindPartNoName();
            }
        }

        private void BindCompanyCodes()
        {
            string query = "SELECT DISTINCT COMP_ID, COMP_NAME FROM CUSTOMER_MASTER WHERE COMP_ID IS NOT NULL AND COMP_NAME IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "COMP_ID + ' | ' + COMP_NAME");

                    // Bind the concatenated string to the DropDownList
                    ddlCompanyCode.DataSource = dt;
                    ddlCompanyCode.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlCompanyCode.DataValueField = "COMP_NAME";    // Use PART_ID as the value for each item in the dropdown
                    ddlCompanyCode.DataBind();

                    // Insert a default "Select" option at the top of the dropdown
                    ddlCompanyCode.Items.Insert(0, new ListItem("Select Company", ""));
                }
                catch (Exception ex)
                {
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private void BindPartNoName()
        {
            string query = @"
                SELECT DISTINCT PART_NO, PART_NAME FROM PART_MASTER WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                        ddlPartNoName.DataSource = dt;
                        ddlPartNoName.DataTextField = "DisplayText";
                        ddlPartNoName.DataValueField = "PART_NO";
                        ddlPartNoName.DataBind();
                        ddlPartNoName.Items.Insert(0, new ListItem("Select Part", ""));
                    }
                }
                catch (Exception ex)
                {
                    lbalert.Text = "Error loading parts: " + ex.Message;
                    lbalert.ForeColor = System.Drawing.Color.Red;
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            List<string> filters = new List<string>();
            string companyCode = ddlCompanyCode.SelectedValue.Trim();
            string partNo = ddlPartNoName.SelectedValue.Trim();
            string query = @"
WITH PM AS (
    SELECT * FROM (
        SELECT PART_NO, PART_NAME, UOM, TYPE,
               ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY PART_NO) AS rn
        FROM PART_MASTER
    ) t
    WHERE rn = 1
),
GRN AS (
    SELECT PART_NO,
           MAX(GR_DATE) AS LAST_GR_DATE,
           MAX(COMP_NAME) AS COMP_NAME
    FROM GOODS_RECEIPT_DETAILS
    GROUP BY PART_NO
),
MI AS (
    SELECT PART_NO,
           MAX(TIME_STAMP) AS LAST_ISSUE_DATE
    FROM MATERIAL_ISSUE
    GROUP BY PART_NO
)
SELECT
    S.*,
    P.PART_NAME AS PARTNAME,
    P.UOM,
    P.TYPE,
    G.COMP_NAME,
    G.LAST_GR_DATE AS GR_DATE,
    M.LAST_ISSUE_DATE AS ISSUE_DATE
FROM STOCK S
LEFT JOIN PM P ON P.PART_NO = S.PART_ID
LEFT JOIN GRN G ON G.PART_NO = S.PART_ID
LEFT JOIN MI M ON M.PART_NO = S.PART_ID
WHERE P.TYPE != 'CONSUMABLE'";

            if (!string.IsNullOrEmpty(companyCode))
            {
                filters.Add("G.COMP_NAME = @CompanyCode");
            }
            if (!string.IsNullOrEmpty(partNo))
            {
                filters.Add("S.PART_ID = @PartNo");
            }
            if (filters.Count > 0)
            {
                query += " AND " + string.Join(" AND ", filters); // ✅ Append filters using AND since WHERE already exists
            }
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(companyCode))
                {
                    cmd.Parameters.AddWithValue("@CompanyCode", companyCode);
                }
                if (!string.IsNullOrEmpty(partNo))
                {
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                }
                try
                {
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            GridDetail.DataSource = ds;
                            GridDetail.DataBind();
                        }
                        else
                        {
                            DataTable dt = ds.Tables[0];
                            dt.Rows.Add(dt.NewRow());
                            GridDetail.DataSource = dt;
                            GridDetail.DataBind();
                            int columnCount = GridDetail.Rows[0].Cells.Count;
                            GridDetail.Rows[0].Cells.Clear();
                            GridDetail.Rows[0].Cells.Add(new TableCell
                            {
                                ColumnSpan = columnCount,
                                Text = "No Records Found"
                            });
                        }
                    }
                    GridDetail.UseAccessibleHeader = true;
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                catch (Exception ex)
                {
                    lbalert.Text = "Error fetching data: " + ex.Message;
                    lbalert.ForeColor = System.Drawing.Color.Red;
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlCompanyCode.SelectedIndex = 0;
            ddlPartNoName.SelectedIndex = 0;
            GridDetail.DataSource = null;
            GridDetail.DataBind();
            lbalert.Text = "";
        }
    }
}