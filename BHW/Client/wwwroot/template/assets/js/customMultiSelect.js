$(document).ready(function () {
	//multiple Select
var delay =	setTimeout(function () {
		$(".customMultipleSelect").multipleSelect();
	}, 1000);
	
	$('.select2').select2({
		minimumResultsForSearch: Infinity
	});
	// Select2 by showing the search
	$('.select2-show-search').select2({
		minimumResultsForSearch: ''
	});
	// Colored Hover
	$('#select2').select2({
		dropdownCssClass: 'hover-success',
		minimumResultsForSearch: Infinity // disabling search
	});

});