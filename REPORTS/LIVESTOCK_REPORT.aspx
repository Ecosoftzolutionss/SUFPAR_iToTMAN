<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="LIVESTOCK_REPORT.aspx.cs"
    Inherits="IERP.LIVESTOCK_REPORT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ===================== SCRIPTS & STYLES ===================== -->

    <!-- jQuery -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <!-- Bootstrap -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>

    <!-- Select2 -->
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>

    <!-- DataTables -->
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>

    <!-- DataTables Buttons -->
    <link href="https://cdn.datatables.net/buttons/2.4.2/css/buttons.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/buttons/2.4.2/js/dataTables.buttons.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/2.4.2/js/buttons.html5.min.js"></script>

    <!-- Excel dependency -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>

    <!-- Font Awesome -->
    <link rel="stylesheet"
          href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />

    <!-- ===================== CUSTOM STYLES ===================== -->
    <style>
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
    </style>

    <!-- ===================== HEADER ===================== -->
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; font-weight: 600;">LIVE STOCK REPORT</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile">
                            Welcome
                            <asp:Label ID="lbusername" runat="server" Style="color:#28a745"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <!-- ===================== PAGE CONTENT ===================== -->
    <div class="right_col" role="main">

        <!-- FILTERS -->
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">

                        <div class="row">
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Part No/Name</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlPartNoName"
                                            runat="server"
                                            CssClass="form-control">
                                            <asp:ListItem Text="Select Part" Value="" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Department</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlDepartment"
                                            runat="server"
                                            CssClass="form-control">
                                            <asp:ListItem Text="Store" Value="Store" />
                                                 <asp:ListItem Text="FG Store" Value="FINISHED GOODS" />
                                            <asp:ListItem Text="Cutting" Value="CUTTING" />
                                            <asp:ListItem Text="Stitching" Value="STITCHING" />
                                            <asp:ListItem Text="Rejected" Value="Rejected" />
                                            <asp:ListItem Text="Packing Stock" Value="Packing" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
    <div class="form-group row">
        <label class="col-sm-4 col-form-label">Part Type</label>
        <div class="col-sm-7">
            <asp:DropDownList ID="ddlPartType"
                runat="server"
                CssClass="form-control">
                <asp:ListItem Text="All Types" Value="" />
            </asp:DropDownList>
        </div>
    </div>
</div>
                            <div class="col-lg-4">
    <div class="form-group row">
        <label class="col-sm-4 col-form-label">From Date</label>
        <div class="col-sm-7">
            <asp:TextBox ID="txtFromDate" runat="server"
                CssClass="form-control"
                TextMode="Date"></asp:TextBox>
        </div>
    </div>
</div>

<div class="col-lg-4">
    <div class="form-group row">
        <label class="col-sm-4 col-form-label">To Date</label>
        <div class="col-sm-7">
            <asp:TextBox ID="txtToDate" runat="server"
                CssClass="form-control"
                TextMode="Date"></asp:TextBox>
        </div>
    </div>
</div>

                        </div>

                        <!-- BUTTONS -->
                        <div class="row">
                            <div class="col-md-5"></div>
                            <div class="col-md-6">
                                <asp:Button ID="btnSearch" runat="server"
                                    Text="Search"
                                    CssClass="btn SaveButton"
                                    OnClick="btnSearch_Click" />
                                <asp:Button ID="btnClear" runat="server"
                                    Text="Clear"
                                    CssClass="btn ClearButton"
                                    OnClick="btnClear_Click"
                                    UseSubmitBehavior="false" />
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>

        <!-- GRID -->
        <div class="row">
            <div class="col-lg-12">
                <div class="x_panel">

                    <%--<asp:GridView ID="GridDetail"
                        runat="server"
                        AutoGenerateColumns="false"
                        AllowPaging="false"
                        CssClass="mydatagrid MOT"
                        HeaderStyle-HorizontalAlign="Center"
                        ItemStyle-HorizontalAlign="Center">--%>
                    <asp:GridView ID="GridDetail"
    runat="server"
    AutoGenerateColumns="false"
    AllowPaging="false"
    CssClass="mydatagrid MOT"
    HeaderStyle-HorizontalAlign="Center"
    ItemStyle-HorizontalAlign="Center"
    OnPreRender="GridDetail_PreRender">
                        <%--  --%>

                        <Columns>
                            <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="PART_ID" HeaderText="Part Number" />
                            <asp:BoundField DataField="PARTNAME" HeaderText="Part Name" />
                            <asp:BoundField DataField="UOM" HeaderText="UOM" />
                            <asp:BoundField DataField="QTY" HeaderText="Current Stock" />



                            <asp:BoundField DataField="Value"
                                HeaderText="Value"
                                DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="TYPE" HeaderText="Type" />
                        </Columns>
                    </asp:GridView>

                </div>
            </div>
        </div>

    </div>

    <!-- ===================== SCRIPTS ===================== -->

    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2({
            placeholder: "Select a part",
            allowClear: true
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Live Stock Report'
                    }
                ]
            });
        });
    </script>

</asp:Content>
