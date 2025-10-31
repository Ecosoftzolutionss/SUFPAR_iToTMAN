<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cancel.aspx.cs" Inherits="IERP.PURCHASE.Cancel" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/print-js/1.6.0/print.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimeout(function () {
                $("#<%= lbalert.ClientID %>").removeClass("blinking-text");
            }, 2000); // Stop blinking after 5 seconds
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
    </style>
    <!-- Modal Styles -->
<style>
    .modal {
        position: fixed;
        top: 0; left: 0;
        width: 100%; height: 100%;
        background-color: rgba(0,0,0,0.5);
        z-index: 1000;
        display: flex;
        justify-content: center;
        align-items: center;
    }
    .modal-content {
        background: #fff;
        padding: 20px;
        border-radius: 12px;
        width: 400px;
        position: relative;
    }
    .close {
        position: absolute;
        top: 10px; right: 15px;
        font-size: 22px;
        cursor: pointer;
    }
</style>

    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PO CANCEL</span>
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
        <label for="txtponumber" class="col-sm-5 col-form-label">PO NO</label>
        <div class="col-sm-7">
            <asp:TextBox ID="txtponumber" runat="server" CssClass="form-control" TabIndex="1" Placeholder="Enter PO NO"></asp:TextBox>
        </div>
    </div>
</div>

<!-- Search Button -->
<div class="col-lg-1">
    <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnsearch_Click" TabIndex="2" />
</div>


                            
                           
                         
<div class="col-lg-3">
    <div class="form-group row">
        <label for="expiredate" class="col-sm-5 col-form-label">EXPIRE DATE:</label>
        <div class="col-sm-7">
         <%--   <asp:TextBox ID="expiredate" runat="server" CssClass="form-control" TabIndex="1" Placeholder=""></asp:TextBox>--%>
<asp:TextBox ID="expiredate" runat="server" CssClass="form-control" TextMode="Date"/>


        </div>
    </div>
</div>

<div class="col-lg-1">
    <asp:Button ID="updateDate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" TabIndex="2" />
</div>
                            </div>
                        </div>
                             
<%--                        <div class="row">
                            

                       
                        </div>--%>
                        <br />
                        <br />

                        <div class="col-lg-5">
                            <asp:Label ID="lbalert" runat="server" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>

                        </div>
                    </div>
               
<!-- Alert Label for Expiry Date Validation -->


                

                <!-- GridView to show results -->
<div class="col-lg-12 mt-3">
    <asp:GridView ID="Grid_View" runat="server" CssClass="mydatagrid" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="PO_NO" HeaderText="PO NO" />
            <asp:BoundField DataField="PO_PART_NO" HeaderText="Part No" />
            <asp:BoundField DataField="PO_PART_NAME" HeaderText="Part Name" />
            <asp:BoundField DataField="PO_RATE" HeaderText="Rate" />
            <asp:BoundField DataField="PO_QTY" HeaderText="Qty" />
            <asp:BoundField DataField="PO_BALQTY" HeaderText="Balance Qty" />
                <asp:BoundField DataField="PO_RATE" HeaderText="Rate" />
        </Columns>
    </asp:GridView>
       <div class="text-end mt-2">
        <asp:Button ID="btnCancel" runat="server" Visible="false" Text="Cancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" />
    </div>
</div>
                            </div>
            </div>
        </div>
                    <!-- Modal Popup -->
<div id="cancelModal" class="modal" style="display:none;">
    <div class="modal-content">
        <span class="close" onclick="hideModal()">&times;</span>
        <h5>Remarks</h5>
        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control mb-3" TextMode="MultiLine" Rows="3" Width="100%"></asp:TextBox>
        <asp:Button ID="btnSaveRemarks" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSaveRemarks_Click" />
    </div>
</div>


     <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>

<!-- Modal JS -->
<script>
    function showModal() {
        document.getElementById("cancelModal").style.display = "flex";
    }

    function hideModal() {
        document.getElementById("cancelModal").style.display = "none";
    }
</script>

            <script type="text/javascript">
                $(function () {
                    $("[id*=Grid_View]").DataTable(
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

