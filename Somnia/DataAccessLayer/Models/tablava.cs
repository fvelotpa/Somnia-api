using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Detrazioni lav.autonomo
/// </summary>
[PrimaryKey("tb_codlava", "tb_anno")]
[Table("tablava")]
public partial class tablava
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codlava { get; set; }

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
    public string? tb_deslava { get; set; }

    /// <summary>
    /// Valore della % di deduzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc { get; set; }

    /// <summary>
    /// Massimale sino a cui applicare la deduzione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valo { get; set; }
}
