<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HSN_CODE_MASTER.aspx.cs" Inherits="IERP.HSN_CODE_MASTER" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">

    <script type="text/javascript">
        // Only numbers + max 8 digits
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) return false;
            if (evt.target.value.length >= 8) return false;
            return true;
        }

        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text").fadeOut();
            }, 5000);

            // Clean input
            $("#<%= txtHsnCode.ClientID %>").on('input', function () {
                this.value = this.value.replace(/\D/g, '').substring(0, 8);
            });
        });

        function showViewModal() {
            $('#viewModal').modal('show');
        }
    </script>

    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text { animation: blink 1s infinite; }
        .MOT th { background:#005BAC; color:white; }
        .SaveButton { background:#005BAC; color:white; }
        .ClearButton { background:#000; color:white; }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle"><a id="menu_toggle"><i class="fa fa-bars"></i></a></div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; font-weight: 600;">HSN CODE MASTER</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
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
                        <div class="row"><br /></div>
                        <div class="row">
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label required">HSN CODE</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" ID="txtHsnCode" CssClass="form-control" TabIndex="1" 
                                                     MaxLength="8" placeholder="Exactly 8 digits"
                                                     onkeypress="return isNumberKey(event)" Style="text-transform:uppercase"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revHsn" runat="server" 
                                            ControlToValidate="txtHsnCode" ValidationExpression="^\d{8}$"
                                            ErrorMessage="HSN Code must be exactly 8 digits!" ForeColor="Red" Display="Dynamic">
                                        </asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-3" style="text-align:right; padding-top:25px;">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="btnSave" runat="server" Text="Save" TabIndex="3" CssClass="btn SaveButton" OnClick="btnSave_Click" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear" TabIndex="4" CssClass="btn ClearButton" OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-12 text-center">
                                <asp:Label runat="server" ID="lbalert" Font-Size="20px" CssClass="blinking-text"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" 
                                  CssClass="mydatagrid MOT" OnRowDataBound="GridDetail_RowDataBound"
                                  HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="HSN_CODE" HeaderText="HSN CODE" />
           
                            <asp:BoundField DataField="USER_STAMP" HeaderText="USER" />
                            <asp:BoundField DataField="TIME_STAMP" HeaderText="TIME STAMP" DataFormatString="{0:dd-MM-yyyy HH:mm}" />

                            <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="view" OnCommand="view_Command" 
                                                    CommandArgument='<%# Eval("ID") %>' ToolTip="View" Style="padding:10px; color:blue">
                                        <i class="fa fa-eye"></i>
                                    </asp:LinkButton>

                                    <!-- FIXED: CommandName changed to avoid RowEditing error -->
                                    <asp:LinkButton runat="server" CommandName="MyEditCommand" OnCommand="edit_Command" 
                                                    CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding:10px; color:blue">
                                        <i class="fa fa-pencil"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton runat="server" CommandName="Delete" OnCommand="delete_Command" 
                                                    CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding:10px; color:red"
                                                    OnClientClick="return confirm('Are you sure you want to delete this HSN Code?');">
                                        <i class="fa fa-trash"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <!-- View Modal – Description Removed -->
    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">View HSN Code Details</h4>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-lg-12">
                            <label>HSN CODE</label>
                            <asp:Label runat="server" ID="lblViewHsn" CssClass="form-control" ReadOnly="true" Font-Bold="true" Font-Size="Large"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(function () {
            $("[id*=GridDetail]").DataTable({
                bLengthChange: true,
                lengthMenu: [[10, 25, 50, -1], [10, 25, 50, "All"]],
                bFilter: true,
                bSort: true,
                bPaginate: true
            });
        });
    </script>
</asp:Content>