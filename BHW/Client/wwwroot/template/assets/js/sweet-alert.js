"use strict"
function successAlert(title, message) {
	swal({
		title: title,
		text: message,
		type: "success"
	});
}
function errorAlert(itle, message) {
	swal({
		title: title,
		text: message,
		type: "error"
	});
}