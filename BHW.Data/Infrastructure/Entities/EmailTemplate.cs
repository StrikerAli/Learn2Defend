using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities
{
    [Table("EmailTemplate")]
    public class EmailTemplate : BaseEntity
    {
        public string? Title { get; set; }
        public string? Subject { get; set; }
        public int CategoryId { get; set; }
        public string? TemplateString { get; set; }
        public int TemplateTypeId { get; set; }
    }
}
