using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Task da eseguire (Gestione studio)
/// </summary>
[PrimaryKey("codditt", "tsk_taskprogr")]
[Table("taskpar")]
public partial class taskpar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (globale) di identificazione task
    /// </summary>
    [Key]
    public int tsk_taskprogr { get; set; }

    /// <summary>
    /// Cod. ident. pratica (non gestito per ora)
    /// </summary>
    public int tsk_commeca { get; set; }

    /// <summary>
    /// Codice voce parcellazione
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tsk_codvpar { get; set; } = null!;

    /// <summary>
    /// Cod. lavorazione da eseguire
    /// </summary>
    public short tsk_codlavo { get; set; }

    /// <summary>
    /// descrizione del task
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tsk_descr { get; set; }

    /// <summary>
    /// Unita&apos; di misura (HR. se lavoro, else...)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tsk_unmis { get; set; } = null!;

    /// <summary>
    /// Quantita&apos; di lavoro (work) previsto (o qta se a quantita)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_basework { get; set; }

    /// <summary>
    /// data inizio prevista (e ora)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_basestart { get; set; }

    /// <summary>
    /// data fine prevista (e ora)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_basefinish { get; set; }

    /// <summary>
    /// data scadenza dell&apos;attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_deadline { get; set; }

    /// <summary>
    /// Durata prevista (base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_basedur { get; set; }

    /// <summary>
    /// data ora creazione/modifica record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tsk_ultagg { get; set; }

    /// <summary>
    /// data ora creazione record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tsk_datins { get; set; }

    /// <summary>
    /// Nome utente creatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_opnomeo { get; set; }

    /// <summary>
    /// Nome utente creatore/modificatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_opnome { get; set; }

    /// <summary>
    /// cod. ruolo az. dell&apos;utente/risorsa che deve eseguire questo task
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_codruris { get; set; } = null!;

    /// <summary>
    /// cod. risorsa incaricato ( tipo: risorsa)-&gt; progr. di organig
    /// </summary>
    public int tsk_codinca { get; set; }

    /// <summary>
    /// cod. interlocutore destinatario (sempre di organig)
    /// </summary>
    public int tsk_coddestin { get; set; }

    /// <summary>
    /// id del task successore
    /// </summary>
    public int tsk_success { get; set; }

    /// <summary>
    /// Relaz. col  task successore
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tsk_relsucc { get; set; } = null!;

    /// <summary>
    /// note (memo)
    /// </summary>
    [Unicode(false)]
    public string? tsk_note1 { get; set; }

    /// <summary>
    /// note (stringa 255 car)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tsk_note2 { get; set; }

    /// <summary>
    /// Rilasciato (=ok per l&apos;esecuzione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_rilasciato { get; set; } = null!;

    /// <summary>
    /// Prezzo anticipato (previso) per conto del cliente (o acconto)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_importo { get; set; }

    /// <summary>
    /// Tipo riga parc. : C=compenso N=non soggetti(=rimb. spese da parte del cliente) K=cassa comm.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_tiporiga { get; set; } = null!;

    /// <summary>
    /// Tipo voce : A=attività P=parcellazione E=entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_tipovoce { get; set; } = null!;

    /// <summary>
    /// Completato (evaso) C/S (come mo_flevas) S=si, C=no
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_flevas { get; set; } = null!;

    /// <summary>
    /// Cod.cliente
    /// </summary>
    public int tsk_conto { get; set; }
}
