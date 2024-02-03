'use strict'
//Initialize Globale Variable for calling c# functions from JS
$(document).ready(function () {


});
var GLOBAL = {};
GLOBAL.DotNetReference = null;
GLOBAL.SetDotnetReference = function (pDotNetReference) {
    GLOBAL.DotNetReference = pDotNetReference;
};
//--Create Phishing Camoaign Page Start--
//for opening view email template modal in create phishing page
$("#openModalBtn").click(function () {
    debugger;
    $("#largeModal").modal('show');
});
//Get category values send to c# function
async function getSelectValue() {
    debugger;
    var val = $("#categoryValue").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('GetCategoryValue', val);
}
//Get user groups Ids list
async function getgroupsValue() {
    debugger;
    var val = $("#userGroup").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('GetUserGroups', val);
}
//Get bussiness days and send to C# function
async function getBussinessDays() {
    debugger;
    var checkDays = [];
    $('#bussinessDays input[type="checkbox"]:checked').each(function () {
        var value = $(this).val();
        checkDays.push($(this).val());
    });
    GLOBAL.DotNetReference.invokeMethodAsync('GetBusinessDays', checkDays)
}
//--End--