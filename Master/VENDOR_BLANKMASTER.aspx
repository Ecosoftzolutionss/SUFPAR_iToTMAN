<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VENDOR_BLANKMASTER.aspx.cs" Inherits="IERP.Master.VENDOR_BLANKMASTER" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />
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
    .mydatagrid {
        height: auto;
        overflow-y: auto;
        display: block;
    }
    .header {
        white-space: nowrap; /* Prevents wrapping */
        overflow: hidden;    /* Hides overflow content */
        text-align: center;
        padding: 5px;        /* Adjust padding for neatness */
        font-size: 14px;     /* Appropriate font size */
    }
</style>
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
    </style>
    <div class="top_nav">
        <asp:ScriptManager runat="server" />
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">VENDOR BLANK MASTER</span>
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
                            <div class="col-lg-12">
                                <div class="form-group row">
                                    <div class="col-sm-4">
                                        <label for="Description" class="col-sm- col-form-label required">Upload Vendor Master</label>

                                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-upload" />
                                        <label class="custom-file-upload" for="<%= FileUpload1.ClientID %>">
                                            Choose File 
                                        <i class="fa-solid fa-upload" style="font-size: 18px; margin-left: 10px;"></i>
                                        </label>

                                        <span id="fileNameDisplay"></span>
                                    </div>

                                    <div class="col-sm-4">
                                        <asp:Button runat="server" Text="Save" ID="Save" class="btn btn-primary btn1" OnClick="Save_Click" TabIndex="13" UseSubmitBehavior="false" />
                                        <asp:Button ID="btnClear" class="btn btn-primary btn1" runat="server" Text="Clear" OnClick="btnClear_Click" />

                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Button runat="server" Text="Download" ID="Download" Width="100px" class="btn btn-primary btn1 fa-download" OnClick="Download_Click1" TabIndex="13" UseSubmitBehavior="false" />
                                        <%--<asp:FileUpload ID="Filedownload" runat="server" CssClass="hidden-file-upload" />
                                    <!-- Label styled as custom button -->
                                    <label class="custom-file-upload" for="<%= Filedownload.ClientID %>">
                                        Download   <i class="fas fa-download"></i>
                                    </label>
                                    <span id="filedownload"></span>--%>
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
        </div>
        <div class="col-lg-12">
            <div class="x_panel">
                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid"
                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:BoundField DataField="SubPartNo" HeaderText="Sub Part NO" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="RmPartNo" HeaderText="Rm Part No" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="PartWtKg" HeaderText="Part Wt Kg" ItemStyle-HorizontalAlign="Center" />


                        <asp:BoundField DataField="PerBlkWtKg_InclRmScrap" HeaderText="PerBlkWtKg InclRmScrap" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="SpecificGravity" HeaderText="Specific Gravity" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="Spec" HeaderText="Spec" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="THICKNESS" HeaderText="THICK" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="RmSizeW" HeaderText="Rm Size Width" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="RmSizeL" HeaderText="RmSize Length" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="RmSizeP" HeaderText="RmSize Pitch" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="BlankSizeW" HeaderText="BlankSize Width" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="BlankSizeL" HeaderText="BlankSize Length" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="Cavity" HeaderText="Cavity" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="YieldPerSheet" HeaderText="YieldPer Sheet" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PerSheetWtKg" HeaderText="PerSheet Weight Kg" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PerBlkWtKg" HeaderText="PerBlank Weight Kg" ItemStyle-HorizontalAlign="Center" />
                        <asp:TemplateField HeaderText="ACTION">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" OnCommand="Unnamed_Command"   CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Master Type?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                                <%--                                <asp:LinkButton runat="server" CommandName="Delete"  OnCommand="delete_Command" CommandArgument='<%#Eval("ID")%>' ToolTip="Delete" Style="padding: 10px; color: red"><i class="fa fa-trash " aria-hidden="true" ></i></asp:LinkButton>--%>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        </div>
    
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
    

    <script type="text/javascript">

        function showModal() {
            $('#viewModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#viewModal').modal('hide'); // Bootstrap modal method
        }
    </script>

    <script>
        // JavaScript to update file name display
        document.getElementById('<%= FileUpload1.ClientID %>').addEventListener('change', function () {
            var fileName = this.files.length > 0 ? this.files[0].name : "No file chosen";
            document.getElementById("fileNameDisplay").textContent = fileName;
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
                    bPaginate: true
                });
        });
    </script>

</asp:Content>
