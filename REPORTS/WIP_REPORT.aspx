<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WIP_REPORT.aspx.cs" Inherits="IERP.WIP_REPORT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <style>
        .mydatagrid { height: auto; overflow-y: auto; }
        .header { white-space: nowrap; overflow: hidden; text-align: center; padding: 5px; font-size: 14px; }
        .MOT th { background:#005BAC; color:white; }
        .SaveButton { background:#005BAC; color:white; padding: 8px 20px; }
        .ClearButton { background:#000; color:white; padding: 8px 20px; }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle"><a id="menu_toggle"><i class="fa fa-bars"></i></a></div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; font-weight: 600;">WIP REPORT - CUTTING & STITCHING WIP (Raw Material Wise)</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown">
                            Welcome <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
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
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Raw Material Part</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList ID="ddlPartNoName" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-6" style="text-align: center">
                                <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6 text-right">
                                <asp:Button ID="Search" runat="server" Text="Search" CssClass="btn SaveButton" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" CssClass="btn ClearButton" OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RAW_PART_NO" HeaderText="Raw Material Part No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Left" />
                 <asp:BoundField DataField="QTY" HeaderText="Current Stock" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CUTTING_WIP" HeaderText="Cutting WIP" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="STITCHING_WIP" HeaderText="Stitching WIP" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <script>
        $(document).ready(function () {
            $("#<%= ddlPartNoName.ClientID %>").select2({
                placeholder: "Select Raw Material Part (All if blank)",
                allowClear: true
            });

            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'WIP Report - Raw Material Cutting & Stitching WIP'
                    }
                ],
                pageLength: 25
            });
        });
    </script>
</asp:Content>