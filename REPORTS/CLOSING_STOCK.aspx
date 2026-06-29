<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CLOSING_STOCK.aspx.cs" Inherits="IERP.CLOSING_STOCK" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">

    <!-- CSS / JS (same as STOCK_LEDGER_REPORT) -->
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>

    <style>
        .MOT th { background:#005BAC; color:white; }
        .SaveButton  { background:#005BAC; color:white; }
        .ClearButton { background:#000;    color:white; }
    </style>

    <!-- Header -->
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle"><a id="menu_toggle"><i class="fa fa-bars"></i></a></div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align:center">
                    <span style="font-size:20px;font-weight:600;">CLOSING STOCK REPORT</span>
                    <li class="nav-item dropdown open" style="padding-left:15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown"
                           data-toggle="dropdown" aria-expanded="false">
                            Welcome <asp:Label ID="lbusername" runat="server" Style="color:#28a745"></asp:Label>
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
                        <div class="row"><br />

                            <!-- Part No / Name -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Part No/Name</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlPartNoName" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <!-- Part Type -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-3 col-form-label">Part Type</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlparttype" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <!-- From Date -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- To Date -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                        </div>

                        <div class="row">
                            <div class="col-md-5" style="text-align:center">
                                <asp:Label ID="lbalert" runat="server" Style="font-size:20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:Button ID="Search" runat="server" Text="Search" CssClass="btn SaveButton btn1"
                                            OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" CssClass="btn ClearButton btn1"
                                            OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Grid -->
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
                                  CssClass="mydatagrid MOT"
                                  HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center"
                                  ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:BoundField DataField="PART_NO"          HeaderText="Part No" />
                            <asp:BoundField DataField="PART_NAME"        HeaderText="Part Name" />
                            <asp:BoundField DataField="TYPE"             HeaderText="Part Type" />
                            <asp:BoundField DataField="OPENING_STOCK_QTY" HeaderText="Opening Stock" />
                            <asp:BoundField DataField="CLOSING_QTY"       HeaderText="Closing Stock" />
<asp:TemplateField HeaderText="Timestamp">
    <ItemTemplate>
        <%# Convert.ToDateTime(Eval("TIMESTAMP")).ToString("dd-MMM-yyyy HH:mm") %>
    </ItemTemplate>
</asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <!-- Select2 init -->
    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2();
        $("#<%= ddlparttype.ClientID %>").select2();
    </script>

    <!-- DataTables + Export -->
    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [{ extend: 'excelHtml5', title: 'Closing Stock Report' }]
            });
        });
    </script>

</asp:Content>
