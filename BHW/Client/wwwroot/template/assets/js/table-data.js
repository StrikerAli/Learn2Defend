function loadPhishingCampaignsReportTable() {
    
    $('#phishingCampaignReportsTbl').DataTable({
        language: {
            searchPlaceholder: 'Search...',
            scrollX: "100%",
            sSearch: '',
        }
    });
}
function loadUserTable() {

    $('#userTbl').DataTable({
        language: {
            searchPlaceholder: 'Search...',
            scrollX: "100%",
            sSearch: '',
        }
    });
}