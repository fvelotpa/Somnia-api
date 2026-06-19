using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "akt_codart", "akt_riga")]
[Table("artkittc")]
public partial class artkittc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. articolo padre kit
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string akt_codart { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_riga { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant01 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant02 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant03 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant04 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant05 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant06 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant07 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant08 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant09 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant10 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant11 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant12 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant13 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant14 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant15 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant16 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant17 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant18 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant19 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant20 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant21 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant22 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant23 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal akt_quant24 { get; set; }
}
