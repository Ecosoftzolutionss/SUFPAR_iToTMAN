<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RoyalEnfieldPacking.aspx.cs" Inherits="IERP.RoyalEnfieldPacking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">

    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <style>
        @page {
            size: portrait;
            margin: 0;
        }
        @media print {
            @page {
                size: portrait;
                margin: 0;
            }
        }
        .SaveButton { background: #005BAC; color: white; }
        .ClearButton { background: #000; color: white; }
        .ScanBox { width: 100%; font-size: 28px; padding: 14px; text-align: center; font-weight: 600; height: 40px; }

        table.MOT {
            width: 100% !important;
            border-collapse: collapse;
            background: #fff;
        }
        table.MOT thead th {
            background: #005BAC !important;
            color: #fff !important;
            text-align: center !important;
            padding: 10px 8px !important;
            font-weight: 600;
            border: 0 !important;
            vertical-align: middle;
        }
        table.MOT tbody td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 8px !important;
            border-top: 1px solid #e3e3e3 !important;
        }
        table.MOT tbody tr:hover { background: #f2f7fc; }

        .btnPrint {
            display: inline-block;
            padding: 4px 12px;
            color: #28a745;
            font-size: 20px;
            cursor: pointer;
            text-decoration: none;
            transition: transform .15s, color .15s;
        }
        .btnPrint:hover { color: #1e7e34; transform: scale(1.2); text-decoration: none; }

        #GridMainPacking_wrapper { width: 100%; }
        #GridMainPacking_wrapper .dataTables_length,
        #GridMainPacking_wrapper .dataTables_filter { margin-bottom: 12px; }
        #GridMainPacking_wrapper .dataTables_filter { text-align: right; }
        #GridMainPacking_wrapper .dataTables_filter input {
            margin-left: 6px; padding: 4px 8px; border: 1px solid #ccc; border-radius: 3px; width: 200px;
        }
        #GridMainPacking_wrapper .dataTables_length select {
            padding: 3px 6px; border: 1px solid #ccc; border-radius: 3px;
        }
        #GridMainPacking_wrapper .dataTables_info { padding-top: 14px; }
        #GridMainPacking_wrapper .dataTables_paginate { padding-top: 10px; text-align: right; }
        #GridMainPacking_wrapper .dataTables_paginate .paginate_button {
            display: inline-block;
            min-width: 34px;
            padding: 5px 10px;
            margin-left: 3px;
            text-align: center;
            border: 1px solid #ddd;
            border-radius: 3px;
            background: #fff;
            color: #005BAC !important;
            cursor: pointer;
        }
        #GridMainPacking_wrapper .dataTables_paginate .paginate_button:hover { background: #e9f2fb; }
        #GridMainPacking_wrapper .dataTables_paginate .paginate_button.current {
            background: #005BAC; color: #fff !important; border-color: #005BAC;
        }
        #GridMainPacking_wrapper .dataTables_paginate .paginate_button.disabled {
            color: #999 !important; cursor: default; background: #f7f7f7;
        }
        #GridMainPacking_wrapper table.dataTable { margin: 0 !important; }

        /* Fallback popup that shows the label PDF (Print / Save) */
        #pdfOverlay {
            display: none;
            position: fixed;
            top: 0; left: 0; right: 0; bottom: 0;
            background: rgba(0, 0, 0, 0.6);
            z-index: 99999;
        }
        #pdfOverlay .pdfBox {
            position: absolute;
            top: 3%; left: 5%;
            width: 90%; height: 94%;
            background: #fff;
            border-radius: 6px;
            display: flex;
            flex-direction: column;
            box-shadow: 0 8px 30px rgba(0, 0, 0, 0.4);
        }
        #pdfOverlay .pdfHead {
            padding: 10px 14px;
            background: #005BAC;
            color: #fff;
            border-radius: 6px 6px 0 0;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        #pdfOverlay .pdfHead .pdfTitle { font-size: 16px; font-weight: 600; }
        #pdfOverlay .pdfBtns .btn { margin-left: 6px; }
        #pdfOverlay .pdfNote {
            padding: 6px 14px;
            font-size: 13px;
            color: #b02a37;
            background: #fff3f3;
            border-bottom: 1px solid #f1c5c5;
            white-space: pre-line;
        }
        #pdfOverlay iframe { flex: 1; width: 100%; border: 0; }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">KIT Packing</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
                            <span id="lbusername" style="color: #28a745"></span>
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
                            <div class="col-md-12">
                                <span id="lblDetectedFgPart" style="font-size: 18px; font-weight: 600; color: #005BAC; display: none;"></span>
                            </div>
                        </div>

                        <div id="pnlScan">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label class="required">Scan Input Part</label>
                                        <input type="text" id="txtScan" class="form-control ScanBox" autocomplete="off" />
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-12">
                                    <span id="lblScanAlert" style="font-size: 16px; font-weight: 600; color: red; display: none;"></span>
                                </div>
                            </div>

                            <div class="row" style="margin-bottom: 20px; margin-top: 10px;">
                                <div class="col-md-12">
                                    <table id="GridPacking" class="mydatagrid MOT">
                                        <thead>
                                            <tr>
                                                <th>S.No</th>
                                                <th>Running No</th>
                                                <th>Input Part No</th>
                                                <th>Scanned Qty</th>
                                                <th>Usage</th>
                                            </tr>
                                        </thead>
                                        <tbody></tbody>
                                    </table>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-12" style="text-align: center;">
                                    <button type="button" id="btnSavePacking" class="btn SaveButton btn1" style="display: none;">Save</button>
                                    <button type="button" id="btnClearPacking" class="btn ClearButton btn1">Clear</button>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-12">
                                <span id="lblFgLockAlert" style="font-size: 16px; font-weight: 600; color: red; display: none;"></span>
                            </div>
                        </div>

                        <%-- Shows the printer that was used for the last label print & Printer Setup (Top Right End) --%>
                        <div class="row" style="margin-bottom: 12px; align-items: center;">
                            <div class="col-md-4">
                                <span id="lblPrinterName" style="font-size: 14px; font-weight: 600; color: #28a745;"></span>
                            </div>
                            <div class="col-md-8 text-right" style="display: flex; justify-content: flex-end; align-items: center; gap: 10px;">
                                <span id="lblCurrentPrinterDisplay" style="font-size: 13px; font-weight: 600; color: #005BAC; background: #e8f4fd; padding: 6px 14px; border-radius: 4px; border: 1px solid #b8daff;"></span>
                                <a href="<%= ResolveUrl("~/RoyalEnfieldPackingHandler.ashx?action=download_agent") %>" class="btn btn-default btn-sm" download="EcosoftPrinterSetup.exe" title="Download Print Application for this PC">
                                    <i class="fa fa-download"></i> Download 1-Click Setup (.exe)
                                </a>
                                <button type="button" id="btnOpenPrinterSetup" class="btn btn-primary btn-sm" style="background: #005BAC; border-color: #005BAC; font-weight: 600; padding: 6px 14px;">
                                    <i class="fa fa-cog"></i> Printer Setup
                                </button>
                            </div>
                        </div>

                        <div class="row" style="margin-top: 20px;">
                            <div class="col-md-12">
                                <table id="GridMainPacking" class="mydatagrid MOT">
                                    <thead>
                                        <tr>
                                            <th>S.No</th>
                                            <th>KIT Packing No</th>
                                            <th>Output Part No</th>
                                            <th>Qty</th>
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
    </div>

    <%-- Fallback popup (shown only when silent agent print is not possible) --%>
    <div id="pdfOverlay">
        <div class="pdfBox">
            <div class="pdfHead">
                <span class="pdfTitle">Label Preview - Print or Save</span>
                <span class="pdfBtns">
                    <button type="button" id="btnPdfPrint" class="btn btn-light btn-sm"><i class="fa fa-print"></i> Print</button>
                    <a id="lnkPdfSave" class="btn btn-success btn-sm" href="#" download="label.pdf"><i class="fa fa-download"></i> Save PDF</a>
                    <button type="button" id="btnPdfClose" class="btn btn-dark btn-sm"><i class="fa fa-times"></i> Close</button>
                </span>
            </div>
            <div id="pdfNote" class="pdfNote" style="display: none;"></div>
            <iframe id="pdfFrame" title="Label PDF"></iframe>
        </div>
    </div>

    <%-- Ecosoft Direct Print: Printer Setup Modal --%>
    <div id="printerSetupModal" style="display: none; position: fixed; z-index: 10001; left: 0; top: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.55); align-items: center; justify-content: center;">
        <div style="background: #fff; width: 500px; max-width: 92%; border-radius: 8px; box-shadow: 0 10px 30px rgba(0,0,0,0.4); overflow: hidden; font-family: inherit;">
            <div style="background: #005BAC; color: #fff; padding: 12px 18px; display: flex; align-items: center; justify-content: space-between;">
                <div>
                    <div style="font-size: 11px; text-transform: uppercase; letter-spacing: 1px; opacity: 0.85;">Ecosoft Direct Print</div>
                    <div style="font-size: 16px; font-weight: 600;">Printer Setup (One-Time Configuration)</div>
                </div>
                <button type="button" id="btnClosePrinterSetup" style="background: none; border: none; color: #fff; font-size: 24px; cursor: pointer; line-height: 1;">&times;</button>
            </div>
            <div style="padding: 20px;">
                <p style="font-size: 13px; color: #555; margin-bottom: 15px;">
                    Select your Windows printer queue. This setting is saved directly in your <b>browser cookies</b> on this computer and will be used automatically whenever you click Print.
                </p>
                <div class="form-group" style="margin-bottom: 15px;">
                    <label style="font-weight: 600; font-size: 13px; margin-bottom: 6px; display: block;">Windows Physical Printer</label>
                    <div style="display: flex; gap: 8px;">
                        <select id="ddlPrinterQueue" class="form-control" style="flex: 1; height: 38px;">
                            <option value="">-- Loading Printers... --</option>
                        </select>
                        <button type="button" id="btnRefreshPrinters" class="btn btn-default btn-sm" title="Refresh Printer List" style="height: 38px; padding: 0 12px;">
                            <i class="fa fa-refresh"></i> Refresh
                        </button>
                    </div>
                    <small style="color: #888; display: block; margin-top: 5px;">File and PDF printers are excluded. Physical printers only.</small>
                </div>
                <div id="printerSetupNotice" style="display: none; padding: 8px 12px; border-radius: 4px; font-size: 12px; margin-bottom: 12px;"></div>
                <div style="text-align: right; margin-top: 20px; display: flex; justify-content: flex-end; gap: 8px;">
                    <button type="button" id="btnCancelPrinterSetup" class="btn btn-default" style="padding: 6px 16px;">Cancel</button>
                    <button type="button" id="btnSavePrinterSetup" class="btn btn-success" style="padding: 6px 20px;">
                        <i class="fa fa-save"></i> Save Printer Settings
                    </button>
                </div>
            </div>
        </div>
    </div>

    <%-- Ecosoft Direct Print: Service Setup / Install Modal --%>
    <div id="serviceInstallModal" style="display: none; position: fixed; z-index: 10002; left: 0; top: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.6); align-items: center; justify-content: center;">
        <div style="background: #fff; width: 540px; max-width: 92%; border-radius: 8px; box-shadow: 0 12px 35px rgba(0,0,0,0.45); overflow: hidden; font-family: inherit;">
            <div style="background: #d9534f; color: #fff; padding: 12px 18px; display: flex; align-items: center; justify-content: space-between;">
                <div>
                    <div style="font-size: 11px; text-transform: uppercase; letter-spacing: 1px; opacity: 0.9;">Ecosoft Direct Print</div>
                    <div style="font-size: 16px; font-weight: 600;">Direct Print Service Not Running</div>
                </div>
                <button type="button" id="btnCloseServiceInstall" style="background: none; border: none; color: #fff; font-size: 24px; cursor: pointer; line-height: 1;">&times;</button>
            </div>
            <div style="padding: 20px;">
                <p style="font-size: 13px; color: #333; margin-bottom: 12px;">
                    To print directly to your physical printer without opening the browser print dialog, the <b>Ecosoft Direct Print Service</b> must be running on this PC.
                </p>
                <div style="background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 6px; padding: 14px; margin-bottom: 15px; font-size: 13px;">
                    <b>1-Click Auto Setup (No Unzipping Required):</b>
                    <ol style="margin-top: 8px; margin-bottom: 0; padding-left: 20px; line-height: 1.8;">
                        <li>Click the green <b>Download 1-Click Setup (.exe)</b> button below.</li>
                        <li>Click the downloaded <b>EcosoftPrinterSetup.exe</b> to run it.</li>
                        <li>It automatically unpacks and starts the silent direct print service on 127.0.0.1:8787.</li>
                    </ol>
                </div>
                <div id="serviceCheckStatus" style="font-size: 13px; padding: 8px 12px; border-radius: 4px; margin-bottom: 15px; display: none;"></div>
                <div style="display: flex; justify-content: space-between; align-items: center; margin-top: 20px; flex-wrap: wrap; gap: 10px;">
                    <a href="<%= ResolveUrl("~/RoyalEnfieldPackingHandler.ashx?action=download_agent") %>" class="btn btn-success" download="EcosoftPrinterSetup.exe" style="font-weight: 600; padding: 8px 20px;">
                        <i class="fa fa-download"></i> 📥 Download 1-Click Printer Setup (.exe)
                    </a>
                    <div style="display: flex; gap: 8px;">
                        <button type="button" id="btnCancelServiceInstall" class="btn btn-default">Close</button>
                        <button type="button" id="btnCheckServiceRunning" class="btn btn-primary" style="background: #005BAC; border-color: #005BAC;">
                            <i class="fa fa-refresh"></i> Check Service Again
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Cookie Consent Bar at Bottom --%>
    <div id="cookieConsentBar" style="display: none; position: fixed; bottom: 0; left: 0; right: 0; background: #1b1e21; color: #fff; padding: 12px 24px; z-index: 10005; box-shadow: 0 -3px 12px rgba(0,0,0,0.3); font-size: 13px; align-items: center; justify-content: space-between; border-top: 2px solid #28a745;">
        <div>
            <i class="fa fa-info-circle" style="color: #17a2b8; font-size: 15px; margin-right: 8px;"></i>
            <span>This application uses browser cookies to store your selected Windows printer on this PC for direct printing.</span>
        </div>
        <div style="display: flex; gap: 10px; align-items: center;">
            <button type="button" id="btnAllowCookies" class="btn btn-success btn-sm" style="font-weight: 600; padding: 6px 18px;">
                <i class="fa fa-check"></i> Allow Cookies
            </button>
        </div>
    </div>

    <script type="text/javascript">
        (function () {
            var HANDLER = '<%= ResolveUrl("~/RoyalEnfieldPackingHandler.ashx") %>';
            var LOGIN = '<%= ResolveUrl("~/Login.aspx") %>';

            // Ecosoft Direct Print Service (Windows Silent Network Printing)
            var ECOSOFT_SERVICE = 'http://127.0.0.1:8787';

            var state = {
                batch: [],
                fgPartNo: null,
                hasSave: false,
                fullyScanned: false,
                queue: [],
                busy: false,
                saving: false,
                ver: 0,
                configuredPrinter: ''
            };

            // ---------- Browser Cookie Helpers ----------
            function setCookie(name, value, days) {
                var expires = "";
                if (days) {
                    var date = new Date();
                    date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
                    expires = "; expires=" + date.toUTCString();
                }
                document.cookie = name + "=" + encodeURIComponent(value || "") + expires + "; path=/; SameSite=Lax";
            }

            function getCookie(name) {
                var nameEQ = name + "=";
                var ca = document.cookie.split(';');
                for (var i = 0; i < ca.length; i++) {
                    var c = ca[i];
                    while (c.charAt(0) === ' ') c = c.substring(1, c.length);
                    if (c.indexOf(nameEQ) === 0) {
                        var raw = c.substring(nameEQ.length, c.length);
                        try {
                            return decodeURIComponent(raw.replace(/\+/g, ' '));
                        } catch (e) {
                            return raw.replace(/\+/g, ' ');
                        }
                    }
                }
                return null;
            }

            function getSavedPrinter() {
                var fromCookie = getCookie('RoyalEnfieldPrinter');
                if (fromCookie) return fromCookie.replace(/\+/g, ' ').trim();
                try {
                    var ls = localStorage.getItem('RoyalEnfieldPrinter') || '';
                    return ls.replace(/\+/g, ' ').trim();
                } catch (e) {
                    return '';
                }
            }

            function updatePrinterDisplay() {
                state.configuredPrinter = getSavedPrinter();
                if (state.configuredPrinter) {
                    $('#lblCurrentPrinterDisplay').html('<i class="fa fa-print" style="color:#28a745;"></i> Active Printer (Cookie): <b style="color:#28a745;">' + esc(state.configuredPrinter) + '</b>');
                } else {
                    $('#lblCurrentPrinterDisplay').html('<i class="fa fa-exclamation-triangle" style="color:#e0a800;"></i> <b style="color:#e0a800;">No Printer Setup (Click "Printer Setup" to configure)</b>');
                }
            }

            var pdfPopupUrl = null; // current blob URL shown in the popup
            var printerNameTimer = null;

            // Shows Print Success message and auto-hides after exactly 2 seconds
            function showPrinterName(name, customMsg) {
                clearTimeout(printerNameTimer);
                var $lbl = $('#lblPrinterName');

                if (!name) {
                    $lbl.stop(true, true).text('').show();
                    return;
                }

                var msg = customMsg || ('Print Success: Sent to ' + esc(name));
                $lbl.stop(true, true)
                    .css({ color: '#28a745', 'font-size': '15px', 'font-weight': '700' })
                    .html('<i class="fa fa-check-circle"></i> ' + msg)
                    .fadeIn(150);

                // Auto-hides in exactly 2 seconds (2000 ms)!
                printerNameTimer = setTimeout(function () {
                    $lbl.fadeOut(300, function () { $lbl.text('').show(); });
                }, 2000);
            }

            // ---------- ajax helper ----------
            function api(action, data) {
                var d = $.Deferred();
                $.ajax({
                    url: HANDLER,
                    type: 'POST',
                    dataType: 'json',
                    data: $.extend({ action: action }, data || {})
                }).done(function (res) {
                    if (res && res.status === 'SESSION') {
                        window.location.href = LOGIN;
                        d.reject();
                        return;
                    }
                    d.resolve(res);
                }).fail(function (xhr) {
                    console.error('API FAIL [' + action + ']', xhr.status, xhr.responseText);
                    d.reject('server');
                });
                return d.promise();
            }

            function esc(s) {
                return $('<div>').text(s == null ? '' : s).html();
            }

            // ---------- alerts ----------
            function showScanAlert(msg, color) {
                $('#lblScanAlert').css('color', color || 'red').text(msg).show();
                $('#txtScan').focus();
            }
            function hideScanAlert() { $('#lblScanAlert').hide().text(''); }
            function showLockAlert(msg) { $('#lblFgLockAlert').text(msg).show(); $('#txtScan').focus(); }
            function hideLockAlert() { $('#lblFgLockAlert').hide().text(''); }

            // ---------- batch grid ----------
            function bindPackingGrid() {
                var html = '';
                if (state.batch.length === 0) {
                    html = '<tr><td colspan="5">No parts scanned</td></tr>';
                }
                for (var i = 0; i < state.batch.length; i++) {
                    var r = state.batch[i];
                    html += '<tr>' +
                        '<td>' + (i + 1) + '</td>' +
                        '<td>' + esc(r.RUNNING_NO) + '</td>' +
                        '<td>' + esc(r.INPART_NO) + '</td>' +
                        '<td>' + esc(r.SCANNED_QTY) + '</td>' +
                        '<td>' + esc(r.USAGE) + '</td>' +
                        '</tr>';
                }
                $('#GridPacking tbody').html(html);
            }

            function updateSaveButton() {
                var show = state.hasSave && state.fullyScanned && state.batch.length > 0;
                $('#btnSavePacking').toggle(show);
            }

            function resetState() {
                state.ver++;
                state.batch = [];
                state.fgPartNo = null;
                state.fullyScanned = false;
                state.queue = [];
                bindPackingGrid();
                hideScanAlert();
                hideLockAlert();
                $('#lblDetectedFgPart').hide().text('');
                $('#btnSavePacking').hide();
            }

            // ---------- main grid ----------
            function loadMainGrid() {
                return api('list').done(function (res) {
                    var $t = $('#GridMainPacking');
                    var keepPage = 0;

                    if ($.fn.DataTable && $.fn.DataTable.isDataTable($t)) {
                        keepPage = $t.DataTable().page();
                        $t.DataTable().destroy();
                    }

                    var rows = (res && res.rows) || [];
                    var html = '';
                    for (var i = 0; i < rows.length; i++) {
                        var r = rows[i];
                        html += '<tr>' +
                            '<td>' + (i + 1) + '</td>' +
                            '<td>' + esc(r.SEMI_PACKING_NO) + '</td>' +
                            '<td>' + esc(r.OUTPART_NO) + '</td>' +
                            '<td>' + esc(r.QTY) + '</td>' +
                            '<td><a href="javascript:;" class="btnPrint" data-id="' + esc(r.ID) + '" title="Print Label"><i class="fa fa-print" aria-hidden="true"></i></a></td>' +
                            '</tr>';
                    }
                    $t.find('tbody').html(html);

                    if ($.fn.DataTable) {
                        var dtb = $t.DataTable({
                            bLengthChange: true,
                            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                            bFilter: true,
                            bSort: true,
                            bPaginate: true,
                            autoWidth: false,
                            order: [],
                            columnDefs: [
                                { targets: 4, orderable: false, searchable: false },
                                { targets: '_all', className: 'dt-center' }
                            ],
                            language: { emptyTable: 'No Records Found' }
                        });
                        if (keepPage > 0) dtb.page(keepPage).draw('page');
                    }
                });
            }

            // ---------- PRINT: IERP Print Agent first, popup (Print / Save) as fallback ----------

            function fetchPdfBlob(fileUrl) {
                return new Promise(function (resolve, reject) {
                    var xhr = new XMLHttpRequest();

                    xhr.open('GET', fileUrl, true);
                    xhr.responseType = 'blob';

                    xhr.onload = function () {
                        if (xhr.status >= 200 && xhr.status < 300) {
                            resolve(xhr.response);
                        } else {
                            reject(new Error('Could not load the label PDF (HTTP ' + xhr.status + ').'));
                        }
                    };

                    xhr.onerror = function () {
                        reject(new Error('Network error while loading the label PDF.'));
                    };

                    xhr.send();
                });
            }

            // Is the local Ecosoft Direct Print Service running?
            function pingEcosoftService() {
                return fetch(ECOSOFT_SERVICE + '/api/identity', { method: 'GET', cache: 'no-store' })
                    .then(function (r) { return r.ok; })
                    .catch(function () { return false; });
            }

            function blobToBase64(blob) {
                return new Promise(function (resolve, reject) {
                    var reader = new FileReader();
                    reader.onloadend = function () {
                        var base64data = (reader.result || '').split(',')[1] || '';
                        resolve(base64data);
                    };
                    reader.onerror = reject;
                    reader.readAsDataURL(blob);
                });
            }

            // Print via Ecosoft Direct Print Service (Direct in-memory Base64, Portrait default)
            function printViaEcosoft(pdfBase64, printer, fullPdfUrl) {
                var payload = {
                    pdfBase64: pdfBase64,
                    pdfUrl: fullPdfUrl || null,
                    printer: printer,
                    landscape: false,
                    orientation: 'portrait',
                    jobId: 're-' + Date.now() + '-' + Math.random().toString(36).substring(2, 8)
                };

                fetch(ECOSOFT_SERVICE + '/api/print', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                })
                .then(function (r) { return r.json(); })
                .then(function (res) {
                    if (res.status === 'OK' || !res.error) {
                        showPrinterName(printer, 'Print Success: Sent to ' + esc(printer));
                    } else {
                        throw new Error(res.error || res.message || 'Direct print failed.');
                    }
                })
                .catch(function (err) {
                    console.error('Ecosoft silent print failed:', err);
                    alert('Direct print to ' + printer + ' failed: ' + err.message);
                });
            }

            // Auto-activate & ensure Direct Print Service is running
            function ensureServiceRunning() {
                return pingEcosoftService().then(function (up) {
                    if (up) return true;

                    // Automatically trigger service activation!
                    showPrinterName('Starting Direct Print Service...');
                    api('activate_service');
                    try { window.location.href = 'ecosoftprint://start'; } catch (e) { }

                    // Poll every 500ms for up to 6 seconds
                    var tries = 0;
                    return new Promise(function (resolve) {
                        var interval = setInterval(function () {
                            pingEcosoftService().then(function (ready) {
                                if (ready) {
                                    clearInterval(interval);
                                    resolve(true);
                                } else if (++tries >= 12) {
                                    clearInterval(interval);
                                    resolve(false);
                                }
                            });
                        }, 500);
                    });
                });
            }

            // Modals: Printer Setup & Service Setup
            function openPrinterSetupModal() {
                $('#printerSetupNotice').hide().text('');
                $('#printerSetupModal').css('display', 'flex');
                loadPrinterList();
            }

            function closePrinterSetupModal() {
                $('#printerSetupModal').hide();
            }

            function loadPrinterList() {
                var $ddl = $('#ddlPrinterQueue');
                $ddl.html('<option value="">-- Detecting Physical Printers... --</option>').prop('disabled', true);
                $('#btnSavePrinterSetup').prop('disabled', true);

                ensureServiceRunning().then(function (online) {
                    if (!online) {
                        $ddl.html('<option value="">-- Could not connect to Direct Print Service --</option>');
                        $('#printerSetupNotice').css({ background: '#f8d7da', color: '#721c24' })
                            .html('⚠️ Direct Print Service is not responding on 127.0.0.1:8787.<br/>' +
                                  'Please install or run the print application on this PC.<br/>' +
                                  '<a href="<%= ResolveUrl("~/RoyalEnfieldPackingHandler.ashx?action=download_agent") %>" class="btn btn-warning btn-xs" style="margin-top:6px; color:#212529;" download="EcosoftPrinterSetup.exe">' +
                                  '<i class="fa fa-download"></i> 📥 Download 1-Click Printer Setup (.exe)</a>').show();
                        return;
                    }

                    fetch(ECOSOFT_SERVICE + '/api/printers', { method: 'GET', cache: 'no-store' })
                        .then(function (r) { return r.json(); })
                        .then(function (data) {
                            var printers = (data && data.printers) || [];
                            if (printers.length === 0) {
                                $ddl.html('<option value="">-- No Physical Printers Detected --</option>');
                                $('#printerSetupNotice').css({ background: '#fff3cd', color: '#856404' })
                                    .text('No physical printer queue found. Please check your Windows printer installation and click Refresh.').show();
                            } else {
                                var options = '<option value="">-- Select a Printer --</option>';
                                for (var i = 0; i < printers.length; i++) {
                                    var p = printers[i];
                                    var sel = (p === state.configuredPrinter) ? ' selected="selected"' : '';
                                    options += '<option value="' + esc(p) + '"' + sel + '>' + esc(p) + '</option>';
                                }
                                $ddl.html(options).prop('disabled', false);
                                $('#btnSavePrinterSetup').prop('disabled', false);
                            }
                        })
                        .catch(function (err) {
                            console.error('Failed to load printers from Ecosoft service:', err);
                        });
                });
            }

            function openServiceInstallModal() {
                $('#serviceCheckStatus').hide();
                $('#serviceInstallModal').css('display', 'flex');
            }

            function closeServiceInstallModal() {
                $('#serviceInstallModal').hide();
            }

            // Fallback popup. Shows the label PDF with Print and Save PDF buttons.
            function showPdfPopup(blob, fileUrl, reason) {
                closePdfPopup();

                var pdfBlob = blob.type === 'application/pdf' ? blob : new Blob([blob], { type: 'application/pdf' });
                pdfPopupUrl = URL.createObjectURL(pdfBlob);

                var fileName = (fileUrl || '').split('?')[0].split('/').pop() || 'label.pdf';

                $('#lnkPdfSave').attr({ href: pdfPopupUrl, download: fileName });
                $('#pdfFrame').attr('src', pdfPopupUrl);

                if (reason) {
                    $('#pdfNote').text('Silent print was not possible: ' + reason + '\nUse Print or Save PDF below.').show();
                } else {
                    $('#pdfNote').hide().text('');
                }

                $('#pdfOverlay').show();
            }

            function closePdfPopup() {
                $('#pdfOverlay').hide();
                $('#pdfFrame').attr('src', 'about:blank');
                if (pdfPopupUrl) {
                    URL.revokeObjectURL(pdfPopupUrl);
                    pdfPopupUrl = null;
                }
                $('#txtScan').focus();
            }

            // Silent auto-print via Ecosoft Direct Print Service
            function autoPrint(fileUrl) {
                if (!state.configuredPrinter) {
                    alert('There is no printer setup, please setup printer.');
                    openPrinterSetupModal();
                    return;
                }
                pingEcosoftService().then(function (online) {
                    if (!online) {
                        openServiceInstallModal();
                        return;
                    }
                    var fullPdfUrl = window.location.origin + fileUrl;
                    printViaEcosoft(fullPdfUrl, state.configuredPrinter, fileUrl);
                });
            }

            // ---------- scan (sequential queue) ----------
            function enqueueScan(raw) {
                state.queue.push(raw);
                processQueue();
            }

            function processQueue() {
                if (state.busy || state.queue.length === 0) return;
                state.busy = true;
                var raw = state.queue.shift();
                doScan(raw).always(function () {
                    state.busy = false;
                    processQueue();
                });
            }

            function doScan(raw) {
                hideScanAlert();

                if (state.saving) return $.Deferred().resolve().promise();

                var idx = raw.indexOf(' ');
                if (idx < 1) {
                    showScanAlert('Invalid scan format. Expected: <RunningNo> <PartNo>');
                    return $.Deferred().resolve().promise();
                }
                var runningNo = $.trim(raw.substring(0, idx));
                var partNo = $.trim(raw.substring(idx + 1));
                var ver = state.ver;

                return api('scan', {
                    runningNo: runningNo,
                    partNo: partNo,
                    fgPartNo: state.fgPartNo || '',
                    batch: JSON.stringify(state.batch)
                }).done(function (res) {
                    if (ver !== state.ver) return;

                    if (res.fgPartNo && !state.fgPartNo) {
                        state.fgPartNo = res.fgPartNo;
                        $('#lblDetectedFgPart').text('FG Part No (auto-detected): ' + res.fgPartNo).show();
                        hideLockAlert();
                    }

                    if (res.status === 'OK') {
                        state.batch.push({
                            RUNNING_NO: runningNo,
                            INPART_NO: partNo,
                            SCANNED_QTY: 1,
                            USAGE: res.usage
                        });
                        state.fullyScanned = !!res.fullyScanned;
                        bindPackingGrid();
                        updateSaveButton();
                        $('#txtScan').focus();
                    } else if (res.status === 'LOCKED') {
                        showLockAlert(res.message);
                    } else {
                        showScanAlert(res.message);
                    }
                }).fail(function (e) {
                    if (e === 'server') showScanAlert('Server error while scanning. Please try again.');
                });
            }

            function flushScan() {
                var v = $.trim($('#txtScan').val());
                $('#txtScan').val('');
                if (v.length > 0) enqueueScan(v);
                $('#txtScan').focus();
            }

            // ---------- events ----------
            $(function () {
                var timer = null;

                $('#txtScan').on('input', function () {
                    clearTimeout(timer);
                    timer = setTimeout(flushScan, 300);
                }).on('keydown', function (e) {
                    if (e.which === 13) {
                        e.preventDefault();
                        clearTimeout(timer);
                        flushScan();
                    }
                });

                $('#btnSavePacking').on('click', function () {
                    if (state.saving || state.busy || state.queue.length > 0) return;

                    if (state.batch.length === 0) {
                        showScanAlert('Please scan at least one part before saving.');
                        return;
                    }
                    if (!state.fgPartNo) {
                        showScanAlert('No FG Part detected yet. Please scan a part first.');
                        return;
                    }

                    state.saving = true;
                    $('#btnSavePacking').hide();

                    api('save', {
                        fgPartNo: state.fgPartNo,
                        batch: JSON.stringify(state.batch)
                    }).done(function (res) {
                        if (res.status === 'OK') {
                            resetState();
                            loadMainGrid();
                            showScanAlert(res.message, 'green');
                        } else {
                            showScanAlert(res.message);
                            updateSaveButton();
                        }
                    }).fail(function (e) {
                        if (e === 'server') showScanAlert('Server error while saving. Please try again.');
                        updateSaveButton();
                    }).always(function () {
                        state.saving = false;
                        $('#txtScan').focus();
                    });
                });

                $('#btnClearPacking').on('click', function () {
                    resetState();
                    $('#txtScan').val('').focus();
                });

                // popup buttons
                $('#btnPdfPrint').on('click', function () {
                    var frame = document.getElementById('pdfFrame');
                    try {
                        frame.contentWindow.focus();
                        frame.contentWindow.print();
                    } catch (e) {
                        console.error('Popup print failed:', e);
                        alert('Could not open the print dialog. Use the print icon inside the PDF viewer, or click Save PDF.');
                    }
                });
                $('#btnPdfClose').on('click', closePdfPopup);

                // Printer setup modal triggers
                $('#btnOpenPrinterSetup').on('click', openPrinterSetupModal);
                $('#btnClosePrinterSetup, #btnCancelPrinterSetup').on('click', closePrinterSetupModal);
                $('#btnRefreshPrinters').on('click', loadPrinterList);

                $('#btnSavePrinterSetup').on('click', function () {
                    var selected = $('#ddlPrinterQueue').val();
                    if (!selected) {
                        alert('Please select a printer from the list.');
                        return;
                    }

                    // Save directly into Browser Cookies (365 days) and localStorage (NO Web.config)
                    setCookie('RoyalEnfieldPrinter', selected, 365);
                    setCookie('PackingPrinter', selected, 365);
                    try { 
                        localStorage.setItem('RoyalEnfieldPrinter', selected);
                        localStorage.setItem('PackingPrinter', selected);
                    } catch (e) { }

                    state.configuredPrinter = selected;
                    updatePrinterDisplay();
                    closePrinterSetupModal();

                    // Print Success / Saved message auto-hides in exactly 2 seconds!
                    showPrinterName(selected, 'Printer saved to cookies: ' + esc(selected));

                    // Background sync cookies with server
                    api('save_printer_setup', { printer: selected });
                });

                // Service install modal triggers
                $('#btnCloseServiceInstall, #btnCancelServiceInstall').on('click', closeServiceInstallModal);
                $('#btnCheckServiceRunning').on('click', function () {
                    var $st = $('#serviceCheckStatus');
                    $st.css({ background: '#e2e3e5', color: '#383d41' }).text('Checking 127.0.0.1:8787...').show();
                    pingEcosoftService().then(function (up) {
                        if (up) {
                            $st.css({ background: '#d4edda', color: '#155724' }).text('✅ Direct Print Service is running and connected!').show();
                            setTimeout(function () { closeServiceInstallModal(); }, 1200);
                        } else {
                            $st.css({ background: '#f8d7da', color: '#721c24' }).text('❌ Service still not detected. Please run Start.cmd and try again.').show();
                        }
                    });
                });

                // Cookie Consent Bar trigger
                $('#btnAllowCookies').on('click', function () {
                    setCookie('CookieConsentAllowed', 'true', 365);
                    $('#cookieConsentBar').fadeOut(300);
                });

                // Print icon -> Direct silent print via Ecosoft Direct Print Service
                $(document).on('click', '.btnPrint', function () {
                    var id = $(this).attr('data-id');

                    // 1. Check if printer is setup in Browser Cookies
                    state.configuredPrinter = getSavedPrinter();
                    if (!state.configuredPrinter) {
                        alert('There is no printer setup, please setup printer.');
                        openPrinterSetupModal();
                        return;
                    }

                    // 2. Auto-activate & ensure Direct Print service is running on this PC
                    ensureServiceRunning().then(function (online) {
                        if (!online) {
                            openServiceInstallModal();
                            return;
                        }

                        // 3. Generate label and print silently
                        api('print', { id: id, printer: state.configuredPrinter }).done(function (res) {
                            if (res.status === 'NO_PRINTER_SETUP') {
                                alert('There is no printer setup, please setup printer.');
                                openPrinterSetupModal();
                                return;
                            }
                            if (res.status !== 'OK') {
                                alert(res.message || 'Error generating label.');
                                return;
                            }
                            if (res.pdfBase64) {
                                printViaEcosoft(res.pdfBase64, state.configuredPrinter);
                            } else if (res.fileUrl) {
                                var fullPdfUrl = window.location.origin + res.fileUrl;
                                printViaEcosoft(null, state.configuredPrinter, fullPdfUrl);
                            }
                            loadMainGrid();
                        }).fail(function (e) {
                            if (e === 'server') alert('An error occurred while generating the label. Please try again later.');
                        });
                    });
                });

                // Page load
                resetState();
                loadMainGrid().fail(function (e) {
                    if (e === 'server') alert('Grid load failed. Check the browser console (F12) and the Network tab for details.');
                });

                // Check Cookie Consent Banner
                if (!getCookie('CookieConsentAllowed')) {
                    $('#cookieConsentBar').css('display', 'flex');
                }

                // Initialize printer from Cookie
                state.configuredPrinter = getSavedPrinter();
                updatePrinterDisplay();

                api('init').done(function (res) {
                    $('#lbusername').text(res.userName || '');
                    state.hasSave = !!res.hasSavePrivilege;
                    // If cookie has printer, prioritize cookie, otherwise fallback to server
                    if (!state.configuredPrinter && res.configuredPrinter) {
                        state.configuredPrinter = res.configuredPrinter;
                        setCookie('RoyalEnfieldPrinter', res.configuredPrinter, 365);
                    }
                    updatePrinterDisplay();
                    $('#txtScan').focus();
                });
            });
        })();
    </script>
</asp:Content>
