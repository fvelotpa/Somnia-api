using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_M_PRMPANNO")]
public partial class ZRD_M_PRMPANNO
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int Anno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataVal { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Codart { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? Qta { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal? Valore { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Note { get; set; }
}
