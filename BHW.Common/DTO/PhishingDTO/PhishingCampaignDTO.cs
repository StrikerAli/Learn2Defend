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
        public Guid RowId { get; set; } = Guid.NewGuid();
        [Required(ErrorMessage = "This field cannot be blank.")]
        public string? Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "This field cannot be blank.")]
        public string? CategoryIdList { get; set; } = string.Empty;
        public int TemplateId { get; set; }
        public string? TemplateName { get; set; }
        public int DomainId { get; set; }
        public string? DomainName { get; set; }
        public int LandingPageId { get; set; }
        public string? LandingPageName { get; set; }
        [Required(ErrorMessage = "This field cannot be blank.")]
        public string? GroupIdList { get; set; } = string.Empty;
        [Required(ErrorMessage = "This field cannot be blank.")]
        public CampaignFrequency Frequency { get; set; } = CampaignFrequency.OneTime;
        public DateTime StartDate { get; set; }
        public string? FromTime { get; set; }
        public string? ToTime { get; set; }
        //[Range(1, int.MaxValue, ErrorMessage = "Value must be greater than zero.")]
        public int OverDays { get; set; } = 3;
        public string? OverPeriod { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "This field cannot be blank.")]
        public int TrackDays { get; set; } = 3;
        public string? TrackPeriod { get; set; }
        public string? BusinessDays { get; set; }
        public bool IsSchedule { get; set; }
        public bool TrackReplies { get; set; }
        public bool Hide { get; set; }
        public int AdminId { get; set; }
        public decimal Phishprone { get; set; }
        public int Progress { get; set; }
        public CampaignStatus Status { get; set; }
        public string? TimeZone { get; set; }
    }
}
