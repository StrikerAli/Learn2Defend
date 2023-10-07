using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PostMarkDTO
{
    public class PostMarkEmailDTO
    {
        public int ErrorCode { get; set; }
        public string? Message { get; set; }
        public string? MessageID { get; set; }
        public string? SubmittedAt { get; set; }
        public string? To { get; set; }
        public string? Bounce { get; set; }
    }
}
