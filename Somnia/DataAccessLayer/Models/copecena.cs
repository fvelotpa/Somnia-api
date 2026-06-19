using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella operai / centri di costo assegnati - per budget
/// </summary>
[PrimaryKey("cqc_codcope", "cqc_escomp", "cqc_rev", "cqc_anno", "cqc_mese", "codditt")]
[Table("copecena")]
[Index("cqc_codcena", Name = "copecena_keysec")]
public partial class copecena
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Operaio
    /// </summary>
    [Key]
    public short cqc_codcope { get; set; }

    /// <summary>
    /// cod. esercizio (del budget)
    /// </summary>
    [Key]
    public short cqc_escomp { get; set; }

    /// <summary>
    /// numero revisione
    /// </summary>
    [Key]
    public short cqc_rev { get; set; }

    /// <summary>
    /// anno dell&apos;esercizio
    /// </summary>
    [Key]
    public short cqc_anno { get; set; }

    /// <summary>
    /// mese dell&apos;esercizio
    /// </summary>
    [Key]
    public short cqc_mese { get; set; }

    /// <summary>
    /// centro a cui è assegnato
    /// </summary>
    public short cqc_codcena { get; set; }
}
