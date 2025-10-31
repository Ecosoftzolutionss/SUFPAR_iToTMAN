<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NON_PO.aspx.cs" Inherits="IERP.NON_PO" %>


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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">NON PO GOODS RECEIPT</span>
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
                                        <asp:DropDownList ID="ddlcomid" AutoPostBack="True" runat="server" class="form-control js-states" TabIndex="1" AppendDataBoundItems="true" DataTextField="COMP_ID" DataValueField="ID" >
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
                                        <asp:DropDownList ID="ddlpart" AutoPostBack="True" runat="server" class="form-control js-states" TabIndex="1" AppendDataBoundItems="true" DataTextField="PART_ID" DataValueField="ID" >
                                            <asp:ListItem Value="0">Select Part No/Name</asp:ListItem>
                                        </asp:DropDownList>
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
                                    <label for="Description" class="col-sm-4 col-form-label required">DC/Inv QTY </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdcqty" TabIndex="3"></asp:TextBox>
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
                                    <label for="Description" class="col-sm-4 col-form-label required">SAP PO </label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtsappo" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                          <div class="col-lg-6" style="text-align: end;">
      <asp:Button ID="Add" runat="server" Text="Add" TabIndex="11" CssClass="btn btn-primary" OnClick="Add_Click"  />                              
                               <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="11" CssClass="btn btn-primary" OnClick="Clear_Click"  />
  </div>
                        <div class="col-lg-6">
                            <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                    </div>
                    </div>
                    <br />
                    <br />

                    <%--  //First Grid start//--%>
                    <div class="row" style="overflow: auto">
                        <asp:GridView ID="gvDetails" CssClass="mydatagrid " HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" ControlStyle-Width="10px" SortExpression="">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Part No" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PartNo") %>' Text='<%# Eval("PartNo") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Part Name" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PartName") %>' Text='<%# Eval("PartName") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="UOM" ControlStyle-Width="70px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtuom" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("UOM") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="HSNCODE" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txthsn" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("HSNCODE") %>' Text='<%# Eval("HSNCODE") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>                             
                                <asp:TemplateField HeaderText="Rate" ControlStyle-Width="90px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtrate" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("Rate") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Invoice/DC Quantity" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtindcqty" Enabled="false" BorderStyle="None" Text='<%# Eval("InvoiceQty") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actual Quantity" ControlStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtactualqty" Enabled="false" BorderStyle="None"  Text='<%# Eval("ActualQty") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>                                  
                                
                                <asp:TemplateField HeaderText="SGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtsgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("SGST") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtcgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("CGST") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IGST %" ControlStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtigst" BackColor="White" Enabled="false" BorderStyle="None" runat="server" Text='<%# Eval("IGST") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>
                    <br />
                  <%--  //First Grid End with add button //--%>

                    

                    
                </div>
            </div>
            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-md-3">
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
                                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      
                                        <asp:TemplateField HeaderText="PART NO" ControlStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtpart_no" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("PO_PART_NO") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PART NAME" ControlStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtpart_name" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PO_PART_NAME") %>' Text='<%# Eval("PO_PART_NAME") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ACTUAL QTY" ControlStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtact_qty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("ActualQty") %>' runat="server"></asp:TextBox>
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

        <div class="row">
            <div class="col-lg-3">
                <div class="form-group row">
                    <label for="Description" class="col-sm-4 col-form-label required">Store </label>
                    <asp:DropDownList ID="ddlStore" runat="server" class="form-control" TabIndex="5" DataTextField="STORE_NAME" AppendDataBoundItems="true" Width="155px">
                        <asp:ListItem Value="0">Select Store</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <asp:Button ID="Save" runat="server" Text="Save" TabIndex="11" CssClass="btn btn-primary" OnClick="btn_Save_Click" />
        </div>
        <br />
    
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
                                <asp:BoundField DataField="GE_DATE" HeaderText="GE DATE"  DataFormatString="{0:yyyy/MM/dd}"/>
                                <asp:BoundField DataField="GR_NO" HeaderText="GR NO" />
                                <asp:BoundField DataField="GR_DATE" HeaderText="GR DATE" DataFormatString="{0:yyyy/MM/dd}" />
                                <asp:BoundField DataField="COMPANY_ID" HeaderText="SUPPLIER NAME" />
                                <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE / DC NO" />
                                <asp:BoundField DataField="INV_DC_DATE" HeaderText="INVOICE / DC DATE" DataFormatString="{0:yyyy/MM/dd}" />
                                <asp:BoundField DataField="VEHICLE_NO" HeaderText="VEHICLE NO" />
                                <asp:BoundField DataField="NET_AMT" HeaderText="TOTAL AMOUNT" />
                                <asp:TemplateField HeaderText="ACTION" SortExpression="">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" OnCommand="Reprint_Command" CommandName="Print" CommandArgument='<%# Eval("GR_NO") %>' ToolTip="RePrint" Style="padding: 10px; color: green">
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
    <script type="text/javascript">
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
    </script>

</asp:Content>
