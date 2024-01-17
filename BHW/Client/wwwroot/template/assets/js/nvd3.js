/*-----nvd3-chart1-----*/

//function multiColorChart(data) {
////Set ChartData 
//	historicalBarChart = [{
//		key: "Cumulative Return",
//		values: [
//			{
//				"label": "Clicks",
//				"value": data.Clicks,
//				"color": "#0052cc"
//			}, {
//				"label": "Replies",
//				"value": data.Replies,
//				"color": "#45aaf2"
//			}, {
//				"label": "QR Codes Scanned",
//				"value": data.QRCodesScanned,
//				"color": "#d45c95"
//			}, {
//				"label": "Attachments Opened",
//				"value": data.AttachmentOpend,
//				"color": "#0099ff"
//			}, {
//				"label": "Data Entered",
//				"value": data.DataEntered,
//				"color": "#2bcbba"
//			}, {
//				"label": "CallBack",
//				"value": data.CallBack,
//				"color": "#fc7303"
//			}, {
//				"label": "CallBack Data Entered",
//				"value": data.CallBackDataEntered,
//				"color": "#17a2b8"
//			}, {
//				"label": "Reported",
//				"value": data.Reported,
//				"color": "#ecb403"
//			}, {
//				"label": "Phish-prone %",
//				"value": data.PhishProne,
//				"color": "#ecb403"
//			}, {
//				"label": "Industry Average",
//				"value": data.IndustryAverage,
//				"color": "#ecb403"
//			}]
//	}];
//	nv.addGraph(function () {
//		var chart = nv.models.discreteBarChart().x(function (d) {
//			return d.label
//		}).y(function (d) {
//			return d.value
//		}).staggerLabels(true)
//			//.staggerLabels(historicalBarChart[0].values.length > 8)
//			.showValues(true).duration(250);
//		d3.select('#nvd3-chart1 svg').datum(historicalBarChart).call(chart);
//		nv.utils.windowResize(chart.update);
//		return chart;
//	});
//}

function multiColorChart(data) {
	var colorCodes = ["#0052cc", "#45aaf2", "#d45c95", "#0099ff", "#2bcbba", "#fc7303", "#17a2b8", "#ecb403", "#ecb403", "#ecb403"];
	var keys = ["Clicks", "Replies", "QRCodesScanned", "AttachmentOpend", "DataEntered", "CallBack", "CallBackDataEntered", "Reported", "PhishProne", "IndustryAverage"];
	var values = keys.map(function (key, index) {
		return {
			"label": key,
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

