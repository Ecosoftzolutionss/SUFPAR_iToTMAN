<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TRANSPORT_MASTER.aspx.cs" Inherits="IERP.TRANSPORT_MASTER" %>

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
    <%--    <script src="Referpak/toplink/bootstrap.bundle.min.js"></script>
      <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />
  <script src="Referpak/dropdown/select2.min.js"></script>--%>

    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 3000);
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= Label1.ClientID %>").removeClass("blinking-text");
            }, 3000);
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
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= Label1.ClientID %>");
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
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">TRANSPORT MASTER</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">

                        <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
  <asp:Label ID="lbusername" runat="server" Text="Label" Style="color: #28a745"></asp:Label>
                           <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>
    <div class="right_col" role="main">
        <dv class="row">
            <div class="col-md-12">
                <div class="x_panel">

                    <div class="x_content">
                        <div class="row">
                            <br />
                            <div class="col-lg-3 ">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">TRANSPORT NAME </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txttransname" TabIndex="1" Style="text-transform: uppercase" oninput="validateInput(this)" />
                                        <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1" TabIndex="1" required=""></asp:TextBox>--%>
                                    </div>
                                </div>

                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">TRANSPORT ID</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txttransid" TabIndex="5" oninput="validateInputid(this)"></asp:TextBox>
                                        <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                    </div>
                                </div>

                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">ADDRESS</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtaddress1" Style="text-transform: uppercase" TabIndex="5"></asp:TextBox>
                                        <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                    </div>
                                </div>

                            </div>


                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">CONTACT NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtcontactno" MaxLength="10" onkeypress="return isNumberKey(event)" TabIndex="5"></asp:TextBox>
                                        <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                    </div>
                                </div>

                            </div>
                              <div class="col-lg-3">
                    <div class="form-group row">
                         <label for="gstno" class="col-sm-5 col-form-label required">GST NO</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" ID="txtgstno" MaxLength="15" TabIndex="5" Style="text-transform: uppercase" oninput="validateGST(this)" placeholder="" />
            </div>
</div>
</div>
                        </div>
                        <%--  Adding item names --%>
<div class="row">
    <div class="col-md-5">
    <!-- Label fixed on the left side -->
    <asp:Label runat="server" ID="Label1" Style="font-size: 20px; position: absolute; left: 10px; top: 50%; transform: translateY(-50%);" CssClass="blinking-text"></asp:Label>
    </div>
      <div class="col-md-6">
    
        <asp:Button runat="server" Text="Save" ID="btn_SaveTransport" class="btn SaveButton btn1" TabIndex="13" OnClientClick="return validateRequiredFields();" OnClick="SaveTransport_Click" />
        <asp:Button ID="Button2" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" UseSubmitBehavior="false" OnClick="btn_clear_Click" />
    </div>
</div>





                    </div>
                </div>
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row">
                            <br />
                            <div class="col-md-3"></div>
    <div class="col-md-6" style="display: flex; justify-content: center; align-items: center;">
        <h2>VEHICLE MASTER</h2>

    </div><br /><br />

                            <div class="form-section">
                                <div class="col-lg-3">
                                    <label for="Description" class="col-sm-5 col-form-label required">TRANSPORT ID</label>
                                    <div class="form-group row">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddltransid" DataTextField="TRANS_ID" DataValueField="TRANS_ID"></asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-lg-3">
                                    <div class="form-group row">
                                        <label for="Description" class="col-sm-5 col-form-label required">VEHICLE NO</label>
                                        <div class="col-sm-7">
                                            <asp:TextBox runat="server" class="form-control" ID="txtvehicleno" TabIndex="5" onkeypress="validateVehicleNo(event)" />
                                            <asp:Label runat="server" ID="lblError" ForeColor="Red" Visible="False" Text="Invalid Vehicle Number. It should be alphanumeric and between 6 to 12 characters." />
                                            <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-lg-3">
                                    <div class="form-group row">
                                        <label for="Description" class="col-sm-5 col-form-label required">DRIVER NAME</label>
                                        <div class="col-sm-7">
                                            <asp:TextBox runat="server" class="form-control" ID="txtdrivername" TabIndex="5" Style="text-transform: uppercase"
                                                onkeypress="return /^[a-zA-Z\s]*$/.test(String.fromCharCode(event.charCode));" />
                                            <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-lg-3">
                                    <div class="form-group row">
                                        <label for="Description" class="col-sm-5 col-form-label required">DRIVER PHONE NO</label>
                                        <div class="col-sm-7">
                                            <asp:TextBox runat="server" class="form-control" ID="txtdriverno" MaxLength="10" onkeypress="return isNumberKey(event)" TabIndex="5"></asp:TextBox>
                                            <%--<asp:TextBox runat="server" class="form-control" ID="TextBox1"  TabIndex="5" required=""></asp:TextBox>--%>
                                        </div>
                                    </div>

                                </div>


                            </div>
                        </div>
                    </div>

                    <%--  Adding item names --%>
                   <%-- <div style="text-align: center" Visible="false">
                        <asp:Label runat="server" ID="lbalert1" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        <asp:Button runat="server" Text="Save" ID="btn_SaveVehicle1" class="btn btn-primary btn1" TabIndex="14" OnClientClick="return validateRequiredFields1();" OnClick="SaveVehicle_Click" />
                        <asp:Button ID="btn_clear1" runat="server" Text="Clear" TabIndex="10" CssClass="btn btn-primary btn1" UseSubmitBehavior="false" OnClick="btn_clear_Click" />
                    </div>--%>




                        <div class="row">
                            <div class="col-md-5">
                        <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
    </div>
                        <div class="col-md-6">                       
                            <asp:Button runat="server" Text="Save" ID="btn_SaveVehicle" class="btn SaveButton btn1" 
                                TabIndex="14" OnClientClick="return validateRequiredFields1();" OnClick="SaveVehicle_Click" />
                            <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="10" 
                                CssClass="btn ClearButton btn1" UseSubmitBehavior="false" OnClick="btn_clear_Click" />
                        </div>
                   
                        </div>





                </div>
            </div>


            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="TRANS_ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowCommand="GridDetail_RowCommand" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="TRANS_NAME" HeaderText="Transport  Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TRANS_ID" HeaderText="Transport  Id" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="FullAddress" HeaderText="Address" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CONTACT_NO" HeaderText="Contact No" ItemStyle-HorizontalAlign="Center" />

                            <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                        <div style="display: flex; justify-content: space-around; align-items: center;"">

                                    <asp:LinkButton runat="server" CommandName="view" CommandArgument='<%#Eval("TRANS_ID")%>' ToolTip="View" 
                                        Style="padding: 5px; color: deepskyblue">
                                        <i class="fa fa-eye" onclick="showEditPopup()" aria-hidden="true"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton runat="server" OnCommand="edit_Command1" CommandName="edit_Command1" CommandArgument='<%#Eval("TRANS_ID")%>' ToolTip="Edit" 
                                        Style="padding: 5px; color: blue">
                    <i class="fa fa-pencil"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton runat="server" OnCommand="delete_Command1" CommandName="Delete" CommandArgument='<%# Eval("TRANS_ID") %>' ToolTip="Delete" 
                                        Style="padding: 5px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Row?');">
                    <i class="fa fa-trash" aria-hidden="true"></i>
                                    </asp:LinkButton>
                            </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>


                </div>
            </div>
    </div>

    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg"style="max-width: 90%; width: 90%;">
            <div class="modal-content">

                <!-- Modal Header -->
                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel">Edit Details</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>

                <!-- Modal Body -->
                <div class="modal-body">
                    <!-- First Row with 4 Columns -->
                    <div class="form-row">
                        <div class="form-group col-md-3">
                            <label for="transportname">TRANSPORT NAME</label>
                            <asp:TextBox runat="server" class="form-control" ID="transportname" TabIndex="1" Style="text-transform: uppercase;" placeholder="Enter Transport Name"></asp:TextBox>
                        </div>

                        <div class="form-group col-md-3">
                            <label for="transid">TRANSPORT ID</label>
                            <asp:TextBox runat="server" class="form-control" ID="transid" MaxLength="15" ReadOnly="true" TabIndex="2" Style="text-transform: uppercase;" placeholder="Transport ID" />
                        </div>

                        <div class="form-group col-md-3">
                            <label for="address1">Address</label>
                            <asp:TextBox runat="server" class="form-control" ID="e_address1" TabIndex="3" placeholder="Enter Address 1"></asp:TextBox>
                        </div>

<%--                        <div class="form-group col-md-3">
                            <label for="address2">Address 2</label>
                            <asp:TextBox runat="server" class="form-control" ID="e_address2" TabIndex="4" placeholder="Enter Address 2"></asp:TextBox>
                        </div>--%>
                    </div>

                    <!-- Second Row with 4 Columns -->
                    <div class="form-row">
                    <%--    <div class="form-group col-md-3">
                            <label for="address3">Address 3</label>
                            <asp:TextBox runat="server" class="form-control" ID="e_address3" TabIndex="5" placeholder="Enter Address 3"></asp:TextBox>
                        </div>

                        <div class="form-group col-md-3">
                            <label for="address4">Address 4</label>
                            <asp:TextBox runat="server" class="form-control" ID="e_address4" TabIndex="6" placeholder="Enter Address 4"></asp:TextBox>
                        </div>--%>

                        <div class="form-group col-md-3">
                            <label for="contactno">CONTACT NO</label>
                            <asp:TextBox runat="server" class="form-control" ID="contactno" MaxLength="10" onkeypress="return isNumberKey(event)" placeholder="Enter Contact No" />
                        </div>
                                            <div class="form-group col-md-3">
                         <label for="gstno1">GST NO</label>

                <asp:TextBox runat="server" class="form-control" ID="gstno1" MaxLength="15" TabIndex="5" Style="text-transform: uppercase" oninput="validateGST(this)" placeholder="Enter GRN No" />
</div>

                       <%-- <div class="form-group col-md-3">
                            <label for="modeoftransport">MODE OF TRANSPORT</label>
                            <asp:TextBox runat="server" class="form-control" ID="modeoftransport" TabIndex="7" ReadOnly="true" Style="text-transform: uppercase;" placeholder="Enter Mode of Transport"></asp:TextBox>
                        </div>--%>
                    </div>

<%--                  <div class="form-row">

</div>--%>

                </div>

                <!-- Modal Footer -->
                <div class="modal-footer">
                    <asp:Button ID="Update" runat="server" Text="Update" TabIndex="8" OnClick="Update_Click" CssClass="btn btn-primary" UseSubmitBehavior="false" />
                </div>
                <div class="row">
                    <div class="col-12">
                        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" Visible="false"
                            OnRowEditing="GridDetail_RowEditing" OnRowUpdating="GridDetail_RowUpdating"
                            OnRowCancelingEdit="GridDetail_RowCancelingEdit" OnRowDeleting="GridDetail_RowDeleting"
                            CssClass="table table-bordered table-hover" DataKeyNames="TRANS_ID">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Vehicle Number">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfVehicleNo" runat="server" Value='<%# Eval("VEHICLE_NO") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Driver Name">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfDriverName" runat="server" Value='<%# Eval("DRIVER_NAME") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Driver Number">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfDriverNo" runat="server" Value='<%# Eval("DRIVER_NO") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="false" Visible="true"
                            OnRowEditing="GridDetail_RowEditing" OnRowUpdating="GridDetail_RowUpdating"
                            OnRowCancelingEdit="GridDetail_RowCancelingEdit" OnRowDeleting="GridDetail_RowDeleting"
                            CssClass="table table-bordered table-hover" DataKeyNames="TRANS_ID,VEHICLE_NO,DRIVER_NAME,DRIVER_NO">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Vehicle Number">
                                    <ItemTemplate>
                                        <%# Eval("VEHICLE_NO") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtVehicleNoEdit" runat="server" Text='<%# Eval("VEHICLE_NO") %>' />
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Driver Name">
                                    <ItemTemplate>
                                        <%# Eval("DRIVER_NAME") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtDriverNameEdit" runat="server" Text='<%# Eval("DRIVER_NAME") %>' />
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Driver Number">
                                    <ItemTemplate>
                                        <%# Eval("DRIVER_NO") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtDriverNoEdit" runat="server" Text='<%# Eval("DRIVER_NO") %>' />
                                    </EditItemTemplate>
                                </asp:TemplateField>

<asp:CommandField ShowEditButton="true" ButtonType="Link" EditText="Edit" HeaderText="Edit" />

                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" Text="Delete"
                                            OnClientClick="return confirm('Are you sure you want to delete this record?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>


                    </div>

                </div>

            </div>
        </div>
    </div>





    <!-- Modal Popup -->
    <div id="viewModal" class="modal fade"  tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">

        <div class="modal-dialog modal-lg" >
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Transport Details</h5>
  <button type="button" class="close" onclick="document.getElementById('viewModal').style.display = 'none'; 
                                                            document.querySelector('.modal-backdrop').remove();">×</button>
                         </div>
                <div class="modal-body">
                    <div class="container mt-4">
                        <div class="row">
                            <!-- First row (4 fields) -->

                            <!-- Transport Name -->
                            <div class="col-lg-3 col-md-6 mb-3">
                                <label for="ddl_transportName" class="font-weight-bold">Transport Name</label>
                                <asp:TextBox runat="server" class="form-control" ID="ddl_transportName" ReadOnly="true" />
                            </div>

                            <!-- Transport ID -->
                            <div class="col-lg-3 col-md-6 mb-3">
                                <label for="ddl_transportid" class="font-weight-bold">Transport ID</label>
                                <asp:TextBox runat="server" class="form-control" ID="ddl_transportid" ReadOnly="true" />
                            </div>

                            <!-- Address 1 -->
                            <div class="col-lg-3 col-md-6 mb-3">
                                <label for="ddl_address1" class="font-weight-bold">Address </label>
                                <asp:TextBox runat="server" class="form-control" ID="ddl_address1" ReadOnly="true" />
                            </div>

                            <!-- Address 2 -->
<%--                            <div class="col-lg-3 col-md-6 mb-3">
                                <label for="ddl_address2" class="font-weight-bold">Address 2</label>
                                <asp:TextBox runat="server" class="form-control" ID="ddl_address2" ReadOnly="true" />
                            </div>--%>
                        </div>
                    </div>


                    <div class="form-row">
                       <%-- <div class="col-lg-3">
                            <label for="Description">Address 3</label>
                            <asp:TextBox runat="server" class="form-control" ID="ddl_address3" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-lg-3">
                            <label for="Description">Address 4</label>
                            <asp:TextBox runat="server" class="form-control" ID="ddl_address4" ReadOnly="true"></asp:TextBox>
                        </div>--%>
                        <div class="col-lg-3">
                            <label for="Description">CONTACT NO</label>
                            <asp:TextBox runat="server" class="form-control" ID="ddl_contactno" ReadOnly="true"></asp:TextBox>
                        </div>

                        <div class="col-lg-3">
                            <label for="ddl_gstno">GST NO</label>
                            <asp:TextBox runat="server" class="form-control" ID="ddl_gstno" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12" style="padding: 20px">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnRowCommand="GridDetail_RowCommand" CssClass="table table-bordered table-hover">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.no" SortExpression="#">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="VEHICLE_NO" HeaderText="Vehicle Number" SortExpression="VEHICLE_NO" />
                                    <asp:BoundField DataField="DRIVER_NAME" HeaderText="Driver Name" SortExpression="DRIVER_NAME" />
                                    <asp:BoundField DataField="DRIVER_NO" HeaderText="Driver Number" SortExpression="DRIVER_NO" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                </div>
            </div>
            <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
        </div>
    </div>

    <script>
        $("#<%= ddltransid.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script type="text/javascript">
        function validateInput(txt) {

            var regex = /[^0-9a-zA-Z ]/g;

            txt.value = txt.value.replace(regex, '');
        }
    </script>

    <script type="text/javascript">
        function validateInputid(txt) {

            var regex = /[^0-9a-zA-Z]/g;

            txt.value = txt.value.replace(regex, '');
        }
    </script>
    <script>
        function validateGST(element) {
            // GST number format: 15 characters (2 digits, 10 digits/letters, 1 letter, 2 digits/letters)
            element.value = element.value.replace(/[^0-9A-Z]/g, '');
            if (element.value.length > 15) {
                element.value = element.value.substring(0, 15);
            }
        }
    </script>
    <%--<script type="text/javascript">
            document.getElementById("viewModal").style.display = "block";
        
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
    </script>--%>
    <script type="text/javascript">
        function openModal() {
            document.getElementById("myModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("myModal").style.display = "none";
        }
        function openModal() {
            $('#myModal').modal('show');
        }


        function showModal() {
            $('#viewModal').modal('show');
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
        // Function to allow only numeric input (0-9)
        function isNumberKey(event) {
            var keyCode = event.which || event.keyCode;

            // Allow only digits (0-9)
            if (keyCode < 48 || keyCode > 57) {
                return false; // Prevent non-numeric input
            }
            return true;
        }
    </script>

    <%-- <script>
           // Function to allow only numbers to be entered
           function isNumberKeypincode(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
           // Allow only numbers (0-9)
           if (charCode < 48 || charCode > 57) {
                return false;
            }
           return true;
        }
    </script>--%>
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
