<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DayWiseDispatchActualVsPlanned.aspx.cs" Inherits="IERP.DayWiseDispatchActualVsPlanned" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text { animation: blink 1s infinite; }
        .required::after { content: "*"; color: red; margin-left: 2px; }
/*        .mydatagrid th, .mydatagrid td { text-align: center; vertical-align: middle; }*/
    </style>
        <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
            display: block;
        }

        .header {
            white-space: nowrap; /* Prevents wrapping */
            overflow: hidden; /* Hides overflow content */
            text-align: center;
            padding: 5px; /* Adjust padding for neatness */
            font-size: 14px; /* Appropriate font size */
        }
    </style>
<style type="text/css">
    .split-cell {
        position: relative;
        width: 60px;
        height: 40px;
        overflow: hidden;
        border: 1px solid #000;
    }

    .split-cell::before {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: linear-gradient(to bottom right, #4682B4 50%, transparent 50%); /* Blue for Planned */
        z-index: 0;
    }

    .planned {
        position: absolute;
        top: 2px;
        left: 2px;
        color: white; /* White text for visibility on blue background */
        font-size: 12px;
        z-index: 2;
    }

    .actual {
        position: absolute;
        bottom: 2px;
        right: 2px;
        font-size: 12px;
        z-index: 2;
    }

    .cell-green {
        background: linear-gradient(to bottom right, #4682B4 50%, #90EE90 50%); /* Blue top, Green bottom if Planned >= Actual */
    }

    .cell-red {
        background: linear-gradient(to bottom right, #4682B4 50%, #FF6347 50%); /* Blue top, Red bottom if Planned < Actual */
    }

    .actual-green {
        color: green; /* Green text for Actual when Planned >= Actual */
    }

    .actual-red {
        color: red; /* Red text for Actual when Planned < Actual */
    }
</style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DAY WISE DISPATCH ACTUAL VS PLANNED</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile">
                            Welcome <asp:Label ID="lbusername" runat="server" Style="color: #28a745"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <div class="right_col" role="main">
        <div class="x_panel">
            <div class="x_content">

                <div class="row">
                    <div class="col-lg-3">
                        <label class="required">Year</label>
                        <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>

                    <div class="col-lg-3">
                        <label class="required">Month</label>
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">Select Month</asp:ListItem>
                            <asp:ListItem Value="1">January</asp:ListItem>
                            <asp:ListItem Value="2">February</asp:ListItem>
                            <asp:ListItem Value="3">March</asp:ListItem>
                            <asp:ListItem Value="4">April</asp:ListItem>
                            <asp:ListItem Value="5">May</asp:ListItem>
                            <asp:ListItem Value="6">June</asp:ListItem>
                            <asp:ListItem Value="7">July</asp:ListItem>
                            <asp:ListItem Value="8">August</asp:ListItem>
                            <asp:ListItem Value="9">September</asp:ListItem>
                            <asp:ListItem Value="10">October</asp:ListItem>
                            <asp:ListItem Value="11">November</asp:ListItem>
                            <asp:ListItem Value="12">December</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-3">
        <label>Part No</label>
        <asp:DropDownList ID="ddlPartNo" runat="server" CssClass="form-control">
            <asp:ListItem Value="">Select Part No</asp:ListItem>
        </asp:DropDownList>
    </div>
                    <div class="col-lg-2" style="margin-top:28px;">
                        <asp:Button ID="btnLoad" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="Load_Click" />
                    </div>
                </div>

                <div class="row mt-3">
                    <div class="col-md-12 text-center">
                        <asp:Label ID="lbalert" runat="server" CssClass="blinking-text" Style="font-size:18px;"></asp:Label>
                    </div>
                </div>

<asp:GridView 
    ID="GridView1" 
    runat="server" 
    AutoGenerateColumns="false" 
    CssClass="mydatagrid MOT"
    HeaderStyle-CssClass="header" 
    HeaderStyle-HorizontalAlign="Center" 
    ItemStyle-HorizontalAlign="Center">
</asp:GridView>


            </div>
        </div>
    </div>
        <script>
            $("#<%= ddlMonth.ClientID %>").select2();
            $("#<%= ddlYear.ClientID %>").select2();
            $("#<%= ddlPartNo.ClientID %>").select2();
        </script>

   
   
</asp:Content>
