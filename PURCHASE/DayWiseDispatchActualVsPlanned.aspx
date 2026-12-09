<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DayWiseDispatchActualVsPlanned.aspx.cs" Inherits="IERP.DayWiseDispatchActualVsPlanned" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">


    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
    <link rel="stylesheet" href="https://cdn.datatables.net/buttons/2.4.2/css/buttons.dataTables.min.css"/>
<script src="https://cdn.datatables.net/buttons/2.4.2/js/dataTables.buttons.min.js"></script>
<script src="https://cdn.datatables.net/buttons/2.4.2/js/buttons.html5.min.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.18.5/xlsx.full.min.js"></script>
    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text { animation: blink 1s infinite; }
        .required::after { content: "*"; color: red; margin-left: 2px; }
/*        .mydatagrid th, .mydatagrid td { text-align: center; vertical-align: middle; }*/
    </style>
    <style>
    #GridView1 th {
        white-space: normal !important;
        text-align: center;
        line-height: 15px;
    }
</style>
        <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
            display: block;
        }

        .header {
            white-space: nowrap; /* Prevents wrapping */
            overflow: hidden; /* Hides overflow content */
            text-align: center;
            padding: 5px; /* Adjust padding for neatness */
            font-size: 14px; /* Appropriate font size */
        }
    </style>
<style type="text/css">
    .split-cell {
        position: relative;
        width: 60px;
        height: 40px;
    }



    .planned {
        position: absolute;
        top: 2px;
        left: 2px;
        color: white; /* White text for visibility on blue background */
        font-size: 12px;
        z-index: 2;
    }

    .actual {
        position: absolute;
        bottom: 2px;
        right: 2px;
        font-size: 12px;
        z-index: 2;
    }

    .cell-green {
        background: linear-gradient(to bottom right, #4682B4 50%, #90EE90 50%); /* Blue top, Green bottom if Planned >= Actual */
    }

    .cell-red {
        background: linear-gradient(to bottom right, #4682B4 50%, #FF6347 50%); /* Blue top, Red bottom if Planned < Actual */
    }

    .actual-green {
        color: white; /* Green text for Actual when Planned >= Actual */
    }

    .actual-red {
        color: white; /* Red text for Actual when Planned < Actual */
    }

    .dt-toolbar { display:flex; justify-content:space-between; align-items:center; margin:10px 0; flex-wrap:wrap; }
.dt-left { display:flex; align-items:center; gap:15px; }
.dt-len select { display:inline-block; width:70px; height:30px; margin:0 5px; }
.dt-search { display:inline-block; width:200px; margin-left:6px; }
.dt-footer { display:flex; justify-content:space-between; align-items:center; margin-top:10px; flex-wrap:wrap; }
.dt-pager { text-align:right; }
.dt-pager a { display:inline-block; padding:6px 12px; margin-left:4px; background:#ddd; color:#333;
              border-radius:2px; text-decoration:none; cursor:pointer; }
.dt-pager a:hover { background:#ccc; }
.dt-pager a.aspNetDisabled { color:#999; cursor:default; background:#e8e8e8; }
.dt-pager a.ellipsis { background:none; }
.dt-pager a.active { background:#aaa; color:#000; font-weight:600; }
.grid-x { width:100%; overflow-x:auto; }
</style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DAY WISE DISPATCH ACTUAL VS PLANNED</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile">
                            Welcome <asp:Label ID="lbusername" runat="server" Style="color: #28a745"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

      <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="right_col" role="main">
        <div class="x_panel">
            <div class="x_content">

                <div class="row">
                    <div class="col-lg-2">
                        <label class="required">Year</label>
                        <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>

                    <div class="col-lg-2">
                        <label class="required">Month</label>
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control">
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

                    <div class="col-lg-2">
                        <label>Company</label>
                        <asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-control">
                            <asp:ListItem Value="">Select Company</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-lg-2">
                        <label>Part No</label>
                        <asp:DropDownList ID="ddlPartNo" runat="server" CssClass="form-control">
                            <asp:ListItem Value="">Select Part No</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-lg-2" style="margin-top:28px;">
                        <asp:Button ID="btnLoad" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="Load_Click" />
                    </div>
                                    <div class="row mt-2">
                    <div class="col-md-12">
                        <div>
                            <strong>Total Planned %: </strong>
                            <asp:Label ID="lblTotalPlannedPercent" runat="server" Font-Bold="true" ForeColor="Blue"></asp:Label><br />

                            <strong>Total Actual %: </strong>
                            <asp:Label ID="lblTotalActualPercent" runat="server" Font-Bold="true" ForeColor="Green"></asp:Label>
                        </div>
                    </div>
                </div>
                </div>



                <div class="row mt-3">
                    <div class="col-md-12 text-center">
                        <asp:Label ID="lbalert" runat="server" CssClass="blinking-text" Style="font-size:18px;"></asp:Label>
                    </div>
                </div>


<%--<asp:GridView 
    ID="GridView1" 
    runat="server" 
    AutoGenerateColumns="false" 
    CssClass="mydatagrid MOT"
    HeaderStyle-CssClass="header"  OnRowDataBound="GridView1_RowDataBound"
    HeaderStyle-HorizontalAlign="Center" 
    ItemStyle-HorizontalAlign="Center">

</asp:GridView>--%>

                <asp:UpdatePanel ID="upDispatch" runat="server" UpdateMode="Conditional">
    <Triggers>
        <asp:PostBackTrigger ControlID="btnExcel" />
    </Triggers>
    <ContentTemplate>

        <div class="dt-toolbar">
            <div class="dt-left">
                <asp:Button ID="btnExcel" runat="server" Text="Export Excel" CssClass="btn btn-success"
                    OnClick="btnExcel_Click" />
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

        <div class="grid-x">
            <asp:GridView
                ID="GridView1"
                runat="server"
                AutoGenerateColumns="false"
                EnableViewState="false"
                EmptyDataText="No Records Found"
                CssClass="mydatagrid MOT"
                HeaderStyle-CssClass="header" OnRowDataBound="GridView1_RowDataBound"
                HeaderStyle-HorizontalAlign="Center"
                ItemStyle-HorizontalAlign="Center">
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
                <div class="row mt-4">
                    <div class="col-md-12">
                        <div class="text-right">
                            <strong>Total Planned Qty: </strong><asp:Label ID="lblTotalPlannedQty" runat="server" Font-Bold="true"></asp:Label><br />
                            <strong>Total Actual Qty: </strong><asp:Label ID="lblTotalActualQty" runat="server" Font-Bold="true"></asp:Label><br />
                            <strong>Total Planned Value (₹): </strong><asp:Label ID="lblTotalPlannedValue" runat="server" Font-Bold="true" ForeColor="Blue"></asp:Label><br />
                            <strong>Total Actual Value (₹): </strong><asp:Label ID="lblTotalActualValue" runat="server" Font-Bold="true" ForeColor="Green"></asp:Label>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
  <script>
      $("#<%= ddlMonth.ClientID %>").select2();
      $("#<%= ddlYear.ClientID %>").select2();
      $("#<%= ddlCompany.ClientID %>").select2();
      $("#<%= ddlPartNo.ClientID %>").select2();
  </script>

<script type="text/javascript">
    function initGrid() {
        setTimeout(function () {
            var tableId = '#<%= GridView1.ClientID %>';

        if ($.fn.DataTable.isDataTable(tableId)) {
            $(tableId).DataTable().destroy();
        }

        var monthText = $("#<%= ddlMonth.ClientID %> option:selected").text();
        var yearText = $("#<%= ddlYear.ClientID %> option:selected").text();
        var companyText = $("#<%= ddlCompany.ClientID %> option:selected").text();

            if (monthText === "Select Month") monthText = "";
            if (companyText === "Select Company") companyText = "";

            var reportTitle = "Day Wise Dispatch Report";
            if (monthText !== "" && yearText !== "") {
                reportTitle += " - " + monthText + " " + yearText;
            }
            if (companyText !== "") {
                reportTitle += " - " + companyText;
            }

            var dt = $(tableId).DataTable({
                dom: 'Bfrtip',
                autoWidth: false,
                pageLength: 10,
                lengthChange: true,
                searching: true,
                paging: true,
                ordering: false,
                buttons: [
                    {
                        text: 'Export Excel',
                        className: 'btn btn-success',
                        action: function () {
                            var $table = $(tableId);

                            var headerRow1 = [];
                            var headerRow2 = [];
                            var merges = [];
                            var colTrack = 0;

                            // ===== STEP 1: HEADER ROWS =====
                            $table.find('thead tr th').each(function (colIdx) {
                                var headerText = $(this).text().trim();

                                // Only date headers like 01, 02, 03 ... 31 should split
                                var isDateColumn = /^\d{2}$/.test(headerText);

                                var hasSplit = false;

                                if (isDateColumn) {
                                    $table.find('tbody tr').each(function () {
                                        var $td = $(this).find('td').eq(colIdx);

                                        if ($td.find('.planned').length > 0 && $td.find('.actual').length > 0) {
                                            hasSplit = true;
                                            return false;
                                        }
                                    });
                                }

                                if (isDateColumn && hasSplit) {
                                    // Date column only: two Excel columns Plan / Actual
                                    headerRow1.push(headerText);
                                    headerRow1.push('');

                                    headerRow2.push('Plan');
                                    headerRow2.push('Actual');

                                    merges.push({
                                        s: { r: 0, c: colTrack },
                                        e: { r: 0, c: colTrack + 1 }
                                    });

                                    colTrack += 2;
                                } else {
                                    // Normal column: single Excel column only
                                    headerRow1.push(headerText);
                                    headerRow2.push('');

                                    merges.push({
                                        s: { r: 0, c: colTrack },
                                        e: { r: 1, c: colTrack }
                                    });

                                    colTrack += 1;
                                }
                            });

                            var exportData = [headerRow1, headerRow2];

                            // ===== STEP 2: DATA ROWS =====
                            dt.rows({ search: 'applied' }).nodes().each(function (tr) {
                                var dataRow = [];

                                $(tr).find('td').each(function (colIdx) {
                                    var $td = $(this);
                                    var headerText = $table.find('thead tr th').eq(colIdx).text().trim();

                                    // Only date headers like 01, 02, 03 ... 31 should split
                                    var isDateColumn = /^\d{2}$/.test(headerText);

                                    var $planned = $td.find('.planned');
                                    var $actual = $td.find('.actual');

                                    if (isDateColumn && $planned.length > 0 && $actual.length > 0) {
                                        // Date column: Plan and Actual separately
                                        var p = $planned.text().trim();
                                        var a = $actual.text().trim();

                                        p = p.replace('%', '').trim();
                                        a = a.replace('%', '').trim();

                                        dataRow.push(p === '' ? 0 : (isNaN(p) ? p : Number(p)));
                                        dataRow.push(a === '' ? 0 : (isNaN(a) ? a : Number(a)));
                                    } else {
                                        // Normal column: single value only
                                        // If TOTAL / % has split-cell HTML, export as one cell like "Plan / Actual"
                                        if ($planned.length > 0 && $actual.length > 0) {
                                            var planText = $planned.text().trim();
                                            var actualText = $actual.text().trim();

                                            dataRow.push(planText + " / " + actualText);
                                        } else {
                                            var value = $td.text().trim();

                                            if (value.endsWith('%')) {
                                                var percentNumber = value.replace('%', '').trim();
                                                dataRow.push(isNaN(percentNumber) ? value : Number(percentNumber));
                                            } else {
                                                dataRow.push(value === '' ? '' : (isNaN(value) ? value : Number(value)));
                                            }
                                        }
                                    }
                                });

                                exportData.push(dataRow);
                            });

                            var wb = XLSX.utils.book_new();
                            var ws = XLSX.utils.aoa_to_sheet(exportData);

                            ws['!merges'] = merges;

                            if (exportData[0]) {
                                ws['!cols'] = exportData[0].map(function () {
                                    return { wch: 15 };
                                });
                            }

                            XLSX.utils.book_append_sheet(wb, ws, 'Dispatch Report');
                            XLSX.writeFile(wb, reportTitle + '.xlsx');
                        }
                    }
                ]
            });

        }, 500);
    }
</script>
</asp:Content>
