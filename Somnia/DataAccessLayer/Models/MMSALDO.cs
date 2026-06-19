using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mm_codart", "mm_magaz", "mm_cltipo", "mm_clanno", "mm_clnum", "mm_clserie", "mm_clriga", "mm_fase", "codditt")]
[Table("MMSALDO")]
public partial class MMSALDO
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
    public string mm_codart { get; set; } = null!;

    [Key]
    public short mm_magaz { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_cltipo { get; set; } = null!;

    [Key]
    public short mm_clanno { get; set; }

    [Key]
    public int mm_clnum { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_clserie { get; set; } = null!;

    [Key]
    public int mm_clriga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_saldo { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    [Key]
    public short mm_fase { get; set; }
}
