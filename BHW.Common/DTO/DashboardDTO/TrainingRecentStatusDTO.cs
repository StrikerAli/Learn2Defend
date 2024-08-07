using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.DashboardDTO
{
	public class TrainingRecentStatusDTO
	{
        public string? CampaignId { get; set; }
        public string? CampaignName { get; set; }
        public decimal Value { get; set; }
        public string? ColorClass { get; set; }
    }
}
