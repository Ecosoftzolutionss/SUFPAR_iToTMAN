<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRODUCTION_REJECTIONAL_APPROVED.aspx.cs" Inherits="IERP.PRODUCTION_REJECTIONAL_APPROVED" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>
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
        .modal .rejected-images img {
            width: 100px;
            height: auto;
            margin: 5px;
            max-height: 100px;
        }
    </style>
    <style>
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            overflow: auto;
            margin-left: 34px;
            background-color: rgba(0, 0, 0, 0.6);
        }
        .modal-content {
            background-color: #fff;
            margin: 5% auto;
            padding: 20px;
            border-radius: 5px;
            width: 60%;
            max-height: 90vh;
            overflow-y: auto;
            position: relative;
        }
        .modal .close {
            position: absolute;
            top: -2px;
            right: 15px;
            font-size: 28px;
            font-weight: bold;
            color: #333;
            cursor: pointer;
        }
        .modal .close:hover {
            color: red;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PRODUCTION REJECTION APPROVAL</span>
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
            <br />
            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
            <br />
            <div class="col-lg-12">
                <div class="x_panel"> 
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT" style="width: 90vw;" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="WORK_ORDER_NO" HeaderText="Work Order No" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                            <asp:BoundField DataField="QUANTITY_TO_PRODUCE" HeaderText="Quantity to produce" />
                            <asp:TemplateField HeaderText="Action" SortExpression="">
                                <ItemTemplate>
                                    <div style="text-align: center;">
                                        <asp:LinkButton
                                            runat="server"
                                            Text="Approved"
                                            OnCommand="View_Command"
                                            CommandName="View"
                                            CssClass="btn SaveButton btn1"
                                            CommandArgument='<%# Eval("WORK_ORDER_NO") + "|" + Eval("PART_NO") %>'
                                            ToolTip="View and Approve">
                                        </asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Popup -->
<div id="viewModal" class="modal">
    <div class="modal-content">
        <span class="close" onclick="hideModal()">&times;</span>
        <div class="row">
            <div class="col-lg-12">
                <table class="data-table" style="width: 100%; border-collapse: collapse;">
                    <tr>
                        <th style="width: 30%; padding: 8px; border: 1px solid #ddd; font-weight: bold;">Work Order No</th>
                        <td style="width: 70%; padding: 8px; border: 1px solid #ddd;">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtwoid" TabIndex="1" />
                        </td>
                    </tr>
                    <tr>
                        <th style="width: 30%; padding: 8px; border: 1px solid #ddd; font-weight: bold;">Part No</th>
                        <td style="width: 70%; padding: 8px; border: 1px solid #ddd;">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtpartno" TabIndex="2" />
                        </td>
                    </tr>
                    <tr>
                        <th style="width: 30%; padding: 8px; border: 1px solid #ddd; font-weight: bold;">Part Name</th>
                        <td style="width: 70%; padding: 8px; border: 1px solid #ddd;">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtpartname" TabIndex="3" />
                        </td>
                    </tr>
                    <tr>
                        <th style="width: 30%; padding: 8px; border: 1px solid #ddd; font-weight: bold;">Remarks</th>
                        <td style="width: 70%; padding: 8px; border: 1px solid #ddd;">
                            <asp:TextBox runat="server" CssClass="form-control" ID="txtremarks" TabIndex="5" TextMode="MultiLine" Rows="4" />
                        </td>
                    </tr>
                </table>

                <h3>Rejection Details</h3>
                <asp:GridView ID="gvRejectionDetails" runat="server" AutoGenerateColumns="False" CssClass="data-table" 
                    style="width: 100%; border-collapse: collapse; margin-top: 20px;" TabIndex="6">
                    <Columns>
                            <asp:BoundField DataField="MTR_NO" HeaderText="Material Req No" ItemStyle-Width="10%" />
                        <asp:BoundField DataField="SUBPART_NO" HeaderText="Subpart No" ItemStyle-Width="15%" />
                        <asp:BoundField DataField="QUANTITY_TO_PRODUCE" HeaderText="Quantity to Produce" ItemStyle-Width="15%" />
                        <asp:BoundField DataField="PRODUCED_QUANTITY" HeaderText="Produced Quantity" ItemStyle-Width="15%" />
                        <asp:BoundField DataField="AVAILABLE_QTY" HeaderText="Available Quantity" ItemStyle-Width="15%" />
                        <asp:BoundField DataField="REJECTED_QTY" HeaderText="Reject Quantity" ItemStyle-Width="15%" />
                        <asp:TemplateField HeaderText="Rejected Part Images" ItemStyle-Width="30%">
                            <ItemTemplate>
                                <div class="rejected-images">
                                    <%# Eval("PART_IMAGE") != DBNull.Value ? "<img src='data:image/png;base64," + Convert.ToBase64String((byte[])Eval("PART_IMAGE")) + "' alt='Rejected Part Image' style='max-width: 100px; margin: 5px;' />" : "No Image" %>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="gridview-header" />
                    <RowStyle CssClass="gridview-row" />
                </asp:GridView>
            </div>
        </div>
        <div style="text-align: center; margin-top: 20px;">
            <asp:Button runat="server" Text="Approve" ID="btnApprove" CssClass="btn SaveButton" TabIndex="7" OnClick="btnApprove_Click" />
            <asp:Button runat="server" Text="Cancel" ID="btnCancel" CssClass="btn ClearButton" TabIndex="8" OnClick="btnCancel_Click" />
        </div>
    </div>
</div>

    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
    </script>
    <script type="text/javascript">
        function initDataTable() {
            if ($.fn.DataTable.isDataTable("[id*=GridDetail]")) {
                $("[id*=GridDetail]").DataTable().clear().destroy();
            }
            $("[id*=GridDetail]").DataTable({
                bLengthChange: true,
                lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                bFilter: true,
                bSort: true,
                bPaginate: true
            });
        }
        function initDataTable() {
        if ($.fn.DataTable.isDataTable("[id*=gvRejectionDetails]")) {
            $("[id*=gvRejectionDetails]").DataTable().clear().destroy();
        }
        $("[id*=gvRejectionDetails]").DataTable({
            bLengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            bFilter: true,
            bSort: true,
            bPaginate: true
        });
        }

        $(document).ready(function () {
            initDataTable();
        });

        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
            initDataTable();
        });

    </script>
    <script>
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            var inputField = evt.target;
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            if (inputField.value.length === 0 && !(charCode === 55 || charCode === 56 || charCode === 57)) {
                return false;
            }
            return true;
        }
    </script>
    <script>
        function validateRequiredFields() {
            let isValid = true;
            document.querySelectorAll('.required-field').forEach(function (element) {
                if (element.value.trim() === "") {
                    isValid = false;
                    element.style.borderColor = "red";
                } else {
                    element.style.borderColor = "";
                }
            });
            if (!isValid) {
                alert("Please fill in all required fields.");
            }
            return isValid;
        }
    </script>
</asp:Content>