using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using static iTextSharp.text.pdf.AcroFields;

namespace IERP.PURCHASE
{
    public partial class RM_PROISSUE : System.Web.UI.Page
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

            lbldep.Text = Session["department"].ToString();
            lbldiv.Text = Session["division"].ToString();
            if (!IsPostBack)
            {
                lbalert.Visible = false;
                string mtno = Session["mtno"].ToString();
                txtitemname.Text = Session["partName"].ToString();
                string partno = Session["partNo"].ToString();
                string issueDate = Session["issueDate"]?.ToString();
                string line = Session["line"]?.ToString();
                labeldata(mtno, partno);
                DetailGrid();
            }
        }

        private void labeldata(string mtno, string partno)
        {
            // Now, get the RM_WEIGHT based on PART_NO
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT  WO_NO, PART_NO, PART_NAME, MATREQ_DATE, REQ_OTY FROM MATERIAL_REQUEST WHERE MATREQ_NO = @MatNo and PART_NO=@partno", con);
            cmd.Parameters.AddWithValue("@MatNo", mtno);
            cmd.Parameters.AddWithValue("@partno", partno);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read()) // Check if there's data in the reader
            {
                // Bind the data from the reader to the textboxes
                //txtwoid.Text = reader["WO_NO"].ToString(); // Bind WO_NO to txtwoid
                txtitemno.Text = reader["PART_NO"].ToString(); // Bind PART_NO to txtitemno                
                txtdate.Text = Convert.ToDateTime(reader["MATREQ_DATE"]).ToString("yyyy-MM-dd"); // Bind MATREQ_DATE to txtdate, format it as needed
                txtreqty.Text = reader["REQ_OTY"].ToString(); // Bind REQ_OTY to txtreqty
            }
            reader.Close();
            con.Close();
        }

        private void DetailGrid()
        {
            string partno = txtitemno.Text.Trim();
            con.Open();

            String MATTYPE = ""; String RMWEIGHT = ""; String parttype = "";
            string GRD_qry = "SELECT top 1  *   FROM PART_MASTER WHERE  PART_NO = @Partno";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd1 = new SqlCommand(GRD_qry, con))
                {
                    cmd1.Parameters.AddWithValue("@Partno", partno);

                    con.Open();
                    SqlDataReader rdr = cmd1.ExecuteReader();

                    while (rdr.Read())
                    {
                        MATTYPE = rdr["MATERIAL_TYPE"].ToString();
                    }
                    rdr.Close();
                }
            }
            if (MATTYPE != "COIL")
            {
                SqlCommand cmd = new SqlCommand(" SELECT ID,GR_NO,TIMESTAMP,STORE_NAME,BATCH_NO,QTY FROM STORE_TRANSACTION WHERE PART_NO = @PartNo AND QTY !='0.00' order by ID desc ", con);
                cmd.Parameters.AddWithValue("@PartNo", partno);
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
            }
            else
            {
                SqlCommand cmd = new SqlCommand(" SELECT ID,GR_NO,TIMESTAMP,STORE_NAME,BATCH_NO,QTYKGS AS QTY FROM STORE_TRANSACTION WHERE PART_NO = @PartNo AND QTYKGS NOT IN ('0.00', '0') order by ID desc ", con);
                cmd.Parameters.AddWithValue("@PartNo", partno);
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
            }
            GridDetail.UseAccessibleHeader = true;
            GridDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
            return;
        }

        private void validateqtycheck()
        {
            decimal requestedQty = 0;

            if (txtreqty != null && decimal.TryParse(txtreqty.Text.Trim(), out requestedQty))
            {
                foreach (GridViewRow gvrow in GridDetail.Rows)
                {

                    TextBox txtqty = (TextBox)gvrow.FindControl("txtqty");
                    TextBox txtstockqty = gvrow.Cells[4].FindControl("txtstockqty") as TextBox;
                    TextBox txtcomment = (TextBox)gvrow.FindControl("txtcomment");
                    decimal enteredQty = 0;
                    decimal stockQty = 0;


                    if (txtqty != null && decimal.TryParse(txtqty.Text.Trim(), out enteredQty))
                    {
                        // Compare the entered quantity with the requested quantity (txtreqty)
                        if (enteredQty > requestedQty)
                        {
                            lbalert.Visible = true;
                            lbalert.Text = "Qty Can't be More Than Requested Qty";
                            txtqty.Text = ""; // Clear the entered quantity
                            txtqty.BorderColor = System.Drawing.Color.Red;
                            return; // Exit if condition is met
                        }
                    }

                    if (txtstockqty != null && decimal.TryParse(txtstockqty.Text.Trim(), out stockQty))
                    {
                        // Safely parse txtqty value
                        if (txtqty != null && decimal.TryParse(txtqty.Text.Trim(), out enteredQty))
                        {
                            // Compare stockQty with enteredQty
                            if (enteredQty > stockQty)
                            {
                                lbalert.Visible = true;
                                lbalert.Text = "Qty Can't be More Than Stock";
                                txtqty.Text = ""; // Clear the entered quantity
                                txtqty.BorderColor = System.Drawing.Color.Red;
                                return; // Exit if condition is met
                            }
                        }
                    }

                }
            }
        }

        // Method to generate MS_NO
        private string GenerateNextMSNo()
        {
            string newMSNo = "MI0000000001"; // Default first number
            try
            {
                string query = "SELECT TOP 1 MS_NO FROM MATERIAL_ISSUE ORDER BY MS_NO DESC";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && !string.IsNullOrEmpty(result.ToString()))
                        {
                            string lastMSNo = result.ToString(); // e.g., MS0000000001
                            string numericPart = lastMSNo.Substring(2); // Extract numeric part (0000000001)
                            if (long.TryParse(numericPart, out long number))
                            {
                                number++; // Increment the number
                                newMSNo = "MI" + number.ToString("D10"); // Format with leading zeros (e.g., MS0000000002)
                            }
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex); // Log error but return default or handle appropriately
            }
            return newMSNo;
        }
        protected void btn_SaveTransport_Click(object sender, EventArgs e)
        {

            //validateqtycheck();
            //if (lbalert.Visible)
            //{
            //    return;
            //}            
            try
            {
                //string woid = txtwoid.Text.Trim();
                string itemno = txtitemno.Text.Trim();
                string itemname = txtitemname.Text.Trim();
                string date = txtdate.Text.Trim();
                string reqty = txtreqty.Text.Trim();

                string mtno = Session["mtno"].ToString();
                string issueDate = Session["issueDate"]?.ToString();
                string line = Session["line"]?.ToString();
                decimal requestedQty = 0;
                string msNo = GenerateNextMSNo();
                if (txtreqty != null && decimal.TryParse(txtreqty.Text.Trim(), out requestedQty))
                {
                    foreach (GridViewRow gvrow in GridDetail.Rows)
                    {

                        TextBox id = gvrow.Cells[1].FindControl("txtgr") as TextBox;
                        TextBox txtqty = (TextBox)gvrow.FindControl("txtqty");
                        TextBox txtstockqty = gvrow.Cells[5].FindControl("txtstockqty") as TextBox;
                        TextBox txtcomment = (TextBox)gvrow.FindControl("txtcomment");
                        TextBox batch = gvrow.Cells[4].FindControl("txtbat") as TextBox;
                        decimal enteredQty = 0;
                        decimal stockQty = 0;


                        //if (txtqty != null && decimal.TryParse(txtqty.Text.Trim(), out enteredQty))
                        //{
                        //    // Compare the entered quantity with the requested quantity (txtreqty)
                        //    if (enteredQty > requestedQty)
                        //    {
                        //        lbalert.Visible = true;
                        //        lbalert.Text = "Qty Can't be More Than Requested Qty";
                        //        txtqty.Text = ""; // Clear the entered quantity
                        //        txtqty.BorderColor = System.Drawing.Color.Red;
                        //        return; // Exit if condition is met
                        //    }
                        //}

                        if (txtstockqty != null && decimal.TryParse(txtstockqty.Text.Trim(), out stockQty))
                        {
                            // Safely parse txtqty value
                            if (txtqty != null && decimal.TryParse(txtqty.Text.Trim(), out enteredQty))
                            {
                                // Compare stockQty with enteredQty
                                if (enteredQty > stockQty)
                                {
                                    lbalert.Visible = true;
                                    lbalert.Text = "Qty Can't be More Than Stock";
                                    txtqty.Text = ""; // Clear the entered quantity
                                    txtqty.BorderColor = System.Drawing.Color.Red;
                                    return; // Exit if condition is met
                                }
                            }
                        }
                        if (txtqty.Text != "")
                        {
                            // Generate MS_NO
                  
                            string query1 = "INSERT INTO MATERIAL_ISSUE (MATREQ_NO,PART_NO,PART_NAME,STATUS,USER_STAMP,TIME_STAMP,BATCH_NO,ISSUE_DATE,LINE,MS_NO,GR_NO) VALUES (@MATREQ_NO, @PART_NO, @PART_NAME, @STATUS, @Userstamp, @Timestamp,@BATCH_NO,@ISSUE_DATE,@LINE,@MS_NO,@GR_NO)";
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                                {
    
                                    cmd1.Parameters.AddWithValue("@MATREQ_NO", mtno);
                                    cmd1.Parameters.AddWithValue("@PART_NO", itemno);
                                    cmd1.Parameters.AddWithValue("@PART_NAME", itemname);
                                    //cmd1.Parameters.AddWithValue("@ISSUED_QTY", txtqty.Text);
                                    cmd1.Parameters.AddWithValue("@STATUS", txtcomment.Text);
                                    cmd1.Parameters.AddWithValue("@Userstamp", lbusername.Text);
                                    cmd1.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss:fff"));
                                    cmd1.Parameters.AddWithValue("@BATCH_NO", batch.Text);
                                    cmd1.Parameters.AddWithValue("@ISSUE_DATE", issueDate);
                                    cmd1.Parameters.AddWithValue("@LINE", line);
                                    cmd1.Parameters.AddWithValue("@MS_NO", msNo);
                                    cmd1.Parameters.AddWithValue("@GR_NO", id.Text); // Added GR_NO 
                                    conn.Open();
                                    cmd1.ExecuteNonQuery();
                                    conn.Close();
                                }
                            }


                            string QTYNO = ""; string QTYKG = "";
                            decimal stockqty = 0, invqty = 0, actqtys = 0, TheKGS = 0, totqty = 0; decimal qtykg = 0; decimal inputqty = 0; decimal totinputqty = 0; String mattype = ""; string RMWEIGHT = "";


                            string part = "SELECT * FROM PART_MASTER WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(part, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", itemno);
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
                            string stockpart = "SELECT * FROM STOCK WHERE PART_ID = @PartNo";
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand(stockpart, con))
                                {
                                    cmd.Parameters.AddWithValue("@PartNo", itemno);
                                    con.Open();
                                    SqlDataReader rdr = cmd.ExecuteReader(); if (rdr.Read())
                                    {

                                        stockqty = rdr["QTY"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY"].ToString())
                          ? Convert.ToDecimal(rdr["QTY"]) : 0;

                                        qtykg = rdr["QTY_KG"] != DBNull.Value && !string.IsNullOrEmpty(rdr["QTY_KG"].ToString())
                                                ? Convert.ToDecimal(rdr["QTY_KG"]) : 0;


                                       

                                        if (batch.Text == "")
                                        {
                                            decimal updateQty1 = 0;
                                            if (mattype == "COIL")
                                            {
                                                updateQty1 = Convert.ToDecimal(txtstockqty.Text) - Convert.ToDecimal(txtqty.Text);
                                                string Qty1 = updateQty1 == 0 ? "0" : "1";
                                                string updqry4 = "UPDATE STORE_TRANSACTION SET QTYKGS = @Qtyk,QTY = @Qty WHERE GR_NO = @Id AND PART_NO='" + itemno + "' and GR_NO=@Id ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry4, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@Id", id.Text);
                                                        _cmd3.Parameters.AddWithValue("@Qty", Qty1);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", updateQty1);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                                string updqry77 = "UPDATE [MATERIAL_ISSUE] SET [ISSUED_QTY] = @Qty,[ISSUED_KGS] = @Qtyk WHERE MATREQ_NO = @woid and PART_NO='" + itemno + "' and GR_NO=@Id ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry77, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@woid", mtno);
                                                        _cmd3.Parameters.AddWithValue("@Id", id.Text);
                                                        _cmd3.Parameters.AddWithValue("@Qty", Qty1);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", txtqty.Text);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                updateQty1 = Convert.ToDecimal(txtstockqty.Text) - Convert.ToDecimal(txtqty.Text);
                                                //string Qty1= Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text)))).ToString();
                                                string Qty1 = Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(updateQty1)))).ToString();
                                                string Qty2 = Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text)))).ToString();

                                                string updqry5 = "UPDATE STORE_TRANSACTION SET QTY = @Qty,QTYKGS = @Qtyk  WHERE GR_NO = @Id AND PART_NO='" + itemno + "' and GR_NO=@Id ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry5, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@Id", id.Text);

                                                        _cmd3.Parameters.AddWithValue("@Qty", updateQty1);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", Qty1);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                                string updqry77 = "UPDATE [MATERIAL_ISSUE] SET [ISSUED_QTY] = @Qty,[ISSUED_KGS] = @Qtyk WHERE MATREQ_NO = @woid and PART_NO='" + itemno + "' and GR_NO=@Id ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry77, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@woid", mtno);
                                                        _cmd3.Parameters.AddWithValue("@Id", id.Text);
                                                        _cmd3.Parameters.AddWithValue("@Qty", txtqty.Text);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", Qty2);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            decimal updateQty1 = 0; string Qty1 = "";
                                           if (mattype == "COIL")
                                            {
                                                updateQty1 = Convert.ToDecimal(txtstockqty.Text) - Convert.ToDecimal(txtqty.Text);
                                                Qty1 = updateQty1 == 0 ? "0" : "1";
                                                string updqry4 = "UPDATE STORE_TRANSACTION SET QTYKGS = @Qtyk,QTY = @Qty WHERE GR_NO = @Id AND PART_NO='" + itemno + "' and BATCH_NO='" + batch.Text + "' ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry4, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@Id", id.Text);
                                                        _cmd3.Parameters.AddWithValue("@Qty", Qty1);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", updateQty1);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                                //if (Qty1 == "0")
                                                //{
                                                //    Qty1 = "1";
                                                //}
                                                string updqry77 = "UPDATE [MATERIAL_ISSUE] SET [ISSUED_KGS] = @Qtyk,[ISSUED_QTY] = @Qty WHERE MATREQ_NO = @woid and PART_NO='" + itemno + "' and BATCH_NO='" + batch.Text + "'  ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    string Qty2 = Qty1;
                                                    if (Qty2 == "0")
                                                    {
                                                        Qty2 = "1";
                                                    }
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry77, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@woid", mtno);
                                                        _cmd3.Parameters.AddWithValue("@Qty", Qty2);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", txtqty.Text);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                updateQty1 = Convert.ToDecimal(txtstockqty.Text) - Convert.ToDecimal(txtqty.Text);
                                                //string Qty1= Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text)))).ToString();
                                               
                                                Qty1 = Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(updateQty1)))).ToString();

                                                string Qty2 = Math.Round(((Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text)))).ToString();



                                                string updqry5 = "UPDATE STORE_TRANSACTION SET QTY = @Qty,QTYKGS = @Qtyk  WHERE GR_NO = @Id AND PART_NO='" + itemno + "' and BATCH_NO='" + batch.Text + "' ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry5, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@Id", id.Text);
                                                        _cmd3.Parameters.AddWithValue("@Qty", updateQty1);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", Qty1);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                                string updqry77 = "UPDATE [MATERIAL_ISSUE] SET [ISSUED_QTY] = @Qty,[ISSUED_KGS] = @Qtyk WHERE MATREQ_NO = @woid and PART_NO='" + itemno + "' and BATCH_NO='" + batch.Text + "'  ";
                                                using (SqlConnection _con3 = new SqlConnection(connectionString))
                                                {
                                                    using (SqlCommand _cmd3 = new SqlCommand(updqry77, _con3))
                                                    {
                                                        _cmd3.Parameters.AddWithValue("@woid", mtno);
                                                        _cmd3.Parameters.AddWithValue("@Qty", txtqty.Text);
                                                        _cmd3.Parameters.AddWithValue("@Qtyk", Qty2);
                                                        _con3.Open();
                                                        _cmd3.ExecuteNonQuery();
                                                        _con3.Close();
                                                    }
                                                }
                                            }
                                            if (mattype != "COIL")
                                            {
                                                //inputqty = (Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text));
                                                //txtinputqty.Text = inputqty.ToString();
                                                inputqty = ((Convert.ToDecimal(txtqty.Text)) * (Convert.ToDecimal(RMWEIGHT)));
                                                QTYKG = Math.Round(inputqty).ToString();
                                                totqty = stockqty - (Convert.ToDecimal(txtqty.Text));
                                                totinputqty = qtykg - (Convert.ToDecimal(QTYKG));

                                            }
                                            else
                                            {
                                                inputqty = (Convert.ToDecimal(RMWEIGHT)) * (Convert.ToDecimal(txtqty.Text));
                                                QTYNO = Math.Round(inputqty).ToString();
                                                //totqty = stockqty;
                                                //totinputqty = qtykg - (Convert.ToDecimal(inputqty));
                                                //inputqty = ((Convert.ToDecimal(txtqty.Text)) / (Convert.ToDecimal(RMWEIGHT)));
                                                //QTYKG = Math.Round(inputqty).ToString();
                                                if (Qty1 == "0" || Qty1 == "0.00m")
                                                {
                                                    totinputqty = qtykg - (Convert.ToDecimal(inputqty));
                                                    totqty = stockqty - 1;//in numbers
                                                }
                                                else
                                                {
                                                    totinputqty = qtykg - (Convert.ToDecimal(inputqty));
                                                    totqty = stockqty;
                                                }
                                            }


                                            string updqry = "UPDATE STOCK SET QTY = @Qty,QTY_KG = @totQty WHERE PART_ID = @PartNo";
                                            using (SqlConnection _con = new SqlConnection(connectionString))
                                            {
                                                using (SqlCommand _cmd = new SqlCommand(updqry, _con))
                                                {
                                                    _cmd.Parameters.AddWithValue("@PartNo", itemno);
                                                    _cmd.Parameters.AddWithValue("@Qty", totqty);
                                                    _cmd.Parameters.AddWithValue("@totQty", totinputqty);
                                                    _con.Open();
                                                    _cmd.ExecuteNonQuery();
                                                    _con.Close();
                                                }
                                            }

                                        }

                                        //string updqry2 = "UPDATE tbl_WorkOrder SET STATUS = 'Closed' WHERE WO_NO = @woid";
                                        //using (SqlConnection _con2 = new SqlConnection(connectionString))
                                        //{
                                        //    using (SqlCommand _cmd2 = new SqlCommand(updqry2, _con2))
                                        //    {
                                        //        _cmd2.Parameters.AddWithValue("@woid", woid);
                                        //        _con2.Open();
                                        //        _cmd2.ExecuteNonQuery();
                                        //        _con2.Close();
                                        //    }
                                        //}
                                        string updqry21 = "UPDATE MATERIAL_REQUEST SET STATUS = 'Closed' WHERE MATREQ_NO = @woid and PART_NO='" + itemno + "' ";
                                        using (SqlConnection _con2 = new SqlConnection(connectionString))
                                        {
                                            using (SqlCommand _cmd2 = new SqlCommand(updqry21, _con2))
                                            {
                                                _cmd2.Parameters.AddWithValue("@woid", mtno);
                                                _con2.Open();
                                                _cmd2.ExecuteNonQuery();
                                                _con2.Close();
                                            }
                                        }
                                        txtqty.Text = "";
                                        txtcomment.Text = "";
                                        DetailGrid();
                                        //Response.Redirect("RM_ISSUE.aspx");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //lbalert.Visible = true;
                //lbalert.Text = "Error: " + ex.Message;
                Utilities.LogErrors(ex);
            }

        }

        protected void Clear_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow gvrow in GridDetail.Rows)
            {
                TextBox txtqty = (TextBox)gvrow.FindControl("txtqty");
                TextBox txtcomment = (TextBox)gvrow.FindControl("txtcomment");


                txtqty.Text = "";
                txtcomment.Text = "";
            }
        }
    }
}