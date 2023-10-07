using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PostMarkDTO
{
    public class PostMarkResponseDTO
    {
        public string? MessageId { get; set; }
        public string? MessageStatus { get; set; }
        public string? Subject { get; set; }
        public string? ToEmail { get; set; }
        public string? Description { get; set; }
        public string? SentAt { get; set; }
        public string? DeliverdAt { get; set; }
    }
}
