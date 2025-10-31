<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BATCHWISE_REPORT.aspx.cs" Inherits="IERP.REPORTS.BATCHWISE_REPORT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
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
        overflow: hidden;    /* Hides overflow content */
        text-align: center;
        padding: 5px;        /* Adjust padding for neatness */
        font-size: 14px;     /* Appropriate font size */
    }
</style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">BATCHWISE REPORT</span>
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
                           
                            <div class="col-lg-5">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label">Part No/Name </label>
                                    <div class="col-sm-7">
                                      <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>
                                    </div>
                          
                            </div></div>
                           
                     <%--   </div>--%>
                        <%--  Adding item names --%>
                       <%-- <div class="row">--%>
                            
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn btn-primary btn1"  OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" OnClick="btnClear_Click"  UseSubmitBehavior="false" />
                        </div>
                            
                    </div>
                         <div class="col-md-6" style="text-align:center">
  <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
</div>
                </div>
            </div>
            
                 <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" style="border:none">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           
                           <asp:BoundField DataField="PART_NO" HeaderText="Part NO" ItemStyle-HorizontalAlign="Center" />
                           <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                            
                            <asp:BoundField DataField="BATCH_NO" HeaderText="Batch NO" ItemStyle-HorizontalAlign="Center" />
                          

                              <asp:BoundField DataField="QTY" HeaderText="Stock in No's" ItemStyle-HorizontalAlign="Center" />
  <asp:BoundField DataField="QTYKGS" HeaderText="Stock In Kg's" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="GR_NO" HeaderText="GR NO" ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField DataField="TIMESTAMP" HeaderText="Date" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="TYPE" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
                     </div>
            
        </div>
    </div>
      
    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2({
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
                                 title: 'Invoice Report'
                             }
                         ]
                     });
                 });
             </script>

</asp:Content>
