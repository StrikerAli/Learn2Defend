using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.QuizDTO
{
    public class QuizAnswersDTO
    {
        public Int64 QuizQuestionId { get; set; }
        public List<OptionsDTO> Answer { get; set; } = new List<OptionsDTO>();
    }
}
