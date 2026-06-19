using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dettaglio richieste di sincronizzazione
/// </summary>
[Table("dbctrichdett")]
public partial class dbctrichdett
{
    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int cr_progr { get; set; }

    /// <summary>
    /// Progressivo richiesta padre
    /// </summary>
    public int cr_ctprogr { get; set; }

    /// <summary>
    /// Tabella
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string cr_tabella { get; set; } = null!;

    /// <summary>
    /// Tipo (S=Select, J=Join, W=Where)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cr_tipo { get; set; } = null!;

    /// <summary>
    /// Valore associato
    /// </summary>
    [Unicode(false)]
    public string? cr_valore { get; set; }
}
