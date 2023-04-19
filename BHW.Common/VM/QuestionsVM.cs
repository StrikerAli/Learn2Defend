using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.QuizDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.VM
{
    public class QuestionsVM
    {
        public CreateQuizDTO AdminQuizDto { get; set; } = new CreateQuizDTO();
        public QuizDTO QuizDto { get; set; } = new QuizDTO();
        public List<QuizQuestionDTO> QuizQuestionsList { get; set; } = new List<QuizQuestionDTO>();
    }
}
