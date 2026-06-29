<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="STOCK_REPORT.aspx.cs" Inherits="IERP.STOCK_REPORT" %>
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
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">STOCK REPORT</span>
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
        <label for="Description" class="col-sm-4 col-form-label">Stock Type</label>
        <div class="col-sm-7">
            <asp:DropDownList runat="server" class="form-control" ID="ddlStockType" TabIndex="6">
                <asp:ListItem Text="Select Stock Type" Value="" />
                <asp:ListItem Text="Purchase" Value="Purchase" />
                <asp:ListItem Text="Production" Value="Production" />
            </asp:DropDownList>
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
                            </div>
                        <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label">Part Type</label>
                                      <div class="col-sm-7">
                                      <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>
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
            <div class="col-lg-12">
                 <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="PART_ID" CssClass="mydatagrid MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PART_ID" HeaderText="Part Number" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PARTNAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                          <%--  <asp:BoundField DataField="SPECIFICATION" HeaderText="Specification" ItemStyle-HorizontalAlign="Center" />--%>
                            <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="QTY" HeaderText="Stock Qty" ItemStyle-HorizontalAlign="Center" />
                   <%--         <asp:BoundField DataField="QTY_KG" HeaderText="Stock in Kg's" ItemStyle-HorizontalAlign="Center" />--%>
                                   <asp:BoundField DataField="type" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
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

     <script>
         $("#<%= ddlStockType.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>  
    <script type="text/javascript">
         $(document).ready(function () {
             $("[id*=GridDetail]").DataTable({
                 dom: 'Bfrtip',
                 buttons: [
                     {
                         extend: 'excelHtml5',
                         title: 'Stock Report'
                     }
                 ]
             });
         });
     </script>
</asp:Content>
