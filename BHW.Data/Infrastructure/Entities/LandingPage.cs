using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("LandingPage")]
    public class LandingPage  : BaseEntity
    {
        public string? PageName { get; set; }
        public int PageType { get; set; }
        public int DomainId { get; set; }


    }
}
