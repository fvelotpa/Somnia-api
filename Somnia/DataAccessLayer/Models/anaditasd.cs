using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : studi-dettaglio unità produttive (x es.con. x sede)
/// </summary>
[PrimaryKey("codditt", "asd_numesco", "asd_numprogr")]
[Table("anaditasd")]
public partial class anaditasd
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero esercizio contabile
    /// </summary>
    [Key]
    public short asd_numesco { get; set; }

    /// <summary>
    /// Progressivo dettaglio luoghi/attività
    /// </summary>
    [Key]
    public short asd_numprogr { get; set; }

    /// <summary>
    /// Descrizione unità produttiva (luogo + attività)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string asd_desunpro { get; set; } = null!;

    /// <summary>
    /// Progressivo sede anagrafica generale
    /// </summary>
    public short asd_coddest { get; set; }

    /// <summary>
    /// Codice attività                  [tabista]
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string asd_ascodatt { get; set; } = null!;

    /// <summary>
    /// Numero progr.rigo all.M di totalizzazione    [anaditasm]
    /// </summary>
    public short asd_progalm { get; set; }
}
