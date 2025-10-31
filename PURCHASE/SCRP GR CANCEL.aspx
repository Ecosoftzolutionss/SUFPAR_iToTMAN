<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SCRP GR CANCEL.aspx.cs" Inherits="IERP.PURCHASE.SCRP_GR_CANCEL" %>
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

            }, 2000); // Stop blinking after 5 seconds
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">SCRAP GR CANCEL</span>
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
        <label for="txtponumber" class="col-sm-5 col-form-label">SCRAP NO</label>
        <div class="col-sm-7">
            <asp:TextBox ID="txtponumber" runat="server" CssClass="form-control" TabIndex="1" Placeholder="Enter SCRAP NO"></asp:TextBox>
        </div>
    </div>
</div>

<!-- Search Button -->
<div class="col-lg-1">
    <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnsearch_Click" TabIndex="2" />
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
        <asp:BoundField DataField="SGR_NO" HeaderText="SGR No" />
        <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
        <asp:BoundField DataField="ACTUAL_QTY" HeaderText="Actual Qty" />
    </Columns>
    </asp:GridView>
       <div class="text-end mt-2">
           <asp:Button ID="btnCancel" runat="server" Visible="false" Text="Cancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" />

    </div>
</div>
                            </div>
            </div>
        </div>
    <div id="cancelModal" class="modal" style="display:none;">
    <div class="modal-content">
        <span class="close" onclick="hideModal()">&times;</span>
        <h5>Remarks</h5>
        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control mb-3" TextMode="MultiLine" Rows="3" Width="100%"></asp:TextBox>
        <asp:Button ID="btnSaveRemarks" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSaveRemarks_Click" />
    </div>
</div>
                    <!-- Modal Popup -->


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

