using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati fiscali annuali (Genesys) dei comuni
/// </summary>
[PrimaryKey("tb_coddcge", "tb_anno")]
[Table("tabdcge")]
public partial class tabdcge
{
    /// <summary>
    /// Cod. Comune (cod. fisc)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_coddcge { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// [T30121] % addizionale comunale Irpef
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_gealicom { get; set; }

    /// <summary>
    /// [TE0121] 0=aliq.pertinenze come 1&apos; casa 1=no
    /// </summary>
    public short tb_geflper { get; set; }

    /// <summary>
    /// [           ] 0=non applica deduz.ici se resid.estero 1=si
    /// </summary>
    public short tb_geflest { get; set; }

    /// <summary>
    /// [T10121] c/c postale per bollettini ICI
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_geccici { get; set; }

    /// <summary>
    /// [T36P03] detrazione 1&apos; casa se diversa da standard
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_gedetpri { get; set; }

    /// <summary>
    /// [T36C01] % abitazione principale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_gealipri { get; set; }

    /// <summary>
    /// [T36C02] % ordinaria
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_gealiord { get; set; }

    /// <summary>
    /// [           ] versamento ICI su modello F24 (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gevf24 { get; set; } = null!;
}
