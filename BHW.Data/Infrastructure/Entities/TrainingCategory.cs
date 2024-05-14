using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("TrainingCategory")]
    public class TrainingCategory : BaseEntity 
    {
        [Column(TypeName ="varchar(256)")]
        public string? Name { get; set; }
        public bool IsAssessment { get; set; }
    }
}
