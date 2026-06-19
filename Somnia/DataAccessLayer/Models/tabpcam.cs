using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Piani di campionamento
/// </summary>
[PrimaryKey("tb_codpcam", "codditt")]
[Table("tabpcam")]
public partial class tabpcam
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod.piano di campionamento
    /// </summary>
    [Key]
    public short tb_codpcam { get; set; }

    /// <summary>
    /// Descr. piano di campionamento
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_despcam { get; set; } = null!;

    [InverseProperty("tabpcam")]
    public virtual ICollection<compcam> compcams { get; set; } = new List<compcam>();
}
