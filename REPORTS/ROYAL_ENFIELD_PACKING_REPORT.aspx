<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ROYAL_ENFIELD_PACKING_REPORT.aspx.cs" Inherits="IERP.ROYAL_ENFIELD_PACKING_REPORT" %>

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
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">KIT PACKING REPORT</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" data-toggle="dropdown">Welcome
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
                                    <label class="col-sm-4 col-form-label">Part No/Name</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" TabIndex="1"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:Button ID="Search" runat="server" Text="Search" CssClass="btn SaveButton btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" CssClass="btn ClearButton btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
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

        <asp:TemplateField HeaderText="S.No">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="SEMI_PACKING_NO" HeaderText="Semi Packing No" />
        <asp:BoundField DataField="RUNNING_NO" HeaderText="Running No" />
        <asp:BoundField DataField="INPART_NO" HeaderText="Inpart No" />
        <asp:BoundField DataField="INPART_NAME" HeaderText="Inpart Name" />
        <asp:BoundField DataField="OUTPART_NO" HeaderText="Outpart No" />
        <asp:BoundField DataField="OUTPART_NAME" HeaderText="Outpart Name" />
        <asp:BoundField DataField="SCANNED_QTY" HeaderText="Scanned Qty" />
        <asp:BoundField DataField="STATUS" HeaderText="Status" />
        <asp:BoundField DataField="F_USER_STAMP" HeaderText="User Stamp" />

        <asp:TemplateField HeaderText="Time Stamp">
            <ItemTemplate>
                <%# Eval("F_TIME_STAMP") != DBNull.Value ? Convert.ToDateTime(Eval("F_TIME_STAMP")).ToString("dd-MM-yyyy") : "" %>
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>

</asp:GridView>
                       
                </div>
            </div>
        </div>
    </div>

   <script>
       $(document).ready(function () {
           $("#<%= ddlPartNoName.ClientID %>").select2({
            placeholder: "Select Part No/Name",
            allowClear: true
        });
    });
   </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=GridDetail]").DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: function () {
                            var partno = $('#<%= ddlPartNoName.ClientID %>').val();
                            var fromDate = $('#<%= txtFromDate.ClientID %>').val();
                            var toDate = $('#<%= txtToDate.ClientID %>').val();
                            var partnoText = $('#<%= ddlPartNoName.ClientID %> option:selected').text();

                            var title = 'Royal Enfield Packing Report';

                            if (partno && partno.trim() !== '') {
                                title += ' - ' + partnoText;
                            }
                            if (fromDate && fromDate.trim() !== '') {
                                title += ' - ' + fromDate;
                            }
                            if (toDate && toDate.trim() !== '') {
                                title += ' - ' + toDate;
                            }

                            return title;
                        }
                    }
                ]
                // 👈 NEW: destroy, responsive, scrollX, scrollCollapse, autoWidth,
                // paging/searching/ordering/info, lengthMenu, pageLength — anni tీసేsam.
                // Manual Packing Report lo unna simple config ki match chesam,
                // ade header break/column-cut issue ki karanam ee extra options.
            });
        });
    </script>
</asp:Content>
