<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="COMPANY_MASTER.aspx.cs" Inherits="IERP.COMPANY_MASTER" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>
    <%--    <script src="Referpak/toplink/bootstrap.bundle.min.js"></script>
      <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />
  <script src="Referpak/dropdown/select2.min.js"></script>--%>
    <style>
         body {
     overflow-y: auto;
 }
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
        }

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
    <style>
   
    .dataTables_wrapper {
        margin-bottom: 0px !important;
    }

  
    div.dataTables_scrollBody {
        overflow-y: auto !important;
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
        .btn-info {
    color: #fff;
    background-color: #005BAC;
}
</style>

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

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">SUPPLIER MASTER</span>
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
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">

                    <div class="x_content">

                         <div class="row" style="font-size:15px;display:none">
                            
   
   <asp:CheckBox ID="cbimport" runat="server" AutoPostBack="true" />&nbsp;&nbsp;<span style="padding-top:10px">Import vendor</span>

    
     <br />
    
     <br />
 </div>

                                                    <div class="row mt-3">
    <div class="col-md-12">
        <asp:Button ID="btnDownloadTemplate" runat="server"
            CssClass="btn btn-info"
            Text="Download Excel Template"
            OnClick="btnDownloadTemplate_Click" />

        <asp:FileUpload ID="fuExcel" runat="server" CssClass="ml-2" />

        <asp:Button ID="btnUploadExcel" runat="server"
            CssClass="btn btn-success ml-1"
            Text="Upload Excel"
            OnClick="btnUploadExcel_Click" />
    </div>
</div>


                        <div class="row">
                              <br />
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Supplier ID </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="1" ID="txtcompanyid" Style="text-transform: uppercase" onkeypress="return allowOnlyAlphanumeric(event)"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Address 1 </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="5" ID="txtaddress1" Style="text-transform: uppercase"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">State Code</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="9" ID="txtstatecode" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Email ID </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtemailid" TabIndex="13" TextMode="email"></asp:TextBox>
                                        <%--<asp:RegularExpressionValidator runat="server" ID="revEmail"  ControlToValidate="txtemailid" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ForeColor="Red" ErrorMessage="Invalid email format." Display="Dynamic" />--%>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">CST No </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtcstno" TabIndex="17" MaxLength="15" oninput="validateCstNo(this)" />
                                        <span id="txtcstnoError" style="color: red; display: none;">Min. 15 characters are allowed.</span>

                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Supplier Name </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="2" ID="txtcompanyname" Style="text-transform: uppercase" onkeypress="return allowOnlyAlphabets(event)"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Address 2</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="6" ID="txtaddress2" Style="text-transform: uppercase"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Pincode </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="10" ID="txtpincode" MaxLength="6" onkeypress="return isNumberKeypincode(event)"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">GSTN</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="14" ID="txtgstn" onkeyup="this.value = this.value.toUpperCase();" MaxLength="15"></asp:TextBox>
                                        <%--<asp:RegularExpressionValidator runat="server" ID="revGSTN" ControlToValidate="txtgstn"  ValidationExpression="^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[0-9]{1}[A-Z]{1}[0-9]{1}$" ForeColor="Red" ErrorMessage="Invalid GSTN format." Display="Dynamic" />--%>
                                        <asp:RegularExpressionValidator runat="server" ID="revGSTN" ControlToValidate="txtgstn" ValidationExpression="^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$" ForeColor="Red" ErrorMessage="Invalid GSTN format." Display="Dynamic" />

                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label ">TIN No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="18" ID="txttinno" MaxLength="11"
                                            oninput="validateTinNo(this)" />
                                        <span id="txttinnoError" style="color: red; display: none;">Only numeric characters (max 11 digits) are allowed.</span>

                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Supplier Type </label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" TabIndex="3" class="form-control" ID="ddlcompanytype">
                                            <asp:ListItem Text="Select Type" Value=""></asp:ListItem>
                                            <asp:ListItem Text="VENDOR" Value="VENDOR"></asp:ListItem>
                                            <asp:ListItem Text="CUSTOMER" Value="CUSTOMER"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Address 3</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="7" ID="txtaddress3" Style="text-transform: uppercase"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label ">Contact No </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtcontactno" TabIndex="11" MaxLength="10" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label ">ECC No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="15" ID="txteccno"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label ">Delivery Supplier ID</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" TabIndex="19" ID="ddldeliverycompid" DataTextField="COMP_ID" DataValueField="COMP_ID">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Vendor Code</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="4" ID="txtvendorcode" MaxLength="15" Style="text-transform: uppercase" onkeypress="return allowOnlyAlphanumeric(event)"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">State</label>
                                    <div class="col-sm-7">
                                        <%-- <asp:TextBox runat="server" class="form-control" ID="txtstate" style="text-transform:uppercase" required="true"></asp:TextBox>--%>
                                        <asp:DropDownList runat="server" ID="ddlState" TabIndex="8" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Location</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="12" ID="txtlocation" Style="text-transform: uppercase" onkeypress="return restrictSpecialChars(event);"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Contact Person</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="12" ID="txtcontactperson" Style="text-transform: uppercase" onkeypress="return allowOnlyAlphabets(event)"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required ">PAN No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="16" ID="txtpanno"
                                            onkeyup="this.value = this.value.toUpperCase();"
                                            MaxLength="10" />

                                        <%-- starts --%>
                                        <%--oninput="validatePANInput(this);--%>

                                       <%-- <asp:RegularExpressionValidator runat="server"
                                            ID="revPAN"
                                            ControlToValidate="txtpanno"
                                            ValidationExpression="^[A-Z]{5}[0-9]{4}[A-Z]{1}$"
                                            ForeColor="Red"
                                            ErrorMessage="Invalid PAN number format."
                                            Display="Dynamic" />--%>
                                    </div>
                                </div>
                                <div class="form-group row" style="display:none">
                                    <label for="Description" class="col-sm-5 col-form-label required">Digital Signature </label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" TabIndex="20" ID="ddldigitalsign" DataTextField="COMP_ID" DataValueField="KEY_NAME">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                 <%--<div class="form-group row">
                                   <label for="termsconditions" class="col-sm-5 col-form-label required">Terms & Conditions</label>
                                      <div class="col-sm-7">
                                          <asp:TextBox runat="server" class="form-control" TabIndex="15" ID="termsconditions"></asp:TextBox>
                                      </div>
                                </div>--%>

                                <div class="form-group row">
                                    <label class="col-sm-5 col-form-label required">Terms & Conditions</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" 
                                                     ID="termsconditions"
                                                     TextMode="MultiLine"
                                                     Rows="6"
                                                     CssClass="form-control"
                                                     TabIndex="15"
                                                     Style="resize: vertical; min-height: 32px; max-height: 600px; overflow-y: auto;">
                                        </asp:TextBox>
                                    </div>
                                </div>


                            </div>
                        </div>

                        <div class="container">

                            <%--  Adding item names  start--%>


                            <div class="row">
                                <div class="col-md-5" style="text-align: center">
                                    <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                                </div>
                                <div class="col-md-6">
                                    <asp:Button runat="server" Text="Save" ID="btn_Save" class="btn btn1 SaveButton" TabIndex="21" OnClick="btn_Save_Click" />

                                    <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="22" CssClass="btn btn1 ClearButton" UseSubmitBehavior="false" OnClick="btn_clear_Click" CausesValidation="false" />
                                </div>
                            </div>

              

                            <%--<div style="text-align: center">
                          <asp:Label runat="server" ID="lbalert" Style="font-size:20px" CssClass="blinking-text"></asp:Label>
                          <asp:Button runat="server" Text="Save" ID="btn_Save" class="btn btn-primary btn1" TabIndex="13"  OnClientClick="return validateRequiredFields();"  OnClick="btn_Save_Click" />
                          <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" UseSubmitBehavior="false" OnClick="btn_clear_Click" />
                      </div>--%>
                        </div>
                    </div>
                    <div></div>

                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" CssClass="MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowCommand="GridDetail_RowCommand" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="COMP_ID" HeaderText="Supplier ID" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMP_NAME" HeaderText="Supplier Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TNGST_NO" HeaderText="GSTN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="Del_COMP_NAME" HeaderText="Delivery Supplier Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="D_GST" HeaderText="Delivery GSTN" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                                    <!-- View Button -->
                                    <asp:LinkButton runat="server" CommandName="view" CommandArgument='<%# Eval("ID") %>' ToolTip="View" Style="padding: 2px; color: deepskyblue; margin-right: 10px; display: inline-block;">
            <i class="fa fa-eye"></i>
                                    </asp:LinkButton>

                                    <!-- Edit Button -->
                                    <asp:LinkButton runat="server" OnCommand="edit_Command1" CommandName="ed" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 2px; color: blue; margin-right: 10px; display: inline-block;">
            <i class="fa fa-pencil"></i>
                                    </asp:LinkButton>

                                    <!-- Delete Button -->
                                    <asp:LinkButton runat="server" OnCommand="delete_Command1" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 2px; color: red; display: inline-block;" OnClientClick="return confirm('Are you sure you want to delete this Supplier?');">
            <i class="fa fa-trash" aria-hidden="true"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <br />
            <!-- Modal Popup -->
            <div id="viewModal" class="modal" tabindex="-1" role="dialog" style="display: none; position: fixed; top: 0; left: 0; width: 100vw; height: 100vh; background: rgba(0, 0, 0, 0.5); align-items: center; justify-content: center;">
                <div class="modal-dialog" style="max-width: 1200px; margin: auto;">
                    <div class="modal-content">
                        <div class="modal-header">
                            <%--<h5 class="modal-title">Company Details</h5>--%>
                            <button type="button" class="close" onclick="hideModal()">×</button>
                        </div>
                        <div class="modal-body">
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Supplier ID </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_compid" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Vendor Code</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_vendorcode" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Address3</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_address3" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Pincode </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_pincode" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Email ID </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_email" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">PAN No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_panno" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Delivery Supplier Name</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_delcompname" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Supplier Name </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_compname" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Address1 </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_address1" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">State</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_state" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Contact No </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_contactno" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">GSTN</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_gstn" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">TIN No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_tinno" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Location</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_location" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Supplier Type </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_comptype" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Address 2</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_address2" ReadOnly="true"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">State Code</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_statecode" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Contact Person</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_contactperson" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">ECC No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_eccno" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">CST No </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_cstno" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                                                                <div class="form-group row">
                                    <label for="terms" class="col-sm-5 col-form-label">Terms & Conditions </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="terms" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
            </div>

        </div>
    </div>

    <script>
        $("#<%= ddlcompanytype.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddldeliverycompid.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddlState.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddldigitalsign.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

    <script type="text/javascript">
        $(function () {
            $("[id*=GridDetail]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true,
                    scroll: '400px', // or '300px'
                    scrollCollapse: true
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
    <script type="text/javascript">
        function validateCstNo(input) {
            // Remove any non-digit characters
            var value = input.value.replace(/[^a-zA-Z0-9]/g, '');

            // Enforce a max length of 15
            if (value.length > 15) {
                value = value.substring(0, 15);
            }

            // Set the cleaned value back to the input
            input.value = value;

            // Show error message if the value isn't exactly 15 digits
            if (value.length !== 15) {
                document.getElementById('txtcstnoError').style.display = 'inline';
            } else {
                document.getElementById('txtcstnoError').style.display = 'none';
            }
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
            if (inputField.value.length === 0 && !(charCode === 54 || charCode === 55 || charCode === 56 || charCode === 57)) {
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
        function allowOnlyAlphanumeric(event) {
            var charCode = event.which || event.keyCode;
            // Allow numbers (0-9)
            if (charCode >= 48 && charCode <= 57) {
                return true;
            }
            // Allow uppercase (A-Z)
            if (charCode >= 65 && charCode <= 90) {
                return true;
            }
            // Allow lowercase (a-z)
            if (charCode >= 97 && charCode <= 122) {
                return true;
            }
            // Block all other characters
            return false;
        }
    </script>
    <script type="text/javascript">
        function allowOnlyAlphabets(event) {
            var charCode = event.which || event.keyCode;
            // Allow uppercase (A-Z)
            if (charCode >= 65 && charCode <= 90) {
                return true;
            }
            // Allow lowercase (a-z)
            if (charCode >= 97 && charCode <= 122) {
                return true;
            }
            // Allow space (optional)
            if (charCode === 32) {
                return true;
            }
            // Block all other characters
            return false;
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
    <script>


        function validateTinNoOnBlur(input) {
            var value = input.value.replace(/[^0-9]/g, '');

            // Ensure the length of the input does not exceed 11 digits
            if (value.length > 11) {
                value = value.substring(0, 11); // Truncate to 11 digits
            }

            // Set the cleaned value back to the input
            input.value = value;

            // Show error message if the value isn't exactly 11 digits
            if (value.length !== 11) {
                document.getElementById('txttinnoError').style.display = 'inline';
            } else {
                document.getElementById('txttinnoError').style.display = 'none';
            }
        }

    </script>
    <script>
        function validateTinNo(input) {
            // Remove all non-numeric characters
            let value = input.value.replace(/[^0-9]/g, '');

            // Truncate to 11 digits if longer
            if (value.length > 11) {
                value = value.substring(0, 11);
            }

            // Set the cleaned value
            input.value = value;

            // Show or hide error message
            const errorSpan = document.getElementById('txttinnoError');
            if (value.length !== 11) {
                errorSpan.style.display = 'inline';
            } else {
                errorSpan.style.display = 'none';
            }
        }
    </script>
    <script>
        function validatePANInput(input) {
            // Remove any character that is not a letter or a number
            input.value = input.value.replace(/[^A-Za-z0-9]/g, '');

            // Ensure the input is uppercase
            input.value = input.value.toUpperCase();
        }
    </script>

    <script>
        function restrictSpecialChars(e) {
            var charCode = e.which || e.keyCode;
            var char = String.fromCharCode(charCode);
            var regex = /^[a-zA-Z0-9\s]*$/; // Allow only alphanumeric and space
            return regex.test(char);
        }
</script>


</asp:Content>

