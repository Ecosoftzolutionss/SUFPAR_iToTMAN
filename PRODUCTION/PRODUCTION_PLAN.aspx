<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRODUCTION_PLAN.aspx.cs" Inherits="IERP.PRODUCTION_PLAN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

         <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
<script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
<script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 secondsGridDetail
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
        .table-responsive {
            display: inline-table !important;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PRODUCTION UPDATE</span>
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
                    <div class="col-lg-3 ">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-3 col-form-label ">WO No</label>
                            <div class="col-sm-7">
                                <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtwono" Width="220px"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 ">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-3 col-form-label ">Part No</label>
                            <div class="col-sm-7">
                                <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtpartno" Width="220px"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 ">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-3 col-form-label ">Part Name</label>
                            <div class="col-sm-7">
                                <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtpartname" Width="220px"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 ">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-3 col-form-label ">WO Qty</label>
                            <div class="col-sm-7">
                                <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtrequestedqty" Width="220px"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 " style="display:none">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-3 col-form-label ">Status</label>
                            <div class="col-sm-7">
                                <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtstatus" Width="220px"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                 <div class="col-lg-3 " style="display:none">
                        <div class="form-group row">
                            <label for="Description" class="col-sm-3 col-form-label ">Process</label>
                            <div class="col-sm-7">
                                <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="process" Width="220px"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">Machine</label>
                                <div class="col-sm-7">
                                    <asp:DropDownList ID="ddlmachine" runat="server" class="form-control" TabIndex="7" AppendDataBoundItems="true" DataTextField="MACHINE_NAME" DataValueField="ID" Width="220px">
                                        <asp:ListItem Value="0">Select Machine</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    <%--<div class="x_content">
                        <asp:GridView ID="wodetails" runat="server" AutoGenerateColumns="true" DataKeyNames="BOM_NO" CssClass="mydatagrid"
                            HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PART" HeaderText="BOM No" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="PROCESS" HeaderText="Process" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="INPART_NO" HeaderText="Inpart No" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="INPART_NAME" HeaderText="Inpart Name" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="INPUT_TYPE" HeaderText="Input Type" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="USAGE" HeaderText="Usage" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="CAVITY" HeaderText="Cavity" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="OUTPUT_TYPE" HeaderText="Output Type" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="OUPART_NO" HeaderText="Outpart No" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="OUPART_NAME" HeaderText="Outpart Name" ItemStyle-HorizontalAlign="Center" />
                                <asp:TemplateField HeaderText="ACTION">
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                    </div>--%>
                </div>

                <div class="x_panel">
                    <div class="row">
                        <div class="col-lg-3 ">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">From Date</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="txtfromdate" TabIndex="3" TextMode="Date" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3 ">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">To Date</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="txttodate" TabIndex="4" TextMode="Date" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">Produced Qty</label>
                                <div class="col-sm-7">
<asp:TextBox ID="txtprodqty" runat="server" class="form-control" 
             Text="0.00" Width="220px"
         ></asp:TextBox>                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3" style="display:none">


                        <div class="form-group row" >
                            <label for="Description" id="lbl_Store" class="col-sm-4 col-form-label required">Store </label>
                            <asp:DropDownList ID="ddlStore" runat="server" class="form-control" TabIndex="5" DataTextField="StoreRack" AppendDataBoundItems="true" Width="155px">
                                <asp:ListItem Value="0">Select Store</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        </div>
                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label required">Scrap Qty</label>
                                <div class="col-sm-7">
                                   <asp:TextBox ID="txtscrapqty" runat="server" class="form-control" 
             Text="0.00" Width="220px"
         ></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Reason</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtScrapreason" TabIndex="10" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row" style="display:none">
                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Rejected Qty</label>
                                <div class="col-sm-7">
                          <asp:TextBox ID="txtmissedqty" runat="server" class="form-control" 
             Text="0.00" Width="220px"
           ></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Reason</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="txtmissedreason" TabIndex="12" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
<%--                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Return Qty</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" Text="0.00" ID="txtretqty" TabIndex="13" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Reason</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="txtretreason" TabIndex="14" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>--%>
                    </div>
                </div>
                <div class="x_panel">
                    <div class="row">
                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Operator</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="TextBox1" TabIndex="12" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Status</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="TextBox2" TabIndex="12" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Remarks</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" class="form-control" ID="TextBox3" TabIndex="12" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>

<%--                        <div class="col-lg-3">
                            <div class="form-group row">
                                <label for="Description" class="col-sm-3 col-form-label ">Reason</label>
                                <div class="col-sm-7">
                                    <asp:TextBox runat="server" ReadOnly="true" Text="Ok" class="form-control" ID="txtlossreason" TabIndex="18" Width="220px"></asp:TextBox>
                                </div>
                            </div>
                        </div>--%>
                    </div>

                    <%--  Adding item names --%>
                    <div style="text-align: center">
                        <asp:Label runat="server" ID="lbalert" Style="font-size: 20px;padding-bottom:10PX" CssClass="blinking-text" ></asp:Label>
                        <br />
                       
                        <asp:Button runat="server" Text="Save" ID="btn_SaveTransport" class="btn SaveButton btn1" OnClick="btn_SaveTransport_Click" TabIndex="13" />
                        <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" />
                    </div>
                </div>

                <%--  Adding item names --%>

                <div class="col-lg-12">
                    <div class="x_panel">
                        <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="WO_NO" CssClass="mydatagrid table-responsive MOT"
                            HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField DataField="TAX_TYPE" HeaderText="Tax Type" ItemStyle-HorizontalAlign="Center" />--%>
                                <asp:BoundField DataField="WO_NO" HeaderText="WO No" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="PART_NO" HeaderText="Part No" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="PROCESS" HeaderText="Process" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="P_FROMDATE" HeaderText="From Date" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="P_TODATE" HeaderText="To Date" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="PRODUCED_QTY" HeaderText="Produced Qty" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="SCRAP_QTY" HeaderText="Scrap Qty" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="SCRAP_REASON" HeaderText="Reason" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="TIMESTAMP" HeaderText="Date" ItemStyle-HorizontalAlign="Center" />
                           
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Popup -->




    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
    </script>
<%--    <script type="text/javascript">
        function validateTotalQty() {
            let woQty = parseFloat(document.getElementById("<%= txtrequestedqty.ClientID %>").value) || 0;
        let prodQty = parseFloat(document.getElementById("<%= txtprodqty.ClientID %>").value) || 0;
        let scrapQty = parseFloat(document.getElementById("<%= txtscrapqty.ClientID %>").value) || 0;
        let rejQty = parseFloat(document.getElementById("<%= txtmissedqty.ClientID %>").value) || 0;

            let total = prodQty + scrapQty + rejQty;

            if (total > woQty) {
                alert("Produced Qty + Scrap Qty + Rejected Qty cannot be greater than WO Qty (" + woQty + ").");
                document.getElementById("<%= txtprodqty.ClientID %>").value = 0.00;
                document.getElementById("<%= txtscrapqty.ClientID %>").value = 0.00;
                document.getElementById("<%= txtmissedqty.ClientID %>").value = 0.00;
                return false;
            }
            return true;
        }
    </script>--%>




    <script>

</script>


    <script type="text/javascript">
        $(function () {
            $("[id*=GridDetail]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>

    <script>
        // Function to allow only numbers to be entered
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            var inputField = evt.target;
            // Allow only numbers (0-9)
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            if (inputField.value.length === 0 && !(charCode === 55 || charCode === 56 || charCode === 57)) {
                return false;
            }
            return true;
        }
    </script>

    <script>
        function validateRequiredFields() {
            let isValid = true;

            // Get all elements with class 'required' for validation
            document.querySelectorAll('.required-field').forEach(function (element) {
                if (element.value.trim() === "") {
                    isValid = false;
                    element.style.borderColor = "red";  // Highlight empty field
                } else {
                    element.style.borderColor = "";  // Reset border if filled
                }
            });

            // Show alert if any required fields are empty
            if (!isValid) {
                alert("Please fill in all required fields.");
            }

            return isValid;  // Only submit if all fields are valid
        }
    </script>
</asp:Content>
