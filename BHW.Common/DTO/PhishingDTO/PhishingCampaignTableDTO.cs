using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
	public class PhishingCampaignTableDTO
	{
		public Int64 Id { get; set; }
		public Guid RowId { get; set; } = Guid.NewGuid();

		public string? Name { get; set; } = string.Empty;
		public string? GroupIdList { get; set; } = string.Empty;

		public DateTime StartDate { get; set; }
		public decimal Phishprone { get; set; }
		public int Progress { get; set; }
		public CampaignStatus Status { get; set; }
        public int TrackDays { get; set; }
        public string? TrackPeriod { get; set; }
    }
}
