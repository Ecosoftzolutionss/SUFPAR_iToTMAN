<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PACKING.aspx.cs" Inherits="IERP.PACKING" %>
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
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 3 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 3 seconds
        });
    </script>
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
        @keyframes blink {
            0% {
                opacity: 1;
                color: red;
            }
            50% {
                opacity: 0;
                color: red;
            }
            100% {
                opacity: 1;
                color: red;
            }
        }
        .blinking-text {
            animation: blink 1s infinite;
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
        /* side-by-side layout for the mode checkboxes */
        .mode-checkbox-row {
            display: flex;
            flex-direction: row;
            align-items: center;
            flex-wrap: wrap;
            gap: 30px;
        }
        .mode-checkbox-row .form-control-static {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            width: auto;
            margin: 0;
        }
        label {
            margin-bottom: 0 !important;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">CONTAINER PACKING</span>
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
            <div style="margin-bottom: 15px;" class="col-lg-12">
                <asp:TextBox ID="txtScan" runat="server" CssClass="form-control" style="height: 85px;"
                             placeholder="Regular Packing - Scan Unique Barcode here"
                             AutoPostBack="true"
                             OnTextChanged="txtScan_TextChanged"></asp:TextBox>
            </div>
<%-- both mode checkboxes sit in one row (side by side) --%>
<div style="margin-bottom: 15px;" class="col-lg-12 mode-checkbox-row">
    <asp:CheckBox ID="chkManual" runat="server" Text=" Manual Entry Mode (Generates SUFPKG Serial)" 
                  AutoPostBack="true" OnCheckedChanged="chkManual_CheckedChanged" 
                  CssClass="form-control-static" Font-Bold="true" />
    <%-- Royal Enfield Scan mode - reuses txtScan, but treats the scanned value as
         "<SEMI_PACKING_NO> <PART_NO>" parsed directly from the label instead of a raw barcode --%>
    <asp:CheckBox ID="chkRoyalEnfield" runat="server" Text="(KIT Packing Label)" 
                  AutoPostBack="true" OnCheckedChanged="chkRoyalEnfield_CheckedChanged" 
                  CssClass="form-control-static" Font-Bold="true" />

    <asp:CheckBox ID="chkLear" runat="server" Text="Lear" 
              AutoPostBack="true" OnCheckedChanged="chkLear_CheckedChanged"
              CssClass="form-control-static" Font-Bold="true"  />
</div>
<div style="margin-bottom: 15px;" class="col-lg-12">
    <asp:TextBox ID="txtManualPartNo" runat="server" CssClass="form-control" 
                 placeholder="Manual Scanning - Enter Part No Manually (Press Enter)" 
                 AutoPostBack="true" OnTextChanged="txtManualPartNo_TextChanged" 
                 Visible="false" style="height: 85px; font-size: 20px;"></asp:TextBox>
</div>
            <br />
            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
            <%-- Ecosoft Direct Print: Active Printer Bar & Setup Button (Top Right End) --%>
            <div class="col-lg-12" style="display: flex; justify-content: flex-end; align-items: center; margin-bottom: 12px; flex-wrap: wrap; gap: 10px;">
                <span id="lblPrinterName" style="font-size: 14px; font-weight: 600; color: #28a745; margin-right: auto;"></span>
                <span id="lblCurrentPrinterDisplay" style="font-size: 13px; font-weight: 600; color: #005BAC; background: #e8f4fd; padding: 6px 14px; border-radius: 4px; border: 1px solid #b8daff;">
                    <i class="fa fa-print"></i> Active Printer: <span id="lblPrinterVal">Not Configured</span>
                </span>
                <button type="button" id="btnOpenPrinterSetup" class="btn btn-primary btn-sm" style="background: #005BAC; border-color: #005BAC; font-weight: 600; padding: 6px 14px;">
                    <i class="fa fa-cog"></i> Printer Setup
                </button>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                  <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
    DataKeyNames="ID" CssClass="mydatagrid MOT">
    <Columns>
        <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="UNIQ_NO" HeaderText="UNIQ NO" ReadOnly="true" />
        <asp:BoundField DataField="PART_NO" HeaderText="PART NO" ReadOnly="true" />
        <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" ReadOnly="true" />
        <asp:BoundField DataField="STUFFING_QTY" HeaderText="STUFFING QTY" ReadOnly="true" />
        <asp:BoundField DataField="SCANNED_QTY" HeaderText="SCANNED_QTY" ReadOnly="true" />
    </Columns>
</asp:GridView>
                </div>
            </div>
            <div class="col-lg-12" style="text-align: center; margin-top: 15px;">
                <asp:Button runat="server" Text="Save" ID="btnSave" class="btn SaveButton btn1" OnClick="btnSave_Click" OnClientClick="hideSaveButton();" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" />
            </div>
            <!-- Saved/Packed items: loaded page-by-page from PackingGridHandler.ashx (server-side paging) -->
            <div class="col-lg-12" style="margin-top: 20px;">
                <div class="x_panel">
                    <table id="tblPackingMain" class="mydatagrid MOT display" style="width:100%; min-width:90vw;">
                        <thead>
                            <tr>
                                <th>S.No</th>
                                <th>PACKING NO</th>
                                <th>PART NO</th>
                                <th>PART NAME</th>
                                <th>STUFFING QTY</th>
                                <th>PACKED QTY</th>
                                <th>ACTION</th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
        <!-- Bootstrap Modal -->
<div class="modal fade" id="pdfModal" tabindex="-1" role="dialog" aria-labelledby="pdfModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-xl" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="pdfModalLabel">PDF Preview</h5>
        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span>&times;</span>
        </button>
      </div>
      <div class="modal-body" style="height: 80vh;">
        <iframe src="" width="100%" height="100%" frameborder="0"></iframe>
      </div>
      <div class="modal-footer">
        <a id="downloadBtn" href="#" class="btn btn-success" download>Download PDF</a>
        <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
        <div id="qzPdfOverlay" style="
    display:none;
    position:fixed;
    inset:0;
    background:rgba(0,0,0,.65);
    z-index:999999;">

    <div style="
        position:absolute;
        top:4%;
        left:5%;
        width:90%;
        height:92%;
        background:white;
        display:flex;
        flex-direction:column;">

        <div style="
            padding:12px;
            background:#005BAC;
            color:white;
            display:flex;
            justify-content:space-between;
            align-items:center;">

            <strong>Packing Label - Print / Download</strong>

            <div>
                <button type="button" id="qzFallbackPrint"
                    class="btn btn-light btn-sm">Print</button>

                <a id="qzDownloadPdf"
                    class="btn btn-success btn-sm"
                    href="#" download="PackingLabel.pdf">Download PDF</a>

                <button type="button" id="qzClosePdf"
                    class="btn btn-dark btn-sm">Close</button>
            </div>
        </div>

        <div id="qzPrintError"
            style="display:none;padding:10px;color:#b02a37;"></div>

        <iframe id="qzPdfFrame"
            title="Packing Label PDF"
            style="width:100%;flex:1;border:0;"></iframe>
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
                        <button type="button" id="btnRefreshPrinters" class="btn btn-default" title="Refresh local printer list" style="height: 38px;">
                            <i class="fa fa-refresh"></i> Refresh
                        </button>
                    </div>
                    <small style="color: #6c757d; font-size: 11px; display: block; margin-top: 4px;">File and PDF printers are excluded. Physical printers only.</small>
                </div>
                <div id="printerSetupNotice" style="display: none; padding: 10px 12px; border-radius: 4px; font-size: 12px; margin-bottom: 15px;"></div>
                <div style="display: flex; justify-content: flex-end; gap: 8px; margin-top: 20px;">
                    <button type="button" id="btnCancelPrinterSetup" class="btn btn-default">Cancel</button>
                    <button type="button" id="btnSavePrinterSetup" class="btn btn-success" style="font-weight: 600;">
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
            This application uses browser cookies to store your selected Windows direct printer for one-click silent printing.
        </div>
        <div>
            <button type="button" id="btnAllowCookies" class="btn btn-success btn-sm" style="font-weight: 600; padding: 5px 16px;">
                <i class="fa fa-check"></i> Allow Cookies
            </button>
        </div>
    </div>
    </div>

    <%-- DataTables: scanned grid (client-side, small) + saved packing list (server-side paging) --%>
    <script type="text/javascript">
        $(function () {
            // Scanned items grid - small, stays client-side
            $("[id*=GridDetail]").each(function () {
                if ($(this).is("table")) {
                    $(this).DataTable({
                        bLengthChange: true,
                        lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                        bFilter: true,
                        bSort: true,
                        bPaginate: true
                    });
                }
            });

            // Saved packing list - server-side: only one page of rows is fetched at a time
            $('#tblPackingMain').DataTable({
                serverSide: true,
                processing: true,
                searchDelay: 400,
                pageLength: 10,
                lengthMenu: [10, 15, 25, 50],
                order: [],
                ajax: {
                    url: '<%= ResolveUrl("~/PackingGridHandler.ashx") %>',
                    type: 'POST'
                },
                columns: [
                    {
                        data: null, orderable: false, className: 'text-center',
                        render: function (d, t, r, meta) {
                            return meta.row + meta.settings._iDisplayStart + 1;
                        }
                    },
                    { data: 1 },
                    { data: 2 },
                    { data: 3 },
                    { data: 4 },
                    { data: 5 },
                    {
                        data: 0, orderable: false, className: 'text-center',
                        render: function (id) {
                            return '<a href="javascript:;" class="btnPrintPacking" data-id="' + id + '" ' +
                                'title="Print Label (Silent Direct Print)" ' +
                                'style="padding:6px 14px;color:#28a745;font-size:16px;cursor:pointer;display:inline-block;">' +
                                '<i class="fa fa-print" aria-hidden="true"></i></a>';
                        }
                    }
                ]
            });
        });
    </script>
    <script type="text/javascript">
        function hideSaveButton() {
            var btn = document.getElementById('<%= btnSave.ClientID %>');
            if (btn) {
                btn.style.display = 'none';
            }
        }
</script>
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            function attachScannerDebounce(ctrlId) {
                var txtBox = document.getElementById(ctrlId);
                if (txtBox) {
                    txtBox.addEventListener("input", function () {
                        clearTimeout(txtBox.timer);
                        txtBox.timer = setTimeout(function () {
                            let scannedValue = txtBox.value.trim();
                            if (scannedValue.length > 0) {
                                txtBox.dispatchEvent(new Event("change")); // Trigger autopostback
                            }
                        }, 300);
                    });
                    txtBox.addEventListener("keydown", function (event) {
                        if (event.keyCode === 9) { // Tab key
                            event.preventDefault();
                            return false;
                        }
                    });
                }
            }
            // Attach to Scan textbox
            attachScannerDebounce("<%= txtScan.ClientID %>");
        });
    </script>

    <%-- Floating Toast for Instant Print Notification (Top Right End) --%>
    <div id="printToast" style="display: none; position: fixed; top: 25px; right: 25px; z-index: 999999; min-width: 320px; max-width: 480px; padding: 14px 20px; border-radius: 8px; box-shadow: 0 8px 25px rgba(0,0,0,0.35); font-size: 15px; font-weight: 600; color: #fff;">
        <span id="printToastIcon" style="margin-right: 10px; font-size: 18px;"></span>
        <span id="printToastMsg"></span>
    </div>

    <script type="text/javascript">
        (function () {
            // Ecosoft Direct Print Service (Windows Silent Network Printing)
            var ECOSOFT_SERVICE = 'http://127.0.0.1:8787';

            var pdfObjectUrl = null;
            var printerNameTimer = null;
            var toastTimer = null;

            function esc(s) {
                return $('<div>').text(s == null ? '' : s).html();
            }

            // ---------- Browser Cookie Helpers (Zero Web.config Modification) ----------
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

            // Checks PackingPrinter first, then RoyalEnfieldPrinter (shared cookies)
            function getSavedPrinter() {
                var fromCookie = getCookie('PackingPrinter') || getCookie('RoyalEnfieldPrinter');
                if (fromCookie) return fromCookie.replace(/\+/g, ' ').trim();
                try {
                    var ls = localStorage.getItem('PackingPrinter') || localStorage.getItem('RoyalEnfieldPrinter') || '';
                    return ls.replace(/\+/g, ' ').trim();
                } catch (e) {
                    return '';
                }
            }

            function savePrinterSetting(printerName) {
                setCookie('PackingPrinter', printerName, 365);
                setCookie('RoyalEnfieldPrinter', printerName, 365);
                try {
                    localStorage.setItem('PackingPrinter', printerName);
                    localStorage.setItem('RoyalEnfieldPrinter', printerName);
                } catch (e) { }
            }

            function updatePrinterDisplay() {
                var printer = getSavedPrinter();
                if (printer) {
                    $('#lblCurrentPrinterDisplay').html('<i class="fa fa-print" style="color:#28a745;"></i> Active Printer: <b style="color:#28a745;">' + esc(printer) + '</b>');
                } else {
                    $('#lblCurrentPrinterDisplay').html('<i class="fa fa-exclamation-triangle" style="color:#e0a800;"></i> <b style="color:#e0a800;">No Printer Setup</b>');
                }
            }

            // Prominent Floating Toast at Top Right
            function showToast(msg, type) {
                clearTimeout(toastTimer);
                var $t = $('#printToast');
                var $icon = $('#printToastIcon');
                var $msg = $('#printToastMsg');

                if (type === 'loading') {
                    $t.css({ background: '#005BAC', borderLeft: '6px solid #ffc107', color: '#fff' });
                    $icon.html('<i class="fa fa-spinner fa-spin"></i>');
                } else if (type === 'success') {
                    $t.css({ background: '#28a745', borderLeft: '6px solid #155724', color: '#fff' });
                    $icon.html('<i class="fa fa-check-circle"></i>');
                } else {
                    $t.css({ background: '#dc3545', borderLeft: '6px solid #721c24', color: '#fff' });
                    $icon.html('<i class="fa fa-exclamation-circle"></i>');
                }

                $msg.html(msg);
                $t.stop(true, true).fadeIn(200);

                if (type !== 'loading') {
                    toastTimer = setTimeout(function () {
                        $t.fadeOut(300);
                    }, 3000);
                }
            }

            function hideToast() {
                $('#printToast').fadeOut(200);
            }

            // Shows Print Success message and auto-hides after exactly 2 seconds
            function showPrinterName(name, customMsg) {
                clearTimeout(printerNameTimer);
                var $lbl = $('#lblPrinterName');

                if (!name && !customMsg) {
                    $lbl.stop(true, true).text('').show();
                    return;
                }

                var msg = customMsg || ('Print Success: Sent to ' + esc(name));
                $lbl.stop(true, true)
                    .css({ color: '#28a745', 'font-size': '15px', 'font-weight': '700' })
                    .html('<i class="fa fa-check-circle"></i> ' + msg)
                    .fadeIn(150);

                printerNameTimer = setTimeout(function () {
                    $lbl.fadeOut(300, function () { $lbl.text('').show(); });
                }, 2000);
            }

            // Is the local Ecosoft Direct Print Service running?
            function pingEcosoftService() {
                return fetch(ECOSOFT_SERVICE + '/api/identity', { method: 'GET', cache: 'no-store' })
                    .then(function (r) { return r.ok; })
                    .catch(function () { return false; });
            }

            // Auto-activate & ensure Direct Print Service is running
            function ensureServiceRunning() {
                return pingEcosoftService().then(function (up) {
                    if (up) return true;

                    showToast('Starting Direct Print Service...', 'loading');
                    // 1. Try server activation (runs Install.cmd / Start.cmd if host)
                    try {
                        $.post('<%= ResolveUrl("~/RoyalEnfieldPackingHandler.ashx") %>', { action: 'activate_service' });
                    } catch (e) { }

                    // 2. Try URL protocol launch
                    try { window.location.href = 'ecosoftprint://start'; } catch (e) { }

                    var tries = 0;
                    return new Promise(function (resolve) {
                        var interval = setInterval(function () {
                            pingEcosoftService().then(function (ready) {
                                if (ready) {
                                    clearInterval(interval);
                                    resolve(true);
                                } else if (++tries >= 10) {
                                    clearInterval(interval);
                                    resolve(false);
                                }
                            });
                        }, 500);
                    });
                });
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

            function fetchPdfBlob(url) {
                return fetch(url, {
                    credentials: 'same-origin',
                    cache: 'no-store'
                }).then(function (response) {
                    if (!response.ok) {
                        throw new Error('Failed to load packing PDF (HTTP ' + response.status + ').');
                    }
                    return response.blob();
                }).then(function (blob) {
                    if (blob.type && !/pdf/i.test(blob.type)) {
                        throw new Error('The server response is not a PDF. Check the PDF URL.');
                    }
                    return blob;
                });
            }

            function showFallback(blob, reason) {
                if (pdfObjectUrl) {
                    URL.revokeObjectURL(pdfObjectUrl);
                }

                var pdfBlob = (blob && blob.type === 'application/pdf') ? blob : new Blob([blob], { type: 'application/pdf' });
                pdfObjectUrl = URL.createObjectURL(pdfBlob);

                $('#qzPdfFrame').attr('src', pdfObjectUrl);
                $('#qzDownloadPdf').attr({
                    href: pdfObjectUrl,
                    download: 'PackingLabel.pdf'
                });

                $('#qzPrintError')
                    .text('Direct printing failed: ' + reason)
                    .show();

                $('#qzPdfOverlay').show();
            }

            // Send PDF Base64 directly to Ecosoft Service (Portrait default, in-memory)
            function sendPdfBase64ToEcosoft(pdfBase64, printer) {
                var payload = {
                    pdfBase64: pdfBase64,
                    printer: printer,
                    landscape: false,
                    orientation: 'portrait',
                    jobId: 'packing-' + Date.now() + '-' + Math.random().toString(36).substring(2, 8)
                };

                return fetch(ECOSOFT_SERVICE + '/api/print', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                }).then(function (r) {
                    return r.json();
                }).then(function (res) {
                    if (res.status === 'OK' || !res.error) {
                        showToast('✔ Print Sent Successfully: ' + esc(printer), 'success');
                        showPrinterName(printer, 'Print Success: Sent to ' + esc(printer));
                    } else {
                        throw new Error(res.error || res.message || 'Direct print failed.');
                    }
                });
            }

            // Core direct print sender via Ecosoft Service
            function sendPdfToEcosoft(fullPdfUrl, pdfBlob, printer) {
                return blobToBase64(pdfBlob).then(function (b64) {
                    var payload = {
                        pdfUrl: fullPdfUrl,
                        pdfBase64: b64,
                        printer: printer,
                        landscape: false,
                        orientation: 'portrait',
                        jobId: 'packing-' + Date.now() + '-' + Math.random().toString(36).substring(2, 8)
                    };

                    return fetch(ECOSOFT_SERVICE + '/api/print', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify(payload)
                    });
                }).then(function (r) {
                    return r.json();
                }).then(function (res) {
                    if (res.status === 'OK' || !res.error) {
                        showToast('✔ Print Sent Successfully: ' + esc(printer), 'success');
                        showPrinterName(printer, 'Print Success: Sent to ' + esc(printer));
                    } else {
                        throw new Error(res.error || res.message || 'Direct print failed.');
                    }
                });
            }

            // Called by PACKING.aspx.cs if server startup script is triggered
            window.printPackingPdf = function (pdfUrl) {
                var printer = getSavedPrinter();
                if (!printer) {
                    openPrinterSetupModal();
                    alert('Please select and save your physical printer before printing.');
                    return;
                }

                showToast('Sending to ' + esc(printer) + '...', 'loading');

                var loadedBlob = null;
                ensureServiceRunning().then(function (online) {
                    if (!online) {
                        hideToast();
                        openServiceInstallModal();
                        throw new Error('Ecosoft Direct Print Service is not running on 127.0.0.1:8787.');
                    }
                    return fetchPdfBlob(pdfUrl);
                }).then(function (blob) {
                    loadedBlob = blob;
                    var fullPdfUrl = new URL(pdfUrl, window.location.href).href;
                    return sendPdfToEcosoft(fullPdfUrl, blob, printer);
                }).catch(function (error) {
                    console.error('Packing direct print failed:', error);
                    showToast('Direct print failed: ' + (error.message || String(error)), 'error');
                    if (loadedBlob) {
                        showFallback(loadedBlob, error.message || String(error));
                    }
                });
            };

            // ---------- 1-Click Silent Print without Page Refresh (Zero Reload!) ----------
            // Delegated handler: also works for rows loaded by DataTables server-side paging
            $(document).on('click', '.btnPrintPacking', function (e) {
                e.preventDefault();
                e.stopPropagation();

                var id = $(this).attr('data-id');
                if (!id) {
                    alert('Invalid packing ID.');
                    return;
                }

                var printer = getSavedPrinter();
                if (!printer) {
                    openPrinterSetupModal();
                    alert('Please select and save your physical printer before printing.');
                    return;
                }

                showToast('Sending to ' + esc(printer) + '...', 'loading');

                ensureServiceRunning().then(function (online) {
                    if (!online) {
                        hideToast();
                        openServiceInstallModal();
                        return;
                    }

                    // Request background PDF generation without refreshing page!
                    $.ajax({
                        url: '<%= ResolveUrl("~/RoyalEnfieldPackingHandler.ashx") %>',
                        type: 'POST',
                        dataType: 'json',
                        data: { action: 'print_packing', id: id, printer: printer }
                    }).done(function (res) {
                        if (res && res.status === 'OK') {
                            if (res.pdfBase64) {
                                sendPdfBase64ToEcosoft(res.pdfBase64, printer).catch(function (err) {
                                    console.error('Silent print failed:', err);
                                    showToast('Print error: ' + (err.message || String(err)), 'error');
                                });
                            } else if (res.fileUrl) {
                                fetchPdfBlob(res.fileUrl).then(function (blob) {
                                    var fullPdfUrl = new URL(res.fileUrl, window.location.href).href;
                                    return sendPdfToEcosoft(fullPdfUrl, blob, printer);
                                }).catch(function (err) {
                                    console.error('Silent print failed:', err);
                                    showToast('Print error: ' + (err.message || String(err)), 'error');
                                });
                            }
                        } else {
                            showToast(res ? (res.message || 'Could not generate label PDF.') : 'Server error.', 'error');
                        }
                    }).fail(function (xhr) {
                        console.error('Print request failed:', xhr);
                        showToast('Error communicating with server for label print.', 'error');
                    });
                });
            });

            // ---------- Modal Management ----------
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
                            var configured = getSavedPrinter();
                            if (printers.length === 0) {
                                $ddl.html('<option value="">-- No Physical Printers Detected --</option>');
                                $('#printerSetupNotice').css({ background: '#fff3cd', color: '#856404' })
                                    .text('No physical printer queue found. Please check your Windows printer installation and click Refresh.').show();
                            } else {
                                var options = '<option value="">-- Select a Printer --</option>';
                                for (var i = 0; i < printers.length; i++) {
                                    var p = printers[i];
                                    var sel = (p === configured) ? ' selected="selected"' : '';
                                    options += '<option value="' + esc(p) + '"' + sel + '>' + esc(p) + '</option>';
                                }
                                $ddl.html(options).prop('disabled', false);
                                $('#btnSavePrinterSetup').prop('disabled', false);
                            }
                        })
                        .catch(function (err) {
                            console.error('Failed to load printers from Ecosoft service:', err);
                            $ddl.html('<option value="">-- Error reading printers --</option>');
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

            // Event Bindings
            $('#btnOpenPrinterSetup').on('click', openPrinterSetupModal);
            $('#btnClosePrinterSetup, #btnCancelPrinterSetup').on('click', closePrinterSetupModal);
            $('#btnRefreshPrinters').on('click', loadPrinterList);

            $('#btnSavePrinterSetup').on('click', function () {
                var selected = $('#ddlPrinterQueue').val();
                if (!selected) {
                    alert('Please select a printer from the list.');
                    return;
                }
                savePrinterSetting(selected);
                updatePrinterDisplay();
                closePrinterSetupModal();
                showToast('✔ Printer saved: ' + esc(selected), 'success');
                showPrinterName(selected, 'Printer saved: ' + esc(selected));
            });

            $('#btnCloseServiceInstall, #btnCancelServiceInstall').on('click', closeServiceInstallModal);

            $('#btnCheckServiceRunning').on('click', function () {
                var $btn = $(this);
                $btn.prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i> Checking...');
                $('#serviceCheckStatus').hide();

                pingEcosoftService().then(function (online) {
                    $btn.prop('disabled', false).html('<i class="fa fa-refresh"></i> Check Service Again');
                    if (online) {
                        $('#serviceCheckStatus').css({ background: '#d4edda', color: '#155724' })
                            .html('<b>Connected!</b> Direct Print Service is running on port 8787.').show();
                        setTimeout(function () {
                            closeServiceInstallModal();
                        }, 1000);
                    } else {
                        $('#serviceCheckStatus').css({ background: '#f8d7da', color: '#721c24' })
                            .html('<b>Not Running yet.</b> Please click the downloaded <b>EcosoftPrinterSetup.exe</b> to start it.').show();
                    }
                });
            });

            $('#btnAllowCookies').on('click', function () {
                setCookie('cookieConsentSeen', '1', 365);
                $('#cookieConsentBar').fadeOut(250);
            });

            $('#qzFallbackPrint').on('click', function () {
                var frame = document.getElementById('qzPdfFrame');
                try {
                    frame.contentWindow.focus();
                    frame.contentWindow.print();
                } catch (error) {
                    alert('Unable to open the PDF print dialog.');
                }
            });

            $('#qzClosePdf').on('click', function () {
                $('#qzPdfOverlay').hide();
                $('#qzPdfFrame').attr('src', 'about:blank');
                if (pdfObjectUrl) {
                    URL.revokeObjectURL(pdfObjectUrl);
                    pdfObjectUrl = null;
                }
            });

            $(document).ready(function () {
                if (!getCookie('cookieConsentSeen')) {
                    $('#cookieConsentBar').css('display', 'flex');
                }
                updatePrinterDisplay();
            });
        })();
    </script>
</asp:Content>
