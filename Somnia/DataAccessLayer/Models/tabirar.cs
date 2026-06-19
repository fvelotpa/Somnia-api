using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aliq.Irap disposiz.regionali
/// </summary>
[PrimaryKey("tb_codirar", "tb_anno")]
[Table("tabirar")]
public partial class tabirar
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codirar { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desirar { get; set; }

    /// <summary>
    /// Aliquota
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliq { get; set; }

    /// <summary>
    /// Codice effettivo da esporre su modello
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_codeff { get; set; }

    /// <summary>
    /// Aliquota agricola (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_agric { get; set; } = null!;
}
