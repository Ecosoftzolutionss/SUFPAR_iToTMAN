using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace IERP.CancelPages
{
    public class POCancelHandler : IHttpHandler, IReadOnlySessionState
    {
        private static readonly string ConnStr =
            ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        // Approved PO status (change here if your approval sets a different value)
        private const string ApprovedStatus = "Open";

        private static readonly JavaScriptSerializer Json =
            new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext ctx)
        {
            ctx.Response.ContentType = "application/json";
            ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            try
            {
                // same login check as the page
                if (ctx.Session == null || ctx.Session["id"] == null)
                {
                    Write(ctx, new { success = false, sessionExpired = true, message = "Session expired. Please login again." });
                    return;
                }

                // only AJAX POST calls from our own page
                if (ctx.Request.HttpMethod != "POST" ||
                    !string.Equals(ctx.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
                {
                    Write(ctx, new { success = false, message = "Invalid request." });
                    return;
                }

                string action = (ctx.Request.Form["action"] ?? "").Trim().ToLowerInvariant();

                switch (action)
                {
                    case "list": Write(ctx, ListPOs(ctx)); break;
                    case "cancel": Write(ctx, CancelPO(ctx)); break;
                    default: Write(ctx, new { success = false, message = "Unknown action." }); break;
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                Write(ctx, new { success = false, message = "Something went wrong: " + ex.Message });
            }
        }

        private static void Write(HttpContext ctx, object obj)
        {
            ctx.Response.Write(Json.Serialize(obj));
        }

        // ------------------------------------------------------------------
        //  list  (same query as BindGrid)
        // ------------------------------------------------------------------
        private object ListPOs(HttpContext ctx)
        {
            const string sql = @"
                SELECT ID, PO_NO, PO_COMPANYID, PO_COMPANYNAME, PO_EXPIRYDATE, PO_TYPE, PO_NET_AMT
                FROM PURCHASE_ORDER
                WHERE PO_STATUS = @status
                  AND (@s = '' OR PO_NO LIKE '%' + @s + '%'
                               OR PO_COMPANYID LIKE '%' + @s + '%'
                               OR PO_COMPANYNAME LIKE '%' + @s + '%')
                ORDER BY ID DESC";

            string search = (ctx.Request.Form["search"] ?? "").Trim();
            var rows = new List<object>();

            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@status", ApprovedStatus);
                cmd.Parameters.AddWithValue("@s", search);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        rows.Add(new
                        {
                            poNo = Convert.ToString(r["PO_NO"]),
                            supplierId = Convert.ToString(r["PO_COMPANYID"]),
                            supplierName = Convert.ToString(r["PO_COMPANYNAME"]),
                            expiry = r["PO_EXPIRYDATE"] == DBNull.Value
                                        ? ""
                                        : Convert.ToDateTime(r["PO_EXPIRYDATE"]).ToString("dd-MM-yyyy"),
                            poType = Convert.ToString(r["PO_TYPE"]),
                            amount = r["PO_NET_AMT"] == DBNull.Value
                                        ? ""
                                        : Convert.ToDecimal(r["PO_NET_AMT"]).ToString("N2")
                        });
                    }
                }
            }

            return new { success = true, data = rows };
        }

        // ------------------------------------------------------------------
        //  cancel  (same logic as lnkCancel_Command)
        // ------------------------------------------------------------------
        private object CancelPO(HttpContext ctx)
        {
            string poNo = (ctx.Request.Form["po"] ?? "").Trim();
            if (poNo.Length == 0)
                return new { success = false, message = "Invalid PO number." };

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // Block cancel if any quantity has already been received against this PO
                        using (var chk = new SqlCommand(
                            "SELECT COUNT(*) FROM PURCHASE_ORDERDETAILS WHERE PO_NO=@po AND PO_BALQTY <> PO_QTY", con, tx))
                        {
                            chk.Parameters.AddWithValue("@po", poNo);
                            if ((int)chk.ExecuteScalar() > 0)
                            {
                                tx.Rollback();
                                return new { success = false, message = "Cannot cancel: goods already received against this PO." };
                            }
                        }

                        // 1. Update the PO header
                        int rows;
                        using (var upd = new SqlCommand(
                            "UPDATE PURCHASE_ORDER SET PO_STATUS='CANCELLED' WHERE PO_NO=@po AND PO_STATUS=@status", con, tx))
                        {
                            upd.Parameters.AddWithValue("@po", poNo);
                            upd.Parameters.AddWithValue("@status", ApprovedStatus);
                            rows = upd.ExecuteNonQuery();
                        }

                        if (rows == 0)
                        {
                            tx.Rollback();
                            return new { success = false, message = "PO status has changed; it can no longer be cancelled." };
                        }

                        // 2. Update the PO detail lines
                        using (var updD = new SqlCommand(
                            "UPDATE PURCHASE_ORDERDETAILS SET PO_STATUS='CANCELLED' WHERE PO_NO=@po", con, tx))
                        {
                            updD.Parameters.AddWithValue("@po", poNo);
                            updD.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return new { success = true, message = "PO " + poNo + " cancelled successfully." };
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        Utilities.LogErrors(ex);
                        return new { success = false, message = "Cancel failed: " + ex.Message };
                    }
                }
            }
        }
    }
}