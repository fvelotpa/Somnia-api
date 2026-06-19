using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classi provv. articoli
/// </summary>
[PrimaryKey("tb_codcpar", "codditt")]
[Table("tabcpar")]
public partial class tabcpar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice classe provv.
    /// </summary>
    [Key]
    public short tb_codcpar { get; set; }

    /// <summary>
    /// Descrizione classe provv
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descpar { get; set; }
}
