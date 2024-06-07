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
    [Table("TrainingCampaign")]
    public class TrainingCampaign : BaseEntity
    {
        [Column(TypeName ="varchar(100)")]
        public string? Name { get; set; }
        public ICollection<CampaignGroups>? CampaignGroups { get; set; }
        public DateTime StartDate { get; set; }
        [Column(TypeName = "varchar(30)")]
        public TrainingFrequency TrainingFrequency { get; set; } = TrainingFrequency.SpecificDate;
        public DateTime? FrequencyDate { get; set; }
        public int OverDays { get; set; }
        [Column(TypeName ="varchar(30)")]
        public string? OverPeriod { get; set; }
        public bool AllowAfterDueDate { get; set; }
        public ICollection<CampaignCategories>? CampaignCategories { get; set; }
        public ICollection<CampaignNotifications>? CampaignNotifications { get; set; }
        public bool EnableSurvey { get; set; }
        public bool EnableAutoEnrollment { get; set; }
        [Column(TypeName = "varchar(25)")]
        public CampaignStatus Status { get; set; }
        public string? TimeZone { get; set; }
    }
}
