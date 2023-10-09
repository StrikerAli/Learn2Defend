using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.NotificationDTO
{
    public class AdminNotifyDTO
    {
        public long NotifyTypeId { get; set; }
        public string? NotifyTemplateString { get; set; }
        public string? LogoUrl { get; set; }
        public long UniqueId { get; set; }
    }
}
