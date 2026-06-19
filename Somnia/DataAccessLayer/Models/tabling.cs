using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Lingue estere
/// </summary>
[Table("tabling")]
public partial class tabling
{
    /// <summary>
    /// Codice Lingua
    /// </summary>
    [Key]
    public short tb_codling { get; set; }

    /// <summary>
    /// Descrizione lingua
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desling { get; set; }

    [InverseProperty("ax_codvaluNavigation")]
    public virtual ICollection<artval> artvals { get; set; } = new List<artval>();
}
