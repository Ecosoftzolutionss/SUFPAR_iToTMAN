<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SALES_OVERALL_INVOICE_REPORT.aspx.cs" Inherits="IERP.REPORTS.SALES_OVERALL_INVOICE_REPORT" %>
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
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
<script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
<style>
.mydatagrid {
height: auto;
overflow-y: auto;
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
.MOT th{
background:#005BAC;
color:white;
}
.SaveButton{
background:#005BAC;
color:white;
}
.ClearButton{
background:#000;
color:white;
}
</style>
<div class="top_nav">
<div class="nav_menu">
<div class="nav toggle">
<a id="menu_toggle"><i class="fa fa-bars"></i></a>
</div>
<nav class="nav navbar-nav">
<ul class=" navbar-right" style="text-align: center">
<span style="font-size: 20px; text-align: center; font-weight: 600;">SALES INVOICE REPORT</span>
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
<div class="col-md-12" style="text-align: center">
<h3 id="reportSubtitle"></h3>
</div>
</div>
<div class="row">
<div class="col-md-12">
<div class="x_panel">
<div class="x_content">
<div class="row">
<br />
<div class="col-lg-4">
<div class="form-group row">
<label for="Description" class="col-sm-4 col-form-label">Customer</label>
<div class="col-sm-7">
<asp:ListBox ID="ddlCustomer" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
</div>
</div>
</div>
<div class="col-lg-4">
<div class="form-group row">
<label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
<div class="col-sm-7">
<div class="input-group date">
<asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
</div>
</div>
</div>
</div>
<div class="col-lg-4">
<div class="form-group row">
<label for="toDate" class="col-sm-4 col-form-label">To Date</label>
<div class="col-sm-7">
<div class="input-group date">
<asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date" placeholder="To Date"></asp:TextBox>
</div>
</div>
</div>
</div>
</div>
<%-- Adding item names --%>
<div class="row">
<div class="col-md-5" style="text-align: center">
<asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
</div>
<div class="col-md-6">
<asp:HiddenField ID="hfRecordID" runat="server" />
<asp:Button ID="btnSearch" runat="server" Text="Search" TabIndex="10" CssClass="btn SaveButton btn1" OnClick="btnSearch_Click" />
<asp:Button ID="btnClear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
</div>
</div>
</div>
</div>
</div>
<div class="col-lg-12">
   <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
    CssClass="mydatagrid MOT"
    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
    <Columns>
        <asp:TemplateField HeaderText="S.No">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No" />
        <asp:TemplateField HeaderText="Invoice Date">
            <ItemTemplate>
                <%# Eval("InvoiceDate", "{0:dd-MM-yyyy}") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="CompanyID" HeaderText="Company ID" />
        <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />
        <asp:BoundField DataField="PO_NO" HeaderText="PO No" />
        <asp:BoundField DataField="TNGST_NO" HeaderText="TNGST No" />
        <asp:BoundField DataField="Qty" HeaderText="Qty" />
        <asp:BoundField DataField="Rate" HeaderText="Rate" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="CHAPTER" HeaderText="Chapter" />
                <asp:BoundField DataField="SGST_RATE" HeaderText="SGST Rate" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="CGST_RATE" HeaderText="CGST Rate" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="IGST_RATE" HeaderText="IGST Rate" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="SGST_AMOUNT" HeaderText="SGST Amount" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="CGST_AMOUNT" HeaderText="CGST Amount" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="IGST_AMOUNT" HeaderText="IGST Amount" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="InvoiceAmount" HeaderText="Invoice Amount" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="TRANS_NAME" HeaderText="Trans Name" />
        <asp:BoundField DataField="VEHICLE_NO" HeaderText="Vehicle No" />
        <asp:TemplateField HeaderText="Time Stamp">
            <ItemTemplate>
                <%# Eval("TIME_STAMP", "{0:dd-MM-yyyy HH:mm:ss}") %>
            </ItemTemplate>
        </asp:TemplateField>
           <asp:BoundField DataField="PrefixInvoiceNo" HeaderText="Financial Year" DataFormatString="{0:N2}" />
    </Columns>
</asp:GridView>
</div>
</div>
</div>
</div>
<script>
    $(document).ready(function () {
        $("#<%= ddlCustomer.ClientID %>").select2({
placeholder: "Select Customer(s)",
allowClear: true
});
});
</script>
<script type="text/javascript">
    $(document).ready(function () {
        var tableId = '#<%= GridDetail.ClientID %>';
        if (!$.fn.DataTable.isDataTable(tableId)) {
            $(tableId).DataTable({
                paging: true, // paging ON
                pageLength: 10, // 10 records per page
                lengthChange: false, // user change cheyyakudadhu
                scrollX: true,
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: function () {
                            var customerTexts = $('#<%= ddlCustomer.ClientID %>')
                                .select2('data')
                                .map(function(item) { return item.text; })
                                .join(', ');
                            var fromDate = $('#<%= txtFromDate.ClientID %>').val();
                            var toDate = $('#<%= txtToDate.ClientID %>').val();
                            var title = 'Sales Invoice List';
                            if (customerTexts) title += ' - ' + customerTexts;
                            if (fromDate) title += ' - ' + fromDate;
                            if (toDate) title += ' - ' + toDate;
                            return title;
                        }
                    }
                ]
            });
        }
        // Set report subtitle with company (customer) names and from/to dates
        var customerTexts = $('#<%= ddlCustomer.ClientID %>').select2('data').map(function(item) { return item.text; }).join(', ');
        var fromDate = $('#<%= txtFromDate.ClientID %>').val();
        var toDate = $('#<%= txtToDate.ClientID %>').val();
        var subtitle = '';
        if (customerTexts) subtitle += customerTexts;
        if (fromDate && toDate) {
            if (subtitle) subtitle += ' - ';
            subtitle += 'From ' + fromDate + ' to ' + toDate;
        }
        $('#reportSubtitle').text(subtitle);
    });
</script>
</asp:Content>