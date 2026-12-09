<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ACTUAL_AND_PLANNED.aspx.cs" Inherits="IERP.ACTUAL_AND_PLANNED" %>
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
    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text { animation: blink 1s infinite; }
        .required::after { content: "*"; color: red; margin-left: 2px; }
        .hidden-file-upload { display: none; }
        .custom-file-upload {
            display: inline-block;
            padding: 7px 20px;
            cursor: pointer;
            background-color: #4f52568f;
            color: white;
            border-radius: 4px;
            font-size: 14px;
            text-align: center;
        }
        .custom-file-upload:hover { background-color: #4f52568f; }
        input#MainContent_btnDownloadTemplate {
    background: #4f52568f;
    color: white;
}

        .dt-toolbar { display:flex; justify-content:space-between; align-items:center; margin-bottom:10px; flex-wrap:wrap; }
.dt-left { display:flex; align-items:center; gap:15px; }
.dt-len select { display:inline-block; width:70px; height:30px; margin:0 5px; }
.dt-search { display:inline-block; width:200px; margin-left:6px; }
.dt-footer { display:flex; justify-content:space-between; align-items:center; margin-top:10px; flex-wrap:wrap; }
.dt-pager { text-align:right; }
.dt-pager a { display:inline-block; padding:6px 12px; margin-left:4px; background:#ddd; color:#333;
              border-radius:2px; text-decoration:none; cursor:pointer; }
.dt-pager a:hover { background:#ccc; }
.dt-pager a.aspNetDisabled { color:#999; cursor:default; background:#e8e8e8; }
.dt-pager a.active { background:#aaa; color:#000; font-weight:600; }
/* Fixed-height scroll area (same as Stock Ledger) */
.grid-wrap {
    width: 100%;
    height: 430px;
    overflow-y: auto;
    overflow-x: hidden;
    position: relative;
    border: 1px solid #d9d9d9;
}

/* Make the table fill the full width */
.grid-wrap .mydatagrid {
    width: 100% !important;
    min-width: 100% !important;
    table-layout: fixed;
    border-collapse: separate;
    border-spacing: 0;
}

/* Header */
.grid-wrap .mydatagrid thead th {
    position: sticky;
    top: 0;
    z-index: 5;
    background: #005BAC;
    color: #fff;
    font-size: 12px;
    font-weight: 600;
    white-space: normal;
    padding: 8px 4px !important;
}

/* Cells */
.grid-wrap .mydatagrid th,
.grid-wrap .mydatagrid td {
    box-sizing: border-box;
    border: 1px solid #000;
    white-space: normal !important;
    overflow-wrap: anywhere;
    text-align: center;
    vertical-align: middle;
    padding: 7px 4px !important;
    font-size: 13px;
}

/* Column widths (8 columns = 100%) */
.grid-wrap .mydatagrid th:nth-child(1), .grid-wrap .mydatagrid td:nth-child(1) { width: 5%; }   /* S.NO */
.grid-wrap .mydatagrid th:nth-child(2), .grid-wrap .mydatagrid td:nth-child(2) { width: 28%; text-align: left; }  /* Customer */
.grid-wrap .mydatagrid th:nth-child(3), .grid-wrap .mydatagrid td:nth-child(3) { width: 17%; }  /* Part No */
.grid-wrap .mydatagrid th:nth-child(4), .grid-wrap .mydatagrid td:nth-child(4) { width: 9%; }   /* Quantity */
.grid-wrap .mydatagrid th:nth-child(5), .grid-wrap .mydatagrid td:nth-child(5) { width: 9%; }   /* PPC Plan */
.grid-wrap .mydatagrid th:nth-child(6), .grid-wrap .mydatagrid td:nth-child(6) { width: 10%; }  /* Revision Plan */
.grid-wrap .mydatagrid th:nth-child(7), .grid-wrap .mydatagrid td:nth-child(7) { width: 13%; }  /* Time Stamp */
.grid-wrap .mydatagrid th:nth-child(8), .grid-wrap .mydatagrid td:nth-child(8) { width: 9%; }   /* User Name */
.dt-pager a.ellipsis { background: none; }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
              <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PLAN UPDATE</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile">
                            Welcome <asp:Label ID="lbusername" runat="server" Text="Label" Style="color: #28a745"></asp:Label>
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
                                    <label for="Year" class="col-sm-4 col-form-label required">Year</label>
                                    <div class="col-sm-6">
                                        <asp:DropDownList ID="ddlYear" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Month" class="col-sm-4 col-form-label required">Month</label>
                                    <div class="col-sm-6">
                                        <asp:DropDownList ID="ddlMonth" runat="server" class="form-control">
                                            <asp:ListItem Value="0">Select Month</asp:ListItem>
                                            <asp:ListItem Value="1">January</asp:ListItem>
                                            <asp:ListItem Value="2">February</asp:ListItem>
                                            <asp:ListItem Value="3">March</asp:ListItem>
                                            <asp:ListItem Value="4">April</asp:ListItem>
                                            <asp:ListItem Value="5">May</asp:ListItem>
                                            <asp:ListItem Value="6">June</asp:ListItem>
                                            <asp:ListItem Value="7">July</asp:ListItem>
                                            <asp:ListItem Value="8">August</asp:ListItem>
                                            <asp:ListItem Value="9">September</asp:ListItem>
                                            <asp:ListItem Value="10">October</asp:ListItem>
                                            <asp:ListItem Value="11">November</asp:ListItem>
                                            <asp:ListItem Value="12">December</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <label for="StockUpdate" class="col-form-label required">Stock Update</label>
                                <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-upload" accept=".xlsx" />
                                <label class="custom-file-upload" for="<%= FileUpload1.ClientID %>">
                                    Choose File <i class="fa-solid fa-upload" style="margin-left:10px;"></i>
                                </label>
                                <span id="fileNameDisplay"></span>
                            </div>
                            <div class="col-lg-2">
                                <asp:Button runat="server" Text="Save" ID="Button1" CssClass="btn btn-primary" OnClick="Save_Click" />
                            </div>
                            <%--//eve--%>
                            <div class="col-lg-3">
    <asp:Button
        ID="btnDownloadTemplate"
        runat="server"
        Text="Download Excel Template"
        CssClass="btn SaveButton"
        OnClick="btnDownloadTemplate_Click" />
</div>
                            <%-- --%>
                        </div>
                        <div class="row">
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <asp:CheckBox ID="chkPPCPlan" runat="server" Text="PPC Plan Revision" CssClass="form-check" />
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12" style="text-align:center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size:20px" CssClass="blinking-text"></asp:Label>
                            </div>
                        </div>
                        <%--<asp:GridView ID="GridView1" runat="server" CssClass="mydatagrid MOT" AutoGenerateColumns="False">
                            <Columns>
                               <asp:TemplateField HeaderText="S.NO" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                <asp:BoundField DataField="CUSTOMER_NAME" HeaderText="Customer Name" />
                                <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                                <asp:BoundField DataField="QTY" HeaderText="Quantity" />
                                <asp:BoundField DataField="PPC_PLAN" HeaderText="PPC Plan" />
                                <asp:BoundField DataField="REVISION_PLAN" HeaderText="Revision Plan" />
                           <asp:TemplateField HeaderText="Time Stamp">
    <ItemTemplate>
        <%# Eval("TIMESTAMP") != DBNull.Value
            ? Convert.ToDateTime(Eval("TIMESTAMP")).ToString("dd-MMM-yyyy HH:mm:ss")
            : "" %>
    </ItemTemplate>
    <ItemStyle HorizontalAlign="Center" />
</asp:TemplateField>
                                <asp:BoundField DataField="USERNAME" HeaderText="User Name" />
                            </Columns>
                        </asp:GridView>--%>
                        <asp:UpdatePanel ID="upPlan" runat="server" UpdateMode="Conditional">
    <ContentTemplate>

        <div class="dt-toolbar">
            <div class="dt-left">
                <span class="dt-len">Show
                    <asp:DropDownList ID="ddlPageSize" runat="server" CssClass="form-control" AutoPostBack="true" autocomplete="off"
    OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">
                        <asp:ListItem Text="10" Value="10" />
                        <asp:ListItem Text="All" Value="0" />
                    </asp:DropDownList> entries
                </span>
            </div>
            <div>Search:
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control dt-search"
                    AutoPostBack="true" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
            </div>
        </div>
        <div class="grid-wrap">
        <asp:GridView ID="GridView1" runat="server" CssClass="mydatagrid MOT" AutoGenerateColumns="False"
            EmptyDataText="No Records Found" EmptyDataRowStyle-HorizontalAlign="Center">
            <Columns>
                <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%# (CurrentPage * PageSizeRows) + Container.DataItemIndex + 1 %>' CssClass="form-label"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="CUSTOMER_NAME" HeaderText="Customer Name" />
                <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                <asp:BoundField DataField="QTY" HeaderText="Quantity" />
                <asp:BoundField DataField="PPC_PLAN" HeaderText="PPC Plan" />
                <asp:BoundField DataField="REVISION_PLAN" HeaderText="Revision Plan" />
                <asp:TemplateField HeaderText="Time Stamp">
                    <ItemTemplate>
                        <%# Eval("TIMESTAMP") != DBNull.Value
                            ? Convert.ToDateTime(Eval("TIMESTAMP")).ToString("dd-MMM-yyyy HH:mm:ss")
                            : "" %>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:BoundField DataField="USERNAME" HeaderText="User Name" />
            </Columns>
        </asp:GridView>
            </div>
        <div class="dt-footer">
            <asp:Label ID="lblInfo" runat="server"></asp:Label>
            <asp:Repeater ID="rptPager" runat="server" OnItemCommand="rptPager_ItemCommand">
                <HeaderTemplate><div class="dt-pager"></HeaderTemplate>
                <ItemTemplate>
                    <asp:LinkButton runat="server" Text='<%# Eval("Text") %>'
                        CommandArgument='<%# Eval("Page") %>' Enabled='<%# Eval("Enabled") %>'
                        CssClass='<%# Eval("Css") %>' CausesValidation="false" />
                </ItemTemplate>
                <FooterTemplate></div></FooterTemplate>
            </asp:Repeater>
        </div>

    </ContentTemplate>
</asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.getElementById('<%= FileUpload1.ClientID %>').addEventListener('change', function () {
            var fileName = this.files.length > 0 ? this.files[0].name : "No file chosen";
            document.getElementById("fileNameDisplay").textContent = fileName;
        });
    </script>
                <script>
                    $("#<%= ddlMonth.ClientID %>").select2({
                        /*placeholder: "Select a company name/id Type",*/
                        /*allowClear: true*/
                    });
                </script>
                    <script>
                        $("#<%= ddlYear.ClientID %>").select2({
                            /*placeholder: "Select a company name/id Type",*/
                            /*allowClear: true*/
                        });
                    </script>
         <%--<script type="text/javascript">
             $(function () {
                 $("[id*=GridView1]").DataTable(
                     {
                         bLengthChange: true,
                         lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                         bFilter: true,
                         bSort: true,
                         bPaginate: true
                     });
             });
         </script>--%>
</asp:Content>