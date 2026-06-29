<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="GRN_INVOICE_DATA.aspx.cs" Inherits="IERP.REPORTS.GRN_INVOICE_DATA" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Scripts & Styles (cleaned duplicates) -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />

    <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
            display: block;
        }
        .header {
            white-space: nowrap;
            text-align: center;
            padding: 5px;
            font-size: 14px;
        }
        .MOT th {
            background: #005BAC;
            color: white;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
        }
        .ClearButton {
            background: #000;
            color: white;
        }
        .blinking-text {
            animation: blink 1s infinite;
        }
        @keyframes blink {
            50% { opacity: 0; }
        }
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important;
            overflow-y: auto;
        }
        .btn-sm {
            font-size: 0.85rem;
            padding: 4px 8px;
        }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; font-weight: 600;">GOODS RECEIPT INVOICE REPORT</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">
                            Welcome <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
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
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-3 col-form-label">Supplier Name</label>
                                    <div class="col-sm-7">
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
                                    </div>
                                </div>
                                </div>
                                 <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-3 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-3 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row mt-3" style="    display: flex;
    justify-content: center;">

                       
                                <asp:Button ID="Search" runat="server" Text="Search" CssClass="btn SaveButton btn1 mx-2" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" CssClass="btn ClearButton btn1 mx-2" OnClick="btnClear_Click" />
                  
                        </div>
                                                    <div class="col-md-5 text-center">
                                <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text text-danger"></asp:Label>
                            </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="GR_NO"
                        CssClass="mydatagrid MOT table table-bordered"
                        HeaderStyle-CssClass="header"
                        HeaderStyle-HorizontalAlign="Center"
                        ItemStyle-HorizontalAlign="Center"
                        OnRowCommand="GridDetail_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                <ItemStyle Width="50px" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="GR_NO" HeaderText="GR NO" />
                            <asp:TemplateField HeaderText="GR Date">
                                <ItemTemplate><%# Eval("GR_DATE", "{0:dd-MM-yyyy}") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="COMPANY_ID" HeaderText="Supplier ID" />
                            <asp:BoundField DataField="COMPANY_NAME" HeaderText="Supplier Name" />
                                <asp:BoundField DataField="GST_NO" HeaderText="GST Number" />
                            <asp:BoundField DataField="PO_NO" HeaderText="PO Number" />
                            <asp:BoundField DataField="INV_DC_NO" HeaderText="Invoice No" />
                            <asp:TemplateField HeaderText="Invoice Date">
                                <ItemTemplate>
                                    <%# Eval("INV_DC_DATE") != DBNull.Value ? Convert.ToDateTime(Eval("INV_DC_DATE")).ToString("dd-MM-yyyy") : "" %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="VEHICLE_NO" HeaderText="Vehicle No" />
                            <asp:BoundField DataField="CGST_AMT" HeaderText="CGST Amt" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="SGST_AMT" HeaderText="SGST Amt" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="IGST_AMT" HeaderText="IGST Amt" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="TAX_AMT" HeaderText="Tax Amt" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="TOTAL_AMT" HeaderText="Total Amt" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="NET_AMT" HeaderText="Net Amt" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="ATTR1" HeaderText="Price Charges" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />

                            <asp:TemplateField HeaderText="Invoice / DC PDF">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDownload" runat="server"
                                        Text="Download PDF"
                                        CommandName="DownloadPDF"
                                        CommandArgument='<%# Eval("GR_NO") %>'
                                      />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="140px" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
                placeholder: "Select Supplier name(s)",
                allowClear: true
            });

            var tableId = '#<%= GridDetail.ClientID %>';
            if (!$.fn.DataTable.isDataTable(tableId)) {
                $(tableId).DataTable({
                    dom: 'Bfrtip',
                    buttons: [{
                        extend: 'excelHtml5',
                        title: function () {
                            var from = $('#<%= txtFromDate.ClientID %>').val();
                            var to = $('#<%= txtToDate.ClientID %>').val();
                            var title = 'GRN Report';
                            if (from) title += ' - ' + from;
                            if (to) title += ' - ' + to;
                            return title;
                        }
                    }]
                });
            }
        });
    </script>

</asp:Content>