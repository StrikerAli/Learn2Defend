using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    public class UserPhishingReport : BaseEntity
    {
        [Column(TypeName = "varchar(200)")]
        public string? UserRowId { get; set; }
        [Column(TypeName ="varchar(50)")]
        public string? FullName { get; set; }
        [Column(TypeName ="varchar(50)")]
        public string? Email { get; set; }
        public int AdminId { get; set; }
        [Column(TypeName ="varchar(200)")]
        public string? CampaignId { get; set; }
        [Column(TypeName = "varchar(200)")]
        public string? CampaignHistoryRowId { get; set; }
        public bool Deliverd { get; set; }
        public bool Click { get; set; }
        public bool Opened { get; set; }
        public bool Reply { get; set; }
        public bool QRCodesScanned { get; set; }
        public bool AttachmentOpend { get; set; }
        public bool Macro { get; set; }
        public bool DataEntered { get; set; }
        public bool CallBack { get; set; }
        public bool CallBackDataEntered { get; set; }
        public bool Reported { get; set; }
        public bool Bounced { get; set; }
        public string? AnchorLink { get; set; }
        public string? Browser { get; set; }
    }
}
