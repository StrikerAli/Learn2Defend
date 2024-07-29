"use strict";
//Initialize Globale Variable for calling c# functions from JS
window.GLOBAL = window.GLOBAL || {};
window.GLOBAL.DotNetReference = null;
window.GLOBAL.SetDotnetReference = function (pDotNetReference) {
    window.GLOBAL.DotNetReference = pDotNetReference;
};

$(document).ready(function () {
    loadMultipleSelect();
    $("#specificDateId").click();
    $("#campaignName").focus();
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
async function addRemovePastObj(checkbox) {
    var value = checkbox.checked;
    await GLOBAL.DotNetReference.invokeMethodAsync("AddRemovePastObj", Boolean(value));
}
async function removePastObj() {
    await GLOBAL.DotNetReference.invokeMethodAsync("RemovePastObj");
}
//Select Email Template Id
async function selectEmailTemplate(type) {
    var typeId = parseFloat($("#" + type + "TemplateId").val());
    if (typeId != 0) {
        await GLOBAL.DotNetReference.invokeMethodAsync("SelectEmailTemplateByType", type, typeId);

    }
}
async function saveTrainingCampaign() {
    // Get users
    var userGroup = $("#userGroup").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('GetUserGroups', userGroup);
    // Set Date and Time with zone
    var value = $("#zoneId").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('SelectTimeZone', value);
    // set Track Period value
    var overPeriodId = $("#trackPeriodId").val();
    overPeriodId == overPeriodId == null ? '' : overPeriodId;
    await GLOBAL.DotNetReference.invokeMethodAsync('SetTrackPeriodValue', overPeriodId)
    // Get category
    var userCategories = $("#trainingCategorysId").val();
    await GLOBAL.DotNetReference.invokeMethodAsync('GetCategoryIds', userCategories);
} function showToasts(type) {
    if (type == "sent") {
        $(".sentEmailToasts").addClass('show');
    }
}

//Set Graph data
async function loadTrainingReportChart(values, dates) {
    /*LIne-Chart */
    var ctx = document.getElementById("phishingReportChart").getContext('2d');
    var myChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: dates,
            datasets: [{
                label: 'Phishing-prone % OverTime',
                data: values,
                borderWidth: 2,
                backgroundColor: 'transparent',
                borderColor: '#04cad0',
                borderWidth: 3,
                lineTension: 0.3,
                pointBackgroundColor: '#ffffff',
                pointRadius: 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,

            scales: {
                x: {
                    ticks: {
                        color: "#9ba6b5",
                    },
                    display: true,
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                },
                y: {
                    ticks: {
                        color: "#9ba6b5",
                    },
                    display: true,
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                    scaleLabel: {
                        display: false,
                        labelString: 'Thousands',
                        fontColor: 'rgba(119, 119, 142, 0.2)'
                    }
                }
            },
            legend: {
                labels: {
                    fontColor: "#9ba6b5"
                },
            },
        }
    });
}
// Data Table
async function loadTrainingCampaignsReportTable() {
     var tblLength = $("#trainingCampaignReportsTbl tbody tr").length;
    if (tblLength > 0 && !$.fn.dataTable.isDataTable('#trainingCampaignReportsTbl')) {
        $('#trainingCampaignReportsTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadTrainingCampaignsReportTable, 500);
    }
}
async function loadTrainingCampaignsTable() {
    var tblLength = $("#trainingCampaignsTbl tbody tr").length;
    if (tblLength > 0 && !$.fn.dataTable.isDataTable('#trainingCampaignsTbl')) {
        $('#trainingCampaignsTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadTrainingCampaignsTable, 500);
    }
}
function loadTrainingActivityChart() {
    var ctx = document.getElementById("trainingActivityChart");
    var myChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul"],
            datasets: [{
                label: "User Enrollments",
                data: [65, 59, 80, 81, 56, 55, 40],
                borderColor: "#0099ff",
                borderWidth: "0",
                backgroundColor: "#564ec1"
            }, {
                label: "Content Started",
                data: [28, 48, 40, 19, 86, 27, 90],
                borderColor: "#fc7303",
                borderWidth: "0",
                backgroundColor: "#fc7303"
            }, {
                    label: "Content Completed",
                    data: [28, 48, 40, 19, 86, 27, 90],
                borderColor: "#90EE90",
                    borderWidth: "0",
                backgroundColor: "#90EE90"
                }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                x: {
                    barPercentage: 0.4,
                    barValueSpacing: 0,
                    barDatasetSpacing: 0,
                    barRadius: 0,
                    ticks: {
                        color: "#9ba6b5",
                    },
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                },
                y: {
                    ticks: {
                        beginAtZero: true,
                        color: "#9ba6b5",
                    },
                    grid: {
                        display: true,
                        color: 'rgba(119, 119, 142, 0.08)',
                        drawBorder: false,
                    },
                }
            },
            legend: {
                labels: {
                    color: "#9ba6b5"
                },
            },
        }
    });

}
function loadCompletionTrainingMorrisChart() {
    new Morris.Donut({
        element: 'trainingCompletionId',
        data: [{
            value: 56,
            label: 'Completion'
        },
            {
                value: 44,
                label: 'Incompleted'
            }],
        resize: true,
        colors: ['#4BB543', '#ecb403'],
        gridLineColor: ['rgba(119, 119, 142, 0.15)'],
        labelColor: '#8492a6 ',
        formatter: function (x) {
            return x + "%"
        }
    }).on('click', function (i, row) {
        console.log(i, row);
    });
}