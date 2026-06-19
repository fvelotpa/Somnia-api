using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Centri di lavoro
/// </summary>
[PrimaryKey("tb_codcent", "codditt")]
[Table("tabcent")]
public partial class tabcent
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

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

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Mostra nello sinottico centri di lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mostrasinottico { get; set; } = null!;

    /// <summary>
    /// Tipo di capacità produttiva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocapacita { get; set; } = null!;

    /// <summary>
    /// Capacità produttiva (Unità\Giorno)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_capacitaprod { get; set; }

    /// <summary>
    /// Coefficiente Risorse che lavorano sul centro
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_coeffrisorse { get; set; }

    /// <summary>
    /// Predominanza
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_predomin { get; set; } = null!;

    /// <summary>
    /// Tipo tempo uomo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipotempou { get; set; } = null!;

    /// <summary>
    /// Cod. operaio fittizio
    /// </summary>
    public short tb_codcopef { get; set; }
}
