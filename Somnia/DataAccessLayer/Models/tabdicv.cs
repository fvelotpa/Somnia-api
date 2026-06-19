using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dimesioni ulteriori CA, valori
/// </summary>
[PrimaryKey("tb_coddica", "tb_coddicv", "codditt")]
[Table("tabdicv")]
public partial class tabdicv
{
    /// <summary>
    /// (ditta : vuota, se relativi a livelli 1 )
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicv { get; set; } = null!;

    /// <summary>
    /// Descr.  valore  ca
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desdicv { get; set; }

    /// <summary>
    /// Cod. dimensione ca padre
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicap { get; set; } = null!;

    /// <summary>
    /// valore dimensione padre
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicvp { get; set; } = null!;
}
