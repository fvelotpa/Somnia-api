using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Direttive (TCO)
/// </summary>
[PrimaryKey("tb_coddire", "codditt")]
[Table("tabdire")]
public partial class tabdire
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice direttiva
    /// </summary>
    [Key]
    public short tb_coddire { get; set; }

    /// <summary>
    /// Descrizione direttiva
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_desdire { get; set; }
}
