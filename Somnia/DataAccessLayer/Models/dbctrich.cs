using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Richieste di sincronizzazione
/// </summary>
[Table("dbctrich")]
[Index("ct_idclient", Name = "dbctrich_ct_idclient")]
public partial class dbctrich
{
    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int ct_progr { get; set; }

    /// <summary>
    /// Token ID Client
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string ct_idclient { get; set; } = null!;

    /// <summary>
    /// ID Sessione SQL di partenza
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ct_sessionesqlrich { get; set; }

    /// <summary>
    /// ID Sessione SQL attuale
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ct_sessionesqlattuale { get; set; }

    /// <summary>
    /// Ditta applicata al filtro
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? ct_dittafiltrata { get; set; }

    /// <summary>
    /// Data\Ora di partenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ct_dtorrich { get; set; }

    /// <summary>
    /// Data\Ora sincronizzazione attuale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ct_dtorattuale { get; set; }

    /// <summary>
    /// Descrizione richiesta
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ct_descr { get; set; }
}
