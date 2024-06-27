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
        public string? CampaignLink { get; set; }
        public int TotalScore { get; set; }
        public int ObtainScore { get; set; }
        public DateTime QuizSubmitDate { get; set; }
        public string? VimeoId { get; set; }
        public string? CourseVideoTime { get; set; }
        public string? WatchedTime { get; set; }
        public DateTime CourseSubmitDate { get; set; }
        public bool IsWatched { get; set; }
        public bool IsAssignment { get; set; }
        public bool IsSubmitted { get; set; }
        public string? Remarks { get; set; }
    }
}
