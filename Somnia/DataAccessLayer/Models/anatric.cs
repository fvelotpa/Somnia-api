using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamenti tra anagr. CFS ditta  e riclasif.
/// </summary>
[PrimaryKey("ant_conto", "ant_codtric", "codditt")]
[Table("anatric")]
public partial class anatric
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// conto di CG
    /// </summary>
    [Key]
    public int ant_conto { get; set; }

    /// <summary>
    /// tipo riclassificazione
    /// </summary>
    [Key]
    public short ant_codtric { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (dare)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ant_kpcrd { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (avere)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ant_kpcra { get; set; }

    [ForeignKey("ant_conto, codditt")]
    [InverseProperty("anatrics")]
    public virtual anagra anagra { get; set; } = null!;
}
