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
    public partial class STOCK_LEDGER_REPORT : System.Web.UI.Page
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
            try
            {
                string _con_Str = System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
                List<string> filters = new List<string>();
                string prNo = ddlPartNoName.SelectedValue.Trim();
                string partType = ddlparttype.SelectedValue.Trim();
                string query = "";

                // 🟢 NEW DATE FILTERS
                string fromDate = txtFromDate.Text.Trim();
                string toDate = txtToDate.Text.Trim();

                // Base Query
                query = @"
WITH PM AS (
    SELECT * FROM (
        SELECT PART_NO, PART_NAME, TYPE,
               ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY PART_NO) AS rn
        FROM PART_MASTER
    ) t
    WHERE rn = 1
)
SELECT S.PART_NO,
       P.PART_NAME,
       P.TYPE,
       S.OPENING_STOCK_QTY,
       S.RECEIPT_QTY,
       S.ISSUED_QTY,
       S.RETURN_QTY,
       S.CLOSING_QTY,
       S.TIMESTAMP
FROM STOCK_LEDGER S
LEFT JOIN PM P ON P.PART_NO = S.PART_NO
WHERE P.TYPE != 'CONSUMABLE'";

                // Filters
                if (!string.IsNullOrEmpty(prNo))
                    filters.Add("P.PART_NO = @PartNo");
                if (!string.IsNullOrEmpty(partType))
                    filters.Add("P.TYPE = @PartType");
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    filters.Add("CAST(S.TIMESTAMP AS DATE) BETWEEN @FromDate AND @ToDate");
                else if (!string.IsNullOrEmpty(fromDate))
                    filters.Add("CAST(S.TIMESTAMP AS DATE) >= @FromDate");
                else if (!string.IsNullOrEmpty(toDate))
                    filters.Add("CAST(S.TIMESTAMP AS DATE) <= @ToDate");

                if (filters.Count > 0)
                    query += " AND " + string.Join(" AND ", filters);

                query += " ORDER BY S.TIMESTAMP ASC";
               
                using (SqlConnection con = new SqlConnection(_con_Str))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(prNo))
                            cmd.Parameters.AddWithValue("@PartNo", prNo);
                        if (!string.IsNullOrEmpty(partType))
                            cmd.Parameters.AddWithValue("@PartType", partType);
                        if (!string.IsNullOrEmpty(fromDate))
                            cmd.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(fromDate).Date);
                        if (!string.IsNullOrEmpty(toDate))
                            cmd.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(toDate).Date);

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
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + ex.Message);
            }
        }




        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("STOCK_LEDGER_REPORT.aspx");
        }
    }
}