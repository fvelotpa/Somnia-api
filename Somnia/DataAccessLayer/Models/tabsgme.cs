using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sottogruppi Merceologici
/// </summary>
[PrimaryKey("tb_codsgme", "codditt")]
[Table("tabsgme")]
public partial class tabsgme
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. sottogruppo Merc.
    /// </summary>
    [Key]
    public short tb_codsgme { get; set; }

    /// <summary>
    /// Descrizione Sottogruppo merceologico
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_dessgme { get; set; }

    /// <summary>
    /// Cod. gruppo merceolog.
    /// </summary>
    public short tb_codgrupm { get; set; }

    /// <summary>
    /// Nome file immagine
    /// </summary>
    [StringLength(50)]
    public string? tb_immagine { get; set; }
}
