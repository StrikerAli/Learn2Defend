using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    public class AdminCourse : BaseEntity
    {
        public string? CourseUniqueId { get; set; }
        public Int64 AdminUserID { get; set; }
        public Int64 CategoryId { get; set; }
        public Int64 VideoId { get; set; }
        public DateTime? StartDate { get; set; } = DateTime.Now;
        public DateTime? ExpiryDate { get; set; } = DateTime.Now;
        public bool AllowSubmission { get; set; }
        public bool IsSchedule { get; set; }
    }
}
