<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MANUAL_DC.aspx.cs" Inherits="IERP.MANUAL_DC" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">


    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/print-js/1.6.0/print.min.js"></script>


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

                $("#<%= lblerrorupdate.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {

            var textContainer = $("#<%= lblerrorupdate.ClientID %>");

            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 5 seconds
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
                .MOT th{
    background:#005BAC;
    color:white;
}
.SaveButton{
        background:#005BAC;
    color:white;
}
.ClearButton{
            background:#000;
    color:white;
}
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">MANUAL DC</span>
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
                        <label class="radio-inline">

                            <asp:RadioButton ID="_return" runat="server" GroupName="DC_Type" />
                            Returnable 
                            &nbsp; &nbsp; &nbsp;
                            <asp:RadioButton ID="nonreturn" runat="server" GroupName="DC_Type" />
                            Non-Returnable</label>

                        <div class="row">
                            <br />
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Customer</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList ID="dd_Customer" runat="server" class="form-control" AutoPostBack="true" TabIndex="1" OnSelectedIndexChanged="dd_Customer_SelectedIndexChanged" AppendDataBoundItems="true" Width="252px">
                                            <asp:ListItem Value="0">Select Customer</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Transport </label>
                                    <div class="col-sm-8">
                                        <%--<asp:DropDownList ID="dd_Transport" runat="server" class="form-control" AutoPostBack="true" TabIndex="2" OnSelectedIndexChanged="dd_Transport_SelectedIndexChanged" AppendDataBoundItems="true" Width="252px">
                                            <asp:ListItem Value="0">Select Transport</asp:ListItem>
                                        </asp:DropDownList>--%>

                                        <asp:TextBox runat="server" class="form-control" ID="txttrans" TabIndex="7"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Vehicle No</label>
                                    <div class="col-sm-8">
                                        <%-- <asp:DropDownList ID="dd_vehicle" runat="server" class="form-control" AutoPostBack="true" TabIndex="3" OnSelectedIndexChanged="dd_vehicle_SelectedIndexChanged" AppendDataBoundItems="true" Width="252px">
                                            <asp:ListItem Value="0">Select Vehicle</asp:ListItem>
                                        </asp:DropDownList>--%>
                                        <asp:TextBox runat="server" class="form-control" ID="txtveh" TabIndex="7"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Challan Date </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdate" TextMode="Date" onfocus="setMinDate(this)" TabIndex="4"></asp:TextBox>
                                        <span id="dateError" class="text-danger" style="display: none;">Date is required.</span>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Department </label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList ID="dd_Department" runat="server" class="form-control"  TabIndex="5" OnSelectedIndexChanged="dd_Department_SelectedIndexChanged" AppendDataBoundItems="true" Width="252px">
                                            <asp:ListItem Value="0">Select Department</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Tax Type </label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList ID="dd_Taxtype" runat="server" class="form-control" AutoPostBack="true" TabIndex="6" OnSelectedIndexChanged="dd_Taxtype_SelectedIndexChanged" AppendDataBoundItems="true" Width="252px">
                                            <asp:ListItem Value="0">Select Tax Type</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-4">

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">SGST %</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtsgst" ReadOnly="true" TabIndex="7"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">CGST %</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtcgst" ReadOnly="true" TabIndex="8"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">IGST %</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtigst" ReadOnly="true" TabIndex="9"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Remark</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtremark" TabIndex="11"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                             <div class="col-lg-4">
     <div class="form-group row">
         <label for="Description" class="col-sm-4 col-form-label">Request</label>
         <div class="col-sm-8">
             <asp:TextBox runat="server" class="form-control" ID="txtrequest" TabIndex="11"></asp:TextBox>
         </div>
     </div>
 </div>
                             <div class="col-lg-4">
     <div class="form-group row">
         <label for="Description" class="col-sm-4 col-form-label">Response</label>
         <div class="col-sm-8">
             <asp:TextBox runat="server" class="form-control" ID="txtresponse" TabIndex="11"></asp:TextBox>
         </div>
     </div>
 </div>
                        </div>
                         <div class="row">
                              <div class="col-lg-4">
                                   <div class="form-group row">
     <label for="Description" class="col-sm-4 col-form-label">REQ_NO</label>
     <div class="col-sm-8">
         <asp:TextBox runat="server" class="form-control" ID="txtreqno" TabIndex="11"></asp:TextBox>
     </div>
 </div>

                                  </div>
                             </div>


                        <div class="row">

                        <div class="col-sm-2">
                                <div class="form-group">
                                    <label for="Description" class="required">Part No/Name</label>
                                    <div class="col-sm-8">
                 <asp:DropDownList ID="ddlpartno" AutoPostBack="True" runat="server" class="form-control js-states"
                     TabIndex="1" AppendDataBoundItems="true" DataTextField="Part_No_Name" DataValueField="PART_NO"
                     OnSelectedIndexChanged="ddlpartno_SelectedIndexChanged" Style="width: 110%;">
                     <asp:ListItem Value="0">Select Part No</asp:ListItem>
                 </asp:DropDownList>
                                    </div>
                                </div>
     </div>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <div class="col-sm-2">
                                <div class="form-group">
                                    <label for="text">HSN Code</label>
                                    <asp:TextBox runat="server" class="form-control" ID="txthsncode" ReadOnly="true" TabIndex="11"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-1">
                                <div class="form-group">
                                    <label for="text">UOM</label>
                                    <asp:TextBox runat="server" class="form-control" ID="txtuom" ReadOnly="true" TabIndex="12"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-sm-1">
                                <div class="form-group">
                                    <label for="text">Price</label>
                                    <asp:TextBox runat="server" class="form-control" ID="txtprice" TabIndex="13"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-sm-1">
                                <div class="form-group">
                                    <label for="text">Quantity</label>
                                    <asp:TextBox runat="server" class="form-control" TabIndex="14" ID="txtquantity" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                </div>
                            </div>

                            <%--Add Button--%>

                            <div class="col-sm-1" style="margin-top: 20px;">
                                <div class="form-group">
                                    <asp:Button runat="server" Text="Add" ID="Add" OnClick="Add_Click" class="btn SaveButton " TabIndex="15" Height="35px" Width="65.89px" OnClientClick="return validateDate();" />
                                </div>
                            </div>

                            <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>

                            <div class="col-sm-1" style="margin-top: 20px;">
                                <div class="form-group">
                                    <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="16" OnClick="Clear_Click" CssClass="btn ClearButton" UseSubmitBehavior="false" />
                                </div>
                            </div>

                            <%--Blinking Text--%>

                            <asp:Label runat="server" ID="lbl_dcerror" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>

                            <br />
                            <br />
                            <br />


                            <div class="row" style="margin-left: 20px">

                                <asp:GridView ID="Grid_View" runat="server" AutoGenerateColumns="false" DataKeyNames="" CssClass="MOT"
                                    Width="980px" HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowDeleting="Grid_View_RowDeleting">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="PART_ID" HeaderText="PRODUCT ID" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="PART_NAME" HeaderText="PRODUCT NAME" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="HSN_CODE" HeaderText="HSN CODE" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="PRICE" HeaderText="PRICE" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="QTY" HeaderText="QTY" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="SGST_RATE" HeaderText="SGST" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="CGST_RATE" HeaderText="CGST" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="IGST_RATE" HeaderText="IGST" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="ASS_VALUE" HeaderText="ASS_VALUE" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="ISSUE WEIGHT" HeaderText="ISSUE WEIGHT" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="SCRAP" HeaderText="SCRAP" ItemStyle-HorizontalAlign="Center" />
                                        <asp:CommandField ButtonType="Button" HeaderText="ACTION" ShowDeleteButton="True" ItemStyle-HorizontalAlign="Center" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-sm-1" style="margin-top: 20px; margin-left: 550px">
                            <div class="form-group">
                                <asp:Button ID="Save" runat="server" Text="Save & Print" OnClick="Save_Click" TabIndex="4" Visible="false" CssClass="btn SaveButton" OnClientClick="hideSaveButton();"/>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>


        <div class="x_panel">



            <asp:GridView ID="GridViewDisplay" runat="server" AutoGenerateColumns="false" DataKeyNames="DC_NO" CssClass="mydatagrid MOT" OnRowDataBound="GridDetail_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DC_NO" HeaderText="DC NO" />
                    <asp:BoundField DataField="DC_DATE" HeaderText="DC DATE" />
                    <asp:BoundField DataField="COMPANY_ID" HeaderText="COMPANY ID" />
                    <asp:BoundField DataField="COMP_NAME" HeaderText="COMPANY NAME" />
                    <asp:BoundField DataField="DC_TYPE" HeaderText="DC TYPE" />
                    <asp:BoundField DataField="TAX_TYPE" HeaderText="TAX TYPE" />

                    <asp:TemplateField HeaderText="ACTION" SortExpression="">
                        <ItemTemplate>
                            <div style="display: flex; justify-content: space-evenly; align-items: center; width: 100%;">
<%--                                <asp:LinkButton runat="server" CommandName="editcmd" OnCommand="EditDetails_Command" CommandArgument='<%#Eval("DC_NO") %>' ToolTip="Edit"
                                    Style="padding: 10px; color: blue; display: inline-block;">
                <i class="fa fa-pencil"></i>
                                </asp:LinkButton>--%>

                                <asp:LinkButton runat="server" CommandName="Reprint" OnCommand="Reprint_Command" CommandArgument='<%#Eval("DC_NO") %>' ToolTip="Reprint"
                                    Style="padding: 10px; color: green; display: inline-block;">
                <i class="fa fa-print"></i>
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </div>

    </div>
    <%--</div>--%>


    <%-- Reprint - Model Popup  start--%>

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


    <%-- Edit - Model Popup  start--%>

    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Edit </h4>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>

                <div class="x_content">
                    <div class="row" style="padding: 25px">

                        <div class="col-lg-9">
                            <div class="form-group row">
                                <asp:Label ID="Label2" runat="server" Text="Company Name :"></asp:Label>
                                <asp:TextBox runat="server" class="form-control" ID="lblcompname" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                    <div class="col-lg-3">
                        <div class="form-group row">
                            <asp:Label ID="Label5" runat="server" Text="Vehicle No :"></asp:Label>
                            <asp:TextBox runat="server" class="form-control" ID="lblvehicleno" MaxLength="10" ReadOnly="true" TabIndex="2"></asp:TextBox>
                        </div>
                    </div>

                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                    <div class="col-lg-3">
                        <div class="form-group row">
                            <asp:Label ID="Label3" runat="server" Text="Department Name :"></asp:Label>
                            <asp:TextBox runat="server" class="form-control" ID="lbldeptname" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>

                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                    <div class="col-lg-3">
                        <div class="form-group row">
                            <asp:Label ID="Label4" runat="server" Text="TaxType :"></asp:Label>
                            <asp:TextBox runat="server" class="form-control" ID="lbltaxtype" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>

                    </div>
                </div>


                <div class="modal-body">
                    <asp:GridView ID="EditGridView" runat="server" AutoGenerateColumns="false" DataKeyNames="DC_NO" CssClass="mydatagrid" OnRowEditing="EditGridView_RowEditing" OnRowCommand="EditGridView_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                            <asp:BoundField DataField="HSN_CODE" HeaderText="HSN CODE" />
                            <asp:BoundField DataField="UOM" HeaderText="UOM" />
                            <asp:BoundField DataField="RATE" HeaderText="PRICE" />

                            <asp:TemplateField HeaderText="QTY">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtQTY" ReadOnly="true" runat="server" CssClass="center-textbox numeric-only" Text='<%#Eval("QTY") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                <ItemTemplate>

                                    <asp:LinkButton runat="server" CommandName="ed" OnCommand="ed_Command" CommandArgument='<%#Eval("DC_NO") %>' ToolTip="Update" Style="padding: 20px; color: blue"><i class="fa fa-edit fa-trash-large"></i></asp:LinkButton>

                                    <asp:LinkButton runat="server" CommandName="del" OnCommand="del_Command" CommandArgument='<%#Eval("DC_NO") %>' ToolTip="Delete" Style="padding: 20px; color: red"><i class="fa fa-trash"></i></asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>

                <%--Blinking Text--%>
                <asp:Label runat="server" ID="lblerrorupdate" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>

                <div class="modal-footer">
                    <asp:Button runat="server" Text="Update" ID="Update" OnClick="Update_Click" class="btn btn-primary" />
                </div>



                <div class="col-lg-9">
                    <div class="form-group row">
                        <div id="hiddenDiv" class="form-group row" style="display: none;">
                            <asp:Label ID="Label1" runat="server" Text="Dc Number:"></asp:Label>
                            <asp:TextBox runat="server" class="form-control" ID="lbldcno" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- HIden Field--%>
    <asp:HiddenField ID="SelectedRowIndex" runat="server" />

    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>

     <script>
         $("#<%= ddlpartno.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>

    <script>
        $("#<%= dd_Customer.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <%--<script>
        $("#<%= dd_Transport.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= dd_vehicle.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>--%>
    <script>
        $("#<%= dd_Department.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= dd_Taxtype.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <%-- <script>
        $("#<%= ddl_productname.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>--%>
                                <script type="text/javascript">
                                    function hideSaveButton() {
                                        document.getElementById('<%= Save.ClientID %>').style.display = 'none';
                                    }
                                </script>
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

    <script type="text/javascript">
        function setMinDate(input) {
            // Get today's date in 'YYYY-MM-DD' format
            var today = new Date().toISOString().split('T')[0];

            // Set the 'min' attribute to today's date
            input.setAttribute('min', today);
        }
        function validateDate() {
            var dateInput = document.getElementById('<%= txtdate.ClientID %>');
            var errorSpan = document.getElementById('dateError');

            // Check if the date is empty
            if (!dateInput.value) {
                errorSpan.style.display = 'block'; // Show the error message
                dateInput.focus(); // Set focus to the input
                return false; // Prevent form submission
            }

            errorSpan.style.display = 'none'; // Hide the error message if valid
            return true; // Allow form submission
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
        function showModal1() {
            $('#myModal1').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal1').modal('hide'); // Bootstrap modal method
        }
    </script>

    <script>
        function showModal() {
            $('#myModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal').modal('hide'); // Bootstrap modal method
        }
    </script>



</asp:Content>
