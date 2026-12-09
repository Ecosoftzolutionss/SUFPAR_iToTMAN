<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="FG_QC.aspx.cs" Inherits="IERP.PRODUCTION.FG_QC" %>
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
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
     <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <style>
        @keyframes blink {
            0%, 100% { opacity: 1; }
            50% { opacity: 0; }
        }
        .blinking-text { color: red; }
        .SaveButton {
            background: #005BAC;
            color: white;
            padding: 12px 40px;
            font-size: 18px;
            border-radius: 8px;
        }
        .header-title {
            font-size: 26px;
            font-weight: 700;
            color: #005BAC;
            text-align: center;
            margin: 20px 0;
        }
        .error-highlight {
            border: 2px solid #e74c3c !important;
            background-color: #ffeaea !important;
            animation: shake 0.5s;
        }
        @keyframes shake {
            0%, 100% { transform: translateX(0); }
            20%, 60% { transform: translateX(-8px); }
            40%, 80% { transform: translateX(8px); }
        }
        .MOT td, .MOT th {
            position: relative !important;
        }
        .remaining-badge {
            font-weight: 700;
            color: #005BAC;
        }
    </style>

    <!-- TOP HEADER -->
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="width:100%; text-align:center;">
                    <span class="header-title">FG QUALITY CONTROL</span>
                    <li class="nav-item dropdown open" style="position:absolute; right:20px; top:10px;">
                        <a href="javascript:;" class="user-profile">
                            Welcome <asp:Label ID="lbusername" runat="server" ForeColor="#28a745" Font-Bold="true"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="" style="width:40px; border-radius:50%;">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <div class="right_col" role="main" style="min-height: 85vh; padding: 20px;">
        <div class="container-fluid">
            <!-- Alert Message -->
            <div class="text-center mb-3">
                <asp:Label ID="lbalert" runat="server" Font-Size="22px"></asp:Label>
            </div>

            <div class="x_panel">
                <div class="table-responsive" style="max-height: 70vh; overflow-y: auto;">
                    <asp:GridView ID="GridFGQC" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-striped table-bordered MOT"
                        OnRowDataBound="GridFGQC_RowDataBound">
                        <Columns>
                            <%-- S.No --%>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- Select Checkbox --%>
                            <asp:TemplateField HeaderText="Select" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect" runat="server" CssClass="form-check-input" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- WO NO --%>
                            <asp:BoundField DataField="WO_NO" HeaderText="WO NO" />

                            <%-- FG PART NO --%>
                            <asp:TemplateField HeaderText="FG PART NO">
                                <ItemTemplate>
                                    <asp:Label ID="lblPartNo" runat="server" Text='<%# Eval("Item_No") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- FG PART NAME --%>
                            <asp:BoundField DataField="item_name" HeaderText="FG PART NAME" />

                            <%-- WO QTY --%>
                            <asp:BoundField DataField="QuantitytoProduce" HeaderText="WO QTY" ItemStyle-Font-Bold="true" />

                            <%-- PRODUCED QTY --%>
                            <asp:BoundField DataField="PRODUCED_QTY" HeaderText="PRODUCED QTY"
                                ItemStyle-Font-Bold="true" ItemStyle-ForeColor="Blue" />

                            <%-- REMAINING QTY (cumulative: PRODUCED - (REJE_QTY so far + OK_QTY so far)) --%>
                            <asp:TemplateField HeaderText="REMAINING QTY">
                                <ItemTemplate>
                                    <asp:Label ID="lblRemaining" runat="server" CssClass="remaining-badge"
                                        Text='<%# Eval("REMAINING_QTY") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- Rejected Qty (this session) + Hidden Fields (hfID & hfLogID) --%>
                            <asp:TemplateField HeaderText="Rejected Qty">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRejectedQty" runat="server"
                                        CssClass="form-control text-center"
                                        Width="110px" placeholder="0"
                                        data-remaining='<%# Eval("REMAINING_QTY") %>'
                                        onkeypress="return isNumberKey(event)"
                                        oninput="validateQty(this)" />

                                    <%-- Hidden: Work Order ID --%>
                                    <asp:HiddenField ID="hfID" runat="server" Value='<%# Eval("ID") %>' />

                                    <%-- Hidden: LOG_ID (used for cumulative REJE_QTY / OK_QTY update) --%>
                                    <asp:HiddenField ID="hfLogID" runat="server" Value='<%# Eval("LOG_ID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- OK Qty (this session, accepted qty entered by QC user) --%>
                            <asp:TemplateField HeaderText="OK Qty">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtOkQty" runat="server"
                                        CssClass="form-control text-center"
                                        Width="110px" placeholder="0"
                                        data-remaining='<%# Eval("REMAINING_QTY") %>'
                                        onkeypress="return isNumberKey(event)"
                                        oninput="validateQty(this)" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- QC Remarks --%>
                            <asp:TemplateField HeaderText="QC Remarks">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemarks" runat="server"
                                        CssClass="form-control" TextMode="MultiLine" Rows="2"
                                        placeholder="Enter QC remarks..." Width="100%"
                                        Text='<%# Eval("REJECT_REMARKS") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- IMAGE UPLOAD --%>
                            <asp:TemplateField HeaderText="IMAGE UPLOAD (Optional)" ItemStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control"
                                        accept=".pdf" ToolTip="Upload PDF (optional)" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="text-center mt-4 mb-3">
                    <asp:Button ID="btnSaveQC" runat="server" Text="SAVE"
                        CssClass="btn SaveButton" Font-Size="14px"
                        OnClick="btnSaveQC_Click"
                        OnClientClick="hideSaveButton();" />
                </div>
            </div>
        </div>

        <%-- QC History Grid --%>
        <div class="x_panel mt-5">
            <div style="overflow-x:auto;">
                <asp:GridView ID="gvQCHistory" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-striped table-bordered MOT"
                    OnRowCommand="gvQCHistory_RowCommand"
                    HeaderStyle-BackColor="#005BAC" HeaderStyle-ForeColor="White">
                    <Columns>
                        <asp:TemplateField HeaderText="S.NO">
                            <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FG_QC_NO" HeaderText="FG QC NO" />
                        <asp:BoundField DataField="PART_ID" HeaderText="PART NO" />
                        <asp:BoundField DataField="QTY" HeaderText="REJECTED QTY"
                            ItemStyle-ForeColor="Red" ItemStyle-Font-Bold="true" />
                        <asp:BoundField DataField="F_REMARK" HeaderText="REMARKS" />
                        <asp:TemplateField HeaderText="QC PDF">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDownloadPdf" runat="server"
                                    Text="Download PDF"
                                    CommandName="DownloadPDF"
                                    CommandArgument='<%# Eval("FG_QC_NO") + "|" + Eval("PART_ID") %>'>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="F_USER_STAMP" HeaderText="USER" />
                        <asp:BoundField DataField="F_TIME_STAMP" HeaderText="DATE / TIME"
                            DataFormatString="{0:dd-MM-yyyy HH:mm}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $("#<%= GridFGQC.ClientID %>").DataTable({
            bLengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            bFilter: true,
            bSort: true,
            bPaginate: true,
            autoWidth: false,
            columns: [
                null, // S.No
                null, // Select
                null, // WO NO
                null, // FG PART NO
                null, // FG PART NAME
                null, // WO QTY
                null, // PRODUCED QTY
                null, // REMAINING QTY
                null, // Rejected Qty
                null, // OK Qty
                null, // QC Remarks
                null  // Image Upload
            ],
            columnDefs: [
                { targets: [5, 6], visible: false, searchable: false }
            ]
        });

        $("#<%= gvQCHistory.ClientID %>").DataTable({
            lengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            searching: true,
            ordering: true,
            paging: true
        });

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode !== 46)
                return false;
            return true;
        }

        // Combined check: Rejected Qty + OK Qty entered in this session cannot exceed Remaining Qty
        function validateQty(input) {
            var $input = $(input);
            var $row = $input.closest('tr');
            var $reject = $row.find("input[id*='txtRejectedQty']");
            var $ok = $row.find("input[id*='txtOkQty']");
            var remaining = parseFloat($input.data('remaining')) || 0;
            var rejectVal = parseFloat($reject.val()) || 0;
            var okVal = parseFloat($ok.val()) || 0;
            var total = rejectVal + okVal;

            $reject.removeClass("error-highlight");
            $ok.removeClass("error-highlight");

            if (total > remaining) {
                $("#<%= lbalert.ClientID %>")
                    .html("Rejected + OK Qty cannot exceed <strong>Remaining Qty (" + remaining + ")</strong>")
                    .addClass("blinking-text")
                    .css("color", "red")
                    .stop().fadeIn();
                $input.addClass("error-highlight");
                setTimeout(function () { $input.val("").focus(); }, 300);
                setTimeout(function () { $("#<%= lbalert.ClientID %>").fadeOut(); }, 5000);
            }
        }

        function hideSaveButton() {
            document.getElementById('<%= btnSaveQC.ClientID %>').style.display = 'none';
        }
    </script>
</asp:Content>
