using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Accessi operatori per commessa
/// </summary>
[PrimaryKey("cop_commeca", "cop_opnome", "cop_codruaz", "codditt")]
[Table("comop")]
public partial class comop
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id. della commessa
    /// </summary>
    [Key]
    public int cop_commeca { get; set; }

    /// <summary>
    /// nome operatore
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string cop_opnome { get; set; } = null!;

    /// <summary>
    /// Ruolo aziendale
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cop_codruaz { get; set; } = null!;

    [ForeignKey("cop_commeca, codditt")]
    [InverseProperty("comops")]
    public virtual commess commess { get; set; } = null!;
}
