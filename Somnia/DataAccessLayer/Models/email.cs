using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Email (CRM2)
/// </summary>
[PrimaryKey("em_id", "codditt")]
[Index("em_idmsgserver", Name = "emails_keyqua")]
[Index("em_oggetto", Name = "emails_keysec")]
[Index("em_mailserver", "em_cartella", Name = "emails_keyservercartella")]
[Index("em_idmsgest", Name = "emails_keyter")]
public partial class email
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id della mail in Business
    /// </summary>
    [Key]
    public int em_id { get; set; }

    /// <summary>
    /// nome cartella della posta (tabella a parte?) nomi fissi??
    /// </summary>
    [StringLength(255)]
    public string? em_cartella { get; set; }

    /// <summary>
    /// oggetto
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_oggetto { get; set; }

    /// <summary>
    /// id del messaggio secondo il server (Message-ID) verso l&apos;esterno
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string em_idmsgest { get; set; } = null!;

    /// <summary>
    /// In risposta a (Message-ID) esterno, serve per creare i collegamenti tra le e-mail
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_inrispa { get; set; }

    /// <summary>
    /// Tipo mail &apos;O&apos; = mail originale &apos;R&apos; = reply/risposta/ I=inoltro/forward B=bozza...
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_tipo { get; set; } = null!;

    /// <summary>
    /// Tipo testo  &apos;P&apos;=plain Text &apos;R&apos; = rtf &apos;H&apos;=html
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_tptesto { get; set; } = null!;

    /// <summary>
    /// testo del messaggio
    /// </summary>
    [Unicode(false)]
    public string? em_testomsg { get; set; }

    /// <summary>
    /// email del mittente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_mitt { get; set; }

    /// <summary>
    /// mail letta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_letta { get; set; } = null!;

    /// <summary>
    /// mail importante (da &apos;1&apos; a &apos;5&apos;), 1 = priorità massima 3 = priorità normale.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_prior { get; set; } = null!;

    /// <summary>
    /// indirizzo e-mail a quale inviare la notifica di ricezione del messaggio, se vuoto non necessario
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string em_richric { get; set; } = null!;

    /// <summary>
    /// data e ora spedizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? em_dtorsent { get; set; }

    /// <summary>
    /// data e ora ricezione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? em_dtorrec { get; set; }

    /// <summary>
    /// data e ora scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? em_dtorscad { get; set; }

    /// <summary>
    /// cod (id) attività collegata (BUS) -&gt;cract del crm
    /// </summary>
    public int em_codcrac { get; set; }

    /// <summary>
    /// Tipo  dell&apos;offerta collegata (o ordine o bolla/fattura)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string em_tipork { get; set; } = null!;

    /// <summary>
    /// Anno offerta idem (o partita o docum o ordine)
    /// </summary>
    public short em_anno { get; set; }

    /// <summary>
    /// Serie offerta idem (o partita o docum o ordine)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string em_serie { get; set; } = null!;

    /// <summary>
    /// Numero offerta idem (o partita o docum o ordine)
    /// </summary>
    public int em_numord { get; set; }

    /// <summary>
    /// n. versione idem (solo per offerte)
    /// </summary>
    public int em_vers { get; set; }

    /// <summary>
    /// nome operatore mittente (opnome) (per le mail mandate da business)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string em_opmitt { get; set; } = null!;

    /// <summary>
    /// cod. lead mittente (servirà?) (per le mail ricevute in Business)
    /// </summary>
    public int em_leadmitt { get; set; }

    /// <summary>
    /// identificativo nell.organizzazione (organig)  del mittente (per le mail ricevute in Business)
    /// </summary>
    public int em_ogprogr { get; set; }

    /// <summary>
    /// nome esteso  del mittente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_nomemitt { get; set; }

    /// <summary>
    /// tipo mittente : I=interno E=esterno X=...
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_tipomitt { get; set; } = null!;

    /// <summary>
    /// Set di caratteri usato per la codifica del messaggio dell&apos;email
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string em_charset { get; set; } = null!;

    /// <summary>
    /// Indirizzo email proprietario del messaggio (chi ha contattato il server nelle mail ricevute)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string em_mailserver { get; set; } = null!;

    /// <summary>
    /// Id assegnato dal server al messaggio (interno al server)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string em_idmsgserver { get; set; } = null!;

    /// <summary>
    /// Indirizzio email al quale inviare le eventuali mail di risposta (può essere diversa dal from)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string em_indrisp { get; set; } = null!;

    /// <summary>
    /// Codice opportunità (se presente)
    /// </summary>
    public int em_codoppo { get; set; }

    /// <summary>
    /// Ha avuto un inoltro o un reply (nella mail di origine)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_inoltrrepl { get; set; } = null!;

    /// <summary>
    /// Tipo testo  &apos;N&apos;=non è un meeting &apos;I&apos; = invito &apos;R&apos; = rifuta invito &apos;A&apos;=accetta invito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_meeting { get; set; } = null!;

    /// <summary>
    /// cod.conto mittente (per le mail ricevute in Business) (se non c&apos;è installatocrm o cs) &apos; da IMPLEMENTARE da qui
    /// </summary>
    public int em_contomitt { get; set; }

    /// <summary>
    /// Numero rata (per coll. con scadenzario)
    /// </summary>
    public short em_numrata { get; set; }

    /// <summary>
    /// numero contratto CS
    /// </summary>
    public int em_numcontr { get; set; }

    /// <summary>
    /// cod (id) chiamata CS
    /// </summary>
    public int em_codchia { get; set; }

    /// <summary>
    /// identificativo del quesito (WSS) per le notifiche di cambio stato sui quesiti (chiusura chiamata)
    /// </summary>
    public int em_qsprogr { get; set; }

    /// <summary>
    /// Id soluzione (WSS) per le notifiche di cambio stato sulle soluzioni
    /// </summary>
    public int em_socodsolu { get; set; }

    /// <summary>
    /// testo del messaggio solo TXT
    /// </summary>
    [Unicode(false)]
    public string? em_testomsgtxt { get; set; }

    /// <summary>
    /// Cod. campagna
    /// </summary>
    public short em_codcamp { get; set; }

    /// <summary>
    /// cod (id) attività CS
    /// </summary>
    public int em_codattp { get; set; }
}
