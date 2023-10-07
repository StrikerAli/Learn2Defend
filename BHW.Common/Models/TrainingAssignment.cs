using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.Models
{
    public class TrainingAssignment
    {
        public double CompletionPercentage { get; set; }
        public int Completed { get; set; }
        public int InProgress { get; set; }
        public int NoStarted { get; set; }
    }
}
