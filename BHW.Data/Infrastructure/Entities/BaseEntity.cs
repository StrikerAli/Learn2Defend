using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Entities;

public class BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Int64 Id { get; set; }
    [AllowNull]
    public Guid RowId { get; set; } = Guid.NewGuid();
    public bool IsDeleted { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public DateTime? DateCreated { get; set; } = DateTime.UtcNow;
    [AllowNull]
    public DateTime? DateUpdated { get; set; }
    [AllowNull]
    public DateTime? DateDeleted { get; set; }
    [AllowNull]
    public Int64 CreatedBy { get; set; }
    [AllowNull]
    public Int64 UpdatedBy { get; set; }
    [AllowNull]
    public Int64 DeletedBy { get; set; }
}

