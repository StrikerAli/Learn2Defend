using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("CampaignNotifications")]
    public class CampaignNotifications  : BaseEntity
    {
        public Int64 NotificationTypeId { get; set; }
        public Int64 NotificationTemplateId { get; set; }
        public Int64 TrainingCampaignId { get; set; }
    }
}
