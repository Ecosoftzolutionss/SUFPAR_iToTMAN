<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/Site.Master"
    CodeBehind="RejectionInvoice.aspx.cs"
    Inherits="IERP.RejectionInvoice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- jQuery -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <!-- DataTables -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" />
    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>

    <!-- Buttons -->
    <link rel="stylesheet" href="https://cdn.datatables.net/buttons/2.4.2/css/buttons.dataTables.min.css" />
    <script src="https://cdn.datatables.net/buttons/2.4.2/js/dataTables.buttons.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/2.4.2/js/buttons.html5.min.js"></script>

    <!-- Excel dependency -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>

    <style>
        .invoice-wrapper {
            padding: 15px;
            background: #ffffff;
            border-radius: 4px;
            margin-left: 60px;
        }

        .table th {
            background-color: #2c5a94;
            color: #ffffff;
            text-align: center;
            font-size: 13px;
        }

        .table td {
            font-size: 13px;
            vertical-align: middle;
        }
    </style>

    <div class="invoice-wrapper">

        <!-- ================= SEARCH PANEL ================= -->
        <div class="row align-items-center mb-3">

            <div class="col-lg-3">
                <div class="d-flex align-items-center">
                    <label class="mb-0 mr-2" style="min-width:90px;">Customer</label>
                    <asp:TextBox ID="txtCustomer" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="col-lg-3">
                <div class="d-flex align-items-center">
                    <label class="mb-0 mr-2" style="min-width:110px;">Part</label>
                    <asp:TextBox ID="txtPart" runat="server"
                        CssClass="form-control" Placeholder="Part No / Name" />
                </div>
            </div>

            <div class="col-lg-3">
                <div class="d-flex align-items-center">
                    <label class="mb-0 mr-2" style="min-width:80px;">From</label>
                    <asp:TextBox ID="txtFromDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>
            </div>

            <div class="col-lg-3">
                <div class="d-flex align-items-center">
                    <label class="mb-0 mr-2" style="min-width:60px;">To</label>
                    <asp:TextBox ID="txtToDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>
            </div>

        </div>

        <!-- BUTTONS -->
        <div class="row mb-3">
            <div class="col-lg-12 text-center">
                <asp:Button ID="btnSearch" runat="server"
                    Text="Search" CssClass="btn btn-primary mr-2"
                    OnClick="btnSearch_Click" />

                <asp:Button ID="btnClear" runat="server"
                    Text="Clear" CssClass="btn btn-dark"
                    OnClick="btnClear_Click" />
            </div>
        </div>

        <!-- ================= GRID ================= -->
        <asp:GridView ID="GridDetail"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-striped"
            ShowHeaderWhenEmpty="true"
            UseAccessibleHeader="true">

            <Columns>

                <asp:TemplateField HeaderText="S.No">
                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" Width="50px" />
                </asp:TemplateField>

                <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No" />
                <asp:BoundField DataField="InvoiceDate" HeaderText="Invoice Date"
                    DataFormatString="{0:dd-MM-yyyy}" />

                <asp:BoundField DataField="CompanyID" HeaderText="Company ID" />
                <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />

                <asp:BoundField DataField="PartNo" HeaderText="Part No" />
                <asp:BoundField DataField="PartName" HeaderText="Part Name" />

                <asp:BoundField DataField="Qty" HeaderText="Qty"
                    ItemStyle-HorizontalAlign="Right" />

                <asp:BoundField DataField="Rate" HeaderText="Rate"
                    ItemStyle-HorizontalAlign="Right"
                    DataFormatString="{0:N2}" />

                <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"
                    ItemStyle-HorizontalAlign="Right"
                    DataFormatString="{0:N2}" />

                <asp:BoundField DataField="UserStamp" HeaderText="User Stamp" />
                <asp:BoundField DataField="TimeStamp" HeaderText="Time Stamp"
                    DataFormatString="{0:dd-MM-yyyy HH:mm}" />

            </Columns>
        </asp:GridView>

    </div>

    <script type="text/javascript">
        function initRejectionInvoiceTable() {

            var tableId = '#<%= GridDetail.ClientID %>';

            if ($.fn.DataTable.isDataTable(tableId)) {
                $(tableId).DataTable().destroy();
            }

            $(tableId).DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Rejected Sales Invoice List'
                    }
                ]
            });
        }
    </script>

</asp:Content>
