using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class PhishingCampaignDTO
    {
        public Int64 Id { get; set; }
        public Guid RowId { get; set; }
        [Required(ErrorMessage ="Name is required.")]
        public string? Name { get; set; }
        public string? CategoryIdList { get; set; }
        public int TemplateId { get; set; }
        public int DomainId { get; set; }
        public int LandingPageId { get; set; }
        public string? GroupIdList { get; set; }
        public CampaignFrequency Frequency { get; set; } = CampaignFrequency.OneTime;
        public DateTime StartDate { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
        public string? BusinessDays { get; set; }
        public bool IsSchedule { get; set; }
        public bool TrackActivity { get; set; }
        public bool Hide { get; set; }
    }
}
