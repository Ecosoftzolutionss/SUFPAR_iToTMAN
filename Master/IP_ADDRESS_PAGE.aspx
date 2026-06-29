<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="IP_ADDRESS_PAGE.aspx.cs" Inherits="IERP.IP_ADDRESS_PAGE" %>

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
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; font-weight: 600;">IP ADDRESS MASTER</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown">
                            Welcome <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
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
                        <div class="row" style="padding-bottom: 10px;">
                            <!-- IP Address Input -->
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="txtipaddress" class="col-sm-3 col-form-label required">IP ADDRESS</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" ID="txtipaddress" CssClass="form-control" TabIndex="1" placeholder="Enter IP Address"></asp:TextBox>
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
                                <asp:Button ID="Save" runat="server" Text="Save" TabIndex="2" CssClass="btn btn1 SaveButton" OnClick="Save_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="3" CssClass="btn btn1 ClearButton" OnClick="Clear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- GridView -->
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT table table-striped"
                        OnRowCommand="GridDetail_RowCommand" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="IPADDRESS" HeaderText="IP ADDRESS" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TIMESTAMP" HeaderText="TIMESTAMP" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:dd-MM-yyyy HH:mm:ss}" />
                            <asp:BoundField DataField="USERSMA" HeaderText="USERNAME" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="ACTION" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="DeleteRecord" CommandArgument='<%# Eval("ID") %>'
                                        ToolTip="Delete" Style="color: red; padding: 10px;"
                                        OnClientClick="return confirm('Are you sure you want to delete this IP Address?');">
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

   <script type="text/javascript">
       $(function () {
           $("[id*=GridDetail]").DataTable(
               {
                   bLengthChange: true,
                   lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                   bFilter: true,
                   bSort: true,
                   bPaginate: true
               });
       });
   </script>
</asp:Content>