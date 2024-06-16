using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("CampaignCategories")]
    public class CampaignCategories : BaseEntity
    {
        public Int64 TrainingCategoryId { get; set; }
        [Column(TypeName ="varchar(256)")]
        public string? CategoryName { get; set; }
        public Int64 TrainingCampaignId { get; set; }
        public bool IsAssignment { get; set; }
    }
}
