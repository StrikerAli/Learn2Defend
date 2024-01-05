/*-----nvd3-chart1-----*/
historicalBarChart = [{
	key: "Cumulative Return",
	values: [
		{
			"label": "",
			"value": 0,
			"color": ""
		},{
		"label": "Clicks",
		"value": 24,
		"color": "#0052cc"
	}, {
		"label": "Replies",
		"value": 10,
		"color": "#45aaf2"
	}, {
		"label": "QR Codes Scanned",
		"value": 35,
		"color": "#d45c95"
	}, {
		"label": "Attachments Opened",
		"value": 50,
		"color": "#0099ff"
	}, {
		"label": "Data Entered",
		"value": 25,
		"color": "#2bcbba"
	}, {
		"label": "CallBack",
		"value": 95,
		"color": "#fc7303"
	}, {
		"label": "CallBack Data Entered",
		"value": 13,
		"color": "#17a2b8"
	}, {
		"label": "Reported",
		"value": 5,
		"color": "#ecb403"
	}, {
		"label": "Phish-prone %",
		"value": 5,
		"color": "#ecb403"
	}, {
		"label": "Industry Average",
		"value": 5,
		"color": "#ecb403"
	},{
		"label": "",
		"value": 100,
		"color": ""
	}]
}];
function multiColorChart() {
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

