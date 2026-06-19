using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella qualifiche prof- ore lavorate
/// </summary>
[PrimaryKey("cqc_codqpro", "cqc_escomp", "cqc_rev", "codditt")]
[Table("qprocale")]
public partial class qprocale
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
    /// ore lavorate stabdard per quel livello/qualifica prof (proposta)
    /// </summary>
    public short cqc_orelav { get; set; }
}
