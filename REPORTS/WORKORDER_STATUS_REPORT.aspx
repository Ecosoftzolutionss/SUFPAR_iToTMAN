<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WORKORDER_STATUS_REPORT.aspx.cs" Inherits="IERP.WORKORDER_STATUS_REPORT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
<script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>    
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">WORK ORDER STATUS REPORT</span>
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
                                <label for="Description" class="col-sm-5 col-form-label">Work order NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtworkorderno" TabIndex="1" ></asp:TextBox>
                                    </div>
                            </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Process Name </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtprocessno" TabIndex="1" ></asp:TextBox>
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
                <asp:BoundField DataField="WO_NO" HeaderText="Work Order NO" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="TimeStamp" HeaderText="Work Order Date" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="Item_No" HeaderText="Part NO" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="item_name" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="QuantitytoProduce" HeaderText="QTY" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="BOM_NO" HeaderText="BOM NO" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="Process" HeaderText="Process Name" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="STATUS" HeaderText="Status" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="UserStamp" HeaderText="User Name" ItemStyle-HorizontalAlign="Center" />
            </Columns>
        </asp:GridView>
    </div>
</div>
        </div>
    </div>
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
