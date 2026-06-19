using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella qualif prof / costo standard
/// </summary>
[PrimaryKey("cqc_codqpro", "cqc_escomp", "cqc_rev", "cqc_anno", "cqc_mese", "codditt")]
[Table("qprocost")]
[Index("cqc_costostd", Name = "qprocost_keysec")]
public partial class qprocost
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. qualifica professionale
    /// </summary>
    [Key]
    public short cqc_codqpro { get; set; }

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
    /// costo standard
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cqc_costostd { get; set; }
}
