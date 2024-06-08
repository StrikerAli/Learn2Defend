using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.TrainingDTO
{
    public class TrainingCampaignDTO
    {
        public long Id { get; set; }
        public string? RowId { get; set; }
        public string? Name { get; set; }
        public string? Groups { get; set; }
        public string? Contents { get; set; }
        public decimal Progress { get; set; }
        public CampaignStatus Status { get; set; }
    }
}
