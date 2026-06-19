using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Post (commenti) (SU)
/// </summary>
[PrimaryKey("spc_postid", "spc_riga")]
[Table("supostco")]
[Index("spc_postid", Name = "supostco_sur_relid")]
public partial class supostco
{
    /// <summary>
    /// id post  (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int spc_postid { get; set; }

    /// <summary>
    /// riga del dettaglio, progressivo nel id post
    /// </summary>
    [Key]
    public int spc_riga { get; set; }

    /// <summary>
    /// id operat che ha creato il post
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string spc_opnome { get; set; } = null!;

    /// <summary>
    /// data e ora creazione delcommento (pubblicazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spc_dtorcomm { get; set; }

    /// <summary>
    /// testo del commento(può essere html)
    /// </summary>
    [Unicode(false)]
    public string? spc_testo { get; set; }

    /// <summary>
    /// Il messaggio sarà visibile ai soli operatori interni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spc_riservato { get; set; } = null!;
}
