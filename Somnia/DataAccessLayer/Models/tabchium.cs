using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi di percorso
/// </summary>
[PrimaryKey("tb_codchia", "codditt")]
public partial class tabchium
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. chiave
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codchia { get; set; } = null!;

    /// <summary>
    /// Descr. chiave
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_deschia { get; set; }

    /// <summary>
    /// Effetto su qta impiego DB ? S/N (solo CP3)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_effsuqtai { get; set; } = null!;

    [InverseProperty("tabchium")]
    public virtual ICollection<chiper> chipers { get; set; } = new List<chiper>();
}
