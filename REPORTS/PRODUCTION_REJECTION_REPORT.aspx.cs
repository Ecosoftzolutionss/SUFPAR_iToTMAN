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
    public partial class PRODUCTION_REJECTION_REPORT : System.Web.UI.Page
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
                BindPartTypeDropdown();
            }
        }

        private void BindPartNoName()
        {
            string query = "SELECT DISTINCT SUBPART_NO, SUBPART_NO FROM PART_MASTER WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");
                    ddlPartNoName.DataSource = dt;
                    ddlPartNoName.DataTextField = "DisplayText";
                    ddlPartNoName.DataValueField = "PART_NO";
                    ddlPartNoName.DataBind();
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

        private void BindPartTypeDropdown()
        {
            string query = "SELECT DISTINCT type FROM PART_MASTER";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    ddlparttype.DataSource = dt;
                    ddlparttype.DataTextField = "type";
                    ddlparttype.DataValueField = "type";
                    ddlparttype.DataBind();
                    ddlparttype.Items.Insert(0, new ListItem("Select", ""));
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
            string partNo = ddlPartNoName.SelectedValue.Trim();
            string partType = ddlparttype.SelectedValue.Trim();
            string woNo = txtwono.Text.Trim();
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            string query = @"
SELECT DISTINCT
    PR.ID,
    PR.WORK_ORDER_NO,
    PR.SUBPART_NO,
    PR.SUBPART_NAME,
    PR.REJECTED_QTY,
PR.TIME_STMAP,
    PR.REMARKS
FROM PRODUCTION_REJECT PR
LEFT JOIN PART_MASTER PM ON PR.SUBPART_NO = PM.PART_NO
WHERE PR.STATUS = 'Approval'";

            List<string> conditions = new List<string>();
            if (!string.IsNullOrEmpty(partNo))
            {
                conditions.Add("PR.SUBPART_NO = @PartNo");
            }
            if (!string.IsNullOrEmpty(partType))
            {
                conditions.Add("PM.type = @PartType");
            }
            if (!string.IsNullOrEmpty(woNo))
            {
                conditions.Add("PR.WORK_ORDER_NO = @WoNo");
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    conditions.Add("PR.TIME_STMAP BETWEEN @FromDate AND @ToDate");
                }
            }

            if (conditions.Count > 0)
            {
                query += " AND " + string.Join(" AND ", conditions);
            }

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(partNo))
                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                if (!string.IsNullOrEmpty(partType))
                    cmd.Parameters.AddWithValue("@PartType", partType);
                if (!string.IsNullOrEmpty(woNo))
                    cmd.Parameters.AddWithValue("@WoNo", woNo);
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    DateTime fromDateTime, toDateTime;
                    if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
                        cmd.Parameters.AddWithValue("@ToDate", toDateTime);
                    }
                }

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
            Response.Redirect("PRODUCTION_REJECTION_REPORT.aspx");
        }
    }
}