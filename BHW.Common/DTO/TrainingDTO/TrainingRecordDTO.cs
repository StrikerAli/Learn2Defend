using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.TrainingDTO
{
    public class TrainingRecordDTO
    {
        public int EmployeeId { get; set; }
        public string? EmployeeEmail { get; set; }
        public string? FullName { get; set; }
        public string? CourseUniqueId { get; set; }
        public string? UserUniqueId { get; set; }
        public string? VimeoId { get; set; }
        public Int64 AdminId { get; set; }
        public string? CourseVideoTime { get; set; }
        public string? WatchedTime { get; set; }
        public DateTime CourseSubmitDate { get; set; }
        public bool IsWatched { get; set; }
        public string? Remarks { get; set; }
    }
}
