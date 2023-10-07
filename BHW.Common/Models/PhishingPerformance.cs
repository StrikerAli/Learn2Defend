using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.Models
{
    public class PhishingPerformance
    {
        public double PronePercentage { get; set; }
        public int EmailsDeliverd { get; set; }
        public int Failuers { get; set; }
        public int EmailsReports { get; set; }
    }
}
