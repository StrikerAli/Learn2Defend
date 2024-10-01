'use strict'
//Initialize Globale Variable for calling c# functions from JS
window.GLOBAL = window.GLOBAL || {};
window.GLOBAL.DotNetReference = null;
window.GLOBAL.SetDotnetReference = function (pDotNetReference) {
    window.GLOBAL.DotNetReference = pDotNetReference;
};
$(document).ready(function () {

    $("#oneTimeId").click();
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
async function initializeCounterComponent() {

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
        placeholder: "Please Select....",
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
    // set Track Period value
    var overPeriodId = $("#trackPeriodId").val();
    overPeriodId == overPeriodId == null ? '' : overPeriodId;
    await GLOBAL.DotNetReference.invokeMethodAsync('SetTrackPeriodValue', overPeriodId)
}
//--End--

// Phishing Page --Start--
//Phishing Campaign Data Table 
async function loadPhishingPage() {
    // Set a timeout before loading the campaign tables
    var setTime = setTimeout(() => {
        loadActiveCampaignsTable();
        loadInactiveCampaignsTable();
        loadPhishingCampaignsTable();
    }, 1000);
}

async function loadActiveCampaignsTable() {
    var tableLength = $("#activeCampaignsTbl tbody tr").length;
    if (tableLength > 0 && !$.fn.dataTable.isDataTable('#activeCampaignsTbl')) {
        $('#activeCampaignsTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
        await GLOBAL.DotNetReference.invokeMethodAsync('HideLoader');
    } else {
        loadPhishingPage(); // If no rows, re-load the phishing page
    }
}

async function loadInactiveCampaignsTable() {
    var tableLength = $("#inactiveCampaignsTbl tbody tr").length;
    if (tableLength > 0 && !$.fn.dataTable.isDataTable('#inactiveCampaignsTbl')) {
        $('#inactiveCampaignsTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
        await GLOBAL.DotNetReference.invokeMethodAsync('HideLoader');
    } else {
        loadPhishingPage(); // If no rows, re-load the phishing page
    }
}

async function loadPhishingCampaignsTable() {
    var tableLength = $("#phishingCampaignsTbl tbody tr").length;
    if (tableLength > 0 && !$.fn.dataTable.isDataTable('#phishingCampaignsTbl')) {
        $('#phishingCampaignsTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
        await GLOBAL.DotNetReference.invokeMethodAsync('HideLoader');
    } else {
        loadPhishingPage(); // If no rows, re-load the phishing page
    }
}

async function loadPhishingPageChartData(dates, values) {
    $(".loading-skeleton").addClass("d-none");
    $("#phishingCampaignChart").removeClass("d-none");
    var list = [];
    for (var i = 0; i < dates.length; i++) {

        var obj = {
            x: dates[i],
            y: values[i]
        };
        list.push(obj);
    }
    new Morris.Bar({
        element: 'phishingCampaignChart',
        data: list,
        gridLineColor: ['rgba(119, 119, 142, 0.15)'],
        xkey: 'x',
        ykeys: ['y'],
        labels: ['Y'],
        resize: true,
        barColors: function (row, series, type) {
            if (type === 'bar') {
                var red = Math.ceil(0 * row.y / this.ymax);
                return '#564ec1';
            } else {
                return '#9493a9';
            }
        }
    });
}
async function loadPhishingCampaignpieChart(data1) {
    $(".loading-skeleton").addClass("d-none")
    $("#placeholder").removeClass("d-none")
    var data = [
        {
            label: "Chrome",
            data: data1.chrome
        },
        {
            label: "Edge",
            data: data1.edge
        },
        {
            label: "Firefox",
            data: data1.firefox
        },
        {
            label: "Safari",
            data: data1.safari
        }

    ]
    var placeholder = $("#placeholder");
    placeholder.unbind();
    $("#title").text("Combined Slice");
    $.plot(placeholder, data, {
        series: {
            pie: {
                show: true,
                combine: {
                    color: "#999",
                    threshold: 0.05
                }
            }
        },
        colors: ['#564ec1', '#04cad0', '#45aaf2', '#ecb403', '#e86a91'],
        legend: {
            show: false
        }
    });
}
//--End--
//--Form Validation--
function validateForm() {
    var forms = document.getElementsByClassName('needs-validation');
    for (var i = 0; i < forms.length; i++) {
        forms[i].classList.add('was-validated');
    }
}
//Phishing Reports Page
async function loadPhishingCampaignsReportTable() {
    var tblLength = $("#phishingCampaignReportsTbl tbody tr").length;
    if (tblLength > 0 && !$.fn.dataTable.isDataTable('#phishingCampaignReportsTbl')) {
        $('#phishingCampaignReportsTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadPhishingCampaignsReportTable, 2000); 
    }
}
async function loadPhishingCampaignsHistoryTable() {
    var tblLength = $("#phishingCampaignHistoryTbl tbody tr").length;
    if (tblLength > 0 && !$.fn.dataTable.isDataTable('#phishingCampaignHistoryTbl')) {
        $('.campaignHistoryTable').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
        await GLOBAL.DotNetReference.invokeMethodAsync('HideLoader');
    }
    else {
        var setTime = setTimeout(loadPhishingCampaignsHistoryTable, 2000);
    }
}
async function loadPhishingCampaignuserReportTable() {
    var tblLength = $("#phishingCampaignUserReportTbl tbody tr").length;
    if (tblLength > 0 && !$.fn.dataTable.isDataTable('#phishingCampaignUserReportTbl')) {
        $('.campaignHistoryTable').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadPhishingCampaignuserReportTable, 1000);
    }
}
//Edit and Clone page 
function focusCampaignName() {
    var name = $("#campaignName").val()
    if (name == '') {
        var timeOut = setTimeout(focusCampaignName, 2000);
    }
    else {
        $("#campaignName").focus();
    }

}
function getBrowserName() {
    debugger;
    var userAgent = window.navigator.userAgent;
    if (userAgent.indexOf("Firefox") !== -1) {
        return "Firefox";
    } else if (userAgent.indexOf("Chrome") !== -1) {
        return "Chrome";
    } else if (userAgent.indexOf("Safari") !== -1) {
        return "Safari";
    } else if (userAgent.indexOf("Edge") !== -1 || userAgent.indexOf("Trident/") !== -1) {
        return "Edge";
    } else {
        return "Unknown";
    }
}