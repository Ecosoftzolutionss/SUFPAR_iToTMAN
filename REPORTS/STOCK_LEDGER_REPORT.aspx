<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="STOCK_LEDGER_REPORT.aspx.cs" Inherits="IERP.STOCK_LEDGER_REPORT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<!-- DataTables Buttons CSS -->
<link rel="stylesheet"
 href="https://cdn.datatables.net/buttons/2.4.2/css/buttons.dataTables.min.css" />

<!-- DataTables Buttons JS -->
<script src="https://cdn.datatables.net/buttons/2.4.2/js/dataTables.buttons.min.js"></script>

<!-- JSZip for Excel export -->
<script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>

<!-- Excel HTML5 export -->
<script src="https://cdn.datatables.net/buttons/2.4.2/js/buttons.html5.min.js"></script>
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
     $(document).ready(function () {
         var textContainer = $("#<%= lbalert.ClientID %>");

         setTimeout(function () {
             textContainer.removeClass("blinking-text");
             textContainer.hide(); // Hide the text after stopping blinking
         }, 5000); // Stop blinking after 5 seconds
     });
 </script>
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
         animation: blink 1s infinite;
     }
 </style>
    <style>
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
.pagination-ys table { margin: 10px auto; }
.pagination-ys td, .pagination-ys a, .pagination-ys span { padding: 4px 8px; }
.dt-pager { text-align: right; padding: 10px 0; }
.dt-pager a { display: inline-block; padding: 6px 12px; margin-left: 4px; background: #ddd;
              color: #333; border-radius: 2px; text-decoration: none; cursor: pointer; }
.dt-pager a:hover { background: #ccc; }
.dt-pager a.active { background: #aaa; color: #000; font-weight: 600; }
.dt-pager a.aspNetDisabled { color: #999; cursor: default; background: #e8e8e8; }
.mydatagrid { width: 100% !important; border-collapse: collapse; }
.mydatagrid th, .mydatagrid td {
    border: 1px solid #000;
    padding: 6px 10px !important;
    text-align: center;
    vertical-align: middle;
}
.mydatagrid th { background: #005BAC; color: #fff; font-weight: 600; white-space: nowrap; }
.mydatagrid td { font-size: 13px; }
.mydatagrid td:nth-child(8) { white-space: nowrap; }   /* Timestamp on one line */
.mydatagrid td:nth-child(3) { text-align: left; }      /* Part Name left aligned */
/* Fixed grid height with internal scrolling */
/* Fixed grid height - same for 10 and All entries */
.grid-wrap {
    width: 100%;
    height: 430px;
    overflow-y: auto;
    overflow-x: hidden;
    position: relative;
    border: 1px solid #d9d9d9;
}

/* Fit all columns inside available width */
.grid-wrap .mydatagrid {
    width: 100% !important;
    min-width: 100% !important;
    table-layout: fixed;
    border-collapse: separate;
    border-spacing: 0;
}

/* Header styling */
.grid-wrap .mydatagrid thead th {
    position: sticky;
    top: 0;
    z-index: 5;
    background: #005BAC;
    color: #fff;
    white-space: normal;
    overflow-wrap: break-word;
    font-size: 12px;
    padding: 8px 4px !important;
}

/* All columns fit without horizontal scrolling */
.grid-wrap .mydatagrid th,
.grid-wrap .mydatagrid td {
    box-sizing: border-box;
    white-space: normal !important;
    overflow-wrap: anywhere;
    word-break: normal;
    text-align: center;
    vertical-align: middle;
    padding: 7px 4px !important;
}

/* Column widths */
.grid-wrap .mydatagrid th:nth-child(1),
.grid-wrap .mydatagrid td:nth-child(1) {
    width: 5%;
}

.grid-wrap .mydatagrid th:nth-child(2),
.grid-wrap .mydatagrid td:nth-child(2) {
    width: 12%;
}

.grid-wrap .mydatagrid th:nth-child(3),
.grid-wrap .mydatagrid td:nth-child(3) {
    width: 19%;
}

.grid-wrap .mydatagrid th:nth-child(4),
.grid-wrap .mydatagrid td:nth-child(4),
.grid-wrap .mydatagrid th:nth-child(5),
.grid-wrap .mydatagrid td:nth-child(5),
.grid-wrap .mydatagrid th:nth-child(6),
.grid-wrap .mydatagrid td:nth-child(6),
.grid-wrap .mydatagrid th:nth-child(7),
.grid-wrap .mydatagrid td:nth-child(7) {
    width: 9%;
}

.grid-wrap .mydatagrid th:nth-child(8),
.grid-wrap .mydatagrid td:nth-child(8) {
    width: 17%;
}

.grid-wrap .mydatagrid th:nth-child(9),
.grid-wrap .mydatagrid td:nth-child(9) {
    width: 11%;
}

/* Loading overlay */
.page-loading-overlay {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(255, 255, 255, 0.75);
    z-index: 99999;
    display: flex;
    justify-content: center;
    align-items: center;
}

.loading-content {
    background: white;
    padding: 25px 40px;
    border-radius: 8px;
    box-shadow: 0 2px 12px rgba(0,0,0,0.2);
    text-align: center;
    font-size: 16px;
    font-weight: 600;
    color: #005BAC;
}

.loading-spinner {
    width: 40px;
    height: 40px;
    border: 4px solid #ddd;
    border-top: 4px solid #005BAC;
    border-radius: 50%;
    animation: ledgerSpin 0.8s linear infinite;
    margin: 0 auto 12px;
}

@keyframes ledgerSpin {
    to {
        transform: rotate(360deg);
    }
}   

.dt-toolbar { display:flex; justify-content:space-between; align-items:center; margin-bottom:10px; flex-wrap:wrap; }
.dt-left { display:flex; align-items:center; gap:15px; }
.dt-btn { border:1px solid #aaa; background:#f3f3f3; padding:4px 14px; font-size:12px; height:30px; }
.dt-len select { display:inline-block; width:70px; height:30px; margin:0 5px; }
.dt-search { display:inline-block; width:200px; margin-left:6px; }
.dt-footer { display:flex; justify-content:space-between; align-items:center; margin-top:10px; flex-wrap:wrap; }
.dt-pager { text-align:right; }
.dt-pager a { display:inline-block; padding:6px 12px; margin-left:4px; background:#ddd; color:#333;
              border-radius:2px; text-decoration:none; cursor:pointer; }
.dt-pager a:hover { background:#ccc; }
.dt-pager a.aspNetDisabled { color:#999; cursor:default; background:#e8e8e8; }
.dt-pager a.ellipsis { background:none; }
.dt-pager a.active { background:#aaa; color:#000; font-weight:600; }
.mydatagrid th a { color:#fff; text-decoration:none; display:block; }   
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
              <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">STOCK LEDGER REPORT</span>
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

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Part No/Name </label>
                                    <div class="col-sm-7">
                                      <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label">Part Type</label>
                                      <div class="col-sm-7">
                                      <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>
                                  </div>
                                </div>
                        </div>
    <div class="col-lg-3">
        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label">From Date</label>
            <div class="col-sm-7">
                <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
            </div>
        </div>
    </div>

    <div class="col-lg-3">
        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label">To Date</label>
            <div class="col-sm-7">
                <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
            </div>
        </div>
    </div>


                        </div>
                        <%--  Adding item names --%>
                        <div class="row">
                            <div class="col-md-5" style="text-align:center">
                             <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                           </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn SaveButton btn1"  OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="btnClear_Click"  UseSubmitBehavior="false" />
                        </div>
                            </div>
                    </div>
                </div>
            </div>
          <%--  <div class="col-lg-12">
                 <div class="x_panel">--%>
                    <%--<asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
    CssClass="mydatagrid MOT"
    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">--%>

                   <%--  <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
    CssClass="mydatagrid MOT"
    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
    AllowPaging="true" AllowCustomPaging="true" PageSize="10"
    OnPageIndexChanging="GridDetail_PageIndexChanging"
    EmptyDataText="No Records Found">
    <PagerSettings Mode="NumericFirstLast" PageButtonCount="10" FirstPageText="First" LastPageText="Last" />
    <PagerStyle HorizontalAlign="Center" CssClass="pagination-ys" />

    <Columns>
        <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Container.DataItemIndex + 1 %>' CssClass="form-label"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="PART_NO" HeaderText="Part Number" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="OPENING_STOCK_QTY" HeaderText="Opening Stock" ItemStyle-HorizontalAlign="Center" />--%>
        <%--<asp:BoundField DataField="RECEIPT_QTY" HeaderText="Received Qty" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="ISSUED_QTY" HeaderText="Issued Qty" ItemStyle-HorizontalAlign="Center" />--%>
       <%-- <asp:TemplateField HeaderText="Received Qty">
    <ItemTemplate>
        <asp:LinkButton ID="lnkReceivedQty"
            runat="server"
            Text='<%# Eval("RECEIPT_QTY") %>'
            CommandName="ShowReceived"
            CommandArgument='<%# Eval("PART_NO") %>'
            OnCommand="lnkReceivedQty_Command"
            CausesValidation="false">
        </asp:LinkButton>
    </ItemTemplate>
    <ItemStyle HorizontalAlign="Center" />
</asp:TemplateField>

<asp:TemplateField HeaderText="Issued Qty">
    <ItemTemplate>
        <asp:LinkButton ID="lnkIssuedQty"
            runat="server"
            Text='<%# Eval("ISSUED_QTY") %>'
            CommandName="ShowIssued"
            CommandArgument='<%# String.Format("{0}|{1:yyyy-MM-dd}", Eval("PART_NO"), Eval("TIMESTAMP")) %>'
            OnCommand="lnkIssuedQty_Command"
            CausesValidation="false">
        </asp:LinkButton>
    </ItemTemplate>
    <ItemStyle HorizontalAlign="Center" />
</asp:TemplateField>
        <asp:BoundField DataField="CLOSING_QTY" HeaderText="Closing Qty" ItemStyle-HorizontalAlign="Center" />
      <asp:TemplateField HeaderText="Timestamp">
    <ItemTemplate>
        <%# Convert.ToDateTime(Eval("TIMESTAMP")).ToString("dd-MMM-yyyy HH:mm") %>
    </ItemTemplate>
</asp:TemplateField>
        <asp:BoundField DataField="TYPE" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
    </Columns>
</asp:GridView>

                     <!-- Transaction Details Modal -->

                <div class="modal fade" id="transactionModal" tabindex="-1"
                    role="dialog" aria-labelledby="transactionModalTitle"
                    aria-hidden="true">

                    <div class="modal-dialog modal-lg" role="document">
                        <div class="modal-content">

                            <div class="modal-header" style="background:#005BAC;color:white;">
                                <h5 class="modal-title" id="transactionModalTitle">
                                    Transaction Details -
                                    <asp:Label ID="lblTransactionType" runat="server" />
                                </h5>

                                <button type="button" class="close"
                                    data-dismiss="modal" aria-label="Close"
                                    style="color:white;">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>

                            <div class="modal-body">

                        <div class="mb-3 text-center">
                            <strong>Part Number:</strong>
                            <asp:Label ID="lblTransactionPartNo" runat="server" />

                            <br />

                            <asp:Label ID="lblTotalQtyCaption" runat="server"
                                Text="Total Received Qty:"
                                Font-Bold="true" />

                            <asp:Label ID="lblReceivedQty" runat="server"
                                Font-Bold="true" />
                        </div>

                <!-- RECEIVED QTY SUMMARY GRID -->
                <asp:GridView ID="gvReceivedDetails"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-bordered table-striped text-center"
                    HeaderStyle-BackColor="#005BAC"
                    HeaderStyle-ForeColor="White"
                    EmptyDataText="No received details found">

                    <Columns>
                        <asp:BoundField
                            DataField="GRN"
                            HeaderText="GRN"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField
                            DataField="PHYSICAL"
                            HeaderText="Physical"
                            DataFormatString="{0:N2}" />

                       <asp:BoundField
                        DataField="DC_GR"
                        HeaderText="DC INWARD"
                        DataFormatString="{0:N2}" />

                        <asp:BoundField
                            DataField="WORKORDER"
                            HeaderText="WORKORDER"
                            DataFormatString="{0:N2}" />
                    </Columns>

                </asp:GridView>


                <!-- ISSUED QTY TRANSACTION DETAILS GRID -->
<asp:GridView ID="gvIssuedDetails"
    runat="server"
    AutoGenerateColumns="false"
    CssClass="table table-bordered table-striped text-center"
    HeaderStyle-BackColor="#005BAC"
    HeaderStyle-ForeColor="White"
    EmptyDataText="No issued details found">

    <Columns>

        <asp:BoundField
            DataField="MATERIAL_ISSUE"
            HeaderText="Material Issue"
            DataFormatString="{0:N2}" />

        <asp:BoundField
            DataField="SALES_ISSUE"
            HeaderText="Sales Issue"
            DataFormatString="{0:N2}" />

        <asp:BoundField
            DataField="DC_OUTWARD"
            HeaderText="DC - Outward"
            DataFormatString="{0:N2}" />

    </Columns>

</asp:GridView>

            </div>

                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary"
                                    data-dismiss="modal">
                                    Close
                                </button>
                            </div>

                        </div>
                    </div>
                </div>


                     </div>
            </div>--%>

                        <div class="col-lg-12">
                <div class="x_panel">

                    <asp:UpdatePanel ID="upLedger" runat="server">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="Search" EventName="Click" />
                            <asp:PostBackTrigger ControlID="btnExcel" />
                        </Triggers>
                        <ContentTemplate>

                            <div class="dt-toolbar">
                            <div class="dt-left">
                                <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="dt-btn" OnClick="btnExcel_Click" />
                                <span class="dt-len">Show
                                    <asp:DropDownList ID="ddlPageSize" runat="server" CssClass="form-control" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">
                                        <asp:ListItem Text="10" Value="10" />
                                        <asp:ListItem Text="All" Value="0" />
                                    </asp:DropDownList> entries
                                </span>
                            </div>
                            <div>Search:
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control dt-search"
                                    AutoPostBack="true" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                            </div>
                        </div>

                           <div class="grid-wrap">
                            <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" Width="100%"
    CssClass="mydatagrid MOT" AllowSorting="true"
    OnSorting="GridDetail_Sorting" OnRowCreated="GridDetail_RowCreated"
    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
    EmptyDataText="No Records Found">

                                <Columns>
    <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
        <ItemTemplate>
            <asp:Label runat="server" Text='<%# (CurrentPage * PageSizeRows) + Container.DataItemIndex + 1 %>' CssClass="form-label"></asp:Label>
        </ItemTemplate>
    </asp:TemplateField>

    <asp:BoundField DataField="PART_NO" SortExpression="PART_NO" HeaderText="Part Number" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="PART_NAME" SortExpression="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
    <asp:BoundField DataField="OPENING_STOCK_QTY" SortExpression="OPENING" HeaderText="Opening Stock" ItemStyle-HorizontalAlign="Center" />

    <asp:TemplateField HeaderText="Received Qty" SortExpression="RECEIPT">
        <ItemTemplate>
            <asp:LinkButton ID="lnkReceivedQty" runat="server"
                Text='<%# Eval("RECEIPT_QTY") %>'
                CommandName="ShowReceived"
                CommandArgument='<%# Eval("PART_NO") %>'
                OnCommand="lnkReceivedQty_Command"
                CausesValidation="false">
            </asp:LinkButton>
        </ItemTemplate>
        <ItemStyle HorizontalAlign="Center" />
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Issued Qty" SortExpression="ISSUED">
        <ItemTemplate>
            <asp:LinkButton ID="lnkIssuedQty" runat="server"
                Text='<%# Eval("ISSUED_QTY") %>'
                CommandName="ShowIssued"
                CommandArgument='<%# String.Format("{0}|{1:yyyy-MM-dd}", Eval("PART_NO"), Eval("TIMESTAMP")) %>'
                OnCommand="lnkIssuedQty_Command"
                CausesValidation="false">
            </asp:LinkButton>
        </ItemTemplate>
        <ItemStyle HorizontalAlign="Center" />
    </asp:TemplateField>

    <asp:BoundField DataField="CLOSING_QTY" SortExpression="CLOSING" HeaderText="Closing Qty" ItemStyle-HorizontalAlign="Center" />

    <asp:TemplateField HeaderText="Timestamp" SortExpression="TS">
        <ItemTemplate>
            <%# Convert.ToDateTime(Eval("TIMESTAMP")).ToString("dd-MMM-yyyy HH:mm") %>
        </ItemTemplate>
    </asp:TemplateField>

    <asp:BoundField DataField="TYPE" SortExpression="TYPE" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
</Columns>
                            </asp:GridView>

                            <!-- PAGER -->
                           <div class="dt-footer">
                            <asp:Label ID="lblInfo" runat="server"></asp:Label>
                            <asp:Repeater ID="rptPager" runat="server" OnItemCommand="rptPager_ItemCommand">
                                <HeaderTemplate><div class="dt-pager"></HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" Text='<%# Eval("Text") %>'
                                        CommandArgument='<%# Eval("Page") %>' Enabled='<%# Eval("Enabled") %>'
                                        CssClass='<%# Eval("Css") %>' CausesValidation="false" />
                                </ItemTemplate>
                                <FooterTemplate></div></FooterTemplate>
                            </asp:Repeater>
                        </div>

                            <!-- Transaction Details Modal (unchanged) -->
                            <div class="modal fade" id="transactionModal" tabindex="-1" role="dialog"
                                aria-labelledby="transactionModalTitle" aria-hidden="true">
                                <div class="modal-dialog modal-lg" role="document">
                                    <div class="modal-content">
                                        <div class="modal-header" style="background:#005BAC;color:white;">
                                            <h5 class="modal-title" id="transactionModalTitle">
                                                Transaction Details -
                                                <asp:Label ID="lblTransactionType" runat="server" />
                                            </h5>
                                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" style="color:white;">
                                                <span aria-hidden="true">&times;</span>
                                            </button>
                                        </div>
                                        <div class="modal-body">
                                            <div class="mb-3 text-center">
                                                <strong>Part Number:</strong>
                                                <asp:Label ID="lblTransactionPartNo" runat="server" />
                                                <br />
                                                <asp:Label ID="lblTotalQtyCaption" runat="server" Text="Total Received Qty:" Font-Bold="true" />
                                                <asp:Label ID="lblReceivedQty" runat="server" Font-Bold="true" />
                                            </div>

                                            <asp:GridView ID="gvReceivedDetails" runat="server" AutoGenerateColumns="false"
                                                CssClass="table table-bordered table-striped text-center"
                                                HeaderStyle-BackColor="#005BAC" HeaderStyle-ForeColor="White"
                                                EmptyDataText="No received details found">
                                                <Columns>
                                                    <asp:BoundField DataField="GRN" HeaderText="GRN" DataFormatString="{0:N2}" />
                                                    <asp:BoundField DataField="PHYSICAL" HeaderText="Physical" DataFormatString="{0:N2}" />
                                                    <asp:BoundField DataField="DC_GR" HeaderText="DC INWARD" DataFormatString="{0:N2}" />
                                                    <asp:BoundField DataField="WORKORDER" HeaderText="PRODUCTION UPDATE" DataFormatString="{0:N2}" />
                                                </Columns>
                                            </asp:GridView>

                                            <asp:GridView ID="gvIssuedDetails" runat="server" AutoGenerateColumns="false"
                                                CssClass="table table-bordered table-striped text-center"
                                                HeaderStyle-BackColor="#005BAC" HeaderStyle-ForeColor="White"
                                                EmptyDataText="No issued details found">
                                                <Columns>
                                                    <asp:BoundField DataField="MATERIAL_ISSUE" HeaderText="Material Issue" DataFormatString="{0:N2}" />
                                                    <asp:BoundField DataField="SALES_ISSUE" HeaderText="Sales Issue" DataFormatString="{0:N2}" />
                                                    <asp:BoundField DataField="DC_OUTWARD" HeaderText="DC - Outward" DataFormatString="{0:N2}" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <asp:UpdateProgress
    ID="updProgress"
    runat="server"
    AssociatedUpdatePanelID="upLedger"
    DisplayAfter="200">

    <ProgressTemplate>
        <div class="page-loading-overlay">
            <div class="loading-content">
                <div class="loading-spinner"></div>
                Loading Stock Ledger Data...
                <br />
                <small>Please wait</small>
            </div>
        </div>
    </ProgressTemplate>

</asp:UpdateProgress>

                </div>
            </div>
        </div>
    </div>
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
 <%--   <script type="text/javascript">
         $(document).ready(function () {
             $("[id*=GridDetail]").DataTable({
                 dom: 'Bfrtip',
                 buttons: [
                     {
                         extend: 'excelHtml5',
                         title: 'Stock Ledger Report'
                     }
                 ]
             });
         });
    </script>--%>

<%--    <script type="text/javascript">
        $(document).ready(function () {

            var grid = document.getElementById('<%= GridDetail.ClientID %>');

          if (!grid || grid.tagName.toUpperCase() !== "TABLE") {
              console.error("GridDetail table not found.");
              return;
          }

          if ($.fn.DataTable.isDataTable(grid)) {
              return;
          }

          $(grid).DataTable({
              dom: 'Bfrtip',

              buttons: [
                  {
                      extend: 'excelHtml5',
                      title: 'Stock Ledger Report'
                  }
              ],

              searching: true,
              ordering: true,
              paging: true,
              pageLength: 10,
              lengthChange: true,
              autoWidth: false
          });

      });
</script>--%>
</asp:Content>

