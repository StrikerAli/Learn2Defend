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
            .showValues(true).duration(250);
        d3.select('#trainingActivityChartId svg').datum(historicalBarChart).call(chart);
        nv.utils.windowResize(chart.update);
        return chart;
    });
}