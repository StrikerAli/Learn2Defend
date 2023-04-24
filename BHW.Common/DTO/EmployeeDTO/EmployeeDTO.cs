using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.EmployeeDTO
{
    public class EmployeeDTO
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public Int64 AdminId { get; set; }
        public bool Status { get; set; }
    }
}
