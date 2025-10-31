<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TROLLEY_MASTER.aspx.cs" Inherits="IERP.TROLLEY_MASTER" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />
    <script src="Referpak/dropdown/select2.min.js"></script>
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
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">TROLLEY MASTER</span>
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
            <div class="col-md-12">
                <div class="x_panel">

                    <div class="x_content">
                        <div class="row">
                            <br />
                            <div class="col-lg-3.6 ">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">TROLLEY ID </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox 
                                            runat="server" 
                                            class="form-control" 
                                            ID="txttrolleyid" 
                                            TabIndex="1" 
                                            required="" 
                                            style="display: inline-block;" 
                                            oninput="validateNoSpecialChars(this);" />
                                        <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1" TabIndex="1" required=""></asp:TextBox>--%>
                                    </div>
                                </div>

                            </div>

                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">TROLLEY NAME</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txttrolleyname" TabIndex="5" required="" Style="text-transform: uppercase" oninput="validateNoSpecialChars(this);"></asp:TextBox>
                                        <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                    </div>
                                </div>

                            </div>

                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">TROLLEY WEIGHT</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txttrolleyweight" TabIndex="5"
                                            onkeypress="return isDecimalKey(event)" required=""></asp:TextBox>

                                        <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                    </div>
                                </div>

                            </div>


                        </div>
                        <br />
                        <%--  Adding item names --%>
                        <div class="row">
                             <div class="col-md-5">
                        
                            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                           </div>
                             <div class="col-md-6">
                                 <asp:Button runat="server" Text="Save" ID="btn_Save" class="btn btn-primary btn1" TabIndex="13" OnClientClick="return validateRequiredFields();" OnClick="btn_Save_Click" />
                            <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" UseSubmitBehavior="false" OnClick="btn_clear_Click" />
                       </div>
                                 </div>


                    </div>
                </div>
            </div>
       
        

        <div class="col-lg-12">
            <div class="x_panel">
                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid"
                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowCommand="GridDetail_RowCommand">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="TAX_TYPE" HeaderText="Tax Type" ItemStyle-HorizontalAlign="Center" />--%>
                        <asp:BoundField DataField="TROLLEY_ID" HeaderText="TROLLEY ID" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="TROLLEY_NAME" HeaderText="TROLLEY NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="TROLLEY_WEIGHT" HeaderText="TROLLEY WEIGHT" ItemStyle-HorizontalAlign="Center" />
                        <asp:TemplateField HeaderText="ACTION">
                            <ItemTemplate>
                                                                 <div style="display: flex; justify-content: space-around; align-items: center;"">

                                <asp:LinkButton runat="server" OnCommand="edit_Command1" CommandName="edit_Command1" CommandArgument='<%#Eval("ID")%>' ToolTip="Edit" Style="padding: 5px; color: blue"><i class="fa fa-pencil "></i></asp:LinkButton>
                                <asp:LinkButton runat="server" OnCommand="delete_Command1" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 5px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Row?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                                <%-- <asp:LinkButton runat="server"  CommandName="view" CommandArgument='<%#Eval("ID")%>' ToolTip="view" Style="padding: 10px; color: deepskyblue"><i class="fa fa-eye " aria-hidden="true" ></i></asp:LinkButton>--%>
                           </div>
                                                                     </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
        <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
 </div>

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

    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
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
        // Function to allow only numbers to be entered
        function isNumberKeypincode(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            // Allow only numbers (0-9)
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            return true;
        }
    </script>
    <script type="text/javascript">
        function isDecimalKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            var inputField = evt.target;

            // Allow numbers (0-9), dot (.), and backspace
            if ((charCode < 48 || charCode > 57) && charCode !== 46) {
                return false;
            }

            // Ensure only one dot (.) is allowed
            if (charCode === 46 && inputField.value.indexOf('.') !== -1) {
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
                alert("Please fill all required fields.");
            }

            return isValid;  // Only submit if all fields are valid
        }
    </script>
    <script type="text/javascript">
        function validateNoSpecialChars(input) {
            // Remove special characters
            input.value = input.value.replace(/[^a-zA-Z0-9]/g, '');
        }
    </script>


</asp:Content>
