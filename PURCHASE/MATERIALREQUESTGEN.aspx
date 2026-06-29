<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MATERIALREQUESTGEN.aspx.cs" Inherits="IERP.PURCHASE.MATERIALREQUESTGEN" %>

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
    <style>
    .custom-file-upload {
        cursor: pointer;
        padding: 6px 12px;
        background-color: #ccc;
        border-radius: 5px;
        display: inline-block;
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">MATERIAL REQUEST</span>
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
                                                <%--<div class="row align-items-center" style="margin-top: 20px;">
                                                        <div class="col-lg-4 text-end">

        
                <asp:Button ID="Download" runat="server" Text="Download" CssClass="btn btn-primary" OnClick="Download_Click1" />
    </div>
    <!-- Upload RM Master & File Input -->
    <div style="display:flex;justify-content:space-around;">

        <div>
          
        <label for="FileUpload1" class="me-2 required">Upload RM Master</label>
        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-upload d-none" />
        <label class="custom-file-upload btn btn-secondary" for="<%= FileUpload1.ClientID %>">
            Choose File 
            <i class="fa-solid fa-upload ms-2"></i>
        </label>
        <span id="fileNameDisplay" class="ms-2"></span>
    </div>
        <div>
                                    <asp:Button ID="btnSaveExcelData" runat="server" Text="Save Excel Data" CssClass="btn btn-success" OnClick="btnSaveExcelData_Click" />

        </div>
            
          </div>


</div>--%>
                       <div class="row align-items-center justify-content-between" style="margin-top: 20px;display:none">
    <!-- Upload & Save - Left side -->
    <div class="col-auto d-flex align-items-center">
        <!-- Upload -->
        <div style="margin-right: 30px;">
            <label for="FileUpload1" class="me-2 required">Upload RM Master</label>
            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-upload d-none" />
            <label class="custom-file-upload btn btn-secondary" for="<%= FileUpload1.ClientID %>">
                Choose File 
                <i class="fa-solid fa-upload ms-2"></i>
            </label>
            <span id="fileNameDisplay" class="ms-2"></span>
        </div>

        <!-- Save Button -->
        <div>
            <asp:Button ID="btnSaveExcelData" runat="server" Text="Save Excel Data"
                CssClass="btn btn-success" OnClick="btnSaveExcelData_Click" />
        </div>
    </div>

    <!-- Download - Center (adjust as needed) -->
    <div class="col text-center">
        <asp:Button ID="Download" runat="server" Text="Download" CssClass="btn btn-primary" OnClick="Download_Click1" />
    </div>
</div>



                        <div class="row">

                            <br />
                            <div class="col-lg-4">


                                <div class="form-group row" style="margin-top: 7px;">
                                    <label for="Description" class="col-sm-4 col-form-label required">Part Number/Name</label>
                                    <div class="col-sm-7">
                                        <%-- <asp:DropDownList ID="Partno_name" runat="server" class="form-control" TabIndex="1" AppendDataBoundItems="true" Width="220px" AutoPostBack="true">
                                            <asp:ListItem Value=""></asp:ListItem>
                                        </asp:DropDownList>--%>
                                        <%--<asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name" required="true" AutoPostBack="true" OnSelectedIndexChanged="ddlPartno_name_SelectedIndexChanged1">
                                        --%>
                                        <asp:DropDownList runat="server" class="form-control" ID="ddlPartno_name"  AutoPostBack="true" OnSelectedIndexChanged="ddlPartno_name_SelectedIndexChanged">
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
                             <div class="col-lg-2">
     <div class="form-group row" style="margin-top: 7px;">
         <label for="Description" class="col-sm-3 col-form-label required">Remarks</label>
         <div class="col-sm-9">
             <asp:TextBox runat="server" class="form-control" ID="txtremark"></asp:TextBox>
         </div>
     </div>
 </div>
       <div class="col-lg-2">
    <div class="form-group row" style="margin-top: 7px;">
        <label for="txtLine" class="col-sm-3 col-form-label required">Line</label>
        <div class="col-sm-9">
            <asp:TextBox runat="server" class="form-control" ID="txtLine"></asp:TextBox>
        </div>
    </div>
</div>
     <div class="col-lg-2">
    <div class="form-group row" style="margin-top: 7px;">
        <label for="txtIssueDate" class="col-sm-3 col-form-label required">Issue Date</label>
        <div class="col-sm-9">
           <asp:TextBox runat="server" class="form-control" ID="txtIssueDate" TextMode="Date"></asp:TextBox>

        </div>
    </div>
</div>
<%--                            <div class="col-lg-2">

                                <asp:Button runat="server" Text="Add" ID="Add" class="btn btn-primary btn1"
                                    TabIndex="13" Style="margin-top: 10px;" OnClick="Add_Click" />

                                <asp:Button ID="clear" runat="server" Text="Clear" TabIndex="9"
                                    CssClass="btn btn-primary btn1" UseSubmitBehavior="false"
                                    Style="margin-top: 10px;" OnClick="clear_Click" />
                            </div>--%>

                        </div>
<%--                        <div class="row align-items-center" style="margin-top: 20px;">


                                      <asp:Button runat="server" Text="Add" ID="Add" class="btn btn-primary btn1"
                                    TabIndex="13" OnClick="Add_Click" />
                                        <asp:Button ID="clear" runat="server" Text="Clear" TabIndex="9"
                                    CssClass="btn btn-primary btn1" UseSubmitBehavior="false"
                                    OnClick="clear_Click" />

</div>--%>

                        <div class="row justify-content-center align-items-center" style="margin-top: 20px;">
    <div class="col-auto text-center">
        <asp:Button runat="server" Text="Add" ID="Add" class="btn SaveButton btn1" TabIndex="13" OnClick="Add_Click" />
        <asp:Button ID="clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" UseSubmitBehavior="false" OnClick="clear_Click" />
    </div>
</div>
                                                    <div class="col-md-6" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>


                        <%--  Adding item names --%>

                        <div class="row" style="margin-top: 15px;">
                            <div class="col-md-5">

                                <asp:Label runat="server" ID="error" Style="height: 35px"></asp:Label>
                                <asp:Label runat="server" ID="lbl_dcerror" Style="font-size: 20px;" CssClass="blinking-text"></asp:Label>
                                <asp:Label runat="server" ID="lblval" Style="font-size: 14px;" CssClass="blinking-text"></asp:Label>
                            </div>


                        </div>


                                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered MOT"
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
                                                                <asp:TemplateField HeaderText="LINE">
                                    <ItemTemplate>
                                        <%# Eval("Line") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextLineNo" runat="server" Text='<%# Bind("Line") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="ISSUE DATE">
                                    <ItemTemplate>
                                        <%# Eval("IssueDate") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextIssue" runat="server" Text='<%# Bind("IssueDate") %>'></asp:TextBox>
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
                            <asp:Button runat="server" Text="Save" ID="btnSave" class="btn btn-primary" UseSubmitBehavior="false" OnClick="btnSave_Click" OnClientClick="hideSaveButton();"/>

                        </div>
                    </div>
                </div>
            </div>


            <div class="col-lg-12">

                <div class="row">
                    <div class="col-md-12">
                        <div class="x_panel">
                            <div class="x_content">
                                <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" OnRowCommand="GridDetail_RowCommand" ClientIDMode="Static" CssClass="MOT"
                                    HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DataKeyNames="MATREQ_NO">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.NO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="MATREQ_NO" HeaderText="Material Request No" />
 
 <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
 <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
 
 <asp:BoundField DataField="REQ_OTY" HeaderText="Requested Quantity" />
 <asp:BoundField DataField="PROCESS" HeaderText="Remark" />
                                    
                                         <asp:BoundField DataField="LINE" HeaderText="Line" />
                                         <asp:BoundField DataField="ISSUE_DATE" HeaderText="Issue Date" />
                                            <asp:BoundField DataField="TIME_STAMP" HeaderText="Material Req Date" />

<asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
    <ItemTemplate>
<%--<asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow"
    CommandArgument='<%# Eval("MATREQ_NO") + "," + Eval("PART_NO") %>'
    CssClass="btn btn-sm btn-danger"
    OnClientClick="return confirm('Are you sure you want to delete this row?');">
    Delete
</asp:LinkButton>--%>
        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow"
    CommandArgument='<%# Eval("MATREQ_NO") + "," + Eval("PART_NO") %>'
    OnClientClick="return confirm('Are you sure you want to delete this row?');">
    <i class="fa fa-trash" style="color:red;"></i>
</asp:LinkButton>
<asp:LinkButton CommandName="Reprint" 
    OnCommand="Reprint_Command"
    CommandArgument='<%# Eval("MATREQ_NO") + "," + Eval("PART_NO") %>' 
    ToolTip="Print" runat="server" 
    Style="padding: 10px; display: inline-block;">
    <i class="fa fa-print" style="font-size: 15px; color: green;"></i>
</asp:LinkButton>


    </ItemTemplate>
</asp:TemplateField>


                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>


                    <div class="modal fade" id="pdfModal" tabindex="-1" role="dialog" aria-labelledby="pdfModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-xl" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="pdfModalLabel">PDF Preview</h5>
        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span>&times;</span>
        </button>
      </div>
      <div class="modal-body" style="height: 80vh;">
        <iframe src="" width="100%" height="100%" frameborder="0"></iframe>
      </div>
      <div class="modal-footer">
        <a id="downloadBtn" href="#" class="btn btn-success" download>Download PDF</a>
        <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
      </div>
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
                            <script type="text/javascript">
                                function hideSaveButton() {
                                    document.getElementById('<%= btnSave.ClientID %>').style.display = 'none';
                                }
                            </script>

    <script>
        $("#<%= ddlPartno_name.ClientID %>").select2({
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
        document.addEventListener("DOMContentLoaded", function () {
            var fileInput = document.getElementById('<%= FileUpload1.ClientID %>');
        var fileNameSpan = document.getElementById("fileNameDisplay");

        if (fileInput) {
            fileInput.addEventListener("change", function () {
                if (fileInput.files.length > 0) {
                    fileNameSpan.innerText = fileInput.files[0].name;
                    fileNameSpan.style.color = "black";
                } else {
                    fileNameSpan.innerText = "";
                }
            });
        }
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
