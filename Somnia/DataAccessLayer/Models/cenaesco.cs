using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// dati centro di colsto /anno
/// </summary>
[PrimaryKey("cee_codcena", "cee_escomp", "cee_rev", "codditt")]
[Table("cenaesco")]
[Index("cee_codcena", Name = "cenaesco_bu_codcena")]
[Index("cee_escomp", Name = "cenaesco_bu_escomp")]
public partial class cenaesco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Centro
    /// </summary>
    [Key]
    public short cee_codcena { get; set; }

    /// <summary>
    /// Esercizio
    /// </summary>
    [Key]
    public short cee_escomp { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    [Key]
    public short cee_rev { get; set; }

    /// <summary>
    /// ordinamento
    /// </summary>
    public short cee_ordin { get; set; }

    /// <summary>
    /// cod. operaio operatore controllo gestione
    /// </summary>
    public short cee_copecoge { get; set; }

    /// <summary>
    /// cod. operaio operatore del centro
    /// </summary>
    public short cee_copeoper { get; set; }

    /// <summary>
    /// cod. operaio operatore. resp. del centro
    /// </summary>
    public short cee_coperesp { get; set; }
}
