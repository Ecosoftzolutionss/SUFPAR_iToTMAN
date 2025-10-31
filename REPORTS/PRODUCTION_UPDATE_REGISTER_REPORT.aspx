<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRODUCTION_UPDATE_REGISTER_REPORT.aspx.cs" Inherits="IERP.PRODUCTION_UPDATE_REGISTER_REPORT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
<script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>    
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PRODUCTION UPDATE REGISTER REPORT</span>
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
                                <label for="Description" class="col-sm-4 col-form-label">Production ID</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                        <asp:TextBox runat="server" class="form-control" ID="txtproducid" TabIndex="1" ></asp:TextBox>
                                        </div>                                   
                                    </div>
                            </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Part No/Name </label>
                                    <div class="col-sm-7">
                                      <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtFromDate"  TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>                                   
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                            <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate"  TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>                                   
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
<%--                                <asp:Button ID="Save" runat="server" Text="Save" TabIndex="10" CssClass="btn btn-primary btn1"  />--%>
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn btn-primary btn1"  OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" OnClick="btnClear_Click"  UseSubmitBehavior="false" />
                        </div>
                            </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-12">
                 <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PRO_NO" HeaderText="Production ID" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="P_FROMDATE" HeaderText="Start Date" 
                                DataFormatString="{0:dd-MM-yyyy}" HtmlEncode="false" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="P_TODATE" HeaderText="End Date" 
                                DataFormatString="{0:dd-MM-yyyy}" HtmlEncode="false" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="WO_NO" HeaderText="Work order NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PROCESS" HeaderText="Process Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PRODUCED_QTY" HeaderText="Produced QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SCRAP_QTY" HeaderText="Scrap QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SCRAP_REASON" HeaderText="Scrap Reason" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MISSED_QTY" HeaderText="Missed QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MISSED_REASON" HeaderText="Missed Reason" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RETURN_QTY" HeaderText="Return QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RETURN_REASON" HeaderText="Return Reason" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LOSS_QTY" HeaderText="Loss QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LOSS_REASON" HeaderText="Loss Reason" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="STORE" HeaderText="Store" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="STATUS" HeaderText="Status" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="USERSTAMP" HeaderText="User Name" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
                     </div>
            </div>
        </div>
<%--        <asp:Label ID="lblcomid" runat="server" Visible="false" ></asp:Label>
        <asp:Label ID="lblcomname" runat="server" Visible="false"></asp:Label>--%>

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
