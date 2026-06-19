using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di controllo (Q)
/// </summary>
[PrimaryKey("tb_codtcon", "codditt")]
[Table("tabtcon")]
public partial class tabtcon
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tipo controllo
    /// </summary>
    [Key]
    public short tb_codtcon { get; set; }

    /// <summary>
    /// Descr. tipo controllo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_destcon { get; set; } = null!;

    [InverseProperty("tabtcon")]
    public virtual ICollection<camtcon> camtcons { get; set; } = new List<camtcon>();
}
