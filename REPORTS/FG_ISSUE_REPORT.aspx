<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FG_ISSUE_REPORT.aspx.cs" Inherits="IERP.FG_ISSUE_REPORT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" crossorigin="anonymous">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>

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

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">SCRAP ISSUE REPORT</span>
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
                            <br />
                            <%-- Part No/Name Dropdown --%>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Part No/Name</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" TabIndex="1">
                                            <asp:ListItem Text="Select Part" Value="" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <%-- From Date --%>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" TabIndex="2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <%-- To Date --%>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" TabIndex="3"></asp:TextBox>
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
                                <asp:Button ID="btnSearch" runat="server" Text="Search" TabIndex="4" CssClass="btn SaveButton btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear" TabIndex="5" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <%-- Grid --%>
            <div class="col-lg-12">
                <div class="x_panel">
                   <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="FG_PART_NO"
    CssClass="mydatagrid MOT" HeaderStyle-CssClass="header"
    HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
    <Columns>

        <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Container.DataItemIndex + 1 %>' CssClass="form-label"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Issue No" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("ISSUE_NO") != null ? Eval("ISSUE_NO") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Issue Type" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("ISSUE_TYPE") != null ? Eval("ISSUE_TYPE") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Part Number" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("FG_PART_NO") != null ? Eval("FG_PART_NO") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Part Name" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("PARTNAME") != null ? Eval("PARTNAME") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="UOM" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("UOM") != null ? Eval("UOM") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Issued Qty" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("ISSUED_QTY") != null ? Eval("ISSUED_QTY") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Reference No" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("REFERENCE_NO") != null ? Eval("REFERENCE_NO") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Remarks/Reason" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("REMARKS") != null ? Eval("REMARKS") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("STATUS") != null ? Eval("STATUS") : "" %>'
                    ForeColor='<%# Eval("STATUS") != null && Eval("STATUS").ToString() == "APPROVED" 
                                ? System.Drawing.Color.Green 
                                : Eval("STATUS") != null && Eval("STATUS").ToString() == "PENDING" 
                                ? System.Drawing.Color.OrangeRed 
                                : System.Drawing.Color.Black %>'
                    Font-Bold="true">
                </asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Approved By" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("APPROVED_BY") != null ? Eval("APPROVED_BY") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Approved Time" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <%# Eval("APPROVED_TIME") != DBNull.Value && Eval("APPROVED_TIME") != null
                    ? Convert.ToDateTime(Eval("APPROVED_TIME")).ToString("dd/MM/yyyy HH:mm:ss")
                    : "" %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="User Name" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval("USER_STAMP") != null ? Eval("USER_STAMP") : "" %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Timestamp" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <%# Eval("TIME_STAMP") != DBNull.Value
                    ? Convert.ToDateTime(Eval("TIME_STAMP")).ToString("dd/MM/yyyy HH:mm:ss")
                    : "" %>
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>
                </div>
            </div>

        </div>
    </div>

    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2({
            placeholder: "Select a part no/name",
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
                        title: 'FG Issue Report'
                    }
                ]
            });
        });
    </script>

</asp:Content>