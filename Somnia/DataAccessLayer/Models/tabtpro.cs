using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di promozione
/// </summary>
[PrimaryKey("tb_codtpro", "codditt")]
[Table("tabtpro")]
public partial class tabtpro
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Tipo promozione
    /// </summary>
    [Key]
    public short tb_codtpro { get; set; }

    /// <summary>
    /// Descrizione tipo promozione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_destpro { get; set; }

    public short tb_classe { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_enne { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_emme { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_valsco { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_implim { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_qtalim { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_qtasco { get; set; }

    /// <summary>
    /// note descrittive dell&apos;offerta
    /// </summary>
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Data inzio promozione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datagg { get; set; }

    /// <summary>
    /// Data scadenza/fine validita&apos; dell&apos;offerta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datscad { get; set; }
}
