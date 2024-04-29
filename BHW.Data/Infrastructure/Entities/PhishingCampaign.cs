using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    public class PhishingCampaign  : BaseEntity
    {
        [Column(TypeName ="varchar(100)")]
        public string? Name { get; set; }
        [Column(TypeName ="varchar(260)")]
        public string? CategoryIdList { get; set; }
        public int TemplateId { get; set; }
        public int DomainId { get; set; }
        public int LandingPageId { get; set; }
        [Column(TypeName ="varchar(260)")]
        public string? GroupIdList { get; set; }
        public CampaignFrequency Frequency { get; set; }
        public DateTime StartDate { get; set; }
        [Column(TypeName ="varchar(20)")]
        public string? FromTime { get; set; }
        [Column(TypeName ="varchar(20)")]
        public string? ToTime { get; set; }
        public int OverDays { get; set; }
        [Column(TypeName ="varchar(20)")]
        public string? OverPeriod { get; set; }
        public int TrackDays { get; set; }
        [Column(TypeName = "varchar(20)")]
        public string? TrackPeriod { get; set; }
        [Column(TypeName ="varchar(100)")]
        public string? BusinessDays { get; set; }
        public bool IsSchedule { get; set; }
        public bool TrackReplies { get; set; }
        public bool Hide { get; set; }
        public int AdminId { get; set; }
        [Column(TypeName ="varchar(25)")]
        public CampaignStatus Status { get; set; }
        public int OverDaysStatus { get; set; }
        [Column(TypeName ="varchar(50)")]
        public string? TimeZone { get; set; }

    }
}
