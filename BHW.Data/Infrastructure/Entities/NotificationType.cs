using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("NotificationType")]
    public class NotificationType : BaseEntity
    {
        public string? Name { get; set; }
    }
}
