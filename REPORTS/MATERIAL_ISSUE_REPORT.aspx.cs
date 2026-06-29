using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace IERP
{
    public partial class MATERIAL_ISSUE_REPORT : System.Web.UI.Page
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
                BindPartNoName();
                BindparttypeDropdown();

                if (!string.IsNullOrEmpty(Request.QueryString["fromDate"]) &&
            !string.IsNullOrEmpty(Request.QueryString["toDate"]))
                {
                    DateTime fromDate = Convert.ToDateTime(Request.QueryString["fromDate"]);
                    DateTime toDate = Convert.ToDateTime(Request.QueryString["toDate"]);
                    txtFromDate.Text = fromDate.ToString("yyyy-MM-dd");
                    txtToDate.Text = toDate.ToString("yyyy-MM-dd");
                    btnSearch_Click(null, null);
                }
            }
        }
        private void BindPartNoName()
        {
            // SQL query to fetch PART_ID and PART_NAME from PART_MASTER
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
                    ddlPartNoName.DataValueField = "PART_NO";
                    //ddlPartNoName.DataValueField = "PART_NAME";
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
        protected void BindparttypeDropdown()
        {
            string query = "SELECT distinct type FROM PART_MASTER ";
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
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            // Add default "Select" option to both dropdowns
            ddlparttype.Items.Insert(0, new ListItem("Select", ""));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Get filter values
            string partNo = ddlPartNoName.Text.Trim();
            string parttype = ddlparttype.Text;
            string wono = txtwono.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            // Build the SQL query based on the filters
            string query = @"
;WITH LatestPart AS (
    SELECT PM.PART_NO, PM.SPECIFICATION, PM.TYPE
    FROM PART_MASTER PM
    INNER JOIN (
        SELECT PART_NO, MAX(TIME_STAMP) AS MAX_TS
        FROM PART_MASTER
        GROUP BY PART_NO
    ) X 
        ON PM.PART_NO = X.PART_NO 
       AND PM.TIME_STAMP = X.MAX_TS
)
SELECT DISTINCT
    MI.ID,  
    MI.MATREQ_NO,  
    MI.TIME_STAMP,  
    MI.STATUS,  
    MR.MATREQ_DATE,  
    MR.WO_NO,  
    MI.PART_NO,  
    MI.PART_NAME,  
    LP.SPECIFICATION,  
    LP.TYPE,  
    MI.ISSUED_QTY,  
    MI.USER_STAMP,
    MI.BATCH_NO,
    MI.ISSUE_DATE,
    MI.[LINE],
    MI.[MS_NO],
    MI.[ISSUED_KGS],
    MI.[GR_NO]
FROM MATERIAL_ISSUE MI
LEFT JOIN MATERIAL_REQUEST MR 
    ON MI.MATREQ_NO = MR.MATREQ_NO
LEFT JOIN LatestPart LP 
    ON MI.PART_NO = LP.PART_NO
WHERE 1 = 1
  AND MI.MATREQ_NO NOT LIKE '%PHYSICAL%'
";

            // Add conditions based on the filters
            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND MI.PART_NO = '" + partNo + "'";
            }
            if (!string.IsNullOrEmpty(parttype))
            {
                query += " AND LP.TYPE = '" + parttype + "'";
            }
            if (!string.IsNullOrEmpty(wono))
            {
                query += " AND MR.WO_NO = '" + wono + "'";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND MI.TIME_STAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
                }
            }

            // Create a command and add parameters
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    System.Data.DataSet ds = new System.Data.DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        GridDetail.DataSource = ds;
                        GridDetail.DataBind();
                    }
                    else
                    {
                        // No records found, show message
                        ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                        GridDetail.DataSource = ds;
                        GridDetail.DataBind();

                        // Merge cells to show "No Records Found" message
                        int columncount = GridDetail.Rows[0].Cells.Count;
                        GridDetail.Rows[0].Cells.Clear();
                        GridDetail.Rows[0].Cells.Add(new TableCell());
                        GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
                        GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                    }

                    GridDetail.UseAccessibleHeader = true;
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("MATERIAL_ISSUE_REPORT.aspx");
        }

    }
}