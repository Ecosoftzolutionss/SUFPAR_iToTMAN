<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PO_AUTH.aspx.cs" Inherits="IERP.PURCHASE.PO_AUTH" %>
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

    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide();
            }, 2000);
        });
    </script>

    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text { animation: blink 1s infinite; }
        .required::after { content: "*"; color: red; margin-left: 2px; }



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
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PO AUTHORIZE</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">
                            Welcome <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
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
                            
                              <div class="row mb-3" style="display:none">
    <!-- Search Box -->
    <div class="col-md-8">
        <input type="text" class="form-control search-box" placeholder="Search Supplier Name..." 
               id="txtSearch" runat="server" />
    </div>

    <!-- Search Button -->
    <div class="col-md-4">
        <asp:Button ID="btnSearch" runat="server" Text="Search" 
            OnClick="btnSearch_Click" CssClass="btn btn-primary w-100" />
    </div>
</div>


                            <div class="col-lg-5">
                                <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                        <br />
                        <!-- GridView to show PO details -->
                        <asp:GridView ID="gvPOApproval" runat="server" CssClass="table table-bordered table-striped MOT" AutoGenerateColumns="false" OnRowCommand="gvPOList_RowCommand">
                <Columns>
                    <asp:BoundField HeaderText="S.No" DataField="SNo" />
                    <asp:BoundField HeaderText="PO Number" DataField="PONumber" />
                    <asp:BoundField HeaderText="Supplier ID" DataField="CompanyID" />
                    <asp:BoundField HeaderText="Division" DataField="PO_DIVISION" />
                    <asp:BoundField HeaderText="Supplier Name" DataField="CompanyName" />
                    <asp:BoundField HeaderText="Expiry Date" DataField="ExpiryDate" DataFormatString="{0:dd-MM-yyyy}" />
                    <asp:BoundField HeaderText="PO Type" DataField="POType" />
                    <asp:BoundField HeaderText="Total Amount" DataField="TotalAmount" />
                    <asp:BoundField HeaderText="User Name" DataField="UserName" />
                    <asp:TemplateField HeaderText="Action">
                       <ItemTemplate>
                <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewDetails"
                    CommandArgument='<%# Eval("PONumber") %>' CssClass="fa fa-eye" ToolTip="View Details">
                </asp:LinkButton>
            </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
        </div>

    <div class="modal fade" id="poDetailsModal" tabindex="-1" role="dialog">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title">PO Details</h5>
        <button type="button" class="close" data-dismiss="modal">&times;</button>
      </div>
      <div class="modal-body">
        <asp:GridView ID="gvPODetails" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered">
            <Columns>
                <asp:BoundField DataField="SNO" HeaderText="S.No" />
                <asp:BoundField DataField="PO_PART_NO" HeaderText="Part No" />
                <asp:BoundField DataField="PO_PART_NAME" HeaderText="Part Name" />
                <asp:BoundField DataField="PO_QTY" HeaderText="Qty" />
                   <asp:BoundField HeaderText="Rate" DataField="BASIC" />
            </Columns>
        </asp:GridView>
      </div>
      <div class="modal-footer">  
        <asp:Button ID="btnReject" runat="server" Text="Po Authorize" CssClass="btn btn-danger" OnClick="btnReject_Click" />
      </div>
    </div>
  </div>
</div>


    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>

    <!-- JavaScript for validation and DataTable -->
    <script>
        function validateInput(event) {
            var charCode = event.which ? event.which : event.keyCode;
            return (charCode >= 48 && charCode <= 57) || charCode == 46; // Allow numbers and decimal
        }
    </script>

    <script type="text/javascript">
        $(function () {
            $("[id*=GridDetail]").DataTable({
                bLengthChange: true,
                lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                bFilter: true,
                bSort: true,
                bPaginate: true
            });
        });
    </script>
<script type="text/javascript">
    $(document).ready(function () {
        $('#<%= gvPOApproval.ClientID %>').DataTable({
            lengthChange: true,
            pageLength: 10,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            searching: true,
            ordering: true,
            paging: true
        });
    });
</script>

     <script>
         $(document).ready(function () {
             $('#<%= txtSearch.ClientID %>').on('keypress', function (e) {
            if (e.which === 13) {
                $('#<%= btnSearch.ClientID %>').click();
                return false;
            }
        });
    });
     </script>

</asp:Content>
