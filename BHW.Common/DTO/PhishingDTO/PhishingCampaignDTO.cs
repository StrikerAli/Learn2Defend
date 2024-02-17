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
        [Required(ErrorMessage = "Campaign Name is required.")]
        public string? Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Category is required.")]
        public string? CategoryIdList { get; set; } = string.Empty;
        public int TemplateId { get; set; }
        public int DomainId { get; set; }
        public int LandingPageId { get; set; }
        [Required(ErrorMessage = "User Group is required.")]
        public string? GroupIdList { get; set; } = string.Empty;
        [Required(ErrorMessage = "Frequency is required.")]
        public CampaignFrequency Frequency { get; set; } = CampaignFrequency.OneTime;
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
