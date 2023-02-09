using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.QuizDTO
{
    public class OptionsDTO
    {
        public string Answer { get; set; } = string.Empty;
        public bool IsCorrectAnswer { get; set; } = false;
    }
}
