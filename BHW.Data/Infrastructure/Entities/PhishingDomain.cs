using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("PhishingDomain")]
    public class PhishingDomain : BaseEntity
    {
        public string? DomainLink { get; set; }
    }
}
