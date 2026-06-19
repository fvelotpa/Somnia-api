using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tassi applicati (tabella banche)
/// </summary>
[PrimaryKey("tx_codbanc", "tx_dtvalid", "codditt")]
[Table("tassi")]
public partial class tassi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. banca
    /// </summary>
    [Key]
    public short tx_codbanc { get; set; }

    /// <summary>
    /// Data decorrenza dei tassi
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tx_dtvalid { get; set; }

    /// <summary>
    /// Percentuale tasso attivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tx_percatt { get; set; }

    /// <summary>
    /// Percentuale Tasso Passivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tx_percpas { get; set; }

    /// <summary>
    /// Percentuale tasso attivo 2. scagl
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tx_percatt2 { get; set; }

    /// <summary>
    /// Percentuale tasso attivo 3. scagl
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tx_percatt3 { get; set; }

    /// <summary>
    /// Percentuale Tasso Passivo 2. scagl
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tx_percpas2 { get; set; }

    [ForeignKey("tx_codbanc, codditt")]
    [InverseProperty("tassis")]
    public virtual tabbanc tabbanc { get; set; } = null!;
}
