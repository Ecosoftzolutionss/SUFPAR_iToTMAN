<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MACHINE_LIST_ADDITION.aspx.cs" Inherits="IERP.Master.MACHINE_LIST_ADDITION" %>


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
                <span style="font-size: 20px; text-align: center; font-weight: 600;">Machine List Addition</span>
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
                                <label for="txtMachineName" class="col-sm-3 col-form-label required">Machine No</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtMachineNo" TabIndex="1" Style="text-transform: uppercase"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="ddlMachineType" class="col-sm-3 col-form-label required">Machine Type</label>
                                <div class="col-sm-8">
                                    <asp:DropDownList runat="server" class="form-control" ID="ddlMachineType" TabIndex="4">
                                        <asp:ListItem Text="Select" Value="" />
                                        <asp:ListItem Text="Auto" Value="Auto" />
                                        <asp:ListItem Text="Manual" Value="Manual" />
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtMachineID" class="col-sm-3 col-form-label required">Department</label>
                                <div class="col-sm-8">
                                    <asp:DropDownList runat="server" class="form-control" ID="dllDepartment" TabIndex="4">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="form-group row">
                                <label for="txtMachineNo" class="col-sm-3 col-form-label required">Machine Name</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtMachineName" TabIndex="2"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtModel" class="col-sm-3 col-form-label">Model</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtModel" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtManufacturer" class="col-sm-3 col-form-label">Supplier Name</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtSupplierName" TabIndex="7"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-6" style="gap:10px">
                            <div class="form-group row">
                                <label for="txtManufacturer" class="col-sm-3 col-form-label required">Date of Purchase</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtPurDate" TabIndex="7" TextMode="Date"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtMfgDate" class="col-sm-3 col-form-label">Mfg Year</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtMfgYear" TabIndex="6" TextMode="Date"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-6" style="gap:10px">
                            <div class="form-group row">
                                <label for="txtDescription" class="col-sm-3 col-form-label required">Rate of Purchase</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtPurRate" TabIndex="8"></asp:TextBox>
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
                            <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="10" CssClass="btn btn1 ClearButton" OnClick="Clear_Click" UseSubmitBehavior="false" />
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
                        <asp:BoundField DataField="MACHINE_ID" HeaderText="MACHINE ID" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="MACHINE_NO" HeaderText="MACHINE NO" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="MACHINE_TYPE" HeaderText="MACHINE TYPE" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="MACHINE_NAME" HeaderText="MACHINE NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="MACHINE_MANUFACTURER" HeaderText="SUPPLIER NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="DESCRIPTION" HeaderText="DEPARTMENT" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="ATTRIBUTE1" HeaderText="DATE" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="ATTRIBUTE2" HeaderText="RATE" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="MACHINE_MFG_DATE" HeaderText="MGF" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" OnCommand="edit_Command" CommandName="Ed" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue"><i class="fa fa-edit" aria-hidden="true"></i></asp:LinkButton>
                                <%--OnCommand="edit_Command" CommandName="Ed" CommandArgument='<%# Eval("ID") %>'--%>
                                <asp:LinkButton runat="server" OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Machine?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                                <%--OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>'--%>
                                <%--OnClientClick="return confirm('Are you sure you want to delete this Machine?');"--%>  
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <%--<asp:FileUpload ID="fileUploadExcel" runat="server" Style="display:none;" />

                <asp:Button ID="btnUploadExcel" runat="server"
                    OnClick="btnUploadExcel_Click"
                    Style="display:none;" />--%>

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
            bPaginate: true,
            //dom: '<"top"l f<"upload-area">>rt<"bottom"ip>'
        });

        //$(".upload-area").html(`
        //    <button type="button" onclick="triggerFileUpload()"
        //            class="btn btn-success">
        //        Upload Excel
        //    </button>
        //`);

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
