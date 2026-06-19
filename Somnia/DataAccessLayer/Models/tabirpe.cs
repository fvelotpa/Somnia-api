using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Scaglioni fiscali - Irpef
/// </summary>
[PrimaryKey("tb_codirpe", "tb_anno")]
[Table("tabirpe")]
public partial class tabirpe
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codirpe { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desirpe { get; set; }

    /// <summary>
    /// Scaglione massimo di reddito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_maxred { get; set; }

    /// <summary>
    /// Aliquota di assoggettamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliq { get; set; }
}
