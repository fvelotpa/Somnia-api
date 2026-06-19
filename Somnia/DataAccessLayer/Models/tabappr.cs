using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Approvvigionatori di magazzino
/// </summary>
[PrimaryKey("tb_codappr", "codditt")]
[Table("tabappr")]
public partial class tabappr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice approvvigionatore
    /// </summary>
    [Key]
    public short tb_codappr { get; set; }

    /// <summary>
    /// Descrizione approvvigionatore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desappr { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_appremail { get; set; }
}
