using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Linea/Famiglie in lingua
/// </summary>
[PrimaryKey("tl_codcfam", "tl_codling", "codditt")]
[Table("cfamlin")]
public partial class cfamlin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tl_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descr. Linea in lingua
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tl_descfam { get; set; }
}
