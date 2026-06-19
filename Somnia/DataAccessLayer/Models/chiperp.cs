using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi person. Configuratore
/// </summary>
[PrimaryKey("cp_codchip", "cp_valchip", "codditt")]
[Table("chiperp")]
public partial class chiperp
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
    public string cp_codchip { get; set; } = null!;

    /// <summary>
    /// val. chiave
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string cp_valchip { get; set; } = null!;

    /// <summary>
    /// Descr. val chiave
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? cp_desvalchip { get; set; }
}
