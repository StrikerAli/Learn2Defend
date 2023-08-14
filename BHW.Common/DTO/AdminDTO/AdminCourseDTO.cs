using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.AdminDTO
{
    public class AdminCourseDTO
    {
        public Int64 Id { get; set; }
        public string? CourseUniqueId { get; set; }
        public Int64 AdminUserID { get; set; }
        public Int64 CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int VideoId { get; set; }
        public string? VideoTitle { get; set; }
        public DateTime? StartDate { get; set; } = DateTime.Now;
        public DateTime? ExpiryDate { get; set; } = DateTime.Now;
        public string? Emails { get; set; } = string.Empty;
        public string? CSVFILE { get; set; } = string.Empty;
        public bool IsSchedule { get; set; }
        public bool AllowSubmission { get; set; }
        public bool AllUsers { get; set; }
        public List<long> Groups { get; set; } = new List<long>();
        public long AdminNotifyId { get; set; }
    }
}
