using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "int_codart", "int_fase", "codditt", "int_magaz")]
[Table("TTINVENTTC")]
public partial class TTINVENTTC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string int_codart { get; set; } = null!;

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    [Key]
    public short int_fase { get; set; }

    [Key]
    public short int_magaz { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist01 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist02 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist03 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist04 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist05 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist06 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist07 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist08 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist09 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist10 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist11 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist12 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist13 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist14 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist15 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist16 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist17 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist18 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist19 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist20 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist21 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist22 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist23 { get; set; }

    /// <summary>
    /// esist.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal int_esist24 { get; set; }
}
