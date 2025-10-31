<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DC_CANCEL_REPORT.aspx.cs" Inherits="IERP.REPORTS.DC_CANCEL_REPORT" %>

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
            overflow: hidden; /* Hides overflow content */
            text-align: center;
            padding: 5px; /* Adjust padding for neatness */
            font-size: 14px; /* Appropriate font size */
        }
    </style>
    <style>
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important; /* Fixed height for the dropdown */
            overflow-y: auto; /* Enable scrolling */
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DELIVERY CHALLAN REPORT</span>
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
                                    <label for="Description" class="col-sm-5 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
                                        <%--                                      <asp:DropDownList runat="server" class="form-control" ID="ddlcomidname" placeholder="Select" TabIndex="5">
                                      </asp:DropDownList>--%>
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" placeholder="Select" SelectionMode="Multiple"></asp:ListBox>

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
                                            <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--  Adding item names --%>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn btn-primary btn1" OnClick="btnSearch_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" OnClick="btnClear_Click" UseSubmitBehavior="false" />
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
                            <asp:BoundField DataField="DC_NO" HeaderText="DC NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DC_DATE" HeaderText="DC Date" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DC_TYPE" HeaderText="DC Type" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PONO" HeaderText="PO NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMPANY_ID" HeaderText="Company ID" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMP_NAME" HeaderText="Company Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="VEHICLE_NO" HeaderText="Vehicle No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="ATTR1" HeaderText="Batch No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="INPART_NO" HeaderText="OutGoing Part" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="ISSUE_WT" HeaderText="Qty in No's" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="ATTR2" HeaderText="Qty Kg's" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SPECIFICATION" HeaderText="Part Spec" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="QTY" HeaderText="Dc QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="BAL_QTY" HeaderText="Bal QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RATE" HeaderText="Rate" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_RATE" HeaderText="PO Price" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TOTAL_AMT" HeaderText="Total Amount" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SGST_RATE" HeaderText="SGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CGST_RATE" HeaderText="CGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IGST_RATE" HeaderText="IGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="NET_AMT" HeaderText="Total Invoice" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TYPE" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MATERIAL_TYPE" HeaderText="Material Type" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="YIELD_QTY_NOS" HeaderText="Yield Qty (Nos)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="YIELD_QTY_KG" HeaderText="Yield Qty (Kg)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SCRAP" HeaderText="SCRAP" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PREPAREDBY" HeaderText="PREPAREDBY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="ATTR3" HeaderText="Cancel Reason" ItemStyle-HorizontalAlign="Center" />

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
        <asp:Label ID="lblcomid" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="lblcomname" runat="server" Visible="false"></asp:Label>
    </div>

    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <%--<script>
    $("#<%= ddlcomidname.ClientID %>").select2({
        /*placeholder: "Select a company name/id Type",*/
        /*allowClear: true*/
    });
</script>   --%>

    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
                            placeholder: "Select company name(s)",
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
                        title: 'Invoice Report'
                    }
                ]
            });
        });
    </script>

</asp:Content>


