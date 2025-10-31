<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRICE_MASTER.aspx.cs" Inherits="IERP.PRICE_MASTER" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <%--  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">--%>
    <%--<link href="Referpak/fontawesome/all.min.css" rel="stylesheet" />--%>
  <%--  <link href="Referpak/all.min.css" rel="stylesheet" />--%>
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>


    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
<%--    <script src="Referpak/toplink/bootstrap.bundle.min.js"></script>
    <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />
    <script src="Referpak/dropdown/select2.min.js"></script>--%>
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
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lblalertpop.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lblalertpop.ClientID %>");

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

    <style>
        .row .col-md-2 {
            border: 1px solid #000; /* Black border */
            padding: 15px 0.1px;
            text-align: center;
        }

        hr {
            margin-left: auto;
            margin-right: auto;
            border-top: 1px solid #000;
            margin-top: 5PX !important;
            margin-bottom: 5PX !important;
        }

        .txthid {
            width: 100px;
            border: none;
            text-align: center;
            background: none;
            height: 21px;
        }

        .txtvis {
            width: 100px;
            text-align: center;
            height: 21px;
        }


        .fon {
            FONT-SIZE: 14.3PX;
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
        <asp:ScriptManager runat="server" />
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PRICE MASTER</span>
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
                               
                                    <div class="col-sm-4">
                                        <label for="Description" class="col-sm- col-form-label required">Upload Price Document</label>

                                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-upload" />
                                     <label class="custom-file-upload" for="<%= FileUpload1.ClientID %>">
                                        Choose File 
                                        <i class="fa-solid fa-upload" style="font-size: 18px; margin-left: 10px;"></i>
                                    </label>

                                        <span id="fileNameDisplay"></span>
                                    </div>

                                                                                    <div class="col-sm-3">
    <asp:Button runat="server" Text="Download" ID="Download" Width="100px" class="btn SaveButton btn1 fa-download" OnClick="Download_Click1" TabIndex="13" UseSubmitBehavior="false" />
</div>
                                <div class="col-sm-3">
                                    <asp:Button runat="server" Text="Save" ID="Save" class="btn SaveButton btn1" OnClick="Save_Click" TabIndex="13" UseSubmitBehavior="false" />
                                    <asp:Button ID="btnClear" class="btn ClearButton btn1" runat="server" Text="Clear" OnClick="btnClear_Click" />

                                </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                        <label for="Description" class="col-sm-5 col-form-label ">Company ID</label>
                                        <div class="col-sm-7">
                                            <asp:DropDownList runat="server" class="form-control" TabIndex="19" ID="ddldeliverycompid" DataTextField="COMP_ID" DataValueField="COMP_ID">
                                           <asp:ListItem Value="0">select Company ID</asp:ListItem>
                                          </asp:DropDownList>
                                        </div>
                                    </div>
                                         <div class="form-group row">
                                             <label for="Description" class="col-sm-5 col-form-label">Effective From</label>
                                             <div class="col-sm-7">
                                                 <asp:TextBox runat="server" class="form-control" ID="txt_eff_from" TabIndex="11" TextMode="Date"></asp:TextBox>

                                             </div>
                                         </div>
                                </div>

                             <div class="col-lg-3">
                                    <div class="form-group row" >
                                        <label for="Description" class="col-sm-5 col-form-label required">Part Number/Name</label>
                                        <div class="col-sm-7">
                                            <asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name" required="true" AutoPostBack="FALSE" >
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                 <div class="form-group row">
                                     <label for="Description" class="col-sm-5 col-form-label">Expiry To</label>
                                     <div class="col-sm-7">
                                         <asp:TextBox runat="server" class="form-control" ID="txt_exp_to" TabIndex="12" TextMode="Date"></asp:TextBox>

                                     </div>
                             </div>
                              </div>

                                <div class="col-lg-3">
                                <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label required">Price</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="txt_price" TabIndex="10" onkeypress="return allowDecimal(event)"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                              
                                                       
                          
                                






                        </div>
                        <br />

                        <%--  Adding item names --%>

                        <div class="row">
                            <div class="col-md-6" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-lg-6">
                                <asp:Label ID="lblval" runat="server" Style="max-height: 200px; overflow-y: auto; display: block; width: 100%; padding: 10px;"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="col-lg-12">
                            <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" 
                                DataKeyNames="ID" CssClass="mydatagrid MOT"
                                
                HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" 
                                ItemStyle-HorizontalAlign="Center" OnRowDataBound="GridDetail_RowDataBound"
>
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="COMPANY_ID" HeaderText="Company Id" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"  />
 <asp:BoundField 
            DataField="PART_NO" 
            HeaderText="Part No" 
            ItemStyle-HorizontalAlign="Center" 
            HeaderStyle-HorizontalAlign="Center" />
                                     <asp:BoundField 
            DataField="Description" 
            HeaderText="Description" 
            ItemStyle-HorizontalAlign="Center" 
            HeaderStyle-HorizontalAlign="Center" />
            <asp:BoundField DataField="TYPE" HeaderText="PART_TYPE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"/>

                                    <asp:BoundField DataField="PRICE" HeaderText="Price" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"/>
                                    <asp:BoundField DataField="EFFECTIVE_FROM" HeaderText="Effective From" ItemStyle-HorizontalAlign="Center" />
                                     <asp:BoundField DataField="EXPIRY_TO" HeaderText="Effective To" ItemStyle-HorizontalAlign="Center" />
                                  <%--  <asp:BoundField DataField="EXPIRY_TO" HeaderText="Expiry To" ItemStyle-HorizontalAlign="Center" />--%>
<asp:TemplateField HeaderText="ACTION">
    <ItemTemplate>
        <div style="text-align: center;">
            <asp:LinkButton runat="server" OnCommand="ed_Command" CommandName="ed" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue">
                <i class="fa fa-pencil"></i>
            </asp:LinkButton>

            <asp:LinkButton runat="server" OnCommand="del_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete?');">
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
            </div>
        </div>
    </div>

    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-body">
                    <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-2 col-form-label">Company Id</label>
                        <div class="col-sm-9">
                            <asp:TextBox runat="server" class="form-control" ID="txtcompid" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-2 col-form-label">Part No</label>
                        <div class="col-sm-9">
                            <asp:TextBox runat="server" class="form-control" ID="txtpartno" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-2 col-form-label">Price</label>
                        <div class="col-sm-9">
                            <asp:TextBox runat="server" class="form-control" ID="txtprice" TabIndex="10" onkeypress="return allowDecimal(event)"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-2 col-form-label">Effective From</label>
                        <div class="col-sm-9">
                            <asp:TextBox runat="server" class="form-control" ID="txteffective" TabIndex="11" TextMode="Date"></asp:TextBox>

                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-2 col-form-label">Expiry To</label>
                        <div class="col-sm-9">
                            <asp:TextBox runat="server" class="form-control" ID="txtexpto" TabIndex="12" TextMode="Date"></asp:TextBox>

                        </div>
                    </div>

                    <div class="modal-footer">
                        <asp:Label runat="server" ID="lblalertpop" Style="font-size: 16px" CssClass="blinking-text"></asp:Label>
                        <asp:Button runat="server" Text="Update" ID="Update" OnClick="Update_Click" CssClass="btn btn-primary" UseSubmitBehavior="false" />
                        <asp:Button runat="server" Text="Close" ID="Close" OnClick="Close_Click" CssClass="btn btn-primary" UseSubmitBehavior="false" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
     <script>
         $("#<%= ddlPartno_name.ClientID %>").select2({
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

    <script type="text/javascript">

        function showModal() {
            $('#viewModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#viewModal').modal('hide'); // Bootstrap modal method
        }
    </script>

    <script>
        <%-- // JavaScript to update file name display
        document.getElementById('<%= FileUpload1.ClientID %>').addEventListener('change', function () {
            var fileName = this.files.length > 0 ? this.files[0].name : "No file chosen";
            document.getElementById("fileNameDisplay").textContent = fileName;
        });--%>
        document.getElementById('<%= FileUpload1.ClientID %>').addEventListener('change', function () {
            var fileName = this.files.length > 0 ? this.files[0].name : "No file chosen";
            document.getElementById("fileNameDisplay").textContent = fileName;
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
</asp:Content>
