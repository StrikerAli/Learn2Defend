'use strict'
//Initialize Globale Variable for calling c# functions from JS
window.GLOBAL = window.GLOBAL || {};
window.GLOBAL.DotNetReference = null;
window.GLOBAL.SetDotnetReference = function (pDotNetReference) {
    window.GLOBAL.DotNetReference = pDotNetReference;
};
$(document).ready(function () {
   
    
});

//--Create Phishing Campaign Page Start--
//for opening view email template modal in create phishing page
$("#openModalBtn").click(function () {
    
    $("#largeModal").modal('show');
});
function initializeCounterComponent() {
    //Get category values send to c# function
    $(document).on('change', '#categoryValue', async function () {
        var val = $(this).val();
        val = val == null ? [''] : val;
        await GLOBAL.DotNetReference.invokeMethodAsync('GetCategoryValue', val);
    });
    //Get user groups Ids list
    $(document).on('change', '#userGroup', async function () {
        var val = $("#userGroup").val();
        await GLOBAL.DotNetReference.invokeMethodAsync('GetUserGroups', val);
    });
    //Set Template Value
    $(document).on('change', "#templateId", async function () {
        var id = $("#templateId").val();
        id = id == null ? 0 : id;
        await GLOBAL.DotNetReference.invokeMethodAsync('SetTemplateValue', parseInt(id));
    });
    //Set Domain Value
    $(document).on('change', '#domainId', async function () {
        var id = ("#domainId").val();
        id = id == null ? 0 : id;
        await GLOBAL.DotNetReference.invokeMethodAsync('SetDomainValue', parseInt(id));
    });
    //Set Landing Page Value
    $(document).on('change', '#landingPageId', async function () {
        var id = $("#landingPageId").val();
        id = id == null ? 0 : id;
        await GLOBAL.DotNetReference.invokeMethodAsync('SetLandingPageValue', parseInt(id));
    });
}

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
//Save Phishing Compaign
async function saveCampaign() {
    await getTimeZoneId();
    var id = $("#templateId").val();
    id = id == null ? 0 : id;
    await GLOBAL.DotNetReference.invokeMethodAsync('SetTemplateValue', parseInt(id));
}
//--End--