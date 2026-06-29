<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DEPARTMENT_MASTER.aspx.cs" Inherits="IERP.DEPARTMENT_MASTER" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">


    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>
<script type="text/javascript">
    $(document).ready(function () {
        setTimeout(function () {
            $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
        }, 5000); // Stop blinking after 5 seconds
    });
</script>
<script type="text/javascript">
    function openModal() {
        $('#myModal').modal('show');
    }
</script>
<script type="text/javascript">
    function openModal2() {
        $('#myModal3').modal('show');
    }
</script>
<script type="text/javascript">
    function openModal3() {
        $('#myModal1').modal('show');
    }
</script>
<script type="text/javascript">
    $(document).ready(function () {
        var textContainer = $("#<%= lbalert.ClientID %>");
        setTimeout(function () {
            textContainer.removeClass("blinking-text");
            textContainer.hide(); // Hide the text after stopping blinking
        }, 3000); // Stop blinking after 5 seconds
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
    .MOT th{
    background:#005BAC;
    color:white;
}
.SaveButton{
        background:#005BAC;
    color:white;
}
.ClearButton{
            background:#000;
    color:white;
}
</style>
<div class="top_nav">
    <div class="nav_menu">
        <div class="nav toggle">
            <a id="menu_toggle"><i class="fa fa-bars"></i></a>
        </div>
        <nav class="nav navbar-nav">
            <ul class=" navbar-right" style="text-align: center">
                <span style="font-size: 20px; text-align: center; font-weight: 600;">DEPARTMENT MASTER</span>
                <li class="nav-item dropdown open" style="padding-left: 15px;">
                    <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
                        <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
                                      <img src="<%= ResolveUrl("img/user.png") %>" alt="">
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
                    <div class="row" style="padding-bottom:10px;">
    <!-- Department Name -->
    <div class="col-lg-6" style="gap:10px">
        <div class="form-group row">
            <label for="txtdeptname" class="col-sm-3 col-form-label required">DEPARTMENT NAME</label>
            <div class="col-sm-8">
                <asp:TextBox runat="server" class="form-control" ID="txtdeptname" TabIndex="1" Style="text-transform: uppercase"></asp:TextBox>
            </div>
        </div>
    </div>

    <!-- Description -->
    <div class="col-lg-6">
        <div class="form-group row">
            <label for="txtdescription" class="col-sm-3 col-form-label required">DIVISION</label>
            <div class="col-sm-8">
                <asp:TextBox runat="server" class="form-control" ID="txtdescription" TabIndex="2"></asp:TextBox>
            </div>
        </div>
    </div>
</div>

                    <div class="row">
                        <div class="col-md-5" style="text-align:center">
                            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                        <div class="col-md-6">
                            <asp:HiddenField ID="hfRecordID" runat="server" />
                            <asp:Button ID="Save" runat="server" Text="Save" TabIndex="3" CssClass="btn btn1 SaveButton" OnClick="Save_Click" />
                            <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="4" CssClass="btn btn1 ClearButton" OnClick="Clear_Click" UseSubmitBehavior="false" />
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
                        <asp:BoundField DataField="DEPT_NAME" HeaderText="DEPARTMENT NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="DESCRIPTION" HeaderText="DESCRIPTION" ItemStyle-HorizontalAlign="Center" />
                        <asp:TemplateField HeaderText="ACTION">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Department?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</div>
<div class="modal fade" id="viewModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">View Details</h4>
                <button type="button" class="close" data-dismiss="modal">&times;</button>
            </div>
            <div class="modal-body">
                <div class="row">
                    <br />
                    <div class="col-lg-6">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-5 col-form-label">DEPARTMENT NAME</label>
                            <div class="col-sm-7">
                                <asp:Label runat="server" ID="lbdeptname" ReadOnly="true" class="form-control"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group row">
                            <label for="Description" class="col-sm-5 col-form-label">DESCRIPTION</label>
                            <div class="col-sm-7">
                                <asp:Label runat="server" ID="lbdescription" class="form-control"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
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
        initDataTable();
    });

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        initDataTable();
    });


</script>
<script type="text/javascript">
    function showModal() {
        $('#viewModal').modal('show');
    }
    function hideModal() {
        $('#viewModal').modal('hide');
    }
</script>
</asp:Content>
