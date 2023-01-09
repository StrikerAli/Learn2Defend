namespace BHW.Client.PaginationModels
{
    public class DataGridPagination
    {


        public static IEnumerable<int>? pageSizeOptions = new int[] { 5, 10, 20, 30, 50, 100, 500 };
        public static string pagingSummaryFormat = "Displaying page {0} of {1} (total {2} records)";
        public static bool showPagerSummary = true;

    }
}
