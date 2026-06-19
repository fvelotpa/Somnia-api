using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione articoli 2 in lingua
/// </summary>
[PrimaryKey("codditt", "acx_codcla1", "acx_codcla2", "acx_codvalu")]
[Table("artclas2lin")]
public partial class artclas2lin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articoli 1
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acx_codcla1 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articoli 2
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acx_codcla2 { get; set; } = null!;

    /// <summary>
    /// Codice lingua
    /// </summary>
    [Key]
    public short acx_codvalu { get; set; }

    /// <summary>
    /// Descrizione classificazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acx_descla { get; set; }

    /// <summary>
    /// Note classificazione
    /// </summary>
    [Unicode(false)]
    public string? acx_note { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? acx_ultagg { get; set; }
}
