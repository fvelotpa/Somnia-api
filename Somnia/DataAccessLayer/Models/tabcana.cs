using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Canali di vendita
/// </summary>
[PrimaryKey("tb_codcana", "codditt")]
[Table("tabcana")]
public partial class tabcana
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod.canale
    /// </summary>
    [Key]
    public short tb_codcana { get; set; }

    /// <summary>
    /// Descrizione Canale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descana { get; set; }
}
