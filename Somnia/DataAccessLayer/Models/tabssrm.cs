using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni release/moduli
/// </summary>
[PrimaryKey("tb_codsspr", "tb_codssre", "tb_codssmo", "codditt")]
[Table("tabssrm")]
public partial class tabssrm
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. prodotto
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string tb_codsspr { get; set; } = null!;

    /// <summary>
    /// id release
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codssre { get; set; } = null!;

    /// <summary>
    /// id modulo
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codssmo { get; set; } = null!;
}
