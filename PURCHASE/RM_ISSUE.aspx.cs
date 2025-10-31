using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IERP.PURCHASE
{
    public partial class RM_ISSUE : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            if (!IsPostBack)
            {

            }
            DetailGrid();
        }
        private void DetailGrid()
        {
            con.Open();
            //SqlCommand cmd = new SqlCommand(" SELECT *  FROM MATERIAL_REQUEST WHERE STATUS = 'Open' and  WO_NO is NOT NULL ORDER BY ID DESC; ", con);
            //SqlCommand cmd = new SqlCommand(" SELECT *  FROM MATERIAL_REQUEST WHERE STATUS = 'Open'  ORDER BY ID DESC; ", con);
            SqlCommand cmd = new SqlCommand("SELECT MR.* FROM MATERIAL_REQUEST MR JOIN PART_MASTER PM ON MR.PART_NO = PM.PART_NO WHERE MR.STATUS = 'Open' AND PM.type = 'RAW MATERIAL' ORDER BY MR.ID DESC; ", con);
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

        protected void Issue_Command(object sender, CommandEventArgs e)
        {
            //string mtno = e.CommandArgument.ToString();
            //Session["mtno"] = mtno;
            //Response.Redirect("WORK_ISSUE.aspx");
            string[] args = e.CommandArgument.ToString().Split('|');
            string matReqNo = args[0];  // MATREQ_NO
            string partNo = args[1];    // PART_NO
            string partName = args[2];
            string issueDate = args[3];  // ISSUE_DATE
            string line = args[4];      // LINE
            Session["mtno"] = matReqNo;
            Session["partNo"] = partNo;
            Session["partName"] = partName;
            Session["issueDate"] = issueDate;
            Session["line"] = line;
            Response.Redirect("RM_PROISSUE.aspx");

        }
    }


    }