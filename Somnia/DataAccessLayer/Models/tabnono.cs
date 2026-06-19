using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// % società non operative
/// </summary>
[PrimaryKey("tb_codnono", "tb_anno")]
[Table("tabnono")]
public partial class tabnono
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codnono { get; set; }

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
    public string? tb_desnono { get; set; }

    /// <summary>
    /// 1&apos; % da applicare alla media
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc01 { get; set; }

    /// <summary>
    /// 2&apos; % da applicare alla media
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc02 { get; set; }

    /// <summary>
    /// 3&apos; % da applicare alla media
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc03 { get; set; }
}
