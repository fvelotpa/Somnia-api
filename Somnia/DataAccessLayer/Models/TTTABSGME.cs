using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codsgme", "codditt")]
[Table("TTTABSGME")]
public partial class TTTABSGME
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    /// Descr gruppo m. associato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desgrupm { get; set; }
}
