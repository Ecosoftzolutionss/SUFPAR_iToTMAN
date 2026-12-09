<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/Site.Master"
    CodeBehind="WIP_Stock_Report.aspx.cs"
    Inherits="IERP.WIP_Stock_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .page-title {
            font-size: 18px;
            font-weight: 600;
            margin-bottom: 12px;
        }

        .report-wrapper {
            padding: 15px;
            background: #ffffff;
            border-radius: 4px;
        }

        .table th {
            background-color: #005BAC;
            color: #ffffff;
            text-align: center;
            font-size: 13px;
        }

        .table td {
            text-align: center;
            font-size: 13px;
        }

        /* ===== GRID SCROLL ===== */
        .grid-scroll {
            max-height: 400px;   /* adjust if needed */
            overflow-y: auto;
            overflow-x: hidden;
        }
    </style>

    <!-- ===== TOP BAR ===== -->
    <div class="top_nav">
        <div class="nav_menu">
            <nav class="nav navbar-nav">
                <ul class="navbar-right">
                    <span style="font-size:20px;font-weight:600;">
                        WIP STOCK REPORT
                    </span>
                    <li class="nav-item">
                        Welcome
                        <asp:Label ID="lbusername" runat="server" Style="color:#28a745"></asp:Label>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <!-- ===== PAGE BODY ===== -->
    <div class="right_col" role="main">
        <div class="report-wrapper">

            <div class="page-title">WIP Stock Report</div>

            <!-- ===== FILTER ===== -->
            <div class="row mb-3">
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlPart" runat="server"
                        CssClass="form-control">
                    </asp:DropDownList>
                </div>

                <div class="col-md-2">
                    <asp:Button ID="btnSearch" runat="server"
                        CssClass="btn btn-primary"
                        Text="Search"
                        OnClick="btnSearch_Click" />
                </div>
            </div>

            <!-- ===== GRID WITH SCROLL doned ===== -->
            <div class="grid-scroll">
                <asp:GridView ID="gvWIPStock" runat="server"
                    CssClass="table table-bordered"
                    AutoGenerateColumns="false"
                    ShowHeaderWhenEmpty="true">

                    <Columns>
                        <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                        <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                        <asp:BoundField DataField="STOCK_QTY" HeaderText="Stock Qty" />
                        <asp:BoundField DataField="CUTTING_QTY" HeaderText="Cutting Issued" />
                        <asp:BoundField DataField="PROD_QTY" HeaderText="Production Issued" />
                        <asp:BoundField DataField="FG_QTY" HeaderText="Finished Goods" />

                    </Columns>

                </asp:GridView>
            </div>

        </div>
    </div>

</asp:Content>
