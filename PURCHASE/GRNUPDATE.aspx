<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GRNUPDATE.aspx.cs" Inherits="IERP.PURCHASE.GRNUPDATE" %>
<asp:Content ID="Content11" ContentPlaceHolderID="MainContent" runat="server">


    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/print-js/1.6.0/print.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 2000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");

            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 2000); // Stop blinking after 5 seconds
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
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
        }
    </style>
    <!-- Modal Styles -->
    <style>
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
            z-index: 1000;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .modal-content {
            background: #fff;
            padding: 20px;
            border-radius: 12px;
            width: 400px;
            position: relative;
        }

        .close {
            position: absolute;
            top: 10px;
            right: 15px;
            font-size: 22px;
            cursor: pointer;
        }
        .fon{
            font-size: 15px;
        }
    </style>
    <!-- Optional CSS for Modal Styling -->
    <style>
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
            justify-content: center;
            align-items: center;
        }

        .modal-content {
            background-color: #fff;
            padding: 20px;
            border-radius: 5px;
            width: 400px;
            max-width: 90%;
        }

        .close {
            float: right;
            font-size: 20px;
            cursor: pointer;
        }

        .form-control {
            width: 100%;
            padding: 8px;
            margin-bottom: 10px;
        }

        .btn-success {
            background-color: #28a745;
            color: white;
            padding: 8px 16px;
            border: none;
            cursor: pointer;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">GRN UPDATE</span>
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
                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="textgrno" class="col-sm-5 col-form-label">GR NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="textgrno" runat="server" CssClass="form-control" TabIndex="1" Placeholder="Enter GR NO"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- Search Button -->
                            <div class="col-lg-1">
                                <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnsearch_Click"  TabIndex="2" />
                            </div>

                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="expiredate" class="col-sm-4 col-form-label">Inv Date:</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="invdate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="textgrno" class="col-sm-4 col-form-label">INV NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtinvno" runat="server" CssClass="form-control" TabIndex="1" Placeholder="Enter Inv No"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                             <div class="col-lg-3">
     <div class="form-group row">
         <label for="textgrno" class="col-sm-4 col-form-label">GRN Date</label>
         <div class="col-sm-8">
             <asp:TextBox ID="txtgrndate" TextMode="DateTimeLocal" runat="server" CssClass="form-control"  ></asp:TextBox>
         </div>
     </div>
 </div>

                            <div class="col-lg-1">
                                <asp:Button ID="updateDate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="updateDate_Click" TabIndex="2" />
                            </div>
                             <div class="col-lg-1">
     <asp:Button ID="clear" runat="server" Text="Clear" CssClass="btn btn-primary" OnClick="clear_Click" TabIndex="2" />
 </div>

                        </div>
                    </div>
                     INVOICE NO :  <asp:Label ID="lblinv" runat="server" CssClass="fon"  ></asp:Label>
               <br />
INVOICE DATE  : <asp:Label ID="lblindate" runat="server"  CssClass="fon" ></asp:Label><br />
GRN DATE : <asp:Label ID="lblgrndate" runat="server" CssClass="fon" ></asp:Label>
                </div>
                <%--                        <div class="row">
                            

                       
                        </div>--%>
 
                <br />
                <br />

                <div class="col-lg-5">
                    <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                </div>

                 
            </div>


            <br />
            <br />
           




            <!-- GridView to show results -->
           
        </div>
    </div>
    <!-- Modal Popup for Remarks -->
   

 

   

   
</asp:Content>