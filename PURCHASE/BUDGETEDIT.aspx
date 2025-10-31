<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BUDGETEDIT.aspx.cs" Inherits="IERP.PURCHASE.BUDGETEDIT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/print-js/1.6.0/print.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide();
            }, 2000);
        });
    </script>

    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text { animation: blink 1s infinite; }
        .required::after { content: "*"; color: red; margin-left: 2px; }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">Budget Amendment</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">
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
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="txtponumber" class="col-sm-5 col-form-label">Department</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddldepart" placeholder="Select" AutoPostBack="true" OnSelectedIndexChanged="ddldepart_SelectedIndexChanged" TabIndex="5">
                                       </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                          

                            <div class="col-lg-1">
                                <asp:Button ID="updateDate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="updateDate_Click" TabIndex="3" Visible ="false"/>
                            </div>
                        </div>
                        <br /><br />
                        <div class="row">
                            <div class="col-lg-5">
                                <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                        </div>
                        <br />
                        <!-- GridView to show PO details -->
                        <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="False"
                            HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DataKeyNames="FIN_YEAR,DEPARTMENT,DIVISION,BUDGET"
                            CssClass="table table-bordered">
                            <Columns>
                                <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="FIN_YEAR" HeaderText="FIN_YEAR" ItemStyle-HorizontalAlign="Center" ReadOnly="True" />
                                <asp:BoundField DataField="DEPARTMENT" HeaderText="DEPARTMENT" ItemStyle-HorizontalAlign="Center" ReadOnly="True" />
                                <asp:BoundField DataField="DIVISION" HeaderText="DIVISION" ItemStyle-HorizontalAlign="Center" ReadOnly="True" />
                                <asp:TemplateField HeaderText="AMENDMENT" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtBalance" runat="server" Text='0' CssClass="form-control" onkeypress="return validateInput(event)" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                          <asp:BoundField DataField="BUDGET" HeaderText="BUDGET" ItemStyle-HorizontalAlign="Center" ReadOnly="True" />                              
            
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>

    <!-- JavaScript for validation and DataTable -->
    <script>
        function validateInput(event) {
            var charCode = event.which ? event.which : event.keyCode;
            return (charCode >= 48 && charCode <= 57) || charCode == 46; // Allow numbers and decimal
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
