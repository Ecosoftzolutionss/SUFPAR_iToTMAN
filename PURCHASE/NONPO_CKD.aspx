<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NONPO_CKD.aspx.cs" Inherits="IERP.PURCHASE.NONPO_CKD" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">NON PO CKD GR</span>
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
        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row">
                            <br />
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Company </label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList ID="ddlcomid" runat="server" class="form-control js-states" TabIndex="1" AppendDataBoundItems="true" DataTextField="COMP_ID" DataValueField="ID">
                                            <asp:ListItem Value="0">Select Company Id/Name</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Vehicle No</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtVehicleno" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>


                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdcno" TabIndex="2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv Date </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtinvdcdate" TabIndex="3" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <br />
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Part No </label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList ID="ddlpart" AutoPostBack="True" OnSelectedIndexChanged="ddlpart_SelectedIndexChanged" runat="server" class="form-control js-states" TabIndex="1" AppendDataBoundItems="true" DataTextField="PART_ID" DataValueField="ID">
                                            <asp:ListItem Value="0">Select Part No/Name</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv QTY </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdcqty" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Actual Qty </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtactqty" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Price </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtprice" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>


                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label ">Batch No </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtbatchno" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label required">Tax Type </label>
                                            <asp:DropDownList ID="ddltax" runat="server" class="form-control" TabIndex="4" AppendDataBoundItems="true" AutoPostBack="true" DataTextField="TAX_TYPE" DataValueField="ID" Width="170px">
                                                <asp:ListItem Value="0">Select Tax Type</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label ">SAP PO </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtsappo" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="container" style="BACKGROUND-COLOR: aliceblue;PADDING: 20PX;BORDER-RADIUS: 20PX;">
                            <%-- <button class="accordion" type="button">Terms & Condition</button>--%>
                            <div class="panel">
                                <div class="row">
                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">Exchange Value </label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="32" ID="txtbasicinr" Text="0"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">Freight Charges</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="36" ID="txtfrecharges" Text="0"></asp:TextBox>
                                            </div>
                                        </div>


                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">EX-Works/Landing Charges</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="33" ID="txtlandcharges" Text="0"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Insurance</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="37" ID="txtinsurance" Text="0"></asp:TextBox>
                                            </div>
                                        </div>



                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">BCD(Basic Custom Duty)</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="34" ID="txtbcd" Text="0"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">SWS</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="38" ID="txtsws" Text="0"></asp:TextBox>
                                            </div>
                                        </div>



                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">IGST</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="35" ID="txtigst" Text="0"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Clearance</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="39" ID="txtclearance" Text="0"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                          <br />
                        <div class="row">
                            <div class="col-lg-6" style="text-align: end;">
                                <asp:Button ID="Add" runat="server" Text="Add" TabIndex="11" CssClass="btn btn-primary" OnClick="Add_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="11" CssClass="btn btn-primary" OnClick="Clear_Click" />
                            </div>
                            <div class="col-lg-6">
                                <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />




                    <%--  //First Grid End with add button //--%>

                    <div style="text-align: center;">
                        <asp:Button runat="server" Text="Add" ID="Button1" class="btn btn-primary btn1" Visible="false" TabIndex="13" OnClick="Add_Click" />
                    </div>
                    <div class="row" style="overflow: auto">
                        <asp:GridView ID="adddetails" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" OnRowDeleting="adddetails_RowDeleting">
                            <Columns>
                                <asp:TemplateField HeaderText="S.NO" ControlStyle-Width="10px" SortExpression="">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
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
                                <asp:TemplateField HeaderText="Actual QTY" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtactualqty" BorderStyle="None" Text='<%# Eval("ACTUAL_QTY") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%-- // CKD START --%>


                                <asp:TemplateField HeaderText="Batch" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtbatch" BorderStyle="None" Text='<%# Eval("Batch") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Exchange value" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtexcry" BorderStyle="None" Text='<%# Eval("excry") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Freight Charges" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtfreight" BorderStyle="None" Text='<%# Eval("Freightper") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Freight Charges Amt" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtxtfreightamt" BorderStyle="None" Text='<%# Eval("Freightamt") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Landing Charges" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtlanding" BorderStyle="None" Text='<%# Eval("Landingper") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Landing Charges Amt" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtlandingamt" BorderStyle="None" Text='<%# Eval("Landingamt") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Insurance" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtinsurance" BorderStyle="None" Text='<%# Eval("Insuranceper") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Insurance Amt" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtinsuranceamt" BorderStyle="None" Text='<%# Eval("Insuranceamt") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="BCD" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtbcd" BorderStyle="None" Text='<%# Eval("BCDper") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="BCD Amt" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtbcdamt" BorderStyle="None" Text='<%# Eval("BCDamt") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="SWS" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtsws" BorderStyle="None" Text='<%# Eval("SWSper") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SWS" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtswsamt" BorderStyle="None" Text='<%# Eval("SWSamt") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="IGST" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtigst" BorderStyle="None" Text='<%# Eval("IGSTper") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IGST Amt" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtigstamt" BorderStyle="None" Text='<%# Eval("IGSTamt") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Clearance" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtclearance" BorderStyle="None" Text='<%# Eval("Clearanceper") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Clearance Amt" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtclearanceamt" BorderStyle="None" Text='<%# Eval("Clearanceamt") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Cost" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txttotcost" BorderStyle="None" Text='<%# Eval("totcost") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%--    CKD END--%>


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
            
                <br />  <br />

            <div class="row" id="StoreSection" runat="server">
                <div class="col-lg-3">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-4 col-form-label required">Store </label>
                        <asp:DropDownList ID="ddlStore" runat="server" class="form-control" TabIndex="5" DataTextField="STORE_NAME" AppendDataBoundItems="true" Width="155px">
                            <asp:ListItem Value="0">Select Store</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <br />
                <asp:Button ID="Save" runat="server" Text="Save" TabIndex="11" CssClass="btn btn-primary" OnClick="Save_Click" />
            </div>
                  <br />
                </div>
            <br />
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

                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid ">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="GE_NO" HeaderText="GE NO" />
                            <asp:BoundField DataField="GE_DATE" HeaderText="GE DATE" DataFormatString="{0:yyyy/MM/dd}" />
                            <asp:BoundField DataField="GR_NO" HeaderText="GR NO" />
                            <asp:BoundField DataField="GR_DATE" HeaderText="GR DATE" DataFormatString="{0:yyyy/MM/dd}" />
                            <asp:BoundField DataField="COMPANY_ID" HeaderText="SUPPLIER NAME" />
                            <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE / DC NO" />
                            <asp:BoundField DataField="INV_DC_DATE" HeaderText="INVOICE / DC DATE" DataFormatString="{0:yyyy/MM/dd}" />
                            <asp:BoundField DataField="VEHICLE_NO" HeaderText="VEHICLE NO" />
                            <asp:BoundField DataField="NET_AMT" HeaderText="TOTAL AMOUNT" />
                            <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" OnCommand="REPRINT_Command" CommandName="Print" CommandArgument='<%# Eval("GR_NO") %>' ToolTip="RePrint" Style="padding: 10px; color: green">
                                            <i class="fa fa-print"></i></asp:LinkButton>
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
                    <%--<asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>--%>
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


    <script>
        $("#<%= ddlcomid.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

    <script>
        $("#<%= ddlpart.ClientID %>").select2({
            /*placeholder: "Select a po Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddlStore.ClientID %>").select2({
            /*placeholder: "Select a po Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddltax.ClientID %>").select2({
            /*placeholder: "Select a po Type",*/
            /*allowClear: true*/
        });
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
    <%-- <script type="text/javascript">
        window.onload = function () {
            const txtdcqty = document.getElementById('<%= txtdcqty.ClientID %>');
        const txtactqty = document.getElementById('<%= txtactqty.ClientID %>');

            txtdcqty.addEventListener('input', validateQuantities);

            function validateQuantities() {
                const dcQty = parseFloat(txtdcqty.value) || 0;
                const actualQty = parseFloat(txtactqty.value) || 0;

                if (dcQty > actualQty) {
                    alert('DC/Inv Qty should not exceed Actual Qty.');
                    txtdcqty.value = ''; // Clear the input if validation fails
                    txtdcqty.focus(); // Focus the input for correction
                }
            }
        };
    </script>--%>
</asp:Content>
