using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class PURCHASE_ORDER_REPORT : System.Web.UI.Page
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
                company();
                BindPartNoName();
                BindparttypeDropdown();

                // Auto bind data if fromDate and toDate are passed
                if (!string.IsNullOrEmpty(Request.QueryString["fromDate"]) &&
                    !string.IsNullOrEmpty(Request.QueryString["toDate"]))
                {
                    DateTime fromDate = Convert.ToDateTime(Request.QueryString["fromDate"]);
                    DateTime toDate = Convert.ToDateTime(Request.QueryString["toDate"]);
                    txtFromDate.Text = fromDate.ToString("yyyy-MM-dd");
                    txtToDate.Text = toDate.ToString("yyyy-MM-dd");
                    btnSearch_Click(null, null);
                }
                // Fallback for year and month
                else if (!string.IsNullOrEmpty(Request.QueryString["year"]) &&
                         !string.IsNullOrEmpty(Request.QueryString["month"]))
                {
                    int selectedYear = Convert.ToInt32(Request.QueryString["year"]);
                    int selectedMonth = Convert.ToInt32(Request.QueryString["month"]);
                    DateTime fromDate = new DateTime(selectedYear, selectedMonth, 1);
                    DateTime toDate = fromDate.AddMonths(1).AddDays(-1);
                    txtFromDate.Text = fromDate.ToString("yyyy-MM-dd");
                    txtToDate.Text = toDate.ToString("yyyy-MM-dd");
                    btnSearch_Click(null, null);
                }
            }
        }

        public void company()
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

                    dt.Columns.Add("DisplayText", typeof(string), "COMP_ID + ' | ' + COMP_NAME");
                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "DisplayText";
                    ddlcomidname.DataValueField = "COMP_ID";
                    ddlcomidname.DataBind();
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
            string query = "SELECT DISTINCT PART_NO, PART_NAME FROM PART_MASTER WHERE PART_NO IS NOT NULL AND PART_NAME IS NOT NULL";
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
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void BindparttypeDropdown()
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
                    Utilities.LogErrors(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        //        protected void btnSearch_Click(object sender, EventArgs e)
        //        {
        //            string partNo = ddlPartNoName.Text.Trim();
        //            string parttype = ddlparttype.Text;
        //            string fromDate = txtFromDate.Text;
        //            string toDate = txtToDate.Text;

        //            List<string> selectedCompanies = new List<string>();
        //            foreach (ListItem item in ddlcomidname.Items)
        //            {
        //                if (item.Selected)
        //                {
        //                    selectedCompanies.Add(item.Value);
        //                }
        //            }

        //            string query = @"
        //SELECT 
        //    ID,
        //    PO_COMPANYID AS COMPANY_ID,
        //    PO_COMPANYNAME AS COMP_NAME,
        //    PO_NO,
        //    PO_DATE,
        //    PO_PART_NO AS PART_NO,
        //PO_PART_NAME AS PART_NAME,
        //    PO_QTY,
        //    PO_BALQTY
        //FROM PURCHASE_ORDERDETAILS
        //WHERE 1=1 AND PO_STATUS != 'Deactivated'";   // ✅ start with WHERE 1=1

        //            if (!string.IsNullOrEmpty(partNo))
        //            {
        //                query += " AND PO_PART_NO = @PartNo";
        //            }
        //            if (!string.IsNullOrEmpty(parttype))
        //            {
        //                query += " AND (SELECT TOP 1 TYPE FROM PART_MASTER WHERE PART_NO = PO_PART_NO) = @PartType";
        //            }
        //            if (selectedCompanies.Any())
        //            {
        //                string companyIds = string.Join("','", selectedCompanies);
        //                query += " AND PO_COMPANYID IN ('" + companyIds + "')";
        //            }
        //            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
        //            {
        //                DateTime fromDateTime, toDateTime;
        //                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
        //                {
        //                    query += " AND CAST(PO_DATE AS DATE) BETWEEN @FromDate AND @ToDate";
        //                }
        //            }

        //            using (SqlCommand cmd = new SqlCommand(query, con))
        //            {
        //                try
        //                {
        //                    if (!string.IsNullOrEmpty(partNo))
        //                    {
        //                        cmd.Parameters.AddWithValue("@PartNo", partNo);
        //                    }
        //                    if (!string.IsNullOrEmpty(parttype))
        //                    {
        //                        cmd.Parameters.AddWithValue("@PartType", parttype);
        //                    }
        //                    if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
        //                    {
        //                        DateTime fromDateTime, toDateTime;
        //                        if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
        //                        {
        //                            cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
        //                            cmd.Parameters.AddWithValue("@ToDate", toDateTime);
        //                        }
        //                    }

        //                    con.Open();
        //                    SqlDataAdapter da = new SqlDataAdapter(cmd);
        //                    DataSet ds = new DataSet();
        //                    da.Fill(ds);

        //                    GridDetail.ShowHeaderWhenEmpty = true;
        //                    GridDetail.DataSource = ds;
        //                    GridDetail.DataBind();

        //                    if (ds.Tables[0].Rows.Count == 0)
        //                    {
        //                        GridViewRow row = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Normal);
        //                        TableCell cell = new TableCell();
        //                        cell.ColumnSpan = GridDetail.Columns.Count;
        //                        cell.Text = "No Records Found";
        //                        cell.HorizontalAlign = HorizontalAlign.Center;
        //                        row.Cells.Add(cell);
        //                        GridDetail.Controls[0].Controls.Add(row);
        //                    }

        //                    GridDetail.UseAccessibleHeader = true;
        //                    if (GridDetail.HeaderRow != null)
        //                    {
        //                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    Utilities.LogErrors(ex);
        //                }
        //                finally
        //                {
        //                    con.Close();
        //                }
        //            }
        //        }

        //sufpar
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string partNo = ddlPartNoName.Text.Trim();
            string parttype = ddlparttype.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            List<string> selectedCompanies = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    selectedCompanies.Add(item.Value);
                }
            }

          
            string query = @"
       SELECT 
    pod.ID,
    pod.PO_COMPANYID AS COMPANY_ID,
    pod.PO_COMPANYNAME AS COMP_NAME,
    pod.PO_NO,
    pod.PO_DATE,
    pod.PO_PART_NO AS PART_NO,
    pod.PO_PART_NAME AS PART_NAME,
    pod.PO_QTY,
    pod.PO_BALQTY,
    pod.PO_STATUS,              -- ✅ ADD THIS
    po.PO_NET_AMT AS Value
FROM PURCHASE_ORDERDETAILS pod
LEFT JOIN PURCHASE_ORDER po 
    ON pod.PO_NO = po.PO_NO
WHERE 1=1
";

            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND pod.PO_PART_NO = @PartNo";
            }
            if (!string.IsNullOrEmpty(parttype))
            {
                query += " AND (SELECT TOP 1 TYPE FROM PART_MASTER WHERE PART_NO = pod.PO_PART_NO) = @PartType";
            }
            if (selectedCompanies.Any())
            {
                string companyIds = string.Join("','", selectedCompanies);
                query += " AND pod.PO_COMPANYID IN ('" + companyIds + "')";
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    query += " AND CAST(pod.PO_DATE AS DATE) BETWEEN @FromDate AND @ToDate";
                }
            }

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                    }
                    if (!string.IsNullOrEmpty(parttype))
                    {
                        cmd.Parameters.AddWithValue("@PartType", parttype);
                    }
                    if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    {
                        DateTime fromDateTime, toDateTime;
                        if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                        {
                            cmd.Parameters.AddWithValue("@FromDate", fromDateTime);
                            cmd.Parameters.AddWithValue("@ToDate", toDateTime);
                        }
                    }

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    GridDetail.ShowHeaderWhenEmpty = true;
                    // bind the first DataTable explicitly (clearer)
                    if (ds.Tables.Count > 0)
                    {
                        GridDetail.DataSource = ds.Tables[0];
                    }
                    else
                    {
                        GridDetail.DataSource = null;
                    }
                    GridDetail.DataBind();

                    if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    {
                        GridViewRow row = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Normal);
                        TableCell cell = new TableCell();
                        cell.ColumnSpan = GridDetail.Columns.Count;
                        cell.Text = "No Records Found";
                        cell.HorizontalAlign = HorizontalAlign.Center;
                        row.Cells.Add(cell);
                        GridDetail.Controls[0].Controls.Add(row);
                    }

                    GridDetail.UseAccessibleHeader = true;
                    if (GridDetail.HeaderRow != null)
                    {
                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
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

       


        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PURCHASE_ORDER_REPORT.aspx");
        }
    }
}