<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="STORE_MASTER.aspx.cs" Inherits="IERP.STORE_MASTER" %>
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
            }, 3000);
            $("#<%= ddlRackType.ClientID %>").select2();
        });
    </script>

<script src="https://code.jquery.com/jquery-3.5.1.min.js"></script>
<script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>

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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">STORE MASTER</span>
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
                        <div class="row" style="padding-bottom: 10px;">
                            <!-- Store Name -->
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="txtStoreName" class="col-sm-3 col-form-label required">STORE NAME</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtStoreName" TabIndex="1" Style="text-transform: uppercase"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <!-- Rack No -->
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="txtRackNo" class="col-sm-3 col-form-label required">RACK NAME</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control" ID="txtRackNo" TabIndex="2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <!-- Rack Type -->
<div class="col-lg-6">
    <div class="form-group row">
        <label for="ddlRackType" class="col-sm-3 col-form-label required">RACK TYPE</label>
        <div class="col-sm-8">
            <asp:DropDownList runat="server" class="form-control" ID="ddlRackType" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="ddlRackType_SelectedIndexChanged">
                   <asp:ListItem Text="-- Please Select Rack Type --" Value="" Selected="True" />
                <asp:ListItem Text="Static" Value="STATIC"></asp:ListItem>
                <asp:ListItem Text="Dynamic" Value="DYNAMIC"></asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>
</div>
<!-- Rows -->
<div class="col-lg-6" id="rowsContainer" runat="server">
    <div class="form-group row">
        <label for="txtRows" class="col-sm-3 col-form-label required">ROWS</label>
        <div class="col-sm-8">
            <asp:TextBox runat="server" class="form-control" ID="txtRows" TabIndex="4" TextMode="Number"></asp:TextBox>
        </div>
    </div>
</div>
<!-- Partitions -->
<div class="col-lg-6" id="partitionsContainer" runat="server">
    <div class="form-group row">
        <label for="txtPartitions" class="col-sm-3 col-form-label required">PARTITIONS</label>
        <div class="col-sm-8">
            <asp:TextBox runat="server" class="form-control" ID="txtPartitions" TabIndex="5" TextMode="Number"></asp:TextBox>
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
                                <asp:Button ID="Save" runat="server" Text="Save" TabIndex="6" CssClass="btn btn1 SaveButton" OnClick="Save_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="7" CssClass="btn btn1 ClearButton" OnClick="Clear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="STORE_NAME" HeaderText="STORE NAME" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RACK_NO" HeaderText="RACK NAME" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RACK_TYPE" HeaderText="RACK TYPE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="ROWS" HeaderText="ROWS" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PARTITIONS" HeaderText="PARTITIONS" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                                       <asp:LinkButton runat="server" OnCommand="Edit_Command" CommandName="CustomEdit" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue"><i class="fa fa-edit" aria-hidden="true"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" OnCommand="Delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Store?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" OnCommand="Print_Command" CommandName="Print" CommandArgument='<%# Eval("ID") %>' ToolTip="Print" Style="padding: 10px; color: green"><i class="fa fa-print" aria-hidden="true"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!-- Bootstrap Modal -->
<!-- Bootstrap Modal -->
<div class="modal fade" id="pdfModal" tabindex="-1" role="dialog" aria-labelledby="pdfModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-xl" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="pdfModalLabel">PDF Preview</h5>
        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span>&times;</span>
        </button>
      </div>
      <div class="modal-body" style="height: 80vh;">
        <iframe src="" width="100%" height="100%" frameborder="0"></iframe>
      </div>
      <div class="modal-footer">
        <a id="downloadBtn" href="#" class="btn btn-success" download>Download PDF</a>
        <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>


        </div>
    </div>
   <script type="text/javascript">
       function initDataTable() {
           if ($.fn.DataTable.isDataTable("[id*=GridDetail]")) {
               $("[id*=GridDetail]").DataTable().clear().destroy();
           }
           $("[id*=GridDetail]").DataTable({
               bLengthChange: true,
               lengthMenu: [[10, 15, -1], [10, 15, "All"]],
               bFilter: true,
               bSort: true,
               bPaginate: true
           });
       }

       $(document).ready(function () {
           var textContainer = $("#<%= lbalert.ClientID %>");
        setTimeout(function () {
            textContainer.removeClass("blinking-text");
            textContainer.hide();
        }, 3000);
        $("#<%= ddlRackType.ClientID %>").select2();
        initDataTable();
    });

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        $("#<%= ddlRackType.ClientID %>").select2(); // Reinitialize Select2 after postback
        initDataTable(); // Reinitialize DataTable after postback
    });
   </script>


</asp:Content>