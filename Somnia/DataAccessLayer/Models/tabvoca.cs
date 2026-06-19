using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Voci budget CA2
/// </summary>
[Table("tabvoca")]
public partial class tabvoca
{
    /// <summary>
    /// Cod. voce budget CA
    /// </summary>
    [Key]
    [StringLength(9)]
    [Unicode(false)]
    public string tb_codvoca { get; set; } = null!;

    /// <summary>
    /// Descrf. voce
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desvoca { get; set; }

    /// <summary>
    /// Dare/Avere (D=dare, A=avere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_darave { get; set; } = null!;

    /// <summary>
    /// unità misura (se necessario) &apos;---
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_unmis { get; set; }

    /// <summary>
    /// tipo voce : I=inputato R=ribaltato da centri/altro ( ecc (vedi caschebud.pb_tipovoc)) S=totale di sezione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipovoc { get; set; } = null!;
}
