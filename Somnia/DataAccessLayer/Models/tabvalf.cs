using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valut. sintetica fornitori
/// </summary>
[PrimaryKey("tb_codvalf", "codditt")]
[Table("tabvalf")]
public partial class tabvalf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. classe forn (valut. fornitore)
    /// </summary>
    [Key]
    public short tb_codvalf { get; set; }

    /// <summary>
    /// Descr. classe forn (valut. fornitore)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_desvalf { get; set; } = null!;

    /// <summary>
    /// Punt. minimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_puntmin { get; set; }

    /// <summary>
    /// Punt. massimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_puntmax { get; set; }
}
