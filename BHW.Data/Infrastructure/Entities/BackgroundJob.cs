using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("BackgroundJob")]
    public class BackgroundJob : BaseEntity
    {
        public int UserId { get; set; }
        public int ModuleType { get; set; }
        public string? CampaignUniqueId { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsSend { get; set; }
    }
}
