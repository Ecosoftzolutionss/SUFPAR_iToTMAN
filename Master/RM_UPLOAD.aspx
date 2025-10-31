<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RM_UPLOAD.aspx.cs" Inherits="IERP.Master.RM_UPLOAD" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
            <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">RM UPLOAD</span>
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
                                        <label for="Description" class="col-sm- col-form-label required">Upload RM Master</label>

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

                        <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row">
                            <br />
                            <div class="col-lg-12">
                                 <div class="col-lg-4">
                                <div class="form-group row">
                                    
                                       

                                              <label for="Description" class="col-sm-3 col-form-label">Part No/Name </label>
     <div class="col-sm-7">
         <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select" TabIndex="5">
         </asp:DropDownList>
     </div>
 </div>

                                    </div>
                                                                                        <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="ddlcomidname" class="col-sm-3 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
<asp:DropDownList ID="ddlcomidname" runat="server" CssClass="form-control" TabIndex="1">
</asp:DropDownList>

                                    </div>
                                </div>
                            </div>

                                <div class="col-sm-4">
                                    <asp:Button runat="server" Text="Update" ID="Button1" class="btn btn-primary btn1" OnClick="Button1_Click" TabIndex="13" UseSubmitBehavior="false" />


                                </div>
                                
                                </div>
                            </div>

                        </div>
                        <br />

                        <%--  Adding item names --%>

                        <div class="row">
                            <div class="col-md-6" style="text-align: center">
                                <asp:Label runat="server" ID="Label1" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-lg-6">
                                <asp:Label ID="Label2" runat="server" Style="max-height: 200px; overflow-y: auto; display: block; width: 100%; padding: 10px;"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
            
        </div>
    

    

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

                <script>
                    $(document).ready(function () {
                        $("#<%= ddlcomidname.ClientID %>").select2({
                        placeholder: "Select company name(s)",
                        allowClear: true
                    });
                });
                </script>

                    <script>
                        $(document).ready(function () {
                            $("#<%= ddlPartNoName.ClientID %>").select2({
                            placeholder: "Select Part No",
                            allowClear: true
                        });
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
