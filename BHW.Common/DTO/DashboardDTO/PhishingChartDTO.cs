using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.DashboardDTO
{
    public class PhishingChartDTO
    {
        public decimal Clicks { get; set; }
        public decimal Replies { get; set; }
        public decimal QRCodesScanned { get; set; }
        public decimal AttachmentOpend { get; set; }
        public decimal DataEntered { get; set; }
        public decimal CallBack { get; set; }
        public decimal CallBackDataEntered { get; set; }
        public decimal Reported { get; set; }
        public decimal PhishProne { get; set; }
        public decimal IndustryAverage { get; set; }
    }
}
