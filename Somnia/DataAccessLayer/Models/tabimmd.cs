using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Coeff.rivalut.fabbr.tipo D
/// </summary>
[Table("tabimmd")]
public partial class tabimmd
{
    /// <summary>
    /// Codice elemento (anno coefficiente)
    /// </summary>
    [Key]
    public short tb_codimmd { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desimmd { get; set; }

    /// <summary>
    /// Coefficiente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_coeff { get; set; }
}
