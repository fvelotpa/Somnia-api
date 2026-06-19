using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella percentuali contributo previdenziale
/// </summary>
[Table("tabprev")]
public partial class tabprev
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codprev { get; set; }

    /// <summary>
    /// Descrizione elemento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desprev { get; set; }

    /// <summary>
    /// 1&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin1 { get; set; }

    /// <summary>
    /// 1&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce1 { get; set; }

    /// <summary>
    /// 2&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin2 { get; set; }

    /// <summary>
    /// 2&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce2 { get; set; }

    /// <summary>
    /// 3&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin3 { get; set; }

    /// <summary>
    /// 3&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce3 { get; set; }

    /// <summary>
    /// 4&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin4 { get; set; }

    /// <summary>
    /// 4&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce4 { get; set; }

    /// <summary>
    /// 5&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin5 { get; set; }

    /// <summary>
    /// 5&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce5 { get; set; }

    /// <summary>
    /// 6&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin6 { get; set; }

    /// <summary>
    /// 6&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce6 { get; set; }

    /// <summary>
    /// 7&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin7 { get; set; }

    /// <summary>
    /// 7&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce7 { get; set; }

    /// <summary>
    /// 8&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin8 { get; set; }

    /// <summary>
    /// 8&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce8 { get; set; }

    /// <summary>
    /// 9&apos; data di inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datin9 { get; set; }

    /// <summary>
    /// 9&apos; % contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perce9 { get; set; }
}
