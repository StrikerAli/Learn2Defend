using BHW.Data.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.AdminModels
{
    [Table("DeliveryStatus")]
    public class DeliveryStatus   : BaseEntity
    {
        public string? Subject { get; set; }
        public string? CampaignId { get; set; }
        public string? MessageId { get; set; }
        public string? Email { get; set; }
        public string? SentAt { get; set; }
        public string? Delivered { get; set; }
        public string? Bounced { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
    }
}
