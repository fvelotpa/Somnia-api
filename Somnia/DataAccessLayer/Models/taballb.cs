using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Coeffic.di normalizz.allev.animali
/// </summary>
[PrimaryKey("tb_codallb", "tb_anno")]
[Table("taballb")]
public partial class taballb
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codallb { get; set; }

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
    public string? tb_desallb { get; set; }

    /// <summary>
    /// Coefficiente di normalizzazione
    /// </summary>
    public int tb_coeff { get; set; }
}
