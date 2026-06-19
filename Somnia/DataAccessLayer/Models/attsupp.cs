using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Attività di supporto
/// </summary>
[PrimaryKey("as_codrs", "as_riga", "codditt")]
[Table("attsupp")]
public partial class attsupp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. rich. di supporto
    /// </summary>
    [Key]
    public int as_codrs { get; set; }

    /// <summary>
    /// progr. riga
    /// </summary>
    [Key]
    public int as_riga { get; set; }

    /// <summary>
    /// Nome operatore eseguito l&apos;attività
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string as_operat { get; set; } = null!;

    /// <summary>
    /// Data della attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime as_data { get; set; }

    /// <summary>
    /// Descriz. messaggio/risposta
    /// </summary>
    [Unicode(false)]
    public string? as_descr { get; set; }

    /// <summary>
    /// Terminata richiesta s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_terminato { get; set; } = null!;

    /// <summary>
    /// Dalle ore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal as_dalle { get; set; }

    /// <summary>
    /// Alle ore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal as_alle { get; set; }

    /// <summary>
    /// Durata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal as_tempo { get; set; }
}
