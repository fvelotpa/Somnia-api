using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_commeca", "tt_codcfam", "tt_codart", "tt_codmaga", "tt_rtipork", "tt_rcodpadre", "tt_rcodfigli", "tt_rcodlavo", "tt_rcodcent")]
[Table("TTPCCOR")]
public partial class TTPCCOR
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice commessa
    /// </summary>
    [Key]
    public int tt_commeca { get; set; }

    /// <summary>
    /// Codice famiglia
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tt_codcfam { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    /// <summary>
    /// Codice magazzino
    /// </summary>
    [Key]
    public short tt_codmaga { get; set; }

    /// <summary>
    /// Tipo di origine dati &apos;M&apos;=materiale, &apos;L&apos;=lavorazioni
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_rtipork { get; set; } = null!;

    /// <summary>
    /// Codice articolo padre
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_rcodpadre { get; set; } = null!;

    /// <summary>
    /// Codice articolo figlio
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_rcodfigli { get; set; } = null!;

    /// <summary>
    /// Codice lavorazione
    /// </summary>
    [Key]
    public short tt_rcodlavo { get; set; }

    /// <summary>
    /// Codice centro
    /// </summary>
    [Key]
    public short tt_rcodcent { get; set; }

    /// <summary>
    /// Unità di misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_ump { get; set; } = null!;

    /// <summary>
    /// Quantità prevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_oquant { get; set; }

    /// <summary>
    /// Valore prevista
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_ovalore { get; set; }

    /// <summary>
    /// Tempo prevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_otempo { get; set; }

    /// <summary>
    /// Quantità a consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_mquant { get; set; }

    /// <summary>
    /// Valore a consuntivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_mvalore { get; set; }

    /// <summary>
    /// Tempo a consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_mtempo { get; set; }

    /// <summary>
    /// Quantità a consuntivo+inevasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_cquant { get; set; }

    /// <summary>
    /// Valore a consuntivo+inevasa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_cvalore { get; set; }

    /// <summary>
    /// Tempo a consuntivo+inevasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ctempo { get; set; }

    /// <summary>
    /// Quantità a consuntivo+inevasa-prevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_dquant { get; set; }

    /// <summary>
    /// Valore a consuntivo+inevasa-prevista
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_dvalore { get; set; }

    /// <summary>
    /// Tempo a consuntivo+inevasa-prevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_dtempo { get; set; }
}
