using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Riclassif. su sottoconti
/// </summary>
[PrimaryKey("pct_codpcon", "pct_conto", "pct_codtric")]
[Table("anptric")]
public partial class anptric
{
    /// <summary>
    /// cod. p dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string pct_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int pct_conto { get; set; }

    /// <summary>
    /// tipo riclassificazione
    /// </summary>
    [Key]
    public short pct_codtric { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (dare)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? pct_kpcrd { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (avere)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? pct_kpcra { get; set; }

    [ForeignKey("pct_codpcon, pct_conto")]
    [InverseProperty("anptrics")]
    public virtual anagpc anagpc { get; set; } = null!;
}
