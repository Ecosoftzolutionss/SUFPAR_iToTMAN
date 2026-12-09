<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PART_MASTER.aspx.cs" Inherits="IERP.PART_MASTER" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- NEW: jQuery + Dependencies Block (Add here to fix script loading) -->
<script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">



    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>
    <style>
        .required::after {
            content: "*";
            color: red;
            margin-left: 2px;
        }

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
            background-color: #eee;
            color: #444;
            cursor: pointer;
            padding: 5px;
            width: 100%;
            text-align: left;
            border: none;
            outline: none;
            transition: 0.4s;
        }

            .active, .accordion:hover {
                background-color: #ccc;
            }

        .panel {
            padding: 0 18px;
            background-color: white;
            display: none;
            overflow: hidden;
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
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= partaddlbl.ClientID %>").removeClass("blinking-text");

            }, 5000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= partaddlbl.ClientID %>");

            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking
            }, 5000); // Stop blinking after 5 seconds
        });
    </script>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PART MASTER</span>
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
    <div>

    </div>
    <div class="right_col" role="main">
       <div class="row" style="margin-top: 20px; margin-bottom: 20px;    display: flex;
    justify-content: space-between;">
    <div class="col-md-12 text-center" style="display: flex;
    justify-content: space-between;">
        <!-- DOWNLOAD BUTTON - Fixed -->
        <asp:Button ID="btnDownloadTemplate" runat="server" 
            Text="Download Empty Excel Template"
            CssClass="btn SaveButton" 
            OnClick="btnDownloadTemplate_Click"
            UseSubmitBehavior="false" 
            CausesValidation="false" />

        <!-- UPLOAD SECTION - Fixed -->
        <asp:FileUpload ID="fuExcelUpload" runat="server" 
            CssClass="btn" 
            Style="display:inline-block; margin-left:10px;" 
            Accept=".xlsx,.xls" />

        <!-- This is the most important fix -->
        <asp:Button ID="btnUploadExcel" runat="server" 
            Text="Upload Filled Excel"
            CssClass="btn SaveButton" 
            OnClick="btnUploadExcel_Click"
            Style="margin-left:10px;"
            UseSubmitBehavior="false"
            CausesValidation="false" />

        <asp:Label ID="lblUploadStatus" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>
    </div>
</div>
        <div class="row">
            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row">
                                                      
    <br />
    <!-- First Column -->

    <div class="col-lg-3">
        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label required">Part Type</label>
            <div class="col-sm-7">
                <asp:DropDownList runat="server" TabIndex="1" class="form-control" ID="ddlPartType" 
                    AutoPostBack="true" DataTextField="PART_TYPE" DataValueField="ID" 
                    OnSelectedIndexChanged="ddlPartType_SelectedIndexChanged" AppendDataBoundItems="true">
                    <asp:ListItem Value="0">Select Part Type</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label">Specification</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="5" ID="txtspecification" 
                    Style="text-transform: uppercase"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row" runat="server" id="divgravity">
            <label for="Description" class="col-sm-5 col-form-label">Gravity</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="9" ID="txtgravity"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label">Description</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="9" ID="txtdescription" 
                    Style="text-transform: uppercase"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row" runat="server" id="divspec" style="display:none">
            <label for="Description" class="col-sm-5 col-form-label required">Spec Code</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="13" ID="txtspec" ReadOnly="true"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label">Basic Rate</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="17" ID="txtbasicrate" 
                    onkeypress="return allowDecimal(event)" Text="0.00"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label">Plant</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" CssClass="form-control" TabIndex="21" ID="txtplant" 
                    Style="text-transform: uppercase"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label">Plant 1</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" CssClass="form-control" TabIndex="25" ID="txtplant1" 
                    Style="text-transform: uppercase"></asp:TextBox>
            </div>
        </div>
    </div>

    <!-- Second Column -->
    <div class="col-lg-3">
        <div class="form-group row" style="display:none">
            <label for="Description" class="col-sm-4 col-form-label required">Material Type</label>
            <div class="col-sm-7">
                <asp:DropDownList runat="server" class="form-control" TabIndex="2" ID="ddlmaterialtype" 
                    DataTextField="MATERIAL_TYPE" DataValueField="ID" AppendDataBoundItems="true" 
                    OnSelectedIndexChanged="ddlmaterialtype_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Value="0">Select Material Type</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="form-group row" runat="server" id="divthick">
            <label for="Description" class="col-sm-4 col-form-label">Thickness</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="6" ID="txtthickness" 
                    onkeypress="return allowDecimal(event)"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label">RM Wt</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="10" ID="txtrmweight" 
                    onkeypress="return allowDecimal(event)"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label">Model</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="14" Style="text-transform: uppercase" ID="txtmodel"></asp:TextBox>
            </div>
        </div>

<div class="form-group row">
    <label class="col-sm-4 col-form-label required">HSN Code</label>
    <div class="col-sm-7">
        <asp:DropDownList ID="ddlHSNCode" runat="server" CssClass="form-control" TabIndex="18">
        </asp:DropDownList>
    </div>
</div>

        <div class="form-group row">
            <label for="StuffQuantity" class="col-sm-4 col-form-label">Gate No</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" CssClass="form-control" TabIndex="22" ID="txtgateno"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="StuffQuantity" class="col-sm-4 col-form-label">Gate No 1</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" CssClass="form-control" TabIndex="26" ID="txtgateno1"></asp:TextBox>
            </div>
        </div>
        <div class="form-group row">
    <label for="PartImage" class="col-sm-4 col-form-label">Part Image</label>
    <div class="col-sm-7">
        <asp:FileUpload ID="fuPartImage" runat="server" class="" TabIndex="2" 
            Accept=".jpg,.jpeg,.png,.gif" />
        <asp:Label ID="lblImageError" runat="server" ForeColor="Red" Visible="false"></asp:Label>
    </div>
</div>
    </div>

    <!-- Third Column -->
    <div class="col-lg-3">
        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label required">Part Number</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" ID="txtpartnumber" TabIndex="3" 
                    onkeypress="return isAlphanumeric(event)"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row" runat="server" id="divwidth">
            <label for="Description" class="col-sm-4 col-form-label">Width</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="7" ID="txtwidth" 
                    onkeypress="return allowDecimal(event)"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label">Scrap Wt</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="11" ID="txtscarpweight" 
                    onkeypress="return allowDecimal(event)" Text="0.00"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label required">UOM</label>
            <div class="col-sm-7">
                <asp:DropDownList runat="server" class="form-control" TabIndex="15" ID="ddlUOM" 
                    DataTextField="UOM" DataValueField="ID" AppendDataBoundItems="true">
                    <asp:ListItem Value="0">Select UOM</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-4 col-form-label required">Supplier Id</label>
            <div class="col-sm-7">
                <asp:DropDownList runat="server" class="form-control" TabIndex="29" ID="ddlactivatestate" 
                    DataTextField="COMP_ID" DataValueField="COMP_ID" AppendDataBoundItems="true">
                </asp:DropDownList>
            </div>
        </div>

        <div class="form-group row">
            <label for="YieldQuantity" class="col-sm-4 col-form-label">Shop</label>
            <div class="col-sm-7">
                <asp:DropDownList runat="server" class="form-control" TabIndex="23" ID="ddlshop">
                    <asp:ListItem Text="Select Shop" Value=""></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP I" Value="BODY SHOP I"></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP II" Value="BODY SHOP II"></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP III" Value="BODY SHOP III"></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP IV" Value="BODY SHOP IV"></asp:ListItem>
                    <asp:ListItem Text="CKD" Value="CKD"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="form-group row">
            <label for="YieldQuantity" class="col-sm-4 col-form-label">Shop 1</label>
            <div class="col-sm-7">
                <asp:DropDownList runat="server" class="form-control" TabIndex="27" ID="ddlshop1">
                    <asp:ListItem Text="Select Shop 1" Value=""></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP I" Value="BODY SHOP I"></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP II" Value="BODY SHOP II"></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP III" Value="BODY SHOP III"></asp:ListItem>
                    <asp:ListItem Text="BODY SHOP IV" Value="BODY SHOP IV"></asp:ListItem>
                    <asp:ListItem Text="CKD" Value="CKD"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
    </div>

    <!-- Fourth Column -->
    <div class="col-lg-3">
        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label required">Part Name</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="4" ID="txtpartname" 
                    Style="text-transform: uppercase"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row" runat="server" id="divlength">
            <label for="Description" class="col-sm-5 col-form-label">Length</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="8" ID="txtlength" 
                    onkeypress="return allowDecimal(event)"></asp:TextBox>
            </div>
        </div>

<div class="form-group row">
    <label for="Description" class="col-sm-5 col-form-label">Stuff Qty</label>
    <div class="col-sm-7">
        <asp:TextBox 
            runat="server" 
            class="form-control" 
            TabIndex="12" 
            ID="txtstuffqty"
            onkeypress="return allowOnlyNumbers(event)"
            Text="0">
        </asp:TextBox>
    </div>
</div>


        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label">Yield Qty</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="16" ID="txtyieldqty" 
                    Style="text-transform: uppercase" onkeypress="return allowDecimal(event)"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="Description" class="col-sm-5 col-form-label">Vendor Code</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" class="form-control" TabIndex="20" ID="txtvendorcode" 
                    Style="text-transform: uppercase" onkeypress="return allowOnlyAlphanumeric(event)"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="YieldQuantity" class="col-sm-5 col-form-label">Shop Code</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" CssClass="form-control" TabIndex="24" ID="txtshopcode" 
                    Style="text-transform: uppercase" MaxLength="2" onkeypress="return allowOnlyAlphanumeric(event)"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="YieldQuantity" class="col-sm-5 col-form-label">Shop Code 1</label>
            <div class="col-sm-7">
                <asp:TextBox runat="server" CssClass="form-control" TabIndex="28" ID="txtshopcode1" 
                    Style="text-transform: uppercase" MaxLength="2" onkeypress="return allowOnlyAlphanumeric(event)"></asp:TextBox>
            </div>
        </div>

        
    </div>
</div>

                        <div class="row">
                            <%--<div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label ">Company Id</label>
                                    <div class="col-sm-7">--%>
                                        <%--<asp:TextBox runat="server" class="form-control" ID="txtactivatestate" style="text-transform:uppercase" required="true"></asp:TextBox>--%>
                                      <%--  <asp:DropDownList runat="server" class="form-control" TabIndex="29" ID="ddlactivatestate" DataTextField="COMP_ID" DataValueField="COMP_ID" AppendDataBoundItems="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>--%>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <div class="col-sm-7">
                                        <asp:Button runat="server" ID="check" Text="Check" CssClass="btn btn-primary" OnClick="check_Click" UseSubmitBehavior="false" />
                                    </div>
                                </div>
                            </div>
                            <%--  <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-2 col-form-label required">Sub Part No</label>
                                    <div class="col-sm-10">--%>
                            <%--<asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name">
         </asp:DropDownList>--%>
                            <%--    <select id="ddlPartno_name" runat="server" class="form-control" TabIndex="30" multiple>
                                        </select>--%>
                            <%--                      <select id="ddlPartno_name" runat="server" class="form-control" TabIndex="30" >
                                        </select>
                                    </div>
                                </div>
                            </div>--%>
                        </div>

                        <div class="container">
                            <button class="accordion">Additional Fields</button>
                            <div class="panel">
                                <div class="row">
                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">Part ID </label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="32" ID="txtpartid" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">Container</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="36" ID="txtcontainer" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-5 col-form-label">Sub Category</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="40" ID="txtsubcategory" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="StuffQuantity" class="col-sm-5 col-form-label">S Area</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="44" ID="txtsarea" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="StuffQuantity" class="col-sm-5 col-form-label">EUR</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="48" ID="txteur" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Coil No</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="33" ID="txtcoilno" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Location</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="37" ID="txtlocation" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">OP Stock</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="41" ID="txtopstock" Style="text-transform: uppercase" onkeypress="return allowDecimal(event)"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">RM Cost</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="45" ID="txtrmcost" Style="text-transform: uppercase" onkeypress="return allowDecimal(event)"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="StuffQuantity" class="col-sm-4 col-form-label">ALC Code</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="49" ID="txtalccode" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Freight</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="34" ID="txtfreight" Style="text-transform: uppercase" onkeypress="return allowDecimal(event)"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Std Weight</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="38" ID="txtstdweight" Style="text-transform: uppercase" onkeypress="return allowDecimal(event)"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">OP Quantity</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="42" ID="txtopqty" Style="text-transform: uppercase" onkeypress="return allowDecimal(event)"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">NOC</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="46" ID="txtnoc" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="StuffQuantity" class="col-sm-4 col-form-label">LOC Bin</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="50" ID="txtlocbin" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Amortisation</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="35" ID="txtamortisation" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">Category</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" class="form-control" TabIndex="39" ID="txtcategory" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">L/R</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="43" ID="txtlr" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="Description" class="col-sm-4 col-form-label">DOM</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="47" ID="txtdom" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group row">
                                            <label for="StuffQuantity" class="col-sm-4 col-form-label">GEN</label>
                                            <div class="col-sm-7">
                                                <asp:TextBox runat="server" CssClass="form-control" TabIndex="51" ID="txtgen" Style="text-transform: uppercase"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <%--  Adding item names --%>


                        <div class="row">
                             <div class="col-md-1" >
                                    <asp:Button ID="gridview" runat="server" Text="View Details" TabIndex="48" CssClass="btn SaveButton btn1" UseSubmitBehavior="false" OnClick="gridview_Click" Style="WIDTH: max-content" />
                                 </div>

                            <div class="col-md-4" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:Button runat="server" Text="Save" ID="btn_Save" class="btn SaveButton btn1" TabIndex="31" UseSubmitBehavior="false" OnClick="btn_Save_Click" />

                                <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="48" CssClass="btn ClearButton btn1" UseSubmitBehavior="false" OnClick="btn_clear_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                         
            </div>



            <div class="col-md-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" CssClass="MOT"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnRowCommand="GridDetail_RowCommand" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:BoundField DataField="ACTIVATE_STATE" HeaderText="Supplier Id" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NO" HeaderText="Part No" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="DESCRIPTION" HeaderText="Description" ItemStyle-HorizontalAlign="Center" Visible="false"/>
                            <asp:BoundField DataField="SPECIFICATION" HeaderText="Specification" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="type" HeaderText="Part Type" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CHAPTER_HEADING" HeaderText="HSN/SAP Code" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="ACTION">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="view" CommandArgument='<%# Eval("ID") %>' ToolTip="View" Style="padding: 10px; color: blue"><i class="fa fa-eye"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" OnCommand="edit_Command1" CommandName="ed" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue"><i class="fa fa-pencil"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" OnCommand="delete_Command1" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" Style="padding: 10px; color: red" OnClientClick="return confirm('Are you sure you want to delete this Supplier?');"><i class="fa fa-trash" aria-hidden="true"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
                <%--                      <div class="col-sm-2" style="margin-top: 20px;">
                          <asp:Button ID="Save" runat="server" Text="Save" TabIndex="10" CssClass="btn btn-primary" />

                      </div>--%>
            </div>



            <!-- Modal Popup for Add Company -->
            <div class="modal fade" id="companyModal" tabindex="-1" role="dialog" aria-labelledby="companyModalLabel" aria-hidden="true">
                <div class="modal-dialog" style="max-width: 600px; margin: auto;">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="companyModalLabel">Add Company ID</h5>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label required">Company ID</label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList runat="server" class="form-control" ID="ddladdcompanyid" AutoPostBack="true" OnSelectedIndexChanged="ddladdcompanyid_SelectedIndexChanged" required="true">
                                            <asp:ListItem Text="Select Company ID" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="form-group row">
                                        <label for="Description" class="col-sm-5 col-form-label">Part No</label>
                                        <div class="col-sm-7">
                                            <asp:TextBox runat="server" class="form-control" ID="txt_part_no" Style="text-transform: uppercase" required="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-5 col-form-label">Company Name</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" class="form-control" ID="txt_compname" Style="text-transform: uppercase" required="true"></asp:TextBox>
                                    </div>
                                    <div class="form-group row">
                                        <label for="Description" class="col-sm-5 col-form-label">Part Type</label>
                                        <div class="col-sm-7">
                                            <asp:DropDownList runat="server" class="form-control" ID="txt_part_type">
                                                <asp:ListItem Text="Select Part Type" Value=""></asp:ListItem>
                                                <asp:ListItem Text="CHILD PARTS" Value="CHILD PARTS"></asp:ListItem>
                                                <asp:ListItem Text="JOB WORK" Value="JOB WORK"></asp:ListItem>
                                                <asp:ListItem Text="FINISHED GOODS" Value="FINISHED GOODS"></asp:ListItem>
                                                  <asp:ListItem Text="COMMON PARTS" Value="COMMON PARTS"></asp:ListItem>
                                            </asp:DropDownList>
                                            <%--                                    <asp:TextBox runat="server" class="form-control" ID="txt_part_type1" Style="text-transform: uppercase" required="true"></asp:TextBox>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <asp:HiddenField ID="hfModalState" runat="server" />
                            <div style="text-align: center;">
                                <%--<button type="button" class="btn btn-success" id="btnAddRow" OnClick="btnAddRow_Click">Add</button>--%>
                                <asp:Button runat="server" ID="btnAddRow" Text="Add" CssClass="btn btn-success" OnClick="btnAddRow_Click" UseSubmitBehavior="false" />
                            </div>
                            <%--<table class="table table-bordered mt-3">
                    <thead>
                        <tr>
                             <th>Company ID</th>
                            <th>Company Name</th>
                            <th>Part Number</th>
                            <th>Part Type</th>
                        </tr>
                    </thead>
                    <tbody id="gridRows">
                        <!-- Rows will be added dynamically -->
                    </tbody>
                </table>--%>
                            <asp:GridView runat="server" ID="GridView1" AutoGenerateColumns="false" CssClass="table table-bordered mt-3">
                                <Columns>
                                    <asp:BoundField DataField="CompanyID" HeaderText="Company ID" />
                                    <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />
                                    <asp:BoundField DataField="PartNo" HeaderText="Part Number" />
                                    <asp:BoundField DataField="PartType" HeaderText="Part Type" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <%-- <div class="modal-footer">
                <button  type="button" class="btn btn-primary" runat="server" onclick="saveData()">Save</button>
            </div>--%>
                        <div style="text-align: center">
                            <br />
                            <asp:Label runat="server" ID="partaddlbl" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>

                            <%--<asp:Button type="submit" ID="Save" runat="server" Text="Save" OnClick="btnSave_Click" CssClass="btn btn-primary" UseSubmitBehavior="false" />--%>
                            <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" UseSubmitBehavior="false" />
                        </div>
                    </div>
                </div>
            </div>

            <br />
            <!-- Modal Popup -->
       <div id="viewModal" class="modal" tabindex="-1" role="dialog" style="display: none; position: fixed; top: 0; left: 0; width: 100vw; height: 100vh; background: rgba(0, 0, 0, 0.5); align-items: center; justify-content: center;">
    <div class="modal-dialog" style="max-width: 1200px; margin: auto;">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" onclick="hideModal()">×</button>
            </div>
            <div class="modal-body">
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Part Number</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_partno" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">HSN/SAC Code</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_hsnasccode" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">UOM</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_uom" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">RM Weight</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_rmweight" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Basic Rate</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_basicrate" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Vendor Code</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_vendorcode" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Shop</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_shop" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Gate No 1</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_gateno1" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Supplier Id</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_activatestate" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Length</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_length" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Part Name</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_partname" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Model</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_model" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Stuff Quantity</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_stuffqty" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Scrap Weight</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_Scrapweight" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row" style="display:none">
                        <label for="Description" class="col-sm-5 col-form-label">Material Type</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_materialtype" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Plant</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_plant" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Shop Code</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_shopcode" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Shop 1</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_shop1" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row" style="display:none">
                        <label for="Description" class="col-sm-5 col-form-label">Spec Code</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_speccode" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Width</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_width" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Description</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_description" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Part Type</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_parttype" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Specification</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_specification" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Yield Quantity</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_yieldqty" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Unit</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_unit" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Gate No</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_gateno" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Plant 1</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_plant1" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Shop Code 1</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_shopcode1" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Thickness</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_thickness" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Spec Gravity</label>
                        <div class="col-sm-7">
                            <asp:TextBox runat="server" class="form-control" ID="txt_gravity" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="Description" class="col-sm-5 col-form-label">Part Image</label>
                        <div class="col-sm-7">
                            <asp:Image ID="imgPartImage" runat="server" Width="100px" Height="100px" Visible="false" />
                            <asp:Label ID="Label2" runat="server" ForeColor="Red" Visible="false" Text="No image available"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
</div>


    



        </div>
        </div>
        <asp:Label ID="Label1" runat="server" Text="" Visible="false"></asp:Label>
    <script type="text/javascript">
        function allowOnlyNumbers(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            // allow only 0-9
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            return true;
        }
    </script>

        <script>
            $("#<%= ddlPartType.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
        <script>
            $("#<%= ddlmaterialtype.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
        <script>
            $("#<%= ddlUOM.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
            <script>
                $("#<%= ddlHSNCode.ClientID %>").select2({
                    /*placeholder: "Select a company name/id Type",*/
                    /*allowClear: true*/
                });
            </script>
        <%--<script>
            $("#<%= ddlunit.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>--%>
        <script>
            $("#<%= ddlactivatestate.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
        <script>
            $("#<%= ddlshop.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
        <script>
            $("#<%= ddlshop1.ClientID %>").select2({
                /*placeholder: "Select a company name/id Type",*/
                /*allowClear: true*/
            });
        </script>
        <%--    <script>
        $("#<%= ddlPartno_name.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>--%>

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
            var acc = document.getElementsByClassName("accordion");
            var i;

            for (i = 0; i < acc.length; i++) {
                acc[i].addEventListener("click", function () {
                    this.classList.toggle("active");
                    var panel = this.nextElementSibling;
                    if (panel.style.display === "block") {
                        panel.style.display = "none";
                    } else {
                        panel.style.display = "block";
                    }
                });
            }
        </script>
        <script type="text/javascript">
            function showModal() {
                document.getElementById("viewModal").style.display = "block";
            }
            function hideModal() {
                document.getElementById("viewModal").style.display = "none";
            }
        </script>
        <script type="text/javascript">
            function isAlphanumeric(event) {
                const charCode = event.which || event.keyCode;
                const charStr = String.fromCharCode(charCode);

                // Allow only alphanumeric characters (a-z, A-Z, 0-9)
                const regex = /^[a-zA-Z0-9]+$/;
                if (!regex.test(charStr)) {
                    return false;
                }
                return true;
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



        <script>
            function setModalData(partNo, partType) {
                // Populate modal fields
                console.log("Part No: " + partNo + ", Type: " + partType);

                document.getElementById('<%= txt_part_no.ClientID %>').value = partNo; // Part No textbox
                document.getElementById('<%= txt_part_type.ClientID %>').value = partType; // Part Type textbox

                // Open the modal popup
                $('#companyModal').modal('show');
            }

            // Reopen modal based on server-side state
            $(document).ready(function () {
                var modalState = document.getElementById('<%= hfModalState.ClientID %>').value;
                if (modalState === 'open') {
                    $('#companyModal').modal('show');
                }
            });
        </script>
        <script>
            $(document).ready(function () {
                // When the modal is closed, refresh the page
                $('#companyModal').on('hidden.bs.modal', function () {
                    hfModalState.value = '';
                    location.reload(); // Reload the page
                });
            });
        </script>

        <script>
            // Function to allow only numbers to be entered
            function isNumberKey(evt) {
                var charCode = evt.which ? evt.which : evt.keyCode;
                // Allow only numbers (0-9)
                if (charCode < 48 || charCode > 57) {
                    return false;
                }
                return true;
            }
        </script>
    <script type="text/javascript">
        function validateFileUpload() {
            var fileUpload = document.getElementById('<%= fuExcelUpload.ClientID %>');
            if (fileUpload.value.length == 0) {
                alert("Please select an Excel file to upload!");
                return false;
            }
            // Optional: check extension
            var allowedExtensions = [".xls", ".xlsx"];
            var filePath = fileUpload.value;
            var ext = filePath.substring(filePath.lastIndexOf('.')).toLowerCase();
            if (allowedExtensions.indexOf(ext) === -1) {
                alert("Only .xls and .xlsx files are allowed!");
                return false;
            }
            return true;
        }
</script>
        <script type="text/javascript">
            function allowOnlyAlphanumeric(event) {
                var charCode = event.which || event.keyCode;
                // Allow numbers (0-9)
                if (charCode >= 48 && charCode <= 57) {
                    return true;
                }
                // Allow uppercase (A-Z)
                if (charCode >= 65 && charCode <= 90) {
                    return true;
                }
                // Allow lowercase (a-z)
                if (charCode >= 97 && charCode <= 122) {
                    return true;
                }
                // Block all other characters
                return false;
            }
        </script>
        <script type="text/javascript">
            $(document).ready(function () {
                $('#ddlPartno_name').multiselect({
                    nonSelectedText: 'Select Sub Parts',
                    enableFiltering: true,
                    buttonWidth: '100%'
                });
            });
        </script>
</asp:Content>
