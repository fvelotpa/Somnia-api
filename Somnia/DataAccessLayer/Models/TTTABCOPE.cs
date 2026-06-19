using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codcope", "codditt")]
[Table("TTTABCOPE")]
public partial class TTTABCOPE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    /// descr. contropartita
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descontr { get; set; }

    /// <summary>
    /// descr. centro di ca
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descena { get; set; }

    /// <summary>
    /// descr. lavorazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_deslavo { get; set; }
}
