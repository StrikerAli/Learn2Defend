using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.EmployeeQuizDTO
{
    public class QuizRecordDTO
    {
        public int EmployeeId { get; set; }
        public string? EmployeeEmail { get; set; }
        public string? FullName { get; set; }
        public string? QuizUniqueId { get; set; }
        public string? UserUniqueId { get; set; }
        public Int64 AdminId { get; set; }
        public int TotalScore { get; set; }
        public int ObtainScore { get; set; }
        public DateTime QuizSubmitDate { get; set; }
        public bool IsSubmitted { get; set; }
        public string? Remarks { get; set; }
        public bool IsDeliverd { get; set; }
        public bool IsClick { get; set; }
        public bool Status { get; set; }
    }
}
