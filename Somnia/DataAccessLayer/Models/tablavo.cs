using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipi Lavorazioni
/// </summary>
[PrimaryKey("tb_codlavo", "codditt")]
[Table("tablavo")]
public partial class tablavo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Lavorazione
    /// </summary>
    [Key]
    public short tb_codlavo { get; set; }

    /// <summary>
    /// Descr. Lavorazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_deslavo { get; set; }

    /// <summary>
    /// Costo standard lavorazione normale
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lavocosto { get; set; }

    /// <summary>
    /// Prezzo lavorazione da addebitare al cliente normale
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lavoprz { get; set; }

    /// <summary>
    /// Costo standard orario straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosoras { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzoras { get; set; }

    /// <summary>
    /// Costo  orario festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosoraf { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzoraf { get; set; }

    /// <summary>
    /// Costo standard orario notturno
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosorao { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente notturno
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzorao { get; set; }

    /// <summary>
    /// Costo standard orario notturno festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosorag { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente notturno festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzorag { get; set; }

    /// <summary>
    /// Costo standard orario extra-straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosorax { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente extra-straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzorax { get; set; }

    /// <summary>
    /// Costo standard orario straord festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosoray { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straord festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzoray { get; set; }

    /// <summary>
    /// Costo standard orario straordinario 25
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosorat { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straordinario 25
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzorat { get; set; }

    /// <summary>
    /// Costo standard orario notturno  30%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosoraq { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente notturno  30%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzoraq { get; set; }

    /// <summary>
    /// Costo standard orario straordinario nott. 50%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosorau { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straordinario nott. 50%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzorau { get; set; }

    /// <summary>
    /// Costo standard orario straord nott e festivo  festivo 75%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lcosorav { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straord nott e festivo  festivo 75%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_lprzorav { get; set; }
}
