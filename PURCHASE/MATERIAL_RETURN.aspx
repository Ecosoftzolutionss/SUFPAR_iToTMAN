<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MATERIAL_RETURN.aspx.cs" Inherits="IERP.PURCHASE.MATERIAL_RETURN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <%-- <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />
   <script src="Referpak/dropdown/select2.min.js"></script>
   <script src="Referpak/toplink/bootstrap.bundle.min.js"></script>
    --%>

    <script src="charts.js"></script>
    <script src="main.js"></script>


    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbl_dcerror.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbl_dcerror.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>



    <%--//  error whilie excel upload saving--%>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lblval.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lblval.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 3000); // Stop blinking after 5 seconds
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

        .center-textbox {
            text-align: center; /* Centers the text inside the TextBox */
            width: 100%; /* Optional: Adjusts width to fit the cell */
            padding: 5px; /* Optional: Adds padding for better appearance */
        }

        .editable-textbox {
            border: 2px solid #007bff; /* Blue border */
            background-color: #f9f9f9; /* Light gray background */
        }
    </style>

    <style>
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
        }
    </style>
    <style>
        .hidden-file-upload {
            display: none;
        }

        .custom-file-upload {
            display: inline-block;
            padding: 7px 20px;
            cursor: pointer;
            background-color: #4f52568f;
            color: white;
            border-radius: 4px;
            font-size: 14px;
            text-align: center;
        }

            .custom-file-upload i {
                margin-right: 8px;
            }

            .custom-file-upload:hover {
                background-color: #4f52568f;
            }
    </style>


    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">MATERIAL RETURN</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">

                        <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
                            <asp:Label ID="lbusername" runat="server" Text="Label" Style="color: #28a745"></asp:Label>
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
                                    <label for="Description" class="col-sm-4 col-form-label required">PR Type </label>
                                    <div class="col-sm-7">


                                        <asp:DropDownList ID="ddlMRType" runat="server" class="form-control" TabIndex="1" AppendDataBoundItems="true" Width="220px" AutoPostBack="true" OnSelectedIndexChanged="ddlMRType_SelectedIndexChanged">
                                            <asp:ListItem Text="Select Return Type" Value=""></asp:ListItem>
                                            <asp:ListItem Value="1">Material</asp:ListItem>
                                            <asp:ListItem Value="2">Work Order</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>


                        <div class="row" runat="server" id="partvis">
                            <br />
                            <div class="col-lg-4">
                                <div class="form-group row" style="margin-top: 7px;">
                                    <label for="Description" class="col-sm-4 col-form-label required">Part Number/Name</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name" required="true" AutoPostBack="true" OnSelectedIndexChanged="ddlPartno_name_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-2">
                                <div class="form-group row" style="margin-top: 7px;">
                                    <label for="Description" class="col-sm-3 col-form-label required">Quantity</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox runat="server" class="form-control" ID="qty" onkeypress="return validateInput(event)"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                        </div>

                        <%--  Adding item names --%>



                        <br />

                        <div class="col-md-12" runat="server" id="gridview">
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Work Order</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlbom" required="true" AutoPostBack="true" OnSelectedIndexChanged="ddlbom_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <br />
                            <div class="row" style="overflow: auto">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="mydatagrid" HeaderStyle-CssClass="header">
                                    <Columns>
                                        <asp:BoundField DataField="INPART_NO" HeaderText="Part No" ReadOnly="True" />

                                        <asp:BoundField DataField="INPART_NAME" HeaderText="Part Name" ReadOnly="True" />

                                        <asp:TemplateField HeaderText="QTY" SortExpression="PO_QTY" ControlStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtQty" runat="server" BorderStyle="Groove" onkeypress="return (event.charCode == 8 || event.charCode == 13 || event.charCode == 46) ? true : (event.charCode >= 48 && event.charCode <= 57);" min="1"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="BATCH" SortExpression="BATCH" ControlStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtbat" runat="server" BorderStyle="Groove"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                    </div>


                    <div class="row" style="margin-top: 15px;">
                        <div class="col-md-5">
                            <asp:Label runat="server" ID="error" Style="height: 35px"></asp:Label>
                            <asp:Label runat="server" ID="lbl_dcerror" Style="font-size: 20px;" CssClass="blinking-text"></asp:Label>
                            <asp:Label runat="server" ID="lblval" Style="font-size: 14px;" CssClass="blinking-text"></asp:Label>
                        </div>
                    </div>
                    <br />
                    <div style="text-align: center">
                        <asp:Button runat="server" Text="Save" ID="btnSave" class="btn btn-primary" UseSubmitBehavior="false" OnClick="btnSave_Click" />

                    </div>
                </div>
            </div>
        </div>

        <div class="col-lg-12">
            <div class="row">
                <div class="col-md-12">
                    <div class="x_panel">
                        <div class="x_content">
                            <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"
                                HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DataKeyNames="MRNO">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="TYPE" HeaderText="TYPE" />
                                    <asp:BoundField DataField="MRNO" HeaderText="Material Return No" />
                                    <asp:BoundField DataField="WONO" HeaderText="Work Order No" />
                                    <asp:BoundField DataField="PARTNO" HeaderText="PARTNO" />
                                    <asp:BoundField DataField="PARTNAME" HeaderText="PARTNAME" />
                                    <asp:BoundField DataField="QTY" HeaderText=" Quantity" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <!-- Modal Popup to edit -->


    <%-- Print - Model Popup  start--%>


    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>


    <script>
        $("#<%= ddlPartno_name.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
     <script>
         $("#<%= ddlMRType.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>
    <script>
        $("#<%= ddlbom.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

    <script>
        function showModal1() {
            $('#myModal1').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal1').modal('hide'); // Bootstrap modal method
        }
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

</script>

    <script>
        function validateInput(event) {
            const charCode = event.which || event.keyCode;
            const input = event.target.value;

            // Allow numbers (0-9) and dot (.)
            if ((charCode >= 48 && charCode <= 57) || charCode === 46) {
                // Ensure only one dot is allowed
                if (charCode === 46 && input.includes('.')) {
                    return false;
                }
                return true;
            }
            // Block all other characters
            return false;
        }
    </script>

    <script type="text/javascript">
        function allowDecimal(event) {
            var charCode = (event.which) ? event.which : event.keyCode;

            // Allow control keys (backspace, delete, etc.)
            if (charCode === 8 || charCode === 46) {
                return true;
            }

            // Allow only one decimal point
            var inputValue = event.target.value;
            if (charCode === 46 && inputValue.indexOf('.') !== -1) {
                return false;
            }

            // Allow digits (0-9)
            if (charCode >= 48 && charCode <= 57) {
                return true;
            }

            // If any other key is pressed, don't allow
            return false;
        }
    </script>
</asp:Content>
