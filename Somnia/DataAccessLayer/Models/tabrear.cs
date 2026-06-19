using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Reparti articoli
/// </summary>
[PrimaryKey("codditt", "tb_codrear")]
[Table("tabrear")]
public partial class tabrear
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. reparto articolo
    /// </summary>
    [Key]
    public short tb_codrear { get; set; }

    /// <summary>
    /// descrizione reparto articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desrear { get; set; }
}
