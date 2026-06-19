using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Qualifica amministratori e collegio sindacale
/// </summary>
[PrimaryKey("tb_codammi", "tb_anno")]
[Table("tabammi")]
public partial class tabammi
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codammi { get; set; }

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
    public string? tb_desammi { get; set; }

    /// <summary>
    /// A=Amministratore socio/B=Amministratore non socio/C=Componente collegio sindacale/S=Sindaco suplente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipo { get; set; } = null!;

    /// <summary>
    /// Codice carica per stampa 750 RO
    /// </summary>
    public short tb_carica { get; set; }
}
