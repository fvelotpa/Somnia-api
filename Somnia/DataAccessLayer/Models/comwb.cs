using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica attività di commessa (CADC) WBS
/// </summary>
[PrimaryKey("cwb_commeca", "cwb_subcommeca", "cwb_idwbs", "codditt")]
[Index("cwb_livello", Name = "comwbs_tsk_livello")]
[Index("cwb_uidpadre", Name = "comwbs_tsk_uidpadre")]
public partial class comwb
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int cwb_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string cwb_subcommeca { get; set; } = null!;

    /// <summary>
    /// id wbs
    /// </summary>
    [Key]
    public int cwb_idwbs { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string cwb_descr { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? cwb_note { get; set; }

    /// <summary>
    /// Tipo documento origine (IC) (ordine cli)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cwb_tipork { get; set; } = null!;

    /// <summary>
    /// Anno doc orig (ordine cli)
    /// </summary>
    public short cwb_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento orig (ordine cli)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string cwb_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento orig (ordine cli)
    /// </summary>
    public int cwb_numord { get; set; }

    /// <summary>
    /// Riga doc. orig (ordine cli)
    /// </summary>
    public int cwb_riga { get; set; }

    /// <summary>
    /// Posizione (per ordinamento righe in WBS)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cwb_posiz { get; set; } = null!;

    /// <summary>
    /// livello (0=capitolo 1 =target, 2=attività, 3 =sottoattività)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cwb_livello { get; set; } = null!;

    /// <summary>
    /// id. del task padre(cioè di livello superiore)
    /// </summary>
    public int cwb_uidpadre { get; set; }

    /// <summary>
    /// E&apos; una attività di riepilogo S/N (N=ultimo livello)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cwb_summary { get; set; } = null!;

    /// <summary>
    /// id del task successore (per ora non usato)
    /// </summary>
    public int cwb_success { get; set; }

    /// <summary>
    /// Relaz. col  task successore (per ora non usato)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string cwb_relsucc { get; set; } = null!;

    /// <summary>
    /// posizione del capitolo (questo ed i successivi solo per le stampe..)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cwb_posiz0 { get; set; } = null!;

    /// <summary>
    /// uid del capitolo
    /// </summary>
    public int cwb_uid0 { get; set; }

    /// <summary>
    /// posizione del target
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cwb_posiz1 { get; set; } = null!;

    /// <summary>
    /// uid del target
    /// </summary>
    public int cwb_uid1 { get; set; }

    /// <summary>
    /// posizione del task padre
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cwb_posiz2 { get; set; } = null!;

    /// <summary>
    /// uid del task padre
    /// </summary>
    public int cwb_uid2 { get; set; }

    /// <summary>
    /// posizione del task (liv 3)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cwb_posiz3 { get; set; } = null!;

    /// <summary>
    /// uid del task
    /// </summary>
    public int cwb_uid3 { get; set; }
}
