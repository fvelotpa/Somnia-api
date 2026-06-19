using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ore marcatempo
/// </summary>
[Table("oresol")]
public partial class oresol
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo autom.
    /// </summary>
    [Key]
    public int os_progr { get; set; }

    /// <summary>
    /// cod. operaio
    /// </summary>
    public short os_codcope { get; set; }

    /// <summary>
    /// data
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime os_data { get; set; }

    /// <summary>
    /// ore lavorate (HH,DDDD)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal os_ore { get; set; }

    /// <summary>
    /// ore lavorate (HH,MMSS)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal os_oreo { get; set; }
}
