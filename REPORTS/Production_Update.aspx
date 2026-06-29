<%@ Page Title="Production Update"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Production_Update.aspx.cs"
    Inherits="IERP.Production_Update" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ================= SCRIPTS ================= -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <link rel="stylesheet"
        href="https://cdn.datatables.net/1.13.7/css/jquery.dataTables.min.css" />
    <link rel="stylesheet"
        href="https://cdn.datatables.net/buttons/2.4.2/css/buttons.dataTables.min.css" />

    <script src="https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/2.4.2/js/dataTables.buttons.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/2.4.2/js/buttons.html5.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>
    <!-- SELECT2 -->
<link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
<script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>


    <!-- ================= STYLE ================= -->
    <style>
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
        /* control width tuning */
.input-sm {
    width: 260px;   /* adjust if needed */
}

.select-sm {
    width: 260px;
}

/* center buttons row */
.button-row {
    text-align: center;
}

    </style>

    <!-- ================= TOP BAR ================= -->
    <div class="top_nav">
        <div class="nav_menu">
            <nav class="nav navbar-nav">
                <ul class="navbar-right">
                    <span style="font-size:20px;font-weight:600;">
                        PRODUCTION UPDATE
                    </span>
                    <li class="nav-item">
                        Welcome
                        <asp:Label ID="lbusername" runat="server"
                            Style="color:#28a745"></asp:Label>
                    </li>
                </ul>
            </nav>
        </div>
    </div>

    <!-- ================= BODY ================= -->
    <div class="right_col" role="main">
        <div class="x_panel">
            <div class="x_content">

               
               
<!-- SEARCH PANEL -->

<!-- ROW 1 : Inputs -->
<div class="row align-items-center mb-3">

    <!-- Part No -->
    <div class="col-lg-4">
        <div class="d-flex align-items-center">
            <label class="mb-0 mr-2" style="min-width:70px;">Part No</label>
            <asp:TextBox ID="txtSearchPartNo"
                runat="server"
                CssClass="form-control input-sm" />
        </div>
    </div>

    <!-- Department -->
   <%-- <div class="col-lg-4">
        <div class="d-flex align-items-center">
            <label class="mb-0 mr-2" style="min-width:90px;">Department</label>
            <asp:DropDownList ID="ddlDepartment"
                runat="server"
                CssClass="form-control select-sm"
                DataTextField="DEPT_NAME"
                DataValueField="DEPT_NAME">
            </asp:DropDownList>
        </div>
    </div>--%>
    <!-- Department -->
<div class="col-lg-4">
    <div class="d-flex align-items-center">
        <label class="mb-0 mr-2" style="min-width:90px;">Department</label>

        <asp:DropDownList ID="ddlDepartment"
            runat="server"
            CssClass="form-control select-sm"
            DataTextField="DEPT_NAME"
            DataValueField="DEPT_NAME">
        </asp:DropDownList>
    </div>
</div>


</div>

<!-- ROW 2 : Buttons -->
<div class="row">
    <div class="col-lg-12 button-row">

        <asp:Button ID="btnSearch"
            runat="server"
            Text="Search"
            CssClass="btn SaveButton mr-2"
            OnClick="btnSearch_Click" />

        <asp:Button ID="btnClear"
            runat="server"
            Text="Clear"
            CssClass="btn ClearButton"
            OnClick="btnClear_Click" />

    </div>
</div>



                <br />

                <!-- MESSAGES -->
                <asp:Label ID="lbalert" runat="server"
                    Style="font-size:16px;color:red;"></asp:Label>

                <br /><br />

                <!-- GRID -->
                <asp:GridView ID="GridDetail"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-bordered MOT"
                    ShowHeaderWhenEmpty="true">

                    <Columns>

                        <asp:TemplateField HeaderText="S.No">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="WO_NO" HeaderText="WO No" />
                        <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                        <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                        <asp:BoundField DataField="PROCESS" HeaderText="Process" />
                        <asp:BoundField DataField="DEPARTMENT" HeaderText="Department" />
                        <asp:BoundField DataField="P_FROMDATE" HeaderText="Date" />
                        <asp:BoundField DataField="PRODUCED_QTY" HeaderText="Produced Qty" />
                        <asp:BoundField DataField="SCRAP_QTY" HeaderText="Scrap Qty" />
                        <asp:BoundField DataField="SCRAP_REASON" HeaderText="Scrap Reason" />
                        <asp:BoundField DataField="TIMESTAMP" HeaderText="Updated On" />

                    </Columns>

                </asp:GridView>

            </div>
        </div>
    </div>

    <!-- ================= DATATABLE INIT  ================= -->
    <script type="text/javascript">
        $(document).ready(function () {
            $('[id*=GridDetail]').DataTable({
                destroy: true,
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Production Update'
                    }
                ]
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {

            // Department dropdown searchable
            $('#<%= ddlDepartment.ClientID %>').select2({
            placeholder: 'Select Department',
            allowClear: true,
            width: '260px'
        });

    });
    </script>


</asp:Content>
