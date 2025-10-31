<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Service_DC.aspx.cs" Inherits="IERP.Service_DC" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <%--  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">--%>
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.13.1/css/bootstrap-select.min.css">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.13.1/js/bootstrap-select.min.js"></script>



    <script src="charts.js"></script>
    <script src="main.js"></script>


    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbl_dcerror.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbl_dcerror.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>


    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbladd.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbladd.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>



    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lblValidationMessage.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lblValidationMessage.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>


    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lblValidationMessage.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lblValidationMessage.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>

    <style>
        @keyframes blink {
            0% {
                opacity: 1;
                color: red;
            }

            50% {
                opacity: 0;
                color: red;
            }

            100% {
                opacity: 1;
                color: red;
            }
        }

        .blinking-text {
            animation: blink 1s infinite;
        }

        .center-textbox {
            text-align: center; /* Centers the text inside the TextBox */
            width: 100%; /* Optional: Adjusts width to fit the cell */
            padding: 5px; /* Optional: Adds padding for better appearance */
        }

        .editable-textbox {
            border: 2px solid #007bff; /* Blue border */
            background-color: #f9f9f9; /* Light gray background */
        }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">Jobwork Issue</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">

                        <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
                           <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <div class="right_col" role="main">
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">

                    <div class="x_content">

                        <div class="row">
                            <br />
                                <div class="col-lg-3">
        <div class="form-group row">
            <label for="ddlcomidname" class="col-sm-5 col-form-label">Company Name</label>
            <div class="col-sm-7">
                <asp:DropDownList ID="ddlcomidname" runat="server" CssClass="form-control" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlcomidname_SelectedIndexChanged" TabIndex="1">
                </asp:DropDownList>
            </div>
        </div>
    </div>

                            
                            <div class="form-group row ">
                                <label for="Description" class="col-sm-4 col-form-label required">Vehicle No</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control uppercase" ID="txtvehiclenumber" MaxLength="10" TabIndex="2"></asp:TextBox>
                                </div>
                            </div>
                                  <div class="col-lg-1"></div>

                             <div class="col-lg-2">
                             <div class="form-group row">
                                 
 <asp:Label runat="server" ID="lblRecordCount" CssClass="form-control" Text="Record Count: 0" /></div>
 
</div>   
                            <div class="col-lg-3">
                                                                                    <div class="form-group row ">
    <label for="Description" class="col-sm-4 col-form-label required">Prepared By</label>
    <div class="col-sm-8">
        <asp:TextBox runat="server" class="form-control uppercase" ID="txtpreparedby" MaxLength="10" TabIndex="2"></asp:TextBox>
    </div>
</div>
                                </div>

                         
                                                                                    <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">PO Number </label>
                                        <div class="col-sm-7">
                                    <asp:DropDownList ID="dd_ponumber" runat="server" class="form-control" TabIndex="5" AutoPostBack="true" OnSelectedIndexChanged="dd_ponumber_SelectedIndexChanged" AppendDataBoundItems="true" Width="170px">
                                        <asp:ListItem Value="0">Select PO Number</asp:ListItem>
                                    </asp:DropDownList>
                                            </div>
                                </div>
                            </div>


                            <div class="col-lg-3">
<div class="form-group row" >
    Company Name : <asp:Label ID="compname" runat="server" Text="" Style="font-size: 16px;color: #007bff;"  ></asp:Label>
   </div>
       </div>
                        </div>
                    </div>
                    <asp:Label ID="lblValidationMessage" runat="server" ForeColor="Red" Style="font-size: 20px;" CssClass="blinking-text"></asp:Label>
                    <asp:Label runat="server" ID="lbl_dcerror" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                </div>
            </div>

            <%--Blinking Text--%>


            <div class="col-lg-12">
                <div class="x_panel">

                    <asp:GridView ID="Gridpop" runat="server" AutoGenerateColumns="false" DataKeyNames="" CssClass="mydatagrid">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="PO_NO" HeaderText="PO NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PR_NO" HeaderText="PR NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_PART_NO" HeaderText="PART NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_PART_NAME" HeaderText="PART NAME" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PR_TYPE" HeaderText="PR TYPE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_HSNCODE" HeaderText="HSN CODE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_BALQTY" HeaderText="PO QUANTITY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_RATE" HeaderText="RATE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_SGST_PER" HeaderText="SGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_CGST_PER" HeaderText="CGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_IGST_PER" HeaderText="IGST" ItemStyle-HorizontalAlign="Center" />

                            <asp:TemplateField HeaderText="INPUT PART NO" SortExpression="">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="vi" OnCommand="vi_Command" CommandArgument='<%#Eval("PO_NO") %>' ToolTip="View" Style="padding: 20px; color: brown"><i class="fa fa-eye" aria-hidden="true"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="ed" OnCommand="ed_Command" CommandArgument='<%#Eval("PO_NO") %>' ToolTip="Edit" Style="padding: 20px; color: blue"><i class="fa fa-edit fa-trash-large"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>


                <div style="margin-left: 600px">
                    <asp:Button ID="Preview" runat="server" Text="Preview" OnClick="Preview_Click" Visible="false" CssClass="btn btn-primary" />
                    <asp:Button ID="savePrint" runat="server" Text="Save & Print" OnClick="savePrint_Click" TabIndex="11" Visible="false" CssClass="btn btn-primary" OnClientClick="hideSaveButton()" />

                    <%--Blinking Text--%>
                    <asp:Label runat="server" ID="Label6" Style="font-size: 15px" CssClass="blinking-text"></asp:Label>
                </div>
            </div>
        </div>


        <div class="col-lg-12">
            <div class="x_panel">
                <asp:GridView ID="GridViewDisplay" runat="server" AutoGenerateColumns="false" DataKeyNames="DC_NO" CssClass="mydatagrid ">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DC_NO" HeaderText="DC NUMBER" />
                        <asp:BoundField DataField="PO_NO" HeaderText="PO NUMBER" />
                        <asp:BoundField DataField="PR_NO" HeaderText="PR NUMBER" />
                        <asp:BoundField DataField="PO_TYPE" HeaderText="PO TYPE" />
                        <asp:BoundField DataField="PR_TYPE" HeaderText="PR TYPE" />
                        <asp:BoundField DataField="COMPANY_ID" HeaderText="CLIENT ID" />
                        <asp:BoundField DataField="PO_COMPANYNAME" HeaderText="CLIENT NAME" />
                        <asp:BoundField DataField="NET_AMT" HeaderText="TOTAL AMOUNT" />

                        <asp:TemplateField HeaderText="ACTION" SortExpression="">
                            <ItemTemplate>
                                <asp:LinkButton CommandName="Reprint" OnCommand="Reprint_Command" CommandArgument='<%#Eval("DC_NO") %>' ToolTip="Print" runat="server" Style="padding: 20px; color: green"> <i class="fa fa-print"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
    <%--</div>--%>


    <%-- Reprint - Model Popup  start--%>


    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg " role="document">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Edit </h4>
                  <%--  <button type="button" class="close" data-dismiss="modal">&times;</button>--%>
                     <asp:Button ID="btnModalCloseClear" runat="server" Text="×" OnClick="btnModalCloseClear_Click" CssClass="close" UseSubmitBehavior="false" />
                    <%--<button type="button" class="close" data-dismiss="modal" aria-label="Close">
    <span aria-hidden="true">&times;</span>
</button>--%>


                </div>
                <%--Blinking Text--%>
                <asp:Label runat="server" ID="lbladd" Style="font-size: 15px" CssClass="blinking-text"></asp:Label>

                <div class="x_content">
                    <div class="row" style="padding: 25px">
                        <br />
                        <div class="col-lg-12">

                            <%--Hidden Fields--%>

                            <asp:TextBox runat="server" class="form-control me-2" ID="txtpono" ReadOnly="true" Style="display: none;"></asp:TextBox>
                            <asp:TextBox runat="server" class="form-control me-2" ID="txtprno" ReadOnly="true" Style="display: none;"></asp:TextBox>
                            <asp:TextBox runat="server" class="form-control me-2" ID="txtrate" ReadOnly="true" Style="display: none;"></asp:TextBox>
                            <asp:TextBox runat="server" class="form-control me-2" ID="txtsgstPer" ReadOnly="true" Style="display: none;"></asp:TextBox>
                            <asp:TextBox runat="server" class="form-control me-2" ID="txtcgstPer" ReadOnly="true" Style="display: none;"></asp:TextBox>
                            <asp:TextBox runat="server" class="form-control me-2" ID="txtigstPer" ReadOnly="true" Style="display: none;"></asp:TextBox>
                            <asp:TextBox runat="server" class="form-control me-2" ID="txtQuantity" ReadOnly="true" Style="display: none;"></asp:TextBox>
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label">Part No</label>
                                <div class="col-sm-8 d-flex align-items-center">
                                    <asp:TextBox runat="server" class="form-control me-2" ID="txtPartNo" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-12">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label">Input Part No</label>
                                <div class="col-sm-6">
                                    <asp:DropDownList ID="dd_inputPartNo" runat="server" CssClass="form-control selectpicker"
                                        data-live-search="true" AppendDataBoundItems="true" Style="width: 230px!important" AutoPostBack="true" OnSelectedIndexChanged="dd_inputPartNo_SelectedIndexChanged1">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-1">
                                    <asp:Button runat="server" Text="Add" ID="Add" OnClick="Add_Click" class="btn btn-primary ms-2" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:Button runat="server" Text="Clear" ID="Clear" OnClick="Clear_Click" class="btn btn-primary ms-2" />
                                </div>
                            </div>
                        </div>
                        <div class="row" style="margin: 30px;">
                            <asp:GridView ID="gvDetails" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvDetails_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Part No" ControlStyle-Width="100px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtinputpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NO") %>' Text='<%# Eval("PART_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Part Name" ControlStyle-Width="200px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="BATCH" ControlStyle-Width="80px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtbatch" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("BATCH_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="QTY IN NOS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTY") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="QTY IN KGS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqtykg" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTYKGS") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ISSUE IN NOS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqtyen" BackColor="White" Enabled="true" Text='<%# Eval("QTY") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ISSUE IN KGS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqtykgen" BackColor="White" Enabled="true" Text='<%# Eval("QTYKGS") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                            <asp:Label ID="partype" runat="server" Text="" Visible="false"></asp:Label>


                            <br />
                            <br />


                            <asp:GridView ID="GridView2" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowCommand="GridView2_RowCommand">
                                <Columns>

                                    <asp:TemplateField HeaderText="Part No" ControlStyle-Width="100px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtinputpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NO") %>' Text='<%# Eval("PART_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Part Name" ControlStyle-Width="200px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="BATCH" ControlStyle-Width="80px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtbatch" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("BATCH_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="QTY IN NOS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTY") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="QTY IN KGS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqtykg" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTYKGS") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ISSUE IN NOS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqtyen" BackColor="White" Enabled="false" Text='<%# Eval("QTYEN") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ISSUE IN KGS" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqtykgen" BackColor="White" Enabled="false" Text='<%# Eval("QTYKGSEN") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete" ControlStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:Button ID="btnDelete" runat="server" Text="X" CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btnDelete" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                             <%--   //////////////////////////////////////////////////////////////////////////////////////////--%>

                            <asp:GridView ID="gvDetails1" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvDetails_RowDataBound1">

     <Columns>

         <asp:TemplateField HeaderText="Part No" ControlStyle-Width="100px">
             <ItemTemplate>
                 <asp:TextBox ID="txtinputpartno1" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_ID") %>' Text='<%# Eval("PART_ID") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
         <asp:TemplateField HeaderText="Part Name" ControlStyle-Width="200px">
             <ItemTemplate>
                 <asp:TextBox ID="txtpartname1" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
         <asp:TemplateField HeaderText="QTY" ControlStyle-Width="80px">
             <ItemTemplate>
                 <asp:TextBox ID="txtqty1" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTY") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
         <asp:TemplateField HeaderText="QTY KG" ControlStyle-Width="70px">
             <ItemTemplate>
                 <asp:TextBox ID="txtkg1" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTY_KG") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
          <asp:TemplateField HeaderText="ISSUE IN NOS" ControlStyle-Width="70px">
     <ItemTemplate>
         <asp:TextBox ID="txtqtyen1" BackColor="White" Enabled="true" Text='<%# Eval("QTYES") %>' runat="server"></asp:TextBox>
     </ItemTemplate>
 </asp:TemplateField>
                  <asp:TemplateField HeaderText="ISSUE IN KGS" ControlStyle-Width="70px">
    <ItemTemplate>
         <asp:TextBox ID="txtqtykg1" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTYS") %>' runat="server"></asp:TextBox>
    </ItemTemplate>
</asp:TemplateField>
       
     </Columns>
 </asp:GridView>

  <asp:Label ID="Label1" runat="server" Text="" Visible="false"></asp:Label>


  <br />
  <br />


                             <asp:GridView ID="GridView4" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowCommand="GridView2_RowCommand1" >
     <Columns>

         <asp:TemplateField HeaderText="Part No" ControlStyle-Width="100px">
             <ItemTemplate>
                 <asp:TextBox ID="txtinputpartno1" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_ID") %>' Text='<%# Eval("PART_ID") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
         <asp:TemplateField HeaderText="Part Name" ControlStyle-Width="200px">
             <ItemTemplate>
                 <asp:TextBox ID="txtpartname1" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
         <asp:TemplateField HeaderText="QTY" ControlStyle-Width="80px">
             <ItemTemplate>
                 <asp:TextBox ID="txtqty1" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTY") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
         <asp:TemplateField HeaderText="QTY KG" ControlStyle-Width="70px">
             <ItemTemplate>
                 <asp:TextBox ID="txtkg1" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("QTY_KG") %>' runat="server"></asp:TextBox>
             </ItemTemplate>
         </asp:TemplateField>
          <asp:TemplateField HeaderText="ISSUE IN NOS" ControlStyle-Width="70px">
     <ItemTemplate>
         <asp:TextBox ID="txtqtyen1" BackColor="White" Enabled="false" Text='<%# Eval("QTYES") %>' runat="server"></asp:TextBox>
     </ItemTemplate>
 </asp:TemplateField>
                  <asp:TemplateField HeaderText="ISSUE IN KGS" ControlStyle-Width="70px">
    <ItemTemplate>
        <asp:TextBox ID="txtqtykg1" BackColor="White" Enabled="false" Text='<%# Eval("QTYS") %>' runat="server"></asp:TextBox>
    </ItemTemplate>
</asp:TemplateField>
           <asp:TemplateField HeaderText="Delete" ControlStyle-Width="50px">
      <ItemTemplate>
          <asp:Button ID="btnDelete1" runat="server" Text="X" CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btnDelete" />
      </ItemTemplate>
  </asp:TemplateField>
     


     </Columns>
 </asp:GridView>
                             <%-- <asp:Label ID="Label2" runat="server" Visible="false"></asp:Label>
<asp:Label ID="lblModalMessage" runat="server" ForeColor="Green" />--%>


                            <div class="col-lg-9">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label"></label>
                                    <div class="col-sm-8 d-flex align-items-center">
                                        <asp:TextBox runat="server" class="form-control me-2" Visible="false" ID="txtWeight" oninput="validateWeightInput(this)"></asp:TextBox>
                                        &nbsp;&nbsp;&nbsp;&nbsp;                                 
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="modal-body">
                        <asp:GridView ID="EditGridView" runat="server" AutoGenerateColumns="false" DataKeyNames="" CssClass="mydatagrid" OnRowDeleting="EditGridView_RowDeleting">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="INPUT_PART_NO" HeaderText="INPUT PART NO" />
                                <asp:BoundField DataField="WEIGHT" HeaderText="WEIGHT" />
                                <asp:CommandField ButtonType="Button" HeaderText="DELETE" ShowDeleteButton="True" ItemStyle-HorizontalAlign="Center" />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="modal-footer">
                        <asp:Button runat="server" Text="Save" ID="Save" OnClick="Save_Click" class="btn btn-primary" />
                    </div>
                </div>
            </div>
        </div>
    </div>


    <%-- View - Model Popup  start--%>

    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog" aria-labelledby="viewModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">View </h4>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>
                <div class="row" style="padding: 25px">
                    <br />
                    <div class="col-lg-8">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-4 col-form-label">Input Part No</label>
                            <div class="col-sm-8">
                                <asp:TextBox runat="server" class="form-control me-2" ID="lblInputPartNo" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-body">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false"  DataKeyNames="BATCH_NO,INPUT_PARTNO" CssClass="mydatagrid" OnRowDeleting="GridView1_RowDeleting">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="INPUT_PARTNO" HeaderText="INPUT PART NO" ControlStyle-Width="90px" />
                                <asp:BoundField DataField="WEIGHT" HeaderText="ISSUE IN NOS" ControlStyle-Width="90px" />
                                 <asp:BoundField DataField="ATTR1" HeaderText="ISSUE IN KGS" ControlStyle-Width="90px" />
                                <asp:BoundField DataField="BATCH_NO" HeaderText="BATCH NO" ControlStyle-Width="90px" />
                                <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
                <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CommandArgument='<%# Eval("BATCH_NO") %>'
                    CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Are you sure you want to delete this record?');">
                    Delete
                </asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>


   <%-- View - Model  preview Popup  start--%>

   <div class="modal fade" id="PreviewModal" tabindex="-1" role="dialog" aria-labelledby="viewModalLabel" aria-hidden="true">
       <div class="modal-dialog modal-lg" role="document">
           <div class="modal-content">
               <div class="modal-header">
                   <h4 class="modal-title">View </h4>
                   <button type="button" class="close" data-dismiss="modal">&times;</button>
               </div>
                <div class="row" style="padding: 25px">
                  
                   <div class="modal-body">
                       <asp:GridView ID="previewgrid" runat="server" AutoGenerateColumns="false" DataKeyNames="BATCH_NO" CssClass="mydatagrid" >
                           <Columns>
                               <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                   <ItemTemplate>
                                       <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                   </ItemTemplate>
                               </asp:TemplateField>
                               <asp:BoundField DataField="PART_NO" HeaderText="OUTPUT PART NO" ControlStyle-Width="90px" />
                               <asp:BoundField DataField="INPUT_PARTNO" HeaderText="INPUT PART NO" ControlStyle-Width="90px" />
                               <asp:BoundField DataField="WEIGHT" HeaderText="ISSUE IN NOS" ControlStyle-Width="90px" />
                                <asp:BoundField DataField="ATTR1" HeaderText="ISSUE IN KGS" ControlStyle-Width="90px" />
                               <asp:BoundField DataField="BATCH_NO" HeaderText="BATCH NO" ControlStyle-Width="90px" />                             
                           </Columns>
                       </asp:GridView>
                   </div>
               </div>           
       </div>
       </div>
   </div>





    <%-- Print - Model Popup  start--%>

    <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-body">
                    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px" ProcessingMode="Local" AsyncRendering="false"></rsweb:ReportViewer>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            // Restrict input in elements with class 'numeric-only'
            document.querySelectorAll(".numeric-only").forEach(function (textbox) {
                textbox.addEventListener("input", function (e) {
                    this.value = this.value.replace(/[^0-9]/g, ''); // Replace non-numeric characters
                });
            });
        });
    </script>

    <script>
        $("#<%= dd_ponumber.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
        <script>
            $("#<%= ddlcomidname.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
    <%-- <script>
         $("#<%= dd_inputPartNo.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>--%>


    <%--  $(document).ready(function () {
            // Initialize Select2 on page load (for dropdowns outside the modal)
            $("#<%= dd_inputPartNo.ClientID %>").select2({
            placeholder: "Select or type to search",
            allowClear: true
        });

        // Reinitialize Select2 when modal is shown
        $('#myModal').on('shown.bs.modal', function () {
            $("#<%= dd_inputPartNo.ClientID %>").select2({
                dropdownParent: $("#myModal"), // Important for modals
                placeholder: "Select or type to search",
                allowClear: true
            });
        });
    });--%>
    <%-- <script>
        $(document).ready(function () {
            $('.selectpicker').selectpicker();

            $('#myModal').on('shown.bs.modal', function () {
                $('.selectpicker').selectpicker('refresh');
            });
        });
    </script>--%>


    <script type="text/javascript">
        function hideSaveButton() {
            document.getElementById('<%= savePrint.ClientID %>').style.display = 'none';
        }
    </script>



    <script>

        $(document).ready(function () {
            // Initialize Bootstrap Select on page load
            $('.selectpicker').selectpicker();

            // Reinitialize Bootstrap Select when modal opens
            $('#myModal').on('shown.bs.modal', function () {
                $('.selectpicker').selectpicker('refresh');
            });

            // Fix dropdown click issue after selection
            $(document).on('changed.bs.select', '.selectpicker', function () {
                $(this).selectpicker('refresh'); // Refresh dropdown to make it clickable again
            });

            // Prevent dropdown from losing focus inside the modal
            $('.selectpicker').on('click', function (e) {
                e.stopPropagation(); // Stop event from closing dropdown unexpectedly
            });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=GridViewDisplay]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=GridView1]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=previewgrid]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=Gridpop]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>
    <%--Vehicle Number--%>
    <script>
        // JavaScript function to restrict special characters
        function restrictSpecialCharacters(event) {
            const regex = /^[a-zA-Z0-9]+$/; // Allow only alphanumeric characters
            const key = String.fromCharCode(event.keyCode || event.which);

            // Prevent input if the character does not match the regex
            if (!regex.test(key)) {
                event.preventDefault();
                return false;
            }
            return true;
        }
    </script>

    <%--Quantity--%>
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;

            // Allow: numbers (0-9) and dot (.)
            if ((charCode >= 48 && charCode <= 57) || charCode === 46) {
                return true;
            }
            // Otherwise, restrict the input
            return false;
        }
    </script>


    <script>
        // charts.js
        export function init_charts() {
            console.log("Charts initialized");
        }

        // main.js
        import { init_charts } from './charts.js';
        document.addEventListener("DOMContentLoaded", function () {
            init_charts();
        });
    </script>

    <script>
        function init_charts() {
            console.log("Charts initialized");
        }

        document.addEventListener("DOMContentLoaded", function () {
            init_charts();
        });
    </script>


    <script>
        function showModal() {
            $('#myModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal').modal('hide'); // Bootstrap modal method
        }
    </script>

    <script>
        function showviewModal() {
            $('#viewModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#viewModal').modal('hide'); // Bootstrap modal method
        }
    </script>

     <script>
         function showpreviewModal() {
             $('#PreviewModal').modal('show'); // Bootstrap modal method
         }

         function hideModal() {
             $('#PreviewModal').modal('hide'); // Bootstrap modal method
         }
     </script>


    <script>
        function showModal1() {
            $('#myModal1').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal1').modal('hide'); // Bootstrap modal method
        }
    </script>

</asp:Content>
