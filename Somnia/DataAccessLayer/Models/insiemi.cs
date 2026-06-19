using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Insiemi Configuratore
/// </summary>
[PrimaryKey("in_codconf", "in_codinsi", "codditt")]
[Table("insiemi")]
public partial class insiemi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string in_codconf { get; set; } = null!;

    /// <summary>
    /// riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_riga { get; set; }

    /// <summary>
    /// cod. insieme
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string in_codinsi { get; set; } = null!;

    /// <summary>
    /// descr. insieme
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? in_desinsi { get; set; }

    /// <summary>
    /// insieme portante (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string in_portante { get; set; } = null!;

    /// <summary>
    /// insieme a selez. obbligatoria
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string in_obblsel { get; set; } = null!;

    [InverseProperty("insiemi")]
    public virtual ICollection<caselle> caselles { get; set; } = new List<caselle>();

    [ForeignKey("in_codconf, codditt")]
    [InverseProperty("insiemis")]
    public virtual tabconf tabconf { get; set; } = null!;
}
