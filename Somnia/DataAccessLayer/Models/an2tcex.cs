using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Consuntivi su sottoconti
/// </summary>
[PrimaryKey("an2_codpcca", "an2_conto", "an2_codtcex")]
[Table("an2tcex")]
[Index("an2_conto", Name = "an2tcex_keysec")]
public partial class an2tcex
{
    /// <summary>
    /// cod. p dei conti CA
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string an2_codpcca { get; set; } = null!;

    /// <summary>
    /// Codice conto CA
    /// </summary>
    [Key]
    public int an2_conto { get; set; }

    /// <summary>
    /// tipo consuntivo
    /// </summary>
    [Key]
    public short an2_codtcex { get; set; }

    /// <summary>
    /// Rif. Piano conti consuntivi (dare)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? an2_kpcrd { get; set; }

    /// <summary>
    /// Rif. Piano conti consuntivi (avere)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? an2_kpcra { get; set; }
}
