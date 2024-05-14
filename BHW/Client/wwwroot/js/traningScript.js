"use strict";
//Initialize Globale Variable for calling c# functions from JS
window.GLOBAL = window.GLOBAL || {};
window.GLOBAL.DotNetReference = null;
window.GLOBAL.SetDotnetReference = function (pDotNetReference) {
    window.GLOBAL.DotNetReference = pDotNetReference;
};

$(document).ready(function () {
    loadMultipleSelect();
})
function loadMultipleSelect() {
    //multiple Select
    $(".customMultipleSelect").multipleSelect();
    $('.select2').select2({
        minimumResultsForSearch: 10,
        placeholder: "Please Select....",
    });
}
async function selectNotifyType() {
    var id = $("#notifyId").val();
    $("#notifyTemplateId").removeAttr('disabled');
    await GLOBAL.DotNetReference.invokeMethodAsync('SelectNotifyType', parseInt(id));
};

async function selectTemplateValue() {
    var id = parseInt($("#notifyTemplateId").val());
    if (parseInt(id) != 0) {
        $(".show-notify-div").removeClass('d-none');
    }
    await GLOBAL.DotNetReference.invokeMethodAsync('SelectTemplateValue', id);
}