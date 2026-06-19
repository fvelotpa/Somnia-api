using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe Ordini/Impegni/preventivi
/// </summary>
[PrimaryKey("instid", "mo_riga")]
[Table("MOTRAIMPTC")]
public partial class MOTRAIMPTC
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva01 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva02 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva03 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva04 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva05 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva06 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva07 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva08 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva09 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva10 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva11 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva12 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva13 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva14 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva15 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva16 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva17 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva18 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva19 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva20 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva21 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva22 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva23 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva24 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre01 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre02 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre03 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre04 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre05 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre06 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre07 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre08 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre09 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre10 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre11 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre12 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre13 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre14 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre15 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre16 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre17 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre18 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre19 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre20 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre21 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre22 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre23 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre24 { get; set; }
}
