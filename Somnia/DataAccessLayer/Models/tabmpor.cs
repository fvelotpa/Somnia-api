using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modalità di trasporto (CEE)
/// </summary>
[Table("tabmpor")]
public partial class tabmpor
{
    /// <summary>
    /// Cod. modalità di trasporto
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codmpor { get; set; } = null!;

    /// <summary>
    /// Descr. modalità trasporto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmpor { get; set; }
}
