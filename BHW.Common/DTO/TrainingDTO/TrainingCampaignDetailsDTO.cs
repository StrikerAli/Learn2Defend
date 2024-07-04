using BHW.Common.Enum;
using BHW.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.TrainingDTO
{
    public class TrainingCampaignDetailsDTO
    {
        public int Completed { get; set; }
        public int Incomplete { get; set; }
        public CampaignStatus Status { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public int Enrolled { get; set; }
        public double Percentage { get; set; }
        public List<NotifyScheduleModel>? NotifyScheduleList { get; set; } = new List<NotifyScheduleModel>();
    }
}
