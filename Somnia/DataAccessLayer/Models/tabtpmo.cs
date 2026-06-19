using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi modelli per stampe su word
/// </summary>
[PrimaryKey("tb_codtpmo", "codditt")]
[Table("tabtpmo")]
public partial class tabtpmo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo modello
    /// </summary>
    [Key]
    public short tb_codtpmo { get; set; }

    /// <summary>
    /// Descrizione tipo modello
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destpmo { get; set; }

    /// <summary>
    /// categoria modello (S=scadenz.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_catmod { get; set; } = null!;
}
