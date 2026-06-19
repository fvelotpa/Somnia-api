using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Stagioni (TCO)
/// </summary>
[PrimaryKey("tb_codstag", "codditt")]
[Table("tabstag")]
public partial class tabstag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice stagione (fino a 9999)
    /// </summary>
    [Key]
    public short tb_codstag { get; set; }

    /// <summary>
    /// Descrizione stagione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desstag { get; set; }

    /// <summary>
    /// Data di inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datini { get; set; }

    /// <summary>
    /// Data di fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datfin { get; set; }
}
