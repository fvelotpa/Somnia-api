using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Mastri Contabilita&apos;
/// </summary>
[PrimaryKey("mst_codpcon", "mst_codmast", "mst_codtric")]
[Table("mastric")]
public partial class mastric
{
    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string mst_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice Mastro
    /// </summary>
    [Key]
    public int mst_codmast { get; set; }

    /// <summary>
    /// tipo riclassificazione
    /// </summary>
    [Key]
    public short mst_codtric { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (dare)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? mst_kpcrd { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (avere)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? mst_kpcra { get; set; }

    [ForeignKey("mst_codpcon, mst_codmast")]
    [InverseProperty("mastrics")]
    public virtual tabmast tabmast { get; set; } = null!;
}
