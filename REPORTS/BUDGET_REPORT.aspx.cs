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
using Microsoft.Ajax.Utilities;
using System.Windows.Controls.Primitives;

namespace IERP.REPORTS
{
    public partial class BUDGET_REPORT : System.Web.UI.Page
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
                BindpartdepartDropdown();
                BindpartdivDropdown();
            }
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
        }


        protected void BindpartdivDropdown()
        {
            string query = "SELECT DISTINCT DIVISION  FROM BUDGET_MASTER";

            using (SqlCommand com2 = new SqlCommand(query, con))
            {
                using (SqlDataAdapter sda2 = new SqlDataAdapter(com2))
                {
                    DataTable dt2 = new DataTable();
                    sda2.Fill(dt2);

                    if (dt2.Rows.Count > 0)
                    {
                        ddldiv.DataSource = dt2;
                        ddldiv.DataTextField = "DIVISION";
                        ddldiv.DataValueField = "DIVISION";
                        ddldiv.DataBind();
                    }
                }
            }

            // Optionally, add a default selection
            ddldiv.Items.Insert(0, new ListItem("Select Division", ""));
        }



        protected void btnSearch_Click(object sender, EventArgs e)
        {

            //if ( lbusername.Text == "FINANCE" || lbusername.Text == "SYSTEM" || lbusername.Text == "HRTEAM") 
            //{

            // Get filter values
            //string division = ddldepart.SelectedValue;
            //    string finyear = ddfinyear.SelectedValue;
            //    string month = ddmonth.SelectedValue;

            //    string query = "";
            //    foreach (DataControlField column in GridDetail.Columns)
            //    {
            //        if (column is BoundField boundField)
            //        {

            //            if (!string.IsNullOrEmpty(month))
            //            {

            //                if (month == "JANUARY")
            //                {
            //                    query = " SELECT BM.[ID],BM.[FIN_YEAR],BM.[DEPARTMENT],BM.[DIVISION],BM.[BUDGET],BM.[TIMESTAMP] AS BM_TIMESTAMP, BM.[USERSTAMP] AS BM_USERSTAMP, BD.[JAN_PLAN],BD.[JAN_SPE],BD.[JAN_ACTUAL],(BD.[JAN_PLAN] - BD.[JAN_ACTUAL]) AS JAN_BAL FROM [BUDGET_MASTER] BM JOIN [BUDGET_DETAILS] BD ON BM.[FIN_YEAR] = BD.[FIN_YEAR] AND BM.[DEPARTMENT] = BD.[DEPARTMENT] AND BM.[DIVISION] = BD.[DIVISION] ";
            //                    boundField.Visible = true;

            //                }
            //                else if (month == "FEBRUARY")
            //                {

            //                }
            //                else if (month == "MARCH")
            //                {

            //                }
            //                else if (month == "APRIL")
            //                {

            //                }
            //                else if (month == "MAY")
            //                {

            //                }
            //                else if (month == "JUNE")
            //                {

            //                }
            //                else if (month == "JULY")
            //                {

            //                }
            //                else if (month == "AUGUST")
            //                {

            //                }
            //                else if (month == "SEPTEMBER")
            //                {

            //                }
            //                else if (month == "OCTOBER")
            //                {

            //                }
            //                else if (month == "NOVEMBER")
            //                {

            //                }
            //                else if (month == "DECEMBER")
            //                {

            //                }

            //            }
            //        }
            //        else
            //        {

            //            // Build the SQL query based on the filters

            //            //string query = "SELECT BM.[ID],BM.[FIN_YEAR],BM.[DEPARTMENT],BM.[DIVISION],BM.[BUDGET],BM.[TIMESTAMP] AS BM_TIMESTAMP,BM.[USERSTAMP] AS BM_USERSTAMP,BD.[JAN_PLAN], BD.[FEB_PLAN], BD.[MAR_PLAN], BD.[APRIL_PLAN], BD.[MAY_PLAN], BD.[JUNE_PLAN], BD.[JULY_PLAN], BD.[AUG_PLAN], BD.[SEP_PLAN], BD.[OCT_PLAN], BD.[NOV_PLAN], BD.[DEC_PLAN],BD.[JAN_SPE], BD.[FEB_SPE], BD.[MAR_SPE], BD.[APRIL_SPE], BD.[MAY_SPE], BD.[JUNE_SPE],BD.[JULY_SPE], BD.[AUG_SPE], BD.[SEP_SPE], BD.[OCT_SPE], BD.[NOV_SPE], BD.[DEC_SPE],BD.[JAN_ACTUAL], BD.[FEB_ACTUAL], BD.[MAR_ACTUAL], BD.[APRIL_ACTUAL], BD.[MAY_ACTUAL], BD.[JUNE_ACTUAL], BD.[JULY_ACTUAL], BD.[AUG_ACTUAL], BD.[SEP_ACTUAL], BD.[OCT_ACTUAL], BD.[NOV_ACTUAL], BD.[DEC_ACTUAL], BD.[USERSTAMP] AS BD_USERSTAMP, BD.[TIMESTAMP] AS BD_TIMESTAMP FROM [BUDGET_MASTER] BM JOIN [BUDGET_DETAILS] BD ON BM.[FIN_YEAR] = BD.[FIN_YEAR] AND BM.[DEPARTMENT] = BD.[DEPARTMENT] AND BM.[DIVISION] = BD.[DIVISION] WHERE 1=1  ";

            //            query = "SELECT BM.[ID],BM.[FIN_YEAR],BM.[DEPARTMENT],BM.[DIVISION],BM.[BUDGET],BM.[TIMESTAMP] AS BM_TIMESTAMP,BM.[USERSTAMP] AS BM_USERSTAMP,BD.[JAN_PLAN], BD.[FEB_PLAN], BD.[MAR_PLAN], BD.[APRIL_PLAN], BD.[MAY_PLAN], BD.[JUNE_PLAN], BD.[JULY_PLAN], BD.[AUG_PLAN], BD.[SEP_PLAN], BD.[OCT_PLAN], BD.[NOV_PLAN], BD.[DEC_PLAN],BD.[JAN_SPE], BD.[FEB_SPE], BD.[MAR_SPE], BD.[APRIL_SPE], BD.[MAY_SPE], BD.[JUNE_SPE],BD.[JULY_SPE], BD.[AUG_SPE], BD.[SEP_SPE], BD.[OCT_SPE], BD.[NOV_SPE], BD.[DEC_SPE],BD.[JAN_ACTUAL], BD.[FEB_ACTUAL], BD.[MAR_ACTUAL], BD.[APRIL_ACTUAL], BD.[MAY_ACTUAL], BD.[JUNE_ACTUAL], BD.[JULY_ACTUAL], BD.[AUG_ACTUAL], BD.[SEP_ACTUAL], BD.[OCT_ACTUAL], BD.[NOV_ACTUAL], BD.[DEC_ACTUAL], BD.[USERSTAMP] AS BD_USERSTAMP, BD.[TIMESTAMP] AS BD_TIMESTAMP, (BD.[JAN_PLAN] - BD.[JAN_ACTUAL]) AS JAN_BAL,(BD.[FEB_PLAN] - BD.[FEB_ACTUAL]) AS FEB_BAL,(BD.[MAR_PLAN] - BD.[MAR_ACTUAL]) AS MAR_BAL,(BD.[APRIL_PLAN] - BD.[APRIL_ACTUAL]) AS APRIL_BAL,(BD.[MAY_PLAN] - BD.[MAY_ACTUAL]) AS MAY_BAL,(BD.[JUNE_PLAN]  - BD.[JUNE_ACTUAL]) AS JUNE_BAL,(BD.[JULY_PLAN]  - BD.[JULY_ACTUAL]) AS JULY_BAL,(BD.[AUG_PLAN]  - BD.[AUG_ACTUAL]) AS AUG_BAL,(BD.[SEP_PLAN]  - BD.[SEP_ACTUAL]) AS SEP_BAL,(BD.[OCT_PLAN]  - BD.[OCT_ACTUAL]) AS OCT_BAL,(BD.[NOV_PLAN]  - BD.[NOV_ACTUAL]) AS NOV_BAL,(BD.[DEC_PLAN]  - BD.[DEC_ACTUAL]) AS DEC_BAL FROM [BUDGET_MASTER] BM JOIN [BUDGET_DETAILS] BD ON BM.[FIN_YEAR] = BD.[FIN_YEAR] AND BM.[DEPARTMENT] = BD.[DEPARTMENT] AND BM.[DIVISION] = BD.[DIVISION]  WHERE 1=1";
            //        }

            //    // Add conditions based on the filters

            //if (!string.IsNullOrEmpty(division))
            //{
            //    query += " AND BD.[DEPARTMENT]='" + division + "'";
            //}
            //    if (!string.IsNullOrEmpty(finyear))
            //    {
            //        query += " AND BD.[FIN_YEAR]='" + finyear + "'";
            //    }

            //    foreach (DataControlField column in GridDetail.Columns)
            //    {
            //        if (column is BoundField boundField)
            //        {
            //            string dataField = boundField.DataField.ToUpper();

            //            if (dataField.Contains("_PLAN") || dataField.Contains("_SPE") || dataField.Contains("_ACTUAL") || dataField.Contains("_BAL"))
            //            {
            //                boundField.Visible = false;
            //            }
            //        }
            //    }

            //    // Then, show only the selected month’s columns
            //    if (!string.IsNullOrEmpty(month))
            //    {
            //        string monthPrefix = "";

            //        switch (month.ToUpper())
            //        {
            //            case "JANUARY":
            //                monthPrefix = "JAN";
            //                break;
            //            case "FEBRUARY":
            //                monthPrefix = "FEB";
            //                break;
            //            case "MARCH":
            //                monthPrefix = "MAR";
            //                break;
            //            case "APRIL":
            //                monthPrefix = "APRIL"; // Full match
            //                break;
            //            case "MAY":
            //                monthPrefix = "MAY";
            //                break;
            //            case "JUNE":
            //                monthPrefix = "JUNE";
            //                break;
            //            case "JULY":
            //                monthPrefix = "JULY";
            //                break;
            //            case "AUGUST":
            //                monthPrefix = "AUG";
            //                break;
            //            case "SEPTEMBER":
            //                monthPrefix = "SEP";
            //                break;
            //            case "OCTOBER":
            //                monthPrefix = "OCT";
            //                break;
            //            case "NOVEMBER":
            //                monthPrefix = "NOV";
            //                break;
            //            case "DECEMBER":
            //                monthPrefix = "DEC";
            //                break;
            //        }

            //        foreach (DataControlField column in GridDetail.Columns)
            //        {
            //            if (column is BoundField boundField)
            //            {
            //                if (boundField.DataField.ToUpper().StartsWith(monthPrefix + "_"))
            //                {
            //                    boundField.Visible = true;
            //                }
            //            }
            //        }

            //    }





            //    using (SqlCommand cmd = new SqlCommand(query, con))
            //{
            //    try
            //    {
            //        con.Open();
            //        SqlDataAdapter da = new SqlDataAdapter(cmd);
            //        System.Data.DataSet ds = new System.Data.DataSet();
            //        da.Fill(ds);
            //        if (ds.Tables[0].Rows.Count > 0)
            //        {
            //            GridDetail.DataSource = ds;
            //            GridDetail.DataBind();
            //        }
            //        else
            //        {
            //            // No records found, show message
            //            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
            //            GridDetail.DataSource = ds;
            //            GridDetail.DataBind();
            //            // Merge cells to show "No Records Found" message
            //            int columncount = GridDetail.Rows[0].Cells.Count;
            //            GridDetail.Rows[0].Cells.Clear();
            //            GridDetail.Rows[0].Cells.Add(new TableCell());
            //            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
            //            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
            //        }
            //        GridDetail.UseAccessibleHeader = true;
            //        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            //    }
            //    catch (Exception ex)
            //    {
            //        // Handle exceptions
            //        Console.WriteLine(ex.Message);
            //    }
            //    finally
            //    {
            //        con.Close();
            //    }
            //}
            //}
            //else
            //{
            //    lbalert.Visible = true;
            //    lbalert.Text = "You dont have permission to view!";               
            //    return;
            //}

            string division = ddldepart.SelectedValue;
            string division1 = ddldiv.SelectedValue;
            string finyear = ddfinyear.SelectedValue;
            string month = ddmonth.SelectedValue;
            string query = "";

            // Prepare base query
            query = @"
SELECT BM.[ID], BM.[FIN_YEAR], BM.[DEPARTMENT], BM.[DIVISION], BM.[BUDGET],
       BM.[TIMESTAMP] AS BM_TIMESTAMP, BM.[USERSTAMP] AS BM_USERSTAMP
";

            // Prepare month-specific fields
            string monthPrefix = "";
            if (!string.IsNullOrEmpty(month))
            {
                switch (month.ToUpper())
                {
                    case "JANUARY": monthPrefix = "JAN"; break;
                    case "FEBRUARY": monthPrefix = "FEB"; break;
                    case "MARCH": monthPrefix = "MAR"; break;
                    case "APRIL": monthPrefix = "APRIL"; break;
                    case "MAY": monthPrefix = "MAY"; break;
                    case "JUNE": monthPrefix = "JUNE"; break;
                    case "JULY": monthPrefix = "JULY"; break;
                    case "AUGUST": monthPrefix = "AUG"; break;
                    case "SEPTEMBER": monthPrefix = "SEP"; break;
                    case "OCTOBER": monthPrefix = "OCT"; break;
                    case "NOVEMBER": monthPrefix = "NOV"; break;
                    case "DECEMBER": monthPrefix = "DEC"; break;
                }

                // Add only selected month's fields
                query += $", BD.[{monthPrefix}_PLAN], BD.[{monthPrefix}_SPE], BD.[{monthPrefix}_ACTUAL], " +
                         $"(BD.[{monthPrefix}_PLAN] - BD.[{monthPrefix}_ACTUAL]) AS {monthPrefix}_BAL";

                // Hide all month columns
                foreach (DataControlField column in GridDetail.Columns)
                {
                    if (column is BoundField boundField)
                    {
                        string dataField = boundField.DataField.ToUpper();
                        if (dataField.Contains("_PLAN") || dataField.Contains("_SPE") || dataField.Contains("_ACTUAL") || dataField.Contains("_BAL"))
                        {
                            boundField.Visible = false;
                        }
                    }
                }

                // Show only selected month's columns
                foreach (DataControlField column in GridDetail.Columns)
                {
                    if (column is BoundField boundField &&
                        boundField.DataField.ToUpper().StartsWith(monthPrefix + "_"))
                    {
                        boundField.Visible = true;
                    }
                }
            }
            else
            {
                // No month selected: show all month columns in SQL
                query += @",
    BD.[JAN_PLAN], BD.[FEB_PLAN], BD.[MAR_PLAN], BD.[APRIL_PLAN], BD.[MAY_PLAN],
    BD.[JUNE_PLAN], BD.[JULY_PLAN], BD.[AUG_PLAN], BD.[SEP_PLAN], BD.[OCT_PLAN],
    BD.[NOV_PLAN], BD.[DEC_PLAN],
    BD.[JAN_SPE], BD.[FEB_SPE], BD.[MAR_SPE], BD.[APRIL_SPE], BD.[MAY_SPE],
    BD.[JUNE_SPE], BD.[JULY_SPE], BD.[AUG_SPE], BD.[SEP_SPE], BD.[OCT_SPE],
    BD.[NOV_SPE], BD.[DEC_SPE],
    BD.[JAN_ACTUAL], BD.[FEB_ACTUAL], BD.[MAR_ACTUAL], BD.[APRIL_ACTUAL], BD.[MAY_ACTUAL],
    BD.[JUNE_ACTUAL], BD.[JULY_ACTUAL], BD.[AUG_ACTUAL], BD.[SEP_ACTUAL], BD.[OCT_ACTUAL],
    BD.[NOV_ACTUAL], BD.[DEC_ACTUAL],
    (BD.[JAN_PLAN] - BD.[JAN_ACTUAL]) AS JAN_BAL,
    (BD.[FEB_PLAN] - BD.[FEB_ACTUAL]) AS FEB_BAL,
    (BD.[MAR_PLAN] - BD.[MAR_ACTUAL]) AS MAR_BAL,
    (BD.[APRIL_PLAN] - BD.[APRIL_ACTUAL]) AS APRIL_BAL,
    (BD.[MAY_PLAN] - BD.[MAY_ACTUAL]) AS MAY_BAL,
    (BD.[JUNE_PLAN] - BD.[JUNE_ACTUAL]) AS JUNE_BAL,
    (BD.[JULY_PLAN] - BD.[JULY_ACTUAL]) AS JULY_BAL,
    (BD.[AUG_PLAN] - BD.[AUG_ACTUAL]) AS AUG_BAL,
    (BD.[SEP_PLAN] - BD.[SEP_ACTUAL]) AS SEP_BAL,
    (BD.[OCT_PLAN] - BD.[OCT_ACTUAL]) AS OCT_BAL,
    (BD.[NOV_PLAN] - BD.[NOV_ACTUAL]) AS NOV_BAL,
    (BD.[DEC_PLAN] - BD.[DEC_ACTUAL]) AS DEC_BAL";
            }

            // Final FROM and WHERE clause
            query += @"
FROM [BUDGET_MASTER] BM
JOIN [BUDGET_DETAILS] BD ON BM.[FIN_YEAR] = BD.[FIN_YEAR] 
                        AND BM.[DEPARTMENT] = BD.[DEPARTMENT] 
                        AND BM.[DIVISION] = BD.[DIVISION]
WHERE 1=1";

            if (!string.IsNullOrEmpty(division1))
            {
                query += $" AND BD.[DIVISION] = '{division1}'";
            }
            if (!string.IsNullOrEmpty(division))
            {
                query += $" AND BD.[DEPARTMENT] = '{division}'";
            }
            if (!string.IsNullOrEmpty(finyear))
            {
                query += $" AND BD.[FIN_YEAR] = '{finyear}'";
            }

            // Execute query
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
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

                        int colCount = GridDetail.Rows[0].Cells.Count;
                        GridDetail.Rows[0].Cells.Clear();
                        GridDetail.Rows[0].Cells.Add(new TableCell());
                        GridDetail.Rows[0].Cells[0].ColumnSpan = colCount;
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
            Response.Redirect("BUDGET_REPORT.aspx");
        }

    }
}