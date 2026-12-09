<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRODUCTION_ENTRY_DAYWISE.aspx.cs" Inherits="IERP.PRODUCTION.PRODUCTION_ENTRY_DAYWISE" %>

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
    width: auto;
}
.ClearButton{
            background:#000;
    color:white;
}
/* 👈 CHANGED: switched from Bootstrap row/col (flex) to CSS Grid.
   With Bootstrap's flex row, removing/hiding one column can still
   cause the remaining columns to visually repack/shift (as seen -
   Machine jumping far right with a big gap). CSS Grid with a fixed
   6-column template guarantees every field always sits in its own
   named cell, no matter what happens to the others. */
.entry-form-grid {
    display: grid;
    grid-template-columns: repeat(6, 1fr);
    column-gap: 20px;
    row-gap: 15px;
    padding-bottom: 15px;
}
.field-slot {
    min-width: 0; /* prevents grid blowout with long dropdown text */
}
.field-slot label {
    font-weight: 600;
    display: block;
    margin-bottom: 4px;
}
/* 👈 NEW: used instead of server-side Visible=false for pnlLine/pnlMachine
   so the grid cell keeps its reserved space (no reflow of other fields) */
.hidden-slot {
    visibility: hidden;
}
/* Remarks spans 2 cells on row 2 */
.span-2 {
    grid-column: span 2;
}
</style>
<div class="top_nav">
    <div class="nav_menu">
        <div class="nav toggle">
            <a id="menu_toggle"><i class="fa fa-bars"></i></a>
        </div>
        <nav class="nav navbar-nav">
            <ul class=" navbar-right" style="text-align: center">
                <span style="font-size: 20px; text-align: center; font-weight: 600;">Production Entry Daywise</span>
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
                    <%-- 👈 CHANGED: CSS Grid (not Bootstrap row/col) - 6 fixed columns.
                         ROW 1 = cells 1-6, ROW 2 = cells 7-12.
                         Line (cell 5) and Machine (cell 6) ALWAYS occupy the same grid
                         cell. Hiding one only makes it invisible (visibility:hidden) -
                         it never leaves the grid, so nothing else can shift or repack. --%>
                    <div class="entry-form-grid">
                        <!-- Cell 1 -->
                        <div class="field-slot">
                            <label for="txtDate" class="required">Date</label>
                            <asp:TextBox runat="server" class="form-control" ID="txtDate" TabIndex="1" TextMode="Date"></asp:TextBox>
                        </div>
                        <!-- Cell 2 -->
                        <div class="field-slot">
                            <label for="ddlPartNameNo" class="required">Part Name/No</label>
                            <asp:DropDownList runat="server" class="form-control" ID="ddlPartNameNo" TabIndex="4"></asp:DropDownList>
                        </div>
                        <!-- Cell 3 -->
                        <div class="field-slot">
                            <label for="ddlDept" class="required">Department</label>
                            <asp:DropDownList runat="server" class="form-control" ID="ddlDept" TabIndex="4" AutoPostBack="true" OnSelectedIndexChanged="ddlDept_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <!-- Cell 4 -->
                        <div class="field-slot">
                            <label for="txtProdQty" class="required">Production Quantity</label>
                            <asp:TextBox runat="server" class="form-control" ID="txtProdQty" TabIndex="7" TextMode="Number"></asp:TextBox>
                        </div>
                        <!-- Cell 5 - Line (fixed cell, visibility toggled via CSS, never removed) -->
                        <asp:Panel ID="pnlLine" runat="server" CssClass="field-slot">
                            <label for="ddlLine">Line</label>
                            <asp:DropDownList runat="server" class="form-control" ID="ddlLine" TabIndex="4"></asp:DropDownList>
                        </asp:Panel>
                        <!-- Cell 6 - Machine (fixed cell, visibility toggled via CSS, never removed) -->
                        <asp:Panel ID="pnlMachine" runat="server" CssClass="field-slot">
                            <label for="ddlMachine">Machine</label>
                            <asp:DropDownList runat="server" class="form-control" ID="ddlMachine" TabIndex="4"></asp:DropDownList>
                        </asp:Panel>

                        <!-- Cell 7 -->
                        <div class="field-slot">
                            <label for="txtStartTime">Start Time</label>
                            <asp:TextBox runat="server" class="form-control" ID="txtStartTime" TabIndex="7" TextMode="Time"></asp:TextBox>
                        </div>
                        <!-- Cell 8 -->
                        <div class="field-slot">
                            <label for="txtEndTime">End Time</label>
                            <asp:TextBox runat="server" class="form-control" ID="txtEndTime" TabIndex="7" TextMode="Time"></asp:TextBox>
                        </div>
                        <!-- Cells 9-10 (Remarks spans 2 cells) -->
                        <div class="field-slot span-2">
                            <label for="txtRemarks">Remarks</label>
                            <asp:TextBox runat="server" class="form-control" ID="txtRemarks" TextMode="MultiLine" TabIndex="8"></asp:TextBox>
                        </div>
                        <!-- Cells 11-12 left empty on purpose, keeps the 6-column grid balanced -->
                    </div>
                    <div class="row">
                        <div class="col-md-5" style="text-align:center">
                            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                        <div class="col-md-6">
                            <asp:HiddenField ID="hfRecordID" runat="server" />
                            <asp:HiddenField ID="hfDept" runat="server" />
                            <asp:HiddenField ID="hfDraftStatus" runat="server" />
                            <asp:Button ID="Save_Draft" runat="server" Text="Save Draft" TabIndex="9" CssClass="btn btn1 SaveButton" OnClick="SaveDraft_Click" />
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
                <asp:GridView ID="DraftGrid" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT"
                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Width="100%">
                                    <%--OnRowDataBound="GridDetail_RowDataBound"--%>
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ENTRY_DATE" HeaderText="DATE" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="PART_NUMBER" HeaderText="PART NO" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="DEPARTMENT" HeaderText="DEPARTMENT" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="LINE" HeaderText="LINE" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="MACHINE_NAME" HeaderText="MACHINE NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PRODUCTION_QTY" HeaderText="QUANTITY" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="START_TIME" HeaderText="START TIME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="END_TIME" HeaderText="END TIME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="REMARKS" HeaderText="REMARKS" ItemStyle-HorizontalAlign="Center"/>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" OnCommand="edit_Draft_Command" CommandName="Ed" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue"><i class="fa fa-edit" aria-hidden="true"></i></asp:LinkButton>
                                <%--OnCommand="edit_Command" CommandName="Ed" CommandArgument='<%# Eval("ID") %>'--%>
                                <asp:LinkButton runat="server" OnCommand="delete_Draft_Command" CommandName="Del" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Machine?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                                <%--OnCommand="delete_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>'--%>
                                <%--OnClientClick="return confirm('Are you sure you want to delete this Machine?');"--%>  
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <div class="row">
                    <div class="col-md-12 text-center">
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <asp:Button ID="Save" runat="server" Text="Save" TabIndex="9" CssClass="btn btn1 SaveButton mt-3" OnClick="Save_Click" />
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
                        <asp:BoundField DataField="PR_ID" HeaderText="PR ID" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="ENTRY_DATE" HeaderText="DATE" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="PART_NUMBER" HeaderText="PART NO" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="DEPARTMENT" HeaderText="DEPARTMENT" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="LINE" HeaderText="LINE" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="MACHINE_NAME" HeaderText="MACHINE NAME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PRODUCTION_QTY" HeaderText="QUANTITY" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="START_TIME" HeaderText="START TIME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="END_TIME" HeaderText="END TIME" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="REMARKS" HeaderText="REMARKS" ItemStyle-HorizontalAlign="Center" Visible="false"/>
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
        });

        addUploadButton();
    }

    function exportExcel() {
        document.getElementById('<%= btnExport.ClientID %>').click();
    }

    <%--function triggerFileUpload() {
        document.getElementById('<%= fileUploadExcel.ClientID %>').click();
    });
    }

    document.getElementById('<%= fileUploadExcel.ClientID %>')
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
                style="margin-right:10px; display:none;">
            Upload Excel
        </button>
    `);
        }
    } 
</script>

    <script>    
        $("#<%= ddlLine.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
        $("#<%= ddlDept.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
        $("#<%= ddlMachine.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
        $("#<%= ddlPartNameNo.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

</asp:Content>
