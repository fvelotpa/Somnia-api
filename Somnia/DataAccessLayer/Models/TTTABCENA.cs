using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codcena", "codditt")]
[Table("TTTABCENA")]
public partial class TTTABCENA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    /// Tipo di Centro P=princip A=ausil. C=comune F=fittizio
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
    /// Origine valori conto/mastro ripartizione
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

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_dessett { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmaca { get; set; }
}
