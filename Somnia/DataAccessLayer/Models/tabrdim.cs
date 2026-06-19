using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Redditi d&apos;impresa
/// </summary>
[PrimaryKey("tb_codrdim", "tb_anno")]
[Table("tabrdim")]
[Index("tb_perrid", Name = "tabrdim_tb_perrid")]
public partial class tabrdim
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codrdim { get; set; }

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
    public string? tb_desrdim { get; set; }

    /// <summary>
    /// % di riduzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perrid { get; set; }

    /// <summary>
    /// Valore del reddito minimo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_redmin { get; set; }
}
