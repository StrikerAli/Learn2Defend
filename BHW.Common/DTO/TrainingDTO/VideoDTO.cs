using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.TrainingDTO
{
    public class VideoDTO
    {
        public int Id { get; set; }
        public string? VimeoId { get; set; }
        public int VideoCategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? VideoLink { get; set; }
        public string? VideoTitle { get; set; }
        public string? TimeDuration { get; set; }
        public string? VideoDescription { get; set; }
        public string? PlanType { get; set; }
    }
}
