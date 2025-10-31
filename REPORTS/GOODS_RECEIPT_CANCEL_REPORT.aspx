<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GOODS_RECEIPT_CANCEL_REPORT.aspx.cs" Inherits="IERP.REPORTS.GOODS_RECEIPT_CANCEL_REPORT" %>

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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">GOODS RECEIPT CANCEL REPORT</span>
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
                                    <label for="Description" class="col-sm-4 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
                                        <%--        <asp:DropDownList runat="server" class="form-control" ID="ddlcomidname" TabIndex="5" multiple="multiple">
        </asp:DropDownList>--%>
                                        <asp:ListBox ID="ddlcomidname" runat="server" CssClass="form-control" SelectionMode="Multiple"></asp:ListBox>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtFromDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>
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
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label">Part Type</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select" TabIndex="5">
                                        </asp:DropDownList>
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
                            <asp:BoundField DataField="GR_NO" HeaderText="GR NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="GR_DATE" HeaderText="GR Date" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="GE_NO" HeaderText="GE NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="GE_DATE" HeaderText="GE Date" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PO_NO" HeaderText="PO NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMPANY_ID" HeaderText="Company ID" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="COMP_NAME" HeaderText="Company Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SAPPO" HeaderText="SAP PO No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TYPE" HeaderText="TYPE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="INV_DC_NO" HeaderText="Invoice No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="INV_DC_DATE" HeaderText="Invoice Date" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DC_NO" HeaderText="DC No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DC_DATE" HeaderText="DC Date" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part NO" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField DataField="BATCH_NO" HeaderText="Batch NO" ItemStyle-HorizontalAlign="Center" />
                            <%-- <asp:BoundField DataField="MILL_CODE" HeaderText="Mill Code" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="MC_NO" HeaderText="MC NO" ItemStyle-HorizontalAlign="Center" />
                            --%>
                            <asp:BoundField DataField="SCARB" HeaderText="Scrap Wt" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="part_type" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="HSN_CODE" HeaderText="HSN Code" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RATE" HeaderText="Rate" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="INV_DCQTY" HeaderText="INV/DC QTY (NOS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="ACTUAL_QTY" HeaderText="INV/DC QTY (KGS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="VENGRQTY" HeaderText="Vendor GRN QTY" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="VENGRKG" HeaderText="Vendor GRN KG" ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField DataField="DIFFERENCE" HeaderText="DIFFERENCE" ItemStyle-HorizontalAlign="Center" />


                            <asp:BoundField DataField="INPUTQTY" HeaderText="Theoretical QTY(NOS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CHANGEINPUTQTY" HeaderText="Theoretical QTY(KGS)" ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField DataField="TOTAL_AMT" HeaderText="Total" ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField DataField="CGST_PER" HeaderText="CGST PER" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SGST_PER" HeaderText="SGST PER" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IGST_PER" HeaderText="IGST PER" ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField DataField="SGST_RATE" HeaderText="SGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CGST_RATE" HeaderText="CGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IGST_RATE" HeaderText="IGST" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="total_rate" HeaderText="Tota Amt" ItemStyle-HorizontalAlign="Center" />



                            <asp:BoundField DataField="BASICVALUE_INR" HeaderText="Exchange Value" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="FREIGHT_CHARGES" HeaderText="Freight Charges(%)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LANDING_CHARGES" HeaderText="Landing Charges (%)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="INSURANCE" HeaderText="Insurance(%)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="BCD" HeaderText="BCD (%)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SWS" HeaderText="SWS(%)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IGST_CKD" HeaderText="IGST CKD (%)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CLEARANCE" HeaderText="Clearance" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="FREIGHT_CHARGESAMT" HeaderText="Freight Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:N3}" />
                            <asp:BoundField DataField="LANDING_CHARGESAMT" HeaderText="Landing Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:000}" />

                            <asp:BoundField DataField="INSURANCEAMT" HeaderText="Insurance Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:000}" />
                            <asp:BoundField DataField="BCDAMT" HeaderText="BCD Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:000}" />
                            <asp:BoundField DataField="SWSAMT" HeaderText="SWS Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:000}" />
                            <asp:BoundField DataField="IGST_CKDAMT" HeaderText="IGST Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:000}" />
                            <asp:BoundField DataField="CLEARANCEAMT" HeaderText="Clearance Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:000}" />
                            <asp:BoundField DataField="TOTALCOST" HeaderText="Total Cost Amt" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:000}" />



                            <asp:BoundField DataField="ATTR3" HeaderText="Cancel Reason" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TIMESTAMP" HeaderText="Cancel Date " ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <%--        <script>
            $("#<%= ddlcomidname.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>--%>
    <%--    <script>
        $("#<%= ddlcomidname.ClientID %>").select2({
            placeholder: "Select company name(s)",
            allowClear: true
        });
</script>--%>
    <%--    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
            placeholder: "Select company name(s)",
            allowClear: true
        });
    });
</script>--%>

    <%--    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
            placeholder: "Select company name(s)",
            allowClear: true
        });
    });
</script>--%>

    <script>
        $(document).ready(function () {
            $("#<%= ddlcomidname.ClientID %>").select2({
                placeholder: "Select company name(s)",
                allowClear: true
            });
        });
    </script>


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

