function submitQuizSuccess(title,message)
{
    swal(title, message, "success");
}
function submitQuizError(title, message) {
    swal(title, message, "error");
}
function submitQuizWarning(title, message) {
    swal(title, message, "warning");
}
function confirmBox(title, message) {
    return swal({
        title: title,
        text: message,
        icon: "warning",
        buttons: ["No", "Yes"],
        dangerMode: true,
    })
        .then((value) => {
            if (value) {
                return true;
            } else {
                return false;
            }
        });
}
//function viewTemplate(template) {
//    var div = document.getElementById('viewId');
//    div.innerHTML += template;
//}
