<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PRODUCTION_LIST.aspx.cs" Inherits="IERP.PRODUCTION_LIST" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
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
          .MOT th {
      background: #005BAC;
      color: white;
      padding: 10px;
  }
  .SaveButton {
      background: #005BAC;
      color: white;
  }
  .ClearButton {
      background: #000;
      color: white;
  }
        .table-responsive {
            display: inline-table !important;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">PRODUCTION LIST</span>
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
            <div class="col-lg-12">
                <div class="x_panel">
                    <asp:GridView ID="GridDetail" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="mydatagrid MOT" style="width: 90vw;" OnRowDataBound="GridDetail_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" SortExpression="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text="<%#Container.DataItemIndex+1 %>" CssClass="form-label"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="WO_NO" HeaderText="WO NO" />
                            <asp:BoundField DataField="Process" HeaderText="Process" />
                            <asp:BoundField DataField="Item_No" HeaderText="Item Number" />
                            <asp:BoundField DataField="item_name" HeaderText="Item Name" />
                            <asp:BoundField DataField="TimeStamp" HeaderText="Date" />
                            <asp:BoundField DataField="QuantitytoProduce" HeaderText="Qty to Produce" />
                            <asp:TemplateField HeaderText="Option" SortExpression="">
                                <ItemTemplate>
                                    <div style="text-align: center;">
<asp:LinkButton runat="server" Text="Issue" OnCommand="Issued_Command" CommandName="Issue"
    CommandArgument='<%# Eval("WO_NO") + "," + Eval("Item_No") + "," + Eval("QuantitytoProduce") + "," + Eval("BOM_NO") %>' 
    class="btn SaveButton btn1" ToolTip="Issue"></asp:LinkButton>

                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Popup 09faz -->

    <script type="text/javascript">
        function showModal() {
            document.getElementById("viewModal").style.display = "block";
        }
        function hideModal() {
            document.getElementById("viewModal").style.display = "none";
        }
    </script>


<script type="text/javascript">
    $(document).ready(function () {
        $("#<%= GridDetail.ClientID %>").DataTable({
            bLengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            bFilter: true,
            bSort: true,
            bPaginate: true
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

</asp:Content>
