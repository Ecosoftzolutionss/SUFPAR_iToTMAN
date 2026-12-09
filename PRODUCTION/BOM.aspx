<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BOM.aspx.cs" Inherits="IERP.BOM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<asp:Panel ID="pnlBOMMaster" runat="server">

   <%-- <script src="https://code.jquery.com/jquery-3.6.0.min.js" integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
<link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" rel="stylesheet" />
<script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw==" crossorigin="anonymous">

    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>


    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>--%>

    <!-- jQuery - Load only once -->
        <script src="https://code.jquery.com/jquery-3.6.0.min.js"
            integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4="
            crossorigin="anonymous"></script>

        <!-- Bootstrap - Load only once -->
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"
            integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct"
            crossorigin="anonymous"></script>

        <!-- Select2 - Load only once -->
        <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css"
            rel="stylesheet" />

        <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>

        <!-- DataTables - Load only once -->
        <link href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css"
            rel="stylesheet" />

        <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>

        <!-- Font Awesome -->
        <link rel="stylesheet"
            href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css"
            crossorigin="anonymous" />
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
/* Stop the template's JS from forcing a tall min-height on this page */
.right_col.bom-master {
    min-height: 0 !important;
    height: auto !important;
    padding-bottom: 20px;
}

/* DataTables wrapper should never add extra height */
.dataTables_wrapper {
    width: 100%;
    max-width: 100%;
    margin-bottom: 0;
}

/* BOM view popup */
#bomViewModal .bom-info {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 12px;
    margin-bottom: 18px;
}
#bomViewModal .bom-info-item { min-width: 0; overflow-wrap: anywhere; }
#bomViewModal .bom-info-item label { display: block; margin: 0; font-weight: 600; color: #666; }
.bom-popup-grid thead th { background: #005BAC; color: #fff; }

@media (max-width: 768px) {
    #bomViewModal .bom-info { grid-template-columns: 1fr; }
}

/* Print only the popup */
@media print {
    body * { visibility: hidden !important; }
    #bomViewModal, #bomViewModal * { visibility: visible !important; }
    #bomViewModal { position: absolute; left: 0; top: 0; width: 100%; overflow: visible; }
    #bomViewModal .modal-footer, #bomViewModal .close { display: none !important; }
}
    </style>
    <style>
.modal-overlay {
    position: fixed;
    top: 0; left: 0; width: 100%; height: 100%;
    background: rgba(0,0,0,0.4);
    display:flex; align-items:center; justify-content:center;
    z-index:9999;
}
.modal-box {
    background:white; padding:20px; border-radius:10px; width:350px;
    text-align:center;
}
</style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">BOM</span>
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
    <div class="right_col bom-master" role="main">
    <div class="row">
            <div class="col-md-12">
                <div class="x_panel">
                    <div class="x_content">
                        <div class="row">

                        </div>
                        <!-- New Excel Upload/Download Row -->
                        <div class="row">
                            <div class="col-md-4">
                                <asp:Button ID="btnDownloadTemplate" runat="server" Text="Download Excel Template" CssClass="btn SaveButton" OnClick="btnDownloadTemplate_Click" />
                            </div>
                            <div class="col-md-4">
                                <asp:FileUpload ID="fuExcel" runat="server" />
                            </div>
                            <div class="col-md-4">
                          <asp:Button ID="btnUploadSave" runat="server" Text="Upload"
    OnClientClick="return showUploadPopup();" />
                            </div>
                        </div>
                        <div class="row">

    <!-- FG PART -->
    <div class="col-lg-3 col-md-4 col-sm-6 col-12">
        <div class="form-group">
            <label class="required">FG Part No</label>
            <asp:DropDownList ID="ddlfgpartno" runat="server"
                CssClass="form-control"
                AppendDataBoundItems="true"
                DataTextField="PART_ID"
                DataValueField="ID">
                <asp:ListItem Value="0">Select FG Part</asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>

    <!-- PROCESS -->
    <div class="col-lg-3 col-md-4 col-sm-6 col-12">
        <div class="form-group">
            <label class="required">Process</label>
            <asp:DropDownList ID="ddlprocess" runat="server"
                CssClass="form-control"
                AppendDataBoundItems="true"
                DataTextField="PROCESS_NAME"
                DataValueField="ID">
                <asp:ListItem Value="0">Select Process</asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>

    <!-- SUB PART -->
    <div class="col-lg-3 col-md-4 col-sm-6 col-12">
        <div class="form-group">
            <label class="required">Subpart Part</label>
      <asp:DropDownList ID="ddlpartno" runat="server"
    CssClass="form-control js-states"
    AppendDataBoundItems="true"
    DataTextField="PART_ID"
    DataValueField="ID"
    AutoPostBack="true"
    OnSelectedIndexChanged="ddlpartno_SelectedIndexChanged">
    <asp:ListItem Value="0">Select Input Part</asp:ListItem>
</asp:DropDownList>

        </div>
    </div>

    <!-- USAGE -->
    <div class="col-lg-2 col-md-4 col-sm-6 col-12">
        <div class="form-group">
            <label class="required">Usage</label>
            <asp:TextBox ID="txtusage" runat="server"
                CssClass="form-control"></asp:TextBox>
        </div>
    </div>

    <!-- BOM VALUE -->
    <div class="col-lg-2 col-md-4 col-sm-6 col-12">
        <div class="form-group">
            <label class="required">BOM Value</label>
            <%--<asp:TextBox ID="bomvalue" runat="server"
                CssClass="form-control"></asp:TextBox>--%>
            <asp:TextBox ID="bomvalue"
            runat="server"
            CssClass="form-control"
            ReadOnly="true">
        </asp:TextBox>
        </div>
    </div>

    <!-- FG QC -->
    <div class="col-lg-2 col-md-4 col-sm-6 col-12">
        <div class="form-group">
            <label>FG QC</label><br />
            <asp:CheckBox ID="chkFGQC" runat="server" />
        </div>
    </div>

                            <asp:Button ID="btnConfirmUpload" runat="server" 
    OnClick="btnUploadSaveConfirmed_Click" 
    Style="display:none;" />
<!-- CONFIRMATION MODAL -->
<div id="confirmUploadModal" class="modal-overlay" style="display:none;">
    <div class="modal-box">
        <h4>Are you sure?</h4>
        <p>Do you want to upload this BOM Excel file?</p>
        <p><strong>FGQC: </strong><span id="fgqcStatus"></span></p>

        <button type="button" class="btn btn-primary" onclick="confirmUpload()">Yes</button>
        <button type="button" class="btn btn-secondary" onclick="closeUploadModal()">No</button>
    </div>
</div>

<%--                        <div style="display:flex;justify-content:center;">
                        <div>
    <div class="form-group row">
        <div class="col-sm-7">
            <asp:Button ID="Add" runat="server" Text="Add" TabIndex="5" CssClass="btn SaveButton" OnClick="Add_Click" />
        </div>
    </div>
</div>
                                                <div>
    <div class="form-group row">
        <div class="col-sm-7">
            <asp:Button ID="Button1" runat="server" Text="Clear" TabIndex="5" CssClass="btn ClearButton" />
        </div>
    </div>
</div>
                            </div>--%>
                            <div class="col-md-12" style="display:flex; justify-content:center; gap:10px;">
                            <asp:Button runat="server" Text="Add" ID="Add" class="btn SaveButton btn1" TabIndex="13" OnClick="Add_Click" />
<%--                            <asp:Button ID="Button1" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="Clear_Normal_Text"/>--%>
                    <asp:Button ID="Button1" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="Clear_Normal_Text" />
                        </div>
                        <div class="col-md-12 d-flex justify-content-center align-items-center" style="margin-bottom: 20px;">
                            <asp:GridView ID="Addinput" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid" style="    min-width: 79vw;" OnRowDeleting="Addinput_RowDeleting">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Input Part" ControlStyle-Width="120px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtippart" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("Input_Part") %>' Text='<%# Eval("Input_Part") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Input Name" ControlStyle-Width="180px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtipname" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("Input_Name") %>' Text='<%# Eval("Input_Name") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usage" ControlStyle-Width="120px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtusage" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("Usage") %>' Text='<%# Eval("Usage") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
<asp:TemplateField HeaderText="Bom Value" ControlStyle-Width="120px">
    <ItemTemplate>
        <asp:TextBox ID="txtbomvalue" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("Bom_Value") %>' Text='<%# Eval("Bom_Value") %>' runat="server"></asp:TextBox>
    </ItemTemplate>
</asp:TemplateField>


                                    <%-- <asp:CommandField ShowDeleteButton="True" ButtonType="Button" DeleteText="Delete" HeaderText="Action" ControlStyle-Width="80px" /> <i class="fa fa-trash" aria-hidden="true"></i> --%>
                                    <asp:TemplateField HeaderText="Action" ControlStyle-Width="80px">
                                        <ItemTemplate>
                                            <div style="text-align: center;">
                                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CommandArgument="<%# Container.DataItemIndex %>" Style="padding: 10px; color: red" ToolTip="Delete">
                                                <i class="fa fa-trash" aria-hidden="true"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>


                    </div>

          <%--          <div style="text-align: center">
                        <br />
                        <br />
                        <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        <asp:Button runat="server" Text="Save" ID="btn_SaveTransport" class="btn btn-primary btn1" TabIndex="13" OnClick="btn_SaveTransport_Click" />
                        <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" OnClick="btn_clear_Click" />
                    </div>--%>
                    <div class="row">
                        <div class="col-md-5">
                            <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                        </div>

                        <div class="col-md-6">
                            <asp:Button runat="server" Text="Save" ID="btn_SaveTransport" class="btn SaveButton btn1" TabIndex="13" OnClick="btn_SaveTransport_Click" />
                            <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn ClearButton btn1" OnClick="btn_clear_Click" />
                        </div>
                    </div>



                    <div class="col-lg-12">
                        <div class="x_panel">
                            <asp:Button ID="btnDownloadAllBOM" runat="server" 
    Text="Download All BOM" 
    OnClick="btnDownloadAllBOM_Click" CssClass="btn btn-success" />

                            <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="BOM_NO" CssClass="mydatagrid MOT"
                                HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px" HeaderStyle-Width="80px">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>" CssClass="form-label"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="TAX_TYPE" HeaderText="Tax Type" ItemStyle-HorizontalAlign="Center" />--%>
                                        <asp:BoundField DataField="BOM_NO" HeaderText="BOM No" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="PROCESS" HeaderText="Process" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="FGINPART_NO" HeaderText="FG Part No" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="FGINPART_NAME" HeaderText="FG Part Name" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="250px"     HeaderStyle-Width="250px"/>
<%--                                        <asp:BoundField DataField="INPART_NO" HeaderText="Inpart No" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="INPART_NAME" HeaderText="Inpart Name" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="USAGE" HeaderText="Usage" ItemStyle-HorizontalAlign="Center" />--%>
                                    <asp:TemplateField HeaderText="FG QC" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# 
                                                Eval("FGQC") != DBNull.Value && Convert.ToInt32(Eval("FGQC")) == 1 
                                                ? "Active" 
                                                : "Inactive" 
                                            %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

<asp:TemplateField HeaderText="ACTION" ItemStyle-HorizontalAlign="Center">
    <ItemTemplate>
     <%--   <!-- Existing Print Button -->
        <asp:LinkButton runat="server" CommandName="Download" OnCommand="Download_Command" 
            CommandArgument='<%# Eval("FGINPART_NO") + "|" + Eval("BOM_NO") %>' 
            ToolTip="Print" Style="padding: 10px; color: green;">
            <i class="fa fa-print" aria-hidden="true"></i>
        </asp:LinkButton>--%>

        <!-- View BOM Button -->
          <%--  <asp:HyperLink
                ID="btnViewBOM"
                runat="server"
                NavigateUrl='<%# ResolveUrl("~/Production/BOM.aspx") +
                    "?view=1&fgPartNo=" +
                    Server.UrlEncode(Eval("FGINPART_NO").ToString()) +
                    "&bomNo=" +
                    Server.UrlEncode(Eval("BOM_NO").ToString()) %>'
                Target="_blank"
                ToolTip="View BOM"
                Style="padding: 10px; color: #005BAC;">

                <i class="fa fa-eye" aria-hidden="true"></i>

            </asp:HyperLink>--%>

        <!-- View BOM Button (opens popup) -->
<a href="javascript:;" class="bom-view-btn" title="View BOM"
   data-fg='<%# Server.HtmlEncode(Convert.ToString(Eval("FGINPART_NO"))) %>'
   data-bom='<%# Server.HtmlEncode(Convert.ToString(Eval("BOM_NO"))) %>'
   style="padding: 10px; color: #005BAC;">
    <i class="fa fa-eye" aria-hidden="true"></i>
</a>

        <!-- New Delete Button -->
        <asp:LinkButton runat="server" CommandName="DeleteBOM" OnClientClick='<%# "return confirmDelete(\"" + Eval("BOM_NO") + "\", \"" + Eval("FGINPART_NO") + "\");" %>' 
            ToolTip="Delete" Style="padding: 10px; color: red;">
            <i class="fa fa-trash" aria-hidden="true"></i>
        </asp:LinkButton>

        <!-- New View Previous Button -->
        <asp:LinkButton runat="server" CommandName="ViewPrevious" OnCommand="ViewPrevious_Command" 
            CommandArgument='<%# Eval("FGINPART_NO") %>' 
            ToolTip="View Previous Versions" Style="padding: 10px; color: blue;">
            <i class="fa fa-history" aria-hidden="true"></i>
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
    </div>
   
      <!-- BOM VIEW POPUP -->
    <div class="modal fade" id="bomViewModal" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background:#005BAC; color:white;">
                    <h5 class="modal-title">BOM Details</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close" style="color:white;">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>

                <div class="modal-body">
                    <div id="bomViewError" style="color:red; display:none;"></div>
                    <div id="bomViewLoading" class="text-center" style="display:none;">Loading...</div>

                    <div id="bomViewBody" style="display:none;">
                        <div class="bom-info">
                            <div class="bom-info-item"><label>BOM Number</label><span id="vBomNo"></span></div>
                            <div class="bom-info-item"><label>FG Part Number</label><span id="vFgNo"></span></div>
                            <div class="bom-info-item"><label>FG Part Name</label><span id="vFgName"></span></div>
                            <div class="bom-info-item"><label>Process</label><span id="vProcess"></span></div>
                            <div class="bom-info-item"><label>FG QC</label><span id="vFgqc"></span></div>
                            <div class="bom-info-item"><label>Created By</label><span id="vUser"></span></div>
                        </div>

                        <h6 style="color:#005BAC; font-weight:600;">BOM Component Details</h6>
                        <div class="table-responsive">
                            <table class="table table-bordered table-sm text-center bom-popup-grid">
                                <thead>
                                    <tr>
                                        <th>S.No</th><th>Input Part No</th><th>Input Part Name</th><th>Usage</th><th>BOM Value</th>
                                    </tr>
                                </thead>
                                <tbody id="vItems"></tbody>
                            </table>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

</asp:Panel>



    <script type="text/javascript">
        function showUploadPopup() {
            var fgqcChecked = document.getElementById("<%= chkFGQC.ClientID %>").checked;
    document.getElementById("fgqcStatus").innerText = fgqcChecked ? "YES" : "NO";

    document.getElementById("confirmUploadModal").style.display = "flex";
    return false;  // block server postback
}

function closeUploadModal() {
    document.getElementById("confirmUploadModal").style.display = "none";
}

function confirmUpload() {
    closeUploadModal();
            document.getElementById("<%= btnConfirmUpload.ClientID %>").click();
        }

        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
    </script>
    <script type="text/javascript">
        function allowOnlyNumbers(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            // Allow: backspace, delete, tab, escape, enter
            if ([8, 46, 9, 27, 13].indexOf(charCode) !== -1 ||
                // Allow: Ctrl+A, Ctrl+C, Ctrl+V, Ctrl+X
                (evt.ctrlKey === true && [65, 67, 86, 88].indexOf(charCode) !== -1)) {
                return true;
            }
            // Allow only digits
            if (charCode < 48 || charCode > 57) {
                evt.preventDefault();
                return false;
            }
            return true;
        }

        // Attach to textbox on page load
        document.addEventListener("DOMContentLoaded", function () {
            var txtusage = document.getElementById('<%= txtusage.ClientID %>');
        if (txtusage) {
            txtusage.addEventListener('keypress', allowOnlyNumbers);
            txtusage.addEventListener('paste', function (e) {
                e.preventDefault(); // Block paste
            });
        }
    });
    </script>
    <script>
        $("#<%= ddlpartno.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddlfgpartno.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>

    <script>
        $("#<%= ddlprocess.ClientID %>").select2({
            /*placeholder: "Select a po Type",*/
            /*allowClear: true*/
        });
    </script>

<%--    <script>
        $("#<%= ddliptype.ClientID %>").select2({
            /*placeholder: "Select a tax Type",*/
            /*allowClear: true*/
        });
    </script>--%>
      <script type="text/javascript">
          function confirmDelete(bomNo, fgPartNo) {
              var reason = prompt("Why are you deleting BOM No: " + bomNo + "?\nPlease enter remarks (mandatory):", "");
              if (reason === null || reason.trim() === "") {
                  alert("Remarks are mandatory to delete!");
                  return false;
              }
              // Send remarks to server via hidden field or query string
              // We'll use __doPostBack to pass custom data
              __doPostBack('DeleteBOMWithReason', fgPartNo + '|' + bomNo + '|' + encodeURIComponent(reason.trim()));
              return false;
          }
      </script>


  <%--  <script type="text/javascript">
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
    </script>--%>

 <%--       <script type="text/javascript">
            $(document).ready(function () {

                // Get only the actual GridDetail table
                var table = document.getElementById('<%= GridDetail.ClientID %>');

            // Initialize only if the element exists and is a TABLE
            if (table && table.tagName.toLowerCase() === "table") {

                if ($.fn.DataTable &&
                    !$.fn.DataTable.isDataTable(table)) {

                    $(table).DataTable({
                        lengthChange: true,
                        lengthMenu: [[10, 15, -1], [10, 15, "All"]],
                        searching: true,
                        ordering: true,
                        paging: true
                    });
                }
            }

        });
    </script>--%>

    <script type="text/javascript">
        $(document).ready(function () {

            var table = document.getElementById('<%= GridDetail.ClientID %>');
        if (!table) { return; }

        if ($.fn.DataTable.isDataTable(table)) {
            $(table).DataTable().destroy();
        }

        var dt = $(table).DataTable({
            lengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            searching: true,
            ordering: true,
            paging: true,
            scrollY: "420px",
            scrollX: true,
            scrollCollapse: true,
            autoWidth: false,
            responsive: false
        });

        // Re-align header/body widths once everything has loaded
        $(window).on('load', function () {
            dt.columns.adjust();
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

    <script type="text/javascript">
        function bomEsc(v) {
            return $('<div/>').text(v == null ? '' : String(v)).html();
        }

        $(document).on('click', '.bom-view-btn', function () {
            var fg = $(this).attr('data-fg');
            var bom = $(this).attr('data-bom');

            $('#bomViewError').hide().text('');
            $('#bomViewBody').hide();
            $('#bomViewLoading').show();
            $('#bomViewModal').modal('show');

            $.ajax({
                url: window.location.pathname,   // posts to the same page, works with friendly URLs
                type: 'POST',
                dataType: 'json',
                data: { bomAction: 'view', fg: fg, bom: bom }
            }).done(function (r) {
                $('#bomViewLoading').hide();

                if (r && r.sessionExpired) {
                    window.location.href = '<%= ResolveUrl("~/Login.aspx") %>';
                return;
            }
            if (!r || !r.success) {
                $('#bomViewError').text((r && r.message) || 'Unable to load BOM details.').show();
                return;
            }

            $('#vBomNo').text(r.bomNo);
            $('#vFgNo').text(r.fgPartNo);
            $('#vFgName').text(r.fgPartName);
            $('#vProcess').text(r.process);
            $('#vFgqc').text(r.fgqc);
            $('#vUser').text(r.createdBy);

            var html = '';
            $.each(r.items, function (i, x) {
                html += '<tr><td>' + (i + 1) + '</td><td>' + bomEsc(x.partNo) + '</td><td>' +
                    bomEsc(x.partName) + '</td><td>' + bomEsc(x.usage) + '</td><td>' +
                    bomEsc(x.bomValue) + '</td></tr>';
            });
            $('#vItems').html(html);
            $('#bomViewBody').show();
        }).fail(function () {
            $('#bomViewLoading').hide();
            $('#bomViewError').text('Could not reach the server. Please try again.').show();
        });
    });
    </script>

</asp:Content>