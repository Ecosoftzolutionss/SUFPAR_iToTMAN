<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RM_SERVICE.aspx.cs" Inherits="IERP.PURCHASE.RM_SERVICE" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

   
        <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
<script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>    
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>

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
                                    <label for="Description" class="col-sm-4 col-form-label required">PO Number </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtPonumber" TabIndex="1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-1">
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="2" CssClass="btn btn-primary" OnClick="Search_Click" />
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Vehicle No</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control"  ID="txtVehicleno" TabIndex="3" onkeyup="validateVehicleNumber()" onblur="validateVehicleNumber()" Style="text-transform: uppercase;"></asp:TextBox>
                                        <span id="error-message" style="color: red; display: none;">Invalid Vehicle Number Format.</span>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdcno" TabIndex="4"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv Date </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtinvdcdate" TabIndex="5" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-5">
                            <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                    </div>
                    <br />
                    <br />

                    <%--  //First Grid start//--%>
                    <div class="row" style="overflow: auto">
                        <asp:GridView ID="gvDetails" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" DataKeyNames="INPART_NO">
                            <Columns>
                                <asp:TemplateField HeaderText="S.NO" ControlStyle-Width="10px" SortExpression="">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PO No" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpono" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_NO") %>' Text='<%# Eval("PO_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PR No" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtprno" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("PR_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DC No" ControlStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtdcno" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("DC_NO") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PART NO" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("INPART_NO") %>' Text='<%# Eval("INPART_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="UOM" ControlStyle-Width="70px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtuom" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("UOM") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HSN CODE" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txthsn" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("HSN_CODE") %>' Text='<%# Eval("HSN_CODE") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PO Qty" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("ISSUE_WT") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RATE" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtrate" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("RATE") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="INVOICE / DC QUANTITY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtindcqty" TextMode="Number" BorderStyle="Groove" AutoPostBack="true" OnTextChanged="txtindcqty_TextChanged"  onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ACTUAL QUANTITY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtactualqty" TextMode="Number" BorderStyle="Groove"  AutoPostBack="true" OnTextChanged="txtactualqty_TextChanged"  onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>                                                                                               
                                <asp:TemplateField HeaderText="INPUT QTY" ControlStyle-Width="120px">
                            <ItemTemplate>
                                   <asp:TextBox ID="txtinputqty" runat="server" TextMode="Number" BorderStyle="Groove" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                                 <asp:TemplateField HeaderText="INPUT QTY" ControlStyle-Width="120px">
     <ItemTemplate>
         <asp:TextBox ID="txtinputqtychange" runat="server" TextMode="Number" BorderStyle="None" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" ReadOnly="true"></asp:TextBox>
     </ItemTemplate>
 </asp:TemplateField>

                                <asp:TemplateField HeaderText="TROLLEY NO" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txttrolleyno" BorderStyle="Groove"  onkeypress="return isAlphanumeric(event);" min="1"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DEVIATION" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtdev" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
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

                                <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" OnCommand="trolley_Command" CommandName="Trolley" CommandArgument='<%# Eval("PO_NO") %>' ToolTip="Trolley" Style="padding: 10px; color: blue"><i class="fa fa-print"></i></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <br />
                    <div style="text-align: center;">
                        <asp:Button ID="Add" runat="server" Text="Add" TabIndex="11" CssClass="btn btn-primary" Visible="false" OnClick="Add_Click" />
                    </div>

                    <%--  //First Grid End with add button //--%>

                    <div class="row" style="overflow: auto">
                        <asp:GridView ID="gedetails" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowDeleting="gedetails_RowDeleting">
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
                                <asp:TemplateField HeaderText="PR NO" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtprno" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("PR_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DC NO" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtdcno" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("DC_NO") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PART NO" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("INPART_NO") %>' Text='<%# Eval("INPART_NO") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="UOM" ControlStyle-Width="70px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtuom" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("UOM") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="HSN CODE" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txthsn" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("HSN_CODE") %>' Text='<%# Eval("HSN_CODE") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PO QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("BAL_QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RATE" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtrate" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("RATE") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="INVOICE / DC QUANTITY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtindcqty" BorderStyle="None" Text='<%# Eval("InvoiceQty") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ACTUAL QUANTITY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtactualqty" BorderStyle="None" Text='<%# Eval("ActualQty") %>' ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                                                                                             <asp:TemplateField HeaderText="INPUT QTY" ControlStyle-Width="80px">
    <ItemTemplate>
        <asp:TextBox ID="txtinputqtys" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("INPUT_QTY") %>' runat="server"></asp:TextBox>
    </ItemTemplate>
</asp:TemplateField>       
                                
                                                                <asp:TemplateField HeaderText="INPUT QTY" ControlStyle-Width="80px">
    <ItemTemplate>
        <asp:TextBox ID="txtchangeinputqtys" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("CHANGEINPUT_QTY") %>' runat="server"></asp:TextBox>
    </ItemTemplate>
</asp:TemplateField>
                                <asp:TemplateField HeaderText="TROLLEY NO" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txttrolleyno" BorderStyle="None" Text='<%# Eval("TrolleyNo") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DEVIATION" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtdev" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("Deviation") %>'></asp:TextBox>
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
            </div>

            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row">

                            <div class="col-md-3" id="qualitySection" runat="server">
                                <div class="col-md-1">
                                    <br />
                                    <asp:CheckBox ID="quality" runat="server" />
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
                                        <asp:TemplateField HeaderText="PO NUMBER" ControlStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtpono" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_NO") %>' Text='<%# Eval("PO_NO") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PR NUMBER" ControlStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtprno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PR_NO") %>' Text='<%# Eval("PR_NO") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="DC/INVOICE NO" ControlStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtdcno" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("DC_NO") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PART NO" ControlStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("INPART_NO") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ACTUAL QTY" ControlStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtactqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("ActualQty") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="REJECTED QTY" ControlStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="txtrejqty" BorderStyle="Groove" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="REMARKS" ControlStyle-Width="250px">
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
        </div>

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
            <asp:Button ID="Save" runat="server" Text="Save" TabIndex="11" CssClass="btn btn-primary" OnClick="Save_Click" />
        </div>

        <br />

        <div class="row">
            <div class="col-lg-12">
                <div class="x_panel">
                    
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
                                <asp:BoundField DataField="COMPANY_ID" HeaderText="SUPPLIER NAME" />
                                <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE / DC NO" />
                                <asp:BoundField DataField="INV_DC_DATE" HeaderText="INVOICE / DC DATE" />
                                <asp:BoundField DataField="VEHICLE_NO" HeaderText="VEHICLE NO" />
                                <asp:BoundField DataField="NET_AMT" HeaderText="TOTAL AMOUNT" />

                                <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="Reprint" OnCommand="Reprint_Command" CommandArgument='<%# Eval("GR_NO") %>' ToolTip="RePrint" Style="padding: 10px; color: green"><i class="fa fa-print"></i></asp:LinkButton>

                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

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
        function validateVehicleNumber() {
            var vehicleNumber = document.getElementById('<%= txtVehicleno.ClientID %>').value;
            var pattern = /^[A-Za-z]{2}[ -]?[0-9]{1,2}(?: [A-Za-z])?(?:[ -]?[A-Za-z]*)?[ -]?[0-9]{4}$/;

            // If the value matches the pattern, hide the error message
            if (pattern.test(vehicleNumber)) {
                document.getElementById('error-message').style.display = 'none';
            } else {
                // If the value doesn't match the pattern, show the error message
                document.getElementById('error-message').style.display = 'inline';
            }
        }
    </script>

</asp:Content>
