using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codart", "tt_magaz", "tt_matric", "tt_fase", "codditt", "tt_lotto", "tt_ubicaz")]
[Table("TTSTMATS")]
public partial class TTSTMAT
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
    public string tt_codart { get; set; } = null!;

    [Key]
    public short tt_magaz { get; set; }

    [Key]
    [StringLength(255)]
    [Unicode(false)]
    public string tt_matric { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_valore { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtacar { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_valcar { get; set; }

    [Key]
    public short tt_fase { get; set; }

    /// <summary>
    /// Desc. taglia (TCO)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tt_destagl { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tt_unmis { get; set; }

    [Key]
    public int tt_lotto { get; set; }

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string tt_ubicaz { get; set; } = null!;
}
