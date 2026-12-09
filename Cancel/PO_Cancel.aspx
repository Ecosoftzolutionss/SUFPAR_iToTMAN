<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PO_Cancel.aspx.cs" Inherits="IERP.CancelPages.PO_CancelPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" crossorigin="anonymous"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />

    <style>
        @keyframes blink { 0% {opacity:1;color:red;} 50% {opacity:0;color:red;} 100% {opacity:1;color:red;} }
        .blinking-text { animation: blink 1s infinite; }

        .SaveButton { background: #005BAC; color: white; }
        .SaveButton:hover { background: #004a8c; color: white; }
        .ClearButton { background: #000; color: white; }
        .ClearButton:hover { background: #222; color: white; }

        /* ---------- search bar: one clean row ---------- */
        .po-toolbar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 10px 14px;
            margin: 10px 0 18px 0;
        }
        .po-toolbar label { margin: 0; font-weight: 600; }
        .po-toolbar .po-search { width: 340px; max-width: 100%; }
        #lbalert { margin-left: auto; font-size: 20px; }

        /* ---------- grid: always full width ---------- */
        .po-grid-wrap { width: 100%; }
        .po-grid-wrap .dataTables_wrapper { width: 100%; max-width: 100%; }

        table#gvPO { width: 100% !important; border-collapse: collapse; }

        table#gvPO thead th {
            background: #005BAC;
            color: #fff;
            padding: 12px 14px;
            text-align: center;
            white-space: nowrap;
            border-bottom: none;
        }
        table#gvPO tbody td {
            padding: 10px 14px;
            border-bottom: 1px solid #e9edf2;
            vertical-align: middle;
        }
        table#gvPO tbody tr:nth-child(even) { background: #f8fafc; }
        table#gvPO tbody tr:hover { background: #eaf2fb; }
        table.dataTable.no-footer { border-bottom: 1px solid #d9dee5; }

        /* column alignment */
        table#gvPO td.c-center { text-align: center; }
        table#gvPO td.c-left   { text-align: left; }
        table#gvPO td.c-right  { text-align: right; }
        table#gvPO td.c-nowrap { white-space: nowrap; }

        /* cancel (X) button */
        .po-x {
            display: inline-block;
            width: 32px;
            height: 32px;
            line-height: 32px;
            border-radius: 50%;
            color: #dc3545;
            font-size: 16px;
            text-align: center;
            cursor: pointer;
            text-decoration: none;
            transition: background .15s, color .15s;
        }
        .po-x:hover { background: #dc3545; color: #fff; text-decoration: none; }

        /* DataTables controls spacing */
        .dataTables_wrapper .dataTables_length { margin-bottom: 10px; }
        .dataTables_wrapper .dataTables_info { padding-top: 14px; }
        .dataTables_wrapper .dataTables_paginate { padding-top: 10px; }

        /* header clone used by DataTables scrolling */
.dataTables_scrollHead table.dataTable thead th {
    background: #005BAC;
    color: #fff;
    padding: 12px 14px;
    text-align: center;
    white-space: nowrap;
    border-bottom: none;
}

.dataTables_scrollBody {
    overflow-y: auto !important;
    overflow-x: auto !important;
}
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PO CANCEL</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile">Welcome
                            <asp:Label ID="lbusername" runat="server" Style="color: #28a745"></asp:Label>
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

                        <!-- SEARCH -->
                        <div class="po-toolbar">
                            <label for="txtSearch">Search</label>
                            <input type="text" id="txtSearch" class="form-control po-search"
                                placeholder="PO No / Supplier ID / Supplier Name" autocomplete="off" />
                            <button type="button" id="btnSearch" class="btn SaveButton">Search</button>
                            <button type="button" id="btnClear" class="btn ClearButton">Clear</button>
                            <span id="lbalert"></span>
                        </div>

                        <!-- GRID (filled from the handler) -->
                        <div class="po-grid-wrap">
                            <table id="gvPO" class="display" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th>S.NO</th>
                                        <th>PO NUMBER</th>
                                        <th>SUPPLIER ID</th>
                                        <th>SUPPLIER NAME</th>
                                        <th>EXPIRY DATE</th>
                                        <th>PO TYPE</th>
                                        <th>TOTAL AMOUNT</th>
                                        <th>ACTION</th>
                                    </tr>
                                </thead>
                                <tbody></tbody>
                            </table>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Cancel confirm popup -->
    <div class="modal fade" id="cancelModal" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background:#005BAC; color:white;">
                    <h5 class="modal-title">Cancel Purchase Order</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close" style="color:white;">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    Are you sure you want to cancel PO <b id="cancelPoNo"></b>?
                    <br /><small class="text-muted">This action cannot be undone.</small>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">No</button>
                    <button type="button" class="btn btn-danger" id="btnConfirmCancel">Yes, Cancel PO</button>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        var HANDLER_URL = '<%= ResolveUrl("POCancelHandler.ashx") %>';
        var LOGIN_URL = '<%= ResolveUrl("~/Login.aspx") %>';

        var dt = null;
        var currentPO = null;
        var alertTimer = null;

        function esc(v) {
            return $('<div/>').text(v == null ? '' : String(v)).html();
        }

        // blinking message, gone after 5 seconds
        function showAlert(msg) {
            var $a = $('#lbalert');
            clearTimeout(alertTimer);
            $a.text(msg).addClass('blinking-text').show();
            alertTimer = setTimeout(function () {
                $a.removeClass('blinking-text').hide();
            }, 5000);
        }

        function callHandler(payload, onOk, onFail) {
            $.ajax({
                url: HANDLER_URL,
                type: 'POST',
                data: payload,
                dataType: 'json'
            }).done(function (res) {
                if (res && res.sessionExpired) {
                    window.location.href = LOGIN_URL;
                    return;
                }
                if (res && res.success) { onOk(res); }
                else { onFail((res && res.message) || 'Request failed.'); }
            }).fail(function () {
                onFail('Could not reach the server. Please try again.');
            });
        }

        function initGrid() {
            dt = $('#gvPO').DataTable({
                data: [],
                autoWidth: false,
                bFilter: false,          // search is the box above the grid
                bLengthChange: true,
                lengthMenu: [[10, 15, -1], [10, 15, 'All']],
                bSort: true,
                bPaginate: true,
                order: [],
                scrollY: '400px',        // placeholder, resized to 10 rows after each draw
                scrollX: true,
                scrollCollapse: true,
                language: { emptyTable: 'No approved POs found' },
                columns: [
                    { data: null, orderable: false, defaultContent: '', className: 'c-center', width: '60px' },
                    { data: 'poNo', className: 'c-left c-nowrap' },
                    { data: 'supplierId', className: 'c-center c-nowrap' },
                    { data: 'supplierName', className: 'c-left' },
                    { data: 'expiry', className: 'c-center c-nowrap' },
                    { data: 'poType', className: 'c-center c-nowrap' },
                    { data: 'amount', className: 'c-right c-nowrap' },
                    {
                        data: null, orderable: false, className: 'c-center', width: '80px',
                        render: function (d, type, row) {
                            return '<a href="javascript:;" class="po-x" data-po="' + esc(row.poNo) +
                                '" title="Cancel PO"><i class="fa fa-times"></i></a>';
                        }
                    }
                ]
            });

            // Make the scroll area exactly 10 rows tall; extra rows scroll inside the grid
            function fitTenRows() {
                var rows = $('#gvPO tbody tr');
                var h = 0;
                for (var i = 0; i < Math.min(10, rows.length); i++) {
                    h += rows[i].offsetHeight;
                }
                if (h > 0) {
                    $('#gvPO').closest('.dataTables_scrollBody').css({
                        'max-height': (h + 1) + 'px'
                    });
                }
                if (dt) { dt.columns.adjust(); }
            }
            dt.on('draw.dt', function () { fitTenRows(); });

            // running serial number (follows sort / paging)
            dt.on('order.dt search.dt draw.dt', function () {
                dt.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
                    cell.innerHTML = i + 1;
                });
            });
        }

        function loadGrid() {
            callHandler({ action: 'list', search: $('#txtSearch').val() }, function (res) {
                dt.clear().rows.add(res.data || []).draw(false);
                dt.columns.adjust();
            }, function (msg) {
                showAlert(msg);
            });
        }

        // Search / Clear
        $('#btnSearch').on('click', function () { loadGrid(); });

        $('#btnClear').on('click', function () {
            $('#txtSearch').val('');
            $('#lbalert').text('');
            loadGrid();
        });

        $('#txtSearch').on('keydown', function (e) {
            if (e.which === 13) { e.preventDefault(); loadGrid(); }
        });

        // X clicked -> confirm popup
        $(document).on('click', '.po-x', function () {
            currentPO = $(this).attr('data-po');
            $('#cancelPoNo').text(currentPO);
            $('#cancelModal').modal('show');
        });

        // Yes, Cancel PO
        $(document).on('click', '#btnConfirmCancel', function () {
            if (!currentPO) { return; }
            var $btn = $(this);
            $btn.prop('disabled', true);
            $('#cancelModal').modal('hide');

            callHandler({ action: 'cancel', po: currentPO }, function (res) {
                $btn.prop('disabled', false);
                currentPO = null;
                showAlert(res.message);
                loadGrid();
            }, function (msg) {
                $btn.prop('disabled', false);
                currentPO = null;
                showAlert(msg);
                loadGrid();
            });
        });

        $(function () {
            initGrid();
            loadGrid();
            $(window).on('load resize', function () { if (dt) { dt.columns.adjust(); } });
        });
    </script>
</asp:Content>