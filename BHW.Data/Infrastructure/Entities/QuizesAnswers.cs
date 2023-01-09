using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("QuizesAnswers")]
    public class QuizesAnswers : BaseEntity
    {
        public Int64 QuizQuestionId { get; set; }
        public string Answer { get; set;} = string.Empty;
        public bool IsCorrectAnswer { get; set; } = false;
    }
}
