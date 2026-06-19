using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Schema Budget
/// </summary>
[PrimaryKey("pb_tipork", "pb_riga", "codditt")]
[Table("probudget")]
public partial class probudget
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pb_tipork { get; set; } = null!;

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pb_riga { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string pb_subcommeca { get; set; } = null!;

    /// <summary>
    /// Conto
    /// </summary>
    public int pb_conto { get; set; }

    /// <summary>
    /// Origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pb_origine { get; set; }

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_darave { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pb_unmis { get; set; }

    /// <summary>
    /// Da ribaltare (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_ribalt { get; set; } = null!;

    /// <summary>
    /// Solo ribaltamento (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_solorib { get; set; } = null!;
}
