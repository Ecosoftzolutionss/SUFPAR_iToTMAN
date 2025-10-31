using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls.Primitives;

namespace IERP
{
    public partial class PURCHASE_REPORT : System.Web.UI.Page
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
                BindparttypeDropdown();
                BindpartdepartDropdown();
            }
            
        }
        public void company()
        {
            con.Open();
            SqlCommand com2 = new SqlCommand(
                "SELECT DISTINCT PART_NO, PART_NAME, (PART_NO + ' | ' + PART_NAME) AS DisplayText FROM PART_MASTER", con);
            SqlDataAdapter sda2 = new SqlDataAdapter(com2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            // Bind the dropdown list
            ddlcomid.DataSource = dt2;
            ddlcomid.DataTextField = "DisplayText"; // Combined Part No and Name
            ddlcomid.DataValueField = "PART_NO";    // Set value to Part No
            ddlcomid.DataBind();
            con.Close();
        }
        protected void BindparttypeDropdown()
        {
            string query = "SELECT PR_TYPE FROM PR GROUP BY PR_TYPE";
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
                    ddlparttype.DataTextField = "PR_TYPE";
                    ddlparttype.DataValueField = "PR_TYPE";
                    ddlparttype.DataBind();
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
            ddlparttype.Items.Insert(0, new ListItem("Select", ""));
        }
        protected void BindpartdepartDropdown()
        {
            string query = "SELECT DISTINCT DEPARTMENT  FROM BUDGET_MASTER";

            using (SqlCommand com2 = new SqlCommand(query, con))
            {
                using (SqlDataAdapter sda2 = new SqlDataAdapter(com2))
                {
                    DataTable dt2 = new DataTable();
                    sda2.Fill(dt2);

                    if (dt2.Rows.Count > 0)
                    {
                        ddldepart.DataSource = dt2;
                        ddldepart.DataTextField = "DEPARTMENT";
                        ddldepart.DataValueField = "DEPARTMENT";
                        ddldepart.DataBind();
                    }
                }
            }

            // Optionally, add a default selection
            ddldepart.Items.Insert(0, new ListItem("Select Department", ""));
            //    string query = "SELECT  DIVISION_NAME  FROM DEPARTMENT_NAME";

            //    using (SqlCommand com2 = new SqlCommand(query, con))
            //    {
            //        using (SqlDataAdapter sda2 = new SqlDataAdapter(com2))
            //        {
            //            DataTable dt2 = new DataTable();
            //            sda2.Fill(dt2);

            //            if (dt2.Rows.Count > 0)
            //            {
            //            ddldepart.DataSource = dt2;
            //            ddldepart.DataTextField = "DIVISION_NAME";
            //            ddldepart.DataValueField = "DIVISION_NAME";
            //            ddldepart.DataBind();
            //            }
            //        }
            //    }


            //// Optionally, add a default selection
            //ddldepart.Items.Insert(0, new ListItem("Select Division", ""));
        }
        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select *  From PR  ORDER BY ID DESC ", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            System.Data.DataSet ds = new System.Data.DataSet();
            da.Fill(ds);
            con.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridDetail.DataSource = ds;
                GridDetail.DataBind();
                GridDetail.Visible = true;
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
            return;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string prNo = txtusername.Text.Trim();
            string partName = lblpartname.Text;
            string partType = ddlparttype.SelectedValue;
            string division = ddldepart.SelectedValue;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;


            //        string query = @"
            //SELECT DISTINCT
            //    PR.ID, 
            //    PR.PR_NO,  
            //    PR.PR_TYPE,   
            //    PR.PR_PART_NO,   
            //    PR.PR_PART_NAME, 
            //    PR.PR_BALQTY,
            //    PR.PR_STATUS,
            //    PART_MASTER.SPECIFICATION,   
            //    PART_MASTER.type,    
            //    PR.PR_QTY,   
            //    PR.PR_USERSTAMP,   
            //    PR.PR_DEPARTMENT, 
            //    PR.PR_TIMESTAMP,  
            //    PR.PR_UOM
            //FROM PR
            //JOIN PART_MASTER
            //    ON PR.PR_PART_NO = PART_MASTER.PART_NO
            //   AND PART_MASTER.TIME_STAMP = (
            //       SELECT MAX(TIME_STAMP)
            //       FROM PART_MASTER PM
            //       WHERE PM.PART_NO = PART_MASTER.PART_NO
            //   )
            //WHERE 1 = 1";

            string query = @"  SELECT DISTINCT
    PR.ID, 
    PR.PR_NO,  
    PR.PR_TYPE,   
    PR.PR_PART_NO,   
    PR.PR_PART_NAME, 
    PR.PR_BALQTY,
    PR.PR_STATUS,(SELECT TOP 1 TYPE FROM PART_MASTER  WHERE PART_NO = PR.PR_PART_NO   ORDER BY TYPE) AS TYPE,   
    PR.PR_QTY,   
    PR.PR_USERSTAMP,   
    PR.PR_DEPARTMENT, 
 PR.PR_DIVISION, 
    PR.PR_TIMESTAMP,  
    PR.PR_UOM
FROM PR   
WHERE 1 = 1";

            //string query = "SELECT DISTINCT PR.ID, PR.PR_NO,  PR.PR_TYPE,   PR.PR_PART_NO,   PR.PR_PART_NAME,PR.PR_QTY,   PR.PR_USERSTAMP,   PR.PR_DEPARTMENT, PR.PR_TIMESTAMP,  PR.PR_UOM FROM PR  WHERE 1=1";

            if (!string.IsNullOrEmpty(prNo))
            {
                query += " AND PR.PR_NO='" + prNo + "'";
            }
            if (!string.IsNullOrEmpty(partName))
            {
                query += " AND PR.PR_PART_NAME ='" + partName + "'";
            }
            if (!string.IsNullOrEmpty(division))
            {
                query += " AND PR.PR_DEPARTMENT ='" + division + "'";
            }
            if (!string.IsNullOrEmpty(partType))
            {
                query += " AND PR.PR_TYPE='" + partType + "'";
            }
            //if (!string.IsNullOrEmpty(partType))
            //{
            //    query += " AND PR.PR_TYPE = '" + partType + "'";
            //}
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                // Parse and format dates
                DateTime fromDateTime, toDateTime;
                if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                {
                    string formattedFromDate = fromDateTime.ToString("yyyy-MM-dd 00:00:00");
                    string formattedToDate = toDateTime.ToString("yyyy-MM-dd 23:59:59");
                    query += $" AND PR.PR_TIMESTAMP BETWEEN '{formattedFromDate}' AND '{formattedToDate}'";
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
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PURCHASE_REPORT.aspx");
        }

        protected void ddlcomid_SelectedIndexChanged(object sender, EventArgs e)
        {
            String[] str = ddlcomid.SelectedItem.ToString().Split('|');
            String str1 = str[0].Trim(); //vendor code
            String str2 = str[1].Trim(); //name
            lblpartno.Text = str1;
            lblpartname.Text = str2;
        }
    }
}