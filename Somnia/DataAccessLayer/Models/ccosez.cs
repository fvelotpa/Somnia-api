using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella di definizione delle Sezioni dei Modelli per pratiche CCIAA
/// </summary>
[PrimaryKey("ccs_modb", "ccs_coordx", "ccs_prog")]
[Table("ccosez")]
public partial class ccosez
{
    /// <summary>
    /// Identificativo del Modello Base (Coordinata X)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ccs_modb { get; set; } = null!;

    /// <summary>
    /// Identificativo del Modello Aggiuntivo (Coordinata X = 0 per i Modelli Base)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ccs_coordx { get; set; } = null!;

    /// <summary>
    /// Progressivo di ordinamento della Sezione ( = 0 se non esistono sezioni)
    /// </summary>
    [Key]
    public short ccs_prog { get; set; }

    /// <summary>
    /// Descrizione della Sezione
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string? ccs_desc { get; set; }

    /// <summary>
    /// Elenco dei Riquadri Ammessi della Sezione (separati da &quot;/&quot;. O = Obbligatorio; F = Facoltativo)
    /// </summary>
    [StringLength(128)]
    [Unicode(false)]
    public string? ccs_riqam { get; set; }
}
