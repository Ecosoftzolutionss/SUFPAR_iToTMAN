<%@ Page Title="SUFPAR" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MOT_DASHBOARD.aspx.cs"
    Inherits="IERP.MOT_DASHBOARD" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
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

    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
<script src="https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels@2"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
<script src="https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels@2"></script>
    <style>
        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            background:#f4f6fb;
        }

        .dashboard-wrapper {
            padding: 15px 25px 25px 25px;
            margin-left: 60px;
        }
        
        /* ---------- TOP HEADER (Dashboard + filters) ---------- */
        .dash-header {
    display: grid;
    grid-template-columns: 1fr auto 1fr; /* left | center | right */
    align-items: center;
    padding: 14px 16px;
    background: #f8f9fa;
}

/* Dashboard title always TRUE CENTER */
.dash-title {
    grid-column: 2;
    justify-self: center;
    font-size: 25px;
    font-weight: 600;
    white-space: nowrap;
}

/* Filters always RIGHT */
.dash-filters {
    grid-column: 3;
    justify-self: end;
    display: flex;
    align-items: center;
    gap: 10px;
}

/* Responsive handling */
@media (max-width: 992px) {
    .dash-header {
        grid-template-columns: 1fr;
        row-gap: 8px;
        text-align: center;
    }

    .dash-title {
        grid-column: 1;
        justify-self: center;
    }

    .dash-filters {
        grid-column: 1;
        justify-self: center;
        flex-wrap: wrap;
    }
}


        .dash-ddl {
            height: 34px;
            padding: 2px 6px;
            border-radius: 4px;
            border: 1px solid #cccccc;
            font-size: 11px;
            background: #ffffff;
        }

        /* ---------- KPI CARDS (TOP ROW) ---------- */
        .kpi-row {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 15px;
            margin-bottom: 18px;
        }
        /*//*/

        .kpi-card {
            background:#152987;
            color:#fff;
            border-radius:12px;
            padding:10px 16px;
            display:flex;
            flex-direction:column;
            justify-content:space-between;
            box-shadow:0 6px 12px rgba(0,0,0,.18);
        }

        .kpi-title {
            font-size:12px;
            font-weight:600;
            opacity:.9;
        }

        .kpi-value {
            font-size:25px;
            font-weight:700;
            margin-top:4px;
        }

        .kpi-icon {
            font-size:20px;
            opacity:.9;
            align-self:flex-end;
        }

        /* ---------- INVENTORY DAILY BASIS STRIP ---------- */
        .inv-strip {
            background:#fff;
            border-radius:12px;
            box-shadow:0 3px 10px rgba(0,0,0,.08);
            padding:10px 16px;
            margin-bottom:18px;

            margin: 0 0 18px 0;
        }
        .inv-strip-header {
            font-size:14px;
            font-weight:600;
            margin-bottom:8px;
        }

        .inv-strip-body {
            display:flex;
            gap:12px;
        }

        .inv-card {
            flex:1;
            display:flex;
            align-items:center;
            justify-content:space-between;
            border-radius:10px;
            padding:20px 12px;
            background:#e8f0ff;
            cursor:pointer;
            transition:.2s;
            text-decoration:none;
            color:inherit;
            font-size: 33px;
        }
        .inv-card.issue {
            background:#ffe9e6;
        }

        .inv-card:hover {
            transform:translateY(-2px);
            box-shadow:0 4px 10px rgba(0,0,0,.15);
        }

        .inv-label {
            display:flex;
            align-items:center;
            gap:8px;
            font-weight:600;
        }
        .inv-label span.icon {
            font-size:18px;
        }
        .inv-value {
            font-size:20px;
            font-weight:700;
        }

        /* ---------- BOTTOM SECTION (CHART + GRID) ---------- */
        .bottom-row {
            display:grid;
            grid-template-columns: 65% 35%;
            gap:10px;
            height:70vh !important;
        }

        .card-box {
            background:#fff;
            border-radius:12px;
            box-shadow:0 3px 10px rgba(0,0,0,.08);
            padding:12px 16px;
        }
       /* .card-box1 {
            background:#fff;
            border-radius:12px;
            box-shadow:0 3px 10px rgba(0,0,0,.08);
            padding:12px 16px;
            margin-top:-120px;
        }*/
        .card-title {
            font-size:14px;
            font-weight:600;
            margin-bottom:8px;
        }

        canvas {
            width:100% !important;
    /*        height:358px !important;*/
        height: 64vh !important;
        }

        /* ---------- PURCHASE GRID ---------- */
        .purchase-grid {
            width:100%;
            border-collapse:collapse;
            font-size:12px;
        }
        .purchase-grid th {
            background:#152987;
            color:#fff;
            padding:6px;
            text-align:left;
            font-weight:600;
        }
        .purchase-grid td {
            padding:5px 6px;
            border-bottom:1px solid #edf0f5;
        }
        .purchase-grid tr:nth-child(even) td {
            background:#fafbff;
        }

        .scroll-table {
            max-height:420px;
            overflow-y:auto;
        }

        /* ================== FINAL PURCHASE DETAILS FIX ================== */

/* Card */
.card-box1 {
    background: #ffffff;
    border-radius: 12px;
    box-shadow: 0 6px 18px rgba(0,0,0,.15);
    padding: 0;
    overflow: hidden;
    margin-top:-120px;
}

/* Title bar */
.card-box1 .card-title {
    background: #152987;
    color: #ffffff;
    padding: 12px 16px;        /* ⬅ taller header */
    font-size: 14px;
    font-weight: 600;
    margin: 0;
}

/* Scroll container */
.card-box1 .scroll-table {
    max-height: 380px;
    overflow-y: auto;
}

/* Table */
.card-box1 table {
    width: 100%;
    border-collapse: collapse;
    table-layout: fixed;      /* ⬅ IMPORTANT */
    font-size: 12px;
}

/* Header */
.card-box1 table th {
    background: #152987;
    color: #ffffff;
    padding: 8px 10px;        /* ⬅ FIX header height */
    font-weight: 600;
    text-align: left;
    position: sticky;
    top: 0;
    z-index: 2;
    white-space: nowrap;
}

/* Body cells */
.card-box1 table td {
    padding: 8px 10px;        /* ⬅ FIX row height */
    border-bottom: 1px solid #e3e6f0;
    white-space: nowrap;
    vertical-align: middle;
}

/* Zebra rows */
.card-box1 table tr:nth-child(even) td {
    background: #f8faff;
}

/* Hover */
.card-box1 table tr:hover td {
    background: #eef2ff;
}

/* Remove bootstrap borders completely */
.card-box1 .table-bordered,
.card-box1 .table-bordered th,
.card-box1 .table-bordered td {
    border: none !important;
}

/* Column width balance (VERY IMPORTANT) */
.card-box1 table th:nth-child(1),
.card-box1 table td:nth-child(1) { width: 20%; }

.card-box1 table th:nth-child(2),
.card-box1 table td:nth-child(2) { width: 20%; }

.card-box1 table th:nth-child(3),
.card-box1 table td:nth-child(3) { width: 20%; }

.card-box1 table th:nth-child(4),
.card-box1 table td:nth-child(4) { width: 20%; }

.card-box1 table th:nth-child(5),
.card-box1 table td:nth-child(5) { width: 20%; }

/* Scrollbar */
.card-box1 .scroll-table::-webkit-scrollbar {
    width: 6px;
}
.card-box1 .scroll-table::-webkit-scrollbar-thumb {
    background: #c5c9e8;
    border-radius: 10px;
}


        /* Responsive */
        @media (max-width: 1100px) {
            .kpi-row { grid-template-columns: repeat(3,1fr); }
            .bottom-row{ grid-template-columns:1fr; }
        }
        @media (max-width: 768px) {
            .kpi-row { grid-template-columns: repeat(2,1fr); }
        }
    </style>

    <div class="dashboard-wrapper">

        <!-- ---------- HEADER (Dashboard + filters) ---------- -->
        <div class="dash-header">
            <div class="dash-title">Dashboard</div>

            <div class="dash-filters">
               

                <asp:DropDownList ID="ddlPartNo" runat="server" CssClass="dash-ddl" AppendDataBoundItems="true"
                    AutoPostBack="true" OnSelectedIndexChanged="ddlPartNo_SelectedIndexChanged" Visible="false">
          
                </asp:DropDownList>

                <asp:DropDownList ID="ddlPeriod" runat="server" CssClass="dash-ddl"
                    AutoPostBack="true" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged">
                    <asp:ListItem Text="Day / Month / 2025" Value="DMY" />
                    <asp:ListItem Text="This Month" Value="M" />
                    <asp:ListItem Text="This Year" Value="Y" />
                </asp:DropDownList>

                <!-- Put this inside .dash-filters next to dropdowns radio  -->
                <div style="display:flex;align-items:center;gap:8px;">
                    
                    <asp:RadioButton ID="rdoPurchaseQty" runat="server" GroupName="PurchaseMetric"
                        Text="Quantity" AutoPostBack="true" OnCheckedChanged="PurchaseMetric_Changed" CssClass="dash-ddl" />
                    <asp:RadioButton ID="rdoPurchaseValue" runat="server" GroupName="PurchaseMetric"
                        Text="Value" AutoPostBack="true" OnCheckedChanged="PurchaseMetric_Changed" CssClass="dash-ddl" />
                </div>



            </div>
        </div>

        <!-- ---------- TOP KPI ROW ---------- -->
        <div class="kpi-row">
            <div class="kpi-card">
                <div class="kpi-title">Total Sales</div>
                <div class="kpi-value">
                    <asp:Label ID="lblTotalSales" runat="server" />
                </div>
                <div class="kpi-icon"><i class="fa fa-chart-line"></i></div>
            </div>

            <div class="kpi-card">
                <div class="kpi-title">Total Purchase</div>
                <div class="kpi-value">
                    <asp:Label ID="lblTotalPurchase" runat="server" />
                </div>
                <div class="kpi-icon"><i class="fa fa-shopping-cart"></i></div>
            </div>

            <div class="kpi-card">
                <div class="kpi-title">Total Stock</div>
                <div class="kpi-value">
                    <asp:Label ID="lblTotalStock" runat="server" />
                </div>
                <div class="kpi-icon"><i class="fa fa-boxes"></i></div>
            </div>
        </div>

        <!-- ---------- INVENTORY DAILY BASIS dstart---------- -->
        
        <div class="inv-strip" style="display:none">
        <div class="inv-strip-header">Inventory Daily Basis</div>
        <div class="inv-strip-body">

            <asp:LinkButton ID="lnkInward" runat="server" CssClass="inv-card" OnClick="lnkInward_Click">
                <div class="inv-label">
                    <span class="icon">➜</span>
                    <span>Inward</span>
                </div>
                <div class="inv-value">
                    <asp:Literal ID="litInwardCount" runat="server" />
                </div>
            </asp:LinkButton>

            <asp:LinkButton ID="lnkIssued" runat="server" CssClass="inv-card issue" OnClick="lnkIssued_Click">
                <div class="inv-label">
                    <span class="icon">✔</span>
                    <span>Issued</span>
                </div>
                <div class="inv-value">
                    <asp:Literal ID="litIssuedCount" runat="server" />
                </div>
            </asp:LinkButton>

        </div>
    </div>


        <%--//done--%>

        <!-- ---------- BOTTOM ROW: CHART + GRID  ---------- -->
        <div class="bottom-row">

            <!-- Left: Customer-wise Sales Chart -->
            <div class="card-box">
                <div class="card-title">Customer - wise Sales</div>
                <canvas id="customerSalesChart"></canvas>
            </div>

            <!-- Right: Purchase Details -->
<div class="card-box">
<canvas id="deptProductionChart" style="height:380px;"></canvas>
</div>


        </div>

    </div>

    <!-- Chart.js – same as you already had done-->
<script type="text/javascript">

    Chart.register(ChartDataLabels);

    // ============================================================
    // 🔥 GLOBAL INDIAN FORMATTER (SHARED BY BOTH CHARTS)
    // ============================================================
    //function formatIndian(value, metric) {
    //    if (!value || value <= 0) return '';
    //    let formatted;
    //    if (value >= 10000000) {
    //        const v = value / 10000000;
    //        formatted = (v % 1 === 0 ? v : v.toFixed(1)) + ' Cr';
    //    } else if (value >= 100000) {
    //        const v = value / 100000;
    //        formatted = (v % 1 === 0 ? v : v.toFixed(1)) + ' L';
    //    } else if (value >= 1000) {
    //        const v = value / 1000;
    //        formatted = (v % 1 === 0 ? v : v.toFixed(1)) + ' K';
    //    } else {
    //        formatted = Number(value).toLocaleString('en-IN');
    //    }
    //    return metric === 'Value' ? '₹' + formatted : formatted;
    //}
    function formatIndian(value, metric) {

        value = Number(value || 0);

        if (value <= 0)
            return '';

        let formatted = '';

        // CRORE
        if (value >= 10000000) {

            formatted = (value / 10000000).toFixed(2) + ' Cr';
        }

        // LAKH
        else if (value >= 100000) {

            formatted = (value / 100000).toFixed(2) + ' L';
        }

        // THOUSAND
        else if (value >= 1000) {

            formatted = (value / 1000).toFixed(2) + ' K';
        }

        // NORMAL VALUES
        else {

            formatted = value.toLocaleString('en-IN', {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });
        }

        return metric === 'Value'
            ? '₹' + formatted
            : formatted;
    }
    // ============================================================
    // 📊 CHART 1 — customerSalesChart
    // ============================================================
    document.addEventListener("DOMContentLoaded", function () {

        if (!window.customerChartData) return;

        const canvas = document.getElementById("customerSalesChart");
        const ctx = canvas.getContext("2d");

        const metric = window.customerChartData.metric || 'Qty';
        const datasetLabel = metric === 'Value' ? 'Sales (Value)' : 'Sales (Qty)';
        const values = window.customerChartData.values;
        const fullLabels = window.customerChartData.labels;

        const formatter = function (value) {
            return formatIndian(value, metric);
        };

        const chart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: fullLabels,
                datasets: [{
                    label: datasetLabel,
                    data: values,
                    backgroundColor: '#4EB5FF',
                    borderRadius: 6,
                    borderSkipped: false,
                    categoryPercentage: 0.6,
                    barPercentage: 1.5
                }]
            },
            options: {
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: { display: false },

                    datalabels: {
                        clamp: true,
                        color: '#000',
                        font: { weight: 'bold', size: 14 },
                        formatter: formatter,
                        anchor: 'start',   // 🔥 changed
                        align: 'end',      // 🔥 changed — anni labels bottom lo same height
                        rotation: 270,
                        display: function (context) {
                            return context.dataset.data[context.dataIndex] > 0;
                        }
                    },

                    tooltip: {
                        enabled: true,
                        mode: 'index',
                        intersect: false,
                        callbacks: {
                            // 🔥 Full label on hover
                            title: function (context) {
                                return fullLabels[context[0].dataIndex];
                            },
                            label: function (context) {
                                return datasetLabel + ': ' + formatter(context.parsed.y);
                            }
                        }
                    }
                },

                scales: {
                    x: {
                        ticks: {
                            autoSkip: false,
                            // 🔥 3 chars only on X-axis
                            callback: function (value) {
                                const label = fullLabels[value] || '';
                                return label.length > 3
                                    ? label.substring(0, 3)
                                    : label;
                            }
                        }
                    },
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: function (value) {
                                return formatter(value);
                            }
                        }
                    }
                }
            }
        });

        // 🔥 MANUAL HOVER FIX
        canvas.addEventListener("mousemove", function (evt) {
            const rect = canvas.getBoundingClientRect();
            const x = evt.clientX - rect.left;
            const xScale = chart.scales.x;
            let index = null;

            xScale.ticks.forEach((tick, i) => {
                const pos = xScale.getPixelForTick(i);
                if (Math.abs(x - pos) < 40) {
                    index = i;
                }
            });

            if (index !== null) {
                chart.setActiveElements([{ datasetIndex: 0, index: index }]);
                chart.tooltip.setActiveElements(
                    [{ datasetIndex: 0, index: index }],
                    { x: xScale.getPixelForTick(index), y: 0 }
                );
                chart.update();
            }
        });

        canvas.addEventListener("mouseleave", function () {
            chart.setActiveElements([]);
            chart.tooltip.setActiveElements([], {});
            chart.update();
        });

    });
</script>


<script type="text/javascript">

    Chart.register(ChartDataLabels);

    document.addEventListener("DOMContentLoaded", function () {

        window.deptChartData = window.deptChartData || {
            metric: 'Value',
            labels: ['CUTTING', 'STITCHING', 'STORE', 'FINISHED GOODS'],
            values: [150000, 85000, 45000, 2500000]
        };

        if (!window.deptChartData) return;

        const canvas = document.getElementById("deptProductionChart");
        const ctx = canvas.getContext("2d");

        const metric = window.deptChartData.metric || 'Qty';

        // ✅ CUSTOM ORDER
        const desiredOrder = [
            'CUTTING',
            'STITCHING',
            'STORE',
            'FINISHED GOODS'
        ];

        // ✅ COMBINE LABELS + VALUES
        const combined = window.deptChartData.labels.map((label, index) => ({
            label: label,
            value: window.deptChartData.values[index]
        }));

        // ✅ SORT BASED ON REQUIRED ORDER
        combined.sort(function (a, b) {

            const aIndex = desiredOrder.findIndex(x =>
                x.toUpperCase().trim() === a.label.toUpperCase().trim()
            );

            const bIndex = desiredOrder.findIndex(x =>
                x.toUpperCase().trim() === b.label.toUpperCase().trim()
            );

            return aIndex - bIndex;
        });

        // ✅ FINAL SORTED ARRAYS
        const fullLabels = combined.map(x => x.label);
        const values = combined.map(x => x.value);

        const labelMap = {
            'FINISHED GOODS': 'FG',
            'CUTTING': 'CUT',
            'STITCHING': 'STI',
            'STORE': 'STO'
        };

        const datasetLabel =
            metric === 'Value'
                ? 'Stock / WIP Value (₹)'
                : 'Stock / WIP Quantity';

        const formatter = function (value) {
            return formatIndian(value, metric);
        };

        if (window.deptProductionChartInstance) {
            window.deptProductionChartInstance.destroy();
        }

        window.deptProductionChartInstance = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: fullLabels,
                datasets: [{
                    label: datasetLabel,
                    data: values,
                    backgroundColor: '#4EB5FF',
                    hoverBackgroundColor: '#1a8cdf',
                    borderRadius: 8,
                    categoryPercentage: 0.6,
                    barPercentage: 0.6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,

                interaction: {
                    mode: 'index',
                    intersect: false
                },

                onHover: function (event, activeElements) {
                    canvas.style.cursor =
                        activeElements.length > 0
                            ? 'pointer'
                            : 'default';
                },

                plugins: {

                    legend: {
                        display: false
                    },

                    datalabels: {
                        clamp: true,
                        color: '#000',
                        font: {
                            weight: 'bold',
                            size: 14
                        },

                        formatter: function (value) {
                            return formatter(value);
                        },

                        anchor: 'start',
                        align: 'end',
                        rotation: 270,
                        offset: 6,

                        display: function (context) {
                            return context.dataset.data[context.dataIndex] > 0;
                        }
                    },

                    tooltip: {
                        enabled: true,
                        intersect: false,
                        mode: 'index',

                        callbacks: {

                            title: function (context) {
                                return fullLabels[context[0].dataIndex];
                            },

                            label: function (context) {
                                return datasetLabel + ': ' +
                                    formatter(context.parsed.y);
                            }
                        }
                    }
                },

                scales: {

                    x: {
                        ticks: {

                            autoSkip: false,

                            font: {
                                size: 13,
                                weight: 'bold'
                            },

                            callback: function (value) {

                                const label = fullLabels[value] || '';

                                return labelMap[label]
                                    || label.substring(0, 3);
                            }
                        }
                    },

                    y: {

                        beginAtZero: true,

                        ticks: {

                            callback: function (value) {
                                return formatter(value);
                            },

                            font: {
                                size: 13
                            }
                        }
                    }
                }
            }
        });

        canvas.addEventListener("mouseleave", function () {
            canvas.style.cursor = 'default';
        });

    });

</script>


    
                <script>
                    $("#<%= ddlPartNo.ClientID %>").select2({
                        /*placeholder: "Select a company name/id Type",*/
                        /*allowClear: true*/
                    });
                </script>

<%-- start--%>
</asp:Content>
