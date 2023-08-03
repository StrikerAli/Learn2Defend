using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("UserDesignation")]
    public class UserDesignation : BaseEntity
    {
        public string? Name { get; set; } 
    }
}
