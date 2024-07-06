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
    [Table("TrainingCampaignV2")]
    public class TrainingCampaignV2 : BaseEntity
    {
        [Column(TypeName = "varchar(100)")]
        [Required(ErrorMessage = "This field cannot be blank.")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "This field cannot be blank.")]
        public ICollection<CampaignGroups>? CampaignGroups { get; set; }
        public DateTime StartDate { get; set; }
        [Column(TypeName = "varchar(30)")]
        public TrainingFrequency TrainingFrequency { get; set; } = TrainingFrequency.SpecificDate;
        public DateTime? SpecificEndDate { get; set; }
        public int OverDays { get; set; } = 3;
        [Column(TypeName = "varchar(30)")]
        public string? OverPeriod { get; set; }
        public bool AllowAfterDueDate { get; set; }
        [Required(ErrorMessage = "This field cannot be blank.")]
        public ICollection<CampaignCategories>? CampaignCategories { get; set; }
        public CampaignNotifications? CampaignNotifications { get; set; }
        public bool EnableSurvey { get; set; }
        public bool EnableAutoEnrollment { get; set; }
        public bool AllowComments { get; set; }
        [Column(TypeName = "varchar(25)")]
        public CampaignStatus Status { get; set; }
        public string? TimeZone { get; set; }
        public int AdminId { get; set; }
    }
}
