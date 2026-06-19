using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici identif.sogg.pass.Irap
/// </summary>
[PrimaryKey("tb_codirac", "tb_anno")]
[Table("tabirac")]
public partial class tabirac
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codirac { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desirac { get; set; }
}
