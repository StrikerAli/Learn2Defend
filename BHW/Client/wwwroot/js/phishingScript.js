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
//Page Load 
async function pageLoad() {
  
    var val = $('#categoryValue').val();
    val = val == null ? [''] : val;
    await GLOBAL.DotNetReference.invokeMethodAsync('GetCategoryValue', val);
}
function initializeCounterComponent() {
    //Get category values send to c# function
    $(document).on('change', '#categoryValue', async function () {
        var val = $(this).val();
        val = val == null ? [''] : val;
        await GLOBAL.DotNetReference.invokeMethodAsync('GetCategoryValue', val);
    });
    //Set Template Value
    $(document).on('change', "#templateId", async function () {
        var id = $("#templateId").val();
        id = id == null ? 0 : id;
        await GLOBAL.DotNetReference.invokeMethodAsync('SetTemplateValue', parseInt(id));
    });
    const setTime = setTimeout(async () => { await pageLoad() }, 2000);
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
        minimumResultsForSearch: 10,
        placeholder:"Please Select....",
    });
}
//Save Phishing Compaign
async function saveCampaign() {
    
    // Set Business Days
    getBussinessDays();
    //Set Time Zone Id
    await getTimeZoneId();
    // set Group Value
    var userGroup = $("#userGroup").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('GetUserGroups', userGroup);
    //Set Template Value
    var templateId = $("#templateId").val();
    templateId = templateId == null ? 0 : templateId;
    await GLOBAL.DotNetReference.invokeMethodAsync('SetTemplateValue', parseInt(templateId));
    //Set Domain Value
    var domainId = $("#domainId").val();
    domainId = domainId == null ? 0 : domainId;
    await GLOBAL.DotNetReference.invokeMethodAsync('SetDomainValue', parseInt(domainId));
    //Set Landing Page Value
    var landingPageId = $("#landingPageId").val();
    landingPageId = landingPageId == null ? 0 : landingPageId;
    await GLOBAL.DotNetReference.invokeMethodAsync('SetLandingPageValue', parseInt(landingPageId));
    // set Over Period value
    var overPeriodId = $("#overPeriodId").val();
    overPeriodId == overPeriodId == null ? '' : overPeriodId;
    await GLOBAL.DotNetReference.invokeMethodAsync('SetOverPeriodValue', overPeriodId)
}
//--End--