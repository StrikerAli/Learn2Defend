using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.DashboardDTO
{
    public class PhishingRiskDTO
    {
        public decimal AccountPhishingProne { get; set; }
        public decimal LastCampaignsProne { get; set; }
        public decimal IndustryCampaignProne { get; set; }
        public decimal OverallProne { get; set; }
        public decimal AccountPhishingGrowth { get; set; }
        public decimal LastCampaignsGrowth { get; set; }
        public decimal IndustryCampaignGrowth { get; set; }
        public decimal OverallGrowth { get; set; }
        public bool AccountPhishingLevel { get; set; }
        public bool LastCampaignsLevel { get; set; }
        public bool IndustryCampaignLevel { get; set; }
        public bool OverallLevel { get; set; }
    }
}
