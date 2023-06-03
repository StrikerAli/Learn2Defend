using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.AdminDTO
{
    public class AdminCourseDTO
    {
        public string? CourseUniqueId { get; set; }
        public Int64 AdminUserID { get; set; }
        public Int64 CategoryId { get; set; }
        public string CategoryName { get; set; }
        public DateTime? ExpiryDate { get; set; } = DateTime.Now;
        public string? Emails { get; set; } = string.Empty;
        public string? CSVFILE { get; set; } = string.Empty;
    }
}
