using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella operai / qualifiche prof. per budget
/// </summary>
[PrimaryKey("cq_codcope", "cq_escomp", "cq_rev", "cq_anno", "cq_mese", "codditt")]
[Table("copeqpro")]
public partial class copeqpro
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Operaio
    /// </summary>
    [Key]
    public short cq_codcope { get; set; }

    /// <summary>
    /// cod. esercizio 8anno del budget, di fatto)
    /// </summary>
    [Key]
    public short cq_escomp { get; set; }

    /// <summary>
    /// numero revisione
    /// </summary>
    [Key]
    public short cq_rev { get; set; }

    /// <summary>
    /// anno dell&apos;esercizio
    /// </summary>
    [Key]
    public short cq_anno { get; set; }

    /// <summary>
    /// mese dell&apos;esercizio
    /// </summary>
    [Key]
    public short cq_mese { get; set; }

    /// <summary>
    /// qualifica prof
    /// </summary>
    public short cq_codqpro { get; set; }
}
