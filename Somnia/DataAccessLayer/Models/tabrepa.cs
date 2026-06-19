using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Reparti di lavorazione
/// </summary>
[PrimaryKey("tb_codrepa", "codditt")]
[Table("tabrepa")]
public partial class tabrepa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. reparto
    /// </summary>
    [Key]
    public short tb_codrepa { get; set; }

    /// <summary>
    /// descrizione reparto
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desrepa { get; set; }
}
