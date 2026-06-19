using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codcent", "codditt")]
[Table("TTTABCENT")]
public partial class TTTABCENT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. centro di lavoro
    /// </summary>
    [Key]
    public short tb_codcent { get; set; }

    /// <summary>
    /// descrizione centro di lavoro
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descent { get; set; }

    /// <summary>
    /// cod. reparto
    /// </summary>
    public int tb_codrepacen { get; set; }

    /// <summary>
    /// costo orario manodopera (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_pagaora { get; set; }

    /// <summary>
    /// costo orario macchina (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cmacora { get; set; }

    /// <summary>
    /// Num. unità produttive (vedi Project)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_capprod { get; set; }

    /// <summary>
    /// Critico S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_critico { get; set; } = null!;

    /// <summary>
    /// Cod. contropartita (per conto di CA)
    /// </summary>
    public short tb_ccodcontr { get; set; }

    /// <summary>
    /// Cod. Centro CA
    /// </summary>
    public short tb_ccodcena { get; set; }

    /// <summary>
    /// Prezzo orario addebitato al cliente
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_cprzora { get; set; }

    /// <summary>
    /// Cod. mag. associato
    /// </summary>
    public short tb_magterz { get; set; }

    /// <summary>
    /// Cod. calendario
    /// </summary>
    public short tb_codcale { get; set; }

    /// <summary>
    /// costo orario manodopera attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_pagaoratt { get; set; }

    /// <summary>
    /// costo orario macchina attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cmacoratt { get; set; }

    /// <summary>
    /// n. turni (non usato)
    /// </summary>
    public short tb_nturni { get; set; }

    /// <summary>
    /// prior. assegn operai (non usato)
    /// </summary>
    public short tb_priorassop { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desrepacen { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descenacen { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descontrce { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desmagacen { get; set; }
}
