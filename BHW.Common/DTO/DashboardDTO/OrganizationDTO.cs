using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.DashboardDTO
{
	public class OrganizationDTO
	{
        public decimal PhishingRisk { get; set; }
        public decimal TrainingRisk { get; set; }
        public decimal AssessmentRisk { get; set; }
        public decimal OverallRisk { get; set; }
        public decimal PhishingGrowth { get; set; }
        public decimal TrainingGrowth { get; set; }
        public decimal AssessmentGrowth { get; set; }
        public decimal OverallGrowth { get; set; }
        public bool PhishingLevel { get; set; }
        public bool TrainingLevel { get; set; }
        public bool AssessmentLevel { get; set; }
        public bool OverallLevel { get; set; }
    }
}
