using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella asp. esteriore dei beni
/// </summary>
[PrimaryKey("tb_codaspe", "codditt")]
[Table("tabaspe")]
public partial class tabaspe
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Categoria
    /// </summary>
    [Key]
    public short tb_codaspe { get; set; }

    /// <summary>
    /// Descrizione Categoria
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desaspe { get; set; }
}
