"use strict"
async function multiColorChart(data) {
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
            .showValues(true).duration(250).margin({ left: 100, right: 100, top: 50, bottom: 80 })
            .yAxis
            .axisLabel('Number of Enrollments') // set the label for the y-axis
            .tickFormat(d3.format(',.0f')).tickValues([0, 1000, 2000, 3000, 4000, 5000]);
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