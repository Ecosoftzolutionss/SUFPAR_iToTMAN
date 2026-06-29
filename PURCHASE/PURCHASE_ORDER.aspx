<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PURCHASE_ORDER.aspx.cs" Inherits="IERP.PURCHASE_ORDER" EnableEventValidation="false" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">

    <%--  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">--%>
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>


    <script src="charts.js"></script>
    <script src="main.js"></script>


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

        .accordion {
            background-color: #c9b9c56e;
            color: #121111;
            cursor: pointer;
            padding: 15px;
            width: 100%;
            text-align: left;
            border: none;
            outline: none;
            transition: 0.4s;
            font-size: 16px;
            border-radius: 5px;
        }

            .active, .accordion:hover {
                background-color: #c9b9c56e;
            }

        .panel {
            display: none;
            padding: 15px;
            background-color: #f9f9f9;
            border: 1px solid #ccc;
            margin-top: 5px;
            border-radius: 5px;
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
    </style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PURCHASE ORDER</span>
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
    <asp:ScriptManager runat="server"></asp:ScriptManager>
    <div class="right_col" role="main">
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">

                    <div class="x_content">
                        <%-- <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                             <ContentTemplate>--%>
                        <div class="row" hidden>
                            <br />
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">PR Number </label>
                                    <div class="col-sm-6">
                                        <asp:TextBox runat="server" class="form-control" ID="txtprno" Style="width: fit-content;" TabIndex="1"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Button ID="Search" runat="server" Text="Search" TabIndex="6" CssClass="btn btn-primary" OnClick="Search_Click" Style="height: 30px; width: -webkit-fill-available;" />

                                    </div>
                                </div>
                            </div>


                            <asp:Label ID="prnoser" runat="server" Text="Label" Visible="false"></asp:Label>

                        </div>
                        <%-- </ContentTemplate>
                          </asp:UpdatePanel>--%>

                        <div class="row" style="margin-top: 10px;">
                            <!-- Company Dropdown -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="ddlcomid" class="col-sm-3 col-form-label required">Supplier No/Name</label>
                                    <div class="col-sm-6">
                                        <asp:DropDownList ID="ddlcomid" AutoPostBack="True" runat="server" class="form-control js-states"
                                            TabIndex="1" AppendDataBoundItems="true" DataTextField="COMP_ID" DataValueField="ID"
                                            OnSelectedIndexChanged="ddlcomid_SelectedIndexChanged" Style="width: 110%;">
                                            <asp:ListItem Value="0">Select Company Id/Name</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <!-- PO Type Dropdown -->
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="ddlpotype" class="col-sm-3 col-form-label required">PO Type</label>
                                    <div class="col-sm-6">
                                        <asp:DropDownList ID="ddlpotype" runat="server" class="form-control" TabIndex="2"
                                            AppendDataBoundItems="true" DataTextField="PO_TYPE" DataValueField="ID"
                                            OnSelectedIndexChanged="ddlcomid_SelectedIndexChanged">
                                            <asp:ListItem Value="0">Select PO Type</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <!-- Expiry Date Input -->
<%--                            <div class="col-lg-3" style="width: 10.33%;">
                                <div class="form-group row">
                                    <label for="txtexpirydate" class="col-sm-3 col-form-label required">Expiry Date</label>
                                    <div class="col-sm-6">
                                        <asp:TextBox runat="server" class="form-control" ID="txtexpirydate" TabIndex="3" />
                                    </div>
                                </div>
                            </div>--%>
                              <div class="col-lg-3">
    <div class="form-group row">
        <label for="toDate" class="col-sm-3 col-form-label required">Expiry Date</label>
        <div class="col-sm-6">
            <div class="input-group date">
                <asp:TextBox 
                    ID="txtexpirydate" 
                    runat="server" 
                    CssClass="form-control" 
                    TextMode="Date" 
                    placeholder="Expiry Date">
                </asp:TextBox>
            </div>
        </div>
    </div>
</div>

                            <!-- Tax Type Dropdown (inside UpdatePanel) -->
                            <div class="col-lg-3">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <div class="form-group row">
<label for="ddltax" class="col-sm-3 col-form-label required">Tax Type</label>
<div class="col-sm-6">
    <asp:DropDownList ID="ddltax" runat="server" class="form-control" TabIndex="5"
        AppendDataBoundItems="true" AutoPostBack="true" DataTextField="TAX_TYPE"
        DataValueField="ID" OnSelectedIndexChanged="ddltax_SelectedIndexChanged">
        <asp:ListItem Value="0">Tax Type</asp:ListItem>
    </asp:DropDownList>
</div>

                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>

                            <!-- Alert Label -->

                        </div>
                        <div class="row">
                            <br />
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label ">Notes </label>
                                    <div class="col-sm-6">
                                        <asp:TextBox runat="server" class="form-control" ID="txtrem"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">Department </label>
                                    <div class="col-sm-6">
                                        <asp:DropDownList ID="ddldep" runat="server" class="form-control" TabIndex="2"
                                            AppendDataBoundItems="true" DataTextField="DEPT_NAME" DataValueField="ID">
                                            <asp:ListItem Value="0">Select Department</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label ">Ref No & Date </label>
                                    <div class="col-sm-6">
                                        <asp:TextBox runat="server" class="form-control" ID="txtrefno"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label ">Currency </label>
                                    <div class="col-sm-4">
                                        <%-- <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                            <ContentTemplate>--%>
                                        <asp:DropDownList ID="ddlcur" runat="server" class="form-control" TabIndex="2"
                                            AppendDataBoundItems="true" DataTextField="CURR_SYM" DataValueField="ID">
                                        </asp:DropDownList>
                                        <%--</ContentTemplate>
                                        </asp:UpdatePanel>--%>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:TextBox runat="server" class="form-control" TabIndex="32" ID="txtcurvalue" Text="1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                         <div class="row" style="margin-top: 10px;">
     <!-- Partname Dropdown -->
     <div class="col-lg-3">
         <div class="form-group row">
             <label for="ddlpartno" class="col-sm-3 col-form-label required">Part No/Name</label>
             <div class="col-sm-6">
                 <asp:DropDownList ID="ddlpartno" AutoPostBack="True" runat="server" class="form-control js-states"
                     TabIndex="1" AppendDataBoundItems="true" DataTextField="Part_No_Name" DataValueField="PART_NO"
                     OnSelectedIndexChanged="ddlpartno_SelectedIndexChanged" Style="width: 110%;">
                     <asp:ListItem Value="0">Select Part No</asp:ListItem>
                 </asp:DropDownList>
             </div>
         </div>
     </div>

     <!-- Qty Input-->
     <div class="col-lg-3">
         <div class="form-group row">
             <label for="ddlpotype" class="col-sm-3 col-form-label required">Quantity</label>
              <div class="col-sm-6">
      <asp:TextBox runat="server" class="form-control" ID="txtqty" TabIndex="3" />
  </div>
         </div>
     </div>

     <!-- UOM -->
     <div class="col-lg-2">
         <div class="form-group row">
             <label for="txtexpirydate" class="col-sm-4 col-form-label">UOM</label>
             <div class="col-sm-5">
                 <asp:TextBox runat="server" class="form-control" ID="txtuom" TabIndex="3" ReadOnly="true"/>
             </div>
         </div>
     </div>

     <!-- Rate -->
     <div class="col-lg-2">
                 <div class="form-group row">
                     <label for="ddltax" class="col-sm-4 col-form-label">Rate</label>
                     <div class="col-sm-5">
                      <%--<asp:TextBox runat="server" class="form-control" ID="txtrate" TabIndex="3" ReadOnly="true"/>--%>
                         <asp:TextBox 
    runat="server" 
    class="form-control" 
    ID="txtrate"
    onkeypress="return isNumberOrDecimal(event)"
    oninput="validateDecimalInput(this)" />

                  </div>
                 </div>
     </div>

                              <!-- HSN -->
                               <div class="col-lg-2">
              <div class="form-group row">
                  <label for="ddltax" class="col-sm-4 col-form-label">HSN Code</label>
                  <div class="col-sm-6">
                   <asp:TextBox runat="server" class="form-control" ID="txthsncode" TabIndex="3" ReadOnly="true"/>
               </div>
              </div>
  </div>
                             <!-- === NEW ADDRESSES ROW === -->

    <div class="col-lg-3">
        <div class="form-group row">
            <label for="ddlcomid7" class="col-sm-3 col-form-label required">
                Delivery Supplier No/Name
            </label>
            <div class="col-sm-6">
                <asp:DropDownList 
                    ID="ddlcomid7"
                    runat="server"
                    AutoPostBack="True"
                    CssClass="form-control js-states"
                    TabIndex="1"
                    AppendDataBoundItems="true"
                    DataTextField="COMP_ID"
                    DataValueField="ID"
                    Style="width: 110%;">
                    <asp:ListItem Value="0">Select Supplier Id/Name</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
    </div>
                             <!-- === NEW TERMS & CONDITIONS (Auto Numbering) === -->

    <div class="col-lg-12">
        <div class="form-group row">
            <label for="txtTermsConditions" class="col-sm-3 col-form-label required">
                PO Terms & Conditions
            </label>
            <div class="col-sm-12">
            <asp:TextBox ID="txtTermsConditions" runat="server" 
                CssClass="form-control" 
                TextMode="MultiLine" 
                Style="resize: vertical; font-family: monospace; font-size: 15px;">
            </asp:TextBox>
            </div>
        </div>
    </div>

 </div>
                           <div class="container">
                                <div class="row">
     <div class="col-md-5" style="text-align: center">
         <asp:Label runat="server" ID="Label1" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
     </div>
     <div class="col-md-6">
         <asp:Button runat="server" Text="Add" ID="btn_Add" OnClick="Add_Click"  class="btn SaveButton btn1" TabIndex="21"  />

         <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="22" CssClass="btn ClearButton btn1" UseSubmitBehavior="false" OnClick="btn_clear_Click" CausesValidation="false" />
     </div>
 </div>
                               </div>



                        <div class="container">
                            <button class="accordion" type="button">Terms & Condition</button>
                            <div class="panel">
                                <div class="row">
                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">Price Basis </label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="32" ID="txtpricebasis" Style="text-transform: uppercase" Text="DOOR DELIVERY"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">Place of Delivery</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="36" ID="txtpldeli" Style="text-transform: uppercase" Text="AT OUR WORKS"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">CGST</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="40" ID="txtcgst" Style="text-transform: uppercase" Text="AS ABOVE"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="StuffQuantity" class="col-sm-5 col-form-label">SGST</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="44" ID="txtsgst" Style="text-transform: uppercase" Text="AS ABOVE"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Stuff1" class="col-sm-5 col-form-label">Freight Amt</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="44" ID="txtfreamt" Style="text-transform: uppercase" Text="0"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">IGST</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="33" ID="txtigst" Style="text-transform: uppercase" Text="NA"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Insurance</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="37" ID="txtinsurance" Style="text-transform: uppercase" Text="INCLUSIVE"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Warranty</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="41" ID="txtwarranty" Style="text-transform: uppercase" Text="FREE FROM MFG. DEFECTS"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Material Test Certificate Required</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="45" ID="txtmatcertificate" Style="text-transform: uppercase" Text="REQUIRED"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Stuff1" class="col-sm-5 col-form-label">Pkg Amt</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="44" ID="txtpkgamt" Text="0"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Delivery</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="34" ID="txtdelivery" Style="text-transform: uppercase" Text="IMMEDIATE"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Despatch Mode</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="38" ID="txtdesmode" Style="text-transform: uppercase" Text="BY YOUR OWN ARRANGEMENT"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Payment Terms</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="42" ID="txtpayterms" Style="text-transform: uppercase" Text="30 DAYS CREDIT"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Inspection</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="46" ID="txtinspection" Style="text-transform: uppercase" Text="AT OUR WORKS"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Stuff1" class="col-sm-5 col-form-label">Dynamic Name</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="44" ID="txtdynname" Style="text-transform: uppercase" Text="0"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Loading Charges</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="35" ID="txtloadingcharge" Style="text-transform: uppercase" Text="NA"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Qty. of Variation</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="39" ID="txtvariation" Style="text-transform: uppercase" Text="NA"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Pkg. & Forwarding</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="43" ID="txtpkg" Style="text-transform: uppercase" Text="INCLUSIVE"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Freight</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="47" ID="txtfreight" Style="text-transform: uppercase" Text="INCLUSIVE"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Stuff1" class="col-sm-5 col-form-label">Dynamic Value</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="44" ID="txtdynvalue" Style="text-transform: uppercase" Text="0"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>

                        </div>
                        <br />
                        <div class="col-lg-6">
                            <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                        <br />
                        <br />
                        <div class="row" style="overflow: auto">
                          
                            <%--New Grid--%>
                            <asp:GridView ID="gvDetails" CssClass="mydatagrid MOT" HeaderStyle-CssClass="header" runat="server" AutoGenerateColumns="false" Style="width: 90vw;">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" ControlStyle-Width="10px" SortExpression="">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="chkHeader_CheckedChanged" />
                                            <asp:Label ID="lblSelect" runat="server" Text="Select"></asp:Label>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Part No" ControlStyle-Width="90px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtpartno" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NO") %>' Text='<%# Eval("PART_NO") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Part Name" ControlStyle-Width="90px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtpartname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("PART_NAME") %>' Text='<%# Eval("PART_NAME") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="UOM" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtuom" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("UOM") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="HSNCODE" ControlStyle-Width="90px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txthsn" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("CHAPTER_HEADING") %>' Text='<%# Eval("CHAPTER_HEADING") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qty" ControlStyle-Width="80px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtqty" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("STUFF_QTY") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Rate" ControlStyle-Width="90px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtrate" BackColor="White" Enabled="false" BorderStyle="None" Text='<%# Eval("RATE") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PO Quantity" ControlStyle-Width="80px">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtpoqty" BorderStyle="Groove" Text='<%# Eval("STUFF_QTY") %>' type="text" onkeypress="return isNumberOrDecimal(event)" oninput="validateDecimalInput(this)"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Amt" ControlStyle-Width="90px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtamt" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SGST %" ControlStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtsgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SGST  Amount" ControlStyle-Width="90px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtsgstamt" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CGST %" ControlStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtcgst" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CGST  Amount" ControlStyle-Width="90px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtcgstamt" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="IGST rate" ControlStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtigst" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="IGST Amount" ControlStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtigstamt" BackColor="White" Enabled="false" BorderStyle="None" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <br />
                        <div style="text-align: center;">
                            <asp:Button ID="savePrint" runat="server" Text="Save & Print" TabIndex="11" CssClass="btn SaveButton" OnClick="savePrint_Click" Visible="false" OnClientClick="hideSaveButton();"/>
                            <%--<asp:Button ID="clear" runat="server" Text="Clear" TabIndex="12" CssClass="btn btn-primary" OnClick="clear_Click" Visible="false" />--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>


        <div class="row" style="width: 100%; margin: 0;">
            <div class="col-lg-12">
                <div class="x_panel" style="width: 100%; margin-bottom: 10px; padding: 10px 17px; display: inline-block; background: #fff; border: 1px solid #E6E9ED; position: relative;">

                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="MOT" OnRowDataBound="GridDetail_RowDataBound"
                        Style="width: 100%; border-collapse: collapse; margin: 0;">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PO_NO" HeaderText="PO NUMBER" />
                            <asp:BoundField DataField="PR_NO" HeaderText="PR NUMBER" visible="false"/>
                            <asp:BoundField DataField="PO_COMPANYID" HeaderText="SUPPLIER ID" />
                            <asp:BoundField DataField="DEP_BRIEF" HeaderText="DEPARTMENT NAME" />
                            <asp:BoundField DataField="PO_COMPANYNAME" HeaderText="SUPPLIER NAME" />
                            <asp:BoundField DataField="PO_EXPIRYDATE" HeaderText="EXPIRY DATE" DataFormatString="{0:dd-MM-yyyy}" />
                            <asp:BoundField DataField="PO_TYPE" HeaderText="PO TYPE" />
                            <asp:BoundField DataField="PO_NET_AMT" HeaderText="TOTAL AMOUNT" />
                            <asp:BoundField DataField="PO_USERSTAMP" HeaderText="USER NAME" />
                            <asp:BoundField DataField="PO_STATUS" HeaderText="STATUS"/>
                            <%--//--%>
                            <asp:TemplateField HeaderText="ACTION">
    <ItemTemplate>
        <asp:LinkButton runat="server"
            CommandName="Reprint"
            OnCommand="Reprint_Command"
            CommandArgument='<%# Eval("PO_NO") %>'
            ToolTip="Print"
            Style="padding: 10px; color: green;">
            <i class="fa fa-print"></i>
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>

            </div>
        </div>

    </div>

    <%--  //// print modal start  /////--%>
    <%--    <div id="PRINT" class="modal fade" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <!-- Modal Content: begins -->
            <div class="modal-content">
                <!-- Modal Body -->
                <div class="modal-body">
                    <div class="body-message">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="500px"></rsweb:ReportViewer>
                    </div>
                </div>
            </div>
        </div>
    </div>--%>

    <%--     //// print modal end  /////--%>


    <%-- Reprint - Model Popup  start--%>

    <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">

                <div class="modal-body">
                    <%-- <asp:ScriptManager runat="server" ID="ScriptManager2"></asp:ScriptManager>--%>
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px" ProcessingMode="Local" AsyncRendering="false"></rsweb:ReportViewer>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <asp:Label ID="lblcomid" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblcomname" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbusedbudget" runat="server" Visible="false"></asp:Label>

    <script type="text/javascript">
        $(document).ready(function () {
            var ta = $("#<%= txtTermsConditions.ClientID %>");

        ta.on('keydown', function (e) {

            // Handle first typing → add "1. "
            var val = this.value;

            // Ignore special keys
            if (e.key.length === 1 && val.trim() === '') {
                this.value = '1. ' + e.key;
                e.preventDefault();
                return;
            }

            // ENTER logic
            if (e.keyCode === 13) {                     // Enter key
                var cursorPos = this.selectionStart;
                var val = this.value;
                var beforeCursor = val.substring(0, cursorPos);
                var lines = beforeCursor.split(/\r?\n/);
                var lastLine = lines[lines.length - 1];

                var insert = '';

                // Last line already numbered?
                var match = lastLine.match(/^(\d+)\.\s*/);
                if (match) {
                    var nextNum = parseInt(match[1]) + 1;
                    insert = '\n' + nextNum + '. ';
                }
                // First line empty → start with 1.
                else if (lines.length === 1 && lastLine.trim() === '') {
                    insert = '1. ';
                }
                // Find previous numbered line and continue
                else {
                    for (var i = lines.length - 2; i >= 0; i--) {
                        var m = lines[i].match(/^(\d+)\.\s*/);
                        if (m) {
                            var nextNum = parseInt(m[1]) + 1;
                            insert = '\n' + nextNum + '. ';
                            break;
                        }
                    }
                    if (insert === '') insert = '\n';
                }

                this.value = beforeCursor + insert + val.substring(cursorPos);
                this.selectionStart = this.selectionEnd = cursorPos + insert.length;
                e.preventDefault();
            }
        });

        
        //if (ta.val().trim() === '') {
        //    ta.val('1. ');
        //}
    });
    </script>
                            <script type="text/javascript">
                                function hideSaveButton() {
                                    document.getElementById('<%= savePrint.ClientID %>').style.display = 'none';
                                }
                            </script>
    <script type="text/javascript">
        function showModal() {
            $('#PRINT').modal('show'); // Bootstrap modal method
        }
        function hideModal() {
            $('#PRINT').modal('hide'); // Bootstrap modal method
        }
    </script>
    <script>
        const acc = document.querySelector('.accordion');
        const panel = document.querySelector('.panel');

        acc.addEventListener('click', function () {
            this.classList.toggle("active");
            if (panel.style.display === "block") {
                panel.style.display = "none";
            } else {
                panel.style.display = "block";
            }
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

    <script>
        $("#<%= ddlcomid.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
        <script>
            $("#<%= ddlcomid7.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
     <script>
         $("#<%= ddlpartno.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>
    <script>
        $("#<%= ddldep.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddlcur.ClientID %>").select2({
            /*placeholder: "Select a po Type",*/
            /*allowClear: true*/
        });
    </script>

    <script>
        $("#<%= ddlpotype.ClientID %>").select2({
            /*placeholder: "Select a po Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddltax.ClientID %>").select2({
            /*placeholder: "Select a tax Type",*/
            /*allowClear: true*/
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
    <script>
        function isNumberOrDecimal(event) {
            let charCode = event.charCode;
            let key = event.key;

            // Allow Backspace (8), Enter (13), Delete (46), and digits (48-57)
            if (charCode == 8 || charCode == 13 || charCode == 46 || (charCode >= 48 && charCode <= 57)) {
                return true;
            }

            // Allow dot (.) but only once
            if (key === "." && !event.target.value.includes(".")) {
                return true;
            }

            return false;
        }

        // Ensure no multiple dots and no leading dots
        function validateDecimalInput(input) {
            input.value = input.value.replace(/[^0-9.]/g, ''); // Remove non-numeric except dot
            if (input.value.indexOf('.') !== input.value.lastIndexOf('.')) {
                input.value = input.value.substring(0, input.value.lastIndexOf('.')); // Remove extra dots
            }
        }
    </script>

</asp:Content>
