using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi di percorso
/// </summary>
[PrimaryKey("tb_codchip", "codditt")]
[Table("tabchip")]
public partial class tabchip
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. chiave
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codchip { get; set; } = null!;

    /// <summary>
    /// Descr. chiave
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_deschip { get; set; }

    /// <summary>
    /// Effetto su qta impiego DB ? S/N (solo CP3)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_effsuqtai { get; set; } = null!;

    /// <summary>
    /// Obbligo di valori numerici ? S/N (solo CP3)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obbnum { get; set; } = null!;
}
