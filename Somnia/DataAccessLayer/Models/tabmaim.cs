using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Azioni di mailing/faxing massivo
/// </summary>
[PrimaryKey("tb_codmaim", "codditt")]
[Table("tabmaim")]
[Index("tb_oggetto", Name = "tabmaim_em_oggetto")]
public partial class tabmaim
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id della azione mailing faxing massivo
    /// </summary>
    [Key]
    public int tb_codmaim { get; set; }

    /// <summary>
    /// descizione dell&apos;azione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desmaim { get; set; }

    /// <summary>
    /// Cod. lista selezionata
    /// </summary>
    public short tb_codlsel { get; set; }

    /// <summary>
    /// data dell&apos;azione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dataaz { get; set; }

    /// <summary>
    /// Nome operatore del mittente (da cui nome completo ed email) (editabile)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_opnomitt { get; set; } = null!;

    /// <summary>
    /// Tipo azione M=mail F=fax P=posta tradizionale  (se è P crea un unico file word)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaz { get; set; } = null!;

    /// <summary>
    /// Tipo di trasmiss. fax  (vedi valori correnti in bs--clie per i fax) (solo per tipoaz = F)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_usaemfax { get; set; } = null!;

    /// <summary>
    /// Modello Word (path completa) con segnaposti-mailmerge
    /// </summary>
    [StringLength(255)]
    public string? tb_modellow { get; set; }

    /// <summary>
    /// Il modello word sostituisce il messaggio di accompganamto ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsostm { get; set; } = null!;

    /// <summary>
    /// oggetto dell&apos;invio (solo mail)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_oggetto { get; set; }

    /// <summary>
    /// Tipo testo messaggio di acc.   &apos;P&apos;=plain Text &apos;R&apos; = rtf &apos;H&apos;=html (se word , rtf per default)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tptesto { get; set; } = null!;

    /// <summary>
    /// messaggio di accompagnamento
    /// </summary>
    [Unicode(false)]
    public string? tb_messacc { get; set; }

    /// <summary>
    /// stampa su stampante?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_stampa { get; set; } = null!;

    /// <summary>
    /// richiedi notofica lettura?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richnotl { get; set; } = null!;

    /// <summary>
    /// segnala mancanza o invalidità n.fax o email ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_segnman { get; set; } = null!;

    /// <summary>
    /// seleziona ruolo destinatario?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_selruol { get; set; } = null!;

    /// <summary>
    /// considera solo i dest con quel ruolo?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_consdestr { get; set; } = null!;

    /// <summary>
    /// ruolo aziendale per selezione destinatario
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codruaz { get; set; } = null!;

    /// <summary>
    /// genera attività crm per le spedizioni/azioni fatte?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_genattcrm { get; set; } = null!;

    /// <summary>
    /// genera opportunità  crm per le spedizioni/azioni fatte?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_genoppo { get; set; } = null!;

    /// <summary>
    /// descr. ogg opportunità  da generare
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_opoggetto { get; set; } = null!;

    /// <summary>
    /// cod. articolo oggetto opportunità da generare
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_opcodart { get; set; }

    /// <summary>
    /// cod. modalità acq. opportunità da generare
    /// </summary>
    public short tb_opcodperv { get; set; }

    /// <summary>
    /// Cod. tipo opportunità da generare
    /// </summary>
    public short tb_opcodtopp { get; set; }

    /// <summary>
    /// Cod. campagna opp. da generare
    /// </summary>
    public short tb_opcodcamp { get; set; }

    /// <summary>
    /// Nome operatore a cui ass. la opportunità
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_opnomeinc { get; set; } = null!;

    /// <summary>
    /// assegna la opportunità al primo proprietario del lead?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_assopppro { get; set; } = null!;

    /// <summary>
    /// genera attività da eseguire   crm per le azioni fatte?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_genattdae { get; set; } = null!;

    /// <summary>
    /// descr. attività (sintetica) attività da gen.
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_caoggetto { get; set; } = null!;

    /// <summary>
    /// cod. tipo att.  da generare
    /// </summary>
    public short tb_cacodtaco { get; set; }

    /// <summary>
    /// data prev esecuzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_cadataprev { get; set; }

    /// <summary>
    /// ora prev. esecuzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_caoraprev { get; set; }

    /// <summary>
    /// nome operatore che deve eseguire (previsto) l&apos;attività
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_capopincpr { get; set; } = null!;

    /// <summary>
    /// assegna la attività al primo proprietario del lead?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_assattpro { get; set; } = null!;

    /// <summary>
    /// Mostrare l&apos;anteprima dell&apos;e-mail
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_previewmail { get; set; } = null!;

    /// <summary>
    /// Cod. lista errori
    /// </summary>
    public short tb_codlselerr { get; set; }
}
