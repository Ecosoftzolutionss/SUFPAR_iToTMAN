<%@ Page Title="Scrap / FG Issue Approval" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
         CodeBehind="Srap_Approve.aspx.cs" Inherits="IERP.Srap_Approve" %>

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
    <style>
        .MOT th { background: #005BAC; color: white; text-align: center; }
        .issue-link { color: #005BAC; font-weight: bold; text-decoration: underline; cursor: pointer; }
        .issue-link:hover { color: #003366; }
        .approve-btn { background: #28a745; color: white; padding: 6px 16px; border: none; border-radius: 4px; }
        .modal-header { background: #005BAC; color: white; }
        .table-parts th { background: #f8f9fa; }
    </style>
        <div class="top_nav">
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class="navbar-right" style="text-align: center">
                    <span style="font-size: 22px; font-weight: 700; color: #fff;">Scrap Approve (Finished Goods)</span>
                    <li class="nav-item dropdown open" style="padding-left: 20px;">
                        <a href="javascript:;" class="user-profile" aria-haspopup="true" data-toggle="dropdown" aria-expanded="false">
                            Welcome <asp:Label ID="lbusername" runat="server" Style="color: #28a745; font-weight: bold;"></asp:Label>
                            <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="User">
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
                    <div class="x_title">
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content">
                        <asp:GridView ID="gvIssues" runat="server" AutoGenerateColumns="false"
                                      CssClass="table table-bordered MOT table-striped"
                                      OnRowCommand="gvIssues_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Issue No">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkIssueNo" runat="server" 
                                                        Text='<%# Eval("ISSUE_NO") %>' 
                                                        CssClass="issue-link"
                                                        CommandName="ViewParts"
                                                        CommandArgument='<%# Eval("ISSUE_NO") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="approve-btn"
                                                    CommandName="ViewParts"
                                                    CommandArgument='<%# Eval("ISSUE_NO") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="text-center text-info" style="padding:20px;">
                                    No pending issues for approval.
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Parts Approval Modal -->
    <div class="modal fade" id="partsModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Approve Parts - Issue No: <strong><span id="modalIssueNo"></span></strong></h5>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hdnCurrentIssueNo" runat="server" />
                    <div class="table-responsive">
                        <asp:GridView ID="gvParts" runat="server" AutoGenerateColumns="false" 
                                      CssClass="table table-bordered table-parts table-hover">
                            <Columns>
                                <asp:BoundField DataField="FG_PART_NO" HeaderText="Part No" />
                                <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                                <asp:BoundField DataField="ISSUED_QTY" HeaderText="Issued Qty" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="REFERENCE_NO" HeaderText="Reference No" />
                                <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="text-center">No parts found for this issue.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                    <div class="mt-3">
                        <p class="text-danger"><strong>Note: Clicking "Approve All" will approve all parts and deduct stock using FIFO method.</strong></p>
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnApproveAll" runat="server" Text="Approve All Parts" 
                                CssClass="btn btn-success btn-lg" OnClick="btnApproveAll_Click" />
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function openPartsModal(issueNo) {
            document.getElementById('modalIssueNo').innerText = issueNo;
            document.getElementById('<%= hdnCurrentIssueNo.ClientID %>').value = issueNo;
            $('#partsModal').modal('show');
        }
    </script>
</asp:Content>