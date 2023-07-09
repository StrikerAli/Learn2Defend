using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class RootDomainDTO
    {
        public int Id { get; set; }
        public string? PageName { get; set; }
        public int PageType { get; set; }
        public string? PageTypeName { get; set; }
        public int DomainId { get; set; }
        public string? DomainLink { get; set; }
    }
}
