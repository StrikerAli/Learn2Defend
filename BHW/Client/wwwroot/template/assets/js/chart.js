
"use strict";

//Pie Chart Data
/* Pie Chart*/
var datapie = {
    labels: ['Chrome', 'Edge', 'Safari', 'Firefox'],
    datasets: [{
        data: [20, 30, 5, 25],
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
function loadDashBoardChartLine(dates, list) {
    /*LIne-Chart */
    var ctx = document.getElementById("chartLine").getContext('2d');
    var myChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: dates,
            datasets: [{
                label: 'Risk Score %',
                data: list,
                borderWidth: 2,
                backgroundColor: 'transparent',
                borderColor: '#564ec1',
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
        name: 'Training Risk',
        type: 'column',
        data: [48, 68, 57, 48, 79, 84]
    }, {
        name: 'Employee',
        type: 'line',
        data: [45, 40, 70, 80, 10, 60]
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
        categories: ['Jul-23', 'Aug-23', 'Sep-23', 'Oct-23', 'Nov-23', 'Dec-23'],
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
            text: 'Training Risk %/ Employees %',
        },
    }],
    colors: ['#564ec1', '#04cad0', '#f7b731'],
}

function loadTrainingAnalyticsChart(dataObj) {

    /* Area Chart*/
    var ctx = document.getElementById("analyticTraining");
    var myChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: dataObj.Dates,
            datasets: [{
                label: "Overall Training Progeress",
                borderColor: "#564ec1",
                borderWidth: "3",
                lineTension: 0.3,
                backgroundColor: "rgba(108, 95, 252, .1)",
                fill: true,
                data: dataObj.Data
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            tooltips: {
                mode: 'index',
                intersect: false
            },
            hover: {
                mode: 'nearest',
                intersect: true
            },
            scales: {
                x: {
                    ticks: {
                        color: "#9ba6b5",
                    },
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                },
                yAxes: {
                    ticks: {
                        beginAtZero: true,
                        color: "#9ba6b5",
                    },
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                }
            },
            legend: {
                labels: {
                    color: "#9ba6b5"
                },
            },
        }
    });
}
function loadAssessmentChart() {

    var ctx = document.getElementById("analyticAssessment");
    var myChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ["Incident Reporting", "Mobile Devices", "Internet Use", "Social Media", "Email Security", "Passwords and Authentication", "Human Firewall"],
            datasets: [{
                label: "RAA(Risk-Awareness Assessment) %",
                data: [65, 59, 80, 81, 56, 55, 40],
                borderColor: "#564ec1",
                borderWidth: "0",
                backgroundColor: "#564ec1"
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                x: {
                    barPercentage: 0.4,
                    barValueSpacing: 0,
                    barDatasetSpacing: 0,
                    barRadius: 0,
                    ticks: {
                        color: "#9ba6b5",
                    },
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                },
                y: {
                    ticks: {
                        beginAtZero: true,
                        color: "#9ba6b5",
                    },
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                }
            },
            legend: {
                labels: {
                    color: "#9ba6b5"
                },
            },
        }
    });
}
function analyticsChart() {
    
    chart2.updateOptions({ colors: ["rgb(#564EC1)", "#f7b731", "#04cad0"] });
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
    colors: ["rgb(#564EC1)", "#04cad0"],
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
            strokeColor: "rgb(#564EC1)",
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
    /*LIne-Chart */
    var ctx = document.getElementById("phishingReportChart").getContext('2d');
    var myChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: ["","01-14-2024", "01-15-2024", "01-16-2024", "01-17-2024", "01-18-2024"],
            datasets: [{
                label: 'Phishing-prone % OverTime',
                data: [0,50, 20, 35, 25, 48,100],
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
}
function loadPhishingCampaignDetailChart() {
    /*LIne-Chart */
    var ctx = document.getElementById("phishingCampaignDetailChart").getContext('2d');
    var myChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: ["", "01-14-2024", "01-15-2024", "01-16-2024", "01-17-2024", "01-18-2024"],
            datasets: [{
                label: 'Failures Overview',
                data: [0, 50, 20, 35, 25, 48, 100],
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
/*Dashboard Assessment Charts */
function loadDashboardAssessmentLineChart() {
    // linegraph1
    var options = {
        chart: {
            type: 'line',
            height: 30,
            width: 100,
            sparkline: {
                enabled: true
            },
            dropShadow: {
                enabled: false,
                blur: 3,
                opacity: 0.2,
            }
        },
        stroke: {
            show: true,
            curve: 'smooth',
            lineCap: 'butt',
            colors: undefined,
            width: 2,
            dashArray: 0,
        },
        fill: {
            gradient: {
                enabled: false
            }
        },
        series: [{
            name: 'Total Income',
            data: [0, 30, 10, 35, 26, 31, 14, 22, 40, 12]
        }],
        yaxis: {
            min: 0
        },
        colors: ['#305cfc'],
    };
    var chart = new ApexCharts(document.querySelector("#line-graph1"), options);
    chart.render();

    //linegarph2
    var options = {
        chart: {
            type: 'line',
            height: 30,
            width: 100,
            sparkline: {
                enabled: true
            },
            dropShadow: {
                enabled: false,
                blur: 3,
                opacity: 0.2,
            }
        },
        stroke: {
            show: true,
            curve: 'smooth',
            lineCap: 'butt',
            colors: undefined,
            width: 2,
            dashArray: 0,
        },
        fill: {
            gradient: {
                enabled: false
            }
        },
        series: [{
            name: 'Total Income',
            data: [0, 20, 15, 25, 15, 25, 6, 25, 32, 15]
        }],
        yaxis: {
            min: 0
        },
        colors: ['#f95b3f'],
    };
    var chart = new ApexCharts(document.querySelector("#line-graph2"), options);
    chart.render();

    //linegraph3
    var options = {
        chart: {
            type: 'line',
            height: 30,
            width: 100,
            sparkline: {
                enabled: true
            },
            dropShadow: {
                enabled: false,
                blur: 3,
                opacity: 0.2,
            }
        },
        stroke: {
            show: true,
            curve: 'smooth',
            lineCap: 'butt',
            colors: undefined,
            width: 2,
            dashArray: 0,
        },
        fill: {
            gradient: {
                enabled: false
            }
        },
        series: [{
            name: 'Total Income',
            data: [0, 10, 30, 12, 16, 25, 4, 35, 26, 15]
        }],
        yaxis: {
            min: 0
        },
        colors: ['#1fae60'],
    };
    var chart = new ApexCharts(document.querySelector("#line-graph3"), options);
    chart.render();

    //linegraph4
    var options = {
        chart: {
            type: 'line',
            height: 30,
            width: 100,
            sparkline: {
                enabled: true
            },
            dropShadow: {
                enabled: false,
                blur: 3,
                opacity: 0.2,
            }
        },
        stroke: {
            show: true,
            curve: 'smooth',
            lineCap: 'butt',
            colors: undefined,
            width: 2,
            dashArray: 0,
        },
        fill: {
            gradient: {
                enabled: false
            }
        },
        series: [{
            name: 'Total Income',
            data: [0, 12, 19, 26, 10, 18, 8, 17, 35, 14]
        }],
        yaxis: {
            min: 0
        },
        colors: ['#30c2fc'],
    };
    var chart = new ApexCharts(document.querySelector("#line-graph4"), options);
    chart.render();
}
function loadPhishingPageChart() {
    /*---- morris chart----*/
    new Morris.Bar({
        element: 'phishingCampaignChart',
        data: [{
            x: '2011 Q1',
            y: 0
        }, {
            x: '2011 Q2',
            y: 1
        }, {
            x: '2011 Q3',
            y: 2
        }, {
            x: '2011 Q4',
            y: 3
        }, {
            x: '2012 Q1',
            y: 4
        }, {
            x: '2012 Q2',
            y: 5
        }, {
            x: '2012 Q3',
            y: 6
        }, {
            x: '2012 Q4',
            y: 7
        }, {
            x: '2013 Q1',
            y: 8
        }],
        gridLineColor: ['rgba(119, 119, 142, 0.15)'],
        xkey: 'x',
        ykeys: ['y'],
        labels: ['Y'],
        resize: true,
        barColors: function (row, series, type) {
            if (type === 'bar') {
                var red = Math.ceil(0 * row.y / this.ymax);
                return '#564ec1';
            } else {
                return '#9493a9';
            }
        }
    });
}
function loadPhishingCampaignpieChart() {
    /* Doughbut Chart*/
    var ctx6 = document.getElementById('phishingChartPie');
    var myPieChart6 = new Chart(ctx6, {
        type: 'pie',
        data: datapie,
        options: optionpie
    });
}