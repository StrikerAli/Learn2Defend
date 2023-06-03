using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("Video")]
    public class Video : BaseEntity
    {
        public int VideoCategoryId  { get; set; }
        public string? VimeoId { get; set; }
        public string? VideoLink { get; set; }
        public string? VideoTitle { get; set; }
        public string? TimeDuration { get; set; }
        public string? VideoDescription { get; set;}
        public string? PlanType { get; set; }
    }
}
