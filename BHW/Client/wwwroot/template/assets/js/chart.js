
"use strict";

//Pie Chart Data
/* Pie Chart*/
var datapie = {
    labels: ['High Risk', 'Medium Risk', 'Low Risk', 'Accurate'],
    datasets: [{
        data: [20, 20, 30, 5, 25],
        backgroundColor: ['#f5334f', '#04cad0', '#1170e4','#09ad95']
    }]
};
var optionpie = {
    maintainAspectRatio: false,
    responsive: true,
    legend: {
        display: false,
    },
    animation: {
        animateScale: true,
        animateRotate: true
    }
};
function loadChartLine() {
   
    /*LIne-Chart */
    var ctx = document.getElementById("chartLine").getContext('2d');
    var myChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: ["Sun", "Mon", "Tus", "Wed", "Thu", "Fri", "Sat"],
            datasets: [{
                label: 'Profits',
                data: [100, 420, 210, 420, 210, 320, 350],
                borderWidth: 2,
                backgroundColor: 'transparent',
                borderColor: '#564ec1',
                borderWidth: 3,
                lineTension: 0.3,
                pointBackgroundColor: '#ffffff',
                pointRadius: 2
            }, {
                label: 'Expenses',
                data: [450, 200, 350, 250, 480, 200, 400],
                borderWidth: 2,
                backgroundColor: 'transparent',
                borderColor: '#04cad0',
                borderWidth: 3,
                lineTension: 0.3,
                pointBackgroundColor: '#ffffff',
                pointRadius: 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,

            scales: {
                x: {
                    ticks: {
                        color: "#9ba6b5",
                    },
                    display: true,
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                },
                y: {
                    ticks: {
                        color: "#9ba6b5",
                    },
                    display: true,
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                    scaleLabel: {
                        display: false,
                        labelString: 'Thousands',
                        fontColor: 'rgba(119, 119, 142, 0.2)'
                    }
                }
            },
            legend: {
                labels: {
                    fontColor: "#9ba6b5"
                },
            },
        }
    });

    /* Doughbut Chart*/
    var ctx6 = document.getElementById('chartPie');
    var myPieChart6 = new Chart(ctx6, {
        type: 'doughnut',
        data: datapie,
        options: optionpie
    });
}
/* Chartjs (#users) closed */

/* Apex chart */
var options = {
    chart: {
        height: 290,
        type: 'line',
        toolbar: {
            show: false
        }
    },
    series: [{
        name: 'Users',
        type: 'column',
        data: [148, 268, 157, 248, 179, 284, 185, 289, 158, 102, 325, 78]
    }, {
        name: 'Sessions',
        type: 'line',
        data: [245, 340, 270, 380, 310, 260, 360, 240, 320, 240, 220, 280]
    }, {
        name: 'Pageviews',
        type: 'line',
        data: [190, 240, 340, 260, 390, 280, 340, 270, 380, 340, 350, 420]
    }],
    stroke: {
        width: [0, 3, 2],
        curve: ['', 'smooth', 'straight']
    },
    grid: {
        show: true,
        borderColor: "rgba(119, 119, 142, 0.1)",
    },
    legend: {
        show: true,
        position: 'top',
        horizontalAlign: 'right',
        fontSize: '11px',
        fontWeight: 600,
        labels: {
            colors: '#74767c',
        },
        markers: {
            width: 8,
            height: 8,
            strokeWidth: 0,
            radius: 12,
            offsetX: 0,
            offsetY: 0
        },
    },
    plotOptions: {
        bar: {
            columnWidth: "26%",
            borderRadius: 2,
        },
    },
    title: {
        text: undefined
    },
    xaxis: {
        categories: ['01 Jan 2001', '02 Jan 2001', '03 Jan 2001', '04 Jan 2001', '05 Jan 2001', '06 Jan 2001', '07 Jan 2001', '08 Jan 2001', '09 Jan 2001', '10 Jan 2001', '11 Jan 2001', '12 Jan 2001'],
        type: 'datetime',
        axisBorder: {
            show: true,
            color: 'rgba(119, 119, 142, 0.05)',
            offsetX: 0,
            offsetY: 0,
        },
        axisTicks: {
            show: true,
            borderType: 'solid',
            color: 'rgba(119, 119, 142, 0.05)',
            width: 6,
            offsetX: 0,
            offsetY: 0
        },
    },
    yaxis: [{
        title: {
            text: 'Users/Sessions',
        },
    }],
    colors: ['#564ec1', '#04cad0', '#f7b731'],
}

function loadAnalyticsChart() {
   
    var chart2 = new ApexCharts(document.querySelector("#analytic"), options);
    chart2.render();
}
function analyticsChart() {
    
    chart2.updateOptions({ colors: ["rgb(" + myVarVal + ")", "#f7b731", "#04cad0"] });
}
/* Apex chart closed */
/* phishing Report Chart Analytics */
var options = {
    series: [{
        name: 'Broken',
        data: [51, 44, 55, 42, 58, 50, 62, 44, 55, 42, 58, 51],
    }, {
        name: 'NO Reasons',
        data: [56, 58, 38, 50, 64, 45, 55, 58, 38, 50, 64, 56]
    }],
    chart: {
        height: 340,
        type: 'line',
        toolbar: {
            show: false,
        },
        zoom: {
            enabled: false
        },
        dropShadow: {
            enabled: true,
            enabledOnSeries: undefined,
            top: 5,
            left: 0,
            blur: 3,
            color: '#000',
            opacity: 0.15
        },
    },
    dataLabels: {
        enabled: false
    },
    grid: {
        borderColor: 'rgba(119, 119, 142, 0.08)',
    },
    stroke: {
        width: [2, 2],
        curve: 'smooth'
    },
    colors: ["rgb(" + myVarVal + ")", "#04cad0"],
    title: {
        // text: 'Performance Statistics',
        align: 'left',
        style: {
            fontSize: '13px',
            fontWeight: 'bold',
            color: '#8c9097'
        },
    },
    legend: {
        show: true,
        position: 'top',
        horizontalAlign: 'right',
        fontWeight: 600,
        fontSize: '11px',
        tooltipHoverFormatter: function (val, opts) {
            return val + ' - ' + opts.w.globals.series[opts.seriesIndex][opts.dataPointIndex] + ''
        },
        labels: {
            colors: '#74767c',
        },
        markers: {
            width: 10,
            height: 10,
            strokeWidth: 0,
            radius: 12,
            offsetX: 0,
            offsetY: 1
        },
    },
    markers: {
        discrete: [{
            seriesIndex: 0,
            dataPointIndex: 4,
            fillColor: '#fff',
            strokeColor: "rgb(" + myVarVal + ")",
            size: 3,
            shape: "circle"
        }, {
            seriesIndex: 1,
            dataPointIndex: 6,
            fillColor: '#fff',
            strokeColor: '#27a5fe',
            size: 3,
            shape: "circle"
        }],
        hover: {
            sizeOffset: 6
        }
    },
    xaxis: {
        categories: ['01 Jan', '02 Jan', '03 Jan', '04 Jan', '05 Jan', '06 Jan', '07 Jan', '08 Jan', '09 Jan',
            '10 Jan', '11 Jan', '12 Jan'
        ],
        axisBorder: {
            show: true,
            color: 'rgba(119, 119, 142, 0.05)',
        },
        axisTicks: {
            show: true,
            color: 'rgba(119, 119, 142, 0.05)',
        },
        labels: {
            show: true,
            rotate: -90,
            style: {
                colors: "#8c9097",
                fontSize: '11px',
                fontWeight: 600,
                cssClass: 'apexcharts-xaxis-label',
            },
        }
    },
    yaxis: {
        labels: {
            show: true,
            style: {
                colors: "#8c9097",
                fontSize: '11px',
                fontWeight: 600,
                cssClass: 'apexcharts-xaxis-label',
            },
        }
    },
    tooltip: {
        y: [
            {
                title: {
                    formatter: function (val) {
                        return val + " (mins)"
                    }
                }
            },
            {
                title: {
                    formatter: function (val) {
                        return val + " per session"
                    }
                }
            },
            {
                title: {
                    formatter: function (val) {
                        return val;
                    }
                }
            }
        ]
    }
};
function loadPhishingReportChart() {
    document.querySelector("#phishingReportChart").innerHTML = "";
    var chart = new ApexCharts(document.querySelector("#phishingReportChart"), options);
    chart.render();
}
function loadUserRiskFactorChart() {
    var ctx = document.getElementById("userRiskFactorId");
    var myChart = new Chart(ctx, {
        type: 'radar',
        data: {
            labels: [

                 "Training", "Booster", "Exposure", "Job Function","Behaviour"

            ],
            datasets: [{

                label: "Data1",
                data: [65, 59, 66, 45, 56, 55, 40],
                borderColor: "rgba(86, 78, 193, .8)",
                borderWidth: "1",
                backgroundColor: "rgba(86, 78, 193, .4)"
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            legend: {
                display: false
            },
            scale: {
                angleLines: { color: '#9ba6b5' },
                grid: {
                    display: true,
                    color: 'rgba(119, 119, 142, 0.08)',
                    drawBorder: false,
                },
                ticks: {
                    beginAtZero: true,
                    color: 'rgba(119, 119, 142, 0.2)'
                },
                pointLabels: {
                    color: '#9ba6b5',
                },
            },

        }
    });
}