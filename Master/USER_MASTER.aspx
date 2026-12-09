<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="USER_MASTER.aspx.cs" Inherits="IERP.USER_MASTER" %>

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

    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
    </script>
    <script type="text/javascript">
        function openModal2() {
            $('#myModal3').modal('show');
        }
    </script>
    <script type="text/javascript">
        function openModal3() {
            $('#myModal1').modal('show');
        }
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
        input[type="password"]::-ms-reveal,
input[type="password"]::-ms-clear {
    display: none;
}
/*done*/

        .blinking-text {
            animation: blink 1s infinite;
        }

        .form-control {
            height: 30PX;
            padding: .375rem .75rem;
            font-size: 0.9rem;
            color: #080808 !important;
            FONT-STRETCH: ultra-expanded;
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
.form-control {
    height: auto !important;
    min-height: 30px;
    white-space: normal;
    word-break: break-all;
}
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">USER MASTER</span>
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
        <!-- First Row: User Name, Password, Confirm Password -->
        <div class="col-lg-4">
            <div class="form-group row">
                <label for="txtusername" class="col-sm-4 col-form-label required">User Name</label>
                <div class="col-sm-7">
                    <asp:TextBox runat="server" class="form-control" ID="txtusername" TabIndex="1"
                        Style="text-transform: uppercase" onkeypress="return isAlphanumeric(event)"></asp:TextBox>
                </div>
            </div>
        </div>
                        <div class="col-lg-4">
            <div class="form-group row">
                <label for="ddldept" class="col-sm-4 col-form-label required">Department</label>
                <div class="col-sm-7">
                    <asp:DropDownList runat="server" class="form-control" ID="ddldept"
                        AutoPostBack="True" OnSelectedIndexChanged="ddldept_SelectedIndexChanged"
                        TabIndex="2">
                    </asp:DropDownList>
                </div>
            </div>
        </div>

<div class="col-lg-4">
            <div class="form-group row">
                <label for="txtpwd" class="col-sm-4 col-form-label required">Password</label>
                <div class="col-sm-7 position-relative">
                    <asp:TextBox runat="server" class="form-control" ID="txtpwd" TabIndex="5"
                        TextMode="Password"
                        Style="text-transform: uppercase; padding-right: 30px;" onkeypress="return isAlphanumeric(event)">
                    </asp:TextBox>
                   <%-- <i class="fas fa-eye toggle-password" onclick="togglePassword('<%= txtpwd.ClientID %>')" 
                       style="position: absolute; right: 10px; top: 50%; transform: translateY(-50%); cursor: pointer;"
                       aria-label="Toggle password visibility"></i>--%>
                    <i class="fas fa-eye-slash toggle-password"
   style="position:absolute; right:10px; top:50%; transform:translateY(-50%); cursor:pointer;"
   onclick="togglePassword('<%= txtpwd.ClientID %>', this)">
</i>

                </div>
            </div>
        </div>
        <div class="col-lg-4">
            <div class="form-group row">
                <label for="txtconpwd" class="col-sm-4 col-form-label required">Confirm Password</label>
                <div class="col-sm-7 position-relative">
                    <asp:TextBox runat="server" class="form-control" ID="txtconpwd" TabIndex="5"
                        TextMode="Password"
                        Style="text-transform: uppercase; padding-right: 30px;" onkeypress="return isAlphanumeric(event)">
                    </asp:TextBox>
                   <%-- <i class="fas fa-eye toggle-password" onclick="togglePassword('<%= txtconpwd.ClientID %>')" 
                       style="position: absolute; right: 10px; top: 50%; transform: translateY(-50%); cursor: pointer;"
                       aria-label="Toggle password visibility"></i>--%>
                                        <i class="fas fa-eye-slash toggle-password"
   style="position:absolute; right:10px; top:50%; transform:translateY(-50%); cursor:pointer;"
   onclick="togglePassword('<%= txtconpwd.ClientID %>', this)">
</i>
                </div>
            </div>
        </div>
        <div class="col-lg-4">
    <div class="form-group row">
        <label for="txtSystemNo" class="col-sm-4 col-form-label required">System No</label>
        <div class="col-sm-7">
            <asp:TextBox runat="server" class="form-control" ID="txtSystemNo" TabIndex="2">
            </asp:TextBox>
        </div>
    </div>
</div>

                <div class="col-lg-4" style="display:none;">
            <div class="form-group row">
                <label for="FileUpload1" class="col-sm-4 col-form-label required">Signature</label>
                <div class="col-sm-7" style="    padding-top: 10px;">
                    <asp:FileUpload ID="FileUpload1" runat="server"/>
                    <small style="color: #666;">(Max 5MB)</small>
                </div>
            </div>
        </div>
    </div>

    <div class="row mt-3">
        <!-- Second Row: Department, Signature, Division -->




        <div class="col-lg-4" style="display:none">
            <div class="form-group row" id="divDivision" runat="server">
                <label for="txtDivision" class="col-sm-5 col-form-label required" id="lblDivision" visible="false">Division</label>
                <div class="col-sm-7">
                    <asp:TextBox ID="txtDivision" runat="server" CssClass="form-control" ReadOnly="True"></asp:TextBox>
                </div>
            </div>
        </div>
    </div>
</div>

                        <br />
                        <%--  Adding item names --%>

                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Save" runat="server" Text="Save" TabIndex="10" CssClass="btn btn1 SaveButton" OnClick="Save_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn1 ClearButton" OnClick="Clear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="USER_ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="USER_NAME" HeaderText="User Name" ItemStyle-HorizontalAlign="Center" />
             <%--               <asp:BoundField DataField="DISPLAY_NAME" HeaderText="Display Name" ItemStyle-HorizontalAlign="Center" />--%>
                            <asp:BoundField DataField="USER_DEPT" HeaderText="Department" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="USER_DIV" HeaderText="Division" ItemStyle-HorizontalAlign="Center"/>
                            <%--                        <asp:BoundField DataField="igst" HeaderText="Designation" ItemStyle-HorizontalAlign="Center" />--%>
                            <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                                    <div style="display: flex; justify-content: space-around; align-items: center;">

                                        <asp:LinkButton runat="server" CommandName="view" OnCommand="view_Command" CommandArgument='<%#Eval("USER_ID")%>' ToolTip="View" Style="padding: 10px; color: deepskyblue"><i class="fa fa-eye "></i></asp:LinkButton>
                                        <asp:LinkButton runat="server" CommandName="edit" OnCommand="edit_Command" CommandArgument='<%#Eval("USER_ID")%>' ToolTip="Edit" Style="padding: 10px; color: blue"><i class="fa fa-pencil "></i></asp:LinkButton>
                                        <%--                                <asp:LinkButton runat="server" CommandName="Delete" OnCommand="delete_Command"  CommandArgument='<%#Eval("USER_ID")%>' ToolTip="Delete" Style="padding: 10px; color: red"><i class="fa fa-trash " aria-hidden="true" ></i></asp:LinkButton>--%>
                                        <asp:LinkButton runat="server" OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("USER_ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this user?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
<%--                                        <asp:LinkButton CommandName="previledge" OnCommand="previledge_Command" CommandArgument='<%#Eval("USER_ID") %>' runat="server" Style="padding: 10px; color: green" ToolTip="Privilage"><i class="fa fa-user-secret"></i></asp:LinkButton>--%>
                                        <asp:LinkButton CommandName="previledge1" OnCommand="previledge1_Command" CommandArgument='<%#Eval("USER_ID") %>' runat="server" Style="color: palevioletred" ToolTip="Privilage"><i class="fa fa-user-secret"></i></asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <!-- Modal Header -->
                <div class="modal-header">
                    <h4 class="modal-title">View Details</h4>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>

                <!-- Modal body -->
                <div class="modal-body">
                    <div class="row">
                        <br />
                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label">User Name </label>
                                <div class="col-sm-7">
                                    <asp:Label runat="server" ID="lbuser" ReadOnly="true" class="form-control"></asp:Label>
                                </div>
                            </div>
                          <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label">Password</label>
                                <div class="col-sm-7">
                                    <asp:Label runat="server" ID="lbpwd" class="form-control"></asp:Label>
                                </div>
                            </div>

                        </div>
                        <div class="col-lg-4">
<%--                            <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label">Display Name</label>
                                <div class="col-sm-7">
                                    <asp:Label runat="server" ID="lbdisname" class="form-control"></asp:Label>
                                </div>
                            </div>--%>
                                                        <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label">Department</label>
                                <div class="col-sm-7">
                                    <asp:Label runat="server" ID="lbdept" class="form-control"></asp:Label>
                                </div>
                            </div>



                                                        <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label">Confirm Password</label>
                                <div class="col-sm-7">
                                    <asp:Label runat="server" ID="lbconpwd" class="form-control"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-4">
                                                        <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label">Division</label>
                                <div class="col-sm-7">
                                    <asp:Label runat="server" ID="lbdivision" class="form-control"></asp:Label>
                                </div>
                            </div>
                            <div class="form-group row">
    <label class="col-sm-5 col-form-label">System No</label>
    <div class="col-sm-7">
        <asp:Label runat="server" ID="lbSystemNo" class="form-control"></asp:Label>
    </div>
</div>


                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
        <div class="modal" id="myModal3" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <!-- Modal Header -->
            <div class="modal-header">
                <h4 class="modal-title">User Privilege</h4>
                <button type="button" class="close" data-dismiss="modal">&times;</button>
            </div>
            <div class="modal-body">
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        Menus
                    </div>
                    <div class="col-md-6" style="text-align: center">
                        Privilege
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                    </div>
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        View&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Add&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Edit&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete
                    </div>
                </div>
                <!-- USER MASTER -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        USER MASTER
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox103" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="usermaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox8" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox9" runat="server" />
                    </div>
                </div>
                <!-- PART MASTER -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        PART MASTER
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox101" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="partmaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox4" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox5" runat="server" />
                    </div>
                </div>
                <!-- SUPPLIER (Assuming CLIENT MASTER as closest match) -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        COMPANY MASTER
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox100" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="clientmaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox2" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox1" runat="server" />
                    </div>
                </div>
                <!-- BOM -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        BOM
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox109" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="bom_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox21" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox43" runat="server" />
                    </div>
                </div>
                <!-- DEPARTMENT -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        DEPARTMENT
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox124" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="departmentmaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox125" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox126" runat="server" />
                    </div>
                </div>
                <!-- MACHINE -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        MACHINE
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox127" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="machinemaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox128" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox129" runat="server" />
                    </div>
                </div>
                <!-- STORE (Assuming DS MASTER as closest match) -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        STORE
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox107" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="dsmaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox16" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox17" runat="server" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        LINE MASTER
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox3" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox20" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox22" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox23" runat="server" />
                    </div>
                </div>
                <!-- TRANSPORT -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        TRANSPORT
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox102" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="transportmaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox6" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox7" runat="server" />
                    </div>
                </div>
                <!-- PRICE -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        PRICE
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox105" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="pricemaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox12" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox13" runat="server" />
                    </div>
                </div>
                <!-- TAX -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        TAX
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox104" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="taxmaster_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox10" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox11" runat="server" />
                    </div>
                </div>
                <!-- PURCHASE ORDER -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        PURCHASE ORDER
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox112" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="po_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox24" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox27" runat="server" />
                    </div>
           </div>
               <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        PURCHASE ORDER APPROVAL
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox14" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox15" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox18" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox19" runat="server" />
                    </div>
                </div>
                <!-- GOODS RECEIPT (Assuming VENDOR GR as closest match) -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        GOODS RECEIPT
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox114" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="vendorgr_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox28" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox31" runat="server" />
                    </div>
                </div>
                <!-- MANUAL ISSUE (Assuming MATERIAL ISSUE as closest match) -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        MANUAL ISSUE
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox121" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="producton2_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox36" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox39" runat="server" />
                    </div>
                </div>
                <!-- WORK ORDER -->
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        WORK ORDER
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox120" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="producton1_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox34" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="CheckBox37" runat="server" />
                    </div>
                </div>
                <!-- MATERIAL REQUEST (Assuming NON PO GR as closest match) -->
                <!-- PRODUCTION ENTRY (Assuming PRODUCTION LIST as closest match) -->
                <!-- ALL REPORTS -->


                <!-- STORE MOVEMENT -->
<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        STORE MOVEMENT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="CheckBox142" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="storemovement_chkb" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="CheckBox143" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="CheckBox144" runat="server" />
    </div>
</div>
                <!-- PACKING -->
<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PACKING
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPacking_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPacking_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPacking_Edit" runat="server" />
       &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPacking_Delete" runat="server" />
    </div>
</div>

<!-- PLANNING VS ACTUAL -->
<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PLANNING VS ACTUAL
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPlanAct_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPlanAct_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPlanAct_Edit" runat="server" />
         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPlanAct_Delete" runat="server" />
    </div>
</div>

<!-- DC GR -->
                <!-- NEW ITEMS START HERE -->

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        GRN QUALITY CHECK
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkGRNQC_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkGRNQC_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkGRNQC_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkGRNQC_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PHYSICAL STOCK
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPhysicalStock_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPhysicalStock_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPhysicalStock_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPhysicalStock_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        CREDIT AND DEBIT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkCreditDebit_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkCreditDebit_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkCreditDebit_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkCreditDebit_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        DC
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkDC_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkDC_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkDC_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkDC_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        SCRAP ISSUE
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkScrapIssue_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapIssue_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapIssue_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapIssue_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        SCRAP APPROVE
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkScrapApprove_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapApprove_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapApprove_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapApprove_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PRODUCTION LIST
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkProdList_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkProdList_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkProdList_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkProdList_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        FG QUALITY CHECK
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkFGQC_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkFGQC_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkFGQC_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkFGQC_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        JOB WORK DC
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkJobWorkDC_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkJobWorkDC_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkJobWorkDC_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkJobWorkDC_Delete" runat="server" />
    </div>
</div>

<!-- Reports start from here -->

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PURCHASE REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPurchaseReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        MATERIAL ISSUE REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkMatIssueReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkMatIssueReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkMatIssueReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkMatIssueReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        MATERIAL REQ REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkMatReqReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkMatReqReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkMatReqReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkMatReqReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        STOCK REPORTS
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkStockReports_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkStockReports_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkStockReports_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkStockReports_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PACKING DETAILS REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPackingDetailsReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPackingDetailsReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPackingDetailsReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPackingDetailsReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        WORK ORDER REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkWorkOrderReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkWorkOrderReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkWorkOrderReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkWorkOrderReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PLAN VS ACTUAL REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPlanVsActualReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPlanVsActualReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPlanVsActualReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPlanVsActualReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        WIP REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkWIPReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkWIPReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkWIPReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkWIPReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        GOODS RECEIPTS REPORTS
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkGRReports_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkGRReports_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkGRReports_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkGRReports_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        DC REPORTS
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkDCReports_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkDCReports_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkDCReports_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkDCReports_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        RMC REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkRMCReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkRMCReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkRMCReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkRMCReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        FG QC REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkFGQCReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkFGQCReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkFGQCReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkFGQCReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        SCRAP ISSUE REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkScrapIssueReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapIssueReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapIssueReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapIssueReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        SALE INVOICE REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkScrapInvoiceReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapInvoiceReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapInvoiceReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkScrapInvoiceReport_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        CREDIT AND DEBIT REPORT
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkCreditDebitReport_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkCreditDebitReport_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkCreditDebitReport_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkCreditDebitReport_Delete" runat="server" />
    </div>
</div>
                <div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PURCHASE MATERIAL REQUEST
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPurchaseRequest_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseRequest_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseRequest_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseRequest_Delete" runat="server" />
    </div>
</div>

<div class="row">
    <div class="col-md-6" style="text-align: center">
        <br />
        PURCHASE MATERIAL ISSUE
    </div>
    <div class="col-md-6" style="padding-left: 30px">
        <br />
        <asp:CheckBox ID="chkPurchaseIssue_View" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseIssue_Add" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseIssue_Edit" runat="server" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:CheckBox ID="chkPurchaseIssue_Delete" runat="server" />
    </div>
</div>
                
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        DAILY MAINTENANCE RECORD
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox25" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox26" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox29" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox30" runat="server" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        PRODUCTION ENTRY DAYWISE
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox32" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox33" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox35" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox38" runat="server" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        PRODUCTION ENTRY DAYWISE REPORT
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="CheckBox40" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox41" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox42" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="CheckBox44" runat="server" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6" style="text-align: center">
                        <br />
                        DASHBOARD
                    </div>
                    <div class="col-md-6" style="padding-left: 30px">
                        <br />
                        <asp:CheckBox ID="chkDashboard_View" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="chkDashboard_Add" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="chkDashboard_Edit" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="chkDashboard_Delete" runat="server" />
                    </div>
                </div> 
            </div>
            <!-- Modal footer -->
            <div class="modal-footer">
                <asp:Button ID="Button2" Text="SAVE" OnClick="but1_Click" runat="server" class="btn btn-primary" />
            </div>
        </div>
    </div>
</div>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
    <%--PRIVILAGE MODEL END--%>
    <script>
        $("#<%= ddldept.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <%-- a --%>

  <%-- <script type="text/javascript">
       function togglePassword(fieldId) {
           var field = document.getElementById(fieldId);
           var icon = event.currentTarget;
           if (field && icon) {
               if (field.type === "password") {
                   field.type = "text";
                   icon.classList.remove("fa-eye");
                   icon.classList.add("fa-eye-slash");
               } else {
                   field.type = "password";
                   icon.classList.remove("fa-eye-slash");
                   icon.classList.add("fa-eye");
               }
           }
       }
</script>--%>
    <script type="text/javascript">
        function togglePassword(fieldId, icon) {
            var field = document.getElementById(fieldId);
            if (!field) return;

            if (field.type === "password") {
                // SHOW password
                field.type = "text";
                icon.classList.remove("fa-eye-slash");
                icon.classList.add("fa-eye");
            } else {
                // HIDE password
                field.type = "password";
                icon.classList.remove("fa-eye");
                icon.classList.add("fa-eye-slash");
            }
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
    <script type="text/javascript">

        function showModal() {
            $('#viewModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#viewModal').modal('hide'); // Bootstrap modal method
        }
    </script>
    <script type="text/javascript">
        function isAlphanumeric(event) {
            const charCode = event.which || event.keyCode;
            const charStr = String.fromCharCode(charCode);

            // Allow only alphanumeric characters (a-z, A-Z, 0-9)
            const regex = /^[a-zA-Z0-9 ]+$/;
            if (!regex.test(charStr)) {
                return false;
            }
            return true;
        }
    </script>
    <script type="text/javascript">
        function allowDecimal(event) {
            var charCode = (event.which) ? event.which : event.keyCode;

            // Allow control keys (backspace, delete, etc.)
            if (charCode === 8 || charCode === 46) {
                return true;
            }

            // Allow only one decimal point
            var inputValue = event.target.value;
            if (charCode === 46 && inputValue.indexOf('.') !== -1) {
                return false;
            }

            // Allow digits (0-9)
            if (charCode >= 48 && charCode <= 57) {
                return true;
            }

            // If any other key is pressed, don't allows
            return false;
        }
    </script>

</asp:Content>
