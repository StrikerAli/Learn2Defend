using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("UserActiveCampaign")]
    public class UserActiveCampaign : BaseEntity
    {
        public string? UserEmail { get; set; }
        public int CampaignType { get; set; }
        public string? AssignmentName { get; set; }
        public bool IsComplete { get; set; }
    }
}
