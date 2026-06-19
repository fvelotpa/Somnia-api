using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di opportunità (CRM)
/// </summary>
[PrimaryKey("tb_codtopp", "codditt")]
[Table("tabtopp")]
public partial class tabtopp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codic etipo opportunità
    /// </summary>
    [Key]
    public short tb_codtopp { get; set; }

    /// <summary>
    /// Descrizione tipo opportunità
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destopp { get; set; }
}
