using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class EmailTemplateDTO
    {
        public Int64 Id { get; set; }
        public string? Title { get; set; }
        public string? Subject { get; set; }
        public Int64 CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? TemplateString { get; set; }
        public int TemplateTypeId { get; set; }
    }
}
