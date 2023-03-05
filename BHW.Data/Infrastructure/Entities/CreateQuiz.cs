using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("CreateQuiz")]
    public class CreateQuiz : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string? QuizUniqueId { get; set; }
        public int AdminUserID { get; set; }
        public int CategoryId { get; set; }
        public DateTime? ExpiryDate { get; set; } = DateTime.Now;
        public string? NumberOfQuestions { get; set; }
        public bool ReleaseGrade { get; set; } = true;
        public bool ShuffleQuestions { get; set; } = true;
        public string? SubmitMessage { get; set; } = "Thanks! For participating in the Quiz";
        public bool RequiredQuestions { get; set; } = true;
    }
}
