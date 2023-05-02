using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.QuizDTO
{
    public class QuizQuestionDTO
    {
        public Int64 QuizId { get; set; }
        public int QuestionId { get; set; }
        public string Question { get; set; } = string.Empty;
        public Int64? ImageId { get; set; }
        public string? YouTubeVideoLink { get; set; }

        public IEnumerable<OptionsDTO> AnserAnswers { get; set; }
        public int SelectedAnswerId { get; set; }
        public string? Base64Image { get; set; }
    }

}
