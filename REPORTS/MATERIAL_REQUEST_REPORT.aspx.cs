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
    public partial class MATERIAL_REQUEST_REPORT : System.Web.UI.Page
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
                //BindDepartment(); 

                //BindparttypeDropdown();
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
        //protected void BindparttypeDropdown()
        //{
        //    string query = "SELECT distinct type FROM PART_MASTER ";
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        try
        //        {
        //            con.Open();
        //            SqlDataReader reader = cmd.ExecuteReader();

        //            DataTable dt = new DataTable();
        //            dt.Load(reader);

        //            // Bind Department Dropdown
        //            ddlparttype.DataSource = dt;
        //            ddlparttype.DataTextField = "type";
        //            ddlparttype.DataValueField = "type";
        //            ddlparttype.DataBind();


        //        }
        //        catch (Exception ex)
        //        {
        //            // Handle exceptions
        //            Console.WriteLine(ex.Message);
        //        }
        //        finally
        //        {
        //            con.Close();
        //        }

        //    }

        //    // Add default "Select" option to both dropdowns
        //    ddlparttype.Items.Insert(0, new ListItem("Select", ""));
        //}

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //string department = ddlDepartment.SelectedValue;

            // Get filter values
            string partNo = ddlPartNoName.Text.Trim();
            //string parttype = ddlparttype.Text;
            string wono = txtwono.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            // Build the SQL query based on the filters
            //sfup
            //string query = "SELECT ID,MATREQ_NO,MATREQ_DATE,WO_NO,PART_NO,PART_NAME,REQ_OTY,USER_STAMP,LINE,ISSUE_DATE FROM MATERIAL_REQUEST  WHERE 1=1";
            string query = @"
SELECT 
    MR.ID,
    MR.MATREQ_NO,
    MR.MATREQ_DATE,
    MR.WO_NO,
    MR.PART_NO,
    MR.PART_NAME,
    MR.REQ_OTY,
    MR.USER_STAMP
FROM MATERIAL_REQUEST MR
WHERE 1 = 1";
//done
            // Add conditions based on the filters
            if (!string.IsNullOrEmpty(partNo))
            {
                query += " AND PART_NO='" + partNo + "'";
            }
            //if (!string.IsNullOrEmpty(parttype))
            //{
            //    query += " AND (SELECT TOP 1 type FROM PART_MASTER WHERE PART_NO = GRD.PART_NO) ='" + parttype + "'";
            //}
            if (!string.IsNullOrEmpty(wono))
            {
                query += " AND WO_NO = '" + wono + "'";
            }
// 
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND MATREQ_DATE BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
                }
                else
                {
                    // Handle invalid date input
                    Console.WriteLine("Invalid date format.");
                    return;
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
        //private void BindDepartment()
        //{
        //    using (SqlConnection con = new SqlConnection(
        //        ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //    {
        //        string query = "SELECT DEPT_NAME FROM DEPARTMENT_MASTER ORDER BY DEPT_NAME";

        //        using (SqlDataAdapter da = new SqlDataAdapter(query, con))
        //        {
        //            DataTable dt = new DataTable();
        //            da.Fill(dt);

        //            ddlDepartment.DataSource = dt;
        //            ddlDepartment.DataTextField = "DEPT_NAME";
        //            ddlDepartment.DataValueField = "DEPT_NAME";
        //            ddlDepartment.DataBind();
        //        }
        //    }

        //    ddlDepartment.Items.Insert(0, new ListItem("Select Department", ""));
        //}

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("MATERIAL_REQUEST_REPORT.aspx");
        }

    }
}