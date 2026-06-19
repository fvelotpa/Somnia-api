using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classi sconto clienti/fornitori
/// </summary>
[PrimaryKey("tb_codcscl", "codditt")]
[Table("tabcscl")]
public partial class tabcscl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice classe sconto
    /// </summary>
    [Key]
    public short tb_codcscl { get; set; }

    /// <summary>
    /// Descrizione classe sconto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descscl { get; set; }
}
