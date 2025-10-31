<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GENERALISSUE.aspx.cs" Inherits="IERP.PURCHASE.GENERALISSUE" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

        <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
<script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
<script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>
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
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">GENERAL ISSUE</span>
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
            <div class="col-lg-12">
                <div class="x_panel">
                    <div class="row">
                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">WO ID</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtwoid" TabIndex="4"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">Item No</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtitemno" TabIndex="4"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">Item Name</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtitemname" TabIndex="4"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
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
                                <label for="Description" class="col-sm-3 col-form-label required">Requested Qty</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtreqty" TabIndex="4"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row" style="text-align: center">
            <div class="col-lg-12">
                <div class="x_panel">
                    <div class="col-lg-1"></div>
                    <div class="col-lg-12">
                        <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT" style="min-width:90vw">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Height="35px">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="GR NO" ControlStyle-Width="70px">
     <ItemTemplate>
         <asp:TextBox ID="txtgr" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("GR_NO") %>' Text='<%# Eval("GR_NO") %>' runat="server"></asp:TextBox>
     </ItemTemplate>
 </asp:TemplateField>
                              <%--  <asp:TemplateField HeaderText="ID" ControlStyle-Width="70px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtid" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("ID") %>' Text='<%# Eval("ID") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Date" ControlStyle-Width="180px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtdate" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("TIMESTAMP") %>' Text='<%# Eval("TIMESTAMP") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Location" ControlStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtloc" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("STORE_NAME") %>' Text='<%# Eval("STORE_NAME") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField DataField="QTY" HeaderText="Stock" HeaderStyle-Width="150px" />--%>
                                <asp:TemplateField HeaderText="BATCH" ControlStyle-Width="150px">
    <ItemTemplate>
        <asp:TextBox ID="txtbat" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("BATCH_NO") %>' Text='<%# Eval("BATCH_NO") %>' runat="server"></asp:TextBox>
    </ItemTemplate>
</asp:TemplateField>
                                <asp:TemplateField HeaderText="Stock" ControlStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtstockqty" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("QTY") %>' Text='<%# Eval("QTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Qty" ControlStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtqty" TextMode="Number" BorderStyle="Groove" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Comment" ControlStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtcomment" BorderStyle="Groove" onkeypress="return isAlphanumeric(event);" min="1"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%-- <asp:TemplateField HeaderText="Option" SortExpression="" ControlStyle-Width="100px">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="Add" CommandArgument='<%# Eval("ID") %>' ToolTip="Add" Style="padding: 10px; color: lawngreen"><i class="fa fa-print"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="col-lg-1"></div>
                </div>
                <div style="text-align: center">
                    <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                    <br />
                    <asp:Button runat="server" Text="Save" ID="btn_SaveTransport" class="btn SaveButton btn1" TabIndex="13" OnClick="btn_SaveTransport_Click" />
                    <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="Clear_Click" />
                </div>
            </div>
        </div>
    </div>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
<asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
    <!-- Modal Popup -->

    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
    </script>


    <%--  <script type="text/javascript">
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
    </script>--%>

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
                    element.style.borderColor = "red";  // Highlight empty field
                } else {
                    element.style.borderColor = "";  // Reset border if filled
                }
            });

            // Show alert if any required fields are empty
            if (!isValid) {
                alert("Please fill in all required fields.");
            }

            return isValid;  // Only submit if all fields are valid
        }
    </script>
</asp:Content>