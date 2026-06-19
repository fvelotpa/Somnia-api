using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi varianti predefinite (art. a var.)
/// </summary>
[PrimaryKey("tb_codvari", "codditt")]
[Table("tabvari")]
public partial class tabvari
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tipo variante
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codvari { get; set; } = null!;

    /// <summary>
    /// Descr. tipo variante
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desvari { get; set; }

    /// <summary>
    /// Lunghezza
    /// </summary>
    public short tb_lung { get; set; }

    [InverseProperty("tabvari")]
    public virtual ICollection<valvari> valvaris { get; set; } = new List<valvari>();
}
