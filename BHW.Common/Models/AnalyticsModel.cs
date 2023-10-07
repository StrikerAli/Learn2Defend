using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.Models
{
    public class AnalyticsModel
    {
        public int Completed { get; set; }
        public int Incomplete { get; set; }
        public bool Status { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public int Enrolled { get; set; }
        public double Percentage { get; set; }
        public List<NotifyScheduleModel>? NotifyScheduleList { get; set; }  = new List<NotifyScheduleModel>();  
    }
    public class NotifyScheduleModel
    {
        public string? NotifyTypeName { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }
}
