using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.AdminModels
{
    public class DeliveryStatusModel
    {
        public string Subject { get; set; }
        public string SentAt { get; set; }
        public string Delivered { get; set; }
        public string Bounced { get; set; }
        public string Reason { get; set; }
    }
}
