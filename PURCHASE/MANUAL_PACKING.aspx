<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MANUAL_PACKING.aspx.cs" Inherits="IERP.MANUAL_PACKING" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">

    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text {
            animation: blink 1s infinite;
        }
        .MOT th {
            background: #005BAC;
            color: white;
            font-weight: 600;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
            font-weight: 600;
            padding: 10px 30px;
        }
        .SaveButton:hover {
            background: #004090;
        }
        .ClearButton {
            background: #6c757d;
            color: white;
            font-weight: 600;
            padding: 10px 30px;
        }
        .ClearButton:hover {
            background: #5a6268;
        }
        .scan-input {
            font-size: 18px;
            height: 80px;
            border: 2px solid #005BAC;
        }
        .scan-input:focus {
            border-color: #004090;
            box-shadow: 0 0 10px rgba(0, 91, 172, 0.3);
        }
        .panel-title {
            font-size: 18px;
            font-weight: 600;
            color: #333;
            margin-bottom: 15px;
        }

        /* Saved packing grid: fixed header, scrolling body that fills the screen */
        #packingPanel .dataTables_wrapper .dataTables_scrollBody {
            border-bottom: 1px solid #111;
        }
        #packingPanel .dataTables_wrapper .dataTables_scrollHead th {
            background: #005BAC;
            color: white;
        }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">MANUAL PACKING</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">
                            Welcome <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <div class="right_col" role="main">
        <div class="row">
            <!-- Scanner Input -->
            <div class="col-lg-12" style="margin-bottom: 20px;">
          
                <asp:TextBox ID="txtScan" runat="server" CssClass="form-control scan-input" 
                             placeholder="Scan Unique Barcode here" 
                             AutoPostBack="true" 
                             OnTextChanged="txtScan_TextChanged"></asp:TextBox>
            </div>

            <!-- Alert Message -->
            <div class="col-lg-12" style="margin-bottom: 15px;">
                <asp:Label runat="server" ID="lbalert" Style="font-size: 18px; font-weight: 600;" CssClass="blinking-text"></asp:Label>
            </div>

            <!-- Current Session Grid -->
            <div class="col-lg-12">
   
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
                        DataKeyNames="ID" CssClass="mydatagrid MOT" Style="width: 100%;">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                            <asp:BoundField DataField="STUFFING_QTY" HeaderText="STUFFING QTY" />
                            <asp:BoundField DataField="SCANNED_QTY" HeaderText="SCANNED QTY" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!-- Save/Clear Buttons -->
            <div class="col-lg-12" style="text-align: center; margin-top: 20px; margin-bottom: 30px;">
                <asp:Button runat="server" Text="Save" ID="btnSave" CssClass="btn SaveButton" OnClick="btnSave_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ClearButton" OnClick="btnClear_Click" />
            </div>

            <!-- Saved/Packed Items: loaded page-by-page from PackingGridHandler.ashx (server-side paging) -->
            <div class="col-lg-12">

                <div class="x_panel" id="packingPanel">
                    <table id="tblPackingMain" class="mydatagrid MOT display" style="width: 100%;">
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

            <!-- Hidden helpers: the print icon in the DataTable sets the ID here and triggers this postback.
                 It reuses the existing Print_Command (PDF streamed to a new tab). -->
            <asp:HiddenField ID="hfPrintId" runat="server" />
            <asp:LinkButton ID="btnHiddenPrint" runat="server" OnClick="btnHiddenPrint_Click"
                CausesValidation="false" Style="display: none;">print</asp:LinkButton>
        </div>

        <!-- PDF Modal -->
        <div class="modal fade" id="pdfModal" tabindex="-1" role="dialog" aria-labelledby="pdfModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-xl" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="pdfModalLabel">Packing Label - Print Preview</h5>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span>&times;</span>
                        </button>
                    </div>
                    <div class="modal-body" style="height: 80vh;">
                        <iframe src="" width="100%" height="100%" frameborder="0"></iframe>
                    </div>
                    <div class="modal-footer">
                        <a id="downloadBtn" href="#" class="btn btn-success" download>📥 Download PDF</a>
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        // Set from the server: true only if the user has the print privilege
        var CAN_PRINT = <%= CanPrint ? "true" : "false" %>;

        // ---- Fill-the-screen sizing for the saved packing grid ----
        // 190 ≈ space used by the search bar + paging bar + footer. Increase it if a page scrollbar
        // appears, decrease it if blank space remains at the bottom.
        var GRID_RESERVED_PX = 190;
        var GRID_ROW_PX = 39;   // approximate height of one row

        function availableGridHeight() {
            var top = $('#packingPanel').offset().top;
            return Math.max(250, window.innerHeight - top - GRID_RESERVED_PX);
        }

        $(function () {
            // Scanned items grid - small, stays client-side
            $("[id*=GridDetail]").each(function () {
                if ($(this).is("table")) {
                    try {
                        $(this).DataTable({
                            bLengthChange: true,
                            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                            bFilter: true,
                            bSort: true,
                            bPaginate: true
                        });
                    } catch (e) {
                        // DataTable already initialized
                    }
                }
            });

            // Rows that fit in the available height, so the grid fills the screen
            var fitRows = Math.max(10, Math.floor(availableGridHeight() / GRID_ROW_PX));
            var lengthOptions = [10, 15, 25, 50, 100];
            if (lengthOptions.indexOf(fitRows) === -1) lengthOptions.push(fitRows);
            lengthOptions.sort(function (a, b) { return a - b; });

            // Saved packing list - server-side: only one page of rows is fetched at a time
            var packingTable = $('#tblPackingMain').DataTable({
                serverSide: true,
                processing: true,
                searchDelay: 400,
                pageLength: fitRows,
                lengthMenu: lengthOptions,
                scrollY: availableGridHeight() + 'px',
                scrollCollapse: false,
                order: [],
                ajax: {
                    url: '<%= ResolveUrl("~/PackingGridHandler.ashx") %>',
                    type: 'POST',
                    data: { all: 1 }   // this page shows full history (no date window)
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
                            if (!CAN_PRINT) return '';
                            return '<a href="javascript:;" class="btnPrintManual" data-id="' + id + '" title="Print Label" ' +
                                   'style="padding:6px 14px;color:#28a745;font-size:16px;cursor:pointer;display:inline-block;">' +
                                   '<i class="fa fa-print" aria-hidden="true"></i></a>';
                        }
                    }
                ]
            });

            // Keep the grid filling the screen when the window is resized
            $(window).on('resize', function () {
                $('#packingPanel .dataTables_scrollBody').css('height', availableGridHeight() + 'px');
                packingTable.columns.adjust();
            });

            // Print: put the ID in the hidden field and postback to a new tab (existing Print_Command logic)
            $(document).on('click', '.btnPrintManual', function (e) {
                e.preventDefault();
                if (!CAN_PRINT) {
                    alert('You do not have permission to print.');
                    return;
                }
                $('#<%= hfPrintId.ClientID %>').val($(this).attr('data-id'));
                var f = document.forms[0];
                f.target = '_blank';
                __doPostBack('<%= btnHiddenPrint.UniqueID %>', '');
                setTimeout(function () { f.target = ''; }, 1000);
            });
        });

        $(document).ready(function () {
            // Hide alert after 3 seconds
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide();
            }, 3000);
        });

        // Scanner debounce logic
        document.addEventListener("DOMContentLoaded", function () {
            var txtBox = document.getElementById("<%= txtScan.ClientID %>");
            if (txtBox) {
                txtBox.addEventListener("input", function () {
                    clearTimeout(txtBox.timer);
                    txtBox.timer = setTimeout(function () {
                        let scannedValue = txtBox.value.trim();
                        if (scannedValue.length > 0) {
                            txtBox.dispatchEvent(new Event("change"));
                        }
                    }, 300);
                });
                // Prevent Tab key
                txtBox.addEventListener("keydown", function (event) {
                    if (event.keyCode === 9) {
                        event.preventDefault();
                        return false;
                    }
                });
                // Auto-focus on page load
                setTimeout(() => txtBox.focus(), 100);
            }
        });
    </script>

</asp:Content>
