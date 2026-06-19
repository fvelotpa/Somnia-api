using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// FE - elenco fatture da scaricare da SDI
/// </summary>
[PrimaryKey("codditt", "rc_progr")]
[Table("fescaricaft")]
public partial class fescaricaft
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice progressivo
    /// </summary>
    [Key]
    public short rc_progr { get; set; }

    /// <summary>
    /// tipo documento: E = fatture emessa, R = fattura ricevuta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_tipo { get; set; } = null!;

    /// <summary>
    /// data in cui effetuare la richiesta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_datarich { get; set; }

    /// <summary>
    /// Data inizio fatture da scaricare
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_datada { get; set; }

    /// <summary>
    /// Data fine fatture da scaricare
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_dataa { get; set; }

    /// <summary>
    /// ID richiesta restituito da SDI
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rc_idrich { get; set; }

    /// <summary>
    /// status: 0 in attesa di invio, 1 = richiesta fatta, 2 = ottenuta risposta, 3 = errore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? rc_status { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? rc_note { get; set; }
}
