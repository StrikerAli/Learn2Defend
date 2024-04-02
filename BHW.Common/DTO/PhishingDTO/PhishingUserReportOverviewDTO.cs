using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class PhishingUserReportOverviewDTO
    {
        public int Deliverd { get; set; }
        public decimal DeliverdPercent { get; set; }
        public int Opened { get; set; }
        public decimal OpenedPercent { get; set; }
        public int Clicked { get; set; }
        public decimal ClickedPercent { get; set; }
        public int QRCodesScanned { get; set; }
        public decimal QRCodesScannedPercent { get; set; }
        public int Replies { get; set; }
        public decimal RepliesPercent { get; set; }
        public int AttachmentOpend { get; set; }
        public decimal AttachmentOpendPercent { get; set; }
        public int Macro { get; set; }
        public decimal MacroPercent { get; set; }
        public int DataEntered { get; set; }
        public decimal DataEnteredPercent { get; set; }
        public int Reported { get; set; }
        public decimal ReportedPercent { get; set; }
        public int Bounce { get; set; }
        public decimal BouncePercent { get; set; }
        public int Total { get; set; }
		public string? Browser { get; set; }

	}
}
