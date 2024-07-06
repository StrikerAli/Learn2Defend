using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("UserTrainingReport")]
    public class UserTrainingReport : BaseEntity
    {
        [Column(TypeName = "varchar(200)")]
        public string? UserRowId { get; set; }
        [Column(TypeName = "varchar(50)")]
        public string? FullName { get; set; }
        [Column(TypeName = "varchar(50)")]
        public string? Email { get; set; }
        public int AdminId { get; set; }
        [Column(TypeName = "varchar(200)")]
        public string? CampaignRowId { get; set; }
        public string? TemplateString { get; set; }
        [Column(TypeName = "varchar(200)")]
        public string? Contents { get; set; }
        public string? CampaignLink { get; set; }
        public int TotalScore { get; set; }
        public int ObtainScore { get; set; }
        public DateTime QuizSubmitDate { get; set; }
		[Column(TypeName = "varchar(50)")]
		public string? VimeoId { get; set; }
		[Column(TypeName = "varchar(50)")]
		public string? CourseVideoTime { get; set; }
		[Column(TypeName = "varchar(50)")]
		public string? WatchedTime { get; set; }
		[Column(TypeName = "varchar(50)")]
		public string? RemainigTime { get; set; }
        public DateTime CourseSubmitDate { get; set; }
        public bool IsWatched { get; set; }
        public bool IsAssignment { get; set; }
        public bool IsSubmitted { get; set; }
		[Column(TypeName = "varchar(50)")]
		public string? Remarks { get; set; }
        [Column(TypeName = "varchar(50)")]
        public TrainingStatus TrainingStatus { get; set; } = TrainingStatus.NotStarted;
    }
}
