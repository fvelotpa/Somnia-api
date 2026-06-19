using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classi Provv. clienti
/// </summary>
[PrimaryKey("tb_codcpcl", "codditt")]
[Table("tabcpcl")]
public partial class tabcpcl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice classe provv.
    /// </summary>
    [Key]
    public short tb_codcpcl { get; set; }

    /// <summary>
    /// Descrizione classe provv
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descpcl { get; set; }
}
