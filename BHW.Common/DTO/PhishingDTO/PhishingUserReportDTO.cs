using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class PhishingUserReportDTO
    {
        public string? RowId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public bool Deliverd { get; set; }
        public bool Opened { get; set; }
        public bool Clicked { get; set; }
        public bool QRCodesScanned { get; set; }
        public bool Replies { get; set; }
        public bool AttachmentOpend { get; set; }
        public bool Macro { get; set; }
        public bool DataEntered { get; set; }
        public bool Reported { get; set; }
        public bool Bounce { get; set; }
    }
}
