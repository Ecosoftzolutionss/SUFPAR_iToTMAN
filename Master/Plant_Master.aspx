<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Plant_Master.aspx.cs" Inherits="IERP.Master.Plant_Master" %>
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
    width: auto;
}
.ClearButton{
            background:#000;
    color:white;
}
.listbox-wrapper {
    position: relative;
}

.listbox-wrapper::after {
    content: "▼";
    position: absolute;
    right: 10px;
    top: 10px;
    pointer-events: none;
    font-size: 12px;
    color: #555;
}
</style>
<div class="top_nav">
    <div class="nav_menu">
        <div class="nav toggle">
            <a id="menu_toggle"><i class="fa fa-bars"></i></a>
        </div>
        <nav class="nav navbar-nav">
            <ul class=" navbar-right" style="text-align: center">
                <span style="font-size: 20px; text-align: center; font-weight: 600;">Plant Master</span>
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
                <div class="x_content" id="inputfields" runat="server">
                    <div class="row" style="padding-bottom:10px;">
                        <div class="col-lg-3" style="gap:10px">
                            <div class="form-group row">
                                <label for="txtPlantName" class="col-sm-4 col-form-label required">Plant Name</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtPlantName" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtVillage" class="col-sm-4 col-form-label required">Village</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtVillage" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtGstNo" class="col-sm-4 col-form-label required">GST No</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtGstNo" TabIndex="5" onkeypress="return allowAlphaNumeric(event);" oninput="this.value=this.value.toUpperCase();"></asp:TextBox>
                                </div>
                            </div>
                             <div class="form-group row">
                                 <label for="txtDivision" class="col-sm-4 col-form-label required">Division</label>
                                 <div class="col-sm-8">
                                     <asp:TextBox runat="server" class="form-control" ID="txtDivision" TabIndex="5"></asp:TextBox>
                                 </div>
                             </div>
                        </div>

                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="txtFlatNo" class="col-sm-4 col-form-label required">Flat / Survey No</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtFlatNo" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                             <div class="form-group row">
                                <label for="txtDistrict" class="col-sm-4 col-form-label required">District</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtDistrict" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtPanNo" class="col-sm-4 col-form-label required">PAN No</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtPanNo" TabIndex="5" onkeypress="return allowAlphaNumeric(event);" oninput="this.value=this.value.toUpperCase();"></asp:TextBox>
                                </div>
                            </div>
                             <div class="form-group row">
                                 <label for="txtCommissionerate" class="col-sm-4 col-form-label required">Commissionerate</label>
                                 <div class="col-sm-8">
                                     <asp:TextBox runat="server" class="form-control" ID="txtCommissionerate" TabIndex="5"></asp:TextBox>
                                 </div>
                             </div>
                        </div>

                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="txtStreet" class="col-sm-4 col-form-label required">Street</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtStreet" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label class="col-sm-4 col-form-label required">State</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtState" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtCinNo" class="col-sm-4 col-form-label required">CIN No</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtCinNo" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="txtLandmark" class="col-sm-4 col-form-label required">Landmark</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtLandmark" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label class="col-sm-4 col-form-label required">Pin Code</label>
                                <div class="col-sm-8">
                                   <asp:TextBox runat="server" class="form-control" ID="txtPinCode" TabIndex="5" oninput="this.value = this.value.replace(/[^0-9]/g, '');"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="txtRange" class="col-sm-4 col-form-label required">Range</label>
                                <div class="col-sm-8">
                                    <asp:TextBox runat="server" class="form-control" ID="txtRange" TabIndex="5"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-5" style="text-align:center">
                            <asp:Label runat="server" ID="lbalert1" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                        <div class="col-md-6">
                            <asp:HiddenField ID="hfRecordID" runat="server" />
                            <asp:HiddenField ID="hfDraftStatus" runat="server" />
                            <asp:Button ID="Save" runat="server" Text="Save" TabIndex="9" CssClass="btn btn1 SaveButton" OnClick="Save_Click" />
                            <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="10" CssClass="btn btn1 ClearButton" UseSubmitBehavior="false" OnClick="Clear_Click" />
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-5" style="text-align:center">
                        <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="col-lg-12">
            <div class="x_panel">
                <div class="row">

                </div>
                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT"
                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                   <%--OnRowDataBound="GridDetail_RowDataBound"--%>
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PLANT_NAME" HeaderText="PLANT NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="ADDRESS" HeaderText="ADDRESS" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="GST_NO" HeaderText="GST NO" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PAN_NO" HeaderText="PAN NO" ItemStyle-HorizontalAlign="Center" />
                        <%--<asp:BoundField DataField="FROM_DATE" HeaderText="FROM DATE" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="TO_DATE" HeaderText="TO DATE" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="STATUS" HeaderText="STATUS" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="REMARKS" HeaderText="REMARKS" ItemStyle-HorizontalAlign="Center" />--%>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" OnCommand="edit_Command" CommandName="Ed" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue"><i class="fa fa-edit" aria-hidden="true"></i></asp:LinkButton>
                                <asp:LinkButton runat="server" OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Machine?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <%--<asp:Button ID="btnExport" runat="server" Text="Export"
                        OnClick="btnExport_Click"
                        Style="display:none;" />--%>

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
        });

        addUploadButton();
    }

    function allowAlphaNumeric(evt) {
        var charCode = evt.which || evt.keyCode;
        var charStr = String.fromCharCode(charCode);

        // Allow Backspace, Delete, Tab, Arrow keys
        if (charCode == 8 || charCode == 9 || charCode == 46 ||
            charCode == 37 || charCode == 38 || charCode == 39 || charCode == 40) {
            return true;
        }

        // Allow only A-Z, a-z, 0-9
        return /^[a-zA-Z0-9]$/.test(charStr);
    }

    <%--function exportExcel() {
        document.getElementById('<%= btnExport.ClientID %>').click();
    }--%>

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

    //function addUploadButton() {

    //    if ($("#uploadBtn").length === 0) {

    //        $(".dataTables_filter").prepend(`
    //        <button type="button" id="uploadBtn"
    //                onclick="exportExcel()"
    //                class="btn btn-success"
    //                style="margin-right:10px;">
    //            Upload Excel
    //        </button>
    //    `);
    //    }
    //} 
</script>

    <script>    
        <%--$("#<%= ddlLineName.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
        $("#<%= ddlMacName.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
        $("#<%= ddlSpareList.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });--%>
    </script>

</asp:Content>
