using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Def. campi parametri qualità lotto
/// </summary>
[PrimaryKey("ct_codpqua", "ct_ncampo", "codditt")]
[Table("campqua")]
public partial class campqua
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabella parametri aualità lotto (=sottogruppo merc)
    /// </summary>
    [Key]
    public short ct_codpqua { get; set; }

    /// <summary>
    /// Indice del combo
    /// </summary>
    [Key]
    public short ct_ncampo { get; set; }

    /// <summary>
    /// Descr. campo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ct_descamp { get; set; }

    /// <summary>
    /// Tipo di campo (7=double, 8=data 10=stringa 20=combo)
    /// </summary>
    public short ct_tipcamp { get; set; }

    [InverseProperty("campqua")]
    public virtual ICollection<compqua> compquas { get; set; } = new List<compqua>();

    [ForeignKey("ct_codpqua, codditt")]
    [InverseProperty("campquas")]
    public virtual tabpqua tabpqua { get; set; } = null!;
}
