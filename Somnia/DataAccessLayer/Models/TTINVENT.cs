using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "in_codart", "in_fase", "codditt", "in_magaz")]
[Table("TTINVENT")]
public partial class TTINVENT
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

    [StringLength(255)]
    [Unicode(false)]
    public string? in_desart { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? in_unmis { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_giaini { get; set; }

    [Column(TypeName = "money")]
    public decimal in_vgiaini { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_incdec { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal? in_costo { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? in_val { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_esist { get; set; }

    [Column(TypeName = "money")]
    public decimal in_vesist { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_qtalif { get; set; }

    [Column(TypeName = "money")]
    public decimal in_vqtalif { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal in_ultcos { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_dtulcar { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_perqta { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    [Key]
    public short in_fase { get; set; }

    [Key]
    public short in_magaz { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal in_costo1 { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? in_val1 { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal in_costo2 { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? in_val2 { get; set; }

    [Column(TypeName = "money")]
    public decimal in_vesist1 { get; set; }

    [Column(TypeName = "money")]
    public decimal in_vesist2 { get; set; }
}
