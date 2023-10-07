using BHW.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.VM
{
    public class UserDashboardVM
    {
        public double RiskScore { get; set; }
        public PhishingPerformance PhishingPerformance { get; set; } = new();
        public TrainingAssignment TrainingAssignment { get; set; } = new();
        public RiskFactor RiskFactor { get; set; } = new();
    }
}
