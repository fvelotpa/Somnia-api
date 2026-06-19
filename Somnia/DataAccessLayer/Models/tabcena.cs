using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Centri di Costo/Ricavo
/// </summary>
[PrimaryKey("tb_codcena", "codditt")]
[Table("tabcena")]
public partial class tabcena
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. centro
    /// </summary>
    [Key]
    public short tb_codcena { get; set; }

    /// <summary>
    /// Descrizione Centro
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descena { get; set; }

    /// <summary>
    /// Nome Responsabile del centro
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_nomresp { get; set; }

    /// <summary>
    /// Tipo di Centro P=princip-produttivi A=ausil.-supporto C=comune-di struttura indiretta  F=fittizio S=struttura diretta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipcena { get; set; } = null!;

    /// <summary>
    /// Cod. settore C.A.
    /// </summary>
    public short tb_codsett { get; set; }

    /// <summary>
    /// Tipo ripartizione (C=coef Q=qta conto V=val Conto T=totcost R=tot ricavi P=qtamastro W=val.mastro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipripa { get; set; } = null!;

    /// <summary>
    /// Cod. conto per param. ripartizione
    /// </summary>
    public int tb_contoripa { get; set; }

    /// <summary>
    /// Origine valori conto/mastro ripartizione C=contab. gen M=magazzino O=ore manod. L=lavcent Q=manod+c.g
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_origripa { get; set; } = null!;

    /// <summary>
    /// Ripartisci su Articoli o linee ? (solo per centri principali)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_artfam { get; set; } = null!;

    /// <summary>
    /// Mastro per param. ripartizione
    /// </summary>
    public int tb_mastroripa { get; set; }

    /// <summary>
    /// cod. divisione (tabdivi) (trasversale)
    /// </summary>
    public short tb_coddivi { get; set; }

    /// <summary>
    /// Numero teste attuale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_nteste { get; set; }

    /// <summary>
    /// Numero attuale mq
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_nmq { get; set; }

    /// <summary>
    /// Numero attuale altro parametro driver
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_naltro { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio
    /// </summary>
    public int tb_codstab { get; set; }

    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo (per l&apos;applic. degli schemi)
    /// </summary>
    public short tb_codtcdc { get; set; }
}
