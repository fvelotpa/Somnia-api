using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Log movimentazione privacy
/// </summary>
[Table("privacylog")]
public partial class privacylog
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Progressivo
    /// </summary>
    [Key]
    public int pl_progr { get; set; }

    /// <summary>
    /// Cliente\fornitore
    /// </summary>
    public int pl_conto { get; set; }

    /// <summary>
    /// Lead
    /// </summary>
    public int pl_codlead { get; set; }

    /// <summary>
    /// Causale movimenti privacy
    /// </summary>
    public short pl_codcau { get; set; }

    /// <summary>
    /// Modalità di acquisizione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pl_modacq { get; set; } = null!;

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pl_datscad { get; set; }

    /// <summary>
    /// Data ora autorizzazione privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pl_dtorauth { get; set; }

    /// <summary>
    /// Data\ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pl_ultagg { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? pl_note { get; set; }

    /// <summary>
    /// Operatore ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pl_opnome { get; set; }

    /// <summary>
    /// Obiettivo
    /// </summary>
    public int pl_codobi { get; set; }
}
