using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("AdminUser")]
    public class AdminUser  : BaseEntity
    {                                           
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public int GroupId { get; set; }
        public string? Password { get; set; }
        public int RoleId { get; set; }
        public int Risk { get; set; }
        public bool IsComplete { get; set; }
        public int AdminId { get; set; }
    }
}
