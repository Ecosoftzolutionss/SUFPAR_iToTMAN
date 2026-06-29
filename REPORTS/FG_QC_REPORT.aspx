<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FG_QC_REPORT.aspx.cs" Inherits="IERP.REPORTS.FG_QC_REPORT" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">

    <style>
        .MOT th { background:#005BAC; color:white; }
        .SaveButton { background:#005BAC; color:white; padding:10px 30px; border-radius:6px; }
        .ClearButton { background:#000; color:white; padding:10px 30px; border-radius:6px; }
        .header-title { font-size: 26px; font-weight: 700; color: #005BAC; text-align: center; margin: 20px 0; }
    </style>

    <!-- TOP HEADER -->
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="width:100%; text-align:center;">
                    <span class="header-title">FG QUALITY REJECTION REPORT</span>
                    <li class="nav-item dropdown open" style="position:absolute; right:20px; top:10px;">
                        <a href="javascript:;" class="user-profile">
                            Welcome <asp:Label ID="lbusername" runat="server" ForeColor="#28a745" Font-Bold="true"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="" style="width:40px; border-radius:50%;">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <div class="right_col" role="main" style="min-height: 85vh; padding: 20px;">
        <div class="container-fluid">

            <!-- Filters -->
            <div class="x_panel">
                <div class="x_content">
                    <div class="row">
                        <div class="col-lg-4">
                            <div class="form-group row">
                                <label class="col-sm-4 col-form-label">Part No / Name</label>
                                <div class="col-sm-8">
                                    <asp:DropDownList ID="ddlPartNo" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row mt-3">
                        <div class="col-md-12 text-center">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn SaveButton" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ClearButton" OnClick="btnClear_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Report Grid -->
            <asp:GridView ID="gvFGQCReport" runat="server"
    AutoGenerateColumns="false"
    CssClass="table table-striped table-bordered MOT"
    HeaderStyle-BackColor="#005BAC"
    HeaderStyle-ForeColor="White"
    OnRowCommand="gvFGQCReport_RowCommand">

    <Columns>

        <asp:TemplateField HeaderText="S.No">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
        <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
        <asp:BoundField DataField="REJECTED_QTY" HeaderText="REJECTED QTY"
            ItemStyle-ForeColor="Red" ItemStyle-Font-Bold="true" />
        <asp:BoundField DataField="F_REMARK" HeaderText="REMARKS" />

        <asp:TemplateField HeaderText="QC PDF">
            <ItemTemplate>
                <asp:LinkButton
                    ID="lnkViewPdf"
                    runat="server"
                    Text="View PDF"
                    CommandName="DownloadQCPDF"
                    CommandArgument='<%# Eval("FG_QC_NO") + "|" + Eval("PART_NO") %>'
                    Visible='<%# Eval("IMAGE_PATH") != DBNull.Value %>' />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>

        </div>
    </div>

    <!-- DataTable + Select2 -->
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlPartNo.ClientID %>").select2({
                placeholder: "Select Part (Optional)",
                allowClear: true
            });

            var table = $("#<%= gvFGQCReport.ClientID %>").DataTable({
                lengthChange: true,
                lengthMenu: [[10, 25, 50, -1], [10, 25, 50, "All"]],
                searching: true,
                ordering: true,
                paging: true,
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'FG_QC_Rejection_Report_' + new Date().toISOString().slice(0,10)
                    }
                ]
            });
        });
    </script>
</asp:Content>
