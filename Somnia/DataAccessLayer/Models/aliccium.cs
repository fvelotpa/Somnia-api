using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aliq.diritto annuale C.C.I.A.A.
/// </summary>
[PrimaryKey("ac_codprov", "ac_annoprov")]
public partial class aliccium
{
    /// <summary>
    /// Codice provincia
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string ac_codprov { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short ac_annoprov { get; set; }

    /// <summary>
    /// % di maggiorazione ordinaria
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ac_magord { get; set; }

    /// <summary>
    /// % di maggiorazione speciale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ac_magspe { get; set; }

    [ForeignKey("ac_codprov")]
    [InverseProperty("aliccia")]
    public virtual tabprov ac_codprovNavigation { get; set; } = null!;
}
