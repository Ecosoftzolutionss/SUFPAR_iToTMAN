<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PURCHASE_REPORT.aspx.cs" Inherits="IERP.PURCHASE_REPORT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
<script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>    
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>
<%--        <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />--%>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PURCHASE REQUEST REPORT</span>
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
                                    <label for="Description" class="col-sm-4 col-form-label">PR No </label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txtusername" TabIndex="1" Style="text-transform: uppercase" onkeypress="return isAlphanumeric(event)" ></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtFromDate"  TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>                                   
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-5 col-form-label">Part No/Name</label>
                                <div class="col-sm-7">
                                    <asp:DropDownList ID="ddlcomid" AutoPostBack="True" runat="server" class="form-control js-states" TabIndex="7" AppendDataBoundItems="true" DataTextField="DisplayText" DataValueField="PART_NO" OnSelectedIndexChanged="ddlcomid_SelectedIndexChanged">
                                        <asp:ListItem Value="0">Select Part No/Name</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-5 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate"  TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>                                   
                                    </div>
                                </div>
                            </div>
                        <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">PR Part Type</label>
                                      <div class="col-sm-7">
                                      <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>
                                  </div>
                                </div>

                             <div class="form-group row">
     <label for="Description" class="col-sm-5 col-form-label">Department</label>
       <div class="col-sm-7">
       <asp:DropDownList runat="server" class="form-control" ID="ddldepart" placeholder="Select" TabIndex="6">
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
                      HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PR_NO" HeaderText="PR Number" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_TYPE" HeaderText="PR Type" ItemStyle-HorizontalAlign="Center" />
                       <asp:BoundField DataField="PR_TIMESTAMP" HeaderText="PR DATE" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_PART_NO" HeaderText="Part No" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                       <%-- <asp:BoundField DataField="SPECIFICATION" HeaderText="Spec" ItemStyle-HorizontalAlign="Center" />--%>
                        <asp:BoundField DataField="TYPE" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_QTY" HeaderText="Quantity" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_BALQTY" HeaderText="Bal QTY" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_USERSTAMP" HeaderText="User Name" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_DEPARTMENT" HeaderText="Department" ItemStyle-HorizontalAlign="Center" />
                      <asp:BoundField DataField="PR_DIVISION" HeaderText="Division" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="PR_STATUS" HeaderText="Status" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                </asp:GridView>
                     </div>
            </div>
        </div>
            <asp:Label ID="lblpartno" runat="server" Visible="false" ></asp:Label>
        <asp:Label ID="lblpartname" runat="server" Visible="false"></asp:Label>
    </div>
    <script>
        $("#<%= ddlcomid.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddldepart.ClientID %>").select2({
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
     </script>pt>
</asp:Content>
