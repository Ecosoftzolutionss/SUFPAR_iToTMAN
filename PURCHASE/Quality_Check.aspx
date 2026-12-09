<%@ Page Title="Quality Check" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Quality_Check.aspx.cs" Inherits="IERP.Quality_Check" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Same Scripts & Styles as GR Page -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <style>
        .MOT th {
            background: #005BAC;
            color: white;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
        }
        .blinking-text {
            animation: blink 1s infinite;
            font-size: 20px;
            font-weight: bold;
        }
        @keyframes blink {
            0%, 100% {
                opacity: 1;
                color: red;
            }
            50% {
                opacity: 0;
                color: red;
            }
        }
        .file-upload-wrapper {
            margin-top: 5px;
        }
        .nowrap {
            white-space: nowrap;
        }
        /* Stop the template's JS from forcing a tall min-height on this page */
        .right_col.qc-page {
            min-height: 0 !important;
            height: auto !important;
            padding-bottom: 20px;
        }

        .dataTables_wrapper {
            width: 100%;
            max-width: 100%;
            margin-bottom: 0;
        }

        .file-upload-wrapper {
            width: 100%;
        }

        .file-upload-wrapper input[type="file"] {
            width: 100%;
            font-size: 12px;
        }

        .selected-file-name {
            display: block;
            margin-top: 5px;
            color: #005BAC;
            font-size: 12px;
            font-weight: 600;
            text-align: left;
            overflow-wrap: anywhere;
        }

        /* ===== Open QC grid: scroll inside the grid only ===== */
.qc-grid-scroll {      /* ~10 rows visible, rest scrolls */
    overflow-y: auto;
    overflow-x: auto;
    border: 1px solid #ddd;
}

.qc-grid-scroll table {
    width: 100%;
    margin-bottom: 0;
}

/* Sticky header while scrolling */
.qc-grid-scroll table th {
    position: sticky;
    top: 0;
    z-index: 5;
    background: #005BAC;
    color: white;
    white-space: nowrap;
}

/* ===== History grid (DataTables) ===== */
.dataTables_scrollBody {
    overflow-y: auto !important;
    overflow-x: auto !important;
}

#<%= gvQCHistory.ClientID %> {
    width: 100% !important;
}
    </style>
    <!-- Top Navigation - Same as GR Page -->
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; font-weight: 600;">QUALITY CHECK</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown">Welcome
                            <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>
    <%--<div class="right_col" role="main">
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">--%>
        <div class="right_col qc-page" role="main">
                    <div class="x_content">
                        <!-- Blinking Alert -->
                        <div class="text-center mt-3">
                            <asp:Label ID="lbalert" runat="server" CssClass="blinking-text" Visible="false"></asp:Label>
                        </div>
                        <br />
                        <!-- Quality Check Grid Only -->
                        <%--<div style="overflow-x: auto;">--%>
                        <div class="qc-grid-scroll">
                            <asp:GridView ID="Qtycheck" runat="server" AutoGenerateColumns="false"
                                CssClass="mydatagrid MOT" Width="100%" HeaderStyle-CssClass="header">
                                <Columns>
                                    <asp:TemplateField HeaderText="Select" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="S.NO" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GR NO" ItemStyle-Width="130px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtgrno" runat="server" CssClass="form-control" ReadOnly="true"
                                                Text='<%# Eval("GR_NO") %>' BackColor="White" BorderStyle="None"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PO NO" ItemStyle-Width="130px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtpono" runat="server" CssClass="form-control" ReadOnly="true"
                                                Text='<%# Eval("PO_NO") %>' BackColor="White" BorderStyle="None"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PART NO" ItemStyle-Width="140px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtpartno" runat="server" CssClass="form-control" ReadOnly="true"
                                                Text='<%# Eval("PO_PART_NO") %>' BackColor="White" BorderStyle="None"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PART NAME" ItemStyle-Width="280px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtpartname" runat="server" CssClass="form-control" ReadOnly="true"
                                                Text='<%# Eval("PO_PART_NAME") %>' BackColor="White" BorderStyle="None"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="RECEIVED QTY" ItemStyle-Width="130px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtactqty" runat="server" CssClass="form-control text-center" ReadOnly="true"
                                                Text='<%# Eval("ACTUAL_QTY") %>' BackColor="White" BorderStyle="None"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="REJECTED QTY" ItemStyle-Width="140px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtrejqty" runat="server" CssClass="form-control text-center"
                                                onkeypress="return (event.charCode >= 48 && event.charCode <= 57) || event.charCode == 8"
                                                Text='0'></asp:TextBox>
                                            <asp:Label ID="lblErr" runat="server" ForeColor="Red" Font-Size="Small"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="REMARKS" ItemStyle-Width="300px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control"
                                                TextMode="MultiLine" Rows="2"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="FILE UPLOAD (PDF Only)" ItemStyle-Width="220px">
                                    <ItemTemplate>
                                        <div class="file-upload-wrapper">

                                            <asp:FileUpload ID="fuImage" runat="server"
                                                CssClass="form-control"
                                                accept=".pdf,application/pdf"
                                                ToolTip="Upload PDF file only"
                                                onchange="showSelectedFileName(this)" />

                                            <div class="selected-file-name"></div>

                                            <asp:Label ID="lblImagePath" runat="server" Visible="false"></asp:Label>

                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="COMPANY NAME" ItemStyle-Width="130px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtComp" runat="server" CssClass="form-control" ReadOnly="true"
                                                Text='<%# Eval("COMP_NAME") %>' BackColor="White" BorderStyle="None"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="INVOICE NO" ItemStyle-Width="130px">
    <ItemTemplate>
        <asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control" ReadOnly="true"
            Text='<%# Eval("INVOICE_NO") %>' BackColor="White" BorderStyle="None"></asp:TextBox>
    </ItemTemplate>
</asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                        <br />
                        <br />
                        <div class="text-center">
                            <asp:Button ID="btnBack" runat="server" Text="Back"
                                CssClass="btn btn-dark btn-lg mx-2"
                                OnClick="btnBack_Click" CausesValidation="false" />
                            <asp:Button ID="btnSaveQC" runat="server" Text="Save"
                                CssClass="btn SaveButton btn-lg mx-2"
                                OnClick="btnSaveQC_Click" OnClientClick="hideSaveButton();"/>
                        </div>
                        <br />
                        <!-- 🔻 NEW: Rejected / QC History Grid -->
                        <br />
                        <br />
                        <%--<h4>Rejected Details / QC History</h4>--%>
                        <!-- New Table with DataTables -->
                        <div <%--style="overflow-x: auto;"--%>>
                            <asp:GridView ID="gvQCHistory" runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table table-striped table-bordered MOT nowrap"
                                HeaderStyle-BackColor="#005BAC"
                                HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" OnRowCommand="gvQCHistory_RowCommand"
                                ItemStyle-HorizontalAlign="Center">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.NO">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="QC_NO" HeaderText="QC NO" />
                                    <asp:BoundField DataField="GR_NO" HeaderText="GR NO" />
                                    <asp:BoundField DataField="PO_NO" HeaderText="PO NO" />
                                    <asp:BoundField DataField="COMPANY_NAME" HeaderText=" SUPPLIER NAME" />
                                    <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE DC NO" />
                                    <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                                    <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                                    <asp:BoundField DataField="ACTUAL_QTY" HeaderText="ACTUAL QTY" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField DataField="REJECTED_QTY" HeaderText="REJECTED QTY" ItemStyle-ForeColor="Red" ItemStyle-Font-Bold="true" />
                                    <asp:BoundField DataField="REMARKS" HeaderText="REMARKS" />
<asp:TemplateField HeaderText="QC PDF">
    <ItemTemplate>
        <asp:LinkButton
            ID="lnkDownloadPdf"
            runat="server"
            Text="Download PDF"
            CommandName="DownloadImage"
            CommandArgument='<%# Eval("QC_NO") %>'>
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>
                                    <asp:BoundField DataField="TIMESTAMP" HeaderText="DATE / TIME" DataFormatString="{0:dd-MM-yyyy HH:mm}" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <%--// --%>
                    </div>
                </div>
          <%--  </div>
        </div>
    </div>--%>

                            <script type="text/javascript">
                                function hideSaveButton() {
                                    document.getElementById('<%= btnSaveQC.ClientID %>').style.display = 'none';
                                }
                            </script>
    <!-- Auto-hide blinking alert after 5 seconds donedd -->
    <script type="text/javascript">
        $(document).ready(function () {
            var alert = $("#<%= lbalert.ClientID %>");
            if (alert.is(":visible")) {
                setTimeout(function () {
                    alert.removeClass("blinking-text").fadeOut();
                }, 5000);
            }
        });
    </script>
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
  <%-- <script type="text/javascript">
       $(document).ready(function () {
           $('#<%= gvQCHistory.ClientID %>').DataTable({
            lengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            searching: true,
            ordering: true,
            paging: true
        });
    });
   </script>--%>

    <script type="text/javascript">
        $(document).ready(function () {

            var table = document.getElementById('<%= gvQCHistory.ClientID %>');
        if (!table) { return; }

        // Skip the "No Records Found" placeholder row
        var firstCell = table.querySelector('tbody tr td');
        if (firstCell && firstCell.hasAttribute('colspan')) { return; }

        // Measure the real height of the first 10 rows
        var rows = table.querySelectorAll('tbody tr');
        var tenRowsHeight = 0;
        for (var i = 0; i < Math.min(10, rows.length); i++) {
            tenRowsHeight += rows[i].offsetHeight;
        }

        var dt = $(table).DataTable({
            lengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            pageLength: 10,
            searching: true,
            ordering: true,
            paging: true,
            scrollY: tenRowsHeight + "px",   // exactly 10 rows tall
            scrollX: true,
            scrollCollapse: true,
            autoWidth: false,
            responsive: false
        });

        $(window).on('load', function () {
            dt.columns.adjust();
        });
    });
    </script>

    <script type="text/javascript">
        $(window).on('load', function () {
            var wrap = document.querySelector('.qc-grid-scroll');
            if (!wrap) { return; }

            var tbl = wrap.querySelector('table');
            if (!tbl || tbl.rows.length < 2) { return; }

            var headerHeight = tbl.rows[0].offsetHeight;
            var maxDataRows = Math.min(10, tbl.rows.length - 1);

            var rowsHeight = 0;
            for (var i = 1; i <= maxDataRows; i++) {
                rowsHeight += tbl.rows[i].offsetHeight;
            }

            // header + 10 rows; anything beyond scrolls inside the grid
            wrap.style.maxHeight = (headerHeight + rowsHeight + 2) + "px";
        });
    </script>
    <%--<script type="text/javascript">
        $(document).ready(function () {

            var table = document.getElementById('<%= gvQCHistory.ClientID %>');
        if (!table) { return; }

        if ($.fn.DataTable.isDataTable(table)) {
            $(table).DataTable().destroy();
        }

        var dt = $(table).DataTable({
            lengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            searching: true,
            ordering: true,
            paging: true,
            autoWidth: false
        });

        // Re-align header/body widths once everything has loaded
        $(window).on('load', function () {
            dt.columns.adjust();
        });
    });
    </script>--%>

    <script type="text/javascript">
        $(document).ready(function () {

            var table = document.getElementById('<%= gvQCHistory.ClientID %>');
        if (!table) { return; }

        // Skip the "No Records Found" placeholder row (colspan breaks DataTables)
        var firstCell = table.querySelector('tbody tr td');
        if (firstCell && firstCell.hasAttribute('colspan')) { return; }

        if ($.fn.DataTable.isDataTable(table)) {
            $(table).DataTable().destroy();
        }

        var dt = $(table).DataTable({
            lengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            searching: true,
            ordering: true,
            paging: true,
            scrollY: "420px",
            scrollX: true,
            scrollCollapse: true,
            autoWidth: false,
            responsive: false
        });

        $(window).on('load', function () {
            dt.columns.adjust();
        });
    });
    </script>
    <script type="text/javascript">
        function showSelectedFileName(input) {

            var fileNameDiv = input.parentElement.querySelector(".selected-file-name");

            if (input.files && input.files.length > 0) {
                fileNameDiv.textContent = input.files[0].name;
            } else {
                fileNameDiv.textContent = "";
            }
        }
</script>
</asp:Content>