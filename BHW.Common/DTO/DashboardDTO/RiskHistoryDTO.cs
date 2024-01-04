using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.DashboardDTO
{
    public class RiskHistoryDTO
    {
        public List<decimal> Data { get; set; } = new();
        public List<string> Dates { get; set; } = new();
        public decimal RiskCore { get; set; }
    }
}
