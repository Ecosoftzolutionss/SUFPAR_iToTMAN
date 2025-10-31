<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VENDORGRNCANCEL.aspx.cs" Inherits="IERP.PURCHASE.VENDORGRNCANCEL" %>

<asp:Content ID="Content11" ContentPlaceHolderID="MainContent" runat="server">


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
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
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
            top: 10px;
            right: 15px;
            font-size: 22px;
            cursor: pointer;
        }
    </style>
    <!-- Optional CSS for Modal Styling -->
    <style>
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
            justify-content: center;
            align-items: center;
        }

        .modal-content {
            background-color: #fff;
            padding: 20px;
            border-radius: 5px;
            width: 400px;
            max-width: 90%;
        }

        .close {
            float: right;
            font-size: 20px;
            cursor: pointer;
        }

        .form-control {
            width: 100%;
            padding: 8px;
            margin-bottom: 10px;
        }

        .btn-success {
            background-color: #28a745;
            color: white;
            padding: 8px 16px;
            border: none;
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
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">VENDOR CANCEL</span>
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
                                    <label for="textgrno" class="col-sm-5 col-form-label">GR NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="textgrno" runat="server" CssClass="form-control" TabIndex="1" Placeholder="Enter GR NO"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <!-- Search Button -->
                            <div class="col-lg-1">
                                <asp:Button ID="btnsearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnsearch_Click" TabIndex="2" />
                            </div>

                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="expiredate" class="col-sm-4 col-form-label">Inv Date:</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="invdate" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2">
                                <div class="form-group row">
                                    <label for="textgrno" class="col-sm-4 col-form-label">INV NO</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="txtinvno" runat="server" CssClass="form-control" TabIndex="1" Placeholder="Enter Inv No"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-1">
                                <asp:Button ID="updateDate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="updateDate_Click" TabIndex="2" />
                            </div>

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



            <!-- GridView to show results -->
            <div class="col-lg-12 mt-3">

                <asp:GridView ID="Grid_View" runat="server" CssClass="mydatagrid" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField DataField="GR_NO" HeaderText="GR NO" />
                        <asp:BoundField DataField="GR_DATE" HeaderText="GR DATE" />
                        <asp:BoundField DataField="PO_NO" HeaderText="PO NO" />
                        <asp:BoundField DataField="PART_NO" HeaderText="PART NO" />
                        <asp:BoundField DataField="PART_NAME" HeaderText="PART NAME" />
                        <asp:BoundField DataField="RATE" HeaderText="RATE" />
                        <asp:BoundField DataField="HSN_CODE" HeaderText="HSN CODE" />

                        <asp:BoundField DataField="ACTUAL_QTY" HeaderText="BALANCE QTY" />

                        <asp:BoundField DataField="VENGRQTY" HeaderText="QTY IN NO'S" />
                        <asp:BoundField DataField="VENGRKG" HeaderText="QTY IN KG'S" />

                        <asp:BoundField DataField="COMPANY_NAME" HeaderText="COMPANY NAME" />
                        <asp:BoundField DataField="COMPANY_ID" HeaderText="COMPANY ID" />
                    </Columns>
                </asp:GridView>
                <div class="text-end mt-2">
                    <asp:Button ID="btnCancel" runat="server" Visible="false" Text="Cancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" />

                </div>
            </div>
        </div>
    </div>
    <!-- Modal Popup for Remarks -->
    <div id="cancelModal" class="modal" style="display: none;">
        <div class="modal-content">
            <span class="close" onclick="hideModal()">&times;</span>
            <h5>Remarks</h5>
            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control mb-3" TextMode="MultiLine" Rows="3" Width="100%"></asp:TextBox>
            <asp:Button ID="btnSaveRemarks" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSaveRemarks_Click" />
        </div>
    </div>

    <!-- Modal JS -->
    <script>
        function showModal() {
            document.getElementById("cancelModal").style.display = "flex";
        }

        function hideModal() {
            document.getElementById("cancelModal").style.display = "none";
        }
    </script>

    <%--    <script>
        function showModal() {
            document.getElementById("cancelModal").style.display = "flex";
        }

        function hideModal() {
            document.getElementById("cancelModal").style.display = "none";
            document.getElementById('<%= txtRemarks.ClientID %>').value = ''; // Clear remarks
        }
</script>--%>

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
    <script type="text/javascript">
        function validateQtyAndCalculate(sender) {
            var row = sender.parentNode.parentNode;
            var invdcQty = parseFloat(row.querySelector("[id$='txtinvdcqty']").value) || 0;
            var actualQty = parseFloat(row.querySelector("[id$='txtactqty']").value) || 0;
            var rate = parseFloat(row.querySelector("[id$='txtrate']").value) || 0;

            // Validate Invoice/DC Qty should not exceed Actual Qty
            if (invdcQty > actualQty) {
                alert("Invoice/DC Qty should not exceed Actual Qty.");
                sender.value = ""; // Clear invalid input
                return;
            }

            // Calculate the total amount only if both Actual Qty and Rate are entered
            if (actualQty > 0 && rate > 0) {
                var totalAmount = actualQty * rate;
                row.querySelector("[id$='lblTotalAmount']").innerText = totalAmount.toFixed(2);
            }
        }
    </script>







    <%--  <script>
                function printAllPDFs(pdfUrls) {
                    let index = 0;

                    function printNextPDF() {
                       
                        if (index < pdfUrls.length) {
                            let printWindow = window.open(pdfUrls[index], '_blank');
                            printWindow.onload = function () {
                                printWindow.print();
                                setTimeout(function () {
                                    printWindow.close();
                                    index++;
                                    printNextPDF(); // Move to the next PDF after closing the previous one
                                }, 20000); // Wait 2 seconds before printing the next
                            };
                        }
                    }

                    printNextPDF(); // Start printing the first PDF
                }
            </script>--%>

    <script>
        function printAllPDFs(pdfUrls) {
            let index = 0;

            function printNextPDF() {
                if (index < pdfUrls.length) {
                    printJS({
                        printable: pdfUrls[index], // URL of the PDF
                        type: 'pdf',
                        showModal: false, // Hide print modal
                        onPrintDialogClose: function () {
                            index++;
                            printNextPDF(); // Move to the next PDF after printing
                        }
                    });
                }
            }

            printNextPDF(); // Start printing the first PDF
        }
    </script>
</asp:Content>
