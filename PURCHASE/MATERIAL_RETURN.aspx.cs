using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using static iTextSharp.text.pdf.AcroFields;

namespace IERP.PURCHASE
{
    public partial class MATERIAL_RETURN : System.Web.UI.Page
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
            btnSave.Visible = false;
            if (!IsPostBack)
            {
                LoadPartNo();
                workorder();

                //DetailGrid();
                ddlPartno_name.Focus();
            }
            //workorder();
            partvis.Visible = false;
            gridview.Visible = false;

            DetailGrid();
            GridView1.Visible = true;
        }
        private void workorder()
        {
            string query = "SELECT WO_NO FROM tbl_WorkOrder";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    ddlbom.DataSource = rdr;
                    ddlbom.DataTextField = "WO_NO";
                    ddlbom.DataValueField = "WO_NO";
                    ddlbom.DataBind();
                    rdr.Close();
                }
            }
            ddlbom.Items.Insert(0, new ListItem("Select work order No", ""));

            GridView1.Visible = true;



        }

        private void LoadPartNo()
        {
            if (!IsPostBack)
            {
                try
                {
                    //string query = "SELECT DISTINCT (PART_NO + ' | ' + PART_NAME) as Part_No_Name FROM PART_MASTER";
                    string query = "SELECT  S.PART_ID + ' | ' + P.PART_NAME AS Part_No_Name FROM  STOCK S INNER JOIN  PART_MASTER P ON S.PART_ID = P.PART_NO; ";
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
                    ddlPartno_name.Items.Insert(0, new ListItem("Select Part No", ""));
                }
                catch (Exception ex)
                {

                }
            }
        }


        protected void ddlPartno_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            partvis.Visible = true;
            btnSave.Visible = true;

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
            string query = "SELECT TOP 1 MRNO FROM [MATERIAL_RETURN] ORDER BY MRNO DESC";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                lastMRNo = result != null ? result.ToString() : null;  // Use lastWorkNo, not WorkNo
            }

            // Generate the next Work Order number
            if (!string.IsNullOrEmpty(lastMRNo) && lastMRNo.StartsWith("MRT"))
            {
                int lastNumber = int.Parse(lastMRNo.Substring(3));  // Remove "WO" prefix and convert the rest to an integer
                return "MRT" + (lastNumber + 1).ToString("D4");  // Increment and format to 4 digits
            }
            else
            {
                return "MRT0001";  // Default for the first entry
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (GridView1.Rows.Count != 0)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string nextGENumber = GenerateNextMRNo(conn); // Assuming this function generates the next MR No.
                    string wrkno = ddlbom.SelectedItem.ToString();

                    foreach (GridViewRow row in GridView1.Rows)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            string partNo = row.Cells[0].Text.Trim(); // Get Part No
                            string partName = row.Cells[1].Text.Trim(); // Get Part Name
                            //string qty1 = row.Cells[2].Text.Trim(); // Get qty
                            //string batch = row.Cells[3].Text.Trim(); // Get batch


                            System.Web.UI.WebControls.TextBox txtQty = (System.Web.UI.WebControls.TextBox)row.FindControl("txtQty");
                            string qty1 = txtQty != null ? txtQty.Text.Trim() : "";

                            // Find the TextBox inside the row for BATCH
                            System.Web.UI.WebControls.TextBox txtbat = (System.Web.UI.WebControls.TextBox)row.FindControl("txtbat");
                            string batch = txtbat != null ? txtbat.Text.Trim() : "";

                            // If batch or qty is empty, skip this row
                            if (string.IsNullOrEmpty(qty1) || string.IsNullOrEmpty(batch))
                            {
                                continue;
                            }

                            // Find the TextBox inside the row (if qty1 is still empty, try getting from the TextBox)


                            //System.Web.UI.WebControls.TextBox txtQty = (System.Web.UI.WebControls.TextBox)row.FindControl("txtQty");
                            //int qty = string.IsNullOrEmpty(txtQty?.Text) ? 0 : Convert.ToInt32(txtQty.Text);

                            // Insert into MATERIAL_RETURN

                            bool recordExists = false;

                            string checkQuery = "SELECT COUNT(*) FROM STORE_TRANSACTION WHERE PART_NO = @PartNo AND BATCH_NO = @batch";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(checkQuery, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", partNo);
                                    cmd.Parameters.AddWithValue("@batch", batch.ToUpper());
                                    con.Open();
                                    recordExists = (int)cmd.ExecuteScalar() > 0;
                                }
                            }



                            if (recordExists)
                            {

                                string query1 = @"
INSERT INTO MATERIAL_RETURN
(MRNO, PARTNO, PARTNAME, QTY, USERSTAMP, WONO,BATCH, TIMESTAMP) 
VALUES (@MRNO, @PartNo, @PartName, @Qty, @Userstamp, @wrkno,@batch, @Timestamp)";

                                using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                                {
                                    cmd1.Parameters.AddWithValue("@MRNO", nextGENumber);
                                    cmd1.Parameters.AddWithValue("@PartNo", partNo);
                                    cmd1.Parameters.AddWithValue("@PartName", partName);
                                    cmd1.Parameters.AddWithValue("@Qty", qty1);
                                    cmd1.Parameters.AddWithValue("@wrkno", wrkno);
                                    cmd1.Parameters.AddWithValue("@batch", batch);
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));

                                    cmd1.ExecuteNonQuery();
                                }
                            }

                            if (recordExists)
                            {
                                // Fetch stock details
                                string mattype = "", RMWEIGHT = "";
                                string partQuery = "SELECT MATERIAL_TYPE, RM_WEIGHT FROM PART_MASTER WHERE PART_ID = @PartNo";
                                using (SqlConnection con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand cmd = new SqlCommand(partQuery, con))
                                    {
                                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                                        con.Open();
                                        using (SqlDataReader rdr1 = cmd.ExecuteReader())
                                        {
                                            if (rdr1.Read())
                                            {
                                                mattype = rdr1["MATERIAL_TYPE"].ToString();
                                                RMWEIGHT = rdr1["RM_WEIGHT"].ToString();
                                            }
                                        }
                                    }
                                }




                                // Update stock
                                string QTYNO = ""; string QTYKG = "";
                                decimal stockqty = 0, invqty = 0, actqtys = 0, TheKGS = 0, totqty = 0; decimal qtykg = 0; decimal inputqty = 0; decimal totinputqty = 0;

                                decimal totkgs = 0;
                                string stockQuery = "SELECT QTY, QTY_KG FROM STOCK WHERE PART_ID = @PartNo";
                                using (SqlConnection con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand cmd = new SqlCommand(stockQuery, con))
                                    {
                                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                                        con.Open();
                                        using (SqlDataReader rdr = cmd.ExecuteReader())
                                        {
                                            if (rdr.Read())
                                            {
                                                stockqty = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
                                                qtykg = rdr["QTY_KG"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;

                                                //totqty = stockqty + Convert.ToDecimal(qty1);
                                                //totinputqty = Math.Round(Convert.ToDecimal(qty1) / Convert.ToDecimal(RMWEIGHT), 2);
                                                //totkgs = totinputqty + qtykg;
                                            }
                                        }

                                    }
                                }
                                if (mattype != "COIL")
                                {
                                    //inputqty = (Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text));
                                    //txtinputqty.Text = inputqty.ToString();
                                    inputqty = ((Convert.ToDecimal(qty1)) * (Convert.ToDecimal(RMWEIGHT)));
                                    QTYKG = Math.Round(inputqty).ToString();
                                    totqty = stockqty + (Convert.ToDecimal(qty1));
                                    totinputqty = qtykg + (Convert.ToDecimal(QTYKG));

                                }
                                else
                                {
                                    inputqty = (Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(qty1));
                                    QTYNO = Math.Round(inputqty).ToString();
                                    totqty = stockqty + 1;
                                    totinputqty = qtykg + (Convert.ToDecimal(inputqty));
                                    //inputqty = ((Convert.ToDecimal(txtqty.Text)) / (Convert.ToDecimal(RMWEIGHT)));
                                    //QTYKG = Math.Round(inputqty).ToString();
                                }

                                string updateStockQuery = "UPDATE STOCK SET QTY = @Qty, QTY_KG = @totQty WHERE PART_ID = @PartNo";
                                using (SqlConnection con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand cmd = new SqlCommand(updateStockQuery, con))
                                    {
                                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                                        cmd.Parameters.AddWithValue("@Qty", totqty);
                                        cmd.Parameters.AddWithValue("@totQty", totinputqty);
                                        con.Open();
                                        cmd.ExecuteNonQuery();
                                    }
                                }


                                decimal stockqty1 = 0, qtykg1 = 0, totqty1 = 0, totinputqty1 = 0, totkgs1 = 0;
                                string stockQuery1 = "SELECT QTY, QTYKGS FROM STORE_TRANSACTION WHERE  PART_NO = @PartNo and BATCH_NO=@batch";
                                using (SqlConnection con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand cmd = new SqlCommand(stockQuery1, con))
                                    {
                                        cmd.Parameters.AddWithValue("@PartNo", partNo);
                                        cmd.Parameters.AddWithValue("@batch", batch.ToUpper());
                                        con.Open();
                                        using (SqlDataReader rdr = cmd.ExecuteReader())
                                        {
                                            if (rdr.Read())
                                            {
                                                stockqty1 = rdr["QTY"] != DBNull.Value ? Convert.ToDecimal(rdr["QTY"]) : 0;
                                                qtykg1 = rdr["QTYKGS"] != DBNull.Value ? Convert.ToDecimal(rdr["QTYKGS"]) : 0;
                                                //totqty1 = stockqty1 + Convert.ToDecimal(qty1);
                                                //totinputqty1 = Math.Round(Convert.ToDecimal(qty1) / Convert.ToDecimal(RMWEIGHT), 2);
                                                //totkgs1 = totinputqty1 + qtykg;
                                            }
                                        }
                                    }
                                }
                                decimal updateQty1 = 0;
                                if (mattype == "COIL")
                                {
                                    updateQty1 = Convert.ToDecimal(qtykg1) + Convert.ToDecimal(qty1);
                                    //string Qty1 = updateQty1 == 0 ? "0" : "1";
                                    string Qty1 = "1";
                                    string updateStockQuery1 = "UPDATE STORE_TRANSACTION SET QTY = @Qty, QTYKGS = @totQty WHERE PART_NO = @PartNo and BATCH_NO=@batch";
                                    using (SqlConnection con = new SqlConnection(connectionString))
                                    {
                                        using (SqlCommand cmd = new SqlCommand(updateStockQuery1, con))
                                        {
                                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                                            cmd.Parameters.AddWithValue("@Qty", Qty1);
                                            cmd.Parameters.AddWithValue("@totQty", updateQty1);
                                            cmd.Parameters.AddWithValue("@batch", batch.ToUpper());
                                            con.Open();
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                                else
                                {
                                    updateQty1 = Convert.ToDecimal(stockqty1) + Convert.ToDecimal(qty1);
                                    //string Qty1= Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text)))).ToString();
                                    string Qty1 = Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(updateQty1)))).ToString();
                                    string updateStockQuery1 = "UPDATE STORE_TRANSACTION SET QTY = @Qty, QTYKGS = @totQty WHERE PART_NO = @PartNo and BATCH_NO=@batch";
                                    using (SqlConnection con = new SqlConnection(connectionString))
                                    {
                                        using (SqlCommand cmd = new SqlCommand(updateStockQuery1, con))
                                        {
                                            cmd.Parameters.AddWithValue("@PartNo", partNo);
                                            cmd.Parameters.AddWithValue("@Qty", updateQty1);
                                            cmd.Parameters.AddWithValue("@totQty", Qty1);
                                            cmd.Parameters.AddWithValue("@batch", batch.ToUpper());
                                            con.Open();
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }
                        }
                     }
                }
            }

            if (ddlPartno_name.SelectedItem.Text != "Select Part No")
            {
                string part_type = ddlPartno_name.SelectedItem.ToString();
                string[] str = ddlPartno_name.SelectedItem.ToString().Split('|');
                string PartNo = str[0].Trim();
                string PartName = str[1].Trim();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string nextGENumber = GenerateNextMRNo(conn);

                    string query1 = @"
                INSERT INTO MATERIAL_RETURN
                (MRNO, PARTNO, PARTNAME, QTY, USERSTAMP, TIMESTAMP) 
                VALUES (@MRNO, @PartNo, @PartName, @Qty, @Userstamp, @Timestamp)";

                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                    {
                        cmd1.Parameters.AddWithValue("@MRNO", nextGENumber);
                        cmd1.Parameters.AddWithValue("@PartNo", PartNo);
                        cmd1.Parameters.AddWithValue("@PartName", PartName);
                        cmd1.Parameters.AddWithValue("@Qty", qty.Text);
                        cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text); // Replace with actual user ID
                        cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));

                        cmd1.ExecuteNonQuery();
                    }



                    // update in stock

                    String mattype = ""; String RMWEIGHT = ""; String parttype = "";
                    string part = "SELECT * FROM PART_MASTER WHERE PART_ID = @PartNo";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(part, con))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", PartNo);
                            con.Open();
                            SqlDataReader rdr1 = cmd.ExecuteReader();
                            if (rdr1.Read())
                            {
                                //stockqty = Convert.ToDecimal(rdr["QTY"]);
                                mattype = rdr1["MATERIAL_TYPE"].ToString();
                                RMWEIGHT = rdr1["RM_WEIGHT"].ToString();
                            }
                            rdr1.Close();
                        }
                    }

                    string QTYNO = ""; string QTYKG = "";
                    decimal stockqty = 0, invqty = 0, actqtys = 0, TheKGS = 0, totqty = 0; decimal qtykg = 0; decimal inputqty = 0; decimal totinputqty = 0; decimal totkgs = 0; decimal qts = 0;

                    string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(stockpart, con))
                        {
                            cmd.Parameters.AddWithValue("@PartNo", PartNo);
                            con.Open();
                            SqlDataReader rdr = cmd.ExecuteReader(); if (rdr.Read())
                            {
                                stockqty = rdr["QTY"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY"].ToString())
                  ? Convert.ToDecimal(rdr["QTY"]) : 0;

                                qtykg = rdr["QTY_KG"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY_KG"].ToString())
                                        ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;


                                if (mattype != "COIL")
                                {
                                    //inputqty = (Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text));
                                    //txtinputqty.Text = inputqty.ToString();
                                    inputqty = ((Convert.ToDecimal(qty.Text)) * (Convert.ToDecimal(RMWEIGHT)));
                                    QTYKG = Math.Round(inputqty).ToString();
                                    totqty = stockqty + (Convert.ToDecimal(qty.Text));
                                    totinputqty = qtykg + (Convert.ToDecimal(QTYKG));

                                }
                                else
                                {
                                    inputqty = (Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(qty.Text));
                                    QTYNO = Math.Round(inputqty).ToString();
                                    totqty = stockqty +1 ;
                                    totinputqty = qtykg + (Convert.ToDecimal(inputqty));
                                    //inputqty = ((Convert.ToDecimal(txtqty.Text)) / (Convert.ToDecimal(RMWEIGHT)));
                                    //QTYKG = Math.Round(inputqty).ToString();
                                }


                                string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG = @totQty WHERE PART_ID = @PartNo";
                                using (SqlConnection _con = new SqlConnection(connectionString))
                                {
                                    using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                    {
                                        _cmd.Parameters.AddWithValue("@PartNo", PartNo);
                                        _cmd.Parameters.AddWithValue("@Qty", totqty);
                                        _cmd.Parameters.AddWithValue("@totQty", totinputqty);
                                        _con.Open();
                                        _cmd.ExecuteNonQuery();
                                        _con.Close();
                                    }
                                }
                            }

                        }
                    }

                }
                
            }
            DetailGrid();
        }
        private void DetailGrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(" SELECT * FROM MATERIAL_RETURN   ORDER BY ID DESC; ", con);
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

        protected void ddlMRType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string mrtype = ddlMRType.SelectedItem.Text;
            if (mrtype == "Select Return Type")
            {
                lblval.Visible = true;
                lblval.Text = "Please Click the Search Button To Show Details";
                return;
            }
            else if (mrtype == "Material")
            {
                partvis.Visible = true;
                gridview.Visible = false;
            }
            else
            {
                partvis.Visible = false;
                gridview.Visible = true;
            }
        }

        protected void ddlbom_SelectedIndexChanged(object sender, EventArgs e)
        {
            string wrkno = ddlbom.SelectedItem.ToString();
            string WORK = "";

            string query = "SELECT BOM_NO FROM tbl_WorkOrder WHERE WO_NO = @wrkno";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@wrkno", wrkno);
                    conn.Open(); // Fixed connection object
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        WORK = reader["BOM_NO"].ToString(); // Ensure BOM_NO exists in tbl_WorkOrder
                    }
                    reader.Close();
                }
            }

            // Ensure WORK is not empty before executing the second query
            if (!string.IsNullOrEmpty(WORK))
            {
                string query1 = "SELECT INPART_NO, INPART_NAME FROM BOM WHERE BOM_NO = @wrkno";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query1, conn))
                    {
                        cmd.Parameters.AddWithValue("@wrkno", WORK);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                            GridView1.Visible = true;
                            gridview.Visible = true;
                            btnSave.Visible = true;
                        }
                    }
                }
            }
            else
            {
                // Handle case where no BOM_NO was found
                GridView1.DataSource = null;
                GridView1.DataBind();
                GridView1.Visible = false;
                gridview.Visible = false;
                btnSave.Visible = false;
            }

        }
    }

}
