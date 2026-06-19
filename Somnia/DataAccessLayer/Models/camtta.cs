using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Def. campi tipo task
/// </summary>
[PrimaryKey("ct_codttas", "ct_ncampo", "codditt")]
public partial class camtta
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabella tipo task
    /// </summary>
    [Key]
    public short ct_codttas { get; set; }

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

    [InverseProperty("camtta")]
    public virtual ICollection<comtta> comtta { get; set; } = new List<comtta>();

    [ForeignKey("ct_codttas, codditt")]
    [InverseProperty("camtta")]
    public virtual tabtta tabtta { get; set; } = null!;
}
