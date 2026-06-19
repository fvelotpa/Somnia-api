using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella classi qualità
/// </summary>
[PrimaryKey("tb_codclaq", "codditt")]
[Table("tabclaq")]
public partial class tabclaq
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod.classe qualità
    /// </summary>
    [Key]
    public short tb_codclaq { get; set; }

    /// <summary>
    /// Descr. classe qualità
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_desclaq { get; set; } = null!;

    [InverseProperty("tabclaq")]
    public virtual ICollection<compcam> compcams { get; set; } = new List<compcam>();
}
