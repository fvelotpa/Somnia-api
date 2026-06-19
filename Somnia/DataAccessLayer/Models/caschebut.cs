using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Schema Budget CA2, testata
/// </summary>
[PrimaryKey("pbt_codgrua", "pbt_tipork", "pbt_coddica", "pbt_codtcdc", "pbt_escompg", "pbt_rev")]
[Table("caschebut")]
[Index("pbt_escompg", Name = "caschebut_keysec")]
public partial class caschebut
{
    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    [Key]
    public short pbt_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pbt_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregazione budget (tabdica)
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string pbt_coddica { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo/ecc per applic. schema (ad un  un tipologia solo uno schema, a parità di esercizio revisione)
    /// </summary>
    [Key]
    public short pbt_codtcdc { get; set; }

    /// <summary>
    /// Esercizio gruppo
    /// </summary>
    [Key]
    public short pbt_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    [Key]
    public short pbt_rev { get; set; }

    /// <summary>
    /// descrizione schema budget
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string pbt_descr { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? pbt_note { get; set; }
}
