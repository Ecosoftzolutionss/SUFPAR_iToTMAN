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

namespace IERP.REPORTS
{
    public partial class CUSTOMERTRIPINVOICE : System.Web.UI.Page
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
                tranname();
                vechno();
                company();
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
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        public void tranname()
        {
            string query = "SELECT distinct TRANS_ID FROM VEHICLE_MASTER ";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Bind Department Dropdown
                    ddltransname.DataSource = dt;
                    ddltransname.DataTextField = "TRANS_ID";
                    ddltransname.DataValueField = "TRANS_ID";
                    ddltransname.DataBind();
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
            ddltransname.Items.Insert(0, new ListItem("Select", ""));
        }
        protected void vechno()
        {
            string query = "SELECT VEHICLE_NO FROM VEHICLE_MASTER ";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    // Bind Department Dropdown
                    ddlvecNoName.DataSource = dt;
                    ddlvecNoName.DataTextField = "VEHICLE_NO";
                    ddlvecNoName.DataValueField = "VEHICLE_NO";
                    ddlvecNoName.DataBind();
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
            ddlvecNoName.Items.Insert(0, new ListItem("Select", ""));
        }


        protected void Search_Click(object sender, EventArgs e)
        {

            {
                string fromDate = txtFromDate.Text;
                string toDate = txtToDate.Text;
                //var selectedCompanies = Request.Form[ddlcomidname.UniqueID]?.Split(',').Select(id => id.Trim()).ToList() ?? new List<string>();
                List<string> selectedtrans = new List<string>();
                foreach (ListItem item in ddltransname.Items)
                {
                    if (item.Selected)
                    {
                        selectedtrans.Add(item.Value);
                    }
                }

                List<string> selectedvec = new List<string>();
                foreach (ListItem item in ddlvecNoName.Items)
                {
                    if (item.Selected)
                    {
                        selectedvec.Add(item.Value);
                    }
                }

                List<string> selectedCompanies = new List<string>();
                foreach (ListItem item in ddlcomidname.Items)
                {
                    if (item.Selected)
                    {
                        selectedCompanies.Add(item.Value);
                    }
                }

                String query = "SELECT  COMP_ID,COMP_NAME,VEHICLE_NO,TRANS_NAME,INVOICE_ID,TIME_STAMP  FROM [GATE_ENTRY]  WHERE (TRANS_NAME !='' AND TRANS_NAME IS NOT NULL) AND  1=1";

                if (selectedCompanies.Any())
                {
                    // Use IN clause to filter by multiple company IDs
                    string companyIds = string.Join("','", selectedCompanies);
                    query += " AND COMP_ID IN ('" + companyIds + "')";
                }
                if (selectedtrans.Any())
                {
                    // Use IN clause to filter by multiple company IDs
                    string trans = string.Join("','", selectedtrans);
                    query += " AND TRANS_NAME IN ('" + trans + "')";
                }


                if (selectedvec.Any())
                {
                    // Use IN clause to filter by multiple company IDs
                    string veh = string.Join("','", selectedvec);
                    query += " AND VEHICLE_NO IN ('" + veh + "')";
                }
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    // Parse and format dates
                    DateTime fromDateTime, toDateTime;
                    if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                    {
                        string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        string formattedToDate = toDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        query += $" AND TIME_STAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
                    }
                    else
                    {
                        // Handle invalid date input
                        Console.WriteLine("Invalid date format.");
                        return;
                    }
                }
               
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
                        Utilities.LogErrors(ex);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            Response.Redirect("CUSTOMERTRIPINVOICE.aspx");
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                object invoiceIdObj = DataBinder.Eval(e.Row.DataItem, "INVOICE_ID");

                if (invoiceIdObj != null && invoiceIdObj.ToString() == "0")
                {
                    // Hide the row if INVOICE_ID is 0
                    e.Row.Visible = false;
                }
            }
        }
    }
}