using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi cespiti (ministeriale)
/// </summary>
[Table("tabgrce")]
public partial class tabgrce
{
    /// <summary>
    /// cod gruppo cespiti
    /// </summary>
    [Key]
    public int tb_codgrce { get; set; }

    /// <summary>
    /// descr gruppo cespiti
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desgrce { get; set; }

    [InverseProperty("tb_grceNavigation")]
    public virtual ICollection<tabspce> tabspces { get; set; } = new List<tabspce>();
}
