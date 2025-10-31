<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DC_REPRINT.aspx.cs" Inherits="IERP.PURCHASE.DC_REPRINT" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.13.1/css/bootstrap-select.min.css">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.13.1/js/bootstrap-select.min.js"></script>



    <script src="charts.js"></script>
    <script src="main.js"></script>


    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbl_dcerror.ClientID %>").removeClass("blinking-text");
            }, 6000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbl_dcerror.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 6000); // Stop blinking after 5 seconds
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lblValidationMessage.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lblValidationMessage.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 6000); // Stop blinking after 5 seconds
        });
    </script>


    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lblValidationMessage.ClientID %>").removeClass("blinking-text");
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lblValidationMessage.ClientID %>");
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

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DC ISSUES REPRINT</span>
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
                                <div class="form-group row ">
                                    <label for="Description" class="col-sm-4 col-form-label required">DC NO</label>
                                    <div class="col-sm-8">
                                        <asp:TextBox runat="server" class="form-control uppercase" ID="txtdcno"  TabIndex="1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-1">
                                <asp:Button ID="search" runat="server" Text="Search" OnClick="search_Click" CssClass="btn btn-primary"  TabIndex="2"/>

                            </div>

                        </div>
                    </div>
                    <asp:Label ID="lblValidationMessage" runat="server" ForeColor="Red" Style="font-size: 20px;" CssClass="blinking-text"></asp:Label>
                    <asp:Label runat="server" ID="lbl_dcerror" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                </div>
            </div>

            <%--Blinking Text--%>


           
        </div>


        <div class="col-lg-12">
            <div class="x_panel">
                <asp:GridView ID="GridViewDisplay" runat="server" AutoGenerateColumns="false" DataKeyNames="DC_NO" CssClass="mydatagrid ">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DC_NO" HeaderText="DC NUMBER" />
                        <asp:BoundField DataField="PO_NO" HeaderText="PO NUMBER" />
                        <asp:BoundField DataField="PR_NO" HeaderText="PR NUMBER" />
                        <asp:BoundField DataField="PO_TYPE" HeaderText="PO TYPE" />
                        <asp:BoundField DataField="PR_TYPE" HeaderText="PR TYPE" />
                        <asp:BoundField DataField="COMPANY_ID" HeaderText="CLIENT ID" />
                        <asp:BoundField DataField="PO_COMPANYNAME" HeaderText="CLIENT NAME" />
                        <asp:BoundField DataField="NET_AMT" HeaderText="TOTAL AMOUNT" />

                        <asp:TemplateField HeaderText="ACTION" SortExpression="">
                            <ItemTemplate>
                                <asp:LinkButton CommandName="Reprint" OnCommand="Unnamed_Command" CommandArgument='<%#Eval("DC_NO") %>' ToolTip="Print" runat="server" Style="padding: 20px; color: green"> <i class="fa fa-print"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
    <%--</div>--%>












    <%-- Print - Model Popup  start--%>

    <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-body">
                    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px" ProcessingMode="Local" AsyncRendering="false"></rsweb:ReportViewer>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            // Restrict input in elements with class 'numeric-only'
            document.querySelectorAll(".numeric-only").forEach(function (textbox) {
                textbox.addEventListener("input", function (e) {
                    this.value = this.value.replace(/[^0-9]/g, ''); // Replace non-numeric characters
                });
            });
        });
    </script>





    <%--Vehicle Number--%>


    <%--Quantity--%>






    <script>
        function showModal() {
            $('#myModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal').modal('hide'); // Bootstrap modal method
        }
    </script>

    <script>
        function showviewModal() {
            $('#viewModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#viewModal').modal('hide'); // Bootstrap modal method
        }
    </script>

    <script>
        function showpreviewModal() {
            $('#PreviewModal').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#PreviewModal').modal('hide'); // Bootstrap modal method
        }
    </script>


    <script>
        function showModal1() {
            $('#myModal1').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal1').modal('hide'); // Bootstrap modal method
        }
    </script>

</asp:Content>
