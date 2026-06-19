using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di operazioni servizi
/// </summary>
[PrimaryKey("tb_codtops", "codditt")]
public partial class tabtop
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo operazione
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codtops { get; set; } = null!;

    /// <summary>
    /// Descrizione tipo operazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destops { get; set; }

    /// <summary>
    /// Servizio/operazione da fatturare (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dafats { get; set; } = null!;

    /// <summary>
    /// Servizio/operazioneda costificare per C.A./PM (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dacosts { get; set; } = null!;

    /// <summary>
    /// descr. riga impegno/fattura
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desrigaf1 { get; set; }

    /// <summary>
    /// descr. riga impegno/fattura
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desrigaf2 { get; set; }
}
