using BHW.Common.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("CampaignGroups")]
    public class CampaignGroups : BaseEntity
    {
        public Int64 TrainingCategoryId { get; set; }
        public Int64 TrainingCampaignId { get; set; }
    }
}
