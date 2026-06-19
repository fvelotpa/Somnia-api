using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici studi di settore
/// </summary>
[Table("tabsstu")]
[Index("tb_codsstu", Name = "tabsstu_tb_codista", IsUnique = true)]
public partial class tabsstu
{
    /// <summary>
    /// Codice studio di settore
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codsstu { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione studio di settore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_dessstu { get; set; }

    /// <summary>
    /// Limite ricavi per marginalità
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_limric { get; set; }
}
