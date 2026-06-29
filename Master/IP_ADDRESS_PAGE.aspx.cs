using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace IERP
{
    public partial class IP_ADDRESS_PAGE : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lbusername.Text = Session["username"]?.ToString() ?? "Guest";
                BindGrid();
            }
        }

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT ID, IPADDRESS, TIMESTAMP, USERSMA FROM IP_ADDRESS ORDER BY ID DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();
                }
                else
                {
                    dt.Rows.Add(dt.NewRow());   // dummy row
                    GridDetail.DataSource = dt;
                    GridDetail.DataBind();

                    GridDetail.Rows[0].Cells.Clear();
                    GridDetail.Rows[0].Cells.Add(new TableCell());
                    GridDetail.Rows[0].Cells[0].ColumnSpan = GridDetail.Columns.Count;
                    GridDetail.Rows[0].Cells[0].Text = "No Records Found";
                    GridDetail.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
                    GridDetail.Rows[0].Cells[0].ForeColor = System.Drawing.Color.Red;
                }

                GridDetail.UseAccessibleHeader = true;
                GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }


        protected void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtipaddress.Text.Trim()))
            {
                lbalert.Text = "Please enter IP Address!";
                lbalert.CssClass = "blinking-text";
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"INSERT INTO [IP_ADDRESS] (IPADDRESS, TIMESTAMP, USERSMA) 
                                VALUES (@IPADDRESS, GETDATE(), @USERSMA)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IPADDRESS", txtipaddress.Text.Trim());
                cmd.Parameters.AddWithValue("@USERSMA", Session["username"]?.ToString() ?? "Unknown");

                con.Open();
                cmd.ExecuteNonQuery();
            }

            lbalert.Text = "IP Address saved successfully!";
            lbalert.CssClass = "blinking-text text-success";
            ClearFields();
            BindGrid();
        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lbalert.Text = "";
        }

        private void ClearFields()
        {
            txtipaddress.Text = "";
            hfRecordID.Value = "";
        }

        protected void GridDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRecord")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = "DELETE FROM [IP_ADDRESS] WHERE ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lbalert.Text = "IP Address deleted successfully!";
                lbalert.CssClass = "blinking-text text-danger";
                BindGrid();
            }
        }

        protected void GridDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["style"] = "cursor:pointer;";
            }
        }
    }
}