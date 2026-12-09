<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MANUAL_GOODS_RECEIPT.aspx.cs" Inherits="IERP.PURCHASE.MANUAL_GOODS_RECEIPT" %>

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
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");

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
    </style>
    <style>
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">GENERAL GR</span>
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
                                    <label for="ddlcomidname" class="col-sm-5 col-form-label">Supplier Name</label>
                                    <div class="col-sm-7">
<asp:DropDownList ID="ddlcomidname" runat="server" CssClass="form-control" AutoPostBack="true"
    OnSelectedIndexChanged="ddlcomidname_SelectedIndexChanged" TabIndex="1">
</asp:DropDownList>

                                    </div>
                                </div>
                            </div>


<%--                            <div class="col-lg-1">
                                <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnsearch_Click" TabIndex="5" />
                            </div>--%>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Vehicle No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtvechicleno" TabIndex="2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">DC/Inv No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdcinvoiceno" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">DC/Inv Date </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtinvdcdate" TabIndex="4" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <br />
                                                        <div class="col-lg-3">
    <div class="form-group row">
        <label for="Description" class="col-sm-5 col-form-label required">Part Number/Name</label>
        <div class="col-sm-7">
            <asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name" AutoPostBack="true" OnSelectedIndexChanged="ddlPartno_name_SelectedIndexChanged">
                <asp:ListItem Value="Select partno">Select PartNo</asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>
</div>
                            <div class="col-lg-3">
    <div class="form-group row">
        <label for="txtponumber" class="col-sm-5 col-form-label">PO NO</label>
        <div class="col-sm-7">
<asp:DropDownList ID="txtponumber" runat="server" CssClass="form-control" TabIndex="1"
    AutoPostBack="true" OnSelectedIndexChanged="txtponumber_SelectedIndexChanged">
</asp:DropDownList>

        </div>
    </div>
</div>

                                                        <div class="col-lg-4">
                                <div class="form-group row">
                                    Supplier Name :
                                    <asp:Label ID="compname" runat="server" Text="" Style="font-size: 16px; color: #007bff;"></asp:Label>
                                </div>
                            </div>
                                                    <div class="col-lg-1" style="display:none">
    <div class="form-group row" runat="server" id="execis">
        <label for="Description" class="col-sm-4 col-form-label ">Excise Duty</label>
        <div class="col-sm-7">
            <asp:TextBox runat="server" class="form-control" ID="txtexcise" TabIndex="4" Text="0" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);"></asp:TextBox>
        </div>
    </div>
</div>
     <div class="col-lg-2">
    <div class="form-group row" runat="server" id="Div1">
        <label for="Description" class="col-sm-4 col-form-label ">Price Charges</label>
        <div class="col-sm-7">
            <asp:TextBox runat="server" class="form-control" ID="txtprice" TabIndex="4" Text="0" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);"></asp:TextBox>
        </div>
    </div>
</div>
                            <div class="col-lg-3">
        <div class="form-group row">
            <label class="col-sm-5 col-form-label">Attach DC/Invoice PDF</label>
            <div class="col-sm-7">
                <asp:FileUpload ID="fuInvoicePDF" runat="server" CssClass="form-control" 
                    accept=".pdf" />
                <small class="form-text text-muted">Only PDF files allowed (max 10MB recommended)</small>
            </div>
        </div>
    </div>
                        </div>
                             
<%--                        <div class="row">
                            

                       
                        </div>--%>
                        <br />
                        <br />

                        <div class="col-lg-5">
                            <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                    </div>
                    <br />
                    <br />

                    <div class="row" style="overflow: auto">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="mydatagrid MOT" HeaderStyle-CssClass="header" OnRowDataBound="GridView1_RowDataBound" DataKeyNames="PO_PART_NO" style="width: 90vw;">
                            <Columns>
                                <%--<asp:TemplateField HeaderText="S.No" ControlStyle-Width="10px" SortExpression="">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <%-- <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                <asp:BoundField DataField="PO_NO" HeaderText="PO Number" ReadOnly="True" />

                                <asp:BoundField DataField="PO_PART_NO" HeaderText="Part No" ReadOnly="True" />

                                <asp:BoundField DataField="PO_PART_NAME" HeaderText="Part Name" ReadOnly="True" />

                                <asp:TemplateField HeaderText="PO QTY" SortExpression="PO_QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPOQty" runat="server" BorderStyle="None" Text='<%# Eval("PO_QTY") %>' ReadOnly="True"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PO BAL QTY" SortExpression="PO_BALQTY" ControlStyle-Width="80px" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtBalQty" runat="server" BorderStyle="None" Text='<%# Eval("PO_BALQTY") %>' ReadOnly="True"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%--<asp:BoundField DataField="PO_RATE" HeaderText="Rate" ReadOnly="True" />--%>
                                <asp:TemplateField HeaderText="Rate" SortExpression="PO_RATE" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPoRate" runat="server" BorderStyle="None" Text='<%# Eval("PO_RATE") %>' ReadOnly="True"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="INV/DC QTY " ControlStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtinvdcqty" runat="server" BorderStyle="Groove" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ACTUAL QTY " ControlStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtactqty" runat="server" BorderStyle="Groove" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:BoundField DataField="PO_SGST_PER" HeaderText="SGST %" ReadOnly="True" />

                                <asp:BoundField DataField="PO_CGST_PER" HeaderText="CGST %" ReadOnly="True" />

                                <asp:BoundField DataField="PO_IGST_PER" HeaderText="IGST %" ReadOnly="True" />
                            </Columns>
                        </asp:GridView>

                    </div>
                    <br />

                    <%--  Adding item names --%>
                    <div style="text-align: center;">

                        <asp:Button runat="server" Text="Add" ID="Add" class="btn SaveButton btn1" Visible="false" TabIndex="13" OnClick="Add_Confirm_Click" />
<asp:Button ID="clear" runat="server" Text="Clear" Visible="false" TabIndex="9" CssClass="btn ClearButton btn1" UseSubmitBehavior="false" OnClick="Clear_Click"/>
<asp:Button ID="btnEditPopup" runat="server" Text="Edit" Style="display:none" UseSubmitBehavior="false" CausesValidation="false" OnClick="btnEditPopup_Click" />
                    </div>
                    <%--<div class="row">
                        <div class="col-md-5" style="text-align: center">
                            <%--<asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>--%>
                    <%--</div>--%>
                    <%-- <div class="col-md-6">
                            <asp:Button runat="server" Text="Add" ID="Add" class="btn btn-primary btn1" Visible="false" TabIndex="13" OnClick="
                        
                        _Click" />
                            <asp:Button ID="clear" runat="server" Text="Clear" Visible="false" TabIndex="9" CssClass="btn btn-primary btn1" UseSubmitBehavior="false" />
                        </div>--%>
                    <%--</div>--%>


                    <div class="row" style="overflow: auto">
                        <asp:GridView ID="adddetails" CssClass="mydatagrid MOT" HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowDeleting="adddetails_RowDeleting" style="width: 90vw;">
                            <Columns>
                                <asp:TemplateField HeaderText="S.NO" ControlStyle-Width="10px" SortExpression="">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PO NO" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpono" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_NO") %>' Text='<%# Eval("PO_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PART NO" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_PART_NO") %>' Text='<%# Eval("PO_PART_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_PART_NAME") %>' Text='<%# Eval("PO_PART_NAME") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="PO QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpoqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("PO_QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PO BAL QTY" ControlStyle-Width="80px" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpobalqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("PO_BAL_QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="RATE" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtrate" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("RATE") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="INV/DC QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtindcqty" BorderStyle="None" Text='<%# Eval("INV_DC_QTY") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ACTUAL QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtactualqty" BorderStyle="None" Text='<%# Eval("ACTUAL_QTY") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="SGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtsgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("PO_SGST_PER") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtcgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("PO_CGST_PER") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtigst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("PO_IGST_PER") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="TOTAL AMOUNT" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txttotalamt" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("TOTAL_AMOUNT") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <div style="text-align: center;">
                                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CommandArgument="<%# Container.DataItemIndex %>" Style="padding: 10px; color: red" ToolTip="Delete">
                                            <i class="fa fa-trash" aria-hidden="true"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-md-12" style="display:none">
                    <div class="x_panel">
                        <div class="x_content">
                            <div class="row">
                                <div class="col-md-3" id="qualitySection" runat="server">
                                    <div class="col-md-1">
                                        <br />
                                        <asp:CheckBox runat="server" ID="cbqtychk" />
                                    </div>

                                    <div class="col-md-11">
                                        <br />
                                        Quality Check
                                    </div>
                                </div>
                                <div class="col-md-9">
                                    <asp:GridView ID="Qtycheck" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT" style="width: 60vw;"  Visible="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="S.NO" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="PO NUMBER" ControlStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtpono" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_NO") %>' Text='<%# Eval("PO_NO") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="PART NO" ControlStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("PO_PART_NO") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_PART_NAME") %>' Text='<%# Eval("PO_PART_NAME") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ACTUAL QTY" ControlStyle-Width="80px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtactqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("ACTUAL_QTY") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="REJECTED QTY" ControlStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="txtrejqty" BorderStyle="Groove" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="REMARKS" ControlStyle-Width="80px">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="txtremarks" BorderStyle="Groove"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <%--<asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered">
                        <Columns>
                            <asp:BoundField DataField="PO_NO" HeaderText="PO Number" />
                            <asp:BoundField DataField="PART_ID" HeaderText="Part No" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                            <asp:BoundField DataField="INV_DC_QTY" HeaderText="Invoice/DC Qty" />
                            <asp:BoundField DataField="ACTUAL_QTY" HeaderText="Actual Qty" />
                            <asp:BoundField DataField="RATE" HeaderText="Rate" />
                            <asp:BoundField DataField="TOTAL_AMOUNT" HeaderText="Total Amount" />
                        </Columns>
                    </asp:GridView>--%>


                <div class="row">
                    <asp:GridView ID="Grid_View" runat="server" AutoGenerateColumns="false" DataKeyNames="PART_NAME" CssClass="MOT"
                        Width="980px" HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.NO" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PART_NAME" HeaderText="PRODUCT NAME" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DESCRIPTION" HeaderText="DESCRIPTION" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="HSN_CODE" HeaderText="HSN CODE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PRICE" HeaderText="PRICE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="QTY" HeaderText="Qty" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SgstRate" HeaderText="SGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CgstRate" HeaderText="CGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IgstRate" HeaderText="IGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="Assvalue" HeaderText="ASS_VALUE" ItemStyle-HorizontalAlign="Center" />
                            <asp:CommandField ButtonType="Button" HeaderText="ACTION" ShowDeleteButton="True" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
                </div>

                <%--   <div class="col-lg-3" id="StoreSection" runat ="server">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-4 col-form-label required">Store </label>
                            <asp:DropDownList ID="ddlStore" runat="server" class="form-control" DataTextField="STORE_NAME" AppendDataBoundItems="true" Width="155px">
                                <asp:ListItem Value="0">Select Store</asp:ListItem>
                            </asp:DropDownList>
                       
                        </div>
                    </div>--%>

                <div class="row" id="StoreSection" runat="server">
                    <div class="col-lg-3">
                        <div class="form-group row">
                            <label for="Description" id="lbl_Store" class="col-sm-4 col-form-label required">Store </label>
                            <asp:DropDownList ID="ddlStore" runat="server" class="form-control" TabIndex="5" DataTextField="STORE_NAME" AppendDataBoundItems="true" Width="155px">
                                <asp:ListItem Value="0">Select Store</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <br />
                    <asp:Button ID="Save" runat="server" Text="Save" TabIndex="10" CssClass="btn SaveButton" OnClick="Save_Click" OnClientClick="hideSaveButton();"/>


                </div>

                <div class="col-lg-12">
                    <br />

                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" DataKeyNames="DocNo" CssClass="mydatagrid">
                        <Columns>
                            <asp:TemplateField HeaderText="S.NO" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="row">
                    <div class="col-lg-12">
                        <div class="x_panel">
                            <%--<div class="row">--%>
                            <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.NO" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
<%--                                    <asp:BoundField DataField="GE_NO" HeaderText="GE NO" />
                                    <asp:BoundField DataField="GE_DATE" HeaderText="GE DATE" />--%>
                                    <asp:BoundField DataField="GR_NO" HeaderText="GR NO" />
                                    <asp:BoundField DataField="GR_DATE" HeaderText="GR DATE" />
                                   <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                                    <asp:BoundField DataField="COMPANY_NAME" HeaderText="SUPPLIER NAME" />
                                    <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE / DC NO" />
                                    <asp:BoundField DataField="INV_DC_DATE" HeaderText="INVOICE / DC DATE" />
                                    <asp:BoundField DataField="VEHICLE_NO" HeaderText="VEHICLE NO" />
                                    <asp:BoundField DataField="TOTAL_AMT" HeaderText="TOTAL AMOUNT" />
                                            <asp:BoundField DataField="ACTUAL_QTY" HeaderText="ACTUAL QTY" />
                                    <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                        <ItemTemplate>
<asp:LinkButton runat="server" CommandName="Reprint" OnCommand="Reprint_Command"
    CommandArgument='<%# Eval("GR_NO") + "," + Eval("PART_NO") %>'
    OnClientClick="document.forms[0].target='_blank'; setTimeout(function(){ document.forms[0].target=''; }, 1000);"
    ToolTip="RePrint" Style="padding: 10px; color: Green">
    <i class="fa fa-print"></i>
</asp:LinkButton>
<%-- <asp:LinkButton runat="server" CommandName="Reprint" OnCommand="BoxQuantity_Command" 
                            CommandArgument='<%# Eval("GR_NO") + "," + Eval("PART_NO") + "," + Eval("ACTUAL_QTY")%>' 
                            ToolTip="RePrint" Style="padding: 10px; color: darkblue"><i class="fa-solid fa-box"></i></asp:LinkButton>--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>

                            <%--</div>--%>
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
                <button type="button" class="btn ClearButton" data-bs-dismiss="modal">Close</button>
            </div>
        </div>
    </div>
</div>
<div class="modal fade" id="pdfModal" tabindex="-1" role="dialog" aria-labelledby="pdfModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-xl" role="document">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="pdfModalLabel">PDF Preview</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <!-- Scrollable body -->
            <div class="modal-body" style="height: 80vh; overflow-y: auto;">
                <div id="pdfList"></div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
            </div>
        </div>
    </div>
</div>


                                  <div class="modal fade" id="boxModal" tabindex="-1" aria-labelledby="boxModalLabel" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="boxModalLabel">Box Details</h5>
            <%--    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>--%>
            </div>
            <div class="modal-body">
                <asp:HiddenField ID="hdnGR_NO" runat="server" />
                <asp:HiddenField ID="hdnPART_NO" runat="server" />
                <div class="mb-3">
                    <label class="form-label">GR NO</label>
                    <asp:TextBox ID="txtGR_NO" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>
                <div class="mb-3">
                    <label class="form-label">PART NO</label>
                    <asp:TextBox ID="txtPART_NO" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>
                <div class="mb-3">
                    <label class="form-label">ACTUAL QTY</label>
                    <asp:TextBox ID="txtACTUAL_QTY" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>
                <div class="mb-3">
                    <label class="form-label">BOX QUANTITY</label>
                    <asp:TextBox ID="txtBOX_QUANTITY" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtBOX_QUANTITY_TextChanged" />
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn btn-secondary" data-bs-dismiss="modal" />
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            </div>
        </div>
    </div>
</div>


            <div class="modal fade" id="confirmGRModal" tabindex="-1" role="dialog" aria-labelledby="confirmGRLabel" aria-hidden="true"
     data-backdrop="static" data-keyboard="false" data-bs-backdrop="static" data-bs-keyboard="false">
    <div class="modal-dialog modal-xl modal-dialog-scrollable" role="document">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="confirmGRLabel">Confirm Goods Receipt</h5>
            </div>
            <div class="modal-body">
                <p class="mb-3"><b>Please verify the entered Goods Receipt details.</b></p>

                <div id="cgrWarn" class="alert alert-danger" style="display:none"></div>

                <table class="table table-sm table-bordered">
                    <tr>
                        <th style="width:20%">Supplier</th><td id="cgrSupplier"></td>
                        <th style="width:20%">Vehicle No</th><td id="cgrVehicle"></td>
                    </tr>
                    <tr>
                        <th>DC/Inv No</th><td id="cgrDcNo"></td>
                        <th>DC/Inv Date</th><td id="cgrDcDate"></td>
                    </tr>
                    <tr>
                        <th>Price Charges</th><td id="cgrPrice"></td>
                        <th>Store</th>
                        <td id="cgrStoreRow">
                            <select id="cgrStore" class="form-control form-control-sm"></select>
                            <small id="cgrStoreErr" class="text-danger" style="display:none">Please select a Store.</small>
                        </td>
                    </tr>
                </table>

                <div style="overflow:auto">
                    <table class="table table-sm table-bordered">
                        <thead>
                            <tr style="background:#005BAC;color:#fff">
                                <th>S.NO</th><th>PO NO</th><th>PART NO</th><th>PART NAME</th>
                                <th>PO QTY</th><th>RATE</th><th>INV/DC QTY</th><th>ACTUAL QTY</th><th>TOTAL AMOUNT</th>
                            </tr>
                        </thead>
                        <tbody id="cgrItems"></tbody>
                        <tfoot>
                            <tr>
                                <th colspan="8" style="text-align:right">Grand Total (incl. tax &amp; price charges)</th>
                                <th id="cgrGrand" style="color:#d32f2f"></th>
                            </tr>
                        </tfoot>
                    </table>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" id="cgrEdit" class="btn ClearButton">Edit</button>
                <button type="button" id="cgrSave" class="btn SaveButton">Save</button>
            </div>
        </div>
    </div>
</div>

            <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>


                                    <script type="text/javascript">
                                        function hideSaveButton() {
                                            document.getElementById('<%= Save.ClientID %>').style.display = 'none';
                                        }
                                    </script>
                    <script>
                        function showModal() {
                            var myModal = new bootstrap.Modal(document.getElementById('boxModal'), {});
                            myModal.show();
                        }
                        document.getElementById('<%= fuInvoicePDF.ClientID %>').addEventListener('change', function (e) {
                            var fileName = e.target.files.length > 0 ? e.target.files[0].name : '';
                            document.getElementById('lblSelectedFile').innerText = fileName ? 'Selected: ' + fileName : '';
                        });
                    </script>
<script>
    function previewFile() {
        var pdfList = document.getElementById("pdfList");
        pdfList.innerHTML = ""; // clear old

        if (fileUrls.length > 0) {
            fileUrls.forEach(function (url, index) {
                var iframe = document.createElement("iframe");
                iframe.src = url;
                iframe.width = "100%";
                iframe.height = "600";   // adjust height per PDF
                iframe.frameBorder = "0";
                iframe.style.marginBottom = "15px";
                pdfList.appendChild(iframe);
            });

            $("#pdfModal").modal("show");
        } else {
            alert("No files to preview.");
        }
    }
</script>
          
                      <script>
                          document.addEventListener('DOMContentLoaded', function () {
                              var table = document.getElementById('<%= adddetails.ClientID %>');
    if (!table || !table.tBodies.length) return;

    var tbody = table.tBodies[0];

    // Create footer row if needed (your existing code)
    var totalRow = document.createElement('tr');
    for (var i = 0; i < table.rows[0].cells.length; i++) {
        var td = document.createElement('td');
        td.style.fontWeight = 'bold';
        td.style.textAlign = 'right';
        totalRow.appendChild(td);
    }
    totalRow.cells[0].innerText = 'Grand Total';
    totalRow.cells[0].style.textAlign = 'center';
    tbody.appendChild(totalRow);

    var priceChargesInput = document.getElementById('<%= txtprice.ClientID %>');

    function calculateSums() {
        var sumRowTotals = 0;           // ← We will sum the actual displayed totals
        var sumInvQty = 0;
        var sumActualQty = 0;
        var sumSgstAmt = 0;
        var sumCgstAmt = 0;
        var sumIgstAmt = 0;

        // 1. Update each row + collect sums
        for (var i = 1; i < table.rows.length - 1; i++) {   // data rows only
            var row = table.rows[i];

            var inv_qty = parseFloat(row.cells[6].querySelector('input')?.value) || 0;
            var actual_qty = parseFloat(row.cells[7].querySelector('input')?.value) || 0;
            var rate = parseFloat(row.cells[5].querySelector('input')?.value) || 0;
            var sgst_pct = parseFloat(row.cells[8].querySelector('input')?.value) || 0;
            var cgst_pct = parseFloat(row.cells[9].querySelector('input')?.value) || 0;
            var igst_pct = parseFloat(row.cells[10].querySelector('input')?.value) || 0;
            var total_amount = parseFloat(row.cells[11].querySelector('input')?.value) || 0;
            var subtotal = actual_qty * rate;
            var sgst_amt = subtotal * sgst_pct / 100;
            var cgst_amt = subtotal * cgst_pct / 100;
            var igst_amt = subtotal * igst_pct / 100;


            // Collect sums for footer (except final grand)
            sumInvQty += inv_qty;
            sumActualQty += actual_qty;
            sumSgstAmt += sgst_amt;
            sumCgstAmt += cgst_amt;
            sumIgstAmt += igst_amt;

            // Important: sum the displayed row totals
            sumRowTotals += total_amount;
        }

        // Read price charges only once
        var priceCharges = parseFloat(priceChargesInput?.value) || 0;

        // Final amount shown only in footer
        var finalGrandTotal = sumRowTotals + priceCharges + sumIgstAmt + sumCgstAmt + sumSgstAmt;

        // Footer row
        var footer = table.rows[table.rows.length - 1];

        // Fill footer
        footer.cells[6].innerText = sumInvQty.toFixed(2);
        footer.cells[7].innerText = sumActualQty.toFixed(2);
        footer.cells[8].innerText = sumSgstAmt.toFixed(2);
        footer.cells[9].innerText = sumCgstAmt.toFixed(2);
        footer.cells[10].innerText = sumIgstAmt.toFixed(2);
        footer.cells[11].innerText = sumRowTotals.toFixed(2);     // Sum of all TOTAL AMOUNT column
        footer.cells[12].innerText = finalGrandTotal.toFixed(2);  // + Price Charges

        footer.cells[12].style.fontWeight = 'bold';
        footer.cells[12].style.color = '#d32f2f';
        footer.cells[12].style.fontSize = '19px';
    }

    // Listeners
    for (var i = 1; i < table.rows.length - 1; i++) {
        var row = table.rows[i];
        row.querySelectorAll('input').forEach(inp => {
            inp.addEventListener('input', calculateSums);
        });
    }

    // Price charges change → only footer updates, rows untouched
    if (priceChargesInput) {
        priceChargesInput.addEventListener('input', calculateSums);
    }

    calculateSums(); // First run
});
                      </script>

            <%--<script type="text/javascript">
                document.addEventListener("DOMContentLoaded", function () {
                    var today = new Date().toISOString().split('T')[0]; // YYYY-MM-DD
                    var txtDate = document.getElementById('<%= txtinvdcdate.ClientID %>');

        // Set current date
        txtDate.value = today;

        // Disable manual editing & restrict calendar to today only
        txtDate.setAttribute('min', today);
        txtDate.setAttribute('max', today);
        txtDate.setAttribute('readonly', 'readonly'); // Optional: prevent typing

        // Optional: Remove readonly on focus if you want calendar (but still restrict)
        txtDate.addEventListener('focus', function () {
            this.removeAttribute('readonly');
        });

        txtDate.addEventListener('blur', function () {
            this.setAttribute('readonly', 'readonly');
            if (this.value !== today) {
                alert('Only today\'s date is allowed!');
                this.value = today;
            }
        });
    });
</script>--%>

<%--            <script type="text/javascript">
                document.addEventListener("DOMContentLoaded", function () {

                    var today = new Date().toISOString().split('T')[0];
                    var txtDate = document.getElementById('<%= txtinvdcdate.ClientID %>');

        // Set today's date by default (optional)
        txtDate.value = today;

        // ❌ Remove restrictions so all dates are selectable
        txtDate.removeAttribute('min');
        txtDate.removeAttribute('max');
        txtDate.removeAttribute('readonly');

        // ❌ Remove validation forcing today
        txtDate.addEventListener('blur', function () {
            // no restriction
        });
    });
            </script>--%>



            <script>
                $("#<%= ddlPartno_name.ClientID %>").select2({
                    /*placeholder: "Select a company name/id Type",*/
                    /*allowClear: true*/
                });
            </script>
                        <script>
                            $("#<%= ddlStore.ClientID %>").select2({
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
                        <script>
                            $("#<%= txtponumber.ClientID %>").select2({
                                /*placeholder: "Select a company name/id Type",*/
                                /*allowClear: true*/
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

            <script type="text/javascript">
                $(function () {
                    $("[id*=GridDetail]").DataTable(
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
                function validateQtyAndCalculate(sender) {
                    var row = sender.parentNode.parentNode;
                    var invdcQty = parseFloat(row.querySelector("[id$='txtinvdcqty']").value) || 0;
                    var actualQty = parseFloat(row.querySelector("[id$='txtactqty']").value) || 0;
                    var rate = parseFloat(row.querySelector("[id$='txtrate']").value) || 0;

                    // Validate Invoice/DC Qty should not exceed Actual Qty
                    if (invdcQty > actualQty) {
                        alert("Invoice/DC Qty should not exceed Actual Qty.");
                        sender.value = ""; // Clear invalid input
                        return;
                    }

                    // Calculate the total amount only if both Actual Qty and Rate are entered
                    if (actualQty > 0 && rate > 0) {
                        var totalAmount = actualQty * rate;
                        row.querySelector("[id$='lblTotalAmount']").innerText = totalAmount.toFixed(2);
                    }
                }
            </script>



            <%--  <script>
                function printAllPDFs(pdfUrls) {
                    let index = 0;

                    function printNextPDF() {
                       
                        if (index < pdfUrls.length) {
                            let printWindow = window.open(pdfUrls[index], '_blank');
                            printWindow.onload = function () {
                                printWindow.print();
                                setTimeout(function () {
                                    printWindow.close();
                                    index++;
                                    printNextPDF(); // Move to the next PDF after closing the previous one
                                }, 20000); // Wait 2 seconds before printing the next
                            };
                        }
                    }

                    printNextPDF(); // Start printing the first PDF
                }
            </script>--%>

            <script>
                function printAllPDFs(pdfUrls) {
                    let index = 0;

                    function printNextPDF() {
                        if (index < pdfUrls.length) {
                            printJS({
                                printable: pdfUrls[index], // URL of the PDF
                                type: 'pdf',
                                showModal: false, // Hide print modal
                                onPrintDialogClose: function () {
                                    index++;
                                    printNextPDF(); // Move to the next PDF after printing
                                }
                            });
                        }
                    }

                    printNextPDF(); // Start printing the first PDF
                }
            </script>

            <script type="text/javascript">
                function cgrFmtDate(v) {
                    if (!v) return '';
                    var p = v.split('-');
                    return p.length === 3 ? p[2] + '-' + p[1] + '-' + p[0] : v;
                }
                function cgrVal(td) { return $.trim($(td).find('input').val() || ''); }

                function showConfirmGR() {
                    var $m = $('#confirmGRModal');
                    if ($m.length === 0) return;

                    var dcNo = $.trim($('#<%= txtdcinvoiceno.ClientID %>').val());
        var dcDate = $.trim($('#<%= txtinvdcdate.ClientID %>').val());

        $('#cgrSupplier').text($.trim($('#<%= compname.ClientID %>').text()));
        $('#cgrVehicle').text($.trim($('#<%= txtvechicleno.ClientID %>').val()));
        $('#cgrDcNo').text(dcNo);
        $('#cgrDcDate').text(cgrFmtDate(dcDate));
        $('#cgrPrice').text($.trim($('#<%= txtprice.ClientID %>').val()));

        // Items: read from the already-rendered "adddetails" grid
        var $body = $('#cgrItems').empty();
        var grand = '';
        var table = document.getElementById('<%= adddetails.ClientID %>');
        if (table) {
            var n = 0;
            for (var i = 0; i < table.rows.length; i++) {
                var r = table.rows[i];
                if ($(r).find('input').length === 0) continue;   // skips header and Grand Total footer
                var c = r.cells;
                n++;
                var $tr = $('<tr>');
                $.each([n, cgrVal(c[1]), cgrVal(c[2]), cgrVal(c[3]), cgrVal(c[4]),
                           cgrVal(c[5]), cgrVal(c[6]), cgrVal(c[7]), cgrVal(c[11])], function (_, v) {
                    $tr.append($('<td>').text(v));
                });
                $body.append($tr);
            }
            var last = table.rows[table.rows.length - 1];
            if (last && $(last).find('input').length === 0 && last.cells.length > 12) {
                grand = $.trim(last.cells[12].innerText);
            }
        }
        $('#cgrGrand').text(grand);

        // Store list copied from existing ddlStore
        var ddl = document.getElementById('<%= ddlStore.ClientID %>');
        var $s = $('#cgrStore').empty();
        if (ddl) {
            for (var k = 0; k < ddl.options.length; k++) {
                $s.append($('<option>').val(ddl.options[k].value).text(ddl.options[k].text));
            }
            $s.prop('selectedIndex', ddl.selectedIndex < 0 ? 0 : ddl.selectedIndex);
            $('#cgrStoreRow').show();
        }
        $('#cgrStoreErr').hide();

        // Warn (and block Save) if mandatory header fields are empty
        var warn = [];
        if (!dcNo) warn.push('DC/Invoice No is empty');
        if (!dcDate) warn.push('DC/Invoice Date is empty');
        if (warn.length) {
            $('#cgrWarn').text(warn.join(' | ') + ' - click Edit and fill it in.').show();
        } else {
            $('#cgrWarn').hide();
        }
        $('#cgrSave').prop('disabled', warn.length > 0);

        $m.appendTo('body');   // avoids theme stacking/z-index problems
        $m.modal('show');
    }

    $(document).on('click', '#cgrEdit', function () {
        $('#confirmGRModal').modal('hide');
        var b = document.getElementById('<%= btnEditPopup.ClientID %>');
        if (b) b.click();                 // server: removes rows from the last Add, nothing saved
    });

    $(document).on('click', '#cgrSave', function () {
        var ddl = document.getElementById('<%= ddlStore.ClientID %>');
        if (ddl) {
            var idx = $('#cgrStore')[0].selectedIndex;
            if (idx <= 0) { $('#cgrStoreErr').show(); return; }
            ddl.selectedIndex = idx;
            $(ddl).trigger('change');     // refresh select2 display
        }
        $('#confirmGRModal').modal('hide');
        var s = document.getElementById('<%= Save.ClientID %>');
        if (s) s.click();                 // runs your existing Save_Click
    });
            </script>
</asp:Content>

