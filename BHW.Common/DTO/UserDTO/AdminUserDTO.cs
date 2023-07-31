using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.UserDTO
{
    public class AdminUserDTO
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public int GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? Password { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public int Risk { get; set; }
        public bool IsComplete { get; set; }
        public bool SendEmail { get; set; }
    }
}
