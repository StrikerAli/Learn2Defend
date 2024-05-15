using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.TrainingDTO
{
    public class TrainingCategoryDTO
    {
        public Int64 Id { get; set; }
        public string? Name { get; set; }
        public bool IsAssessment { get; set; }
    }
}
