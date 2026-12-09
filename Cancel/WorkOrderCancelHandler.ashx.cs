using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace IERP
{
    public class WorkOrderCancelHandler : IHttpHandler, IReadOnlySessionState
    {
        // TODO: set to the WEBPRIVILEGE index you create for this page (value "3" = allowed)
        private const int CANCEL_PRIV_INDEX = 99;

        private static readonly string ConnStr =
            ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        private static readonly JavaScriptSerializer Json =
            new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        public bool IsReusable { get { return false; } }

        // errors the user should see as-is (business rules)
        private class BizException : Exception
        {
            public BizException(string msg) : base(msg) { }
        }

        // ------------------------------------------------------------------
        //  What a work order has reached so far
        // ------------------------------------------------------------------
        private class CancelSummary
        {
            public string Status, ItemNo, ItemName;
            public int MrCount;
            public DataTable Issues;
            public int ProdCount;

            public bool HasProduction { get { return ProdCount > 0; } }
            public bool HasIssue { get { return Issues != null && Issues.Rows.Count > 0; } }
            public bool HasRequest { get { return MrCount > 0; } }

            // Production Done work orders cannot be cancelled
            public bool IsCancellable { get { return !HasProduction; } }

            public string StageText
            {
                get
                {
                    if (HasProduction) return "Production Done";
                    if (HasIssue) return "Material Issued";
                    if (HasRequest) return "Material Requested";
                    return "WO Created";
                }
            }

            public List<string> RevertLines
            {
                get
                {
                    var l = new List<string>();
                    if (HasIssue)
                    {
                        l.Add("Return the issued material to stock");
                        l.Add("Cancel the material request");
                    }
                    else if (HasRequest)
                    {
                        l.Add("Cancel the material request");
                        l.Add("No stock change (nothing was issued)");
                    }
                    else
                    {
                        l.Add("Cancel the work order (nothing else was started)");
                    }
                    return l;
                }
            }
        }

        // ------------------------------------------------------------------
        //  Entry point
        // ------------------------------------------------------------------
        public void ProcessRequest(HttpContext ctx)
        {
            ctx.Response.ContentType = "application/json";
            ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            try
            {
                // 1. logged in?
                if (ctx.Session == null || ctx.Session["id"] == null || ctx.Session["disname"] == null)
                {
                    Write(ctx, new { success = false, sessionExpired = true, message = "Session expired. Please login again." });
                    return;
                }

                // 2. only AJAX POST calls from our own page
                if (ctx.Request.HttpMethod != "POST" ||
                    !string.Equals(ctx.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
                {
                    Write(ctx, new { success = false, message = "Invalid request." });
                    return;
                }

                string action = (ctx.Request.Form["action"] ?? "").Trim().ToLowerInvariant();

                switch (action)
                {
                    case "list": Write(ctx, ListWorkOrders(ctx)); break;
                    case "details": Write(ctx, GetDetails(ctx)); break;
                    case "cancel": Write(ctx, CancelWorkOrder(ctx)); break;
                    default: Write(ctx, new { success = false, message = "Unknown action." }); break;
                }
            }
            catch (BizException bx)
            {
                Write(ctx, new { success = false, message = bx.Message });
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
                Write(ctx, new { success = false, message = "Something went wrong. Nothing was changed." });
            }
        }

        private static void Write(HttpContext ctx, object obj)
        {
            ctx.Response.Write(Json.Serialize(obj));
        }

        // ------------------------------------------------------------------
        //  Action: list  (grid data)
        // ------------------------------------------------------------------
        private object ListWorkOrders(HttpContext ctx)
        {
            const string sql = @"
SELECT W.WO_NO, W.BOM_NO, W.Item_No, W.item_name, W.QuantitytoProduce,
       W.WO_Department AS Department, W.STATUS,
       CASE
         WHEN EXISTS (SELECT 1 FROM WORKORDER_DETAILS D
                      WHERE D.WO_NO = W.WO_NO AND ISNULL(D.STATUS,'') <> 'CANCELLED')
              THEN 'Production Done'
         WHEN EXISTS (SELECT 1 FROM MATERIAL_ISSUE MI
                      WHERE ISNULL(MI.STATUS,'') <> 'CANCELLED'
                        AND (MI.WO_NO = W.WO_NO
                             OR MI.MATREQ_NO IN (SELECT R2.MATREQ_NO FROM MATERIAL_REQUEST R2
                                                 WHERE R2.WO_NO = W.WO_NO)))
              THEN 'Material Issued'
         WHEN EXISTS (SELECT 1 FROM MATERIAL_REQUEST R
                      WHERE R.WO_NO = W.WO_NO AND ISNULL(R.STATUS,'') <> 'Cancelled')
              THEN 'Material Requested'
         ELSE 'WO Created'
       END AS STAGE
FROM tbl_WorkOrder W
WHERE ISNULL(W.STATUS,'') <> 'Cancelled'
ORDER BY W.ID DESC";

            bool userAllowed = CanCancel(ctx);
            var rows = new List<object>();

            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.CommandTimeout = 60;
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string stage = Convert.ToString(r["STAGE"]);
                        rows.Add(new
                        {
                            woNo = Convert.ToString(r["WO_NO"]),
                            bomNo = Convert.ToString(r["BOM_NO"]),
                            itemNo = Convert.ToString(r["Item_No"]),
                            itemName = Convert.ToString(r["item_name"]),
                            qty = Convert.ToString(r["QuantitytoProduce"]),
                            department = Convert.ToString(r["Department"]),
                            status = Convert.ToString(r["STATUS"]),
                            stage = stage,
                            // X button only for allowed users and never after production is done
                            canCancel = userAllowed && stage != "Production Done"
                        });
                    }
                }
            }

            return new { success = true, data = rows };
        }

        // ------------------------------------------------------------------
        //  Action: details  (popup content)
        // ------------------------------------------------------------------
        private object GetDetails(HttpContext ctx)
        {
            if (!CanCancel(ctx))
                throw new BizException("You do not have permission to cancel a Work Order.");

            string woNo = GetWoNo(ctx);

            CancelSummary s;
            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                s = LoadSummary(con, null, woNo, false);
            }

            if (s == null) throw new BizException("Work Order not found.");
            if (s.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                throw new BizException("Work Order is already cancelled.");
            if (!s.IsCancellable)
                throw new BizException("Production is already done for this Work Order, so it cannot be cancelled.");

            var issues = new List<object>();
            if (s.HasIssue)
            {
                foreach (DataRow r in s.Issues.Rows)
                {
                    issues.Add(new
                    {
                        partNo = Convert.ToString(r["PART_NO"]),
                        partName = Convert.ToString(r["PART_NAME"]),
                        qty = Convert.ToDecimal(r["ISSUED_QTY"])
                    });
                }
            }

            return new
            {
                success = true,
                data = new
                {
                    woNo = woNo,
                    item = s.ItemNo + " | " + s.ItemName,
                    stage = s.StageText,
                    revertLines = s.RevertLines,
                    issues = issues
                }
            };
        }

        // ------------------------------------------------------------------
        //  Action: cancel  (one transaction, all or nothing)
        // ------------------------------------------------------------------
        private object CancelWorkOrder(HttpContext ctx)
        {
            if (!CanCancel(ctx))
                throw new BizException("You do not have permission to cancel a Work Order.");

            string woNo = GetWoNo(ctx);

            // reason is optional: empty -> NULL in the database
            string reason = (ctx.Request.Form["reason"] ?? "").Trim();
            if (reason.Length > 500) reason = reason.Substring(0, 500);

            string user = ctx.Session["disname"].ToString();
            DateTime now = DateTime.Now;
            string stageWas;

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // 1. lock WO row and re-read everything inside the transaction
                        CancelSummary s = LoadSummary(con, tx, woNo, true);
                        if (s == null) throw new BizException("Work Order not found.");
                        if (s.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                            throw new BizException("Work Order is already cancelled.");
                        if (!s.IsCancellable)
                            throw new BizException("Production is already done for this Work Order, so it cannot be cancelled.");

                        // 2. MATERIAL ISSUE (only if issued): add stock back, flag rows
                        if (s.HasIssue)
                        {
                            foreach (DataRow r in s.Issues.Rows)
                            {
                                decimal qty = Convert.ToDecimal(r["ISSUED_QTY"]);
                                string part = r["PART_NO"].ToString();
                                string gr = r["GR_NO"] == DBNull.Value ? "" : r["GR_NO"].ToString();
                                ReverseStock(con, tx, part, gr, qty, user, now);
                            }

                            foreach (DataRow r in s.Issues.Rows)
                            {
                                using (var cmd = new SqlCommand(
                                    "UPDATE MATERIAL_ISSUE SET STATUS = 'CANCELLED' WHERE ID = @ID", con, tx))
                                {
                                    cmd.Parameters.AddWithValue("@ID", r["ID"]);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // 3. MATERIAL REQUEST (open or closed, both get cancelled)
                        Exec(con, tx, @"UPDATE MATERIAL_REQUEST
                                        SET STATUS = 'Cancelled', CANCEL_REASON = @R, CANCELLED_BY = @U, CANCELLED_ON = @T
                                        WHERE WO_NO = @WO AND ISNULL(STATUS,'') <> 'Cancelled'",
                             woNo, reason, user, now);

                        // 4. WORK ORDER itself
                        Exec(con, tx, @"UPDATE tbl_WorkOrder
                                        SET STATUS = 'Cancelled', CANCEL_REASON = @R, CANCELLED_BY = @U, CANCELLED_ON = @T
                                        WHERE WO_NO = @WO",
                             woNo, reason, user, now);

                        tx.Commit();
                        stageWas = s.StageText;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            return new
            {
                success = true,
                message = "Work Order " + woNo + " cancelled successfully (it was at: " + stageWas + ")."
            };
        }

        // ------------------------------------------------------------------
        //  Helpers
        // ------------------------------------------------------------------
        private static string GetWoNo(HttpContext ctx)
        {
            string wo = (ctx.Request.Form["wo"] ?? "").Trim();
            if (wo.Length == 0 || wo.Length > 50)
                throw new BizException("Invalid Work Order number.");
            return wo;
        }

        private static string[] GetPrivileges(string userId)
        {
            const string sql = "SELECT [WEBPRIVILEGE] FROM [USER_MASTER] WHERE [USER_ID] = @uid";
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                        return rdr["WEBPRIVILEGE"].ToString().Split(',');
                }
            }
            return new string[0];
        }

        // ADMIN always allowed; others only if privilege value is "3"
        private static bool CanCancel(HttpContext ctx)
        {
            string name = ctx.Session["disname"] != null ? ctx.Session["disname"].ToString() : "";
            if (name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
                return true;

            string uid = ctx.Session["id"] != null ? ctx.Session["id"].ToString() : "";
            if (string.IsNullOrEmpty(uid)) return false;

            string[] p = GetPrivileges(uid);
            return p.Length > CANCEL_PRIV_INDEX && p[CANCEL_PRIV_INDEX].Trim() == "3";
        }

        private static CancelSummary LoadSummary(SqlConnection con, SqlTransaction tx, string woNo, bool lockRow)
        {
            var s = new CancelSummary();

            string hint = lockRow ? " WITH (UPDLOCK, HOLDLOCK)" : "";
            using (var cmd = new SqlCommand(
                "SELECT STATUS, Item_No, item_name FROM tbl_WorkOrder" + hint + " WHERE WO_NO = @WO", con, tx))
            {
                cmd.Parameters.AddWithValue("@WO", woNo);
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read()) return null;
                    s.Status = rdr["STATUS"].ToString();
                    s.ItemNo = rdr["Item_No"].ToString();
                    s.ItemName = rdr["item_name"].ToString();
                }
            }

            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM MATERIAL_REQUEST WHERE WO_NO = @WO AND ISNULL(STATUS,'') <> 'Cancelled'", con, tx))
            {
                cmd.Parameters.AddWithValue("@WO", woNo);
                s.MrCount = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (var cmd = new SqlCommand(@"
SELECT ID, PART_NO, PART_NAME, GR_NO, ISSUED_QTY
FROM MATERIAL_ISSUE
WHERE ISNULL(STATUS,'') <> 'CANCELLED'
  AND (WO_NO = @WO OR MATREQ_NO IN (SELECT MATREQ_NO FROM MATERIAL_REQUEST WHERE WO_NO = @WO))", con, tx))
            {
                cmd.Parameters.AddWithValue("@WO", woNo);
                s.Issues = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(s.Issues);
            }

            using (var cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM WORKORDER_DETAILS
WHERE WO_NO = @WO AND ISNULL(STATUS,'') <> 'CANCELLED'", con, tx))
            {
                cmd.Parameters.AddWithValue("@WO", woNo);
                s.ProdCount = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return s;
        }

        // Opposite of Material Issue: QTY - issued  ->  QTY + issued
        private static void ReverseStock(SqlConnection con, SqlTransaction tx, string partNo, string grNo, decimal qty, string user, DateTime now)
        {
            if (!string.IsNullOrEmpty(grNo))
            {
                using (var cmd = new SqlCommand(@"
UPDATE STORE_TRANSACTION
SET QTY = QTY + @Qty, UserStamp = @U, TimeStamp = @T
WHERE GR_NO = @GR AND PART_NO = @PART", con, tx))
                {
                    cmd.Parameters.AddWithValue("@Qty", qty);
                    cmd.Parameters.AddWithValue("@U", user);
                    cmd.Parameters.AddWithValue("@T", now);
                    cmd.Parameters.AddWithValue("@GR", grNo);
                    cmd.Parameters.AddWithValue("@PART", partNo);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new BizException("STORE_TRANSACTION row not found for GR " + grNo + " / part " + partNo + ".");
                }
            }

            using (var cmd = new SqlCommand(@"
UPDATE STOCK
SET QTY = QTY + @Qty, F_USER_STAMP = @U, F_TIME_STAMP = @T
WHERE PART_ID = @PART", con, tx))
            {
                cmd.Parameters.AddWithValue("@Qty", qty);
                cmd.Parameters.AddWithValue("@U", user);
                cmd.Parameters.AddWithValue("@T", now);
                cmd.Parameters.AddWithValue("@PART", partNo);
                if (cmd.ExecuteNonQuery() == 0)
                    throw new BizException("STOCK row not found for part " + partNo + ".");
            }
        }

        // adds only the parameters the SQL actually uses; empty reason is saved as NULL
        private static void Exec(SqlConnection con, SqlTransaction tx, string sql, string wo, string reason, string user, DateTime now)
        {
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@WO", wo);
                if (sql.Contains("@R"))
                    cmd.Parameters.AddWithValue("@R", string.IsNullOrEmpty(reason) ? (object)DBNull.Value : reason);
                if (sql.Contains("@U")) cmd.Parameters.AddWithValue("@U", user);
                if (sql.Contains("@T")) cmd.Parameters.AddWithValue("@T", now);
                cmd.ExecuteNonQuery();
            }
        }
    }
}