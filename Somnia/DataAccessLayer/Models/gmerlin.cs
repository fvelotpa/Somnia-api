using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi Merceologici in lingua
/// </summary>
[PrimaryKey("tl_codgmer", "tl_codling", "codditt")]
[Table("gmerlin")]
public partial class gmerlin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. gruppo merceologico
    /// </summary>
    [Key]
    public short tl_codgmer { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descrizione Gruppo Merceologico in lingua
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tl_desgmer { get; set; }
}
