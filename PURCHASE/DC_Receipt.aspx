<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DC_Receipt.aspx.cs" Inherits="IERP.PURCHASE.DC_Receipt" %>


<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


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
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DC RM RETURN</span>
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
<%--                                                        <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="ddlcomidname" class="col-sm-5 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
<asp:DropDownList ID="ddlcomidname" runat="server" CssClass="form-control" AutoPostBack="true"
    OnSelectedIndexChanged="ddlcomidname_SelectedIndexChanged" TabIndex="1">
</asp:DropDownList>

                                    </div>
                                </div>
                            </div>--%>
                                                        <div class="col-lg-3">
    <div class="form-group row">
        <label for="Description" class="col-sm-3 col-form-label required">DC</label>
        <div class="col-sm-8">
            <asp:DropDownList runat="server" class="form-control" ID="DC" AutoPostBack="true" OnSelectedIndexChanged="DC_SelectedIndexChanged">
                <asp:ListItem Value="Select DC">Select DC</asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>
</div>
<%--                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">PO Number </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtponumber" TabIndex="1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>--%>

<%--                            <div class="col-lg-1">
                                <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnsearch_Click" TabIndex="5" />
                            </div>--%>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Vehicle No</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtvechicleno" TabIndex="2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdcinvoiceno" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv Date </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtinvdcdate" TabIndex="4" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
<%--                                                                                    <div class="col-lg-3">
    <div class="form-group row">
        <label for="txtponumber" class="col-sm-5 col-form-label">PO NO</label>
        <div class="col-sm-7">
<asp:DropDownList ID="txtponumber" runat="server" CssClass="form-control" TabIndex="1"
    AutoPostBack="true" OnSelectedIndexChanged="txtponumber_SelectedIndexChanged">
</asp:DropDownList>

        </div>
    </div>
</div>--%>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">Part Number/Name</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name" AutoPostBack="true" OnSelectedIndexChanged="ddlPartno_name_SelectedIndexChanged">
                                            <asp:ListItem Value="Select partno">Select PartNo</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
<%--                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">Part Number/Name</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList runat="server" class="form-control" ID="DropDownList1" AutoPostBack="true" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                                            <asp:ListItem Value="Select partno">Select PartNo</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>--%>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    Company Name :
                                    <asp:Label ID="compname" runat="server" Text="" Style="font-size: 16px; color: #007bff;"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />

                        <div class="col-lg-9">
                            <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                    </div>
                    <br />
                    <br />

                    <div class="row" style="overflow: auto">
                        <%--<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="mydatagrid" HeaderStyle-CssClass="header" OnRowDataBound="GridView1_RowDataBound" DataKeyNames="PART_NO">--%>
                            
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="mydatagrid" HeaderStyle-CssClass="header" OnRowDataBound="GridView1_RowDataBound" DataKeyNames="INPART_NO">
                     
                            
                            
                            <Columns>
                                        <asp:BoundField DataField="DC_NO" HeaderText="DC NO" ReadOnly="True" />
                                <asp:BoundField DataField="INPART_NO" HeaderText="DC INPART NO" ReadOnly="True" />
                                <asp:BoundField DataField="INPARTNAME" HeaderText="INPART NAME" ReadOnly="True" />

                                <asp:TemplateField HeaderText="DC QTY" SortExpression="PO_QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPOQty" runat="server" BorderStyle="None" Text='<%# Eval("DELIVERED_QTY") %>' ReadOnly="True"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="DC QTYLGS" SortExpression="PO_BALQTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtBalQty" runat="server" BorderStyle="None" Text='<%# Eval("BAL_QTY") %>' ReadOnly="True"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%--<asp:BoundField DataField="PO_RATE" HeaderText="Rate" ReadOnly="True" />--%>
                                <asp:TemplateField HeaderText="Rate" SortExpression="PO_RATE" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPoRate" runat="server" BorderStyle="None" Text='<%# Eval("RATE") %>' ReadOnly="True"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="INV/DC QTY (NOS)" ControlStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtinvdcqty" runat="server" BorderStyle="Groove" AutoPostBack="true" OnTextChanged="txtinvdcqty_TextChanged" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="INV/DC QTY (KGS)" ControlStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtactqty" runat="server" BorderStyle="Groove" AutoPostBack="true" OnTextChanged="txtactqty_TextChanged" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Theoretical QTY(NOS)" ControlStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtinputqty" runat="server" BorderStyle="None" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" ReadOnly="true"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Theoretical QTY(KGS)" ControlStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtinputqtychange" runat="server" BorderStyle="None" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" ReadOnly="true"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="BATCH NO">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtbatchno" runat="server" CssClass="form-control"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="SGST_PER" HeaderText="SGST %" ReadOnly="True" />

                                <asp:BoundField DataField="CGST_PER" HeaderText="CGST %" ReadOnly="True" />

                                <asp:BoundField DataField="IGST_PER" HeaderText="IGST %" ReadOnly="True" />
  <asp:BoundField DataField="PO_NO" HeaderText="PO NO" ReadOnly="True" />
                            </Columns>
                        </asp:GridView>

                    </div>
                    <br />

                    <%--  Adding item names --%>
                    <div style="text-align: center;">

                        <asp:Button runat="server" Text="Add" ID="Add" class="btn btn-primary btn1" Visible="false" TabIndex="13" OnClick="Add_Click" />
                        <asp:Button ID="clear" runat="server" Text="Clear" Visible="false" TabIndex="9" CssClass="btn btn-primary btn1" UseSubmitBehavior="false" OnClick="Clear_Click"/>

                    </div>
                   
                    <div class="row" style="overflow: auto">
                        <asp:GridView ID="adddetails" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowDeleting="adddetails_RowDeleting">
                            <Columns>
                                <asp:TemplateField HeaderText="S.NO" ControlStyle-Width="10px" SortExpression="">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DC NO" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpono" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PONO") %>' Text='<%# Eval("PONO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DC PART NO" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NO") %>' Text='<%# Eval("PART_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DC PART NAME" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtponame" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField HeaderText="DC PART NO" ControlStyle-Width="90px" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtdcpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("INPART_NO") %>' Text='<%# Eval("INPART_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PART NO" ControlStyle-Width="90px" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtoppartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("INPARTNO") %>' Text='<%# Eval("INPARTNO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                           <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtoppartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("INPARTNAME") %>' Text='<%# Eval("INPARTNAME") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpoqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("DELIVERED_QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="BAL QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpobalqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("BAL_QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="RATE" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtrate" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("RATE") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="INV/DC QTY(NO)" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtindcqty" BorderStyle="None" Text='<%# Eval("INV_DC_QTY") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="INV/DC QTY(KG)" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtactualqty" BorderStyle="None" Text='<%# Eval("ACTUAL_QTY") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Theoretical QTY(NOS)" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtinputqtys" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("INPUT_QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Theoretical QTY(KGS)" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtchangeinputqtys" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("CHANGEINPUT_QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="BATCH NO" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtbatchno" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("BATCH NO") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtsgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("SGST_PER") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtcgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("CGST_PER") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtigst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("IGST_PER") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="TOTAL AMOUNT" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txttotalamt" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("TOTAL_AMOUNT") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="PO QTY" ControlStyle-Width="50px">
     <ItemTemplate>
         <asp:TextBox ID="txtpoqtys" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("QTY") %>'></asp:TextBox>
     </ItemTemplate>
 </asp:TemplateField>
                                 <asp:TemplateField HeaderText="TOTAL BAL QTY " ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txttotalbalqty" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("TOTBALQTY") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="TOTAL PO  BAL QTY " ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txttotbalqty" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("TOTPOBALQTY") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                                                 <asp:TemplateField HeaderText="DC PO NO" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txttttdcpo" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("DCPONOO") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
<asp:TemplateField HeaderText="DC NO" ControlStyle-Width="50px" Visible ="false">
    <ItemTemplate>
        <asp:TextBox ID="txttttdc" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("DCNOO") %>'></asp:TextBox>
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
                <div class="col-md-12">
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
                                    <asp:GridView ID="Qtycheck" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid ">
                                        <Columns>
                                            <asp:TemplateField HeaderText="S.NO" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DC NUMBER" ControlStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtpono" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PONO") %>' Text='<%# Eval("PONO") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="DC PART NO" ControlStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("INPARTNO") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("INPARTNAME") %>' Text='<%# Eval("INPARTNAME") %>' runat="server"></asp:TextBox>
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

                                         <asp:TemplateField HeaderText="DC PO NO" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txttttdcpo" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("DCPONOO") %>'></asp:TextBox>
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
                    <asp:GridView ID="Grid_View" runat="server" AutoGenerateColumns="false" DataKeyNames="PART_NAME"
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
                    <asp:Button ID="Save" runat="server" Text="Save" TabIndex="10" CssClass="btn btn-primary" OnClick="Save_Click" />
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
                            <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid ">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.NO" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="GE_NO" HeaderText="GE NO" />
                                    <asp:BoundField DataField="GE_DATE" HeaderText="GE DATE" />
                                    <asp:BoundField DataField="GR_NO" HeaderText="GR NO" />
                                    <asp:BoundField DataField="GR_DATE" HeaderText="GR DATE" />
                                    <asp:BoundField DataField="COMPANY_ID" HeaderText="SUPPLIER ID" />
                                    <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE / DC NO" />
                                    <asp:BoundField DataField="INV_DC_DATE" HeaderText="INVOICE / DC DATE" />
                                    <asp:BoundField DataField="VEHICLE_NO" HeaderText="VEHICLE NO" />
                                    <asp:BoundField DataField="NET_AMT" HeaderText="TOTAL AMOUNT" />
                                    <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="Reprint" OnCommand="Reprint_Command" CommandArgument='<%# Eval("GR_NO") %>' ToolTip="RePrint" Style="padding: 10px; color: Green"><i class="fa fa-print"></i></asp:LinkButton>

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
                            <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                        </div>
                    </div>
                </div>
            </div>

            <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>


<%--                        <script>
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
                        </script>--%>
            <script>
                $("#<%= ddlPartno_name.ClientID %>").select2({
                    /*placeholder: "Select a company name/id Type",*/
                    /*allowClear: true*/
                });
            </script>
            <script>
                $("#<%= DC.ClientID %>").select2({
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
</asp:Content>
