<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GOODS_RECEIPT_REPORT_DIFF.aspx.cs" Inherits="IERP.GOODS_RECEIPT_REPORT_DIFF" %>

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


    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
    <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
            display: block;
        }

        .header {
            white-space: nowrap; /* Prevents wrapping */
            overflow: hidden; /* Hides overflow content */
            text-align: center;
            padding: 5px; /* Adjust padding for neatness */
            font-size: 14px; /* Appropriate font size */
        }
    </style>
    <style>
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important; /* Fixed height for the dropdown */
            overflow-y: auto; /* Enable scrolling */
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">GOODS RECEIPT REPORT DIFF INV & ACTUAL QTY</span>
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
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Supplier Name</label>
                                    <div class="col-sm-7">
                                        <%--        <asp:DropDownList runat="server" class="form-control" ID="ddlcomidname" TabIndex="5" multiple="multiple">
        </asp:DropDownList>--%>
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>

                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Part No/Name </label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select" TabIndex="5">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Part Type</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select" TabIndex="5">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--  Adding item names --%>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn SaveButton btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                                   <asp:BoundField DataField="GR_NO" HeaderText="GR NO" ItemStyle-HorizontalAlign="Center" />
     <asp:TemplateField HeaderText="GR Date">
    <ItemTemplate>
        <%# Eval("GR_DATE", "{0:dd-MM-yyyy}") %>
    </ItemTemplate>
    <ItemStyle HorizontalAlign="Center" />
</asp:TemplateField>
        <asp:BoundField DataField="COMPANY_ID" HeaderText="Supplier ID" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="COMP_NAME" HeaderText="Supplier Name" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="PO_NO" HeaderText="PO Number" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="PO_TYPE" HeaderText="PO Type" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="INV_DC_NO" HeaderText="Invoice No" ItemStyle-HorizontalAlign="Center" />
<asp:TemplateField HeaderText="Invoice Date">
    <ItemTemplate>
        <%# Eval("INV_DC_DATE") != DBNull.Value 
            ? Convert.ToDateTime(Eval("INV_DC_DATE")).ToString("dd-MM-yyyy") 
            : "" %>
    </ItemTemplate>
    <ItemStyle HorizontalAlign="Center" />
</asp:TemplateField>

     <%--   <asp:BoundField DataField="DC_NO" HeaderText="DC No" ItemStyle-HorizontalAlign="Center" />--%>
        <asp:BoundField DataField="PART_NO" HeaderText="Part No" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="INV_DCQTY" HeaderText="Invoice Qty" ItemStyle-HorizontalAlign="Center" /> 
                                    <asp:BoundField DataField="ACTUAL_QTY" HeaderText="Actual Qty" ItemStyle-HorizontalAlign="Center" />
                                   <asp:BoundField DataField="QTY" HeaderText="Balance Qty" ItemStyle-HorizontalAlign="Center" />
                                  <asp:BoundField DataField="REJECTED_QTY" HeaderText="Rejected Qty" ItemStyle-HorizontalAlign="Center" />
                              <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RACK_NO" HeaderText="Rack No" ItemStyle-HorizontalAlign="Center" />
                             <asp:BoundField DataField="VEHICLE_NO" HeaderText="Vehicle No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="Value" HeaderText="Value" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Center" />

                          
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <%--        <script>
            $("#<%= ddlcomidname.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>--%>
    <%--    <script>
        $("#<%= ddlcomidname.ClientID %>").select2({
            placeholder: "Select company name(s)",
            allowClear: true
        });
</script>--%>
    <%--    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
            placeholder: "Select company name(s)",
            allowClear: true
        });
    });
</script>--%>

    <%--    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
            placeholder: "Select company name(s)",
            allowClear: true
        });
    });
</script>--%>

    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
                placeholder: "Select Supplier name(s)",
                allowClear: true
            });
        });
    </script>


    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddlparttype.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

   <%-- <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Invoice Report'
                    }
                ]
            });
        });
    </script>--%>


    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: function () {
                            var partType = $('#<%= ddlparttype.ClientID %>').val();
                            var partno = $('#<%= ddlPartNoName.ClientID %>').val();
                            var fromDate = $('#<%= txtFromDate.ClientID %>').val();
                            var toDate = $('#<%= txtToDate.ClientID %>').val();
                            var partTypeText = $('#<%= ddlparttype.ClientID %> option:selected').text();
                            var partnoText = $('#<%= ddlPartNoName.ClientID %> option:selected').text();

                            // Start with base title
                            var title = 'GRN Report';

                            // Append part type only if it is not empty and not default
                            if (partType && partType.trim() !== '') {
                                title += ' - ' + partTypeText;
                            }

                            if (partno && partno.trim() !== '') {
                                title += ' - ' + partnoText;
                            }

                            if (fromDate && fromDate.trim() !== '') {
                                title += ' - ' + fromDate;
                            }

                            // Append date only if it is not empty
                            if (toDate && toDate.trim() !== '') {
                                title += ' - ' + toDate;
                            }

                            return title;
                        }
                    
                }
            ]
        });
    });
    </script>

</asp:Content>

