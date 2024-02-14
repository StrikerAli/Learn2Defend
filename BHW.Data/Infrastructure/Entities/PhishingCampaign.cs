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
        public int MyProperty { get; set; }
        public int LandingPageId { get; set; }
        public string? GroupIdList { get; set; }
        public CampaignFrequency Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public TimeOnly FromTime { get; set; }
        public TimeOnly ToTime { get; set; }
        public string? BusinessDays { get; set; }
        public bool IsSchedule { get; set; }
        public bool TrackActivity { get; set; }
        public bool Hide { get; set; }
    }
}
