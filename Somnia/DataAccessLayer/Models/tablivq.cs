using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Livelli di controllo (Q)
/// </summary>
[PrimaryKey("tb_codlivq", "codditt")]
[Table("tablivq")]
public partial class tablivq
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod.livello controllo
    /// </summary>
    [Key]
    public short tb_codlivq { get; set; }

    /// <summary>
    /// Descr. livello di controllo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_deslivq { get; set; } = null!;

    [InverseProperty("tablivq")]
    public virtual ICollection<compcam> compcams { get; set; } = new List<compcam>();
}
