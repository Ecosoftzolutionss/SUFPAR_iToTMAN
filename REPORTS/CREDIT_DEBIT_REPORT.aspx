<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CREDIT_DEBIT_REPORT.aspx.cs" Inherits="IERP.REPORTS.CREDIT_DEBIT_REPORT" %>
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
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>

    <style>
.mydatagrid {
    width: 100%;
    white-space: nowrap;
}

        .header {
            white-space: nowrap;
            text-align: center;
            padding: 6px 4px;
            font-size: 13.5px;
            background: #005BAC;
            color: white;
        }
        th.MOT {
            background: #005BAC !important;
            color: white !important;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
            border: none;
        }
        .ClearButton {
            background: #333;
            color: white;
            border: none;
        }
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px;
            overflow-y: auto;
        }
    </style>
    <!-- Your top navigation bar remains same -->
        <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">CREDIT & DEBIT REPORT</span>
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
                                    <label class="col-sm-4 col-form-label">Supplier Name</label>
                                    <div class="col-sm-8">
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" CssClass="form-control" ID="txtFromDate" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">Part No/Name</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList runat="server" CssClass="form-control" ID="ddlPartNoName"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" CssClass="form-control" ID="txtToDate" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-5 text-center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px;" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-7 text-center">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn SaveButton px-4 mx-2" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ClearButton px-4" OnClick="btnClear_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <div class="x_content">
                        <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
                            CssClass="mydatagrid table table-bordered MOT table-hover"
                            HeaderStyle-CssClass="header"
                            RowStyle-HorizontalAlign="Center">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>
                                        <asp:BoundField DataField="COMP_ID" HeaderText="Company Name" />
                                <asp:BoundField DataField="DB_CR_NO" HeaderText="DB/CR No" />
                                <asp:BoundField DataField="DB_CR_DATE" HeaderText="DB/CR Date" DataFormatString="{0:dd-MM-yyyy}" />
                           <%--     <asp:BoundField DataField="NOTE_TYPE" HeaderText="Inv/Gr No" />--%>
                                <asp:BoundField DataField="REASON" HeaderText="Reason" />
                     <%--   <asp:BoundField DataField="INVOICE_TYPE" HeaderText="Inv Type" />--%>
                                <asp:boundfield datafield="doc_type" headertext="doc type" />
                                <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                                <asp:BoundField DataField="HSN_CODE" HeaderText="HSN Code" />
                                <asp:BoundField DataField="INV_QTY" HeaderText="Inv Qty" />
                                <asp:BoundField DataField="ACTUAL_QTY" HeaderText="Actual Qty" />
                                <asp:BoundField DataField="OLD_RATE" HeaderText="Old Rate" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="NEW_RATE" HeaderText="New Rate" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="RATE_DIFFERENCE" HeaderText="Rate Diff" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="REJECTED_AMOUNT" HeaderText="Amount" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="SGST_PER" HeaderText="SGST %" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="CGST_PER" HeaderText="CGST %" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="IGST_PER" HeaderText="IGST %" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="SGST_RATE" HeaderText="SGST Amt" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="CGST_RATE" HeaderText="CGST Amt" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="IGST_RATE" HeaderText="IGST Amt" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="TOTAL_AMOUNT" HeaderText="Total Amount" DataFormatString="{0:N2}" />
                            </Columns>
<EmptyDataTemplate>
        <div style="padding: 20px; color: #dc3545; font-weight: bold; font-size: 1.4em; text-align: center;">
            No Records Found
        </div>
    </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
        <script type="text/javascript">
            $(document).ready(function () {
                var tableId = '#<%= GridDetail.ClientID %>';

               if (!$.fn.DataTable.isDataTable(tableId)) {
                   $(tableId).DataTable({
                       scrollX: true,          // ✅ THIS IS KEY
                       autoWidth: false,
                       paging: true,
                       searching: true,
                       ordering: true,
                       dom: 'Bfrtip',
                       buttons: [
                           {
                               extend: 'excelHtml5',
                               title: function () {
                                   return 'CREDIT & DEBIT REPORT';
                               }
                           }
                       ]
                   });
               }
           });

        </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
                placeholder: "Select Supplier/Customer...",
                allowClear: true
            });
            $("#<%= ddlPartNoName.ClientID %>").select2({
                placeholder: "Select Part..."
            });
        });
    </script>
</asp:Content>
 
 
