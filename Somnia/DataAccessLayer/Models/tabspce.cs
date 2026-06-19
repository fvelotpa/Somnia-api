using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Specie cespiti (ministeriale)
/// </summary>
[Table("tabspce")]
public partial class tabspce
{
    /// <summary>
    /// cod specie cespiti
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codspce { get; set; } = null!;

    /// <summary>
    /// descr specie cespiti
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desspce { get; set; }

    /// <summary>
    /// gruppo cespiti
    /// </summary>
    public int tb_grce { get; set; }

    /// <summary>
    /// ident. specie
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_idspce { get; set; } = null!;

    [InverseProperty("tb_spceNavigation")]
    public virtual ICollection<tabpuce> tabpuces { get; set; } = new List<tabpuce>();

    [ForeignKey("tb_grce")]
    [InverseProperty("tabspces")]
    public virtual tabgrce tb_grceNavigation { get; set; } = null!;
}
