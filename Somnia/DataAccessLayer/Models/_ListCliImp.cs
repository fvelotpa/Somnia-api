using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("_ListCliImp")]
public partial class _ListCliImp
{
    [StringLength(255)]
    public string? CodTpa { get; set; }

    [Column("No#", TypeName = "money")]
    public decimal? No_ { get; set; }

    public double? Conto { get; set; }
}
