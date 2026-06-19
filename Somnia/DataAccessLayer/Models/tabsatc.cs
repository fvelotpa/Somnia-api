using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella status per  attività/contatto (CRM)
/// </summary>
[PrimaryKey("tb_codsatc", "codditt")]
[Table("tabsatc")]
public partial class tabsatc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice stato attività/contatto (0-9999 composto 99+99)
    /// </summary>
    [Key]
    public short tb_codsatc { get; set; }

    /// <summary>
    /// Descrizione stato att./contatto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_dessatc { get; set; } = null!;

    /// <summary>
    /// Codice tipo attività/contatto (max 99)
    /// </summary>
    public short tb_codtaco { get; set; }

    /// <summary>
    /// default  per quel tipo attività/contatto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_default { get; set; } = null!;

    /// <summary>
    /// chiude l&apos;attività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_chiuso { get; set; } = null!;

    /// <summary>
    /// Codice status (99 max)
    /// </summary>
    public short tb_codstatus { get; set; }

    /// <summary>
    /// modifica Stato opportunità (quando chiuso) : modifica in  blank =nulla A=aperto, da trattare S=sospeso per em. offerta O=sospeso in attesa risposta su offerta C=chiuso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modoppo { get; set; } = null!;
}
