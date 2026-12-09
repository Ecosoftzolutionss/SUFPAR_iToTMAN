<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Plant_Image_View.aspx.cs" Inherits="IERP.Master.Plant_Image_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" crossorigin="anonymous">

<style>
    .img-box {
        text-align: center;
        padding: 10px;
        height: calc(100vh - 150px);   /* full screen fit, no scroll */
        display: flex;
        align-items: center;
        justify-content: center;
    }
    .img-box img {
        max-width: 100%;               /* width fit */
        max-height: 100%;              /* height fit */
        width: auto;
        height: auto;
        object-fit: contain;           /* whole image visible, never cropped */
    }
</style>

<div class="top_nav">
    <div class="nav_menu">
        <div class="nav toggle">
            <a id="menu_toggle"><i class="fa fa-bars"></i></a>
        </div>
        <nav class="nav navbar-nav">
            <ul class=" navbar-right" style="text-align: center">
                <!-- CHANGED: hardcoded SUFPAR -> label loaded from PLANT_MASTER.PLANT_NAME -->
                <asp:Label ID="lbPlantName" runat="server" Style="font-size: 20px; text-align: center; font-weight: 600;"></asp:Label>
                <li class="nav-item dropdown open" style="padding-left: 15px;">
                    <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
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

                    <asp:Label ID="lbalert" runat="server" Style="font-size: 18px; color: red; font-weight: 600;"></asp:Label>

                    <div class="img-box">
                        <img id="imgPlant" runat="server" enableviewstate="false" alt="Plant Image" visible="false" />
                    </div>

                </div>
            </div>
        </div>
    </div>
</div>

</asp:Content>