using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sottogruppi Merceologici in lingua
/// </summary>
[PrimaryKey("tl_codsgme", "tl_codling", "codditt")]
[Table("sgmelin")]
public partial class sgmelin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. sottogruppo Merc.
    /// </summary>
    [Key]
    public short tl_codsgme { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descrizione Sottogruppo merceologico
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tl_dessgme { get; set; }
}
