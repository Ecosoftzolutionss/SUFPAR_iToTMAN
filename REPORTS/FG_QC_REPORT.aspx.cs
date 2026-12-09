using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web;
using System.Web.UI.WebControls;

namespace IERP.REPORTS
{
    public partial class FG_QC_REPORT : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            lbusername.Text = Session["disname"].ToString();

            if (!IsPostBack)
            {
                BindPartDropdown();
                BindReport(); // Load all data initially
            }
        }

        //private void BindPartDropdown()
        //{
        //    using (SqlConnection con = new SqlConnection(cs))
        //    {
        //        string query = @"
        //            SELECT DISTINCT PM.PART_NO, PM.PART_NAME 
        //            FROM FG_QUALITY_INSPECTION FGI
        //            INNER JOIN PART_MASTER PM ON FGI.PART_ID = PM.PART_NO
        //            ORDER BY PM.PART_NO";

        //        SqlCommand cmd = new SqlCommand(query, con);
        //        con.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();
        //        DataTable dt = new DataTable();
        //        dt.Load(reader);

        //        dt.Columns.Add("DisplayText", typeof(string), "PART_NO + ' | ' + PART_NAME");

        //        ddlPartNo.DataSource = dt;
        //        ddlPartNo.DataTextField = "DisplayText";
        //        ddlPartNo.DataValueField = "PART_NO";
        //        ddlPartNo.DataBind();

        //        ddlPartNo.Items.Insert(0, new ListItem("All Parts", ""));
        //    }
        //}

        private void BindPartDropdown()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            SELECT DISTINCT PART_NO, PART_NAME
            FROM QUALITY_TRANSACTION
            WHERE ISNULL(TRY_CONVERT(DECIMAL(18,2), REJECTED_QTY), 0) > 0
            ORDER BY PART_NO";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dt.Columns.Add(
                        "DisplayText",
                        typeof(string),
                        "PART_NO + ' | ' + PART_NAME"
                    );

                    ddlPartNo.DataSource = dt;
                    ddlPartNo.DataTextField = "DisplayText";
                    ddlPartNo.DataValueField = "PART_NO";
                    ddlPartNo.DataBind();

                    ddlPartNo.Items.Insert(0, new ListItem("All Parts", ""));
                }
            }
        }

        //private void BindReport()
        //{
        //    using (SqlConnection con = new SqlConnection(cs))
        //    {
        //        string query = @"
        //            SELECT 
        //                FGI.FG_QC_NO,
        //                FGI.PART_ID AS PART_NO,
        //                PM.PART_NAME,
        //                FGI.QTY AS REJECTED_QTY,
        //                FGI.F_REMARK,
        //                FGI.IMAGE_PATH
        //            FROM FG_QUALITY_INSPECTION FGI
        //            LEFT JOIN PART_MASTER PM ON FGI.PART_ID = PM.PART_NO
        //            --WHERE FGI.QTY > 0";

        //        // Filters

        //        if (!string.IsNullOrEmpty(ddlPartNo.SelectedValue))
        //        {
        //            query += " AND FGI.PART_ID = @PartNo";
        //        }

        //        query += " ORDER BY FGI.F_TIME_STAMP DESC";

        //        SqlCommand cmd = new SqlCommand(query, con);
        //        if (!string.IsNullOrEmpty(ddlPartNo.SelectedValue))
        //            cmd.Parameters.AddWithValue("@PartNo", ddlPartNo.SelectedValue);

        //        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        DataTable dt = new DataTable();
        //        da.Fill(dt);

        //        if (dt.Rows.Count == 0)
        //        {
        //            dt.Rows.Add(dt.NewRow());
        //            gvFGQCReport.DataSource = dt;
        //            gvFGQCReport.DataBind();
        //            gvFGQCReport.Rows[0].Cells.Clear();
        //            gvFGQCReport.Rows[0].Cells.Add(new TableCell()
        //            {
        //                ColumnSpan = gvFGQCReport.Columns.Count,
        //                Text = "No Rejection Records Found",
        //                HorizontalAlign = HorizontalAlign.Center,
        //                ForeColor = System.Drawing.Color.Red,
        //                Font = { Bold = true }
        //            });
        //        }
        //        else
        //        {
        //            gvFGQCReport.DataSource = dt;
        //            gvFGQCReport.DataBind();
        //        }

        //        gvFGQCReport.UseAccessibleHeader = true;
        //        if (gvFGQCReport.HeaderRow != null)
        //            gvFGQCReport.HeaderRow.TableSection = TableRowSection.TableHeader;
        //    }
        //}



        private void BindReport()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            SELECT
                QC_NO,
                PART_NO,
                PART_NAME,
                ISNULL(TRY_CONVERT(DECIMAL(18,2), REJECTED_QTY), 0) AS REJECTED_QTY,
                REMARKS AS F_REMARK,
                IMAGE_PATH,
                CASE
                    WHEN IMAGE_PATH IS NOT NULL
                         AND DATALENGTH(IMAGE_PATH) > 0
                    THEN CAST(1 AS BIT)
                    ELSE CAST(0 AS BIT)
                END AS HAS_PDF
            FROM QUALITY_TRANSACTION
            WHERE ISNULL(TRY_CONVERT(DECIMAL(18,2), REJECTED_QTY), 0) > 0";

                if (!string.IsNullOrEmpty(ddlPartNo.SelectedValue))
                {
                    query += " AND PART_NO = @PartNo";
                }

                query += " ORDER BY [TIMESTAMP] DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(ddlPartNo.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PartNo",
                            ddlPartNo.SelectedValue
                        );
                    }

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    gvFGQCReport.DataSource = dt;
                    gvFGQCReport.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        gvFGQCReport.Rows[0].Cells.Clear();

                        gvFGQCReport.Rows[0].Cells.Add(new TableCell
                        {
                            ColumnSpan = gvFGQCReport.Columns.Count,
                            Text = "No Rejection Records Found",
                            HorizontalAlign = HorizontalAlign.Center,
                            ForeColor = System.Drawing.Color.Red
                        });
                    }

                    gvFGQCReport.UseAccessibleHeader = true;

                    if (gvFGQCReport.HeaderRow != null)
                    {
                        gvFGQCReport.HeaderRow.TableSection =
                            TableRowSection.TableHeader;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindReport();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlPartNo.SelectedIndex = 0;
            BindReport();
        }

        protected void gvFGQCReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                // Optional: styling
            }
        }
        //protected void gvFGQCReport_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName != "DownloadQCPDF")
        //        return;

        //    string[] valueFromFrontEnd = e.CommandArgument.ToString().Split('|');
        //    string qcNo = valueFromFrontEnd[0];
        //    string partID = valueFromFrontEnd[1];
        //    byte[] pdfBytes = null;

        //    string sql = @"SELECT IMAGE_PATH 
        //           FROM FG_QUALITY_INSPECTION 
        //           WHERE FG_QC_NO = @FG_QC_NO AND PART_ID = @partID";

        //    using (SqlConnection con = new SqlConnection(cs))
        //    using (SqlCommand cmd = new SqlCommand(sql, con))
        //    {
        //        cmd.Parameters.AddWithValue("@FG_QC_NO", qcNo);
        //        cmd.Parameters.AddWithValue("@partID", partID);
        //        con.Open();

        //        object result = cmd.ExecuteScalar();
        //        if (result != null && result != DBNull.Value)
        //            pdfBytes = (byte[])result;
        //    }

        //    if (pdfBytes != null && pdfBytes.Length > 0)
        //    {
        //        Response.Clear();
        //        Response.ContentType = "application/pdf";
        //        Response.AddHeader("Content-Disposition",
        //            $"inline; filename=FG_QC_{qcNo}.pdf");
        //        Response.BinaryWrite(pdfBytes);
        //        Response.End();
        //    }

        //    BindReport();
        //}


        protected void gvFGQCReport_RowCommand(
    object sender,
    GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DownloadQCPDF")
                return;

            string[] values = Convert.ToString(e.CommandArgument).Split('|');

            if (values.Length != 2)
                return;

            string qcNo = values[0];
            string partNo = values[1];

            byte[] pdfBytes = null;

            string sql = @"
        SELECT IMAGE_PATH
        FROM QUALITY_TRANSACTION
        WHERE QC_NO = @QC_NO
          AND PART_NO = @PART_NO";

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@QC_NO", qcNo);
                cmd.Parameters.AddWithValue("@PART_NO", partNo);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    pdfBytes = (byte[])result;
                }
            }

            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "inline; filename=\"FG_QC_" + qcNo + ".pdf\""
                );

                Response.BinaryWrite(pdfBytes);
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "NoPDF",
                "alert('No PDF file found for this QC record.');",
                true
            );
        }

    }
}