using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.CommonDTO
{
    public class CampaignsProgressDTO
    {
        public int Total { get; set; } = 1;
        public int Complete { get; set; }
        public int Inprgress { get; set; }
        public int Incomplete { get; set; }
    }
}
