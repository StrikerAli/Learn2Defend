using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("RefreshToken")]
    public class RefreshToken : BaseEntity
    {
        public string? Token { get; set; }
        public DateTime Expires { get; set; }
        public string? UserName { get; set; }
    }
}
