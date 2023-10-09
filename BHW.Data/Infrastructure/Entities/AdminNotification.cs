using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("AdminNotification")]
    public class AdminNotification   : BaseEntity
    {
        public int AdminId { get; set; }
        public string? CampaignUniqueId { get; set; }
        public int CampaignType { get; set; }
        public string? CampaignName { get; set; }
        public DateTime EndDate { get; set; }
        public string? NotifyTemplateString { get; set; }
        public bool IsSend { get; set; }
        public string? LogoUrl { get; set; }
        public long NotifyTypeId { get; set; }
        public long UniqueId { get; set; }
    }
}
