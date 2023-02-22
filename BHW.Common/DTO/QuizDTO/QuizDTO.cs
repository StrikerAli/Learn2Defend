using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.QuizDTO
{
    public class QuizDTO
    {
        public Int64 QuizCategoryId { get; set; }
        public Int64 QuizQuestionTypeId { get; set; }
        public string QuizCategoryTitle { get; set; }
        public IEnumerable <QuizQuestionDTO> QuizQuestions { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public bool IsDuplicate { get; set; }
        public IEnumerable<OptionsDTO> OptionsDTO { get; set; }
    }
}
