<%@ Page Title="FG Issue" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
         CodeBehind="FG_ISSUE.aspx.cs" Inherits="IERP.FG_ISSUE" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">

    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/print-js/1.6.0/print.min.js"></script>

    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text {
           color: red; 
        }
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
        }
        .MOT th {
            background: #005BAC;
            color: white;
            text-align: center;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
            font-weight: bold;
        }
        .ClearButton {
            background: #000;
            color: white;
            font-weight: bold;
        }
        .form-label {
            font-weight: 500;
        }
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 22px; font-weight: 700; color: #fff;">Scrap Issue (FG/RM)</span>
                    <li class="nav-item dropdown open" style="padding-left: 20px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" data-toggle="dropdown" aria-expanded="false">
                            Welcome <asp:Label ID="lbusername" runat="server" Style="color: #28a745; font-weight: bold;"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="User">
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
                            <!-- NEW: Inventory Type Dropdown (FG/RM) -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="ddlInventoryType" class="col-sm-5 col-form-label required form-label">Inventory Type</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlInventoryType" runat="server" CssClass="form-control" TabIndex="1" 
                                                          AutoPostBack="true" OnSelectedIndexChanged="ddlInventoryType_SelectedIndexChanged">
                                            <asp:ListItem Value="0">Select Type</asp:ListItem>
                                            <asp:ListItem Value="FG">Finished Goods (FG)</asp:ListItem>
                                            <asp:ListItem Value="RM">Raw Material (RM)</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <!-- Part No Dropdown (changes based on type) -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="ddlPartNo" class="col-sm-5 col-form-label required form-label">Part No</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlPartNo" runat="server" CssClass="form-control" TabIndex="2" 
                                                          AutoPostBack="true" OnSelectedIndexChanged="ddlPartNo_SelectedIndexChanged" Enabled="false">
                                            <asp:ListItem Value="0">Select Part No</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <!-- Available Qty -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="txtQty" class="col-sm-5 col-form-label required form-label">Available Qty</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" ReadOnly="true" TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- Issued Qty -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="txtIssuedQty" class="col-sm-5 col-form-label required form-label">Issued Qty</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtIssuedQty" runat="server" CssClass="form-control" TabIndex="4" 
                                                     onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- Reference No -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="txtReferenceNo" class="col-sm-5 col-form-label required form-label">Reference No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtReferenceNo" runat="server" CssClass="form-control" TabIndex="5"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- Remarks -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="txtRemarks" class="col-sm-5 col-form-label form-label">Remarks/Reason</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TabIndex="6"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <br />
                        <div class="row" style="text-align: center; display: flex; justify-content: center; gap: 20px;">
                            <asp:Button ID="btnAdd" runat="server" Text="Add to List" CssClass="btn SaveButton" TabIndex="7" OnClick="btnAdd_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear All" CssClass="btn ClearButton" TabIndex="8" OnClick="btnClear_Click" />
                        </div>

                        <br />
                        <div class="row" style="overflow-x: auto;">
                            <asp:GridView ID="gvIssue" runat="server" AutoGenerateColumns="False" CssClass="mydatagrid MOT table table-bordered" 
                                          HeaderStyle-CssClass="header" DataKeyNames="PART_NO" OnRowDeleting="gvIssue_RowDeleting" 
                                          Style="width: 90vw;">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="50px" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="INVENTORY_TYPE" HeaderText="Type" ReadOnly="True" />
                                    <asp:BoundField DataField="PART_NO" HeaderText="Part No" ReadOnly="True" />
                                    <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ReadOnly="True" />
                                    <asp:BoundField DataField="QTY" HeaderText="Available Qty" ReadOnly="True" DataFormatString="{0:N2}" />
                                    <asp:BoundField DataField="ISSUED_QTY" HeaderText="Issued Qty" ReadOnly="True" DataFormatString="{0:N2}" />
                                    <asp:BoundField DataField="REFERENCE_NO" HeaderText="Reference No" ReadOnly="True" />
                                    <asp:BoundField DataField="REMARKS" HeaderText="Remarks/Reason" ReadOnly="True" />
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CommandArgument='<%# Container.DataItemIndex %>' 
                                                            Style="color: red;" ToolTip="Remove">
                                                <i class="fa fa-trash" aria-hidden="true"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle Width="60px" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <br />
                        <div class="row" style="text-align: center;">
                            <asp:Button ID="btnSave" runat="server" Text="Save Issue" CssClass="btn SaveButton btn-lg" TabIndex="9" 
                                        OnClick="btnSave_Click" Visible="false" />
                        </div>

                        <br />
                        <div class="row">
                            <div class="col-lg-12 text-center">
                                <asp:Label ID="lbalert" runat="server" Style="font-size: 20px; font-weight: bold;color:red"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- History Grid -->
            <div class="col-lg-12">
                <div class="row">
                    <div class="col-md-12">
                        <div class="x_panel">
                            <div class="x_title">
                                <h4 style="font-weight: bold;">Issue History</h4>
                            </div>
                            <div class="x_content">
                                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" ClientIDMode="Static" CssClass="MOT table table-bordered"
                                              HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ISSUE_NO" HeaderText="Issue No" />
                                        <asp:BoundField DataField="ISSUE_TYPE" HeaderText="Type" />
                                        <asp:BoundField DataField="FG_PART_NO" HeaderText="Part No" />
                                        <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                                        <asp:BoundField DataField="ISSUED_QTY" HeaderText="Issued Qty" DataFormatString="{0:N2}" />
                                        <asp:BoundField DataField="REFERENCE_NO" HeaderText="Reference No" />
                                        <asp:BoundField DataField="REMARKS" HeaderText="Remarks/Reason" />
                                        <asp:BoundField DataField="USER_STAMP" HeaderText="Issued By" />
                                        <asp:TemplateField HeaderText="Timestamp">
                                            <ItemTemplate>
                                                <%# Eval("TIME_STAMP") != DBNull.Value ? Convert.ToDateTime(Eval("TIME_STAMP")).ToString("dd/MM/yyyy HH:mm:ss") : "" %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        $("#<%= ddlPartNo.ClientID %>").select2({});
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=GridDetail]").DataTable({
                bLengthChange: true,
                lengthMenu: [[10, 15, 25, -1], [10, 15, 25, "All"]],
                bFilter: true,
                bSort: true,
                bPaginate: true,
                order: [[0, "desc"]]
            });
        });
    </script>
</asp:Content>
