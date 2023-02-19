using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.AdminDTO
{
    public class CreateQuiz
    {
        public int AdminUserID { get; set; }
        public int CategoryId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? NumberOfQuestions { get; set; }
        public bool ReleaseGrade { get; set; } = true;
        public bool ShuffleQuestions { get; set; }  = true;
        public string? SubmitMessage { get; set; }
        public bool RequiredQuestions { get; set; } = true;
        public string? Emails { get; set; } = string.Empty;
        public string? CSVFILE { get; set; } = string.Empty;
    }
}
