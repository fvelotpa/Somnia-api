using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di operazioni (assistenza/servizi/contratti)
/// </summary>
[PrimaryKey("tb_codtopc", "codditt")]
[Table("tabtopc")]
public partial class tabtopc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codic etipo operazione
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codtopc { get; set; } = null!;

    /// <summary>
    /// Descrizione tipo operazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destopc { get; set; }

    /// <summary>
    /// Servizio/operazione da fatturare (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dafatt { get; set; } = null!;

    /// <summary>
    /// Servizio/operazioneda costificare per C.A./PM (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dacost { get; set; } = null!;

    /// <summary>
    /// descr. riga impegno/fattura
    /// </summary>
    [Unicode(false)]
    public string? tb_desrigaf1 { get; set; }

    /// <summary>
    /// descr. riga impegno/fattura
    /// </summary>
    [Unicode(false)]
    public string? tb_desrigaf2 { get; set; }

    /// <summary>
    /// cod tipobf
    /// </summary>
    public short tb_ctipobf { get; set; }
}
