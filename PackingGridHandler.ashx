<%@ WebHandler Language="C#" Class="IERP.PackingGridHandler" %>
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace IERP
{
    public class PackingGridHandler : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        // DataTables column index -> real SQL column (whitelist, prevents SQL injection)
        private static readonly string[] SortCols =
            { null, "PACKING_NO", "PART_NO", "PART_NAME", "STUFF_QTY", "QTY", null };

        public void ProcessRequest(HttpContext ctx)
        {
            ctx.Response.ContentType = "application/json";

            if (ctx.Session["id"] == null)
            {
                ctx.Response.StatusCode = 401;
                ctx.Response.Write("{}");
                return;
            }

            int draw = ToInt(ctx.Request["draw"], 1);
            int start = Math.Max(0, ToInt(ctx.Request["start"], 0));
            int length = ToInt(ctx.Request["length"], 10);
            if (length < 1 || length > 100) length = 10;

            string search = (ctx.Request["search[value]"] ?? "").Trim();
            int ordCol = ToInt(ctx.Request["order[0][column]"], -1);
            string ordDir = (ctx.Request["order[0][dir]"] == "asc") ? "ASC" : "DESC";

            string orderBy = "F_TIME_STAMP DESC, ID DESC";
            if (ordCol > 0 && ordCol < SortCols.Length && SortCols[ordCol] != null)
                orderBy = SortCols[ordCol] + " " + ordDir + ", ID DESC";

            // Default: previous month start -> next month start.
            // Send all=1 (used by MANUAL_PACKING) to page through the full history instead.
            string baseWhere = (ctx.Request["all"] == "1") ? "1=1" : @"F_TIME_STAMP >= DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                                 AND F_TIME_STAMP <  DATEADD(MONTH,  1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))";

            string searchWhere = "";
            if (search.Length > 0)
                searchWhere = " AND (PACKING_NO LIKE @s OR PART_NO LIKE @s OR PART_NAME LIKE @s)";

            int total = 0, filtered = 0;
            var rows = new List<object[]>();

            string cs = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
            using (var con = new SqlConnection(cs))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM PACKING_DETAILS WHERE " + baseWhere, con))
                {
                    total = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM PACKING_DETAILS WHERE " + baseWhere + searchWhere, con))
                {
                    if (search.Length > 0) cmd.Parameters.AddWithValue("@s", "%" + search + "%");
                    filtered = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string sql = @"SELECT ID, PACKING_NO, PART_NO, PART_NAME, STUFF_QTY, QTY
                               FROM PACKING_DETAILS
                               WHERE " + baseWhere + searchWhere + @"
                               ORDER BY " + orderBy + @"
                               OFFSET @start ROWS FETCH NEXT @len ROWS ONLY";

                using (var cmd = new SqlCommand(sql, con))
                {
                    if (search.Length > 0) cmd.Parameters.AddWithValue("@s", "%" + search + "%");
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@len", length);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            rows.Add(new object[]
                            {
                                r["ID"].ToString(),
                                r["PACKING_NO"].ToString(),
                                r["PART_NO"].ToString(),
                                r["PART_NAME"].ToString(),
                                r["STUFF_QTY"].ToString(),
                                r["QTY"].ToString()
                            });
                        }
                    }
                }
            }

            var json = new JavaScriptSerializer().Serialize(new
            {
                draw = draw,
                recordsTotal = total,
                recordsFiltered = filtered,
                data = rows
            });
            ctx.Response.Write(json);
        }

        private static int ToInt(string s, int def)
        {
            int v;
            return int.TryParse(s, out v) ? v : def;
        }
    }
}
