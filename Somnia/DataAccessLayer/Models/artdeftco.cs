using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi consolidati Articoli per magazzino (copia)
/// </summary>
[PrimaryKey("adt_codart", "adt_magaz", "adt_fase", "codditt")]
[Table("artdeftco")]
[Index("adt_magaz", "adt_codart", Name = "artdeftco_i247_99")]
public partial class artdeftco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string adt_codart { get; set; } = null!;

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    [Key]
    public short adt_magaz { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short adt_fase { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist01 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist02 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist03 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist04 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist05 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist06 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist07 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist08 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist09 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist10 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist11 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist12 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist13 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist14 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist15 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist16 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist17 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist18 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist19 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist20 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist21 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist22 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist23 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_esist24 { get; set; }
}
