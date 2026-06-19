using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// % tassaz.plusv.ed imp.sost.
/// </summary>
[PrimaryKey("tb_codimps", "tb_anno")]
public partial class tabimp
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codimps { get; set; }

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
    public string? tb_desimps { get; set; }

    /// <summary>
    /// % da applicare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc { get; set; }
}
