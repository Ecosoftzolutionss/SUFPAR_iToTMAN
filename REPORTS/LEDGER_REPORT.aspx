<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LEDGER_REPORT.aspx.cs" Inherits="IERP.REPORTS.LEDGER_REPORT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>


    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
    <style>
        .mydatagrid {
            height: auto !important;
            overflow-y: auto !important;
             display: block !important;
             WIDTH: 100% ! IMPORTANT;

        }

       .table {
    white-space: nowrap;
    border-collapse: collapse;
}
.table th, .table td {
    padding: 8px;
    text-align: center;
}

        .header {
            white-space: nowrap; /* Prevents wrapping */
            overflow: hidden; /* Hides overflow content */
            text-align: center;
            padding: 5px; /* Adjust padding for neatness */
            font-size: 14px; /* Appropriate font size */
        }
    </style>
    <style>
        .select2-container--default .select2-selection--multiple .select2-selection__rendered {
            max-height: 85px !important; /* Fixed height for the dropdown */
            overflow-y: auto; /* Enable scrolling */
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">STOCK LEDGER REPORT</span>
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
      <label for="Description" class="col-sm-4 col-form-label">Year</label>
      <div class="col-sm-7">
          <asp:DropDownList runat="server" class="form-control" ID="ddfinyear" OnSelectedIndexChanged="ddfinyear_SelectedIndexChanged"  TabIndex="6">
             <%-- <asp:ListItem Text="Select" Value="" />
              <asp:ListItem Text="2025" Value="2025" />
              <asp:ListItem Text="2026" Value="2026" />
              <asp:ListItem Text="2027" Value="2027" />
              <asp:ListItem Text="2028" Value="2028" />--%>
          </asp:DropDownList>
      </div>
  </div>






                               
                            </div>
                            <div class="col-lg-3">

                                 <div class="form-group row">
     <label for="Description" class="col-sm-4 col-form-label">Month</label>
     <div class="col-sm-7">
         <asp:DropDownList runat="server" class="form-control" ID="ddmonth"  OnSelectedIndexChanged="ddmonth_SelectedIndexChanged"  placeholder="Select" TabIndex="6">
             <asp:ListItem Text="Select" Value="" />
             <asp:ListItem Text="JANUARY" Value="JANUARY" />
             <asp:ListItem Text="FEBRUARY" Value="FEBRUARY" />
             <asp:ListItem Text="MARCH" Value="MARCH" />
             <asp:ListItem Text="APRIL" Value="APRIL" />
             <asp:ListItem Text="MAY" Value="MAY" />
             <asp:ListItem Text="JUNE" Value="JUNE" />
             <asp:ListItem Text="JULY" Value="JULY" />
             <asp:ListItem Text="AUGUST" Value="AUGUST" />
             <asp:ListItem Text="SEPTEMBER" Value="SEPTEMBER" />
             <asp:ListItem Text="OCTOBER" Value="OCTOBER" />
             <asp:ListItem Text="NOVEMBER" Value="NOVEMBER" />
              <asp:ListItem Text="DECEMBER" Value="DECEMBER" />
         </asp:DropDownList>
     </div>
 </div>
                                </div>
                                

                                 <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="fromDate" class="col-sm-4 col-form-label">From Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox 
                                                ID="txtFromDate" 
                                                runat="server" 
                                                class="form-control" 
                                                TextMode="Date" 
                                                AutoPostBack="true" 
                                                OnTextChanged="txtFromDate_TextChanged"  
                                                placeholder="From Date">
                                            </asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="form-group row">
                                    <label for="toDate" class="col-sm-4 col-form-label">To Date</label>
                                    <div class="col-sm-7">
                                        <div class="input-group date">
                                            <asp:TextBox runat="server" class="form-control" ID="txtToDate" TextMode="Date" placeholder="From Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        
                        </div>
                        <div class="row">
                            <br />

                            <div class="col-lg-3">
                                <div class="form-group row">
     <label for="Description" class="col-sm-4 col-form-label">Part No/Name </label>
     <div class="col-sm-7">
         <asp:DropDownList runat="server" class="form-control" ID="ddlPartNoName" placeholder="Select" TabIndex="5">
         </asp:DropDownList>
     </div>
 </div>
                            </div>
                            <div class="col-lg-3">
                                 <div class="form-group row">
     <label for="Description" class="col-sm-4 col-form-label">Part Type</label>
     <div class="col-sm-7">
         <asp:DropDownList runat="server" class="form-control" ID="ddlparttype" placeholder="Select" TabIndex="5">
         </asp:DropDownList>
     </div>
 </div>
                              
                            </div>
                        </div>
                        <br /> <br />
                        <%--  Adding item names --%>
                        <div class="row">
                            <div class="col-md-5" style="text-align: center">
                                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <asp:HiddenField ID="hfRecordID" runat="server" />
                                <asp:Button ID="Search" runat="server" Text="Search" TabIndex="10" CssClass="btn btn-primary btn1" OnClick="Search_Click" />
                                <asp:Button ID="Clear" runat="server" Text="Clear" TabIndex="9" CssClass="btn btn-primary btn1" OnClick="Clear_Click" UseSubmitBehavior="false" />                           
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
               <div class="x_panel" >
                    <asp:Button ID="btnExport" runat="server" Text="Export to Excel" CssClass="btn btn-secondary btn3" OnClick="btnExport_Click"/>
                  <BR />
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false"  CssClass="mydatagrid"
                        HeaderStyle-CssClass="header" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" OnDataBound="GridDetail_DataBound" >
                        <Columns>
                           <asp:TemplateField HeaderText="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
    <ItemTemplate>
        <asp:Label runat="server" Text='<%# Eval("SNO") %>' CssClass="form-label"></asp:Label>
    </ItemTemplate>
</asp:TemplateField>
                            <asp:BoundField DataField="LED_PARTNO" HeaderText="" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_OPENINGNOS" HeaderText="OPENING STOCK (NOS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_OPENINGNKGS" HeaderText="OPENING STOCK (KGS)" ItemStyle-HorizontalAlign="Center" />
                           <asp:BoundField DataField="LED_MPRICE" HeaderText="OPENING STOCK RATE"  ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="OPEN_VALUE" HeaderText="OPENING STOCK VALUE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_RECEIPTNOS" HeaderText="PURCHASE STOCK (NOS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_RECEIPTKGS" HeaderText="PURCHASE STOCK (KGS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_MPRICE" HeaderText="PURCHASE PRICE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="RECEIPT_VALUE" HeaderText="PURCHASE VALUE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_ISSUENOS" HeaderText="CONSUMPTION STOCK (NOS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_ISSUEKGS" HeaderText="CONSUMPTION STOCK (KGS) " ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_MPRICE" HeaderText="CONSUMPTION PRICE" ItemStyle-HorizontalAlign="Center" />
                             <asp:BoundField DataField="ISSUE_VALUE" HeaderText="CONSUMPTION VALUE" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_CLOSENOS" HeaderText="CLOSING STOCK (NOS)" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_CLOSEKGS" HeaderText="CLOSING STOCK (KGS) " ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LED_MPRICE" HeaderText="CLOSING PRICE" ItemStyle-HorizontalAlign="Center" />
                              <asp:BoundField DataField="close_VALUE" HeaderText="CLOSING VALUE" ItemStyle-HorizontalAlign="Center" />
                            <%--<asp:BoundField DataField="TIMESTAMP" HeaderText="TIMESTAMP" ItemStyle-HorizontalAlign="Center" />--%>
                          <%--  <asp:BoundField DataField="TYPE" HeaderText="TYPE" ItemStyle-HorizontalAlign="Center" />--%>
                        </Columns>
                    </asp:GridView>
            </div>
               
            </div>
          
        </div>
    </div>




    <script>
        $("#<%= ddlPartNoName.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
    <script>
        $("#<%= ddlparttype.ClientID %>").select2({
            /*placeholder: "Select a company name/id Type",*/
            /*allowClear: true*/
        });
    </script>
     <script>
         $("#<%= ddmonth.ClientID %>").select2({
             /*placeholder: "Select a company name/id Type",*/
             /*allowClear: true*/
         });
     </script>
 <script>
     $("#<%= ddfinyear.ClientID %>").select2({
         /*placeholder: "Select a company name/id Type",*/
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

</asp:Content>
