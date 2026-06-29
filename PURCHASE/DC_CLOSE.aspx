<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DC_CLOSE.aspx.cs" Inherits="IERP.DC_CLOSE" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">


    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/print-js/1.6.0/print.min.js"></script>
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
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
        }
        .MOT th {
            background: #005BAC;
            color: white;
        }
        .SaveButton {
            background: #005BAC;
            color: white;
        }
        .ClearButton {
            background: #000;
            color: white;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DC CLOSE</span>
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
                                    <label for="Description" class="col-sm-3 col-form-label required">DC</label>
                                    <div class="col-sm-8">
                                        <asp:DropDownList runat="server" class="form-control" ID="DC" AutoPostBack="true" OnSelectedIndexChanged="DC_SelectedIndexChanged">
                                            <asp:ListItem Value="Select DC">Select DC</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-lg-9">
                            <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="row" style="overflow: auto">
<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="mydatagrid MOT" HeaderStyle-CssClass="header" style="width:90vw" DataKeyNames="PART_NO">
    <Columns>
        <asp:BoundField DataField="DC_NO" HeaderText="DC NO" ReadOnly="True" />
        <asp:BoundField DataField="DC_DATE" HeaderText="DC DATE" ReadOnly="True" />
        <asp:BoundField DataField="CHALLAN_DATE" HeaderText="CHALLAN DATE" ReadOnly="True" />
              <asp:BoundField DataField="FG_NO" HeaderText="FG PART NO" ReadOnly="True" visible="false"/>
             <asp:BoundField DataField="FG_PART_NAME" HeaderText="FG PART NAME" ReadOnly="True" visible="false"/>
        <asp:BoundField DataField="PART_NO" HeaderText="IN PART NO" ReadOnly="True" />
        <asp:BoundField DataField="PART_NAME" HeaderText="IN PART NAME" ReadOnly="True" />
        <asp:BoundField DataField="UOM" HeaderText="UOM" ReadOnly="True" />
        <asp:BoundField DataField="RATE" HeaderText="RATE" ReadOnly="True" />
        <asp:BoundField DataField="QTY" HeaderText="QTY" ReadOnly="True" />
        <asp:BoundField DataField="HSN_CODE" HeaderText="HSN CODE" ReadOnly="True" />
        <asp:BoundField DataField="ASS_VALUE" HeaderText="ASS VALUE" ReadOnly="True" />
        <asp:BoundField DataField="BAL_QTY" HeaderText="BAL QTY" ReadOnly="True" />
        <asp:TemplateField HeaderText="REMARKS" ControlStyle-Width="120px">
            <ItemTemplate>
                <asp:TextBox ID="txtRemarks" runat="server" BorderStyle="Groove"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
                    </div>
                    <br />
                    <div style="text-align: center;">
                        <asp:Button ID="Save" runat="server" Text="Save" CssClass="btn SaveButton btn1" TabIndex="10" OnClick="Save_Click" />
                        <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" UseSubmitBehavior="false" OnClick="Clear_Click"/>
                    </div>

                    <br />
                    <div class="col-lg-12 mt-3">
    <asp:GridView ID="GridDetail" runat="server" CssClass="mydatagrid MOT" AutoGenerateColumns="False" HeaderStyle-CssClass="header">
 <Columns>
   <asp:BoundField DataField="DC_NO" HeaderText="DC NO" ReadOnly="True" />
   <asp:BoundField DataField="DC_DATE" HeaderText="DC DATE" ReadOnly="True" />
   <asp:BoundField DataField="CHALLAN_DATE" HeaderText="CHALLAN DATE" ReadOnly="True" />
         <asp:BoundField DataField="FG_NO" HeaderText="FG PART NO" ReadOnly="True" visible="false"/>
        <asp:BoundField DataField="FG_PART_NAME" HeaderText="FG PART NAME" ReadOnly="True" visible="false"/>
   <asp:BoundField DataField="PART_NO" HeaderText=" IN PART NO" ReadOnly="True" />
   <asp:BoundField DataField="PART_NAME" HeaderText="IN PART NAME" ReadOnly="True" />
   <asp:BoundField DataField="UOM" HeaderText="UOM" ReadOnly="True" />
   <asp:BoundField DataField="RATE" HeaderText="RATE" ReadOnly="True" />
   <asp:BoundField DataField="QTY" HeaderText="QTY" ReadOnly="True" />
   <asp:BoundField DataField="HSN_CODE" HeaderText="HSN CODE" ReadOnly="True" />
   <asp:BoundField DataField="ASS_VALUE" HeaderText="ASS VALUE" ReadOnly="True" />
   <asp:BoundField DataField="BAL_QTY" HeaderText="BAL QTY" ReadOnly="True" />
    </Columns>
    </asp:GridView>
</div>

                </div>
            </div>
        </div>
    </div>
    <script>
        $("#<%= DC.ClientID %>").select2({
        });
    </script>
    <script type="text/javascript">
        $(function () {
            $("[id*=GridView1]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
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
</asp:Content>
