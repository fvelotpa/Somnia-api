using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di esenzione
/// </summary>
[PrimaryKey("tb_codtpes", "tb_anno")]
public partial class tabtpe
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codtpes { get; set; }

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
    public string? tb_destpes { get; set; }
}
