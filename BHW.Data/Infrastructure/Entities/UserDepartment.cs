using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("UserDepartment")]
    public class UserDepartment : BaseEntity
    {
        public string? Name { get; set; }
    }
}
