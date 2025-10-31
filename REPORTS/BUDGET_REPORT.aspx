<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BUDGET_REPORT.aspx.cs" Inherits="IERP.REPORTS.BUDGET_REPORT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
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
        .mydatagrid {
            height: auto;
            overflow-y: auto;
            display: block;
        }

        .header {
            white-space: nowrap; /* Prevents wrapping */
            overflow: hidden; /* Hides overflow content */
            text-align: center;
            padding: 5px; /* Adjust padding for neatness */
            font-size: 14px; /* Appropriate font size */
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">BUDGET REPORT</span>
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
                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label">FinYear</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddfinyear" placeholder="Select" TabIndex="6">
                                            <asp:ListItem Text="Select" Value="" />
                                            <asp:ListItem Text="2025-2026" Value="2025-2026" />
                                            <asp:ListItem Text="2026-2027" Value="2026-2027" />
                                            <asp:ListItem Text="2027-2028" Value="2027-2028" />
                                            <asp:ListItem Text="2028-2029" Value="2028-2029" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label">Department</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddldepart" placeholder="Select" TabIndex="6">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2">
    <div class="form-group row">
        <label for="Description" class="col-sm-3 col-form-label">Division</label>
        <div class="col-sm-7">
            <asp:DropDownList runat="server" class="form-control" ID="ddldiv" placeholder="Select" TabIndex="6">
            </asp:DropDownList>
        </div>
    </div>
</div>
                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label">Month</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddmonth" placeholder="Select" TabIndex="6">
                                            <asp:ListItem Text="Select" Value="" />
                                            <asp:ListItem Text="JANUARY" Value="JANUARY" />
                                            <asp:ListItem Text="FEBRUARY" Value="FEBRUARY" />
                                            <asp:ListItem Text="MARCH" Value="MARCH" />
                                            <asp:ListItem Text="APRIL" Value="APRIL" />
                                            <asp:ListItem Text="MAY" Value="MAY" />
                                            <asp:ListItem Text="JUNE" Value="JUNE" />
                                            <asp:ListItem Text="JULY" Value="JULY" />
                                            <asp:ListItem Text="AUGUST" Value="AUGUST" />
                                            <asp:ListItem Text="SEPTEMBER" Value="SEPTEMBER" />
                                             <asp:ListItem Text="OCTOBER" Value="OCTOBER" />
                                             <asp:ListItem Text="NOVEMBER" Value="NOVEMBER" />
                                             <asp:ListItem Text="DECEMBER" Value="DECEMBER" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                             <div class="col-md-3">
     <asp:HiddenField ID="hfRecordID" runat="server" />
     <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn btn-primary btn1" OnClick="btnSearch_Click" />
     <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
 </div>


                        </div>
                        <%--  Adding item names --%>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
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
                            <asp:BoundField DataField="FIN_YEAR" HeaderText="FIN YEAR" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DEPARTMENT" HeaderText="DEPARTMENT" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DIVISION" HeaderText="DIVISION" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="BUDGET" HeaderText="TOTAL BUDGET" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="JAN_PLAN" HeaderText="JAN PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="JAN_ACTUAL" HeaderText="JAN USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="JAN_BAL" HeaderText="JAN BALANCE" ItemStyle-HorizontalAlign="Center" />



                            <asp:BoundField DataField="FEB_PLAN" HeaderText="FEB PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="FEB_ACTUAL" HeaderText="FEB USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="FEB_BAL" HeaderText="FEB BALANCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="MAR_PLAN" HeaderText="MAR PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MAR_ACTUAL" HeaderText="MAR USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MAR_BAL" HeaderText="MAR BALANCE" ItemStyle-HorizontalAlign="Center" />




                            <asp:BoundField DataField="APRIL_PLAN" HeaderText="APRIL PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="APRIL_ACTUAL" HeaderText="APRIL USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="APRIL_BAL" HeaderText="APRIL BALANCE" ItemStyle-HorizontalAlign="Center" />



                            <asp:BoundField DataField="MAY_PLAN" HeaderText="MAY PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MAY_ACTUAL" HeaderText="MAY USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MAY_BAL" HeaderText="MAY BALANCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="JUNE_PLAN" HeaderText="JUNE PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="JUNE_ACTUAL" HeaderText="JUNE USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="JUNE_BAL" HeaderText="JUNE BALANCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="JULY_PLAN" HeaderText="JULY PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="JULY_ACTUAL" HeaderText="JULY USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="JULY_BAL" HeaderText="JULY BALANCE" ItemStyle-HorizontalAlign="Center" />



                            <asp:BoundField DataField="AUG_PLAN" HeaderText="AUG PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="AUG_ACTUAL" HeaderText="AUG USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="AUG_BAL" HeaderText="AUG BALANCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="SEP_PLAN" HeaderText="SEP PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SEP_ACTUAL" HeaderText="SEP USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SEP_BAL" HeaderText="SEP BALANCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="OCT_PLAN" HeaderText="OCT PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="OCT_ACTUAL" HeaderText="OCT USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="OCT_BAL" HeaderText="OCT BALANCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="NOV_PLAN" HeaderText="NOV PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="NOV_ACTUAL" HeaderText="NOV USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="NOV_BAL" HeaderText="NOV BALANCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="DEC_PLAN" HeaderText="DEC PLAN" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DEC_ACTUAL" HeaderText="DEC USED" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DEC_BAL" HeaderText="DEC BALANCE" ItemStyle-HorizontalAlign="Center" />



                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <script>
        $("#<%= ddldepart.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
     <script>
         $("#<%= ddfinyear.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>
     <script>
         $("#<%= ddmonth.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>
      <script>
          $("#<%= ddldiv.ClientID %>").select2({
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
                        title: 'Budget Report'
                    }
                ]
            });
        });
    </script>

</asp:Content>
