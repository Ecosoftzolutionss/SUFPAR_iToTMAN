<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WORK_ORDER.aspx.cs" Inherits="IERP.WORK_ORDER" %>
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
<%--     <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 secondsGridDetail
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");

            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 5000); // Stop blinking after 5 seconds  
        });
    </script>--%>
    <style>
        @keyframes blink {
            0% {
                opacity: 1;
                color: red;
            }

            50% {
                opacity: 0;
                color: red;
            }

            100% {
                opacity: 1;
                color: red;
            }
        }

        .blinking-text {
 color:red;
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
/*sfup*/
.col-lg-2.d-flex.justify-content-center {
    margin-left: 500px;
    margin-top: 10px;
}
/*//*/
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">Material Request</span>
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
                        <div class="row">
                            <br />
                            <div class="col-lg-3 ">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">Part No</label>
                                    <div class="col-sm-9">
<%--                                        <asp:DropDownList ID="ddlBomno" runat="server" class="form-control js-states" TabIndex="1" OnSelectedIndexChanged="ddlBomno_SelectedIndexChanged" AppendDataBoundItems="true" DataTextField="PART_ID" DataValueField="ID" Width="220px" AutoPostBack="true">--%>
                                    <asp:DropDownList ID="ddlpartno" runat="server" class="form-control js-states" TabIndex="1" OnSelectedIndexChanged="ddlBomno_SelectedIndexChanged" AppendDataBoundItems="true" DataTextField="PART_ID" DataValueField="ID" AutoPostBack="true">

                                            
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

<div class="col-lg-3">
    <div class="form-group row">
        <label for="Description" class="col-sm-4 col-form-label required">Bom NO</label>
        <div class="col-sm-8">
            <asp:TextBox ID="txtBomNo" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
        </div>
    </div>
</div>


                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">Quantity</label>
                                    <div class="col-sm-7">
                                    <asp:TextBox ID="txtQuantity" runat="server" class="form-control" TabIndex="1"
                                        oninput="this.value=this.value.replace(/[^0-9.]/g, '').replace(/(\..*)\./g, '$1'); if(this.value === '0') { this.value = ''; }" />


                                    </div>
                                </div>
                            </div>

                            <%--sfup start--%>
                            <div class="col-lg-3">
    <div class="form-group row">
        <label class="col-sm-4 col-form-label required">Department</label>
        <div class="col-sm-8">
            <asp:DropDownList ID="ddlWODepartment" runat="server"
    CssClass="form-control"
    DataTextField="DEPT_NAME"
    DataValueField="DEPT_NAME">
</asp:DropDownList>

        </div>
    </div>
</div>

                            <%-- sfup  --%>
                            </div>
                            <div class="row">

                        <div class="col-lg-2  d-flex justify-content-center">
                            <div class="form-group row">
                                <asp:Button runat="server" Text="Save" ID="Button1" class="btn SaveButton btn1" TabIndex="13" OnClick="save_wo" OnClientClick="hideSaveButton();"/>
                                <asp:Button ID="Button3" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="ClearForm" />
                            </div>
                        </div>                           
                        </div>

  
                        <%--  Adding item names --%>
                        <div style="text-align: center">
                            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            
                        </div>
                        <br />
                    </div>

                    <%--  Adding item names    --%>

   <div class="col-lg-12">
     <div class="x_panel">
                                       <div class="row mb-3">
            
            <!-- Empty space (left side) -->
            <div class="col-lg-9"></div>

            <!-- Department dropdown - Right side -->
            <div class="col-lg-3">
                <div class="form-group row">
                    <label class="col-sm-4 col-form-label required text-right">
                        Department
                    </label>
                    <div class="col-sm-8">
                        <asp:DropDownList ID="DropDownList1" runat="server"
                            CssClass="form-control"
                            DataTextField="DEPT_NAME"
                            DataValueField="DEPT_NAME"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlWODepartment_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>
            </div>

        </div>
    <asp:GridView ID="GridDetail"  runat="server" AutoGenerateColumns="false" DataKeyNames="WO_NO" CssClass="mydatagrid MOT" 
        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowCommand="GridDetail_RowCommand" OnRowDataBound="GridDetail_RowDataBound">
        <Columns>
            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                <ItemTemplate>
                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:BoundField DataField="WO_NO" HeaderText="Material Request ID" SortExpression="WO_NO" ItemStyle-HorizontalAlign="Center" />
            <asp:BoundField DataField="BOM_NO" HeaderText="BOM No" SortExpression="BOM_NO" ItemStyle-HorizontalAlign="Center" />
            <asp:BoundField DataField="Item_No" HeaderText="Item No" SortExpression="Item_No" ItemStyle-HorizontalAlign="Center" />
            <asp:BoundField DataField="item_name" HeaderText="Item Name" SortExpression="item_name" ItemStyle-HorizontalAlign="Center" />
            <asp:BoundField DataField="QuantitytoProduce" HeaderText="Quantity to Produce" SortExpression="QuantitytoProduce" ItemStyle-HorizontalAlign="Center" />
            <asp:BoundField DataField="Department" 
                HeaderText="Department" 
                SortExpression="Department" 
                ItemStyle-HorizontalAlign="Center" />

            <asp:TemplateField HeaderText="ACTION">
                    <ItemTemplate>
                         <asp:LinkButton runat="server" CommandName="view" 
                        CommandArgument='<%# Eval("WO_NO") + "," + Eval("BOM_NO") %>' 
                        ToolTip="View" 
                        Style="padding: 10px; color: deepskyblue" 
                        OnClientClick="showEditPopup(); return false;">
            <i class="fa fa-eye" aria-hidden="true"></i>
        </asp:LinkButton>


                         <asp:LinkButton ID="lnkDelete" runat="server" 
            CommandName="DeleteRow" 
            CommandArgument='<%# Eval("WO_NO") %>' 
            ToolTip="Delete" 
            Style="padding: 10px; color: red"
            OnClientClick="return confirm('Are you sure you want to delete this Work Order?');">
            <i class="fa fa-trash"></i>
        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
        </Columns>
    </asp:GridView>
</div>

</div>

                                                   <div class="col-lg-12">

                <div class="row">
                    <div class="col-md-12">
                        <div class="x_panel">
                            <div class="x_content">
                                <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" OnRowCommand="GridDetail_RowCommand" ClientIDMode="Static" CssClass="MOT" style="width: 86vw;    text-align: center;"
                                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DataKeyNames="MATREQ_NO">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                              <asp:BoundField DataField="WO_NO" HeaderText="WO No" />
                                       <%-- <asp:BoundField DataField="MATREQ_NO" HeaderText="Material Request No" />--%>
 
 <asp:BoundField DataField="FG_PART_NO" HeaderText="Part No" />
 <asp:BoundField DataField="FG_PART_NAME" HeaderText="Part Name" />
                                

<asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
    <ItemTemplate>
<%--<asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow"
    CommandArgument='<%# Eval("MATREQ_NO") + "," + Eval("PART_NO") %>'
    CssClass="btn btn-sm btn-danger"
    OnClientClick="return confirm('Are you sure you want to delete this row?');">
    Delete
</asp:LinkButton>--%>

<asp:LinkButton CommandName="Reprint"
    OnCommand="Reprint_Command"
    CommandArgument='<%# Eval("MATREQ_NO") + "," + Eval("FG_PART_NO") + "," + Eval("WO_NO") %>'
    ToolTip="Print" runat="server"
    Style="padding: 10px; display: inline-block;">
    <i class="fa fa-print" style="font-size: 15px; color: green;"></i>
</asp:LinkButton>


    </ItemTemplate>
</asp:TemplateField>


                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>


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
</div>
    <%-- screen 2 popup --%>
<%--<div id="viewModal" class="modal fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">Material Request Details</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
                <div class="row">
                    <div class="col-md-12" style="padding: 20px">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnRowCommand="GridDetail_RowCommand" CssClass="table table-bordered table-hover">
                            <Columns>
                                <asp:TemplateField HeaderText="S.no" SortExpression="#">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:BoundField DataField="WO_NO" HeaderText="Work Order No" SortExpression="WO_NO" />
                                <asp:BoundField DataField="BOM_NO" HeaderText="BOM No" SortExpression="BOM_NO" />
                                <asp:BoundField DataField="Item_No" HeaderText="Item No" SortExpression="Item_No" />

                                <asp:BoundField DataField="item_name" HeaderText="Item Name" SortExpression="item_name" />
                                <asp:BoundField DataField="PROCESS" HeaderText="PROCESS" SortExpression="PROCESS" />

                                <asp:BoundField DataField="QuantitytoProduce" HeaderText="Quantity to Produce" SortExpression="QuantitytoProduce" />
                                <asp:BoundField DataField="Usage" HeaderText="Usage" SortExpression="Usage" />
                                <asp:BoundField DataField="required" HeaderText="Required" SortExpression="required" />
                                <asp:BoundField DataField="avail" HeaderText="Available Stock" SortExpression="avail" />
                                <asp:BoundField DataField="bal" HeaderText="Balance" SortExpression="bal" />

                     
                                <asp:TemplateField HeaderText="Action" SortExpression="Action" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Button runat="server" Text="Material Request" CommandName="materialRequest" 
CommandArgument='<%# Eval("WO_NO") + "," + Eval("BOM_NO") + "," + Eval("Item_No") + "," + Eval("QuantitytoProduce") + "," + Eval("Usage") + "," + Eval("required") + "," + Eval("avail") + "," + Eval("bal") + "," + Eval("Item_Name") + "," + Eval("Process") %>'
                                                    CssClass="btn btn-success" OnClick="MaterialRequest_Click" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>--%>

<div id="viewModal" class="modal fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-lg" style="max-width: 90%; width: 90%;">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">Material Request Details</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
                <div class="row">
                    <div class="col-md-12" style="padding: 20px">
                        <div class="table-responsive">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnRowCommand="GridDetail_RowCommand" OnRowDataBound="GridView1_RowDataBound" CssClass="table table-bordered table-hover">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.no" SortExpression="#">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="WO_NO" HeaderText="Work Order No" SortExpression="WO_NO" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="BOM_NO" HeaderText="BOM No" SortExpression="BOM_NO" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="INPART_NO" HeaderText="InPart No" SortExpression="INPART_NO" ItemStyle-Width="120px" />
                                   <%-- <asp:BoundField DataField="Item_No" HeaderText="OutPart No" SortExpression="Item_No" ItemStyle-Width="100px" />--%>
                                    <asp:BoundField DataField="INPART_NAME" HeaderText="InPart Name" SortExpression="INPART_NAME" ItemStyle-Width="200px" />
                                    <asp:BoundField DataField="PROCESS" HeaderText="PROCESS" SortExpression="PROCESS" ItemStyle-Width="150px" />
                                   <%-- <asp:BoundField DataField="QuantitytoProduce" HeaderText="Quantity to Produce" SortExpression="QuantitytoProduce" ItemStyle-Width="150px" />--%>
                                    <asp:BoundField DataField="Usage" HeaderText="Usage" SortExpression="Usage" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="required" HeaderText="Required" SortExpression="required" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="avail" HeaderText="Available Stock" SortExpression="avail" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="bal" HeaderText="Balance" SortExpression="bal" ItemStyle-Width="120px" />

                            <%--        <asp:TemplateField HeaderText="Action" SortExpression="Action" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Button runat="server" Text="Material Request" CommandName="materialRequest" 
                                                        CommandArgument='<%# Eval("WO_NO") + "," + Eval("BOM_NO") + "," + Eval("Item_No") + "," + Eval("QuantitytoProduce") + "," + Eval("Usage") + "," + Eval("required") + "," + Eval("avail") + "," + Eval("bal") + "," + Eval("Item_Name") + "," + Eval("Process") %>' 
                                                        CssClass="btn btn-success" OnClick="MaterialRequest_Click" />
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                </Columns>
                            </asp:GridView>
                                            <asp:Button ID="btnSubmitAll" runat="server" Text="Submit Material Requests" CssClass="btn SaveButton" OnClick="SubmitAllMaterialRequests_Click" />

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

<%--<script type="text/javascript">
    function showEditPopup() {
        $('#viewModal').modal('show'); // Use Bootstrap modal method to show
    }

    function hideModal() {
        $('#viewModal').modal('hide'); // Use Bootstrap modal method to hide
    }
</script>--%>


                                        <script type="text/javascript">
                                            function hideSaveButton() {
                                                document.getElementById('<%= Button1.ClientID %>').style.display = 'none';
                                            }
                                        </script>

    <script type="text/javascript">
        function showModal() {
            $('#viewModal').modal('show');
        }
        //function showModal() {
        //    document.getElementById("viewModal").style.display = "block";
        //}
        //function hideModal() {
        //    document.getElementById("viewModal").style.display = "none";
        //}
    </script>

<%--    <script>
        $("#<%= ddlBomno.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>--%>

    <script>
        $("#<%= ddlpartno.ClientID %>").select2({
            /*placeholder: "Select a po Type",*/
            /*allowClear: true*/
        });
    </script>
   




    <script type="text/javascript">
        $(document).ready(function () {
            var table = $('#<%= GridDetail.ClientID %>');
           // Check if the table exists and has rows
           if (table.length > 0 && table.find('tbody tr').length > 0) {
               table.DataTable({
                   bLengthChange: true,
                   lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                   bFilter: true,
                   bSort: true,
                   bPaginate: true
               });
           }
       });
    </script>

    <script>
        // Function to allow only numbers to be entered
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            var inputField = evt.target;
            // Allow only numbers (0-9)
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            if (inputField.value.length === 0 && !(charCode === 55 || charCode === 56 || charCode === 57)) {
                return false;
            }
            return true;
        }
    </script>

    <script>
        function validateRequiredFields() {
            let isValid = true;

            // Get all elements with class 'required' for validation
            document.querySelectorAll('.required-field').forEach(function (element) {
                if (element.value.trim() === "") {
                    isValid = false;
                    element.style.borderColor = "red";  // Highlight empty field
                } else {
                    element.style.borderColor = "";  // Reset border if filled
                }
            });

            // Show alert if any required fields are empty
            if (!isValid) {
                alert("Please fill in all required fields.");
            }

            return isValid;  // Only submit if all fields are valid done
        }
    </script>
   <script type="text/javascript">
       $(document).ready(function () {

           $("#<%= ddlWODepartment.ClientID %>").select2({
            placeholder: "Select Department",
            allowClear: true,
            width: '100%'
        });

    });
   </script>

</asp:Content>