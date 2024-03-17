"use strict"
function successAlert(title, message) {
	swal({
		title: title,
		text: message,
		type: "success"
	});
}
function errorAlert(title, message) {
	swal({
		title: title,
		text: message,
		type: "error"
	});
}