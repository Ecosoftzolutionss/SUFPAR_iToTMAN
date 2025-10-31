
<%@ Page Title="SUFPAR" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MOT_DASHBOARD.aspx.cs" Inherits="IERP.MOT_DASHBOARD" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
<script src="https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels"></script>
        <link href="<%= ResolveUrl("~/Referpak/dropdown/select2.min.css") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Referpak/dropdown/select2.min.js")  %>"></script>
    <script src="<%= ResolveUrl("~/Referpak/toplink/bootstrap.bundle.min.js")  %>"></script>


    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
        <style>
    body {
        font-family: Arial, sans-serif;
        background-color: #f0f2f5;
        margin: 0;
        /*padding: 20px;*/
/*        padding-left: 16px;
    padding-right: 16px;*/
    }
            .nav-sm footer {
                    display: none !important;
            }
    .breadcrumb{
             background-color: white !important; 
    border-radius: 0 !important;
    font-size: 11px !important;
    height: 20px !important;
    list-style: none !important;
    /* margin: 1px 0; */
    padding: 2px 11px !important;
    /* -webkit-box-shadow: 0 1px rgba(0, 0, 0, .1); */
    /* box-shadow: 0 1px rgba(0, 0, 0, .1); */
    margin-bottom: 1px !important;
    }
.dashboard-container {
  /*  max-width: 1400px;*/
    margin: 0 auto;
/*    padding: 20px;*/
    background-color: #ffffff; /* white card-like background */
    border: 1px solid #ccc;    /* subtle border */
    border-radius: 12px;       /* rounded corners */
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.1); /* soft outer shadow */
/*    padding-top: 76px;*/
padding-left:81px;
    padding-right: 24px;
}


    .header {
        display: flex;
        justify-content: space-between;
        align-items: center;
/*        margin-bottom: 20px;*/
    }

    .header h2 {
        margin: 0;
        color: #333;
    }

    .year-selector {
        display: flex;
        gap: 10px;
    }

    .year-selector select,
    .year-selector input {
        padding: 6px 10px;
        border: 1px solid #ccc;
        border-radius: 6px;
        background-color: #fff;
    }

    .card {
        background-color: #fff;
        border: 1px solid #e0e0e0;
        border-radius: 10px;
        padding: 16px;
        box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
    }

    .top-row,
    .middle-row,
    .bottom-row {
        display: flex;
        gap: 20px;
       /* margin-bottom: 20px;*/
    }

  .top-row {
    display: flex;
    gap: 20px;
    width: 100%;
        padding-top: 10px;
}

.top-left-column {
    flex: 0 0 60%; /* 65% for Inventory Monthly Basis */
    display: flex;
    flex-direction: column;
    gap: 20px;
        padding-bottom: 10px;
}

.top-center-column {
    flex: 0 0 20%; /* 20% for Current Month Top 5 Issued Parts */
    display: flex;
    flex-direction: column;
/*    gap: 20px;*/
}

.top-right-column {
    flex: 0 0 18%; /* 15% for Current Month Top 5 Customers */
    display: flex;
    flex-direction: column;
/*    gap: 20px;*/
}

/* Ensure cards and their contents adjust to the column widths */
/*.top-left-column .card,
.top-center-column .card,
.top-right-column .card {
    width: 100%;
}*/

/* Adjust table and canvas to fit within their columns */
/*.top-center-column .card canvas {
    width: 100% !important;*/ /* Override inline style */
    /*height: 400px;
}

.top-right-column .card table {
    width: 100%;
    font-size: 10px;*/ /* Reduce font size to fit content in 15% width */
    /*padding: 5px;*/ /* Reduce padding to avoid overflow */
/*}*/

/*.top-right-column .card th,
.top-right-column .card td {
    padding: 5px;
}
*/
/*.top-right-column .card {
    min-width: 480px;
}*/

/* Add this CSS */
#topIssuedPartsChart {
    /*width: 400px;*/   /* increase width */
    /*height: 400px;*/  /* increase height */
/*    max-width: none !important;
    max-height: none !important;*/
}

canvas#monthlyBasisChart {
    min-width: 100%;
 height: 289px !important;
}

canvas#monthlyDualChart {
    min-width: 100%;
    height: 230px !important
}
        canvas#issuedPartsChart {
                min-width: 100%;
       height: 284px !important;

        }

    .middle-row .card {
        flex: 1;
        text-align: center;
    }

    .middle-row .card p {
        font-size: 26px;
        font-weight: bold;
        margin: 0px 0 0;
        color:black;
    }

    .middle-row .card.expired p {
        color: red;
    }

/*    .bottom-row .left-column,
    .bottom-row .right-column {
        flex: 1;
        display: flex;
        flex-direction: column;
        gap: 10px;
    }*/
.bottom-row .left-column {
    flex: 0 0 60%; /* Left column takes 65% of the width */
    display: flex;
    flex-direction: column;
    gap: 10px;
}

.bottom-row .right-column {
    flex: 0 0 40%; /* Right column takes the remaining 35% */
    display: flex;
    flex-direction: column;
    gap: 10px;
}

    .legend {
    display: flex;
    gap: 15px;
/*    margin-bottom: 10px;*/
    font-size: 12px;
}
.legend input[type="radio"] {
    margin-right: 15px; /* Fallback for gap between radio buttons */
}
.legend label {
    margin-right: 15px; /* Adjust spacing between labels if needed */
}

/*    .legend span::before {
        content: "●";
        margin-right: 5px;
    }*/

    .expiring-soon::before { color: red; }
    .expiring-week::before { color: orange; }
    .valid::before { color: green; }

    table {
        width: 100%;
        border-collapse: collapse;
    /*    margin-top: 10px;*/
        font-size: 12px;
    }

    th, td {
        padding: 5px;
/*        border-bottom: 1px solid #ddd;*/
        text-align: left;
    }

    th {
        background-color: #f9f9f9;
    }

    .filter-buttons {
        display: flex;
        gap: 10px;
        margin-bottom: 10px;
    }

    .filter-buttons button {
        padding: 6px 12px;
        border: 1px solid #ccc;
        border-radius: 15px;
        background-color: white;
        cursor: pointer;
        font-size: 14px;
    }

    .filter-buttons button.active {
        background-color: #d4edda;
        border-color: #c3e6cb;
    }

    /* Expiry Status Colors */
    .red { color: red; font-weight: bold; }
    .orange { color: orange; font-weight: bold; }
    .green { color: green; font-weight: bold; }

    canvas {
        max-width: 100%;
        height: auto;
    }

    /* Tabs (Consumable, Chemicals, Spare) */
    .tabs {
        display: flex;
        gap: 10px;
/*        margin-bottom: 15px;*/
    }

    .tabs button {
        padding: 8px 20px;
        background-color: #f1f1f1;
        border: none;
        border-radius: 8px;
        cursor: pointer;
        font-weight: bold;
            width: 132px;
    }

    .tabs button.active {
        background-color: #ED764A;
        color: white;
    }
</style>


    <style>
    .card.small {
        display: flex;
        flex-direction: row;
        align-items: center;
        justify-content: space-between;
       padding: 12px;
    padding-top: 15px;
    padding-bottom: 15px;
        border-radius: 8px;
  /*      background: #f9f9f9;*/
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        /*margin-bottom: 15px;*/
    }

    .card.small.expired {
        background-color: #ffe6e6;
    }

    .card-icon {
        width: 40px;
        height: 40px;
        margin-right: 10px;
    }

    .card-content {
        flex-grow: 1;
        display: flex;
        flex-direction: column;
        justify-content: center;
    }

    .card-count {
        font-size: 20px;
        font-weight: bold;
    }


/**/
    .styled-dropdown {
        height: 30px;
        border-radius: 5px;
        border: 1px solid black;
        padding: 0 8px;
   /*     width:138px;*/
    }


</style>
    <style>
    .scrollable-grid {
      max-height: 150px;
        overflow-y: auto;
        padding-right: 3px;
    }
    .scrollable-grid-Currentmonth{
                max-height: 343px;
        overflow-y: auto;
        padding-right: 3px;
    }
    clickable-card {
    transition: background-color 0.3s ease; /* Smooth transition for background */

}

.card.small.clickable-card:hover {
    cursor: pointer; /* Pointer cursor on hover */
        color: #005580;
    text-decoration: underline;
}

.card.small.clickable-card:hover .card-content h4 {
    color: #005580; /* Text color change to #005580 */
    text-decoration: none; /* Remove default underline */
}

.card-content {
    position: relative; /* For positioning the underline */
    display: inline-block; /* Ensure the underline fits the content */
}

.card-content h4 {
    margin: 0; /* Remove default margin to avoid spacing issues */
    color:black;
}

/* Underline effect for clickable cards only */
.card.small.clickable-card .card-content:hover::after {
    content: ''; /* Pseudo-element for underline */
    position: absolute;
    bottom: -2px; /* Position below the h4 text */
    left: 0;
    width: 100%; /* Full width of the card-content */
    height: 2px; /* Thickness of the underline */
    /*background-color: #ADD8E6;*/ /* Light blue underline */
   transition: transform 0.3s ease; /* Smooth transition for underline */
}

/* Sliding animation for underline */
.card.small.clickable-card .card-content::after {
    transform: scaleX(0); /* Start with no width */
    transform-origin: bottom right;
}

.card.small.clickable-card .card-content:hover::after {
    transform: scaleX(1); /* Expand to full width */
    transform-origin: bottom left;
}
        .card:hover .card-icon {
            transform: scale(1.1);
            filter: brightness(1.2);
        }

.card:hover .card-icon
        {
            transform: scale(1.1);
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2)
        }
        form {
            margin: 0 0 0px !important;
        }
     label {
                display: inline !important;
            margin-bottom: 0px !important;
        }
/*         .custom-radio input[type="radio"] {
        accent-color: #ED764A;
    }*/
         /* Style for the inner circle of selected radio button */


</style>
    <style>
    .custom-radio input[type="radio"] {
        display: none; /* hide default radio */
    }

    .custom-radio label {
        position: relative;
        padding-left: 28px;
        margin-right: 20px;
        cursor: pointer;
        font-size: 14px;
     /*   color: #333;*/
    }

    /* Outer circle (stroke) */
    .custom-radio label:before {
        content: "";
        position: absolute;
        left: 0;
        top: 50%;
        transform: translateY(-53%);
        width: 17px;
        height: 15px;
        border: 2px solid #DFDFDF; /* stroke color */
        border-radius: 50%;
        background: #fff;
    }

    /* Inner filled circle when checked */
    .custom-radio input[type="radio"]:checked + label:after {
        content: "";
        position: absolute;
        left: 5px;
        top: 50%;
        transform: translateY(-50%);
        width: 10px;
        height: 10px;
        background: #ED764A; /* fill color */
        border-radius: 50%;
    }
  .Cims {
        border: none !important;
        border-collapse: collapse !important;
    }
/*    .Cims th {
        background: #D5EDFF !important;
        color: black !important;
        border: none !important;
    }
    .Cims td {
        border: none !important;
                box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2) !important;
        transform: translate(2px, 2px) !important;
    }*/
                .Cims th {
                position: sticky;
                top: 0;
                z-index: 2; /* Ensures the header stays above the content */
                 background: #D5EDFF !important;
                color: black;
                padding: 10px;
                border-radius: 6px;
                box-shadow: 2px 2px 30px 1px #2d3f5d0a;
                border: none !important;
                 font-size: 14px;
            }

            .Cims td {
                background-color: #ffffff;
/*                box-shadow: 2px 2px 30px 1px #2d3f5d0a;*/
   box-shadow: 12px 3px 30px 1px #dedede;
                border: none !important;
                 font-size: 13px;
            }
            .top-customers-table{
                        border: none !important;
        border-collapse: collapse !important;
            }
                            .top-customers-table th {
                position: sticky;
                top: 0;
                z-index: 2; /* Ensures the header stays above the content */
                 background: #D5EDFF !important;
                color: black;
                padding: 5px;
                border-radius: 6px;
                box-shadow: 2px 2px 30px 1px #2d3f5d0a;
                border: none !important;
                 font-size: 14px;
                 text-align:center;
            }

            .top-customers-table td {
                background-color: #ffffff;
/*                box-shadow: 2px 2px 30px 1px #2d3f5d0a;*/
   box-shadow: 12px 3px 30px 1px #dedede;
                border: none !important;
                 font-size: 13px;
                 text-align:center;
            }
/*    .Cims tbody {
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2) !important;
        transform: translate(2px, 2px) !important;
    }*/

</style>

<%--       <div class="top_nav">
      
        <div class="nav_menu">
            <div class="nav toggle">
                <a id="menu_toggle"><i class="fa fa-bars"></i></a>
            </div>
            <nav class="nav navbar-nav">
                <ul class=" navbar-right" style="text-align: center">
                    <span style="font-size: 20px; text-align: center; font-weight: 600;">DashBoard</span>
                    <li class="nav-item dropdown open" style="padding-left: 15px;">

                        <a href="javascript:;" class="user-profile " aria-haspopup="true" id="navbarDropdown" data-toggle="dropdown" aria-expanded="false">Welcome
                            <asp:Label ID="lbusername" runat="server" Text="" Style="color: #28a745"></asp:Label>
                           <img src="<%= ResolveUrl("~/Img/user.png") %>" alt="">
                        </a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>--%>
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
        <asp:HiddenField ID="hfSelectedYear" runat="server" />
<asp:HiddenField ID="hfSearchPart" runat="server" />

        <div class="dashboard-container">
            <!-- Header -->
            <div style="display: flex
;
    justify-content: end;padding-top:8px">
           
<%--<div class="tabs">
    <button type="button" class="active" onclick="navigateTo('SpareDashboard.aspx', event)">Spare</button>
    <button type="button" onclick="navigateTo('ConsumablesDashboard.aspx', event)">Consumables</button>
    <button type="button" onclick="navigateTo('ChemicalDashboard.aspx', event)">Chemicals</button>
    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />
    </div>
<div>
    <asp:RadioButtonList ID="rblDataMode" runat="server" 
        AutoPostBack="true" 
        OnSelectedIndexChanged="rblDataMode_SelectedIndexChanged" 
        RepeatDirection="Horizontal"
        CssClass="custom-radio">
        <asp:ListItem Text="Quantity" Value="Quantity" Selected="True" style="padding-right: 10px;" />
        <asp:ListItem Text="Value" Value="Value" />
    </asp:RadioButtonList>
</div>--%>
    <div>

           <asp:DropDownList ID="ddlYear" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" CssClass="styled-dropdown">
   </asp:DropDownList>

   <asp:TextBox ID="txtSearchPart" runat="server" AutoPostBack="true"
       OnTextChanged="txtSearchPart_TextChanged"
       CssClass="input" placeholder="Search Part No" style="height: 29px;border-radius: 5px;border-color: black;"/>
    </div>
</div>
            <div class="header">
               <%-- <div style="font-size:15px;font-weight:bold;">Inventory Monthly Basis</div>--%>
<div class="filter-bar">
<%--    <asp:DropDownList ID="ddlYear" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" CssClass="styled-dropdown">
        <asp:ListItem Text="2025" Value="2025" />
        <asp:ListItem Text="2024" Value="2024" />
        <asp:ListItem Text="2023" Value="2023" />
    </asp:DropDownList>--%>
 

<asp:HiddenField ID="hfSelectedMode" runat="server" Value="Quantity" />
</div>
<%--<asp:HiddenField ID="hfSelectedMode" runat="server" Value="Quantity" />
    <asp:HiddenField ID="HiddenField1" runat="server" />--%>

            </div>

            <!-- Top Row -->
         <div class="top-row">
    <!-- Inventory Monthly Basis (65%) -->

    <div class="top-left-column">
        <div class="card">
            <div style="font-size:15px;font-weight:bold;">Inventory Monthly Basis</div>
     <%--       <canvas id="monthlyBasisChart" height="120"></canvas>--%>
            <canvas id="monthlyBasisChart" height="300"></canvas>
        </div>
    </div>
    <!-- Current Month Top 5 Issued Parts (20%) -->
    <div class="top-center-column">
        <div class="card">
<%--             <div style="font-size:15px;font-weight:bold;    padding-bottom: 5px;">Current Month Top 5 Issued Parts</div>
            <canvas id="topIssuedPartsChart"></canvas>--%>
<div style="font-size:15px; font-weight:bold; padding-bottom:5px;">
    Current Month Top 5 Issued Parts
</div>
<canvas id="issuedPartsChart" width="500" height="400"></canvas>



        </div>
    </div>

    <!-- Current Month Top 5 Customers (15%) -->
   <div class="top-right-column">
    <div class="card">
        <div style="font-size:14px;font-weight:bold;">Current Month Top 5 Customers</div>
        <div style="min-height: 289px;max-height: 290px; overflow-y: auto;">
            <table class="top-customers-table">
                <thead>
                    <tr>
                        <th>S.No</th>
                        <th>Customers</th>
                        <th>Percentage %</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptTopCustomers" runat="server" OnItemDataBound="rptTopCustomers_ItemDataBound">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("SNo") %></td>
                                <td data-tooltip='<%# Eval("Customers") %>'>
                                    <%# Eval("TruncatedCustomers") %>
                                </td>
                                <td><%# Eval("Percentage") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</div>
</div>

            <!-- Middle and Bottom Rows -->
            <div class="bottom-row">
                <!-- Left Column -->
                <div class="left-column">
               
 <div class="middle-row" style="border: 1px solid #ccc; border-radius: 10px; box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1); padding: 9px; background-color: #fff; display: flex; flex-direction: column; gap: 10px;">
    
    <!-- Heading on top -->
    <p style="font-size: 15px; font-weight: bold; margin: 0;">Inventory Daily Basis</p>

    <!-- Card row below the title -->
    <div style="display: flex; gap: 10px;">
    <asp:LinkButton ID="LinkButton1" runat="server" CssClass="card small" OnClick="lnkInward_Click">
    <img src="img/Icon 1 - chemical.png" class="card-icon" />
    <div class="card-content">
        <h4>Inward</h4>
    </div>
    <p class="card-count"><asp:Literal ID="litInwardCount" runat="server" /></p>
        </asp:LinkButton>



<%--<div class="card small clickable-card">
    <img src="Images/Icon 2 - chemical.png" class="card-icon" />
    <div class="card-content">
        <h4>Issued</h4>
    </div>
    <p class="card-count"><asp:Literal ID="litIssuedCount" runat="server" /></p>
</div>--%>
                                    <asp:LinkButton ID="lnkInward" runat="server" CssClass="card small" OnClick="lnkissue_Click">
                               
                                <img src="img/Icon 2 - chemical.png" class="card-icon" />
                                <div class="card-content">
                                    <h4>Issued</h4>
                                </div>
                                <p class="card-count">
                                    <asp:Literal ID="litIssuedCount" runat="server" />
                                </p>
                            </asp:LinkButton>

<%--                       <div class="card small">
    <img src="Images/Icon 4 - Consumables.png" class="card-icon" />
    <div class="card-content">
        <h4>Return</h4>
    </div>
    <p class="card-count"><asp:Literal ID="litReturnCount" runat="server" /></p>
</div>--%>

                                            <asp:LinkButton ID="lnkReturn" runat="server" CssClass="card small" OnClick="lnkReturn_Click" Visible="false">
                               
                                <img src="img/Icon 4 - Consumables.png" class="card-icon" />
                                <div class="card-content">
                                    <h4>Return</h4>
                                </div>
                                <p class="card-count">
                                    <asp:Literal ID="litReturnCount" runat="server" />
                                </p>
                            </asp:LinkButton>
    </div>
</div>


<div class="card">
    <div style="font-size:15px;font-weight:bold;">Month-wise Tracking of Parts</div>
              <canvas id="monthlyDualChart" height="120"></canvas>
</div>



                </div>

                <!-- Right Column -->
                <div class="right-column">
                  <div class="card" id="cardDiv" runat="server">
    <div style="display: flex; padding-bottom: 10px;">
        <div style="font-size:15px; padding-top: 10px; font-weight:bold;">Current Month Stock Levels</div>
    </div>
    <div class="scrollable-grid-Currentmonth">
        <asp:GridView ID="gvConsumables" runat="server" AutoGenerateColumns="False" CssClass="Cims" OnRowDataBound="gvConsumables_RowDataBound">
            <Columns>
                <asp:BoundField DataField="PART_ID" HeaderText="Part No" />
                <asp:BoundField DataField="PART_NAME" HeaderText="Part Name" />
                <asp:BoundField DataField="QTY" HeaderText="Stock Quantity" />
   <%--             <asp:BoundField DataField="QTY_KG" HeaderText="Quantity (KG)" />--%>
            </Columns>
        </asp:GridView>
    </div>
    <!-- Hidden button for postback -->

</div>
</div>
                </div>
            </div>
        



<script>
    document.addEventListener("DOMContentLoaded", function () {
        if (!issuedPartsData || issuedPartsData.length === 0) return;

        const labels = issuedPartsData.map(item => item.PartName);
        const values = issuedPartsData.map(item => item.Quantity);
        const percentages = issuedPartsData.map(item => item.Percentage);

        const ctx = document.getElementById('issuedPartsChart').getContext('2d');
        new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: labels,
                datasets: [{
                    data: values,
                    backgroundColor: ['#046CC8', '#19C5C5', '#4EB5FF', '#8B8B8B', '#3AA7AE'],
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            usePointStyle: true,
                            pointStyle: 'circle',
                            boxWidth: 8,
                            boxHeight: 8
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function (context) {
                                const index = context.dataIndex;
                                const part = issuedPartsData[index];
                                return `${part.PartName}: ${part.Quantity} (${part.Percentage}%)`;
                            }
                        }
                    },
                    datalabels: {
                        color: '#000',
                        font: { weight: 'bold', size: 10 },
                        formatter: function (value, context) {
                            return `${percentages[context.dataIndex]}%`; // Show only percentage
                        }
                    }
                }
            },
            plugins: [ChartDataLabels] // Activate datalabels plugin
        });
    });
</script>


   <script>
       document.addEventListener("DOMContentLoaded", function () {
           if (typeof monthlyInventoryData === "undefined" || monthlyInventoryData.length === 0) {
               document.getElementById("monthlyBasisChart").getContext("2d").fillText("No Data Available", 10, 50);
               return;
           }

           const months = monthlyInventoryData.map(m => m.Month);
           const quantities = monthlyInventoryData.map(m => m.Quantity);

           const ctx = document.getElementById("monthlyBasisChart").getContext("2d");

           if (window.monthlyChart) window.monthlyChart.destroy();

           window.monthlyChart = new Chart(ctx, {
               type: 'bar',
               data: {
                   labels: months,
                   datasets: [{
                       label: 'Total Quantity',
                       data: quantities,
                       backgroundColor: '#4EB5FF',
                       borderWidth: 1,
                       borderRadius: 6,
                       borderSkipped: false
                   }]
               },
               options: {
                   responsive: true,
                   maintainAspectRatio: false,
                   plugins: {
                       legend: { position: 'top', align: 'end' },
                       datalabels: {
                           color: '#000',
                           anchor: 'center',
                           align: 'center',
                           rotation: -90,
                           font: { weight: 'bold', size: 13 },
                           formatter: value => value > 0 ? value : ''
                       }
                   },
                   scales: { y: { beginAtZero: true } }
               },
               plugins: [ChartDataLabels]
           });
       });
   </script>



<script>
    document.addEventListener("DOMContentLoaded", function () {
        const year = document.getElementById("<%= ddlYear.ClientID %>").value || new Date().getFullYear().toString();
        if (!monthlyDualData || monthlyDualData.length === 0) return;

        const allMonths = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
            "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

        const datasets = [
            {
                label: "Received Quantity",
                data: allMonths.map(month => {
                    let record = monthlyDualData.find(m => m.Month === month);
                    return record ? (record.ReceivedQuantity ?? record.receivedQuantity ?? 0) : 0;
                }),
                backgroundColor: '#4EB5FF',
                borderColor: '#4EB5FF',
                borderRadius: 6,
                borderSkipped: 'bottom'
            },
            {
                label: "Issued Quantity",
                data: allMonths.map(month => {
                    let record = monthlyDualData.find(m => m.Month === month);
                    return record ? (record.IssuedQuantity ?? record.issuedQuantity ?? 0) : 0;
                }),
                backgroundColor: '#046CC8',
                borderColor: '#046CC8',
                borderRadius: 6,
                borderSkipped: 'bottom'
            }
        ];

        const ctx = document.getElementById("monthlyDualChart").getContext("2d");

        new Chart(ctx, {
            type: 'bar',
            data: { labels: allMonths, datasets },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: true,
                        position: 'top',
                        align: 'end',
                        labels: {
                            usePointStyle: true, // Use point style for legend
                            pointStyle: 'circle' // Set legend markers to circles
                        }
                    },
                    datalabels: {
                        color: '#000', // text color inside bar
                        anchor: 'center',
                        align: 'center',
                        rotation: -90,
                        font: { weight: 'bold', size: 13 },
                        formatter: function (value, context) {
                            return value > 0 ? value : ''; // show only if > 0
                        }
                    }
                },
                scales: {
                    y: { beginAtZero: true }
                },
                onClick: function (event) {
                    const chart = window.monthlyChart;
                    const points = chart.getElementsAtEventForMode(event, 'index', { intersect: false }, true);
                    if (points.length > 0) {
                        const index = points[0].index;
                        const month = index + 1;   // bar index = month
                        const selectedYear = year; // ✅ this will now exist

                        window.location.href = `REPORTS/GOODS_RECEIPT_REPORT.aspx?year=${selectedYear}&month=${month}`;

                    }
                }
            },
            plugins: [ChartDataLabels]
        });

    });
</script>








    <script>
        Chart.register(ChartDataLabels);

        // Page navigation handler
       <%-- function navigateTo(page, event) {
            event.preventDefault();

            var _DEPTNAME = '<%= Session["sess_user_dept"] != null ? Session["sess_user_dept"].ToString().ToLower() : "" %>';
            var allowedPages = [];

            if (_DEPTNAME === 'admin') {
                window.location.href = page;
                return;
            } else if (_DEPTNAME === 'maintenance') {
                allowedPages = ['SpareDashboard.aspx', 'ConsumablesDashboard.aspx'];
            } else if (_DEPTNAME === 'purchase') {
                allowedPages = ['ChemicalDashboard.aspx', 'ConsumablesDashboard.aspx'];
            } else {
                // Unknown or invalid session
                document.getElementById('<%= lblError.ClientID %>').innerText = 'Session expired or invalid department.';
        document.getElementById('<%= lblError.ClientID %>').style.display = 'block';
                return;
            }

            if (allowedPages.includes(page)) {
                window.location.href = page;
            } else {
                document.getElementById('<%= lblError.ClientID %>').innerText = 'You don\'t have permission to access this page.';
        document.getElementById('<%= lblError.ClientID %>').style.display = 'block';
        setTimeout(function () {
            document.getElementById('<%= lblError.ClientID %>').style.display = 'none';
        }, 3000);
    }
}--%>

        // Disable unauthorized buttons for non-admin users
        document.addEventListener('DOMContentLoaded', function () {
            var _DEPTNAME = '<%= Session["sess_user_dept"] != null ? Session["sess_user_dept"].ToString().ToLower() : "" %>';
            var buttons = document.querySelectorAll('.tabs button');
            var allowedPages = [];

            if (_DEPTNAME === 'admin') {
                return; // Admin gets all access
            } else if (_DEPTNAME === 'maintenance') {
                allowedPages = ['SpareDashboard.aspx', 'ConsumablesDashboard.aspx'];
            } else if (_DEPTNAME === 'purchase') {
                allowedPages = ['ChemicalDashboard.aspx', 'ConsumablesDashboard.aspx'];
            }

            buttons.forEach(function (button) {
                var match = button.getAttribute('onclick')?.match(/'([^']+)'/);
                if (match && match[1]) {
                    var page = match[1];
                    if (!allowedPages.includes(page)) {
                        button.disabled = true;
                        button.style.cursor = 'not-allowed';
                        button.style.opacity = '0.5';
                    }
                }
            });
        });

        function wrapText(text, maxCharsPerLine) {
            const lines = [];
            let currentLine = '';

            text.split(' ').forEach(word => {
                if ((currentLine + word).length <= maxCharsPerLine) {
                    currentLine += word + ' ';
                } else {
                    lines.push(currentLine.trim());
                    currentLine = word + ' ';
                }
            });

            if (currentLine.trim()) {
                lines.push(currentLine.trim());
            }

            return lines.join('\n');
        }


        function loadIssuedPartsChart() {
            const year = document.getElementById("<%= hfSelectedYear.ClientID %>").value || new Date().getFullYear().toString();
            const searchTerm = document.getElementById("<%= hfSearchPart.ClientID %>").value || "";
            console.log("Loading Pie Chart - Year:", year, "SearchTerm:", searchTerm);
            const ctx = document.getElementById("topIssuedPartsChart");
            if (!ctx) {
                console.error("Pie Chart Canvas not found!");
                return;
            }
            $.ajax({
                type: "POST",
                url: "MOT_DASHBOARD.aspx/GetTopIssuedParts",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify({ year: parseInt(year), searchTerm: searchTerm }),
                success: function (response) {
                    console.log("Pie Chart Data:", response.d);
                    const data = response.d || [];
                    if (data.length === 0) {
                        console.warn("No data for Pie Chart, showing fallback");
                        ctx.getContext("2d").fillText("No Data Available", 10, 50);
                        return;
                    }
                    const labels = data.map(p => p.PartNo); // Use only PartNo for legend
                    const values = data.map(p => p.Quantity);
                    const percentages = data.map(p => p.Percentage);
                    const colors = ["#046CC8", "#19C5C5", "#4EB5FF", "#8B8B8B", "#3AA7AE"];

                    new Chart(ctx.getContext("2d"), {
                        type: "doughnut",
                        data: {
                            labels: labels,
                            datasets: [{
                                data: values,
                                backgroundColor: colors
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false,
                            layout: {
                                padding: 0
                            },
                            plugins: {
                                tooltip: {
                                    enabled: true,
                                    callbacks: {
                                        label: function (context) {
                                            const index = context.dataIndex;
                                            const part = data[index];
                                            return `${part.PartName}: ${part.Quantity} (${part.Percentage}%)`;
                                        }
                                    }
                                },
                                legend: {
                                    position: 'bottom',
                                    labels: {
                                        usePointStyle: true,
                                        font: { size: 10 },
                                        padding: 10,
                                        boxWidth: 8,
                                        boxHeight: 8,
                                        generateLabels: function (chart) {
                                            const dataset = chart.data.datasets[0];
                                            return chart.data.labels.map((label, i) => {
                                                return {
                                                    text: label, // Use PartNo only
                                                    fillStyle: dataset.backgroundColor[i],
                                                    strokeStyle: dataset.backgroundColor[i],
                                                    pointStyle: 'circle',
                                                    index: i
                                                };
                                            });
                                        }
                                    }
                                },
                                datalabels: {
                                    color: '#000',
                                    font: { weight: 'bold', size: 9 },
                                    formatter: (value, context) => `${percentages[context.dataIndex]}%`,
                                    anchor: 'center',
                                    align: 'end',
                                    rotation: 40,
                                    clamp: true,
                                    offset: -20
                                }
                            }
                        }
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Pie Chart AJAX Error:", error, xhr.responseText);
                    ctx.getContext("2d").fillText("Error Loading Data", 10, 50);
                }
            });
        }








        $(document).ready(function () {
            console.log("Document Ready - Initializing Charts");
            loadIssuedPartsChart();


<%--            $("#<%= ddlYear.ClientID %>, #<%= txtSearchPart.ClientID %>, #<%= rblDataMode.ClientID %>").on("change", function () {
        console.log("Dropdown, Search, or Mode changed, reloading charts");
        document.getElementById("<%= hfSelectedMode.ClientID %>").value = $("#<%= rblDataMode.ClientID %> input:checked").val();--%>
        document.getElementById("<%= hfSearchPart.ClientID %>").value = $("#<%= txtSearchPart.ClientID %>").val();
        loadIssuedPartsChart();

    });

    </script>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const chartCanvas = document.getElementById("topIssuedPartsChart");
            chartCanvas.addEventListener("mousemove", function (e) {
                const legendItems = document.querySelectorAll("#topIssuedPartsChart + div li");

                legendItems.forEach(item => {
                    const labelText = item.innerText.split('\n')[0]; // get clean label
                    const tooltipText = item.getAttribute("title");

                    item.setAttribute("title", tooltipText || labelText); // native browser tooltip
                });
            });
        });
    </script>

<script>
    function redirectToMaterialReceipt(type) {
        const year = document.getElementById("<%= hfSelectedYear.ClientID %>").value;
        const searchTerm = document.getElementById("<%= hfSearchPart.ClientID %>").value;
        const today = new Date().toISOString().split('T')[0]; // Current date in YYYY-MM-DD format (e.g., 2025-06-19)

        // Redirect to MaterialReceipt_Report.aspx with query parameters
        window.location.href = `MaterialReceipt_Report.aspx?year=${year}&type=${type}&fromDate=${today}&toDate=${today}&searchPart=${encodeURIComponent(searchTerm || '')}`;
    }
    function redirectToMaterialIssue(type) {
        const year = document.getElementById("<%= hfSelectedYear.ClientID %>").value || new Date().getFullYear();
    const month = new Date().getMonth() + 1; // Current month (1-12)
       const searchTerm = document.getElementById("<%= hfSearchPart.ClientID %>").value || "";
       window.location.href = `RptMatIssue.aspx?year=${year}&month=${month}&type=${type}&searchPart=${encodeURIComponent(searchTerm)}`;
   }
</script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const cells = document.querySelectorAll('.Cims td[data-tooltip]');
            cells.forEach(cell => {
                cell.addEventListener('mouseenter', function (e) {
                    const tooltip = document.createElement('div');
                    tooltip.className = 'custom-tooltip';
                    tooltip.innerText = cell.getAttribute('data-tooltip');
                    document.body.appendChild(tooltip);

                    const rect = cell.getBoundingClientRect();
                    tooltip.style.position = 'absolute';
                    tooltip.style.top = (rect.top - 30) + 'px'; // Above the cell
                    tooltip.style.left = (rect.left + rect.width / 2) + 'px';
                    tooltip.style.transform = 'translateX(-50%)';
                    tooltip.style.backgroundColor = '#333';
                    tooltip.style.color = '#fff';
                    tooltip.style.padding = '5px 10px';
                    tooltip.style.borderRadius = '4px';
                    tooltip.style.fontSize = '12px';
                    tooltip.style.zIndex = '1000';
                });

                cell.addEventListener('mouseleave', function () {
                    const tooltip = document.querySelector('.custom-tooltip');
                    if (tooltip) tooltip.remove();
                });
            });
        });

    </script>
       <script>
           document.addEventListener('DOMContentLoaded', function () {
               const cells = document.querySelectorAll('.top-customers-table td[data-tooltip]');
               cells.forEach(cell => {
                   cell.addEventListener('mouseenter', function (e) {
                       const tooltip = document.createElement('div');
                       tooltip.className = 'custom-tooltip';
                       tooltip.innerText = cell.getAttribute('data-tooltip');
                       document.body.appendChild(tooltip);
                       const rect = cell.getBoundingClientRect();
                       tooltip.style.position = 'absolute';
                       tooltip.style.top = (rect.top - 30) + 'px'; // Above the cell
                       tooltip.style.left = (rect.left + rect.width / 2) + 'px';
                       tooltip.style.transform = 'translateX(-50%)';
                       tooltip.style.backgroundColor = '#333';
                       tooltip.style.color = '#fff';
                       tooltip.style.padding = '5px 10px';
                       tooltip.style.borderRadius = '4px';
                       tooltip.style.fontSize = '12px';
                       tooltip.style.zIndex = '1000';
                   });
                   cell.addEventListener('mouseleave', function () {
                       const tooltip = document.querySelector('.custom-tooltip');
                       if (tooltip) tooltip.remove();
                   });
               });
           });
       </script>
         


</asp:Content>







