using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("PhishingRecord")]
    public class PhishingRecord  :BaseEntity
    {
        public int EmployeeId { get; set; }
        public string? EmployeeEmail { get; set; }
        public string? FullName { get; set; }
        public string? PhishingUniqueId { get; set; }
        public string? UserUniqueId { get; set; }
        public string? Link { get; set; }
        public string? EmailTemplate { get; set; }
        public Int64 AdminId { get; set; }
        public bool IsDeliverd { get; set; }
        public bool Bounced { get; set; }
        public string? MessageId { get; set; }
        public bool IsClick { get; set; }
    }
}
