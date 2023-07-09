using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("RootDomain")]
    public class RootDomain :    BaseEntity
    {
        public string? RootName { get; set; }
        public int RootType { get; set; }
        public string? RootTypeName { get; set; }
        public int DomainId { get; set; }
    }
}
