using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("QuizQuestions")]
    public class QuizQuestions : BaseEntity
    {
        public Int64 QuizId { get; set; }
        public string Questions { get; set; } = string.Empty;
    }
}
