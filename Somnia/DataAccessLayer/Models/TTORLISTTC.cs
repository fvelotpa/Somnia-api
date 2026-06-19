using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Proposte d&apos; ordine
/// </summary>
[PrimaryKey("instid", "ol_progr", "codditt")]
[Table("TTORLISTTC")]
public partial class TTORLISTTC
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero Progressivo
    /// </summary>
    [Key]
    public int ol_progr { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant01 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant02 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant03 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant04 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant05 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant06 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant07 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant08 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant09 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant10 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant11 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant12 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant13 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant14 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant15 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant16 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant17 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant18 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant19 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant20 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant21 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant22 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant23 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant24 { get; set; }
}
