<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LINE_MASTER.aspx.cs" Inherits="IERP.Master.LINE_MASTER" %>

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
          var textContainer = $("#<%= lbalert.ClientID %>");

          setTimeout(function () {
              textContainer.removeClass("blinking-text");
              textContainer.hide(); // Hide the text after stopping blinking
              textContainer.text("");   // makes text blank
          }, 3000); // Stop blinking after 5 seconds
      });
  </script>
<script type="text/javascript">
    function openModal() {
        $('#myModal').modal('show');
    }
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
                <span style="font-size: 20px; text-align: center; font-weight: 600;">Line Master</span>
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
                    <div class="row" style="padding-bottom:10px;">
                        <div class="col-lg-6" style="gap:10px">
                            <div class="form-group row">
                                <label for="txtMachineName" class="col-sm-3 col-form-label required">Line Name</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtLineName" TabIndex="1" Style="text-transform: uppercase"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtModel" class="col-sm-3 col-form-label">Line Supervisor</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtSupervisor" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="form-group row">
                                <label for="txtMachineNo" class="col-sm-3 col-form-label">Number of Machines</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtNoOfMac" TabIndex="2" TextMode="Number"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtDescription" class="col-sm-3 col-form-label">Remarks</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtRemarks" TextMode="MultiLine" TabIndex="8"></asp:TextBox>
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
                            <asp:Button ID="Save" runat="server" Text="Save" TabIndex="9" CssClass="btn btn1 SaveButton" OnClick="Save_Click" />
                            <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="10" CssClass="btn btn1 ClearButton" UseSubmitBehavior="false" OnClick="Clear_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-lg-12">
            <div class="x_panel">
                <div class="row">

                </div>
                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT"
                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowDataBound="GridDetail_RowDataBound">
                                   <%--OnRowDataBound="GridDetail_RowDataBound"--%>
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="LINE_ID" HeaderText="LINE CODE" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="LINE_NAME" HeaderText="LINE NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="SUPERVISOR_NAME" HeaderText="SUPERVISOR" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="NO_OF_MACHINES" HeaderText="MACHINES" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="STATUS" HeaderText="STATUS" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="REMARKS" HeaderText="REMARKS" ItemStyle-HorizontalAlign="Center" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" OnCommand="edit_Command" CommandName="Ed" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue"><i class="fa fa-edit" aria-hidden="true"></i></asp:LinkButton>
                                <%--OnCommand="edit_Command" CommandName="Ed" CommandArgument='<%# Eval("ID") %>'--%>
                                <asp:LinkButton runat="server" OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red"><i class="fa fa-trash" aria-hidden="true" OnClientClick="return confirm('Are you sure you want to delete this Machine?');"></i></asp:LinkButton>
                                <%--OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>'--%>
                                <%--OnClientClick="return confirm('Are you sure you want to delete this Machine?');"--%>  
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <asp:Button ID="btnExport" runat="server" Text="Export"
                    OnClick="btnExport_Click"
                    Style="display:none;" />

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

        addUploadButton();
    }

    function exportExcel() {
        document.getElementById('<%= btnExport.ClientID %>').click();
    }

    <%--document.getElementById('<%= fileUploadExcel.ClientID %>')
    .addEventListener("change", function () {

        if (this.files.length > 0) {
            document.getElementById('<%= btnUploadExcel.ClientID %>').click();
        }

    });--%>

    $(document).ready(function () {
        initDataTable();
    });
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        initDataTable();
    });

    function addUploadButton() {

        if ($("#uploadBtn").length === 0) {

            $(".dataTables_filter").prepend(`
            <button type="button" id="uploadBtn"
                    onclick="exportExcel()" 
                    class="btn btn-success"
                    style="margin-right:10px;">
                Export Excel
            </button>
        `);
        }
    }
</script>

</asp:Content>
