<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GENERALREQ.aspx.cs" Inherits="IERP.PURCHASE.GENERALREQ" %>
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
    <script src="https://cdnjs.cloudflare.com/ajax/libs/print-js/1.6.0/print.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 5 seconds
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
        .MOT th{
            background:#005BAC;
            color:white;
        }
        .SaveButton{
            background:#005BAC;
            color:white;
        }
        .ClearButton{
            background:#000;
            color:white;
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
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">MATERIAL ISSUE</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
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
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="MATREQ_NO" HeaderText="Request No" />
                            <asp:BoundField DataField="REQ_DATE" HeaderText="Request Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                            <asp:BoundField DataField="ISSUED_DATE" HeaderText="Issued Date" />
                            <asp:BoundField DataField="LINE_NUMBER" HeaderText="Line Number" />
                            <asp:TemplateField HeaderText="Option" SortExpression="">
                                <ItemTemplate>
                                    <div style="text-align: center;">
<asp:LinkButton 
    runat="server" 
    Text="Issue" 
    OnCommand="Issue_Command" 
    CommandName="Issue" 
    CssClass="btn SaveButton btn1"
    CommandArgument='<%# 
        Eval("MATREQ_NO") + "|" + 
        Eval("REQ_DATE") + "|" + 
        Eval("ISSUED_DATE") + "|" + 
        Eval("LINE_NUMBER") + "|" + 
        Eval("PART_NO") 
    %>'
    ToolTip="Issue">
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
                        <label for="Description" class="col-sm-3 col-form-label required">Material Req No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtmatreqno" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Date</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtdate" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Line</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtline" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Issued Date</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtissuedate" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4" style="display:none">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Work Order No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtwoid" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4" >
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Item No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtitemno" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4" >
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Item Name</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtitemname" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Requested Qty</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtreqty" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row" style="text-align: center">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <div class="col-lg-1"></div>
                        <div class="col-lg-12">
                            <asp:GridView ID="gvStock" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT" style="min-width:90vw">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Height="35px">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GR NO" ControlStyle-Width="180px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtgr" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("GR_NO") %>' Text='<%# Eval("GR_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date" ControlStyle-Width="180px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtdate" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("TIMESTAMP") %>' Text='<%# Eval("TIMESTAMP") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Location" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtloc" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("RACK_NO") %>' Text='<%# Eval("RACK_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="BATCH" ControlStyle-Width="150px" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtbat" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("BATCH_NO") %>' Text='<%# Eval("BATCH_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Stock" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtstockqty" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("QTY") %>' Text='<%# Eval("QTY") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qty" ControlStyle-Width="150px">
                                        <ItemTemplate>
<asp:TextBox 
    runat="server" 
    ID="txtqty"
    TextMode="Number"
    step="any"
    min="0"
    BorderStyle="Groove"
    oninput="validateQtyLimit(this)">
</asp:TextBox>
                                            <span class="error-message" style="color:red; display:none;"></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Comment" ControlStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtcomment" BorderStyle="Groove" onkeypress="return isAlphanumeric(event);" min="1"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-lg-1"></div>
                    </div>
                    <div style="text-align: center">
                        <br />
                        <asp:Button runat="server" Text="Save" ID="btnSave" class="btn SaveButton btn1" TabIndex="13" OnClick="btnSave_Click" OnClientClick="hideSaveButton();"/>
                        <button type="button" class="btn ClearButton btn1" onclick="hideModal()">Back</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
                            <script type="text/javascript">
                                function hideSaveButton() {
                                    document.getElementById('<%= btnSave.ClientID %>').style.display = 'none';
                                }
                            </script>
    <!-- Modal Popup -->
    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
        function validateQtyLimit(element) {
            // Get the entered quantity
            var enteredQty = parseFloat(element.value);
            // Get the row containing the TextBox
            var row = element.closest('tr');
            // Get the stock quantity from txtstockqty in the same row
            var stockQty = parseFloat(row.querySelector('input[id*="txtstockqty"]').value);
            // Get the error message span in the same row
            var errorSpan = row.querySelector('.error-message');
            // Validate the entered quantity
            if (!isNaN(enteredQty) && !isNaN(stockQty) && enteredQty > stockQty) {
                // Show error message
                errorSpan.textContent = 'Entered quantity cannot exceed stock (' + stockQty + ')';
                errorSpan.style.display = 'inline';
                // Highlight the input with red border
                element.style.border = '2px solid red';
                // Clear the input
                element.value = '';
                // Reset error message and border after 1.5 seconds
                setTimeout(function () {
                    errorSpan.textContent = '';
                    errorSpan.style.display = 'none';
                    element.style.border = '1px solid #ccc';
                }, 1500);
            } else {
                // Clear any previous error
                errorSpan.textContent = '';
                errorSpan.style.display = 'none';
                element.style.border = '1px solid #ccc';
            }
        }
        function showError($error, $element, message) {
            $error.text(message).show();
            $element.val('');
            $element.css('border', '2px solid red');
            setTimeout(function () {
                $error.text('').hide();
                $element.css('border', '1px solid #ccc');
            }, 1500);
        }
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=GridDetail]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>
    <script>
        // Function to allow only numbers to be entered
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            var inputField = evt.target;
            // Allow only numbers (0-9)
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
            // Get all elements with class 'required' for validation
            document.querySelectorAll('.required-field').forEach(function (element) {
                if (element.value.trim() === "") {
                    isValid = false;
                    element.style.borderColor = "red"; // Highlight empty field
                } else {
                    element.style.borderColor = ""; // Reset border if filled
                }
            });
            // Show alert if any required fields are empty
            if (!isValid) {
                alert("Please fill in all required fields.");
            }
            return isValid; // Only submit if all fields are valid
        }
    </script>
</asp:Content>