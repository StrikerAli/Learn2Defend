using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.Models
{
    public class AdminScheduleJob
    {
        public int ScheduleJobId { get; set; }
        public string? ModuleName { get; set; }
        public string? CampaignName { get; set; }
        public string? StartDate { get; set; }
        public string? ExpiryDate { get; set; }
        public bool IsSend { get; set; }
    }
}
