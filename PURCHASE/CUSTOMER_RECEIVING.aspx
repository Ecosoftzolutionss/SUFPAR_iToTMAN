<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CUSTOMER_RECEIVING.aspx.cs" Inherits="IERP.CUSTOMER_RECEIVING" %>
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
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            overflow: auto;
            margin-left: 34px;
            background-color: rgba(0, 0, 0, 0.6);
        }
        .modal-content {
            background-color: #fff;
            margin: 5% auto;
            padding: 20px;
            border-radius: 5px;
            width: 95%;
            max-height: 90vh;
            overflow-y: auto;
            position: relative;
        }
        .modal .close {
            position: absolute;
            top: 10px;
            right: 15px;
            font-size: 28px;
            font-weight: bold;
            color: #333;
            cursor: pointer;
        }
        .modal .close:hover {
            color: red;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">CUSTOMER RECEIVING</span>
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
            <br />
            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
            <br />
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="DC_NO" HeaderText="DC No" />
                            <asp:BoundField DataField="DC_DATE" HeaderText="DC Date/Time" DataFormatString="{0:dd-MM-yyyy HH:mm}" />
                            <asp:BoundField DataField="COMPANY_ID" HeaderText="Company ID" />
                            <asp:BoundField DataField="COMPANY_NAME" HeaderText="Company Name" />
                            <asp:BoundField DataField="DC_TYPE" HeaderText="DC Type" />
                            <asp:BoundField DataField="TAX_TYPE" HeaderText="Tax Type" />
                            <asp:BoundField DataField="FG_NO" HeaderText="Sub-Assembly Part No" />
                            <asp:BoundField DataField="PONO" HeaderText="PO No" />
                            <asp:TemplateField HeaderText="Action" SortExpression="">
                                <ItemTemplate>
                                    <div style="text-align: center;">
                                        <asp:LinkButton
                                            runat="server"
                                            Text="View"
                                            OnCommand="View_Command"
                                            CommandName="View"
                                            CssClass="btn SaveButton btn1"
                                            CommandArgument='<%# Eval("DC_NO") + "|" + Eval("COMPANY_ID") + "|" + Eval("DC_TYPE") + "|" + Eval("FG_NO") + "|" + Eval("PONO") %>'
                                            ToolTip="View">
                                        </asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Popup -->
    <div id="viewModal" class="modal">
        <div class="modal-content">
            <span class="close" onclick="hideModal()">&times;</span>
            <div class="row">
                <div class="col-lg-3">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">DC No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtdcno" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Company ID</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtcompanyid" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">DC Type</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtdctype" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">Sub-Assembly Part No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtfgno" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-3 col-form-label required">PO No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" ReadOnly="true" CssClass="form-control" ID="txtpono" TabIndex="4"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row" style="text-align: center">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <div class="col-lg-1"></div>
                        <div class="col-lg-12">
                            <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT" Style="min-width: 90vw">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# Container.DataItemIndex + 1 %>' CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                                    <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                                    <asp:BoundField DataField="QTY" HeaderText="Quantity" />
                                    <asp:BoundField DataField="BAL_QTY" HeaderText="Balance Quantity" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-lg-1"></div>
                    </div>
                    <div style="text-align: center; margin-top: 10px;">
                        <asp:Button runat="server" Text="Receive" ID="btnReceive" CssClass="btn SaveButton btn1" TabIndex="13" OnClick="btnReceive_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=GridDetail]").DataTable({
                bLengthChange: true,
                lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                bFilter: true,
                bSort: true,
                bPaginate: true
            });
        });
    </script>
</asp:Content>