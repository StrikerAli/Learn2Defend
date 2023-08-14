using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.PhishingDTO
{
    public class AdminPhishingDTO
    {
        public Int64 Id { get; set; }
        public string? PhishingUniqueId { get; set; }
        public Int64 AdminUserID { get; set; }
        public Int64 CategoryId { get; set; }
        public Int64 DomainId { get; set; }
        public Int64 RootDomainId { get; set; }
        public string? CategoryName { get; set; }
        public Int64 TemplateId { get; set; }
        public string? TemplateTitle { get; set; }
        public bool Random { get; set; }
        public bool IsSchedule { get; set; }
        public DateTime? StartDate { get; set; } = DateTime.Now;
        public DateTime? ExpiryDate { get; set; } = DateTime.Now;
        public string? Emails { get; set; } = string.Empty;
        public string? CSVFILE { get; set; } = string.Empty;
        public bool AllowSubmission { get; set; }
        public bool AllUsers { get; set; }
        public List<long> Groups { get; set; } = new List<long>();
        public long AdminNotifyId { get; set; }
    }
}
