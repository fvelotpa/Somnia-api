using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Limiti uso promiscuo (cespiti)
/// </summary>
[Table("tablmup")]
public partial class tablmup
{
    /// <summary>
    /// Cod.limite uso promiscuo
    /// </summary>
    [Key]
    public short tb_codlmup { get; set; }

    /// <summary>
    /// Descr. limite uso promiscuo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_deslmup { get; set; } = null!;

    /// <summary>
    /// Valore del limite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_vallim { get; set; }
}
