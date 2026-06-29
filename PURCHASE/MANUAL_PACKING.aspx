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
        .MOT td {
            padding: 12px;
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
                        DataKeyNames="ID" CssClass="table table-striped MOT" Style="width: 100%;">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                            <asp:BoundField DataField="STUFFING_QTY" HeaderText="STUFFING QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SCANNED_QTY" HeaderText="SCANNED QTY" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!-- Save/Clear Buttons -->
            <div class="col-lg-12" style="text-align: center; margin-top: 20px; margin-bottom: 30px;">
                <asp:Button runat="server" Text="Save" ID="btnSave" CssClass="btn SaveButton" OnClick="btnSave_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ClearButton" OnClick="btnClear_Click" />
            </div>

            <!-- Saved/Packed Items Grid -->
            <div class="col-lg-12">

                <div class="x_panel">
                    <asp:GridView ID="GridMain" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" 
                        CssClass="table table-striped MOT" OnRowDataBound="GridDetail_RowDataBound" 
                        Style="width: 100%;">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PACKING_NO" HeaderText="PACKING NO" />
                            <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                            <asp:BoundField DataField="STUFF_QTY" HeaderText="STUFFING QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="QTY" HeaderText="PACKED QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="ACTION" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPrint" runat="server" OnCommand="Print_Command" CommandName="Print" 
                                        CommandArgument='<%# Eval("ID") %>' ToolTip="Print" Style="padding: 10px; color: #005BAC; font-size: 16px;">
                                        <i class="fa fa-print"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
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
        $(function () {
            // Initialize DataTables for grids
            $("[id*=GridDetail], [id*=GridMain]").each(function () {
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

