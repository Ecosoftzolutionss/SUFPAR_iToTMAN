<%@ Page Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Physical_Stock_Update.aspx.cs"
    Inherits="IERP.Physical_Stock_Update" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<!-- ================= SCRIPTS ================= -->
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>

<!-- Select2 -->
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>

<!-- DataTables -->
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>

<!-- Font Awesome -->
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">

<!-- =================  start ================= -->
<style>
label { font-weight:600; font-size:13px; }
.required::after { content:" *"; color:red; }

.right_col { background:#f5f7fa; padding:15px 25px; }

.x_panel {
    background:#fff;
    padding:15px;
    border-radius:4px;
    margin-bottom:20px;
}

.SaveButton { background:#005BAC; color:white; }
.ClearButton { background:#000; color:white; }

.MOT th {
    background:#005BAC !important;
    color:white !important;
    text-align:center;
}
.MOT td { text-align:center; }

.file-small {
    height:32px !important;
    padding:4px 8px;
    font-size:13px;
}

.dataTables_wrapper .dataTables_filter input {
    border: 1px solid #ccc;
    padding: 4px 8px;
    font-size: 13px;
}

.dataTables_wrapper .dataTables_length select {
    border: 1px solid #ccc;
    padding: 4px;
    font-size: 13px;
}

.dataTables_wrapper .dataTables_paginate .paginate_button {
    padding: 4px 10px;
    margin: 2px;
    border-radius: 3px;
}
.btn-theme {
    background-color: #005BAC !important;
    border-color: #005BAC !important;
    color: #ffffff !important;
}

.btn-theme:hover,
.btn-theme:focus {
    background-color: #1f2f40 !important;
    border-color: #1f2f40 !important;
    color: #ffffff !important;
}


</style>

<!-- ================= TOP NAVIGATION done================= -->
<div class="top_nav">
    <div class="nav_menu">
        <div class="nav toggle">
            <a id="menu_toggle"><i class="fa fa-bars"></i></a>
        </div>

        <nav class="nav navbar-nav">
            <ul class="navbar-right" style="text-align:center">
                <span style="font-size:20px; font-weight:600;">
                    PHYSICAL STOCK UPDATE
                </span>

                <li class="nav-item dropdown open" style="padding-left:15px;">
                    <a href="javascript:;" class="user-profile"
                       aria-haspopup="true"
                       id="navbarDropdown"
                       data-toggle="dropdown">
                        Welcome
                        <asp:Label ID="lbusername" runat="server"
                                   Style="color:#28a745"></asp:Label>
                        <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                    </a>
                </li>
            </ul>
        </nav>
    </div>
</div>

<!-- ================= MAIN CONTENT ================= -->
<div class="right_col" role="main">

<!-- ================= FORM PANEL ================= -->
<div class="x_panel">
<div class="x_content">

    <!-- ================= EXCEL UPLOAD BAR ================= -->

   <!-- ===== EXCEL UPLOAD TOOLBAR ===== -->
<div class="row mb-4 align-items-center excel-toolbar">

    <div class="col-md-3">
        <asp:Button ID="btnDownloadTemplate" runat="server"
            Text="Download Excel Template"
            CssClass="btn btn-theme  btn-sm w-100"
            OnClick="btnDownloadTemplate_Click" />
    </div>

    <div class="col-md-5">
    <div class="custom-file custom-file-sm">
        <asp:FileUpload ID="fuExcel" runat="server"
            CssClass="custom-file-input"
            onchange="updateFileName(this)" />
        <label class="custom-file-label">Choose file</label>
    </div>
</div>


    <div class="col-md-2">
        <asp:Button ID="btnUploadExcel" runat="server"
            Text="Upload Excel"
            CssClass="btn btn-primary btn-sm w-100"
            OnClick="btnUploadExcel_Click" />
    </div>

</div>





    <!-- ================= FORM FIELDS ================= -->
    <div class="row mt-3">

        <div class="col-lg-4">
            <div class="form-group row align-items-center">
                <label class="col-sm-4 col-form-label required">Part No</label>
                <div class="col-sm-8">
                    <asp:DropDownList ID="ddlPart" runat="server"
                        CssClass="form-control js-states">
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <div class="col-lg-4">
            <div class="form-group row align-items-center">
                <label class="col-sm-4 col-form-label required">Physical Qty</label>
                <div class="col-sm-8">
                    <asp:TextBox ID="txtQty" runat="server"
                        CssClass="form-control"
                        oninput="this.value=this.value.replace(/[^0-9.]/g,'')" />
                </div>
            </div>
        </div>

    </div>

    <!-- ================= SAVE / CLEAR ================= -->
    <div class="text-center mt-3">
        <asp:Button ID="btnSave" runat="server"
            Text="Save" CssClass="btn SaveButton"
            OnClick="btnSave_Click" />

        <asp:Button ID="btnClear" runat="server"
            Text="Clear" CssClass="btn ClearButton"
            OnClick="btnClear_Click" />
    </div>

    <!-- ================= MESSAGE ================= -->
    <div class="text-center mt-2">
        <asp:Label ID="lbalert" runat="server" Font-Bold="true"></asp:Label>
    </div>

</div>
</div>

<!-- ================= GRID PANEL ================= -->
<div class="x_panel">
<div class="x_content">

<%--<h4>Physical Updated Stock</h4>--%>

<asp:GridView ID="gvPhysicalStock" runat="server"
    AutoGenerateColumns="false"
    CssClass="table table-bordered MOT"
    UseAccessibleHeader="true"
    OnPreRender="gvPhysicalStock_PreRender">

    <Columns>
        <asp:TemplateField HeaderText="S.No">
            <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="PART_ID" HeaderText="Part No" />
        <asp:BoundField DataField="PARTNAME" HeaderText="Part Name" />
        <asp:BoundField DataField="Physical_stock_qty" HeaderText="Stock Qty" />


        <asp:BoundField DataField="F_USER_STAMP" HeaderText="Updated By" />
        <asp:BoundField DataField="PHY_TIME_STAMP"
            HeaderText="Updated Date"
            DataFormatString="{0:dd-MM-yyyy HH:mm}" />
    </Columns>

</asp:GridView>


</div>
</div>

</div>

<!-- ================= JS ================= -->
<%--<script>
$(document).ready(function () {

    $("#<%= ddlPart.ClientID %>").select2({
        placeholder: "Select Part",
        allowClear: true,
        width: '100%'
    });

    $('#<%= gvPhysicalStock.ClientID %>').DataTable();

});
</script>--%>
    <script>
        $(document).ready(function () {

            // Select2
            $("#<%= ddlPart.ClientID %>").select2({
        placeholder: "Select Part",
        allowClear: true,
        width: '100%'
    });

    // DataTable
    $('#<%= gvPhysicalStock.ClientID %>').DataTable({
        paging: true,
        searching: true,
        ordering: true,
        info: true,
        lengthMenu: [[10, 25, 50, 100, -1], [10, 25, 50, 100, "All"]],
        pageLength: 10,
        destroy: true,
        language: {
            search: "Search:",
            lengthMenu: "Show _MENU_ entries",
            info: "Showing _START_ to _END_ of _TOTAL_ entries",
            paginate: {
                previous: "Previous",
                next: "Next"
            }
        }
    });

});
    </script>
    <%--  --%>
</asp:Content>
