using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Listini risorse
/// </summary>
[PrimaryKey("lc_tipo", "lc_codris", "lc_codlavo", "lc_listino", "lc_datagg", "codditt")]
public partial class listri
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo (T=tabcont, O=operaio,C=centro di lavoro )
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string lc_tipo { get; set; } = null!;

    /// <summary>
    /// Codice risorsa (può essere operaio, centro, tabcont)
    /// </summary>
    [Key]
    public int lc_codris { get; set; }

    /// <summary>
    /// Cod. lavoraz. (non utilizzato per ora)
    /// </summary>
    [Key]
    public short lc_codlavo { get; set; }

    /// <summary>
    /// Listino (dipende : 1=ordinario, 2=straordinario, ecc., oppure esecuzione, setup, ecc)
    /// </summary>
    [Key]
    public short lc_listino { get; set; }

    /// <summary>
    /// Data aggiornamento (o inizio validità)
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime lc_datagg { get; set; }

    /// <summary>
    /// Prezzo della risorsa (standard)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal lc_prezzo { get; set; }

    /// <summary>
    /// Data scadenza/fine validita&apos; del prezzo/listino
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lc_datscad { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lc_note { get; set; }
}
