<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DC_REPORT.aspx.cs" Inherits="IERP.DC_REPORT" %>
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
    <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
            display: block;
        }
        .header {
            white-space: nowrap;
            overflow: hidden;
            text-align: center;
            padding: 5px;
            font-size: 14px;
        }
        .MOT th {
            background: #005BAC;
            color: white;
        }
        .btn-primary {
            background: #005BAC;
            color: white;
        }
        .btn-clear {
            background: #000;
            color: white;
        }
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important;
            overflow-y: auto;
        }
        table.dataTable thead th, table.dataTable thead td {
            padding: 10px 14px !important;
            border-bottom: 1px solid #111;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DELIVERY CHALLAN REPORT</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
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
                                    <label for="Description" class="col-sm-5 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
   

                                     <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Part No/Name</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select" TabIndex="2">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date" placeholder="From Date" TabIndex="3"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date" placeholder="To Date" TabIndex="4"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Part Type</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select" TabIndex="5">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn btn-primary btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-clear btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="DC_NO" HeaderText="DC NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DC_DATE" HeaderText="DC Date" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DC_TYPE" HeaderText="DC Type" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMPANY_ID" HeaderText="Company ID" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="QTY" HeaderText="DC QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="HSN_CODE" HeaderText="HSN Code" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="ASS_VALUE" HeaderText="Ass Value" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CGST_PER" HeaderText="CGST %" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SGST_PER" HeaderText="SGST %" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IGST_PER" HeaderText="IGST %" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CGST_RATE" HeaderText="CGST Rate" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SGST_RATE" HeaderText="SGST Rate" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IGST_RATE" HeaderText="IGST Rate" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="NET_AMT" HeaderText="Net Amt" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TYPE" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="VEHICLE_NO" HeaderText="Vehicle No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="REQUEST_PER" HeaderText="Request Person" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RESPONSE_PER" HeaderText="Response Person" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
        <asp:Label ID="lblcomid" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="lblcomname" runat="server" Visible="false"></asp:Label>
    </div>
        <script>
            $(document).ready(function () {
                $("#<%= ddlcomidname.ClientID %>").select2({
                placeholder: "Select company name(s)",
                allowClear: true
            });
        });
        </script>
        <script>
            $("#<%= ddlPartNoName.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
            <script>
                $("#<%= ddlparttype.ClientID %>").select2({
                    /*placeholder: "Select a company name/id Type",*/
                    /*allowClear: true*/
                });
            </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: function () {
                            var partno = $('#<%= ddlPartNoName.ClientID %>').val();
                            var fromDate = $('#<%= txtFromDate.ClientID %>').val();
                            var toDate = $('#<%= txtToDate.ClientID %>').val();
                            var partnoText = $('#<%= ddlPartNoName.ClientID %> option:selected').text();
                            var title = 'DC Report';
                            if (partno && partno.trim() !== '') {
                                title += ' - ' + partnoText;
                            }
                            if (fromDate && fromDate.trim() !== '') {
                                title += ' - ' + fromDate;
                            }
                            if (toDate && toDate.trim() !== '') {
                                title += ' - ' + toDate;
                            }
                            return title;
                        }
                    }
                ]
            });
        });
    </script>
</asp:Content>