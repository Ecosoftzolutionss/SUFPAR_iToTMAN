<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WORKORDER_CANCEL.aspx.cs" Inherits="IERP.WORKORDER_CANCEL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" crossorigin="anonymous"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />

    <style>
        .MOT th { background: #005BAC; color: white; padding: 10px; }

        /* Stop the template's JS from forcing a tall min-height on this page */
        .right_col.wo-page { min-height: 0 !important; height: auto !important; padding-bottom: 20px; }
        .dataTables_wrapper { width: 100%; max-width: 100%; margin-bottom: 0; }

        #woMsg { font-size: 18px; }
        .cwo-x { padding: 10px; color: red; font-size: 18px; cursor: pointer; }
        .cwo-locked { color: #6c757d; font-size: 12px; font-style: italic; }

        /* small popup */
        #cancelModal .modal-dialog { max-width: 460px; }
        #cancelModal .modal-header { background: #005BAC; color: #fff; padding: 10px 16px; }
        #cancelModal .modal-body { padding: 14px 18px; max-height: 60vh; overflow-y: auto; }
        #cancelModal .modal-footer { padding: 10px 18px; }
        #cancelModal textarea { resize: none; }
        #cancelModal caption { caption-side: top; font-weight: 600; color: #333; padding: 4px 0; }

        .cwo-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 8px 16px; margin-bottom: 10px; }
        .cwo-full { grid-column: 1 / -1; }
        .cwo-item label { display: block; margin: 0; font-size: 11px; color: #6c757d; text-transform: uppercase; letter-spacing: .4px; }
        .cwo-val { font-size: 14px; font-weight: 600; color: #222; }

        .cwo-info { background: #fff8e1; border-left: 4px solid #f0ad4e; padding: 8px 12px; margin-bottom: 10px; border-radius: 4px; font-size: 13px; }
        .cwo-info ul { margin: 4px 0 0 16px; padding: 0; }
        .cwo-error { display: none; background: #fdecea; border-left: 4px solid #c0392b; color: #a33; padding: 6px 12px; margin-bottom: 10px; border-radius: 4px; font-size: 13px; }
    
        /* header clone used by DataTables scrolling */
.dataTables_scrollHead table.dataTable thead th {
    background: #005BAC;
    color: white;
    padding: 10px;
    white-space: nowrap;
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">WORK ORDER CANCEL</span>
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

    <div class="right_col wo-page" role="main">
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">

                        <div style="text-align: center; margin-top: 10px;">
                            <span id="woMsg"></span>
                        </div>

                        <!-- GRID (filled from the handler) -->
                        <div style="margin-top: 10px;">
    <table id="tblWO" class="MOT" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th>S.NO</th>
                                        <th>WO NO</th>
                                        <th>BOM NO</th>
                                        <th>ITEM NO</th>
                                        <th>ITEM NAME</th>
                                        <th>QTY TO PRODUCE</th>
                                        <th>DEPARTMENT</th>
                                        <th>WO STATUS</th>
                                        <th>CURRENT STAGE</th>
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

    <%-- ================= Cancel popup (small) ================= --%>
    <div class="modal fade" id="cancelModal" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Cancel Work Order</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close" style="color:white;">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>

                <div class="modal-body">
                    <div id="popupError" class="cwo-error"></div>

                    <div class="cwo-grid">
                        <div class="cwo-item">
                            <label>WO No</label>
                            <span id="popWO" class="cwo-val"></span>
                        </div>
                        <div class="cwo-item">
                            <label>Current Stage</label>
                            <span id="popStage" class="cwo-val"></span>
                        </div>
                        <div class="cwo-item cwo-full">
                            <label>Item</label>
                            <span id="popItem" class="cwo-val"></span>
                        </div>
                    </div>

                    <div class="cwo-info">
                        <b>Cancelling will:</b>
                        <ul id="popRevert"></ul>
                    </div>

                    <div id="popIssuedWrap" style="display: none;">
                        <table class="MOT table table-sm table-bordered" style="text-align: center;">
                            <caption>Material going back to stock</caption>
                            <thead>
                                <tr><th>Part No</th><th>Part Name</th><th>Qty</th></tr>
                            </thead>
                            <tbody id="popIssued"></tbody>
                        </table>
                    </div>

                    <div class="form-group" style="margin-top: 8px">
                        <label style="font-size: 13px; margin-bottom: 2px;">Cancel Reason (optional)</label>
                        <textarea id="txtReason" rows="2" maxlength="500" class="form-control" style="height: 60px; resize: none;"></textarea>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">No</button>
                    <button type="button" class="btn btn-danger" id="btnConfirm">Yes, Cancel Work Order</button>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        var HANDLER_URL = '<%= ResolveUrl("WorkOrderCancelHandler.ashx") %>';
        var LOGIN_URL = '<%= ResolveUrl("~/Login.aspx") %>';

        var dt = null;          // DataTable instance
        var currentWO = null;   // work order shown in the popup
        var msgTimer = null;

        // ---------- helpers ----------
        function esc(v) {
            return $('<div/>').text(v == null ? '' : String(v)).html();
        }

        function showMsg(text, ok) {
            var $m = $('#woMsg');
            clearTimeout(msgTimer);
            $m.stop(true, true).text(text).css('color', ok ? 'green' : 'red').show();
            msgTimer = setTimeout(function () { $m.fadeOut(); }, 5000);
        }

        function showPopupError(text) {
            $('#popupError').text(text).show();
        }

        // one place that calls the handler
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

        // ---------- grid ----------
        function initGrid() {
            dt = $('#tblWO').DataTable({
                data: [],
                autoWidth: false,
                deferRender: true,
                lengthChange: true,
                lengthMenu: [[10, 15, -1], [10, 15, 'All']],
                searching: true,
                ordering: true,
                paging: true,
                order: [],
                scrollY: '400px',        // placeholder, resized to 10 rows after each draw
                scrollX: true,
                scrollCollapse: true,
                language: { emptyTable: 'No Records Found' },
                columns: [
                    { data: null, orderable: false, searchable: false, defaultContent: '' },
                    { data: 'woNo' },
                    { data: 'bomNo' },
                    { data: 'itemNo' },
                    { data: 'itemName' },
                    { data: 'qty' },
                    { data: 'department' },
                    { data: 'status' },
                    { data: 'stage' },
                    {
                        data: null, orderable: false, searchable: false,
                        render: function (d, type, row) {
                            if (row.canCancel) {
                                return '<a href="javascript:;" class="cwo-x" data-wo="' + esc(row.woNo) +
                                    '" title="Cancel Work Order"><i class="fa fa-times"></i></a>';
                            }
                            if (row.stage === 'Production Done') {
                                return '<span class="cwo-locked" title="Production is already done">Assembled</span>';
                            }
                            return '';
                        }
                    }
                ],
                createdRow: function (row) { $(row).find('td').css('text-align', 'center'); }
            });
            dt.on('draw.dt', function () { fitTenRows(); });
            // running serial number (follows sort / search)
            dt.on('order.dt search.dt draw.dt', function () {
                dt.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
                    cell.innerHTML = i + 1;
                });
            });
        }

        // Make the scroll area exactly 10 rows tall; extra rows scroll inside the grid
        function fitTenRows() {
            var rows = $('#tblWO tbody tr');
            var h = 0;
            for (var i = 0; i < Math.min(10, rows.length); i++) {
                h += rows[i].offsetHeight;
            }
            if (h > 0) {
                $('#tblWO').closest('.dataTables_scrollBody').css({
                    'max-height': (h + 1) + 'px'
                });
            }
            if (dt) { dt.columns.adjust(); }
        }

        function loadGrid() {
            callHandler({ action: 'list' }, function (res) {
                dt.clear().rows.add(res.data || []).draw(false);
            }, function (msg) {
                showMsg(msg, false);
            });
        }

        // ---------- X clicked: open popup ----------
        $(document).on('click', '.cwo-x', function () {
            var wo = $(this).attr('data-wo');
            $('#popupError').hide().text('');

            callHandler({ action: 'details', wo: wo }, function (res) {
                var d = res.data;
                currentWO = d.woNo;

                $('#popWO').text(d.woNo);
                $('#popStage').text(d.stage);
                $('#popItem').text(d.item);

                var li = '';
                $.each(d.revertLines, function (i, t) { li += '<li>' + esc(t) + '</li>'; });
                $('#popRevert').html(li);

                if (d.issues && d.issues.length > 0) {
                    var tr = '';
                    $.each(d.issues, function (i, x) {
                        tr += '<tr><td>' + esc(x.partNo) + '</td><td>' + esc(x.partName) + '</td><td>' + esc(x.qty) + '</td></tr>';
                    });
                    $('#popIssued').html(tr);
                    $('#popIssuedWrap').show();
                } else {
                    $('#popIssued').empty();
                    $('#popIssuedWrap').hide();
                }

                $('#txtReason').val('');
                $('#btnConfirm').prop('disabled', false);
                $('#cancelModal').modal('show');
            }, function (msg) {
                showMsg(msg, false);
                loadGrid();   // stage may have changed since the grid was loaded
            });
        });

        // ---------- Yes, Cancel ----------
        $('#btnConfirm').on('click', function () {
            if (!currentWO) { return; }
            var $btn = $(this);
            $btn.prop('disabled', true);   // stops double clicks
            $('#popupError').hide().text('');

            callHandler({ action: 'cancel', wo: currentWO, reason: $('#txtReason').val() }, function (res) {
                $('#cancelModal').modal('hide');
                currentWO = null;
                showMsg(res.message, true);
                loadGrid();
            }, function (msg) {
                $btn.prop('disabled', false);
                showPopupError(msg);
            });
        });

        // ---------- start ----------
        $(document).ready(function () {
            initGrid();
            loadGrid();
        });
    </script>
</asp:Content>