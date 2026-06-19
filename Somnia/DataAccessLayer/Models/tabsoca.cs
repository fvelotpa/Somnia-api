using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici qualifica soci società
/// </summary>
[PrimaryKey("tb_codsoca", "tb_anno")]
[Table("tabsoca")]
public partial class tabsoca
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codsoca { get; set; } = null!;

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
    public string? tb_dessoca { get; set; }
}
