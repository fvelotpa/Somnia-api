using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aliquote Irpeg
/// </summary>
[PrimaryKey("tb_codrpeg", "tb_anno")]
[Table("tabrpeg")]
public partial class tabrpeg
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codrpeg { get; set; }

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
    public string? tb_desrpeg { get; set; }

    /// <summary>
    /// Aliquota irpeg
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc { get; set; }

    /// <summary>
    /// Aliquota ridotta (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rido { get; set; } = null!;
}
