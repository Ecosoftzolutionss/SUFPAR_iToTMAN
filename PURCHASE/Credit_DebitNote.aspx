<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Credit_DebitNote.aspx.cs" Inherits="IERP.PURCHASE.Credit_DebitNote" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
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
  
    <script src="charts.js"></script>
    <script src="main.js"></script>
    <script>
        $(document).on('change', 'input[id*=chkSelect]', function () {
            var row = $(this).closest('tr');
            row.find('input[id*=txtNewRate]').prop('disabled', !this.checked);
        });

        $(document).ready(function () {
            $('input[id*=chkSelect]').each(function () {
                var row = $(this).closest('tr');
                row.find('input[id*=txtNewRate]').prop('disabled', !this.checked);
            });

            $(document).on('keydown', 'input[id*=txtNewRate]', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault(); // 🚫 stops form submit   
                    __doPostBack(this.name, '');
                }
            });

            $(document).on('keydown', 'input[id*=txtNewRategrid3]', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault(); // 🚫 stops form submit   
                    __doPostBack(this.name, '');
                }
            });
        });
    </script>
<script>
    function showModal1() {
        $('#myModal1').modal('show'); // Bootstrap modal method
    }
    function hideModal() {
        $('#myModal1').modal('hide'); // Bootstrap modal method
    }
</script>
   
<script type="text/javascript">
    $(function () {
        var textContainer = $("#<%= Label1.ClientID %>");

        if (textContainer.length > 0) {
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.fadeOut(); // Smooth hide
            }, 3000);
        }
    });
</script>

    <style>
        .mydatagrid {
            height: auto;
            overflow-y: auto;
        }
        .header {
            white-space: nowrap;
            overflow: hidden;
            text-align: center;
            padding: 5px;
            font-size: 14px;
        }
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important;
            overflow-y: auto;
        }
        .MOT th {
            background: #005BAC;
            color: white;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
        }
        .ClearButton {
            background: #000;
            color: white;
        }
        /*11-12*/
        /* totals block styling */
        .dt-totals {
            text-align: right;
            margin: 8px 0;
            font-weight: 700;
            font-size: 14px;
        }
            .dt-totals .label {
                margin-right: 12px;
            }
    </style>
    <style>
        .invoice-type, .cd-box {
            display: flex;
            gap: 25px;
            padding: 10px 15px;
            border-radius: 8px;
            background: #f5f7fb;
            border: 1px solid #dcdcdc;
        }
        .inv-radio {
            font-size: 15px;
            font-weight: 600;
        }
        .cd-box {
            justify-content: center;
        }
        .btn1, .SaveButton, .ClearButton {
            float: none !important;
            display: inline-block !important;
        }
    </style>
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
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">CREDIT / DEBIT NOTE</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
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
                    <div class="row mb-3 align-items-center">
                        <div class="col-md-6">
                            <div class="invoice-type">
                                <asp:RadioButton ID="rbSales" runat="server"
                                    GroupName="InvoiceType"
                                    Text=" Sales Invoice"
                                    CssClass="inv-radio" />
                                <%--AutoPostBack="true"--%>
                                <asp:RadioButton ID="rbPurchase" runat="server"
                                    GroupName="InvoiceType"
                                    Text=" Purchase Invoice"
                                    CssClass="inv-radio" />
                                <%--AutoPostBack="true"--%>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div id="divCreditDebit" class="cd-box">
                                <asp:RadioButton ID="rbCreditNote" runat="server"
                                    GroupName="CD"
                                    Text=" Credit Note"
                                    CssClass="inv-radio" />
                                <asp:RadioButton ID="rbDebitNote" runat="server"
                                    GroupName="CD"
                                    Text=" Debit Note"
                                    CssClass="inv-radio" />
                            </div>
                        </div>
                    </div>
                    <div class="x_content">
                        <div class="row">
                            <br />
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">GRN / INV NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtGRNINVNO"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlPartNoName" runat="server"  CssClass="form-control">
                                            <%--OnSelectedIndexChanged="ddlPartNoName_SelectedIndexChanged" AutoPostBack="true"--%>
                                        </asp:DropDownList>
                                        <span id="ddlPartError"
                                            style="display: none; color: red; font-weight: bold;">Please select Reason
                                        </span>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <div class="col-sm-7">
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" AutoPostBack="true" CssClass="btn SaveButton btn1" OnClientClick="return validateForm(); " />
                                    </div>
                                   
                                </div>
                                <div class="form-group row">
                                    <asp:Label runat="server" ID="Label1"
                                        CssClass="blinking-text"
                                        Style="font-size: 15px; color: red;"
                                        Visible="false">
                                    </asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%-- Purchase Invoice - Price Difference--%>
            <asp:Panel ID="pnlPurchasePriceDiff" runat="server" Visible="false">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <asp:GridView ID="Gridview1"
                            runat="server"
                            AutoGenerateColumns="false"
                            CssClass="mydatagrid MOT"
                            Style="width: 90vw"
                            HeaderStyle-CssClass="header"
                            HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center" EmptyDataText="No records found" ShowHeaderWhenEmpty="true">
                            <EmptyDataTemplate>
                                <div style="padding: 15px; text-align: center; color: red; font-weight: bold;">
                                    No records found
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label runat="server"
                                            Text="<%# Container.DataItemIndex + 1 %>" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="GR_NO" HeaderText="GRN NO" />
                                <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE NO" />
                                <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                                <asp:BoundField DataField="INV_DCQTY" HeaderText="INV QTY" />
                                <asp:BoundField DataField="OLD_RATE" HeaderText="OLD RATE" />
                                <asp:TemplateField HeaderText="NEW RATE">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNewRate"
                                            runat="server"
                                            CssClass="form-control text-center"
                                            Width="90px"
                                            Text='<%# Eval("NEW_RATE") %>'
                                            AutoPostBack="false"
                                            OnTextChanged="txtNewRate_TextChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RATE DIFFERENCE">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRateDiff"
                                            runat="server"
                                            Text='<%# Eval("RATE_DIFF") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="TOTAL AMOUNT">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalAmt"
                                            runat="server"
                                            Text='<%# Eval("TOTAL_AMOUNT") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ACTUAL_QTY" HeaderText="ACTUAL QTY" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
            <%-- Purchase Invoice - Part Rejection--%>
            <asp:Panel ID="pnlPurchasePartReject" runat="server" Visible="false">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <asp:GridView ID="Gridview2"
                            runat="server"
                            AutoGenerateColumns="false"
                            DataKeyNames="RATE"
                            CssClass="mydatagrid MOT"
                            Style="width: 90vw"
                            HeaderStyle-CssClass="header"
                            HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center" OnRowDataBound="Gridview2_RowDataBound"
                            EmptyDataText="No records found"
                            ShowHeaderWhenEmpty="true">
                            <EmptyDataTemplate>
                                <div style="padding: 15px; text-align: center; color: red; font-weight: bold;">
                                    No records found
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label runat="server"
                                            Text="<%# Container.DataItemIndex + 1 %>" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="GR_NO" HeaderText="GRN NO" />
                                <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE NO" />
                                <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                                <asp:BoundField DataField="INV_DCQTY" HeaderText="INVOICE QTY" />
                                <asp:BoundField DataField="ACTUAL_QTY" HeaderText="ACTUAL QTY" />
                                <asp:BoundField DataField="REJECTED_QTY" HeaderText="REJECTED QTY" />
                                <asp:BoundField DataField="RATE" HeaderText="RATE" />
                                <asp:TemplateField HeaderText="REJECTED AMOUNT">
                                    <ItemTemplate>
                                        <asp:Label ID="rejectedAmount" runat="server" Text="0" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
            <%-- Sales Invoice - Price Difference--%>
            <asp:Panel ID="pnlSalesPriceDiff" runat="server" Visible="false">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <asp:GridView ID="Gridview3"
                            runat="server"
                            AutoGenerateColumns="false"
                            CssClass="mydatagrid MOT"
                            Style="width: 90vw"
                            HeaderStyle-CssClass="header"
                            HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center" EmptyDataText="No records found" ShowHeaderWhenEmpty="true"
                            OnRowDataBound="Gridview3_RowDataBound">
                            <EmptyDataTemplate>
                                <div style="padding: 15px; text-align: center; color: red; font-weight: bold;">
                                    No records found
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label runat="server"
                                            Text="<%# Container.DataItemIndex + 1 %>" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE NO" />
                                <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                                <asp:BoundField DataField="QTY" HeaderText="INV QTY" />
                                <asp:BoundField DataField="OLD_RATE" HeaderText="OLD RATE" />
                                <asp:TemplateField HeaderText="NEW RATE">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNewRategrid3"
                                            runat="server"
                                            CssClass="form-control text-center"
                                            Width="90px"
                                            Text='<%# Eval("NEW_RATE") %>'
                                            AutoPostBack="false" 
                                            OnTextChanged="QtyOrRate_TextChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RATE DIFFERENCE">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRateDiffgrid3" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="TOTAL AMOUNT">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalAmtgrid3" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
            <%-- Sales Invoice - Part Rejection--%>
            <asp:Panel ID="pnlSalesPartReject" runat="server" Visible="false">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <asp:GridView ID="Gridview4"
                            runat="server"
                            AutoGenerateColumns="false"
                            DataKeyNames="RATE"
                            CssClass="mydatagrid MOT"
                            Style="width: 90vw"
                            HeaderStyle-CssClass="header"
                            HeaderStyle-HorizontalAlign="Center" EmptyDataText="No records found" ShowHeaderWhenEmpty="true"
                            ItemStyle-HorizontalAlign="Center">
                            <EmptyDataTemplate>
                                <div style="padding: 15px; text-align: center; color: red; font-weight: bold;">
                                    No records found
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label runat="server"
                                            Text="<%# Container.DataItemIndex + 1 %>" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="INV_DC_NO" HeaderText="INVOICE NO" />
                                <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                                <asp:BoundField DataField="QTY" HeaderText="INVOICE QTY" />
                                <asp:TemplateField HeaderText="REJECTED QTY">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtRecQtygrid4"
                                            runat="server"
                                            CssClass="form-control text-center"
                                            Width="90px"
                                            Text='<%# Eval("REJECTED_QTY") %>'
                                            AutoPostBack="true" OnTextChanged="txtRecQtygrid4_TextChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="RATE" HeaderText="RATE" />
                                <asp:TemplateField HeaderText="REJECTED AMOUNT">
                                    <ItemTemplate>
                                        <asp:Label ID="rejectedAmountgrid4" runat="server" Text="0" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
            <div class="row" style="display:flex; justify-content: center;">
                <div class="col-md-12">
                    <div style="display: flex; justify-content: center; gap: 10px;">
                        <asp:HiddenField ID="hfRecordID" runat="server" />

                        <asp:Button ID="Save" runat="server" Text="Save"
                            OnClick="Save_Click"
                            CssClass="btn SaveButton btn1" />

                        <asp:Button ID="Clear" runat="server" Text="Clear"
                            OnClick="Clear_Click"
                            CssClass="btn ClearButton btn1"
                            UseSubmitBehavior="false" />
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="gvHistory" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT"
                        Style="width: 90vw; margin: 0 auto;"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center"
                        ItemStyle-HorizontalAlign="Center" EmptyDataText="No records found" ShowHeaderWhenEmpty="true"
                        OnRowCommand="gvHistory_RowCommand">
                        <EmptyDataTemplate>
                            <div style="padding: 15px; text-align: center; color: red; font-weight: bold;">
                                No records found
                            </div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:BoundField DataField="DB_CR_NO" HeaderText="Note No" />
                            <asp:BoundField DataField="DB_CR_DATE" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="DOC_TYPE" HeaderText="Type" />
                            <asp:BoundField DataField="INVOICE_TYPE" HeaderText="Invoice Type" />
                            <asp:BoundField DataField="COMP_ID" HeaderText="COMP ID" Visible="false" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
<asp:LinkButton ID="btnReprint" runat="server"
    CommandName="Reprint"
    CommandArgument='<%# Eval("DB_CR_NO") + "," + Eval("INVOICE_TYPE") + "," + Eval("COMP_ID") %>'
    ToolTip="Re-Print"
    Style="color: green; padding:10px;">
      <i class="fa fa-print"></i>
</asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <%-- Print - Model Popup start--%>
    <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-body">
                    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px" ProcessingMode="Local" AsyncRendering="false"></rsweb:ReportViewer>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <%-- Disable textbox until checkbox checked--%>
              <script type="text/javascript">
                  $(function () {
                      $("#<%= gvHistory.ClientID %>").DataTable({
                      bLengthChange: true,
                      lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                      bFilter: true,
                      bSort: true,
                      bPaginate: true
                  });
              });
              </script>
  
</asp:Content>