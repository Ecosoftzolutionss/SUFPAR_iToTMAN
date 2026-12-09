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
using System.Text;
namespace IERP
{
    public partial class STOCK_LEDGER_REPORT : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                return;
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

        //        protected void btnSearch_Click(object sender, EventArgs e)
        //        {
        //            try
        //            {
        //                string _con_Str = System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        //                List<string> filters = new List<string>();
        //                string prNo = ddlPartNoName.SelectedValue.Trim();
        //                string partType = ddlparttype.SelectedValue.Trim();
        //                string query = "";

        //                // 🟢 NEW DATE FILTERS
        //                string fromDate = txtFromDate.Text.Trim();
        //                string toDate = txtToDate.Text.Trim();

        //                // Base Query
        //                query = @"
        //WITH PM AS (
        //    SELECT * FROM (
        //        SELECT PART_NO, PART_NAME, TYPE,
        //               ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY PART_NO) AS rn
        //        FROM PART_MASTER
        //    ) t
        //    WHERE rn = 1
        //)
        //SELECT S.PART_NO,
        //       P.PART_NAME,
        //       P.TYPE,
        //       S.OPENING_STOCK_QTY,
        //       S.RECEIPT_QTY,
        //       S.ISSUED_QTY,
        //       S.RETURN_QTY,
        //       S.CLOSING_QTY,
        //       S.TIMESTAMP
        //FROM STOCK_LEDGER S
        //LEFT JOIN PM P ON P.PART_NO = S.PART_NO
        //WHERE P.TYPE != 'CONSUMABLE'";

        //                // Filters
        //                if (!string.IsNullOrEmpty(prNo))
        //                    filters.Add("P.PART_NO = @PartNo");
        //                if (!string.IsNullOrEmpty(partType))
        //                    filters.Add("P.TYPE = @PartType");
        //                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
        //                    filters.Add("CAST(S.TIMESTAMP AS DATE) BETWEEN @FromDate AND @ToDate");
        //                else if (!string.IsNullOrEmpty(fromDate))
        //                    filters.Add("CAST(S.TIMESTAMP AS DATE) >= @FromDate");
        //                else if (!string.IsNullOrEmpty(toDate))
        //                    filters.Add("CAST(S.TIMESTAMP AS DATE) <= @ToDate");

        //                if (filters.Count > 0)
        //                    query += " AND " + string.Join(" AND ", filters);

        //                query += " ORDER BY S.TIMESTAMP ASC";

        //                using (SqlConnection con = new SqlConnection(_con_Str))
        //                {
        //                    con.Open();
        //                    using (SqlCommand cmd = new SqlCommand(query, con))
        //                    {
        //                        if (!string.IsNullOrEmpty(prNo))
        //                            cmd.Parameters.AddWithValue("@PartNo", prNo);
        //                        if (!string.IsNullOrEmpty(partType))
        //                            cmd.Parameters.AddWithValue("@PartType", partType);
        //                        if (!string.IsNullOrEmpty(fromDate))
        //                            cmd.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(fromDate).Date);
        //                        if (!string.IsNullOrEmpty(toDate))
        //                            cmd.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(toDate).Date);

        //                        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //                        DataSet ds = new DataSet();
        //                        da.Fill(ds);

        //                        if (ds.Tables[0].Rows.Count > 0)
        //                        {
        //                            GridDetail.DataSource = ds;
        //                            GridDetail.DataBind();
        //                        }
        //                        else
        //                        {
        //                            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
        //                            GridDetail.DataSource = ds;
        //                            GridDetail.DataBind();
        //                            int columncount = GridDetail.Rows[0].Cells.Count;
        //                            GridDetail.Rows[0].Cells.Clear();
        //                            GridDetail.Rows[0].Cells.Add(new TableCell());
        //                            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
        //                            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
        //                        }

        //                        GridDetail.UseAccessibleHeader = true;
        //                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Response.Write("Error: " + ex.Message);
        //            }
        //        }


        //        protected void btnSearch_Click(object sender, EventArgs e)
        //        {
        //            try
        //            {
        //                string _con_Str = System.Configuration.ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        //                List<string> filters = new List<string>();
        //                string prNo = ddlPartNoName.SelectedValue.Trim();
        //                string partType = ddlparttype.SelectedValue.Trim();
        //                string query = "";

        //                // 🟢 NEW DATE FILTERS
        //                string fromDate = txtFromDate.Text.Trim();
        //                string toDate = txtToDate.Text.Trim();

        //                // Base Query
        //                query = @"
        //WITH PM AS (
        //    SELECT * FROM (
        //        SELECT PART_NO, PART_NAME, TYPE,
        //               ROW_NUMBER() OVER (PARTITION BY PART_NO ORDER BY PART_NO) AS rn
        //        FROM PART_MASTER
        //    ) t
        //    WHERE rn = 1
        //)
        //SELECT S.PART_NO,
        //       P.PART_NAME,
        //       P.TYPE,
        //       S.OPENING_STOCK_QTY,
        //       S.RECEIPT_QTY,
        //       S.ISSUED_QTY,
        //       S.RETURN_QTY,
        //       S.CLOSING_QTY,
        //       S.TIMESTAMP
        //FROM STOCK_LEDGER S
        //LEFT JOIN PM P ON P.PART_NO = S.PART_NO
        //WHERE P.TYPE != 'CONSUMABLE'";

        //                // Filters
        //                if (!string.IsNullOrEmpty(prNo))
        //                    filters.Add("P.PART_NO = @PartNo");
        //                if (!string.IsNullOrEmpty(partType))
        //                    filters.Add("P.TYPE = @PartType");
        //                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
        //                    filters.Add("CAST(S.TIMESTAMP AS DATE) BETWEEN @FromDate AND @ToDate");
        //                else if (!string.IsNullOrEmpty(fromDate))
        //                    filters.Add("CAST(S.TIMESTAMP AS DATE) >= @FromDate");
        //                else if (!string.IsNullOrEmpty(toDate))
        //                    filters.Add("CAST(S.TIMESTAMP AS DATE) <= @ToDate");

        //                if (filters.Count > 0)
        //                    query += " AND " + string.Join(" AND ", filters);

        //                query += " ORDER BY S.TIMESTAMP ASC";

        //                using (SqlConnection con = new SqlConnection(_con_Str))
        //                {
        //                    con.Open();
        //                    using (SqlCommand cmd = new SqlCommand(query, con))
        //                    {
        //                        if (!string.IsNullOrEmpty(prNo))
        //                            cmd.Parameters.AddWithValue("@PartNo", prNo);
        //                        if (!string.IsNullOrEmpty(partType))
        //                            cmd.Parameters.AddWithValue("@PartType", partType);
        //                        if (!string.IsNullOrEmpty(fromDate))
        //                            cmd.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(fromDate).Date);
        //                        if (!string.IsNullOrEmpty(toDate))
        //                            cmd.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(toDate).Date);

        //                        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //                        DataSet ds = new DataSet();
        //                        da.Fill(ds);

        //                        if (ds.Tables[0].Rows.Count > 0)
        //                        {
        //                            GridDetail.DataSource = ds;
        //                            GridDetail.DataBind();
        //                        }
        //                        else
        //                        {
        //                            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
        //                            GridDetail.DataSource = ds;
        //                            GridDetail.DataBind();
        //                            int columncount = GridDetail.Rows[0].Cells.Count;
        //                            GridDetail.Rows[0].Cells.Clear();
        //                            GridDetail.Rows[0].Cells.Add(new TableCell());
        //                            GridDetail.Rows[0].Cells[0].ColumnSpan = columncount;
        //                            GridDetail.Rows[0].Cells[0].Text = "No Records Found";
        //                        }

        //                        GridDetail.UseAccessibleHeader = true;
        //                        GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Response.Write("Error: " + ex.Message);
        //            }
        //        }


        //        protected void btnSearch_Click(object sender, EventArgs e)
        //        {
        //            CurrentPage = 0;
        //            BindGrid();
        //        }

        //        private void BindGrid()
        //        {
        //            try
        //            {
        //                string prNo = ddlPartNoName.SelectedValue.Trim();
        //                string partType = ddlparttype.SelectedValue.Trim();
        //                DateTime fd, td;
        //                bool hasFrom = DateTime.TryParse(txtFromDate.Text.Trim(), out fd);
        //                bool hasTo = DateTime.TryParse(txtToDate.Text.Trim(), out td);

        //                List<string> filters = new List<string>();
        //                if (prNo != "") filters.Add("P.PART_NO = @PartNo");
        //                if (partType != "") filters.Add("P.TYPE = @PartType");
        //                if (hasFrom) filters.Add("S.[TIMESTAMP] >= @FromDate");
        //                if (hasTo) filters.Add("S.[TIMESTAMP] < @ToDate");

        //                string query = @"
        //WITH PM AS (
        //    SELECT PART_NO, MAX(PART_NAME) AS PART_NAME, MAX(TYPE) AS TYPE
        //    FROM PART_MASTER GROUP BY PART_NO
        //)
        //SELECT S.PART_NO, P.PART_NAME, P.TYPE,
        //             ISNULL(S.OPENING_STOCK_QTY,0) AS OPENING_STOCK_QTY,
        //       ISNULL(S.RECEIPT_QTY,0)       AS RECEIPT_QTY,
        //       ISNULL(S.ISSUED_QTY,0)        AS ISSUED_QTY,
        //       ISNULL(S.RETURN_QTY,0)        AS RETURN_QTY,
        //       ISNULL(S.CLOSING_QTY,0)       AS CLOSING_QTY,
        //       S.[TIMESTAMP],
        //       COUNT(*) OVER() AS TOTAL_ROWS
        //FROM STOCK_LEDGER S
        //LEFT JOIN PM P ON P.PART_NO = S.PART_NO
        //WHERE P.TYPE != 'CONSUMABLE'"
        //                    + (filters.Count > 0 ? " AND " + string.Join(" AND ", filters) : "")
        //                    + @" ORDER BY S.[TIMESTAMP] ASC, S.id
        //OFFSET @Start ROWS FETCH NEXT @Size ROWS ONLY";

        //                DataTable dt = new DataTable();
        //                using (SqlConnection c = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
        //                using (SqlCommand cmd = new SqlCommand(query, c))
        //                {
        //                    if (prNo != "") cmd.Parameters.Add("@PartNo", SqlDbType.VarChar, 100).Value = prNo;
        //                    if (partType != "") cmd.Parameters.Add("@PartType", SqlDbType.VarChar, 100).Value = partType;
        //                    if (hasFrom) cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fd.Date;
        //                    if (hasTo) cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = td.Date.AddDays(1);
        //                    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = CurrentPage * PageSizeRows;
        //                    cmd.Parameters.Add("@Size", SqlDbType.Int).Value = PageSizeRows;
        //                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
        //                }

        //                int total = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TOTAL_ROWS"]) : 0;
        //                GridDetail.DataSource = dt;
        //                GridDetail.DataBind();
        //                if (GridDetail.HeaderRow != null)
        //                {
        //                    GridDetail.UseAccessibleHeader = true;
        //                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        //                }
        //                BuildPager(total);
        //            }
        //            catch (Exception ex)
        //            {
        //                Response.Write("Error: " + ex.Message);
        //            }
        //        }

        // ---------- state ----------
        public int PageSizeRows
        {
            get
            {
                int v;
                return (int.TryParse(ddlPageSize.SelectedValue, out v) && v > 0) ? v : 1000000;   // All
            }
        }
        private string SortExpr
        {
            get { return ViewState["SortExpr"] as string ?? "TS"; }
            set { ViewState["SortExpr"] = value; }
        }
        private string SortDir
        {
            get { return ViewState["SortDir"] as string ?? "ASC"; }
            set { ViewState["SortDir"] = value; }
        }

        // ---------- events ----------
        protected void btnSearch_Click(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }
        protected void txtSearch_TextChanged(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }
        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }

        protected void GridDetail_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (SortExpr == e.SortExpression)
                SortDir = (SortDir == "ASC") ? "DESC" : "ASC";
            else { SortExpr = e.SortExpression; SortDir = "ASC"; }
            CurrentPage = 0;
            BindGrid();
        }

        protected void GridDetail_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header) return;
            for (int i = 0; i < GridDetail.Columns.Count; i++)
            {
                if (GridDetail.Columns[i].SortExpression == SortExpr && SortExpr != "")
                    e.Row.Cells[i].Controls.Add(new Literal { Text = SortDir == "ASC" ? " &#9650;" : " &#9660;" });
            }
        }

        // ---------- data ----------
        private DataTable GetLedger(bool paged, out int total)
        {
            total = 0;
            string prNo = ddlPartNoName.SelectedValue.Trim();
            string partType = ddlparttype.SelectedValue.Trim();
            string search = txtSearch.Text.Trim();
            DateTime fd, td;
            bool hasFrom = DateTime.TryParse(txtFromDate.Text.Trim(), out fd);
            bool hasTo = DateTime.TryParse(txtToDate.Text.Trim(), out td);

            List<string> filters = new List<string>();
            if (prNo != "") filters.Add("P.PART_NO = @PartNo");
            if (partType != "") filters.Add("P.TYPE = @PartType");
            if (hasFrom) filters.Add("S.[TIMESTAMP] >= @FromDate");
            if (hasTo) filters.Add("S.[TIMESTAMP] < @ToDate");
            if (search != "")
                filters.Add("(S.PART_NO LIKE @Search OR P.PART_NAME LIKE @Search OR P.TYPE LIKE @Search)");

            Dictionary<string, string> map = new Dictionary<string, string>
    {
        {"PART_NO","S.PART_NO"}, {"PART_NAME","P.PART_NAME"}, {"OPENING","S.OPENING_STOCK_QTY"},
        {"RECEIPT","S.RECEIPT_QTY"}, {"ISSUED","S.ISSUED_QTY"}, {"CLOSING","S.CLOSING_QTY"},
        {"TS","S.[TIMESTAMP]"}, {"TYPE","P.TYPE"}
    };
            string orderCol = map.ContainsKey(SortExpr) ? map[SortExpr] : "S.[TIMESTAMP]";
            string dir = SortDir == "DESC" ? "DESC" : "ASC";

            string query = @"
WITH PM AS (
    SELECT PART_NO, MAX(PART_NAME) AS PART_NAME, MAX(TYPE) AS TYPE
    FROM PART_MASTER GROUP BY PART_NO
)
SELECT S.PART_NO, P.PART_NAME, P.TYPE,
       ISNULL(S.OPENING_STOCK_QTY,0) AS OPENING_STOCK_QTY,
       ISNULL(S.RECEIPT_QTY,0)       AS RECEIPT_QTY,
       ISNULL(S.ISSUED_QTY,0)        AS ISSUED_QTY,
       ISNULL(S.RETURN_QTY,0)        AS RETURN_QTY,
       ISNULL(S.CLOSING_QTY,0)       AS CLOSING_QTY,
       S.[TIMESTAMP],
       COUNT(*) OVER() AS TOTAL_ROWS
FROM STOCK_LEDGER S
LEFT JOIN PM P ON P.PART_NO = S.PART_NO
WHERE P.TYPE != 'CONSUMABLE'"
                + (filters.Count > 0 ? " AND " + string.Join(" AND ", filters) : "")
                + " ORDER BY " + orderCol + " " + dir + ", S.id"
                + (paged ? " OFFSET @Start ROWS FETCH NEXT @Size ROWS ONLY" : "");

            DataTable dt = new DataTable();
            using (SqlConnection c = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, c))
            {
                cmd.CommandTimeout = 120;
                if (prNo != "") cmd.Parameters.Add("@PartNo", SqlDbType.VarChar, 100).Value = prNo;
                if (partType != "") cmd.Parameters.Add("@PartType", SqlDbType.VarChar, 100).Value = partType;
                if (hasFrom) cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fd.Date;
                if (hasTo) cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = td.Date.AddDays(1);
                if (search != "") cmd.Parameters.Add("@Search", SqlDbType.VarChar, 200).Value = "%" + search + "%";
                if (paged)
                {
                    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = CurrentPage * PageSizeRows;
                    cmd.Parameters.Add("@Size", SqlDbType.Int).Value = PageSizeRows;
                }
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            if (dt.Rows.Count > 0) total = Convert.ToInt32(dt.Rows[0]["TOTAL_ROWS"]);
            return dt;
        }

        private void BindGrid()
        {
            try
            {
                int total;
                DataTable dt = GetLedger(true, out total);
                GridDetail.DataSource = dt;
                GridDetail.DataBind();
                if (GridDetail.HeaderRow != null)
                {
                    GridDetail.UseAccessibleHeader = true;
                    GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                BuildPager(total);
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + ex.Message);
            }
        }

        //// ---------- pager + "Showing x to y of z entries" ----------
        //private void BuildPager(int totalRows)
        //{
        //    int size = PageSizeRows;
        //    int totalPages = (int)Math.Ceiling(totalRows / (double)size);

        //    int from = totalRows == 0 ? 0 : CurrentPage * size + 1;
        //    int to = Math.Min(totalRows, (CurrentPage + 1) * size);
        //    lblInfo.Text = "Showing " + from.ToString("N0") + " to " + to.ToString("N0") +
        //                   " of " + totalRows.ToString("N0") + " entries";

        //    DataTable p = new DataTable();
        //    p.Columns.Add("Text", typeof(string));
        //    p.Columns.Add("Page", typeof(int));
        //    p.Columns.Add("Enabled", typeof(bool));
        //    p.Columns.Add("Css", typeof(string));

        //    if (totalPages > 1)
        //    {
        //        p.Rows.Add("Previous", Math.Max(0, CurrentPage - 1), CurrentPage > 0, "");

        //        int start = Math.Max(0, Math.Min(CurrentPage - 2, totalPages - 5));
        //        int end = Math.Min(totalPages - 1, start + 4);

        //        if (start > 0)
        //        {
        //            p.Rows.Add("1", 0, true, "");
        //            if (start > 1) p.Rows.Add("...", 0, false, "ellipsis");
        //        }
        //        for (int i = start; i <= end; i++)
        //            p.Rows.Add((i + 1).ToString(), i, i != CurrentPage, i == CurrentPage ? "active" : "");
        //        if (end < totalPages - 1)
        //        {
        //            if (end < totalPages - 2) p.Rows.Add("...", 0, false, "ellipsis");
        //            p.Rows.Add(totalPages.ToString(), totalPages - 1, true, "");
        //        }

        //        p.Rows.Add("Next", Math.Min(totalPages - 1, CurrentPage + 1), CurrentPage < totalPages - 1, "");
        //    }
        //    rptPager.DataSource = p;
        //    rptPager.DataBind();
        //}

        // ---------- Excel (all rows for the current filters, not just the page) ----------
        protected void btnExcel_Click(object sender, EventArgs e)
        {
            int total;
            DataTable dt = GetLedger(false, out total);

            StringBuilder sb = new StringBuilder();
            sb.Append("<table border='1'><tr style='background:#005BAC;color:#fff;font-weight:bold'>");
            string[] heads = { "S.No", "Part Number", "Part Name", "Opening Stock", "Received Qty",
                       "Issued Qty", "Closing Qty", "Timestamp", "Part Type" };
            foreach (string h in heads) sb.Append("<th>" + h + "</th>");
            sb.Append("</tr>");
            int n = 1;
            foreach (DataRow r in dt.Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td>" + (n++) + "</td>");
                sb.Append("<td style='mso-number-format:\"\\@\"'>" + HttpUtility.HtmlEncode(Convert.ToString(r["PART_NO"])) + "</td>");
                sb.Append("<td>" + HttpUtility.HtmlEncode(Convert.ToString(r["PART_NAME"])) + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["OPENING_STOCK_QTY"]).ToString("0.000000") + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["RECEIPT_QTY"]).ToString("0.000000") + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["ISSUED_QTY"]).ToString("0.000000") + "</td>");
                sb.Append("<td>" + Convert.ToDecimal(r["CLOSING_QTY"]).ToString("0.000000") + "</td>");
                sb.Append("<td>" + Convert.ToDateTime(r["TIMESTAMP"]).ToString("dd-MMM-yyyy HH:mm") + "</td>");
                sb.Append("<td>" + HttpUtility.HtmlEncode(Convert.ToString(r["TYPE"])) + "</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table>");

            Response.Clear();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment; filename=Stock_Ledger_Report.xls");
            Response.Write("<html><head><meta charset='utf-8'></head><body>" + sb.ToString() + "</body></html>");
            Response.Flush();
            Response.End();
        }

        protected void lnkReceivedQty_Command(object sender, CommandEventArgs e)
        {
            string partNo = Convert.ToString(e.CommandArgument);
            ShowTransactionPopup(partNo, "Received");
        }

        protected void lnkIssuedQty_Command(object sender, CommandEventArgs e)
        {
            string[] values = Convert.ToString(e.CommandArgument).Split('|');

            if (values.Length != 2)
                return;

            string partNo = values[0];

            DateTime transactionDate;
            if (!DateTime.TryParse(values[1], out transactionDate))
                return;

            ShowTransactionPopup(partNo, "Issued", transactionDate);
        }



        private void ShowTransactionPopup(string partNo, string transactionType)
        {
            ShowTransactionPopup(partNo, transactionType, null);
        }

        private void ShowTransactionPopup(
            string partNo,
            string transactionType,
            DateTime? transactionDate)
        {
            lblTransactionPartNo.Text = Server.HtmlEncode(partNo);
            lblTransactionType.Text = transactionType;

            lblReceivedQty.Text = "";
            DataTable dt = new DataTable();

            string connectionString =
                ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

            string query = "";

            if (transactionType == "Received")
            {
                // KEEP YOUR EXISTING RECEIVED QUERY HERE UNCHANGED.
                query = @"
            SELECT
                ISNULL((
                    SELECT SUM(G.QTY - ISNULL(Q.REJ_QTY, 0))
                    FROM (
                        SELECT D.GR_NO, D.PO_NO, D.PART_NO,
                               SUM(TRY_CONVERT(DECIMAL(18,6), D.ACTUAL_QTY)) AS QTY
                        FROM GOODS_RECEIPT_DETAILS D
                        WHERE D.PART_NO = @PartNo
                          AND D.GR_NO LIKE 'SUFGRN%'
                          AND D.GR_NO NOT LIKE 'SUFDCGRN%'
                          AND TRY_CONVERT(DECIMAL(18,6), D.ACTUAL_QTY) > 0
                        GROUP BY D.GR_NO, D.PO_NO, D.PART_NO
                    ) G
                    LEFT JOIN (
                        SELECT GR_NO, PO_NO, PART_NO,
                               SUM(TRY_CONVERT(DECIMAL(18,6), REJECTED_QTY)) AS REJ_QTY
                        FROM QUALITY_TRANSACTION
                        GROUP BY GR_NO, PO_NO, PART_NO
                    ) Q ON Q.GR_NO = G.GR_NO AND Q.PO_NO = G.PO_NO AND Q.PART_NO = G.PART_NO
                ), 0) AS GRN,

                ISNULL((
                    SELECT SUM(TRY_CONVERT(DECIMAL(18,6), D.ACTUAL_QTY))
                    FROM GOODS_RECEIPT_DETAILS D
                    WHERE D.PART_NO = @PartNo
                      AND D.GR_NO LIKE 'PHYGRN%'
                      AND TRY_CONVERT(DECIMAL(18,6), D.ACTUAL_QTY) > 0
                ), 0) AS PHYSICAL,

                ISNULL((
                    SELECT SUM(TRY_CONVERT(DECIMAL(18,6), DC.INWARD_QTY))
                    FROM DC_DETAILS DC
                    WHERE DC.PART_NO = @PartNo
                      AND DC.INWARD_DATE IS NOT NULL
                      AND TRY_CONVERT(DECIMAL(18,6), DC.INWARD_QTY) > 0
                ), 0) AS DC_GR,

                ISNULL((
                    SELECT SUM(
                        ISNULL(TRY_CONVERT(DECIMAL(18,6), W.PRODUCED_QTY), 0)
                        -
                        ISNULL(TRY_CONVERT(DECIMAL(18,6), W.REJE_QTY), 0)
                    )
                    FROM WORKORDER_PRODUCTION_LOG W
                    WHERE W.PART_NO = @PartNo
                      AND CAST(W.[TIMESTAMP] AS DATE) = CAST(GETDATE() AS DATE)
                ), 0) AS WORKORDER";
            }
            else if (transactionType == "Issued")
            {
                query = @"
SELECT
    ISNULL((
        SELECT SUM(TRY_CONVERT(DECIMAL(18,6), M.ISSUED_QTY))
        FROM MATERIAL_ISSUE M
        WHERE M.PART_NO = @PartNo
          AND M.STATUS = 'ISSUED'
          AND ISNULL(M.MATREQ_NO, '') <> 'PHYSICAL-ADJUSTMENT'
          AND ISNULL(M.WO_NO, '') <> 'PHYSICAL'
          AND M.TIME_STAMP >= @FromDate
          AND M.TIME_STAMP < @ToDate
          AND TRY_CONVERT(DECIMAL(18,6), M.ISSUED_QTY) > 0
    ), 0) AS MATERIAL_ISSUE,

    CAST(0 AS DECIMAL(18,6)) AS SALES_ISSUE,

    ISNULL((
        SELECT SUM(TRY_CONVERT(DECIMAL(18,6), D.DELIVERED_QTY))
        FROM DC_DETAILS D
        WHERE D.PART_NO = @PartNo
          AND D.PONO IS NULL
          AND D.[TIMESTAMP] >= @FromDate
          AND D.[TIMESTAMP] < @ToDate
          AND TRY_CONVERT(DECIMAL(18,6), D.DELIVERED_QTY) > 0
    ), 0) AS DC_OUTWARD";
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.Add("@PartNo", SqlDbType.VarChar).Value = partNo;

                    if (transactionType == "Issued")
                    {
                        if (!transactionDate.HasValue)
                            throw new Exception("Transaction date is required for Issued Qty details.");

                        DateTime fromDate = transactionDate.Value.Date;
                        DateTime toDate = fromDate.AddDays(1);

                        cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                        cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    // Get Sales Issue from SUFPAR_TEST database
                    if (transactionType == "Issued" && dt.Rows.Count > 0)
                    {
                        decimal salesIssue = 0;

                        string salesConnectionString =
                            ConfigurationManager.ConnectionStrings["strcon7"].ConnectionString;

                        string salesQuery = @"
        SELECT S.DocDate, S.Qty
        FROM dbo.IRPMulti_Part_Details S
        WHERE UPPER(LTRIM(RTRIM(S.PrdNm))) =
              UPPER(LTRIM(RTRIM(@PartNo)))
          AND S.Qty > 0";

                        DateTime fromDate = transactionDate.Value.Date;
                        DateTime toDate = fromDate.AddDays(1);

                        string[] dateFormats =
                        {
       "yyyy-MM-dd HH:mm:ss:fff",
        "d/M/yyyy",
        "dd/MM/yyyy HH:mm:ss",
        "d/M/yyyy H:mm:ss",
        "dd-MM-yyyy",
        "d-M-yyyy",
        "dd-MM-yyyy HH:mm:ss",
        "yyyy-MM-dd",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-ddTHH:mm:ss",
        "yyyy-MM-ddTHH:mm:ss.fff",
        "dd-MMM-yyyy",
        "dd-MMM-yyyy HH:mm:ss"
    };

                        using (SqlConnection salesCon =
                               new SqlConnection(salesConnectionString))
                        {
                            using (SqlCommand salesCmd =
                                   new SqlCommand(salesQuery, salesCon))
                            {
                                salesCmd.Parameters.Add("@PartNo", SqlDbType.VarChar, 100)
                                    .Value = partNo;

                                salesCon.Open();

                                using (SqlDataReader reader = salesCmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        if (reader["DocDate"] == DBNull.Value ||
                                            reader["Qty"] == DBNull.Value)
                                        {
                                            continue;
                                        }

                                        string docDate =
                                            Convert.ToString(reader["DocDate"]).Trim();

                                        DateTime invoiceDate;

                                        bool validDate = DateTime.TryParseExact(
                                            docDate,
                                            dateFormats,
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out invoiceDate
                                        );

                                        if (!validDate)
                                        {
                                            System.Diagnostics.Debug.WriteLine(
                                                "Invalid Sales Invoice Date: " + docDate
                                            );

                                            continue;
                                        }

                                        if (invoiceDate >= fromDate &&
                                            invoiceDate < toDate)
                                        {
                                            decimal qty = Convert.ToDecimal(reader["Qty"]);

                                            if (qty > 0)
                                            {
                                                salesIssue += qty;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        dt.Rows[0]["SALES_ISSUE"] = salesIssue;
                    }
                }
            }

            if (transactionType == "Received" && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                decimal totalReceived =
                    Convert.ToDecimal(row["GRN"]) +
                    Convert.ToDecimal(row["PHYSICAL"]) +
                    Convert.ToDecimal(row["DC_GR"]) +
                    Convert.ToDecimal(row["WORKORDER"]);

                lblReceivedQty.Text = totalReceived.ToString("N2");
            }

            if (transactionType == "Issued" && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                decimal totalIssued =
                    Convert.ToDecimal(row["MATERIAL_ISSUE"]) +
                    Convert.ToDecimal(row["SALES_ISSUE"]) +
                    Convert.ToDecimal(row["DC_OUTWARD"]);

                lblReceivedQty.Text = totalIssued.ToString("N2");
            }

            if (transactionType == "Received")
            {
                lblTotalQtyCaption.Text = "Total Received Qty:";

                gvReceivedDetails.Visible = true;
                gvIssuedDetails.Visible = false;

                gvReceivedDetails.DataSource = dt;
                gvReceivedDetails.DataBind();
            }
            else if (transactionType == "Issued")
            {
                lblTotalQtyCaption.Text = "Total Issued Qty:";

                gvReceivedDetails.Visible = false;
                gvIssuedDetails.Visible = true;

                foreach (DataColumn column in dt.Columns)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Issued Column: " + column.ColumnName
                    );
                }

                gvIssuedDetails.DataSource = dt;
                gvIssuedDetails.DataBind();
            }

            ScriptManager.RegisterStartupScript(
     this,
     this.GetType(),
     "ShowTransactionModal",
     "$('#transactionModal').modal('show');",
     true
 );
        }

        public int CurrentPage
        {
            get { return ViewState["CurrentPage"] == null ? 0 : (int)ViewState["CurrentPage"]; }
            set { ViewState["CurrentPage"] = value; }
        }


        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            CurrentPage = Convert.ToInt32(e.CommandArgument);
            BindGrid();
        }

        private void BuildPager(int totalRows)
        {
            int size = PageSizeRows;
            int totalPages = (int)Math.Ceiling(totalRows / (double)size);

            int from = totalRows == 0 ? 0 : CurrentPage * size + 1;
            int to = Math.Min(totalRows, (CurrentPage + 1) * size);
            lblInfo.Text = "Showing " + from.ToString("N0") + " to " + to.ToString("N0") +
                           " of " + totalRows.ToString("N0") + " entries";

            DataTable p = new DataTable();
            p.Columns.Add("Text", typeof(string));
            p.Columns.Add("Page", typeof(int));
            p.Columns.Add("Enabled", typeof(bool));
            p.Columns.Add("Css", typeof(string));

            if (totalPages > 1)
            {
                p.Rows.Add("Previous", Math.Max(0, CurrentPage - 1), CurrentPage > 0, "");

                // window of 5 page numbers around the current page
                int start = Math.Max(0, Math.Min(CurrentPage - 2, totalPages - 5));
                int end = Math.Min(totalPages - 1, start + 4);

                // first page + "..." when the window doesn't start at page 1
                if (start > 0)
                {
                    p.Rows.Add("1", 0, true, "");
                    if (start > 1) p.Rows.Add("...", 0, false, "ellipsis");
                }

                for (int i = start; i <= end; i++)
                    p.Rows.Add((i + 1).ToString(), i, i != CurrentPage, i == CurrentPage ? "active" : "");

                // "..." + last page when the window doesn't reach the end
                if (end < totalPages - 1)
                {
                    if (end < totalPages - 2) p.Rows.Add("...", 0, false, "ellipsis");
                    p.Rows.Add(totalPages.ToString(), totalPages - 1, true, "");
                }

                p.Rows.Add("Next", Math.Min(totalPages - 1, CurrentPage + 1), CurrentPage < totalPages - 1, "");
            }
            rptPager.DataSource = p;
            rptPager.DataBind();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("STOCK_LEDGER_REPORT.aspx");
        }
    }
}