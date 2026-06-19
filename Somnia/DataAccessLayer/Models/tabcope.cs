using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella operai
/// </summary>
[PrimaryKey("tb_codcope", "codditt")]
[Table("tabcope")]
[Index("codditt", "tb_codcope", "tb_flcs", Name = "IX_tabcope_key1")]
public partial class tabcope
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Operaio
    /// </summary>
    [Key]
    public short tb_codcope { get; set; }

    /// <summary>
    /// Nome operaio
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descope { get; set; }

    /// <summary>
    /// Costo standard orario normale
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosora { get; set; }

    /// <summary>
    /// Cod. contropartita
    /// </summary>
    public short tb_ocodcontr { get; set; }

    /// <summary>
    /// Cod. Centro CA
    /// </summary>
    public short tb_ocodcena { get; set; }

    /// <summary>
    /// Cod. Lavorazione
    /// </summary>
    public short tb_ocodlavo { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente normale
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzora { get; set; }

    /// <summary>
    /// Costo standard orario straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosoras { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzoras { get; set; }

    /// <summary>
    /// Costo  orario festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosoraf { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzoraf { get; set; }

    /// <summary>
    /// Costo standard orario notturno
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosorao { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente notturno
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzorao { get; set; }

    /// <summary>
    /// Costo standard orario notturno festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosorag { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente notturno festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzorag { get; set; }

    /// <summary>
    /// Data assunzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datass { get; set; }

    /// <summary>
    /// Data licenziamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datlic { get; set; }

    /// <summary>
    /// Costo standard orario extra-straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosorax { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente extra-straordinario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzorax { get; set; }

    /// <summary>
    /// Costo standard orario straord festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosoray { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straord festivo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzoray { get; set; }

    /// <summary>
    /// Costo standard orario straordinario 25
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosorat { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straordinario 25
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzorat { get; set; }

    /// <summary>
    /// Costo standard orario notturno  30%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosoraq { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente notturno  30%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzoraq { get; set; }

    /// <summary>
    /// Costo standard orario straordinario nott. 50%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosorau { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straordinario nott. 50%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzorau { get; set; }

    /// <summary>
    /// Costo standard orario straord nott e festivo  festivo 75%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_ocosorav { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente straord nott e festivo  festivo 75%
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_oprzorav { get; set; }

    /// <summary>
    /// Cod. calendario
    /// </summary>
    public short tb_opcodcale { get; set; }

    /// <summary>
    /// cod. operaio alfanumerico
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tb_codcopeal { get; set; }

    /// <summary>
    /// Cod. qualif. professionale
    /// </summary>
    public short tb_ocodqpro { get; set; }

    /// <summary>
    /// Addetto al customer service S/N ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flcs { get; set; } = null!;

    /// <summary>
    /// colore utilizzato da BNXXMAPS
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_color { get; set; }

    /// <summary>
    /// Cod. zona
    /// </summary>
    public short tb_codzone { get; set; }

    /// <summary>
    /// Operaio fittizio (Lavoraz. non presidiate)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flfittiz { get; set; } = null!;

    /// <summary>
    /// Operaio di tipo squadra
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flsquadra { get; set; } = null!;
}
