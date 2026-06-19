using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Mod. di trasporto in lingua
/// </summary>
[PrimaryKey("tl_codport", "tl_codling", "codditt")]
[Table("portlin")]
public partial class portlin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. porto
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tl_codport { get; set; } = null!;

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descrizione porto
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tl_desport { get; set; }
}
