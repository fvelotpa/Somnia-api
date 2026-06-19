using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aree di contab. analitica
/// </summary>
[PrimaryKey("tb_codarea", "codditt")]
[Table("tabarea")]
public partial class tabarea
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Area
    /// </summary>
    [Key]
    public short tb_codarea { get; set; }

    /// <summary>
    /// Descrizione area
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desarea { get; set; }

    /// <summary>
    /// Cod. raggrupp. aree per stampe
    /// </summary>
    public short tb_codgrar { get; set; }
}
