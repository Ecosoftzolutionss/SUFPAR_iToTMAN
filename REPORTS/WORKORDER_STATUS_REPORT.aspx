<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="WORKORDER_STATUS_REPORT.aspx.cs" Inherits="IERP.WORKORDER_STATUS_REPORT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" 
        integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>

    <style>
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
    </style>

    <!-- TOP HEADER -->
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">WORK ORDER STATUS REPORT</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" 
                            id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">
                            Welcome 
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
                            <!-- Work Order NO Filter -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-5 col-form-label">Work Order NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" 
                                            ID="txtworkorderno" TabIndex="1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- LOG TYPE Filter -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-5 col-form-label">Process Type</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlProcess" runat="server" 
                                            CssClass="form-control select2" AppendDataBoundItems="true">
                                            <asp:ListItem Value="" Text="All Log Types"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <!-- From Date -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" 
                                            ID="txtFromDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- To Date -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" 
                                            ID="txtToDate" TextMode="Date" placeholder="To Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Buttons Row -->
                        <div class="row">
                            <div class="col-md-5" style="text-align:center">
                                <asp:Label runat="server" ID="lbalert" 
                                    Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" 
                                    CssClass="btn btn-primary SaveButton btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" 
                                    CssClass="btn btn-primary ClearButton btn1" OnClick="btnClear_Click" 
                                    UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Grid -->
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
                        DataKeyNames="LOG_ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header"
                        HeaderStyle-HorizontalAlign="Center"
                        ItemStyle-HorizontalAlign="Center"
                        EmptyDataText="No Records Found"
                        EmptyDataRowStyle-HorizontalAlign="Center"
                        EmptyDataRowStyle-ForeColor="Red"
                        EmptyDataRowStyle-Font-Bold="true"
                        EmptyDataRowStyle-Font-Size="16px">
                        <Columns>
                         <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center">
        <ItemTemplate>
            <%# Container.DataItemIndex + 1 %>
        </ItemTemplate>
    </asp:TemplateField>

    <asp:BoundField DataField="WO_NO" HeaderText="Work Order NO" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="PART_NO" HeaderText="Part NO" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
    

    <asp:BoundField DataField="WO_Date" HeaderText="WO Date" 
                    ItemStyle-HorizontalAlign="Center" 
                    DataFormatString="{0:dd-MM-yyyy HH:mm}" />

    <asp:BoundField DataField="WO_QTY" HeaderText="Work Order QTY" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="PRODUCED_QTY" HeaderText="Produced QTY" ItemStyle-HorizontalAlign="Center" />
                             <asp:BoundField DataField="OK_QTY" HeaderText="OK QTY" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="REJE_QTY" HeaderText="Rejected QTY" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="STATUS" HeaderText="Status" ItemStyle-HorizontalAlign="Center" Visible="false"/>
    <asp:BoundField DataField="USERSTAMP" HeaderText="User" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="Log_DateTime" HeaderText="Production Entry Date" 
                    ItemStyle-HorizontalAlign="Center" 
                    DataFormatString="{0:dd-MM-yyyy HH:mm}" />
    

    <asp:BoundField DataField="PROCESS" HeaderText="Process" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="MACHINE_NAME" HeaderText="Mchine/Line/stroke" ItemStyle-HorizontalAlign="Center" />
                        </Columns>

                        <EmptyDataTemplate>
                            <div style="text-align:center; padding:20px; font-size:16px; 
                                color:red; font-weight:bold;">
                                No Records Found
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            function initializeDataTable() {
                var table = $('#<%= GridDetail.ClientID %>');
                if ($.fn.DataTable.isDataTable(table)) {
                    table.DataTable().destroy();
                }
                table.DataTable({
                    dom: 'Bfrtip',
                    buttons: [
                        {
                            extend: 'excelHtml5',
                            title: 'Work Order Status Report'
                        }
                    ]
                });
            }

            initializeDataTable();

            // Re-init after postback
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm) {
                prm.add_endRequest(function () {
                    initializeDataTable();
                });
            }
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('.select2').select2({
                placeholder: "Select Process Type",
                allowClear: true,
                width: '100%'
            });

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                $('.select2').select2({
                    placeholder: "Select Process Type",
                    allowClear: true,
                    width: '100%'
                });
            });
        });
    </script>
</asp:Content>