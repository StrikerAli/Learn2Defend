using BHW.Common.Enum;
using BHW.Common.Models;
using BHW.Data.Migrations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    public class PhishingCampaignHistory : BaseEntity
    {
        [Column(TypeName ="varchar(260)")]
        public string? CampaignRowId { get; set; }
        [Column(TypeName ="varchar(max)")]
        public string? Subject { get; set; }
        public DateTime StartedOn { get; set; }
        public int NumberOfUsers { get; set; }
        public decimal PhishProne { get; set; }
        public CampaignStatus Status { get; set; }
    }
}
