<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WORK_ISSUE.aspx.cs" Inherits="IERP.WORK_ISSUE" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>


    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            var textContainer = $("#<%= lbalert.ClientID %>");
            setTimeout(function () {
                textContainer.removeClass("blinking-text");
                textContainer.hide();
            }, 5000);
        });

        // Client-side validation for Issued Qty



    </script>
    <style>
        @keyframes blink {
            0% { opacity: 1; color: red; }
            50% { opacity: 0; color: red; }
            100% { opacity: 1; color: red; }
        }
        .blinking-text {
            animation: blink 1s infinite;
        }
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
        .x_panel {
            margin-bottom: 0px !important;
            max-height: 83vh !important;
        }
        .highlight-row {
            background-color: lightgreen !important;
        }
        .mydatagrid {
            width: 100%;
            border-collapse: collapse;
        }
    </style>
    <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">MATERIAL ISSUE</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
                            <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>
    <div class="right_col" role="main" style="gap: 18px; min-height: 85vh;">
        <div style="width: 92vw;">
            <div class="row">
                <div class="col-lg-12">
                    <div class="x_panel">
                        <div class="row">
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">WO ID</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtwoid" TabIndex="4"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group row">
                                    <label for="Description" class="col-sm-3 col-form-label required">FG No</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox runat="server" ReadOnly="true" class="form-control" ID="txtitemno" TabIndex="4"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div style="text-align: center">
                <asp:Label runat="server" ID="lbalert" Style="font-size: 20px" CssClass="blinking-text"></asp:Label>
            </div>
            <div class="row">
                <div class="col-lg-12">
                    <div class="x_panel" style="max-height: 90vh; overflow-y: auto">
                        <asp:GridView ID="gvSubParts" runat="server" AutoGenerateColumns="false" CssClass="mydatagrid MOT" OnRowDataBound="gvSubParts_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="MATREQ_NO" HeaderText="Material Req No" />
                                <asp:BoundField DataField="PART_NO" HeaderText="Part No" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                <%--                <asp:BoundField DataField="REQ_OTY" HeaderText="Material Req Qty" />--%>

                               <asp:TemplateField HeaderText="Req Qty" ControlStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtreqqty" BackColor="White" Enabled="false" BorderStyle="None" ToolTip='<%# Eval("REQ_OTY") %>' Text='<%# Eval("REQ_OTY") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="STOCK_QTY" HeaderText="Available Stock" />
<asp:TemplateField HeaderText="Issued Qty" ItemStyle-HorizontalAlign="Center">
    <ItemTemplate>
        <asp:TextBox ID="txtIssuedQty" runat="server" Text='<%# Bind("IssuedQty") %>' CssClass="form-control"
            onkeypress="return isNumberKey(event)"
            oninput="validateQtyLimit(this)">
        </asp:TextBox>
        <span class="error-message" style="color:red; display:none;"></span>
    </ItemTemplate>
</asp:TemplateField>


                              

                                <asp:BoundField DataField="RACK_NO" HeaderText="Rack No" />
                            </Columns>
                        </asp:GridView>
                          <span class="error-message" style="color:red; display:none;"></span>
                    </div>
                </div>
            </div>
            <div style="text-align: center; margin-top: 20px;">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn SaveButton" OnClick="btnSave_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ClearButton" OnClick="btnClear_Click" Visible="false"/>
            </div>
        </div>

                            <asp:Button ID="btnToggleOutputGrid" runat="server" Text="Show Output Parts" OnClick="btnToggleOutputGrid_Click" CssClass="btn SaveButton" style="    height: 33px;"/>
<asp:GridView ID="gvOutputParts" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered">
    <Columns>
          <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center">
      <ItemTemplate>
          <%# Container.DataItemIndex + 1 %>
      </ItemTemplate>
  </asp:TemplateField>
        <asp:BoundField DataField="INPART_NO" HeaderText="Input Part No" />
        <asp:BoundField DataField="OUTPART_NO" HeaderText="Output Part No" />
        <asp:BoundField DataField="OUTPART_NAME" HeaderText="Output Part Name" />
        <asp:BoundField DataField="OUTPUT_USAGE" HeaderText="Output Usage" />
    </Columns>
</asp:GridView>
    </div>
    <asp:Label ID="lbldep" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lbldiv" runat="server" Visible="false"></asp:Label>
  <script type="text/javascript">
      $(document).ready(function () {
          $("#<%= gvSubParts.ClientID %>").DataTable({
            bLengthChange: true,
            lengthMenu: [[10, 15, -1], [10, 15, "All"]],
            bFilter: true,
            bSort: true,
            bPaginate: true
        });

        var textContainer = $("#<%= lbalert.ClientID %>");
          setTimeout(function () {
              textContainer.removeClass("blinking-text");
              textContainer.hide();
          }, 5000);
      });

      function isNumberKey(evt) {
          var charCode = evt.which ? evt.which : evt.keyCode;
          var inputField = evt.target;
          if (charCode < 48 || charCode > 57) {
              return false;
          }
          //if (inputField.value.length === 0 && !(charCode === 55 || charCode === 56 || charCode === 57)) {
          //    return false;
          //}
          return true;
      }

      function validateQtyLimit(element) {
          // Get the entered quantity
          var enteredQty = parseFloat(element.value);
          // Get the row containing the TextBox
          var row = element.closest('tr');

          var reqQty = parseFloat(row.querySelector('input[id*="txtreqqty"]').value);
          // Get the error message span in the same row
          var errorSpan = row.querySelector('.error-message');

          // Validate the entered quantity
          if (!isNaN(enteredQty) && !isNaN(reqQty) && enteredQty > reqQty) {
              // Show error message
              errorSpan.textContent = 'Entered quantity cannot exceed Req (' + reqQty + ')';
              errorSpan.style.display = 'inline';
              // Highlight the input with red border
              element.style.border = '2px solid red';
              // Clear the input
              element.value = '';

              // Reset error message and border after 1.5 seconds
              setTimeout(function () {
                  errorSpan.textContent = '';
                  errorSpan.style.display = 'none';
                  element.style.border = '1px solid #ccc';
              }, 1500);
          } else {
              // Clear any previous error
              errorSpan.textContent = '';
              errorSpan.style.display = 'none';
              element.style.border = '1px solid #ccc';
          }
      }


      function showError($error, $element, message) {
          $error.text(message).show();
          $element.val('');
          $element.css('border', '2px solid red');
          setTimeout(function () {
              $error.text('').hide();
              $element.css('border', '1px solid #ccc');
          }, 1500);
      }

  </script>

</asp:Content>

