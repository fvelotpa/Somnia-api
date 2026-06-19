using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati rappresentanti
/// </summary>
[PrimaryKey("codditt", "dr_numprogr")]
[Table("anaditdr")]
public partial class anaditdr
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
    public short dr_numprogr { get; set; }

    /// <summary>
    /// Numero progressivo anagrafica generale
    /// </summary>
    public int? dr_proanagr { get; set; }

    /// <summary>
    /// Codice carica                                               [tabrapp]
    /// </summary>
    public short? dr_codtbcar { get; set; }

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dr_dtinival { get; set; }

    /// <summary>
    /// Data fine   validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dr_dtfinval { get; set; }

    /// <summary>
    /// Professione abituale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string dr_professio { get; set; } = null!;

    /// <summary>
    /// Data nomina curatore fallimentare/commissario liquidatore
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dr_dtnomcur { get; set; }
}
