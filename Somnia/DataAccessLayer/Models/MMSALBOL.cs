using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("MMSALBOL")]
[Index("mm_progr", Name = "MMSALBOL_mm_progr", IsUnique = true)]
public partial class MMSALBOL
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    [Key]
    public int mm_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    public short mm_magaz { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_cltipo { get; set; } = null!;

    public short mm_clanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mm_clserie { get; set; } = null!;

    public int mm_clnum { get; set; }

    public int mm_clriga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_saldo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? mm_datdoc { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    public short mm_fase { get; set; }
}
