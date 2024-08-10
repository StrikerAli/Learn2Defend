"use strict"
// Data settings
//Pie Chart Data
/* Pie Chart*/
var datapie = {
    labels: ['Chrome', 'Edge', 'Safari', 'Firefox'],
    datasets: [{
        data: [20, 30, 5, 25],
        backgroundColor: ['#f5334f', '#04cad0', '#1170e4', '#09ad95']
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
async function loadPhishingDashboardChart(data) {
    var colorCodes = ["#0052cc", "#45aaf2", "#d45c95", "#0099ff", "#2bcbba", "#fc7303", "#17a2b8", "#ecb403", "#ecb403", "#ecb403"];
    //var keys = ["Clicks", "Replies", "QRCodesScanned", "AttachmentOpend", "DataEntered", "CallBack", "CallBackDataEntered", "Reported", "PhishProne", "IndustryAverage"];
    var keys = ["clicks", "replies", "qrCodesScanned", "attachmentOpend", "dataEntered", "callBack", "callBackDataEntered", "reported", "phishProne", "industryAverage"];
    var values = keys.map(function (key, index) {
        return {
            "label": toPascalCase(key),
            "value": data[key],
            "color": colorCodes[index]
        };
    });

    var historicalBarChart = [{
        key: "Cumulative Return",
        values: values
    }];
    nv.addGraph(function () {
        var chart = nv.models.discreteBarChart().x(function (d) {
            return d.label
        }).y(function (d) {
            return d.value
        }).staggerLabels(true)
            //.staggerLabels(historicalBarChart[0].values.length > 8)
            .showValues(true).duration(250);
        d3.select('#nvd3-chart1 svg').datum(historicalBarChart).call(chart);
        nv.utils.windowResize(chart.update);
        return chart;
    });
}
function toPascalCase(str) {
    return str.replace(/(\w)(\w*)/g, function (_, first, rest) {
        return first.toUpperCase() + rest.toLowerCase();
    }).replace(/([A-Z])/g, ' $1').trim();
}
async function loadTrainingDashboardChart(data) {
 
    var historicalBarChart = [{
        key: "Cumulative Return",
        values: [
            {
                "label": "Completed",
                "value": data.completed,
                "color": "#2bcbba"
            }, {
                "label": "In Progress",
                "value": data.inprogress,
                "color": "#90EE90"
            }, {
                "label": "Not Started",
                "value": data.notStarted,
                "color": "#fc7303"
            }, {
                "label": "Past Due",
                "value": data.pastDue,
                "color": "#d45c95"
            }]
    }];
    nv.addGraph(function () {
        var chart = nv.models.discreteBarChart().x(function (d) {
            return d.label
        }).y(function (d) {
            return d.value
        }).staggerLabels(true)
            //.staggerLabels(historicalBarChart[0].values.length > 8)
            .showValues(true).duration(250);
        d3.select('#trainingActivityChartId svg').datum(historicalBarChart).call(chart);
        nv.utils.windowResize(chart.update);
        return chart;
    });
}
async function loadAssessmentChart() {
    var ctx = document.getElementById("analyticAssessment");
    var myChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ["Incident Reporting", "Mobile Devices", "Internet Use", "Social Media", "Email Security", "Passwords and Authentication", "Human Firewall"],
            datasets: [{
                label: "Your Organization",
                data: [65, 59, 80, 81, 56, 55, 40],
                borderColor: "#fc7303",
                borderWidth: "0",
                backgroundColor: "#fc7303"
            },{
                    label: "Industry Benchmark",
                    data: [28, 48, 40, 19, 86, 27, 90],
                borderColor: "#0052cc",
                    borderWidth: "0",
                backgroundColor: "#0052cc"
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
async function loadDashBoardChartLine(dates, list) {
    /*LIne-Chart */
    console.log("loadDashBoardChartLine called with dates:", dates, "and list:", list);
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