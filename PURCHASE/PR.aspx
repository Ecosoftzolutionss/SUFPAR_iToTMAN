<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PR.aspx.cs" Inherits="IERP.PR" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <%-- <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />
   <script src="Referpak/dropdown/select2.min.js"></script>
   <script src="Referpak/toplink/bootstrap.bundle.min.js"></script>
    --%>

    <script src="charts.js"></script>
    <script src="main.js"></script>


    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbl_dcerror.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbl_dcerror.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>



    <%--//  error whilie excel upload saving--%>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lblval.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lblval.ClientID %>");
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

        .center-textbox {
            text-align: center; /* Centers the text inside the TextBox */
            width: 100%; /* Optional: Adjusts width to fit the cell */
            padding: 5px; /* Optional: Adds padding for better appearance */
        }

        .editable-textbox {
            border: 2px solid #007bff; /* Blue border */
            background-color: #f9f9f9; /* Light gray background */
        }
    </style>

    <style>
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
        }
    </style>
    <style>
        .hidden-file-upload {
            display: none;
        }

        .custom-file-upload {
            display: inline-block;
            padding: 7px 20px;
            cursor: pointer;
            background-color: #4f52568f;
            color: white;
            border-radius: 4px;
            font-size: 14px;
            text-align: center;
        }

            .custom-file-upload i {
                margin-right: 8px;
            }

            .custom-file-upload:hover {
                background-color: #4f52568f;
            }
    </style>


    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PURCHASE REQUEST</span>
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
                <div class="x_panel" style="padding: 1px 17px; font-size: large">
                    <div class="x_content">

                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="totalbudget" class="col-sm-4 col-form-label">Total Budget </label>
                                <div class="col-sm-7">
                                    <asp:Label ID="lbtotalbudget" class="form-control" BorderStyle="None" runat="server" Style="font-size: large"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="usedbudget" class="col-sm-4 col-form-label">Used Budget </label>
                                <div class="col-sm-7">
                                    <asp:Label ID="lbusedbudget" class="form-control" BorderStyle="None" runat="server" Style="font-size: large"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="avlbudget" class="col-sm-5 col-form-label">Available Budget </label>
                                <div class="col-sm-6">
                                    <asp:Label ID="lbavlbudget" class="form-control" BorderStyle="None" runat="server" Style="font-size: large"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
                <div class="x_panel">

                    <div class="x_content">

                        <div class="row">
                            <div class="col-lg-9"></div>
                            <div class="col-lg-3">
                                <asp:Button runat="server" Text="Download" ID="Download" Width="100px" class="btn btn-primary btn1 fa-download" OnClick="Download_Click" TabIndex="13" UseSubmitBehavior="false" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Division </label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="fin" runat="server" OnSelectedIndexChanged="fin_SelectedIndexChanged" class="form-control" AutoPostBack="true" TabIndex="1" AppendDataBoundItems="true" Width="220px" required="true" DataTextField="DIVISION" DataValueField="DIVISION">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">Date </label>
                                    <div class="col-sm-5">
                                        <asp:TextBox runat="server" class="form-control" ID="txtdate" TabIndex="4" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                             <div class="col-lg-2">
     <div class="form-group row">
         <label for="Description" class="col-sm-3 col-form-label ">Currency </label>
         <div class="col-sm-4">
            <%-- <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                 <ContentTemplate>--%>
                     <asp:DropDownList ID="ddlcur" runat="server" class="form-control" TabIndex="2"
                         AppendDataBoundItems="true" DataTextField="CURR_SYM" DataValueField="ID">                                                   
                     </asp:DropDownList>
                 <%--</ContentTemplate>
             </asp:UpdatePanel>--%>
         </div>
         <div class="col-sm-4">
             <asp:TextBox runat="server" class="form-control" TabIndex="32" ID="txtcurvalue" Text="1"></asp:TextBox>
         </div>
     </div>
 </div>
                        </div>

                        <br />
                        <div class="row">
                            <br />
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">PR Type </label>
                                    <div class="col-sm-7">
                                        <%--<asp:DropDownList ID="ddlPRType" runat="server" class="form-control" TabIndex="1" AppendDataBoundItems="true" Width="220px">
                                            <asp:ListItem Text="Select PR Type" Value=""></asp:ListItem>
                                            <asp:ListItem Value="1">SERVICE</asp:ListItem>
                                            <asp:ListItem Value="2">REGULAR</asp:ListItem>
                                        </asp:DropDownList>--%>


                                        <asp:DropDownList ID="ddlPRType" runat="server" OnSelectedIndexChanged="ddlPRType_SelectedIndexChanged" class="form-control" AutoPostBack="true" TabIndex="1" AppendDataBoundItems="true" Width="220px" required="true" DataTextField="PR_TYPE" DataValueField="ID">

                                            <asp:ListItem Value="0">Select PR Type</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="form-group row" style="margin-top: 7px;">
                                    <label for="Description" class="col-sm-4 col-form-label required">Part Number/Name</label>
                                    <div class="col-sm-7">
                                        <%-- <asp:DropDownList ID="Partno_name" runat="server" class="form-control" TabIndex="1" AppendDataBoundItems="true" Width="220px" AutoPostBack="true">
                                            <asp:ListItem Value=""></asp:ListItem>
                                        </asp:DropDownList>--%>
                                        <%--<asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name" required="true" AutoPostBack="true" OnSelectedIndexChanged="ddlPartno_name_SelectedIndexChanged1">
                                        --%>
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name" required="true" AutoPostBack="true" OnSelectedIndexChanged="ddlPartno_name_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:TextBox runat="server" class="form-control" ID="txtman"></asp:TextBox>


                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label">Document</label>
                                    <div class="col-sm-7">
                                        <asp:FileUpload ID="FileUpload2" runat="server" Style="width: 180px;" OnChange="validateFile()" /><br />
                                        <span style="color: red;">(.pdf minimum size 100kb)</span>
                                    </div>
                                </div>


                                <div class="form-group row" style="margin-top: 15px;">
                                    <label for="Description" class="col-sm-3 col-form-label required">Quantity</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox runat="server" class="form-control" ID="qty" onkeypress="return validateInput(event)"></asp:TextBox>
                                    </div>

                                    <label for="Description" class="col-sm-2 col-form-label">UOM</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox runat="server" class="form-control" ID="txtuom" ReadOnly="true"></asp:TextBox>

                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <div class="col-sm-12">
                                        <label for="Description" class="col-sm- col-form-label ">Upload PR Excel</label>
                                        <asp:FileUpload ID="FileUpload3" runat="server" Style="width: 180px;" OnChange="validateexcelFile()" /><br />
                                        <span id="fileError" style="color: red;"></span>
                                        <%-- <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-upload" />
                                    <label class="custom-file-upload" for="<%= FileUpload1.ClientID %>">
                                        Choose File 
<i class="fa-solid fa-upload" style="font-size: 18px; margin-left: 10px;"></i>
                                    </label>

                                    <span id="fileNameDisplay"></span>--%>
                                    </div>
                                </div>


                                <div class="form-group row" style="margin-top: 25px;">
                                    <label for="Description" class="col-sm-2 col-form-label">Rate</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox runat="server" class="form-control" ID="txtrate"  onkeypress="return allowDecimal(event)"></asp:TextBox>
                                    </div>

                                    <label for="Description" class="col-sm-3 col-form-label">HSN Code</label>
                                    <div class="col-sm-2">
                                        <asp:TextBox runat="server" class="form-control" ID="txthsncode" ReadOnly="true" Style="width: 100px;"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <%--  Adding item names --%>

                        <div class="row" style="margin-top: 15px;">
                            <div class="col-md-5">

                                <span id="error-message" style="color: red; display: none;">Please upload a valid PDF file minimum size 100KB.</span>
                                <asp:Label runat="server" ID="error" Style="height: 35px"></asp:Label>
                                    <asp:Label runat="server" ID="lbl_dcerror" Style="font-size: 20px;" CssClass="blinking-text"></asp:Label>
                                <asp:Label runat="server" ID="lblval" Style="font-size: 14px;" CssClass="blinking-text"></asp:Label>
                            </div>

                            <div class="col-md-6">
                                <asp:Button runat="server" Text="Add" ID="Add" class="btn btn-primary btn1"
                                    TabIndex="13" OnClick="Add_Click" Style="margin-top: 10px;" />

                                <asp:Button ID="clear" runat="server" Text="Clear" TabIndex="9"
                                    CssClass="btn btn-primary btn1" UseSubmitBehavior="false"
                                    OnClick="btn_clear_Click" Style="margin-top: 10px;" />
                            </div>
                        </div>


                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                            OnRowEditing="GridView1_RowEditing"
                            OnRowCancelingEdit="GridView1_RowCancelingEdit"
                            OnRowUpdating="GridView1_RowUpdating"
                            OnRowDeleting="GridView1_RowDeleting"
                            DataKeyNames="PartNo">
                            <Columns>

                                <asp:TemplateField HeaderText="PART NO">
                                    <ItemTemplate>
                                        <%# Eval("PartNo") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelPartNo" runat="server" Text='<%# Bind("PartNo") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PART NAME">
                                    <ItemTemplate>
                                        <%# Eval("PartName") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelPartName" runat="server" Text='<%# Bind("PartName") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PR TYPE">
                                    <ItemTemplate>
                                        <%# Eval("PRType") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelPRType" runat="server" Text='<%# Bind("PRType") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="QUANTITY">
                                    <ItemTemplate>
                                        <%# Eval("Quantity") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBoxQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RATE">
                                    <ItemTemplate>
                                        <%# Eval("Rate") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelRate" runat="server" Text='<%# Bind("Rate") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="UOM">
                                    <ItemTemplate>
                                        <%# Eval("UOM") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelUOM" runat="server" Text='<%# Bind("UOM") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HSN CODE">
                                    <ItemTemplate>
                                        <%# Eval("HSNCode") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelHSNCode" runat="server" Text='<%# Bind("HSNCode") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="TOTAL AMOUNT">
                                    <ItemTemplate>
                                        <%# Eval("TotalAmount") %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ACTION">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="EditButton" runat="server"  CommandName="Edit" ToolTip="Edit"
                                            Style="padding: 10px; color: blue">
                    <i class="fa fa-pencil"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="DeleteButton" runat="server" CommandName="Delete" ToolTip="Delete"
                                            Style="padding: 10px; color: red"
                                            OnClientClick="return confirm('Are you sure you want to delete this row?');">
                    <i class="fa fa-trash"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="UpdateButton" runat="server" CommandName="Update" ToolTip="Update"
                                            Style="padding: 10px; color: green">
                    Update
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="CancelButton" runat="server" CommandName="Cancel" ToolTip="Cancel"
                                            Style="padding: 10px; color: red">
                    Cancel
                                        </asp:LinkButton>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <div style="text-align: center">
                            <asp:Button runat="server" Text="Save" ID="btnSave" class="btn btn-primary" UseSubmitBehavior="false" OnClick="btnSave_Click" />

                            <asp:Button runat="server" Text="Exel Save" ID="Excelsave" class="btn btn-primary" UseSubmitBehavior="false" OnClick="Excelsave_Click" />
                        </div>

                    </div>
                </div>
            </div>


            <div class="col-lg-12">

                <div class="row">
                    <div class="col-md-12">
                        <div class="x_panel">
                            <div class="x_content">
                                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
                                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DataKeyNames="PR_NO" OnRowCommand="GridDetail_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="PR_NO" HeaderText="PR NUMBER" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="PR_TYPE" HeaderText="TYPE" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="PR_DIVISION" HeaderText="DIVISON" ItemStyle-HorizontalAlign="Center" />                                        
                                        <asp:BoundField DataField="PR_TOTAL_AMT" HeaderText="VALUE" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="PR_TIMESTAMP" HeaderText="DATE" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="PR_STATUS" HeaderText="STATUS" ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="ACTION">
                                            <ItemTemplate>
                                                <div style="display: flex; justify-content: space-around; align-items: center;">
                                                    <asp:LinkButton runat="server" CommandName="EditRow" CommandArgument='<%# Eval("PR_NO") %>' Visible="false" ToolTip="Edit"
                                                        Style="padding: 10px; color: blue; display: inline-block;">
                <i class="fa fa-pencil"></i>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("PR_NO") %>' Visible="false" ToolTip="Delete"
                                                        Style="padding: 10px; color: red; display: inline-block;">
                <i class="fa fa-trash" aria-hidden="true"></i>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton CommandName="Reprint" OnCommand="Reprint_Command" CommandArgument='<%# Eval("PR_NO") %>' ToolTip="Print"
                                                        runat="server" Style="padding: 10px; display: inline-block;">
                <i class="fa fa-print" style="font-size: 15px; color: green;"></i>
                                                    </asp:LinkButton>

                                                    <!-- Add View Button -->
                                                    <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("PR_NO") %>' ToolTip="View"
                                                        runat="server" Style="padding: 10px; display: inline-block;">
                <i class="fa fa-eye" style="font-size: 15px; color: blue;"></i>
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


                <!-- Modal Popup to edit -->
                <div id="editModal" clientidmode="Static" class="modal fade" tabindex="-1" role="dialog">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content" style="width: max-content;">

                            <div class="modal-header">
                                <h5 class="modal-title" id="editModalLabel">PR Details</h5>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-2 col-form-label">PR Type </label>
                                    <asp:DropDownList ID="ddlEditOptions" runat="server" class="form-control" TabIndex="1" AppendDataBoundItems="true" Width="220px">
                                        <asp:ListItem Text="Select PR Type" Value=""></asp:ListItem>
                                        <asp:ListItem Value="SERVICE">SERVICE</asp:ListItem>
                                        <asp:ListItem Value="REGULAR">REGULAR</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <br />
                                <asp:GridView ID="gvEditDetails" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" DataKeyNames="PR_NO,PR_PART_NO">
                                    <Columns>
                                        <asp:BoundField DataField="PR_NO" HeaderText="PR NO" ReadOnly="True" />
                                        <asp:BoundField DataField="PR_PART_NO" HeaderText="PART NO" ReadOnly="True" />
                                        <asp:BoundField DataField="PR_PART_NAME" HeaderText="PART NAME" ReadOnly="True" />
                                        <asp:BoundField DataField="PR_TYPE" HeaderText="PR TYPE" ReadOnly="True" />
                                        <%--<asp:BoundField DataField="PR_QTY" HeaderText="Quantity" ReadOnly="True"/>--%>
                                        <asp:TemplateField HeaderText="QUANTITY">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtQuantity" onkeypress="return validateInput(event)" runat="server" Text='<%# Bind("PR_QTY") %>' CssClass="form-control" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="PR_RATE" HeaderText="RATE" ReadOnly="True" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div style="text-align: center">
                                <asp:Button ID="Button1" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btneditSave_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>


                <%--Modal popup to delete--%>
                <div id="deleteModal" clientidmode="Static" class="modal fade" tabindex="-1" role="dialog">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title">Delete Confirmation</h5>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <div>
                                    <asp:RadioButton ID="rbreject" runat="server" GroupName="DeleteOptions" Text="Reject" />
                                    <asp:RadioButton ID="rbcancel" runat="server" GroupName="DeleteOptions" Text="Cancel" />
                                </div>
                                <div style="margin-top: 10px;">
                                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" Placeholder="Enter remarks"></asp:TextBox>
                                </div>
                            </div>
                            <div style="text-align: center">
                                <asp:Button ID="btnSaveDelete" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveDelete_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <%-- Print - Model Popup  start--%>

    <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">

                <div class="modal-body">
                    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px" ProcessingMode="Local" AsyncRendering="false"></rsweb:ReportViewer>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>

    <script>
        $("#<%= ddlPRType.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddlPartno_name.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

    <script>
        $("#<%= fin.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

    <script>
        function showModal1() {
            $('#myModal1').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal1').modal('hide'); // Bootstrap modal method
        }
    </script>
     <script>
         $("#<%= ddlcur.ClientID %>").select2({
             /*placeholder: "Select a po Type",*/
             /*allowClear: true*/
         });
     </script>
    <script>
        function validateExcelFile() {
            var fileInput = document.getElementById('<%= FileUpload3.ClientID %>');
            var errorSpan = document.getElementById("fileError");

            if (fileInput.files.length > 0) {
                var fileName = fileInput.files[0].name;
                var fileExtension = fileName.split('.').pop().toLowerCase();

                if (fileExtension !== "xls" && fileExtension !== "xlsx") {
                    errorSpan.textContent = "Please upload only Excel files (.xls, .xlsx).";
                    fileInput.value = ""; // Clear the selected file
                    return false;
                } else {
                    errorSpan.textContent = ""; // Clear the error message
                }
            }
        }
    </script>

    <script type="text/javascript">
        function validateFile() {
            // Get the file input element
            var fileInput = document.getElementById('<%= FileUpload2.ClientID %>');
            var errorMessage = document.getElementById('error-message');

            // Check if file is selected
            if (fileInput.files.length > 0) {
                var file = fileInput.files[0];
                var fileExtension = file.name.split('.').pop().toLowerCase();
                var fileSize = file.size; // in bytes

                // Validate file extension and size
                if (fileExtension !== 'pdf' || fileSize > 102400) {
                    errorMessage.style.display = 'block'; // Show error message
                    fileInput.value = ''; // Clear the selected file
                } else {
                    errorMessage.style.display = 'none'; // Hide error message
                }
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

    <script>

</script>

    <script>
        function validateInput(event) {
            const charCode = event.which || event.keyCode;
            const input = event.target.value;

            // Allow numbers (0-9) and dot (.)
            if ((charCode >= 48 && charCode <= 57) || charCode === 46) {
                // Ensure only one dot is allowed
                if (charCode === 46 && input.includes('.')) {
                    return false;
                }
                return true;
            }
            // Block all other characters
            return false;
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

            // If any other key is pressed, don't allow
            return false;
        }
    </script>

</asp:Content>

