using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Parametri qualità lotto
/// </summary>
[PrimaryKey("tb_codpqua", "codditt")]
[Table("tabpqua")]
public partial class tabpqua
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. sottogruppo
    /// </summary>
    [Key]
    public short tb_codpqua { get; set; }

    /// <summary>
    /// Niente (sarebbe la descr. del sottogruppo)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_despqua { get; set; } = null!;

    [InverseProperty("tabpqua")]
    public virtual ICollection<campqua> campquas { get; set; } = new List<campqua>();
}
