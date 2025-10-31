<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CUSTOMERTRIPINVOICE.aspx.cs" Inherits="IERP.REPORTS.CUSTOMERTRIPINVOICE" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
            /* display: block;*/
        }

        .header {
            white-space: nowrap; /* Prevents wrapping */
            overflow: hidden; /* Hides overflow content */
            text-align: center;
            padding: 5px; /* Adjust padding for neatness */
            font-size: 14px; /* Appropriate font size */
        }
    </style>
    <style>
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important; /* Fixed height for the dropdown */
            overflow-y: auto; /* Enable scrolling */
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">INVOICE DAILY REPORT</span>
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
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
                                        <%--        <asp:DropDownList runat="server" class="form-control" ID="ddlcomidname" TabIndex="5" multiple="multiple">
</asp:DropDownList>--%>
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>

                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="DateTimeLocal" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Transport Name</label>
                                    <div class="col-sm-7">
                                        <%--                                      <asp:DropDownList runat="server" class="form-control" ID="ddlcomidname" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>--%>
                                        <asp:ListBox ID="ddltransname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>

                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="DateTimeLocal" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Vehicle No</label>
                                    <div class="col-sm-7">
                                        <%--<asp:DropDownList runat="server" class="form-control" ID="ddlvecNoName" placeholder="Select" TabIndex="5">
                                        </asp:DropDownList>--%>
                                        <asp:ListBox ID="ddlvecNoName" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--  Adding item names --%>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn btn-primary btn1" OnClick="Search_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" OnClick="Clear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="VEHICLE_NO" CssClass="mydatagrid"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="COMP_ID" HeaderText="COMP ID" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMP_NAME" HeaderText="COMPANY NAME" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="VEHICLE_NO" HeaderText="VEHICLE NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TRANS_NAME" HeaderText="TRANSPORT NAME" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="INVOICE_ID" HeaderText="INVOICE NO" ItemStyle-HorizontalAlign="Center" />
                           <%-- <asp:TemplateField HeaderText="INVOICE">
                                <ItemTemplate>
                                    <%# Eval("INVOICE_ID") != null && Eval("INVOICE_ID").ToString() != "0" ? Eval("INVOICE_ID").ToString() : "" %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>
                            <asp:BoundField DataField="TIME_STAMP" HeaderText="DATE" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:dd-MM-yyyy}" />
                            <asp:BoundField DataField="TIME_STAMP" HeaderText="TIME" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:HH:mm:ss}" />

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <%--        <script>
            $("#<%= ddlcomidname.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>--%>
    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
                placeholder: "Select Company name(s)",
                allowClear: true
            });
        });
    </script>

    <script>
        $(document).ready(function () {
            $("#<%= ddltransname.ClientID %>").select2({
                placeholder: "Select Transport name(s)",
                allowClear: true
            });
        });
    </script>

    <script>
        $(document).ready(function () {
            $("#<%= ddlvecNoName.ClientID %>").select2({
                placeholder: "Select Vehicle No(s)",
                allowClear: true
            });
        });
    </script>
    <%-- <script>
        $("#<%= ddlvecNoName.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>--%>


   <%-- <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Invoice Report'
                    }
                ]
            });
        });
    </script>--%>

    <script type="text/javascript">
        $(document).ready(function () {
            var now = new Date();
            var dateTimeString = now.toLocaleString('en-GB', {
                day: '2-digit',
                month: '2-digit',
                year: 'numeric',
                hour: '2-digit',
                minute: '2-digit'
                
            }).replace(/[/,]/g, '-').replace(/:/g, '-');

            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'DailyInvoiceReport_' + dateTimeString
                    }
                ]
            });
        });
    </script>
</asp:Content>
