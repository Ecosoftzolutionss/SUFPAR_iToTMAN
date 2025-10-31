<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRODUCTION_REJECT.aspx.cs" Inherits="IERP.PRODUCTION_REJECT" %>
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
                padding: 10px;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
        }
    </style>
    <style>
        /* Modal background */
        .modal {
            display: none; /* Hidden by default */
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
        /* Modal content box */
        .modal-content {
            background-color: #fff;
            margin: 5% auto;
            padding: 20px;
            border-radius: 5px;
            width: 95%;
            max-height: 90vh;
            overflow-y: auto;
            position: relative;
        }
        /* Close button */
        .modal .close {
            position: absolute;
            top: 10px;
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">Material Rejection</span>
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
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT" style="width: 90vw;" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="WO_NO" HeaderText="Work Order No" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                            <asp:BoundField DataField="WORK_ORDER_QTY" HeaderText="Quantity to produce" />
                            <asp:TemplateField HeaderText="Action" SortExpression="">
                                <ItemTemplate>
                                    <div style="text-align: center;">
                                        <asp:LinkButton
                                            runat="server"
                                            Text="Reject"
                                            OnCommand="Reject_Command"
                                            CommandName="Reject"
                                            CssClass="btn SaveButton btn1"
                                            CommandArgument='<%# Eval("WO_NO") + "|" + Eval("PART_NO") + "|" + Eval("WORK_ORDER_QTY")%>'
                                            ToolTip="Reject">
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
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Work Order No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtwoid" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Part No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtpartno" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Part Name</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtpartname" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4" style="display:none">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Employee No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtempno" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4" style="display:none">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Employee Name</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtempname" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Quantity to produce</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtqtyproduce" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Produced Quantity</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtproducedqty" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="txtremaing" class="col-sm-3 col-form-label required">Remaining Quantity</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtremaing" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row" style="text-align: center">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <div class="col-lg-1"></div>
                        <div class="col-lg-12" style="max-height: 40vh;
    overflow-y: scroll;">
                            <asp:GridView ID="gvRejection" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT" Style="min-width: 87vw;" DataKeyNames="SubPartNo">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Height="35px">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# Container.DataItemIndex + 1 %>' CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Material ReqNo" ControlStyle-Width="150px" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="materialreqno" BorderStyle="None" Text='<%# Eval("MatReqNo") %>' ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Subpart No" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtsubpartno" BorderStyle="None" Text='<%# Eval("SubPartNo") %>' ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Subpart Name" ControlStyle-Width="250px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtsubpartname" BorderStyle="None" Text='<%# Eval("SubPartName") %>' ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Usage" ControlStyle-Width="100px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtusage" BorderStyle="None" Text='<%# Eval("Usage") %>' ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Issued Qty" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server"
                                                ID="txtissue"
                                                CssClass="form-control"
                                                Text='<%# Eval("IssuedQty") %>'
                                                TextMode="Number"
                                                TabIndex="4"
                                                ReadOnly="true">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                         <asp:TemplateField HeaderText="Available Qty" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server"
                                                ID="txtissuedqty"
                                                CssClass="form-control"
                                                Text='<%# Eval("AvailableQty") %>'
                                                TextMode="Number"
                                                TabIndex="4"
                                                ReadOnly="true">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Rejected Qty" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" 
                                                ID="txtrejqty" 
                                                TextMode="Number" 
                                                CssClass="form-control" 
                                                TabIndex="4" 
                                                onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);"
                                                min="1" 
                                                oninput="validateQtyLimit(this)">
                                            </asp:TextBox>
                                            <span class="error-message" style="color: red; display: none;"></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Image Upload" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fuImage" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-lg-1"></div>
                    </div>
                    <div style="text-align: center; margin-top: 10px;">
                        <asp:Button runat="server" Text="Save" ID="btnSave" CssClass="btn SaveButton btn1" TabIndex="13" OnClick="btnSave_Click" />
                    </div>
                </div>



            </div>
            <asp:GridView ID="gvOutputParts" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT" Style="min-width: 87vw;">
    <Columns>
        <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
                <asp:TemplateField HeaderText="Sub-Assembly Part No" ControlStyle-Width="150px">
            <ItemTemplate>
                <asp:TextBox runat="server" ID="txtSubPartNo" BorderStyle="None" Text='<%# Eval("SubPartNo") %>' ReadOnly="true"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Output Part No" ControlStyle-Width="150px">
            <ItemTemplate>
                <asp:TextBox runat="server" ID="txtOutPartNo" BorderStyle="None" Text='<%# Eval("OutPartNo") %>' ReadOnly="true"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Output Part Name" ControlStyle-Width="250px">
            <ItemTemplate>
                <asp:TextBox runat="server" ID="txtOutPartName" BorderStyle="None" Text='<%# Eval("OutPartName") %>' ReadOnly="true"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Output Usage" ControlStyle-Width="100px">
            <ItemTemplate>
                <asp:TextBox runat="server" ID="txtOutputUsage" BorderStyle="None" Text='<%# Eval("OutputUsage") %>' ReadOnly="true"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>
                <asp:TemplateField HeaderText="Output Availble" ControlStyle-Width="100px">
            <ItemTemplate>
                <asp:TextBox runat="server" ID="txtAvail" BorderStyle="None" Text='<%# Eval("AvailableQty") %>' ReadOnly="true"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
        </div>
    </div>
    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
        function validateQtyLimit(element) {
            var enteredQty = parseInt(element.value);
            var row = element.closest('tr');
            var issuedQtyTextbox = row.querySelector("input[id*='txtissuedqty']");
            var maxQty = parseInt(issuedQtyTextbox.value);
            var errorSpan = row.querySelector('.error-message');
            if (!isNaN(enteredQty) && !isNaN(maxQty)) {
                if (enteredQty <= 0 || enteredQty > maxQty) {
                    errorSpan.textContent = 'Rejected quantity must be greater than 0 and not exceed Available quantity (' + maxQty + ')';
                    errorSpan.style.display = 'inline';
                    element.style.border = '2px solid red';
                    element.value = '';
                    setTimeout(function () {
                        errorSpan.textContent = '';
                        errorSpan.style.display = 'none';
                        element.style.border = '1px solid #ccc';
                    }, 1500);
                } else {
                    errorSpan.textContent = '';
                    errorSpan.style.display = 'none';
                    element.style.border = '1px solid #ccc';
                }
            }
        }
    </script>

    <script type="text/javascript">
        $("[id*=GridDetail]").DataTable({
            bLengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            bFilter: true,
            bSort: true,
            bPaginate: true,
            columnDefs: [
                { targets: [5, 6], visible: false } // adjust indexes of hidden columns
            ]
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