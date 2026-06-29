<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="STOREMOVEMENT.aspx.cs" Inherits="IERP.STOREMOVEMENT" %>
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
        }
        .SaveButton {
            background: #005BAC;
            color: white;
        }
        .ClearButton {
            background: #000;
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">STORE MOVEMENT</span>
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
            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row" style="padding-bottom: 10px;">
                            <!-- Rack Scan -->
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="txtRackSearch" class="col-sm-3 col-form-label required">RACK NO</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox ID="txtRackSearch" runat="server" OnTextChanged="txtRackSearch_TextChanged" AutoPostBack="true" placeholder="Scan Store Name and Rack No" CssClass="form-control" TabIndex="1" Style="height:60px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <!-- GR Scan -->
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="txtGRSearch" class="col-sm-3 col-form-label required">GR NO & PART NO</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox ID="txtGRSearch" runat="server" OnTextChanged="txtGRSearch_TextChanged" AutoPostBack="true" placeholder="Scan GR No and Part No" CssClass="form-control" TabIndex="2" Style="height:60px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:Button ID="btnSave" runat="server" Text="Save" TabIndex="3" CssClass="btn btn1 SaveButton" OnClick="btnSave_Click" />
                                        <asp:Button ID="btnClearRack" runat="server" Text="Clear" CssClass="btn ClearButton" 
        OnClick="btnClearRack_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="gvGRDetails" runat="server" AutoGenerateColumns="False" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                        DataKeyNames="ID">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="GR_NO" HeaderText="GR No" ReadOnly="true" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" ReadOnly="true" />
                            <asp:BoundField DataField="STORE_NAME" HeaderText="Store Name" ReadOnly="true" />
                            <asp:BoundField DataField="RACK_NO" HeaderText="Rack No" ReadOnly="true" />
                            <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" OnCommand="Delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this record?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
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
        </div>
    </div>
    <script type="text/javascript">
        function initDataTable() {
            if ($.fn.DataTable.isDataTable("[id*=gvGRDetails]")) {
                $("[id*=gvGRDetails]").DataTable().clear().destroy();
            }
            $("[id*=gvGRDetails]").DataTable({
                bLengthChange: true,
                lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                bFilter: true,
                bSort: true,
                bPaginate: true
            });
        }
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide();
            }, 3000);
            initDataTable();
        });
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
            initDataTable();
        });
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

                // Attach to Rack Search and GR Search
                attachScannerDebounce("<%= txtRackSearch.ClientID %>");
        attachScannerDebounce("<%= txtGRSearch.ClientID %>");
        });
        </script>
</asp:Content>