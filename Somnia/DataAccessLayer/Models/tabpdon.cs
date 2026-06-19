using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella Relazioni Listini
/// </summary>
[PrimaryKey("tb_codpdon", "codditt")]
[Table("tabpdon")]
public partial class tabpdon
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Relazione Listini
    /// </summary>
    [Key]
    public short tb_codpdon { get; set; }

    /// <summary>
    /// Descriz. Relaz. Listini
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_despdon { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_1 { get; set; }

    /// <summary>
    /// % ricarico risp. al listino 1 per calcolo list 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_2 { get; set; }

    /// <summary>
    /// % ricarico risp. al listino 1 per calcolo list 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_3 { get; set; }

    /// <summary>
    /// % ricarico risp. al listino 1 per calcolo list 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_4 { get; set; }

    /// <summary>
    /// % ricarico risp. al listino 1 per calcolo list 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_5 { get; set; }

    /// <summary>
    /// % ricarico risp. al listino 1 per calcolo list 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_6 { get; set; }

    /// <summary>
    /// % ricarico risp. al listino 1 per calcolo list 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_7 { get; set; }

    /// <summary>
    /// % ricarico risp. al listino 1 per calcolo list 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rica_8 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_1 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_2 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_3 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_4 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_5 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 6
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_6 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 7
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_7 { get; set; }

    /// <summary>
    /// Arrotondamento su listino 8
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_arro_8 { get; set; }
}
