using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    public class PhishingCampaign  : BaseEntity
    {
        public string? Name { get; set; }
        public string? CategoryIdList { get; set; }
        public int TemplateId { get; set; }
        public int DomainId { get; set; }
        public int LandingPageId { get; set; }
        public string? GroupIdList { get; set; }
        public CampaignFrequency Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public string? FromTime { get; set; }
        public string? ToTime { get; set; }
        public int OverDays { get; set; }
        public string? OverPeriod { get; set; }
        public string? BusinessDays { get; set; }
        public bool IsSchedule { get; set; }
        public bool TrackReplies { get; set; }
        public bool Hide { get; set; }
    }
}
