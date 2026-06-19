using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codstat", "tb_datini")]
[Table("tabaliq")]
public partial class tabaliq
{
    /// <summary>
    /// Codice Stato
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tb_codstat { get; set; } = null!;

    /// <summary>
    /// Data inizio
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tb_datini { get; set; }

    /// <summary>
    /// Data di fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datfin { get; set; }

    /// <summary>
    /// Aliquota normale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqnorm { get; set; }

    /// <summary>
    /// Aliquota ridotta minima
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqridmin { get; set; }

    /// <summary>
    /// Aliquota ridotta massima
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqridmax { get; set; }

    /// <summary>
    /// Aliquota agevolata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqagev { get; set; }

    /// <summary>
    /// Aliquota speciale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqspec { get; set; }
}
