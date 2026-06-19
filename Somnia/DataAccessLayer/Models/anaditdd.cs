using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati dichiarante
/// </summary>
[PrimaryKey("codditt", "dd_numprogr")]
[Table("anaditdd")]
public partial class anaditdd
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero progressivo
    /// </summary>
    [Key]
    public short dd_numprogr { get; set; }

    /// <summary>
    /// Numero progressivo anagrafica generale
    /// </summary>
    public int? dd_proanagr { get; set; }

    /// <summary>
    /// Codice carica                                              [tabdich]
    /// </summary>
    public short? dd_codtbcar { get; set; }

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dd_dtinival { get; set; }

    /// <summary>
    /// Data fine   validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dd_dtfinval { get; set; }

    /// <summary>
    /// Professione abituale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string dd_professio { get; set; } = null!;

    /// <summary>
    /// Data inizio procedura concorsuale/data decesso contribuente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dd_dtinipcon { get; set; }

    /// <summary>
    /// Data fine   procedura concorsuale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dd_dtfinpcon { get; set; }

    /// <summary>
    /// Procedura concorsuale non terminata ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_flpronot { get; set; } = null!;

    /// <summary>
    /// Presentazione dichiarazione art. 74 c.1 ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_flprefall { get; set; } = null!;

    /// <summary>
    /// Data nomina curatore fallimentare/commissario liquidatore
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dd_dtnomcur { get; set; }

    /// <summary>
    /// Codice fiscale società dichiarante
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string dd_dtcodfsd { get; set; } = null!;
}
