using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class PreviewEmailDTO
    {
        public string? From { get; set; }
        public string? ReplyTo { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
    }
}
