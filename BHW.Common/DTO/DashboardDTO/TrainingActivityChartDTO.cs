using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.DashboardDTO
{
	public class TrainingActivityChartDTO
	{
		public decimal Completed { get; set; }
        public decimal Inprogress { get; set; }
        public decimal NotStarted { get; set; }
        public decimal PastDue { get; set; }
    }
}
