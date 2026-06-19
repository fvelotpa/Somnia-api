using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella di definizione dei riquadri dei Modelli per pratiche CCIAA
/// </summary>
[PrimaryKey("ccr_coordx", "ccr_prog")]
[Table("ccoriq")]
public partial class ccoriq
{
    /// <summary>
    /// Identificativo del Modello (Coordinata X)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ccr_coordx { get; set; } = null!;

    /// <summary>
    /// Progressivo di ordinamento (parte da 0)
    /// </summary>
    [Key]
    public short ccr_prog { get; set; }

    /// <summary>
    /// Identificativo del Riquadro (Coordinata Y)
    /// </summary>
    public short ccr_coordy { get; set; }

    /// <summary>
    /// Descrizione del Riquadro
    /// </summary>
    [StringLength(128)]
    [Unicode(false)]
    public string? ccr_desc { get; set; }

    /// <summary>
    /// Nome del Riquadro
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ccr_nome { get; set; }
}
