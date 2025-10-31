<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PACKING.aspx.cs" Inherits="IERP.PACKING" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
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
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PACKING</span>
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
                             placeholder="Scan Unique Barcode here"
                             AutoPostBack="true"
                             OnTextChanged="txtScan_TextChanged"></asp:TextBox>
            </div>
            <br />
            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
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
                <asp:Button runat="server" Text="Save" ID="btnSave" class="btn SaveButton btn1" OnClick="btnSave_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" />
            </div>
            <!-- Main Grid for Saved/Packed Items -->
            <div class="col-lg-12" style="margin-top: 20px;">
                <div class="x_panel">
                    <asp:GridView ID="GridMain" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT" OnRowDataBound="GridDetail_RowDataBound" style="min-width:90vw !important">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PACKING_NO" HeaderText="PACKING NO" />
                            <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                            <asp:BoundField DataField="STUFF_QTY" HeaderText="STUFFING QTY" />
                            <asp:BoundField DataField="QTY" HeaderText="PACKED QTY" />
                           <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPrint" runat="server" OnCommand="Print_Command" CommandName="Print" CommandArgument='<%# Eval("ID") %>' ToolTip="Print" Style="padding: 10px; color: green"><i class="fa fa-print" aria-hidden="true"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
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
    </div>
   <script type="text/javascript">
       $(function () {
           // Check if the GridViews are actually tables before initializing DataTable
           $("[id*=GridDetail], [id*=GridMain]").each(function () {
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
            // Attach to Scan textbox
            attachScannerDebounce("<%= txtScan.ClientID %>");
    });
    </script>
</asp:Content>
