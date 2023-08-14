using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.AdminDTO
{
    public class CreateQuizDTO
    {
        public int AdminUserID { get; set; }
        public string? QuizUniqueId { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime? StartDate { get; set; } = DateTime.Now;
        public DateTime? ExpiryDate { get; set; } = DateTime.Now;
        public string? NumberOfQuestions { get; set; } = string.Empty;
        public bool ReleaseGrade { get; set; } = true;
        public bool ShuffleQuestions { get; set; } = true;
        public string? SubmitMessage { get; set; } = "Thanks! For participating in the Quiz";
        public bool RequiredQuestions { get; set; }
        public string? Emails { get; set; } = string.Empty;
        public string? CSVFILE { get; set; } = string.Empty;
        public int PassingPercentage { get; set; }
        public bool IsSchedule { get; set; } 
        public bool AllowSubmission { get; set; }
        public bool AllUsers { get; set; }
        public List<long> Groups { get; set; } = new List<long>();
        public long AdminNotifyId { get; set; }
    }
}
