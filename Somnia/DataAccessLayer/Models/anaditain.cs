using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dettaglio attività NON ai fini IVA (AA7/9)
/// </summary>
[PrimaryKey("codditt", "ain_anno", "ain_progatt")]
[Table("anaditain")]
public partial class anaditain
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// anno iva
    /// </summary>
    [Key]
    public short ain_anno { get; set; }

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public short ain_progatt { get; set; }

    /// <summary>
    /// Codice attività                 [tabista]
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string ain_acodista { get; set; } = null!;

    /// <summary>
    /// Descrizione Attività Iva
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? ain_desatti { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ain_dtinat { get; set; }

    /// <summary>
    /// Data fine attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ain_dtfiat { get; set; }

    /// <summary>
    /// Se inizio attività speciali : volume d&apos;affari presunto  (mod.AA7/9)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ain_volaffpre { get; set; }
}
