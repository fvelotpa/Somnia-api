using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Stato di esenzione
/// </summary>
[PrimaryKey("tb_codstes", "tb_anno")]
public partial class tabste
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codstes { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desstes { get; set; }
}
