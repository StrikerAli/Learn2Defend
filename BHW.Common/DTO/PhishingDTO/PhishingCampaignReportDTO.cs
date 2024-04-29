using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class PhishingCampaignReportDTO
    {
        public CampaignStatus Status { get; set; }
        public decimal PhisProne { get; set; }
        public bool PhishGrowth { get; set; }
        public string? StartDate { get; set; }
        public int Enrolled { get; set; }
    }
}
