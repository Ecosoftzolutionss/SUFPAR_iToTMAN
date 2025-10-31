<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="STOCKUPDATE.aspx.cs" Inherits="IERP.PURCHASE.STOCKUPDATE" %>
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
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 3000); // Stop blinking after 5 seconds
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">STOCK UPDATE</span>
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
               
                            <div class="col-lg-3">
    <div class="form-group row">
        <label for="Description" class="col-sm-4 col-form-label required">Store </label>
        <asp:DropDownList ID="ddlStore" runat="server" class="form-control" TabIndex="5" DataTextField="STORE_NAME" AppendDataBoundItems="true" Width="155px">
            <asp:ListItem Value="0">Select Store</asp:ListItem>
        </asp:DropDownList>
    </div>
</div>
                                 <div class="col-lg-3">
       <div class="form-group row">
           <label for="Description" class="col-sm-3 col-form-label required">Process</label>
           <div class="col-sm-6">
               <asp:DropDownList ID="ddlprocess" runat="server" class="form-control" TabIndex="1" AppendDataBoundItems="true" DataTextField="PROCESS_NAME" DataValueField="ID" Width="220px">
                   <asp:ListItem Value="0">Select Process</asp:ListItem>
               </asp:DropDownList>
           </div>
       </div>
                                     </div>
   
           <div class="col-lg-3">
           <label for="Description" class="col-sm- col-form-label required">Stock Update</label>

           <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-upload" />
           <label class="custom-file-upload" for="<%= FileUpload1.ClientID %>">
               Choose File 
           <i class="fa-solid fa-upload" style="font-size: 18px; margin-left: 10px;"></i>
           </label>

           <span id="fileNameDisplay"></span>
       </div>
                                       <div class="col-lg-2">
      <asp:Button runat="server" Text="Download" ID="Download" Width="100px" class="btn btn-primary btn1 fa-download" OnClick="Download_Click1" TabIndex="13" UseSubmitBehavior="false" />
       <asp:Button runat="server" Text="Save" ID="Button1" class="btn btn-primary btn1" OnClick="Save_Click" TabIndex="13" UseSubmitBehavior="false" />

                                       </div>
                                    
</div>

  
  

                           

                        </div>

                        <%--  Adding item names --%>
 <div class="row">
     <div class="col-md-6" style="text-align: center">
         <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
     </div>
     <div class="col-lg-6">
         <asp:Label ID="lblval" runat="server" Style="max-height: 200px; overflow-y: auto; display: block; width: 100%; padding: 10px;"></asp:Label>
     </div>

 </div>


                                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                            OnRowEditing="GridView1_RowEditing"
                            OnRowCancelingEdit="GridView1_RowCancelingEdit"
                            OnRowUpdating="GridView1_RowUpdating"
                            OnRowDeleting="GridView1_RowDeleting"
                            DataKeyNames="PartNo">
                            <Columns>

                                <asp:TemplateField HeaderText="PART NO">
                                    <ItemTemplate>
                                        <%# Eval("PartNo") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelPartNo" runat="server" Text='<%# Bind("PartNo") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PART NAME">
                                    <ItemTemplate>
                                        <%# Eval("PartName") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelPartName" runat="server" Text='<%# Bind("PartName") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                              
                                <asp:TemplateField HeaderText="QUANTITY">
                                    <ItemTemplate>
                                        <%# Eval("Quantity") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBoxQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="Remark">
      <ItemTemplate>
          <%# Eval("Remark") %>
      </ItemTemplate>
      <EditItemTemplate>
          <asp:TextBox ID="TextBoxRemark" runat="server" Text='<%# Bind("Remark") %>'></asp:TextBox>
      </EditItemTemplate>
  </asp:TemplateField>
                             

                                <asp:TemplateField HeaderText="ACTION">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="EditButton" runat="server" CommandName="Edit" ToolTip="Edit"
                                            Style="padding: 10px; color: blue">
                    <i class="fa fa-pencil"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="DeleteButton" runat="server" CommandName="Delete" ToolTip="Delete"
                                            Style="padding: 10px; color: red"
                                            OnClientClick="return confirm('Are you sure you want to delete this row?');">
                    <i class="fa fa-trash"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="UpdateButton" runat="server" CommandName="Update" ToolTip="Update"
                                            Style="padding: 10px; color: green">
                    Update
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="CancelButton" runat="server" CommandName="Cancel" ToolTip="Cancel"
                                            Style="padding: 10px; color: red">
                    Cancel
                                        </asp:LinkButton>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <div style="text-align: center">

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
                                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DataKeyNames="ID">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="STORE_NAME" HeaderText="STORE NAME" />
 
 <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
 <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
 <asp:BoundField DataField="QTY" HeaderText="Quantity" />
 <asp:BoundField DataField="GR_NO" HeaderText="GR_NO" />

<asp:BoundField DataField="BATCH_NO" HeaderText="BATCH NO" />
 <asp:BoundField DataField="QTYKGS" HeaderText="QTY KGS" />
 <asp:BoundField DataField="ATTR1" HeaderText="PROCESS" />
                                    </Columns>
                                </asp:GridView>
                            </div>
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
        function showModal1() {
            $('#myModal1').modal('show'); // Bootstrap modal method
        }

        function hideModal() {
            $('#myModal1').modal('hide'); // Bootstrap modal method
        }
    </script>

       <script>
           // JavaScript to update file name display
           document.getElementById('<%= FileUpload1.ClientID %>').addEventListener('change', function () {
               var fileName = this.files.length > 0 ? this.files[0].name : "No file chosen";
               document.getElementById("fileNameDisplay").textContent = fileName;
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
