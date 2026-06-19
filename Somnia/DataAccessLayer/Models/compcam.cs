using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Range piani di campionamento
/// </summary>
[PrimaryKey("cc_codpcam", "cc_codclaq", "cc_codlivq", "cc_finoaqta", "codditt")]
[Table("compcam")]
public partial class compcam
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// codice del piano
    /// </summary>
    [Key]
    public short cc_codpcam { get; set; }

    /// <summary>
    /// Classe: 1 = I / S-2 / A, 2 =  II / S-3 / B, 3 =  III / S-4 / C
    /// </summary>
    [Key]
    public short cc_codclaq { get; set; }

    /// <summary>
    /// tipo di collaudo : 1 = ridotto, 2 = ordinario, 3 = rinforzato
    /// </summary>
    [Key]
    public short cc_codlivq { get; set; }

    /// <summary>
    /// per lotti al .. (fino a quantità)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cc_finoaqta { get; set; }

    /// <summary>
    /// quantità da controllare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cc_qtadacon { get; set; }

    /// <summary>
    /// numero min difetti per accettazione in deroga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cc_qtaacc { get; set; }

    /// <summary>
    /// numero max difetti per accettazione in deroga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cc_qtarif { get; set; }

    [ForeignKey("cc_codclaq, codditt")]
    [InverseProperty("compcams")]
    public virtual tabclaq tabclaq { get; set; } = null!;

    [ForeignKey("cc_codlivq, codditt")]
    [InverseProperty("compcams")]
    public virtual tablivq tablivq { get; set; } = null!;

    [ForeignKey("cc_codpcam, codditt")]
    [InverseProperty("compcams")]
    public virtual tabpcam tabpcam { get; set; } = null!;
}
