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
        buttons: ["No", "Submit"],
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
function preventReload() {
    window.addEventListener('beforeunload', function (e) {
        e.preventDefault();
        e.returnValue = '';
    });
}
function allowReload() {
    window.removeEventListener('beforeunload', function (e) {
        e.preventDefault();
        e.returnValue = '';
    });
}