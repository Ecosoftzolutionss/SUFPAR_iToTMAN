using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace IERP
{
    public partial class PRODUCTION_ENTRY_REPORT : System.Web.UI.Page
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
                BindProcessNameDropdown();
            }
        }

        private void BindProcessNameDropdown()
        {
            string query = "SELECT DISTINCT Process FROM [tbl_WorkOrder] WHERE Process IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    ddlProcessName.DataSource = dt;
                    ddlProcessName.DataTextField = "Process";
                    ddlProcessName.DataValueField = "Process";
                    ddlProcessName.DataBind();
                    ddlProcessName.Items.Insert(0, new ListItem("Select Process", ""));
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
            string woNo = txtwono.Text.Trim();
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            string processName = ddlProcessName.SelectedValue.Trim();

            string query = @"
SELECT 
    ID,
    WO_NO,
    TimeStamp,
    Item_No,
    item_name,
    QuantitytoProduce,
    BOM_NO,
    Process,
    STATUS,
    UserStamp
FROM [tbl_WorkOrder]
WHERE 1=1";

            List<string> conditions = new List<string>();
            if (!string.IsNullOrEmpty(woNo))
            {
                conditions.Add("TRIM(WO_NO) = @WoNo");
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    conditions.Add("TimeStamp BETWEEN @FromDate AND @ToDate");
                }
            }
            if (!string.IsNullOrEmpty(processName))
            {
                conditions.Add("Process = @ProcessName");
            }

            if (conditions.Count > 0)
            {
                query += " AND " + string.Join(" AND ", conditions);
            }

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(woNo))
                    cmd.Parameters.AddWithValue("@WoNo", woNo.Trim());
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    DateTime fromDateTime, toDateTime;
                    if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
                        cmd.Parameters.AddWithValue("@ToDate", toDateTime.Date.AddHours(23).AddMinutes(59).AddSeconds(59).AddMilliseconds(999));
                    }
                }
                if (!string.IsNullOrEmpty(processName))
                    cmd.Parameters.AddWithValue("@ProcessName", processName);

                try
                {
                    con.Open();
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
                catch (Exception ex)
                {
                    lbalert.Text = "Error: " + ex.Message;
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PRODUCTION_ENTRY_REPORT.aspx");
        }
    }
}