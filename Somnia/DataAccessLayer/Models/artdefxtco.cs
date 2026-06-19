using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi consolidati Articoli taglie colori (copia)
/// </summary>
[PrimaryKey("adt_codart", "adt_fase", "codditt")]
[Table("artdefxtco")]
public partial class artdefxtco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string adt_codart { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short adt_fase { get; set; }

    /// <summary>
    /// Esistenza (tutti i mag)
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

    /// <summary>
    /// Esistenza (mag. merce propria)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist01 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist02 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist03 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist04 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist05 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist06 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist07 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist08 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist09 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist10 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist11 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist12 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist13 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist14 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist15 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist16 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist17 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist18 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist19 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist20 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist21 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist22 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist23 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adt_lesist24 { get; set; }
}
