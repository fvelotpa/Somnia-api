using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Def. campi controlli (Q)
/// </summary>
[PrimaryKey("ct_codtcon", "ct_ncampo", "codditt")]
[Table("camtcon")]
public partial class camtcon
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabella parametri aualità lotto (=sottogruppo merc)
    /// </summary>
    [Key]
    public short ct_codtcon { get; set; }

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

    [InverseProperty("camtcon")]
    public virtual ICollection<comtcon> comtcons { get; set; } = new List<comtcon>();

    [ForeignKey("ct_codtcon, codditt")]
    [InverseProperty("camtcons")]
    public virtual tabtcon tabtcon { get; set; } = null!;
}
