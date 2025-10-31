<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BUDGET_MASTER.aspx.cs" Inherits="IERP.BUDGET_MASTER" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   <%-- <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">--%>
<%--    <link href="Referpak/dropdown/select2.min.css" rel="stylesheet" />
    <script src="Referpak/dropdown/select2.min.js"></script>
    <script src="Referpak/toplink/bootstrap.bundle.min.js"></script>--%>
<link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
<script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>    
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>
            <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />


    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
  



    
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            var textContainer = $("#<%= lblalertpopup.ClientID %>");
            var lblsave = $("#<%= lblError.ClientID %>");

            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide(); // Hide the text after stopping blinking

                lblsave.removeClass("blinking-text");
                lblsave.hide();

            }, 5000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
                $("#<%= lblalertpopup.ClientID %>").removeClass("blinking-text");
                $("#<%= lblError.ClientID %>").removeClass("blinking-text");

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
          #<%= FileUpload1.ClientID %> {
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

    <style>
        .row .col-md-2 {
            border: 1px solid #000; /* Black border */
            padding: 15px 0.1px;
            text-align: center;
        }

        hr {
            margin-left: auto;
            margin-right: auto;
            border-top: 1px solid #000;
            margin-top: 5PX !important;
            margin-bottom: 5PX !important;
        }

        .txthid {
            width: 100px;
            border: none;
            text-align: center;
            background: none;
            height: 21px;
        }

        .txtvis {
            width: 100px;
            text-align: center;
            height: 21px;
        }

        .fon {
            FONT-SIZE: 14.3PX;
        }
    </style>

    
    <div class="top_nav">
      
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">BUDGET MASTER</span>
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
                                    <label for="Description" class="col-sm-4 col-form-label required">Financial Year </label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ddlfinyear" runat="server" class="form-control" TabIndex="1" AppendDataBoundItems="true" Width="220px">
                                            <asp:ListItem Value="0">Select Year</asp:ListItem>
                                        </asp:DropDownList>

                                    </div>
                                </div>

                            </div>
                            <div class="col-lg-4">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-4 col-form-label required">Upload Budget</label>
                                    <div class="col-sm-6">
                                        <asp:FileUpload ID="FileUpload1" runat="server"  />
                                        <asp:HiddenField ID="hiddenFileName" runat="server" />

                                            <label class="custom-file-upload" for="<%= FileUpload1.ClientID %>" data-name="Budget">
                                                Choose File
                                                <i class="fas fa-upload" style="font-size: 18px; margin-left: 10px;"></i>
                                            </label>
                                       

                                         <span id="fileNameDisplay"></span>

                                    </div>
                                </div>
                            </div>

<div class="col-lg-4">
<div class="form-group row">
<div class="col-sm-6">
<asp:Button runat="server" Text="Save" ID="Button1" OnClick="Save_Click" class="btn btn-primary btn1" TabIndex="13" /> 
</div>
<div class="col-sm-6">
<asp:Button runat="server" Width="100px" Text="Download" ID="Download" OnClick="Download_Click" class="btn btn-primary btn1" TabIndex="13" /> 
</div>
</div>
</div>
                        </div>
                        <br />
                        <br />
                        <%--  Adding item names --%>

                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                
                            </div>
                            <div class="col-md-6">

                                <asp:Label runat="server" ID="lblError" Style="font-size: 16px" CssClass="blinking-text"></asp:Label>
                            </div>

                            

                        </div>
                    </div>
                </div>
            </div>
             
     <div class="col-md-12">
              <div class="x_panel">

      <div class="x_content">
            <div class="col-lg-12">

                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"                HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" 
                                ItemStyle-HorizontalAlign="Center" DataKeyNames="ID" CssClass="mydatagrid">
    <Columns>
        <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="FIN_YEAR" HeaderText="FINANCIAL YEAR" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="DEPARTMENT" HeaderText="DEPARTMENT" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="DIVISION" HeaderText="DIVISION" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="BUDGET" HeaderText="BUDGET" ItemStyle-HorizontalAlign="Center" />
        <asp:TemplateField HeaderText="ACTION">
            <ItemTemplate>
              <div style="text-align: center;">
                <asp:LinkButton runat="server" OnCommand="ed_Command" CommandName="Edit" CommandArgument='<%# Eval("ID") %>' ToolTip="Edit" Style="padding: 10px; color: blue">
                    <i class="fa fa-pencil"></i>
                </asp:LinkButton>
                <asp:LinkButton runat="server" OnCommand="de_Command" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' ToolTip="Delete" OnClientClick="return confirm('Are you sure you want to delete this !');" Style="padding: 10px; color: red">
                    <i class="fa fa-trash"></i>
                </asp:LinkButton>
                  </div>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>


            </div>
        </div>
                  </div></div> 
    </div>
    <%--<button type="button" class="btn btn-info btn-lg" data-toggle="modal" data-target="#myModal">Open Modal</button>--%>


    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">    
           
                <div class="modal-body">
                    <!-- Display Budget Details -->
                    <div>
                        <button type="button" class="close" data-dismiss="modal">&times;</button>

                        <h5>Total Budget Value: <asp:Label ID="Label5" runat="server" Text="Label"></asp:Label> | Special Budget Value: <asp:Label ID="Label6" runat="server" Text="La  bel"></asp:Label></h5>
                        <p>Department: <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label> | Division:<asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>  | Financial Year: <asp:Label ID="Label4" runat="server" Text="Label"></asp:Label></p>
                   
                        </div>
                    <!-- GridView for Monthly Budget Data -->
                    <div class="row">
                        <div class="col-md-1">
                        </div>
                        <div class="col-md-2">
                            <h6 style="color: red;">Month</h6>
                            <hr />
                            <asp:TextBox ID="TextBox25" runat="server" Text="January" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox27" runat="server" Text="February" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox28" runat="server" Text="March" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox29" runat="server" Text="April" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox30" runat="server" Text="May" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox31" runat="server" Text="June" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox32" runat="server" Text="July" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox33" runat="server" Text="August" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox34" runat="server" Text="September" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox35" runat="server" Text="October" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox36" runat="server" Text="November" CssClass="txthid" ReadOnly="true"></asp:TextBox>

                            <hr />
                            <asp:TextBox ID="TextBox37" runat="server" Text="December" CssClass="txthid" ReadOnly="true"></asp:TextBox>
                        </div>

                        <div class="col-md-2">
                            <h6 style="color: red;">Planned  Budget</h6>
                            <hr />
                            <asp:TextBox ID="txtpjan" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpfeb" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpmar" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpapr" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpmay" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpjune" runat="server" CssClass="txtvis" oninput="validateInput(this)"  ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpjuly" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpaug" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpsep" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpoct" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpnov" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtpdec" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <h6 style="color: red;">Special  Budget</h6>
                            <hr />
                            <asp:TextBox ID="txtsjan" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsfeb" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsmar" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsapr" runat="server" CssClass="txtvis" oninput="validateInput(this)"  ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsmay" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsjune" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsjuly" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsaug" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtssep" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsoct" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsnov" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtsdec" runat="server" CssClass="txtvis" oninput="validateInput(this)" ></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <h6 style="color: red;">Actual Budget</h6>
                            <hr />
                            <asp:TextBox ID="txtJan" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtFeb" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtMarch" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtApril" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtMay" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtJune" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtJuly" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtAugust" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtSeptember" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtOctober" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtNovember" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                            <hr />
                            <asp:TextBox ID="txtDecember" runat="server" CssClass="txthid" Text="100.00" ReadOnly="true"></asp:TextBox>
                        </div>

                        <%--<div class="col-md-2">--%>

                        <div id="monthLinksContainer" runat="server" class="col-md-2">

                            <h6 style="color: red;">Action</h6>
                            <hr />

                            <asp:LinkButton ID="libjanuary" runat="server" OnClick="libjanuary_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libfebruary" runat="server" OnClick="libfebruary_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libmarch" runat="server" OnClick="libmarch_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libapril" runat="server" OnClick="libapril_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libmay" runat="server" OnClick="libmay_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libjune" runat="server" OnClick="libjune_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libjuly" runat="server" OnClick="libjuly_Click" CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libaugust" runat="server" OnClick="libaugust_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libseptember" runat="server" OnClick="libseptember_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="liboctober" runat="server" OnClick="liboctober_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <asp:LinkButton ID="libnovember" runat="server" OnClick="libnovember_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>
                            <hr />
                            <%--<asp:LinkButton ID="libdecember" runat="server" OnClick="libdecember_Click"  CssClass="fon"> <i class="fa-solid fa-share"></i> </asp:LinkButton>--%>
                        </div>

                       
                    </div>

                    <br />
                    <div class="row">
                        <div class="col-md-5" style="text-align: center">
                            <asp:Label runat="server" ID="lblalertpopup" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>
                        <div class="col-md-6">
                            <asp:Button runat="server" Text="Update" ID="Budgetdetails" onclick="Budgetdetails_Click" class="btn btn-primary btn1" TabIndex="13" />

                            <asp:Label runat="server" ID="lbalert" Style="font-size: 13px" CssClass="blinking-text"></asp:Label>

                        </div>
                    </div>
                </div>
            </div>
            
        </div>
    </div>

        <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
  <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
           <script type="text/javascript">
               function validateInput(txt) {
                   // Regular expression to allow numbers and a single decimal point
                   var regex = /[^0-9.]/g;

                   // Replace anything that's not a number or decimal point
                   txt.value = txt.value.replace(regex, '');

                   // Allow only one decimal point by checking for its existence
                   if ((txt.value.split('.').length - 1) > 1) {
                       txt.value = txt.value.replace(/\.+$/, '');  // Remove extra decimal points
                   }
               }
           </script>

        <script>
            // JavaScript to update file name display
            document.getElementById('<%= FileUpload1.ClientID %>').addEventListener('change', function () {
                var fileName = this.files.length > 0 ? this.files[0].name : "No file chosen";
                document.getElementById("fileNameDisplay").textContent = fileName;
            });
         </script>
        <script>
            function showModal() {
                $('#myModal').modal('show'); // Bootstrap modal method
            }

            function hideModal() {
                $('#myModal').modal('hide'); // Bootstrap modal method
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
        $("#<%= ddlfinyear.ClientID %>").select2({
            /*placeholder: "Select a PR Type",*/
            /*allowClear: true*/
        });
    </script>
</asp:Content>
