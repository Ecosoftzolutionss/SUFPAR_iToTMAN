<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRODUCTION_CHILD_REPORT.aspx.cs" Inherits="IERP.PRODUCTION_CHILD_REPORT" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide();
            }, 5000);
        });
    </script>
    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text {
            animation: blink 1s infinite;
        }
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
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PRODUCTION STOCK REPORT</span>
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
                        <div class="row">
                            <div class="col-lg-4">
<div class="form-group row">
    <label for="Description" class="col-sm-4 col-form-label">Part No/Name</label>
    <div class="col-sm-7">
        <asp:DropDownList runat="server" ID="ddlPartNoName" CssClass="form-control" Placeholder="Select" TabIndex="5">
        </asp:DropDownList>
    </div>
</div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn SaveButton btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="PART_ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PART_ID" HeaderText="Part Number" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="PARTNAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="WORK_ORDER_QTY" HeaderText="WO Qty" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="AVAILABLE_QTY" HeaderText="Remaining Qty" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="ISSUED_QTY" HeaderText="Production Qty" ItemStyle-HorizontalAlign="Center" />
<%--        <asp:BoundField DataField="USAGE_QTY" HeaderText="Usage Qty" ItemStyle-HorizontalAlign="Center" />--%>
        <asp:BoundField DataField="REJECTED_QTY" HeaderText="Rejected Qty" ItemStyle-HorizontalAlign="Center" />
                                  <asp:BoundField DataField="ProductionAvailableQty" HeaderText="Production Avialble Qty" ItemStyle-HorizontalAlign="Center" />

                                    <asp:BoundField DataField="ChildPartNo" HeaderText="Child Part No" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="ChildPartName" HeaderText="Child Part Name" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="ChildIssuedQty" HeaderText="Child Issued Qty" ItemStyle-HorizontalAlign="Center" />
                              <asp:BoundField DataField="ProductionchkdAvailableQty" HeaderText="Production AvailbleQty" ItemStyle-HorizontalAlign="Center" />
    </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2();
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Stock Report'
                    }
                ]
            });
        });
    </script>
</asp:Content>

