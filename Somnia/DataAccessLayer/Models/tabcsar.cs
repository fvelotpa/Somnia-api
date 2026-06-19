using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classi sconto articoli
/// </summary>
[PrimaryKey("tb_codcsar", "codditt")]
[Table("tabcsar")]
public partial class tabcsar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice classe sconto
    /// </summary>
    [Key]
    public int tb_codcsar { get; set; }

    /// <summary>
    /// Descrizione classe sconto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descsar { get; set; }
}
