using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella enasarco
/// </summary>
public partial class tabena
{
    /// <summary>
    /// Cod. Contratto Enasarco
    /// </summary>
    [Key]
    public short tb_codenas { get; set; }

    /// <summary>
    /// Mensile o trimestrale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mestri { get; set; } = null!;

    /// <summary>
    /// Cod. Iva fattura
    /// </summary>
    public short tb_codivft { get; set; }

    /// <summary>
    /// % ritenuta acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_ritacc { get; set; }

    /// <summary>
    /// Importo minimo Enasarco
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impmin { get; set; }

    /// <summary>
    /// Importo Massimo Enasarco
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impmax { get; set; }

    /// <summary>
    /// Percentuale a carico ditta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percdit { get; set; }

    /// <summary>
    /// Percentuale a carico Agente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percage { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_finfi1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perfi1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_finfi2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perfi2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_finfi3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perfi3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_finfi4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perfi4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_finfi5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perfi5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_finfi6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perfi6 { get; set; }

    /// <summary>
    /// Descrizione contratto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desenas { get; set; }

    /// <summary>
    /// 1° scaglione provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scaglprovv1 { get; set; }

    /// <summary>
    /// 2° scaglione provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scaglprovv2 { get; set; }

    /// <summary>
    /// 3° scaglione provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scaglprovv3 { get; set; }

    /// <summary>
    /// 4° scaglione provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scaglprovv4 { get; set; }

    /// <summary>
    /// Percentuale totale 1° scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl1tot { get; set; }

    /// <summary>
    /// Percentuale totale 2° scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl2tot { get; set; }

    /// <summary>
    /// Percentuale totale 3° scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl3tot { get; set; }

    /// <summary>
    /// Percentuale totale 4° scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl4tot { get; set; }

    /// <summary>
    /// Percentuale 1° scaglione a carico dell&apos;azienda
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl1az { get; set; }

    /// <summary>
    /// Percentuale 2° scaglione a carico dell&apos;azienda
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl2az { get; set; }

    /// <summary>
    /// Percentuale 3° scaglione a carico dell&apos;azienda
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl3az { get; set; }

    /// <summary>
    /// Percentuale 4° scaglione a carico dell&apos;azienda
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl4az { get; set; }

    /// <summary>
    /// Percentuale 1° scaglione a carico dell&apos;agente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl1ag { get; set; }

    /// <summary>
    /// Percentuale 2° scaglione a carico dell&apos;agente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl2ag { get; set; }

    /// <summary>
    /// Percentuale 3° scaglione a carico dell&apos;agente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl3ag { get; set; }

    /// <summary>
    /// Percentuale 4° scaglione a carico dell&apos;agente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percscagl4ag { get; set; }
}
