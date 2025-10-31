using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using System.Windows.Controls;
using System.Web.Script.Serialization; // add this at the top
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using System.Web.Script.Serialization; // For JavaScriptSerializer
using System.Text.Json;
namespace IERP
{
    public partial class MOT_DASHBOARD : System.Web.UI.Page
    {
        string _userId = "";
        string _REQUSER = "";
        string _DEPTNAME = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] != null && Session["disname"] != null)
            {
                _userId = Session["id"].ToString();
                _REQUSER = Session["disname"].ToString();
                //_DEPTNAME = Session["sess_user_dept"].ToString().Trim();
            }
            else
            {
                // Redirect to login page if session is missing
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
  
                CurrentConsumableStock();
                BindTop5Customers();
                SelectedYear = DateTime.Now.Year;
                SearchPart = "";

                hfSelectedYear.Value = SelectedYear.ToString();
                hfSearchPart.Value = SearchPart;

                BindAllFilteredData();


                PopulateYears();
                string username = Session["disname"] != null ? Session["disname"].ToString().ToLower() : "";
                //string _DEPTNAME = Session["sess_user_dept"] != null ? Session["sess_user_dept"].ToString().ToLower() : "";

                BindIssuedPartsForJS();
                BindMonthlyInventoryForJS(); // For bar chart
                BindMonthlyInventoryDualForJS(); // 👈 this one for dual chart
            }

        }
        private void BindIssuedPartsForJS()
        {
            int year = SelectedYear;
            string searchTerm = SearchPart ?? "";

            DataTable dt = new DataTable();
            string _con_Str = System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(_con_Str))
            {
                string query = @"
WITH IssuedParts AS (
    SELECT
        mi.PART_NO,
        mi.PART_NAME,
        SUM(CAST(mi.ISSUED_QTY AS FLOAT)) AS TotalIssuedQty
    FROM [MATERIAL_ISSUE] mi
    WHERE (@Year = 0 OR YEAR(mi.TIME_STAMP) = @Year)
      AND (@Search = '' OR mi.PART_NO = @Search)
      AND YEAR(mi.TIME_STAMP) = YEAR(GETDATE())  -- ensures current year
      AND MONTH(mi.TIME_STAMP) = MONTH(GETDATE()) -- ensures current month
    GROUP BY mi.PART_NO, mi.PART_NAME
),
TotalIssued AS (
    SELECT SUM(TotalIssuedQty) AS OverallTotal FROM IssuedParts
),
TopIssued AS (
    SELECT
        ip.PART_NO,
        ip.PART_NAME,
        ip.TotalIssuedQty,
        (ip.TotalIssuedQty * 100.0 / ti.OverallTotal) AS Percentage,
        ROW_NUMBER() OVER (ORDER BY ip.TotalIssuedQty DESC) AS Rank
    FROM IssuedParts ip
    CROSS JOIN TotalIssued ti
)
SELECT
    PART_NO AS PartNo,
    PART_NAME AS PartName,
    TotalIssuedQty AS Quantity,
    ROUND(Percentage, 2) AS Percentage
FROM TopIssued
WHERE Rank <= 5
ORDER BY Rank;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Search", searchTerm);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            var chartData = dt.AsEnumerable().Select(r => new
            {
                PartName = r["PartNo"].ToString(), // Legend label = PartNo
                Quantity = Convert.ToDecimal(r["Quantity"]),
                Percentage = Convert.ToDecimal(r["Percentage"])
            }).ToList();

            string jsonData = new JavaScriptSerializer().Serialize(chartData);
            ClientScript.RegisterStartupScript(this.GetType(), "chartData",
                $"var issuedPartsData = {jsonData};", true);
        }


        private void BindMonthlyInventoryForJS()
        {
            int year = SelectedYear;
            string searchTerm = SearchPart ?? "";
            DataTable dt = new DataTable();
            string _con_Str = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(_con_Str))
            {
                string query = @"
            SELECT
                MONTH([TIMESTAMP]) AS MonthNumber,
                SUM(CAST(ISNULL(ACTUAL_QTY, 0) AS DECIMAL(18,2))) AS TotalQuantity
            FROM [GOODS_RECEIPT_DETAILS]
            WHERE YEAR([TIMESTAMP]) = @Year
                AND (@Search = '' OR PART_NO = @Search)
            GROUP BY MONTH([TIMESTAMP])
            ORDER BY MonthNumber";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Search", string.IsNullOrEmpty(searchTerm) ? "" : searchTerm);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // Convert to List<MonthlyInventory>
            var chartData = new List<MonthlyInventory>();
            for (int i = 1; i <= 12; i++)
            {
                string monthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(i);
                DataRow row = dt.AsEnumerable().FirstOrDefault(r => r.Field<int>("MonthNumber") == i);
                decimal totalQuantity = row != null ? row.Field<decimal>("TotalQuantity") : 0m;
                chartData.Add(new MonthlyInventory
                {
                    Month = monthName,
                    Quantity = (int)totalQuantity
                });
            }

            // Serialize for JS
            string jsonData = new JavaScriptSerializer().Serialize(chartData);
            ClientScript.RegisterStartupScript(this.GetType(), "monthlyInventoryData",
                $"var monthlyInventoryData = {jsonData};", true);
        }

        // Define the MonthlyInventory class

        // Define the MonthlyInventory class (simplified, since we only need Month and Quantity)


        private void BindMonthlyInventoryDualForJS()
        {
            int year = SelectedYear;
            string searchTerm = SearchPart ?? "";
            List<MonthlyInventoryDual> data = new List<MonthlyInventoryDual>();

            string _con_Str = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(_con_Str))
            {
                string query = @"
WITH Received AS (
    SELECT
        MONTH([TIMESTAMP]) AS MonthNumber,
        SUM(CAST(ISNULL(ACTUAL_QTY, 0) AS DECIMAL(18,0))) AS TotalReceivedQuantity
    FROM [GOODS_RECEIPT_DETAILS]
    WHERE YEAR([TIMESTAMP]) = @Year
        AND (@Search = '' OR PART_NO = @Search)
    GROUP BY MONTH([TIMESTAMP])
),
Issued AS (
    SELECT
        MONTH([TIME_STAMP]) AS MonthNumber,
        SUM(CAST(ISNULL([ISSUED_QTY], 0) AS DECIMAL(18,0))) AS TotalIssuedQuantity
    FROM [MATERIAL_ISSUE]
    WHERE YEAR([TIME_STAMP]) = @Year
        AND (@Search = '' OR PART_NO = @Search)
    GROUP BY MONTH([TIME_STAMP])
)
SELECT
    COALESCE(r.MonthNumber, i.MonthNumber) AS MonthNumber,
    ISNULL(r.TotalReceivedQuantity, 0) AS TotalReceivedQuantity,
    ISNULL(i.TotalIssuedQuantity, 0) AS TotalIssuedQuantity
FROM Received r
FULL OUTER JOIN Issued i
    ON r.MonthNumber = i.MonthNumber
ORDER BY MonthNumber";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Search", string.IsNullOrEmpty(searchTerm) ? "" : searchTerm);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var monthlyData = new Dictionary<int, (decimal, decimal)>();

                        while (reader.Read())
                        {
                            int month = reader.GetInt32(0);
                            decimal rQty = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1);
                            decimal iQty = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
                            monthlyData[month] = (rQty, iQty);
                        }

                        for (int i = 1; i <= 12; i++)
                        {
                            string monthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(i);
                            var (rQty, iQty) = monthlyData.ContainsKey(i) ? monthlyData[i] : (0m, 0m);

                            data.Add(new MonthlyInventoryDual
                            {
                                Month = monthName,
                                ReceivedQuantity = rQty,
                                IssuedQuantity = iQty
                            });
                        }
                    }
                }
            }

            string jsonData = new JavaScriptSerializer().Serialize(data);
            ClientScript.RegisterStartupScript(this.GetType(), "monthlyDualData",
                $"var monthlyDualData = {jsonData};", true);
        }



        // Define the MonthlyInventoryDual class (simplified to exclude values)

        private void PopulateYears()
        {
            // Get the current year
            int currentYear = DateTime.Now.Year;

            // Set the starting year (e.g., 2000, adjust as needed)
            int startYear = 2000;

            // Clear existing items (if any)
            ddlYear.Items.Clear();

            // Add years from startYear to currentYear
            for (int year = currentYear; year >= startYear; year--)
            {
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            }

            // Optionally, select the current year by default
            ddlYear.SelectedValue = currentYear.ToString();
        }


        //public int GetFilteredReceivedQuantity(int year, string searchPart)
        //{
        //    int totalQuantity = 0;
        //    string query = @"
        //SELECT SUM(ReceivedQuantity) AS TotalReceivedQuantity
        //FROM [TBL_GOODS_RECEIPT_NOTE]
        //WHERE Type = 'Spare'
        //  AND CAST(F_TIME_STAMP AS DATE) = CAST(GETDATE() AS DATE)
        //  AND YEAR(F_TIME_STAMP) = @Year
        //  AND (@Search = '' OR ItemNo = @Search);";

        //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        cmd.Parameters.AddWithValue("@Year", year);
        //        cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
        //        con.Open();
        //        var result = cmd.ExecuteScalar();
        //        totalQuantity = result != DBNull.Value ? Convert.ToInt32(result) : 0;
        //    }

        //    return totalQuantity;
        //}

        //public int GetFilteredIssuedQuantity(int year, string searchPart)
        //{
        //    int totalQuantity = 0;
        //    string query = @"
        //SELECT SUM(CAST(F_ISSUED_QTY AS INT)) AS TotalIssuedQuantity
        //FROM [CIMS_MATERIAL_ISSUE]
        //WHERE CAST(F_TIME_STAMP AS DATE) = CAST(GETDATE() AS DATE)
        //  AND YEAR(F_TIME_STAMP) = @Year
        //  AND ITEM_NO IN (
        //      SELECT DISTINCT ItemNo
        //      FROM TBL_GOODS_RECEIPT_NOTE
        //      WHERE Type = 'Spare'
        //        AND (@Search = '' OR ItemNo = @Search)
        //  );";

        //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        cmd.Parameters.AddWithValue("@Year", year);
        //        cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
        //        con.Open();
        //        var result = cmd.ExecuteScalar();
        //        totalQuantity = result != DBNull.Value ? Convert.ToInt32(result) : 0;
        //    }

        //    return totalQuantity;
        //}

        //public int GetFilteredReturnQuantity(int year, string searchPart)
        //{
        //    int totalQuantity = 0;
        //    string query = @"
        //SELECT SUM(CAST(RETURN_QTY AS INT)) AS TotalReturnQuantity
        //FROM [MATERIAL_RETURN]
        //WHERE CAST(TIME_STAMP AS DATE) = CAST(GETDATE() AS DATE)
        //  AND YEAR(TIME_STAMP) = @Year
        //  AND ITEM_NO IN (
        //      SELECT DISTINCT ItemNo
        //      FROM TBL_GOODS_RECEIPT_NOTE
        //      WHERE Type = 'Spare'
        //        AND (@Search = '' OR ItemNo = @Search)
        //  );";

        //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        cmd.Parameters.AddWithValue("@Year", year);
        //        cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
        //        con.Open();
        //        var result = cmd.ExecuteScalar();
        //        totalQuantity = result != DBNull.Value ? Convert.ToInt32(result) : 0;
        //    }

        //    return totalQuantity;
        //}

        //        public int GetFilteredRequestCount(int year, string searchPart)
        //        {
        //            int count = 0;
        //            string query = @"
        //SELECT COUNT(*) AS RequestCount
        //FROM [TBL_MATERIAL_REQUEST]
        //WHERE CAST(F_TIME_STAMP AS DATE) = CAST(GETDATE() AS DATE)
        //  AND YEAR(F_TIME_STAMP) = @Year
        //  AND F_ITEM_NO IN (
        //      SELECT DISTINCT ItemNo
        //      FROM TBL_GOODS_RECEIPT_NOTE
        //      WHERE Type = 'Spare'
        //        AND (@Search = '' OR ItemNo = @Search)
        //  );";

        //            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //            using (SqlCommand cmd = new SqlCommand(query, con))
        //            {
        //                cmd.Parameters.AddWithValue("@Year", year);
        //                cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
        //                con.Open();
        //                count = (int)cmd.ExecuteScalar();
        //            }

        //            return count;
        //        }


        public class MonthlyInventory
        {
            public string Month { get; set; }
            public int Quantity { get; set; }
        }

        public class TupleKeyEqualityComparer : IEqualityComparer<(int, string)>
        {
            private readonly StringComparer _stringComparer = StringComparer.OrdinalIgnoreCase;

            public bool Equals((int, string) x, (int, string) y)
            {
                return x.Item1 == y.Item1 && _stringComparer.Equals(x.Item2, y.Item2);
            }

            public int GetHashCode((int, string) obj)
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 23 + obj.Item1.GetHashCode();
                    hash = hash * 23 + _stringComparer.GetHashCode(obj.Item2);
                    return hash;
                }
            }
        }




        public class MonthlyInventoryDual
        {
            public string Month { get; set; }
            public decimal ReceivedQuantity { get; set; }
            public decimal IssuedQuantity { get; set; }
            public double ReceivedValue { get; set; } // F_RATE * ReceivedQuantity
            public double IssuedValue { get; set; }   // F_RATE * IssuedQuantity
        }










        private void CurrentConsumableStock()
        {
            DataTable dt = CurrentConsumableStock1(SelectedYear, SearchPart);
            gvConsumables.DataSource = dt;
            gvConsumables.DataBind();
        }

        private DataTable CurrentConsumableStock1(int? year, string searchPart)
        {
            DataTable dt = new DataTable();
            string query = @"
SELECT 
    S.PART_ID,
    P.PART_NO,
    P.PART_NAME,
    S.QTY,
    S.QTY_KG
FROM [STOCK] S
INNER JOIN [PART_MASTER] P 
    ON S.PART_ID = P.PART_NO
WHERE YEAR(S.F_TIME_STAMP) = @Year
  AND MONTH(S.F_TIME_STAMP) = @Month
  AND (@Search = '' OR S.PART_ID = @Search)
ORDER BY S.PART_ID ASC";

            string _con_Str = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(_con_Str))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Year", year ?? DateTime.Now.Year);
                cmd.Parameters.AddWithValue("@Month", DateTime.Now.Month);
                cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
                try
                {
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                catch (Exception ex)
                {
                    // Debug: Log any SQL errors
                    System.Diagnostics.Debug.WriteLine($"SQL Error: {ex.Message}");
                }
                finally
                {
                    con.Close();
                }
            }
            // Debug: Log the number of rows returned
            System.Diagnostics.Debug.WriteLine($"Rows Returned: {dt.Rows.Count}");
            return dt;
        }

        protected void gvConsumables_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string partNo = DataBinder.Eval(e.Row.DataItem, "PART_ID").ToString();
                // Truncate PartNo to 7 characters and set full value as data-tooltip
                e.Row.Cells[0].Text = partNo.Length > 20 ? partNo.Substring(0, 20) + "..." : partNo;
                e.Row.Cells[0].Attributes["data-tooltip"] = partNo;
            }
        }

        protected void rblCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Rebind the GridView with the data (no category filtering needed)
            CurrentConsumableStock();
        }




        [WebMethod]
        public static List<IssuedPartData> GetTopIssuedParts(int year, string searchTerm)
        {
            List<IssuedPartData> partsList = new List<IssuedPartData>();
            string _con_Str = System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(_con_Str))
            {
                string query = @"
        WITH IssuedParts AS (
            SELECT
                mi.PART_NO,
                mi.PART_NAME,
                SUM(CAST(mi.ISSUED_QTY AS FLOAT)) AS TotalIssuedQty
            FROM [iTOTMAN_SHP].[dbo].[MATERIAL_ISSUE] mi
            WHERE EXISTS (
                SELECT 1
                FROM [iTOTMAN_SHP].[dbo].[GOODS_RECEIPT_DETAILS] grd
                WHERE grd.PART_NO = mi.PART_NO
                  AND grd.PART_NAME = mi.PART_NAME
            )
            AND (@Year = 0 OR YEAR(mi.TIME_STAMP) = @Year)
            AND (@Year <> 0 OR (
                mi.TIME_STAMP >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
                AND mi.TIME_STAMP < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) + 1, 0)
            ))
            GROUP BY mi.PART_NO, mi.PART_NAME
        ),
        TotalIssued AS (
            SELECT SUM(TotalIssuedQty) AS OverallTotal FROM IssuedParts
        ),
        TopIssued AS (
            SELECT
                ip.PART_NO,
                ip.PART_NAME,
                ip.TotalIssuedQty,
                (ip.TotalIssuedQty * 100.0 / ti.OverallTotal) AS Percentage,
                ROW_NUMBER() OVER (ORDER BY ip.TotalIssuedQty DESC) AS Rank
            FROM IssuedParts ip
            CROSS JOIN TotalIssued ti
        )
        SELECT
            Rank,
            PART_NO AS PartNo,
            PART_NAME AS PartName,
            TotalIssuedQty AS Quantity,
            ROUND(Percentage, 2) AS Percentage
        FROM TopIssued
        WHERE (@SearchTerm = '' OR PART_NO = @SearchTerm)
        AND Rank <= 5
        ORDER BY Rank;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? "");
                    try
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                partsList.Add(new IssuedPartData
                                {
                                    Rank = Convert.ToInt32(dr["Rank"]),
                                    PartNo = dr["PartNo"].ToString(),
                                    PartName = dr["PartName"].ToString(),
                                    Quantity = Convert.ToDecimal(dr["Quantity"]),
                                    Percentage = Convert.ToDecimal(dr["Percentage"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine($"SQL Error: {ex.Message}, Error Number: {ex.Number}");
                        return partsList;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"General Error: {ex.Message}, StackTrace: {ex.StackTrace}");
                        return partsList;
                    }
                }
            }
            return partsList;
        }

        public class IssuedPartData
        {
            public int Rank { get; set; }
            public string PartNo { get; set; }
            public string PartName { get; set; }
            public decimal Quantity { get; set; }
            public decimal Percentage { get; set; }
        }
        public int GetFilteredReceivedQuantity(int year, string searchPart)
        {
            int totalQuantity = 0;
            string query = @"
   SELECT SUM(CAST(ACTUAL_QTY AS DECIMAL(18,0))) AS TotalReceivedQuantity
        FROM [GOODS_RECEIPT_DETAILS]
        WHERE CAST(TIMESTAMP AS DATE) = CAST(GETDATE() AS DATE)
          AND YEAR(TIMESTAMP) = @Year
          AND (@Search = '' OR PART_NO = @Search);";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
                con.Open();
                var result = cmd.ExecuteScalar();
                totalQuantity = result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }

            return totalQuantity;
        }
        public decimal GetFilteredIssuedQuantity(int year, string searchPart)
        {
            decimal totalQuantity = 0;
            string query = @"
        SELECT SUM(CAST(ISSUED_QTY AS DECIMAL(18,0))) AS TotalIssuedQuantity
        FROM [MATERIAL_ISSUE]
        WHERE CAST(TIME_STAMP AS DATE) = CAST(GETDATE() AS DATE)
          AND YEAR(TIME_STAMP) = @Year
          AND (@Search = '' OR PART_NO = @Search)";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
                con.Open();
                var result = cmd.ExecuteScalar();
                totalQuantity = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            }

            return totalQuantity;
        }

        public int GetFilteredReturnQuantity(int year, string searchPart)
        {
            int totalQuantity = 0;
            string query = @"
        SELECT SUM(CAST(RETURNED_QTY AS INT)) AS TotalReturnQuantity
        FROM [PRODUCTION_RETURN]
        WHERE CAST(TIME_STAMP AS DATE) = CAST(GETDATE() AS DATE) AND STATUS = 'Approved'
          AND YEAR(TIME_STAMP) = @Year
                AND (@Search = '' OR PART_NO = @Search)";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Search", searchPart ?? "");
                con.Open();
                var result = cmd.ExecuteScalar();
                totalQuantity = result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }

            return totalQuantity;
        }
        private void BindTop5Customers()
        {
            DataTable dt = new DataTable();
            string query = @"
SELECT TOP 5
    cm.COMP_NAME AS Customers,
    SUM(CAST(s.[ACTUAL_QTY] AS DECIMAL(18,2))) AS TotalQty,
    CAST(
        SUM(CAST(s.[ACTUAL_QTY] AS DECIMAL(18,2))) * 100.0 
        / SUM(SUM(CAST(s.[ACTUAL_QTY] AS DECIMAL(18,2)))) OVER()
        AS DECIMAL(10,2)
    ) AS Percentage
FROM [GOODS_RECEIPT_DETAILS] s
INNER JOIN PART_MASTER pm
    ON s.PART_NO = pm.PART_NO   -- ✅ Fixed join
INNER JOIN CUSTOMER_MASTER cm
    ON pm.ACTIVATE_STATE = cm.COMP_ID
WHERE YEAR(s.[TIMESTAMP]) = @Year
  AND MONTH(s.[TIMESTAMP]) = @Month
  AND (@Search = '' OR s.PART_NO = @Search) -- ✅ Match with PART_NO
GROUP BY cm.COMP_NAME
ORDER BY TotalQty DESC;
";

            string _con_Str = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(_con_Str))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Year", DateTime.Now.Year);
                cmd.Parameters.AddWithValue("@Month", DateTime.Now.Month);
                cmd.Parameters.AddWithValue("@Search", SearchPart ?? "");
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            // Add Serial Number and TruncatedCustomers columns
            dt.Columns.Add("SNo", typeof(int));
            dt.Columns.Add("TruncatedCustomers", typeof(string));
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dt.Rows[i]["SNo"] = i + 1;
                string customerName = dt.Rows[i]["Customers"].ToString();
                dt.Rows[i]["TruncatedCustomers"] = customerName.Length > 12 ? customerName.Substring(0, 12) + "..." : customerName;
            }

            rptTopCustomers.DataSource = dt;
            rptTopCustomers.DataBind();
        }

        protected void rptTopCustomers_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                // Optional: Additional item-level processing can be added here if needed
            }
        }
        private int SelectedYear
        {
            get { return ViewState["SelectedYear"] != null ? (int)ViewState["SelectedYear"] : DateTime.Now.Year; }
            set { ViewState["SelectedYear"] = value; }
        }

        private string SearchPart
        {
            get { return ViewState["SearchPart"] != null ? ViewState["SearchPart"].ToString() : ""; }
            set { ViewState["SearchPart"] = value; }
        }

        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedYear = int.Parse(ddlYear.SelectedValue);
            hfSelectedYear.Value = SelectedYear.ToString();
            BindAllFilteredData();
        }

        protected void txtSearchPart_TextChanged(object sender, EventArgs e)
        {
            SearchPart = txtSearchPart.Text.Trim();
            hfSearchPart.Value = SearchPart;
            BindAllFilteredData();
        }


        private void BindAllFilteredData()
        {
 
            CurrentConsumableStock();
            BindTop5Customers();
            BindIssuedPartsForJS();
            BindMonthlyInventoryForJS(); // For bar chart
            BindMonthlyInventoryDualForJS(); // 👈 this one for dual chart
            litInwardCount.Text = GetFilteredReceivedQuantity(SelectedYear, SearchPart).ToString();
            litIssuedCount.Text = GetFilteredIssuedQuantity(SelectedYear, SearchPart).ToString();
            litReturnCount.Text = GetFilteredReturnQuantity(SelectedYear, SearchPart).ToString();
            //litExpiredCount.Text = GetFilteredRequestCount(SelectedYear, SearchPart).ToString();
        }
        protected void lnkInward_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            string todayValue = today.ToString("yyyy-MM-dd");
            // Session values (optional, only if needed elsewhere)
            Session["RptFromDate"] = todayValue;
            Session["RptToDate"] = todayValue;
            Session["RptYear"] = today.Year.ToString();
            Session["RptMonth"] = today.Month.ToString();
            // Redirect with fromDate, toDate, year, and month
            string url = $"~/REPORTS/GOODS_RECEIPT_REPORT.aspx?fromDate={todayValue}&toDate={todayValue}&year={today.Year}&month={today.Month}";
            Response.Redirect(url, false);
        }

        protected void lnkissue_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            string todayValue = today.ToString("yyyy-MM-dd");
            // Session values (optional, only if needed elsewhere)
            Session["RptFromDate"] = todayValue;
            Session["RptToDate"] = todayValue;
            Session["RptYear"] = today.Year.ToString();
            Session["RptMonth"] = today.Month.ToString();
            // Redirect with fromDate, toDate, year, and month
            string url = $"~/REPORTS/MATERIAL_ISSUE_REPORT.aspx?fromDate={todayValue}&toDate={todayValue}&year={today.Year}&month={today.Month}";
            Response.Redirect(url, false);
        }


        protected void lnkReturn_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            string todayValue = today.ToString("yyyy-MM-dd");
            // Session values (optional, only if needed elsewhere)
            Session["RptFromDate"] = todayValue;
            Session["RptToDate"] = todayValue;
            Session["RptYear"] = today.Year.ToString();
            Session["RptMonth"] = today.Month.ToString();
            // Redirect with fromDate, toDate, year, and month
            string url = $"~/REPORTS/PRODUCTION_RETURN_REPORT.aspx?fromDate={todayValue}&toDate={todayValue}&year={today.Year}&month={today.Month}";
            Response.Redirect(url, false);
        }
        //protected void Card_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        DateTime today = DateTime.Today;
        //        // Set the fromDate to the first day of the current month
        //        DateTime fromDate = new DateTime(today.Year, today.Month, 1);
        //        // Set the toDate to the last day of the current month
        //        DateTime toDate = fromDate.AddMonths(1).AddDays(-1);

        //        string fromDateValue = fromDate.ToString("yyyy-MM-dd");
        //        string toDateValue = toDate.ToString("yyyy-MM-dd");

        //        // Store in session for use in the report
        //        Session["RptFromDate"] = fromDateValue;
        //        Session["RptToDate"] = toDateValue;
        //        Session["RptType"] = "Spare";
        //        Session["SelectedType"] = "Spare"; // Ensure type is set to Spare
        //        Session["PartNo"] = null; // Clear part number filter if not needed

        //        // Build the query string for redirection
        //        string url = $"~/REPORTS/STOCK_REPORT.aspx?fromDate={fromDateValue}" +
        //                     $"&toDate={toDateValue}" +
        //                     $"&type=Spare" +
        //                     $"&month={today.Month}" +
        //                     $"&year={today.Year}";

        //        Response.Redirect(url, false);
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.LogErrors(ex);
        //    }
        //}
        //protected void rblDataMode_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    hfSelectedMode.Value = rblDataMode.SelectedValue;
        //}



    }

}
