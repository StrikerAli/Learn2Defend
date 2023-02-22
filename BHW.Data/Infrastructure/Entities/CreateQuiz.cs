using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("CreateQuiz")]
    public class CreateQuiz : BaseEntity
    {
        public int AdminUserID { get; set; }
        public int CategoryId { get; set; }
        public DateTime? ExpiryDate { get; set; } = DateTime.Now;
        public string? NumberOfQuestions { get; set; }
        public bool ReleaseGrade { get; set; } = true;
        public bool ShuffleQuestions { get; set; } = true;
        public string? SubmitMessage { get; set; } = "Thanks! For participating in the Quiz";
        public bool RequiredQuestions { get; set; } = true;
        public string? Emails { get; set; } = string.Empty;
        public string? CSVFILE { get; set; } = string.Empty;
    }
}
