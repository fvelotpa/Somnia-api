using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "in_codart", "in_anno", "in_fase", "codditt", "in_magaz")]
[Table("TTINVEN2")]
public partial class TTINVEN2
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string in_codart { get; set; } = null!;

    [Key]
    public short in_anno { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? in_esist { get; set; }

    [Column(TypeName = "money")]
    public decimal? in_valore { get; set; }

    [Column(TypeName = "money")]
    public decimal? in_valdelta { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? in_qtadelta { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? in_tipval { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? in_residuo { get; set; }

    [Column(TypeName = "money")]
    public decimal? in_vresiduo { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    [Key]
    public short in_fase { get; set; }

    [Key]
    public short in_magaz { get; set; }
}
