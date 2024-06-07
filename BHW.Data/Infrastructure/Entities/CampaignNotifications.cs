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
        public int SendReminderDays { get; set; } = 3;
        public int ReSendReminderDays { get; set; } = 3;
        public bool IsResendReminder { get; set; } = false;
        public Int64 UserNotifyTemplateId { get; set; }
        public Int64 ManagerNotifyTemplateId { get; set; }
        public Int64 AdminNotifyTemplateId { get; set; }
        public Int64 TrainingCampaignId { get; set; }
        public bool IsUser { get; set; }
        public bool IsManager { get; set; }
        public bool IsAdmin { get; set; }
    }
}
