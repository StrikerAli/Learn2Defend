using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.UserDTO
{
    public class ImportUserDTO
    {
        public string? Emails { get; set; } = string.Empty;
        public string? CSVFILE { get; set; } = string.Empty;
    }
}
