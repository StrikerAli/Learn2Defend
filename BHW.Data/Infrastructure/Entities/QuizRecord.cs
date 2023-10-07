using BHW.Data.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.Models
{
    [Table("QuizRecord")]
    public class QuizRecord   : BaseEntity
    {
        public int EmployeeId { get; set; }
        public string? EmployeeEmail { get; set; }
        public string? FullName { get; set; }
        public string? QuizUniqueId { get; set; }
        public string? UserUniqueId { get; set; }
        public string? Link { get; set; }
        public Int64 AdminId { get; set; }
        public int TotalScore { get; set; }
        public int ObtainScore { get; set; }
        public DateTime QuizSubmitDate { get; set; }
        public bool IsSubmitted { get; set; }
        public string? Remarks { get; set; }
        public string? EmailTemplate { get; set; }
        public string? EmailId { get; set; }
        public bool IsDeliverd { get; set; }
        public bool IsClick { get; set; }
        public bool Bounced { get; set; }
        public string? MessageId { get; set; }
        public bool Status { get; set; }
    }
}
