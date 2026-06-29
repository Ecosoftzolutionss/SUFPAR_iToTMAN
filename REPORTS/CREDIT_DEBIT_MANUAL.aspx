<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CREDIT_DEBIT_MANUAL.aspx.cs" Inherits="IERP.REPORTS.CREDIT_DEBIT_MANUAL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">

    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <meta name="viewport" content="width=device-width, initial-scale=1">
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
            background: #005BAC !important;
            color: white !important;
        }
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important;
            overflow-y: auto;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
            min-width: 120px;
        }
        .ClearButton {
            background: #000;
            color: white;
            min-width: 120px;
        }
        .blinking-text {
            animation: blink 1.5s infinite;
            color: #dc3545;
            font-weight: bold;
        }
        @keyframes blink {
            0%,100% { opacity: 1; }
            50% { opacity: 0; }
        }
        .dt-totals {
            text-align: right;
            margin: 12px 0;
            font-weight: 700;
            font-size: 15px;
            padding: 8px;
            background: #f8f9fa;
            border: 1px solid #dee2e6;
        }
        th { white-space: nowrap; text-align: center !important; }
        td { text-align: center !important; }
        table.dataTable {
    width: 100% !important;
}

.dataTables_wrapper {
    width: 100%;
    overflow-x: auto;
}
table.dataTable th,
table.dataTable td {
    white-space: nowrap;
}
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; font-weight: 600;">CREDIT & DEBIT REPORT</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">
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
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Company Name</label>
                                    <div class="col-sm-8">
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Part No/Name</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Part Type</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlparttype"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
    <div class="form-group row">
        <label class="col-sm-4 col-form-label">Credit/Debit Type</label>
        <div class="col-sm-8">
            <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="form-control">
                <asp:ListItem Text="Purchase" Value="Purchase" Selected="True" />
                <asp:ListItem Text="Sale" Value="Sale" />
            </asp:DropDownList>
        </div>
    </div>
</div>
                        </div>

                        <div class="row mt-3">
                            <div class="col-md-5 text-center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-7 text-center">
                                <asp:Button ID="Search" runat="server" Text="Search" CssClass="btn SaveButton" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" CssClass="btn ClearButton" OnClick="btnClear_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-12">
                <div class="x_panel">
<div class="table-responsive">
<asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
    DataKeyNames="DB_CR_NO"
    CssClass="table table-bordered table-striped mydatagrid MOT"
    HeaderStyle-CssClass="header"
    HeaderStyle-HorizontalAlign="Center"
    ItemStyle-HorizontalAlign="Center">
    <Columns>
        <asp:TemplateField HeaderText="S.No">
            <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="DB_CR_NO" HeaderText="CR/DB NO" />
        <asp:BoundField DataField="DB_CR_DATE" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
        <asp:BoundField DataField="COMP_ID" HeaderText="Company ID" />
        <asp:BoundField DataField="COMP_NAME" HeaderText="Company Name" />
          <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
          <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
        <asp:BoundField DataField="HSN_CODE" HeaderText="HSN Code" />
        <asp:BoundField DataField="QTY" HeaderText="Qty" DataFormatString="{0:N0}" />
        <asp:BoundField DataField="NEW_RATE" HeaderText="Rate" DataFormatString="{0:N2}" />
             <asp:BoundField DataField="TOTAL_PRICE" HeaderText="Basic Price" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="SGST_PER" HeaderText="SGST %" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="CGST_PER" HeaderText="CGST %" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="IGST_PER" HeaderText="IGST %" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="SGST_RATE" HeaderText="SGST Amt" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="CGST_RATE" HeaderText="CGST Amt" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="IGST_RATE" HeaderText="IGST Amt" DataFormatString="{0:N2}" />
   
    </Columns>
</asp:GridView>
    </div>
                    </div>
          
            </div>
        </div>
    </div>

<script type="text/javascript">
    $(document).ready(function () {

        // Select2 initialization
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

        // Initialize DataTable with HORIZONTAL SCROLL
        var table = $("[id*=GridDetail]").DataTable({
            dom: 'Bfrtip',
            scrollX: true,              // ← THIS enables horizontal scrolling
            scrollCollapse: true,       // ← Helps when combined with scrollY
            responsive: true,
            autoWidth: false,
            buttons: [
                {
                    extend: 'excelHtml5',
                    title: function () {
                        var partTypeVal = $('#<%= ddlparttype.ClientID %>').val();
                        var partNoVal = $('#<%= ddlPartNoName.ClientID %>').val();
                        var fromDate    = $('#<%= txtFromDate.ClientID %>').val();
                        var toDate      = $('#<%= txtToDate.ClientID %>').val();
                        var partTypeText = $('#<%= ddlparttype.ClientID %> option:selected').text().trim();
                        var partNoText   = $('#<%= ddlPartNoName.ClientID %> option:selected').text().trim();

                        var title = 'Credit Debit Manual Report';

                        if (partTypeVal && partTypeText && partTypeText !== 'Select') {
                            title += ' - ' + partTypeText;
                        }
                        if (partNoVal && partNoText && partNoText !== 'Select Part') {
                            title += ' - ' + partNoText;
                        }
                        if (fromDate && fromDate.trim() !== '') {
                            title += ' - ' + fromDate;
                        }
                        if (toDate && toDate.trim() !== '') {
                            title += ' - ' + toDate;
                        }
                        return title;
                    },
                    exportOptions: {
                        columns: ':visible'
                    }
                }
            ],
            paging: true,
            pageLength: 20,
            lengthMenu: [[10, 20, 50, 100, -1], [10, 20, 50, 100, "All"]],
            order: []
        });

        // Helper to safely convert cell value to number
        function parseNumber(value) {
            if (value === null || value === undefined || value === '') return 0;
            var cleaned = value.toString().replace(/[^0-9.\-]/g, '');
            var num = parseFloat(cleaned);
            return isNaN(num) ? 0 : num;
        }

    });
</script>

</asp:Content>