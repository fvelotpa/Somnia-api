using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni clienti/forn - banche
/// </summary>
[PrimaryKey("cba_conto", "cba_abi", "cba_cab", "cba_rifriba", "codditt")]
[Table("clibanc")]
public partial class clibanc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cliente
    /// </summary>
    [Key]
    public int cba_conto { get; set; }

    /// <summary>
    /// Cod. abi
    /// </summary>
    [Key]
    public int cba_abi { get; set; }

    /// <summary>
    /// Cod. cab
    /// </summary>
    [Key]
    public int cba_cab { get; set; }

    /// <summary>
    /// Num. conto corrente
    /// </summary>
    [Key]
    [StringLength(70)]
    [Unicode(false)]
    public string cba_rifriba { get; set; } = null!;

    /// <summary>
    /// cod. valuta del conto
    /// </summary>
    public short cba_codvalu { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cba_note { get; set; }

    /// <summary>
    /// data ultimo aggiornamento del rk
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cba_ultagg { get; set; }

    /// <summary>
    /// Cin
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? cba_cin { get; set; }

    /// <summary>
    /// Prefisso IBAN (italia)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? cba_prefiban { get; set; }

    /// <summary>
    /// IBAN (estero)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? cba_iban { get; set; }

    /// <summary>
    /// banca cod. BIC/SWIFT
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string? cba_swift { get; set; }
}
