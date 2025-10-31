using Microsoft.Reporting.Map.WebForms.BingMaps;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;

using static iTextSharp.text.pdf.AcroFields;

namespace IERP.Master
{
    public partial class PARTMASTER_GROUPING : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["strcon"].ConnectionString;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["strcon"].ConnectionString);

        private System.Data.DataSet DsReport;
        private object SqlServerTypes;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            lbusername.Text = Session["disname"].ToString();
            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
            if (GridView1.Rows.Count > 0)
            {
               
                btnSave.Visible = true;
            }
            else
            {
                
                btnSave.Visible = false;
            }
            if (!IsPostBack)
            {

                LoadPartNo();
                LoadPartNo1();
                ViewState["GridData"] = CreateTable();
                //DetailGrid();
                ddlPartno_name.Focus();

            }

            Add.Visible = true;
            lblval.Visible = false;

            DetailGrid();
        }
        private DataTable CreateTable()
        {
            DataTable dt = new DataTable();
            //dt.Columns.Add("OPPARTNO");
            //dt.Columns.Add("OPPARTNAME");
            dt.Columns.Add("INPARTNO");
            dt.Columns.Add("INPARTNAME");

            return dt;
        }
        private void LoadPartNo()
        {
            if (!IsPostBack)
            {
                try
                {
                    string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader();
                            ddlPartno_name.DataSource = rdr;
                            ddlPartno_name.DataTextField = "Part_No_Name";
                            ddlPartno_name.DataValueField = "Part_No_Name";
                            ddlPartno_name.DataBind();
                            rdr.Close();
                        }
                    }
                    ddlPartno_name.Items.Insert(0, new ListItem("Select I/T Part No", ""));
                }
                catch (Exception ex)
                {

                }
            }
        }

        private void LoadPartNo1()
        {
            if (!IsPostBack)
            {
                try
                {
                    string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader();
                            DropDownList1.DataSource = rdr;
                            DropDownList1.DataTextField = "Part_No_Name";
                            DropDownList1.DataValueField = "Part_No_Name";
                            DropDownList1.DataBind();
                            rdr.Close();
                        }
                    }
                    DropDownList1.Items.Insert(0, new ListItem("Select O/P Part No", ""));
                }
                catch (Exception ex)
                {

                }
            }
        }


        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Add_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)ViewState["GridData"];

            String PartNo = "", PartName = "", dbpartno = "";

            if (ddlPartno_name.Enabled == true)
            {

                String[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
                PartNo = str[0].Trim();
                PartName = str[1].Trim();

                HIPNO.Text = PartNo;
                HIPNA.Text = PartName;

                
                string part1 = "SELECT * FROM PARTGROUPING WHERE OPPARTNO = @PartNo";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(part1, con))
                    {
                        cmd.Parameters.AddWithValue("@PartNo", HIPNO.Text);
                        con.Open();
                        SqlDataReader rdr1 = cmd.ExecuteReader();
                        if (rdr1.Read())
                        {
                            //stockqty = Convert.ToDecimal(rdr["QTY"]);
                            dbpartno = rdr1["OPPARTNO"].ToString();
                        }
                        rdr1.Close();
                    }
                }
            }


            //if(dbpartno == HIPNO.Text)
            //{
            //    lblval.Visible = true;
            //    lblval.Text = "This Output Part is already available  ";return;

            //}
            

            String[] str1 = DropDownList1.SelectedItem.ToString().Split('|');
            String INPartNo = str1[0].Trim();
            String INPartName = str1[1].Trim();


            //if (HIPNO.Text == INPartNo)
            //{
            //    lblval.Visible = true;
            //    lblval.Text = "Same Part Can't be added";
            //}
            //else
            //{
                // Add new row
                bool exists = dt.AsEnumerable().Any(row => row.Field<string>("INPartNo") == INPartNo);

                if (!exists)
                {
                   
                    // Add new row
                    DataRow dr = dt.NewRow();

                  
                        //dr["OPPARTNO"] = PartNo;
                        //dr["OPPARTNAME"] = PartName;
                  
                        dr["INPARTNO"] = INPartNo;
                    dr["INPARTNAME"] = INPartName;

                    dt.Rows.Add(dr);

                    // Bind to GridView and update ViewState
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    ViewState["GridData"] = dt;

                    // Clear input fields after adding
                    ddlPartno_name.SelectedIndex = 0;
                }
                else
                {
                    // Show an alert if duplicate PartNo is found
                    lblval.Visible = true;
                    lblval.Text = "Part Number already exists";
                }
            //}


            if (GridView1.Rows.Count > 0)
            {
                ddlPartno_name.Enabled = false;
                btnSave.Visible = true;
            }
            else
            {
                ddlPartno_name.Enabled = true;
                btnSave.Visible = false;
            }
        }

        protected void clear_Click(object sender, EventArgs e)
        {

        }
        private string GenerateNextMRNo(SqlConnection con)
        {
            string lastMRNo = null;

            // Ensure the connection is open
            if (con.State != System.Data.ConnectionState.Open)
            {
                con.Open();  // Open the connection if it's closed
            }

            // Get the latest WO_NO from the database
            string query = "SELECT TOP 1 GROUPNO FROM [PARTGROUPING] ORDER BY GROUPNO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastMRNo = result != null ? result.ToString() : null;  // Use lastWorkNo, not WorkNo
            }

            // Generate the next Work Order number
            if (!string.IsNullOrEmpty(lastMRNo) && lastMRNo.StartsWith("PG"))
            {
                int lastNumber = int.Parse(lastMRNo.Substring(2));  // Remove "WO" prefix and convert the rest to an integer
                return "PG" + (lastNumber + 1).ToString("D4");  // Increment and format to 4 digits
            }
            else
            {
                return "PG0001";  // Default for the first entry
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)ViewState["GridData"];
           
            if (dt.Rows.Count > 0)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open(); // Open connection before loop
                    string PGNo = GenerateNextMRNo(con);

                    foreach (DataRow row in dt.Rows)
                    {
                        string insertQuery = @"
            INSERT INTO [PARTGROUPING]
            ([GROUPNO],  [OPPARTNO], [OPPARTNAME],INPARTNO,INPARTNAME, USERSTAMP,CREATEDBY, TIMESTAMP)
            VALUES
            (@PGNO, @OPPART_NO, @OPPART_NAME,@INPART_NO,@INPART_NAME,@USER_STAMP, @USER_STAMP, @TIME_STAMP)";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            // Get current user stamp from the session (assuming user is logged in)
                          
                            DateTime timeStamp = DateTime.Now;

                            // Add parameters to avoid SQL injection
                            cmd.Parameters.AddWithValue("@PGNO", PGNo);                            
                            cmd.Parameters.AddWithValue("@OPPART_NO", HIPNO.Text);
                            cmd.Parameters.AddWithValue("@OPPART_NAME", HIPNA.Text);
                            cmd.Parameters.AddWithValue("@INPART_NO", row["INPARTNO"]);
                            cmd.Parameters.AddWithValue("@INPART_NAME", row["INPARTNAME"]);
                            cmd.Parameters.AddWithValue("@USER_STAMP", lbusername.Text);                           
                            cmd.Parameters.AddWithValue("@TIME_STAMP", timeStamp);

                            // Execute the insert command
                            cmd.ExecuteNonQuery();
                        }
                    }
                    con.Close(); // Close connection after loop
                }

                lblval.Visible = true;
                lblval.Text = "Successfully Saved";
                ddlPartno_name.Enabled = false;

                // Clear GridView Data
                ViewState["GridData"] = CreateTable();
                GridView1.DataSource = null;
                GridView1.DataBind();
                Response.Redirect("~/Master/PARTMASTER_GROUPING.aspx");
            }

            DetailGrid();
            btnSave.Visible = false;
        }
        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(" SELECT * FROM PARTGROUPING   ORDER BY ID DESC; ", con);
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

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            btnSave.Visible = true;
            GridView1.EditIndex = e.NewEditIndex;
            Detail_Grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Detail_Grid();

            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }
        private void Detail_Grid()
        {
            if (ViewState["GridData"] is DataTable dt)
            {
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
       


        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["GridData"] is DataTable dt)
            {
                // Delete the row from the DataTable
                dt.Rows[e.RowIndex].Delete();

                // Save updated DataTable back to ViewState
                ViewState["GridData"] = dt;

                // Rebind the GridView to reflect changes
                Detail_Grid();
            }

            if (GridView1.Rows.Count > 0)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }

        }



        protected void Unnamed_Command(object sender, CommandEventArgs e)
        {
            
            try
            {
                string id = Convert.ToString(e.CommandArgument);
                string del_qry = "Delete from PARTGROUPING WHERE ID ='" + id.ToString().Trim() + "'";
                SqlCommand cmd = new SqlCommand(del_qry, con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                DetailGrid();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
    }
}