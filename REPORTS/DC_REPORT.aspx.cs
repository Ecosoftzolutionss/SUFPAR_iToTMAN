using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP
{
    public partial class DC_REPORT : System.Web.UI.Page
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
                BindPartTypeDropdown();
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

                    // Add a new column to concatenate PART_ID and PART_NAME
                    dt.Columns.Add("DisplayText", typeof(string), "COMP_ID + ' | ' + COMP_NAME");

                    // Bind the concatenated string to the DropDownList
                    ddlcomidname.DataSource = dt;
                    ddlcomidname.DataTextField = "DisplayText";  // Display the concatenated PART_ID and PART_NAME
                    ddlcomidname.DataValueField = "COMP_ID";    // Use PART_ID as the value for each item in the dropdown
                    ddlcomidname.DataBind();

                    // Insert a default "Select" option at the top of the dropdown
                    //ddlcomidname.Items.Insert(0, new ListItem("Select Company", ""));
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
                    ddlparttype.Items.Insert(0, new ListItem("Select Part Type", ""));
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
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            List<string> companyIds = new List<string>();
            foreach (ListItem item in ddlcomidname.Items)
            {
                if (item.Selected)
                {
                    companyIds.Add(item.Value);
                }
            }

            string query = @"
                SELECT DISTINCT
                    DC.ID,
                    DC.DC_NO,
                    DC.DC_DATE,
                    DC.DC_TYPE,
                    DC.COMPANY_ID,
                    DCD.PART_NO,
                    DCD.PART_NAME,
                    DCD.UOM,
                    DCD.QTY,
                    DCD.HSN_CODE,
                    DCD.ASS_VALUE,
                    DCD.SGST_PER,
                    DCD.CGST_PER,
                    DCD.IGST_PER,
                    DCD.SGST_RATE,
                    DCD.CGST_RATE,
                    DCD.IGST_RATE,
                    DCD.NET_AMT,
                    PM.type AS TYPE,
                    DC.VEHICLE_NO,
                    DC.REQUEST_PER,
                    DC.RESPONSE_PER
                FROM DC
                LEFT JOIN DC_DETAILS DCD ON DC.DC_NO = DCD.DC_NO
                LEFT JOIN PART_MASTER PM ON DCD.FG_NO = PM.PART_NO
                WHERE DC.STATUS = 'DC'";

            List<string> conditions = new List<string>();
            if (!string.IsNullOrEmpty(partNo))
            {
                conditions.Add("DCD.FG_NO = @PartNo");
            }
            if (!string.IsNullOrEmpty(partType))
            {
                conditions.Add("PM.type = @PartType");
            }
            if (companyIds.Count > 0)
            {
                conditions.Add("DC.COMPANY_ID IN (" + string.Join(",", companyIds.Select((_, i) => "@CompanyID" + i)) + ")");
            }
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    conditions.Add("TRY_CAST(DC.DC_DATE AS DATE) BETWEEN @FromDate AND @ToDate");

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
                if (companyIds.Count > 0)
                {
                    for (int i = 0; i < companyIds.Count; i++)
                    {
                        cmd.Parameters.AddWithValue("@CompanyID" + i, companyIds[i]);
                    }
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
            Response.Redirect("DC_REPORT.aspx");
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Placeholder for any row-bound logic, e.g., formatting or calculations
        }
    }
}