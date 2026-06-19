using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "mo_tipork", "mo_anno", "mo_serie", "mo_numord", "mo_vers", "mo_riga")]
[Table("movofftc")]
public partial class movofftc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mo_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mo_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mo_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mo_numord { get; set; }

    /// <summary>
    /// n. versione
    /// </summary>
    [Key]
    public int mo_vers { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int mo_riga { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant01 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant02 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant03 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant04 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant05 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant06 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant07 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant08 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant09 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant10 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant11 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant12 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant13 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant14 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant15 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant16 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant17 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant18 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant19 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant20 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant21 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant22 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant23 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant24 { get; set; }
}
