'use strict'
//Initialize Globale Variable for calling c# functions from JS
window.GLOBAL = window.GLOBAL || {};
window.GLOBAL.DotNetReference = null;
window.GLOBAL.SetDotnetReference = function (pDotNetReference) {
    window.GLOBAL.DotNetReference = pDotNetReference;
};
$(document).ready(function () {
   
    
});

//--Create Phishing Camoaign Page Start--
//for opening view email template modal in create phishing page
$("#openModalBtn").click(function () {
    
    $("#largeModal").modal('show');
});
//Get category values send to c# function
$(document).on('change', '#categoryValue', function () {
    var val = $(this).val();
    val = val == null ? [''] : val;
     GLOBAL.DotNetReference.invokeMethodAsync('GetCategoryValue', val);
});
//Get user groups Ids list
$(document).on('change', '#userGroup', async function () {
    var val = $("#userGroup").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('GetUserGroups', val);
});
//Get bussiness days and send to C# function
async function getBussinessDays() {
    
    var checkDays = [];
    $('#bussinessDays input[type="checkbox"]:checked').each(function () {
        var value = $(this).val();
        checkDays.push($(this).val());
    });
    await GLOBAL.DotNetReference.invokeMethodAsync('GetBusinessDays', checkDays)
}
//Get Time Zone value
async function getTimeZoneId() {
    var value = $("#zoneId").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('SelectTimeZone', value);
}
//load Custom Select 
function loadMultipleSelect() {
    //multiple Select
    $(".customMultipleSelect").multipleSelect();
    $('.select2').select2({
        minimumResultsForSearch: Infinity
    });
}
//--End--