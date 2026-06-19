using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi logistici
/// </summary>
[PrimaryKey("tb_codgrlo", "codditt")]
[Table("tabgrlo")]
public partial class tabgrlo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice gruppo logistico
    /// </summary>
    [Key]
    public int tb_codgrlo { get; set; }

    /// <summary>
    /// Descrizione gruppo logistico
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desgrlo { get; set; }
}
