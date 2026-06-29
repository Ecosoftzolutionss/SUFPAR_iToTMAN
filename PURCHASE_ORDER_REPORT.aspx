<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PURCHASE_ORDER_REPORT.aspx.cs" Inherits="IERP.PURCHASE_ORDER_REPORT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>

    <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
 
        }
        .header {
            white-space: nowrap;
            overflow: hidden;
            text-align: center;
            padding: 5px;
            font-size: 14px;
        }
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important;
            overflow-y: auto;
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
        /*11-12*/
        
  /* totals block styling */
  .dt-totals {
    text-align: right;
    margin: 8px 0;
    font-weight: 700;
    font-size: 14px;
  }
  .dt-totals .label { margin-right: 12px; }

    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PURCHASE ORDER REPORT</span>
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
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Part No/Name</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date" placeholder="To Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Part Type</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select"></asp:DropDownList>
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
                                <asp:Button ID="Search" runat="server" Text="Search" CssClass="btn SaveButton btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT" style ="width:90vw"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="COMPANY_ID" HeaderText="Company ID" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMP_NAME" HeaderText="Company Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_NO" HeaderText="PO Number" ItemStyle-HorizontalAlign="Center" />
                              <asp:TemplateField HeaderText="PO Date">
                                <ItemTemplate>
                                    <%# Eval("PO_DATE", "{0:dd-MM-yyyy}") %>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" ItemStyle-HorizontalAlign="Center" />
                              <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_QTY" HeaderText="PO Quantity" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="Value" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# Convert.ToDecimal(Eval("Value"))
                                          .ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                                <asp:BoundField 
                                    DataField="PO_STATUS" 
                                    HeaderText="PO Status" 
                                    ItemStyle-HorizontalAlign="Center" />


                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
                placeholder: "Select company name(s)",
                allowClear: true
            });
            $("#<%= ddlPartNoName.ClientID %>").select2({
                placeholder: "Select part no/name",
                allowClear: true
            });
            $("#<%= ddlparttype.ClientID %>").select2({
                placeholder: "Select part type",
                allowClear: true
            });
        });
    </script>

  <%--  <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: function () {
                            var partType = $('#<%= ddlparttype.ClientID %>').val();
                            var partNo = $('#<%= ddlPartNoName.ClientID %>').val();
                            var fromDate = $('#<%= txtFromDate.ClientID %>').val();
                            var toDate = $('#<%= txtToDate.ClientID %>').val();
                            var partTypeText = $('#<%= ddlparttype.ClientID %> option:selected').text();
                            var partNoText = $('#<%= ddlPartNoName.ClientID %> option:selected').text();

                            var title = 'Purchase Order Report';
                            if (partType && partType.trim() !== '') {
                                title += ' - ' + partTypeText;
                            }
                            if (partNo && partNo.trim() !== '') {
                                title += ' - ' + partNoText;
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
    </script>--%>

    <script type="text/javascript">
        $(document).ready(function () {
            // initialize datatable and keep your button config
            var table = $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: function () {
                            var partType = $('#<%= ddlparttype.ClientID %>').val();
                    var partNo = $('#<%= ddlPartNoName.ClientID %>').val();
                    var fromDate = $('#<%= txtFromDate.ClientID %>').val();
                    var toDate = $('#<%= txtToDate.ClientID %>').val();
                    var partTypeText = $('#<%= ddlparttype.ClientID %> option:selected').text();
                    var partNoText = $('#<%= ddlPartNoName.ClientID %> option:selected').text();

                    var title = 'Purchase Order Report';
                    if (partType && partType.trim() !== '') {
                        title += ' - ' + partTypeText;
                    }
                    if (partNo && partNo.trim() !== '') {
                        title += ' - ' + partNoText;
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
        ],
        // any other settings you want to keep (paging, pageLength, etc.)
        // paging: true,
        // pageLength: 10
    });

    // helper to parse numeric text in table cells (removes commas/currency etc.)
    function parseNumber(value) {
        if (value === null || value === undefined) return 0;
        // value may be a number already
        if (typeof value === 'number') return value;
        // remove everything except digits, minus sign and dot
        var cleaned = value.toString().replace(/[^0-9.\-]/g, '');
        var f = parseFloat(cleaned);
        return isNaN(f) ? 0 : f;
    }

    // Update totals and insert totals block above pagination
    function updateTotals() {
        // Adjust these indexes if your table columns change
        var qtyColIndex = 7;   // PO_QTY column index (zero-based)
        var valColIndex = 8;   // Value column index (zero-based)

        // Get all data in the column (all pages) and compute sum
        var allQtyData = table.column(qtyColIndex).data();     // array-like
        var allValData = table.column(valColIndex).data();

        var totalQty = 0;
        var totalVal = 0;

        for (var i = 0; i < allQtyData.length; i++) {
            totalQty += parseNumber(allQtyData[i]);
        }
        for (var j = 0; j < allValData.length; j++) {
            totalVal += parseNumber(allValData[j]);
        }

        // Format numbers: integer for qty, two decimals for value
        var totalQtyStr = Number(totalQty).toLocaleString(undefined, { maximumFractionDigits: 0 });
        var totalValStr = Number(totalVal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });

        // Remove any existing totals div and add a fresh one above pagination
        var container = $(table.table().container());
        container.find('#gridTotals').remove();

        var totalsHtml = '<div id="gridTotals" class="dt-totals">' +
            '<span class="label">Grand Total Qty: </span><span>' + totalQtyStr + '</span>' +
            '&nbsp;&nbsp;&nbsp;' +
            '<span class="label">Grand Total Value: </span><span>' + totalValStr + '</span>' +
            '</div>';

        // Insert before pagination (DataTables places pagination in .dataTables_paginate)
        var paginate = container.find('.dataTables_paginate');
        if (paginate.length) {
            paginate.before(totalsHtml);
        } else {
            // fallback: append after table
            container.append(totalsHtml);
        }
    }

    // Update totals now and also every time table is redrawn (paging, search, order)
    updateTotals();
    table.on('draw', function () {
        updateTotals();
    });

    // Also update totals if your data changes via other actions (optional)
    // e.g. table.on('xhr', updateTotals); // if using ajax sourced table
});
    </script>
</asp:Content>