using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi compensi assogg ritenute acc. (Ritenute)
/// </summary>
[Table("tabrtac")]
public partial class tabrtac
{
    /// <summary>
    /// Cod. tipo assoggettamento
    /// </summary>
    [Key]
    public short tb_codrtac { get; set; }

    /// <summary>
    /// Descr. tipo assogg.
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_desrtac { get; set; } = null!;

    /// <summary>
    /// perc. ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perrite { get; set; }

    /// <summary>
    /// perc. del compenso per ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percomp { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string tb_codtrib { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? tb_cau770 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_770d1 { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tb_maxscagl { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prpercom2 { get; set; }
}
