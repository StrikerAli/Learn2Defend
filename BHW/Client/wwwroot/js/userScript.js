"use strict"


$(document).ready(function () {
    //multiple Select
    $(".customMultipleSelect").multipleSelect();
    $('.select2').select2({
        minimumResultsForSearch: 10,
        placeholder: "Please Select....",
    });
});
//load user
async function loadUserTable() {
   
    var tblLength = $("#userTbl tbody tr").length;
    if (tblLength > 0) {
        $('#userTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadUserTable, 1000);
    }
}
async function loadGroupTable() {
    var tblLength = $("#groupTbl tbody tr").length;
    if (tblLength > 0) {
        $('#groupTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadGroupTable, 1000);
    }
}
async function loadDepartmentTable() {
    var tblLength = $("#departmentTbl tbody tr").length;
    if (tblLength > 0) {
        $('#departmentTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadDepartmentTable, 1000);
    }
}
async function loadDesignationTable() {
    var tblLength = $("#designationTbl tbody tr").length;
    if (tblLength > 0) {
        $('#designationTbl').DataTable({
            language: {
                searchPlaceholder: 'Search...',
                scrollX: "100%",
                sSearch: '',
            }
        });
    }
    else {
        var setTime = setTimeout(loadDesignationTable, 1000);
    }
}
function hideUserForm() {
    $("#adduserModal").modal('hide');
}
function initializeUserModal() {
    $("#adduserModal").modal('show');
}