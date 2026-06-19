using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Organigramma organizzativo (risorse e contatti)
/// </summary>
[PrimaryKey("og_progr", "codditt")]
[Table("organig")]
public partial class organig
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione
    /// </summary>
    [Key]
    public int og_progr { get; set; }

    /// <summary>
    /// Non utilizzato. Tipo record I=sogg.interno cioè tabanaz oppure sogg esterno(cli/forn) cioè anagra, L=Lead
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. conto (cli/forn) (0 se interno)
    /// </summary>
    public int og_conto { get; set; }

    /// <summary>
    /// cod. destinaz.(indirizzo) o cod. unità locale azienda
    /// </summary>
    public int og_coddest { get; set; }

    /// <summary>
    /// sede
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string og_sede { get; set; } = null!;

    /// <summary>
    /// divisione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string og_divis { get; set; } = null!;

    /// <summary>
    /// Reparto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string og_rep { get; set; } = null!;

    /// <summary>
    /// Cod. ruolo aziendale
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string og_codruaz { get; set; } = null!;

    /// <summary>
    /// Cod. risorsa-contatto (può essere 0, dalla rel 11 in poi)
    /// </summary>
    public int og_codcont { get; set; }

    /// <summary>
    /// telefono aziendale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? og_telef { get; set; }

    /// <summary>
    /// fax aziendale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? og_fax { get; set; }

    /// <summary>
    /// ind. az. di posta el.
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? og_email { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime og_dtiniz { get; set; }

    /// <summary>
    /// datafine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime og_dtfine { get; set; }

    /// <summary>
    /// telefono cellulare &apos;... fin qui 10.0
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? og_cell { get; set; }

    /// <summary>
    /// cognome/denominazione (se og_codcont = 0)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string og_descont { get; set; } = null!;

    /// <summary>
    /// nome(se og_codcont = 0)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? og_descont2 { get; set; }

    /// <summary>
    /// titolo (ing, ecc)(se og_codcont = 0)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? og_titolo { get; set; }

    /// <summary>
    /// Indirizzo abitazione(se og_codcont = 0)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? og_indir { get; set; }

    /// <summary>
    /// cap abitazione(se og_codcont = 0)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? og_cap { get; set; }

    /// <summary>
    /// Città, abitazione(se og_codcont = 0)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? og_citta { get; set; }

    /// <summary>
    /// Provincia, abitazione(se og_codcont = 0)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? og_prov { get; set; }

    /// <summary>
    /// Stato abitazione(se og_codcont = 0)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? og_stato { get; set; }

    /// <summary>
    /// Data di nascita(se og_codcont = 0)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? og_datnasc { get; set; }

    /// <summary>
    /// sesso(se og_codcont = 0)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_sesso { get; set; } = null!;

    /// <summary>
    /// Cod. lead
    /// </summary>
    public int og_codlead { get; set; }

    /// <summary>
    /// Cod. operatore di Operat (solo 1 per ogni soggetto della ditta) corrispondente
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? og_coperat { get; set; }

    /// <summary>
    /// mansioni (descrittivo)
    /// </summary>
    [Unicode(false)]
    public string? og_mansioni { get; set; }

    /// <summary>
    /// Link con altre tabelle : N=nessuno, O=operai, A=agente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_links { get; set; } = null!;

    /// <summary>
    /// cod. operaio
    /// </summary>
    public short og_codcope { get; set; }

    /// <summary>
    /// cod. agente
    /// </summary>
    public short og_codcage { get; set; }

    /// <summary>
    /// Server : Data/ora ultimo agg. (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? og_servdtua { get; set; }

    /// <summary>
    /// Server : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_servdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : cod. organig provvisorio (per gli inseriti non ancora aggiornati sul server.)
    /// </summary>
    public int og_clirprogprov { get; set; }

    /// <summary>
    /// client remoto : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_clirdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : aggiornato s/n (se ciè stato inserito, modificato, cancellato dall&apos;ultima sincronia)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_clirupdated { get; set; } = null!;

    /// <summary>
    /// client remoto : Data/ora ultimo agg. (GMT)   &apos;FIN QUI REL 13
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? og_clirdtua { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_usaem { get; set; } = null!;

    /// <summary>
    /// nome server di posta (solo organiz.. interna ditta) in entrata
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? og_nomeserv { get; set; }

    /// <summary>
    /// numero porta del  server di posta (solo organiz.. interna ditta) in entrata
    /// </summary>
    public int og_portaserv { get; set; }

    /// <summary>
    /// nome server di posta (solo organiz.. interna ditta) in uscita
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? og_nomeservu { get; set; }

    /// <summary>
    /// numero porta del  server di posta (solo organiz.. interna ditta) in uscita
    /// </summary>
    public int og_portaservu { get; set; }

    /// <summary>
    /// password per l&apos;account di posta (solo organiz.. interna ditta) relativo a og_email
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_pwdmail { get; set; }

    /// <summary>
    /// connessione sicura sul server di posta in ricezione ? S/N (solo organiz.. interna ditta)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_securec { get; set; } = null!;

    /// <summary>
    /// Data e ora ultima ricezione e-mail
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? og_ultaggmail { get; set; }

    /// <summary>
    /// connessione sicura sul server di posta in uscita ? S/N (solo organiz.. interna ditta)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_securecu { get; set; } = null!;

    /// <summary>
    /// firma (html o plain text) per le mail in uscita
    /// </summary>
    [Unicode(false)]
    public string? og_firmamail { get; set; }

    /// <summary>
    /// nome utente per colegamento posta a server exchange &apos; fin qui rel 15/2010
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? og_exchuser { get; set; }

    /// <summary>
    /// Quali dati usare per connettersi al server di posta in uscita (A = Autenticata, stessi dati di quella in ingresso. N = Non autenticata, nome utente e pwd non necessari. L = Autenticata, con dati diversi rispetto alla connessione in ingresso.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? og_configu { get; set; }

    /// <summary>
    /// nome utente per colegamento posta a server exchange in uscita (se diverso da quello in entrata)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? og_exchuseru { get; set; }

    /// <summary>
    /// password per l&apos;account di posta (solo organiz.. interna ditta) relativo a og_exchuseru in uscita (se diverso da quello in entrata)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_pwdmailu { get; set; }

    /// <summary>
    /// La password in ingresso deve essere protetta.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? og_authsecure { get; set; }

    /// <summary>
    /// S = per la ricezione della posta si usa IMAP, altrimenti POP3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_useimap { get; set; } = null!;

    /// <summary>
    /// Nome utente account Facebook
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_fbuser { get; set; }

    /// <summary>
    /// Password account Facebook
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_fbpwd { get; set; }

    /// <summary>
    /// Nome utente account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_twitteruser { get; set; }

    /// <summary>
    /// Password account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_twitterpwd { get; set; }

    /// <summary>
    /// Nome utente account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_skypeuser { get; set; }

    /// <summary>
    /// Password account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? og_skypepwd { get; set; }

    /// <summary>
    /// numero di telefono diretto/interno
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? og_telefint { get; set; }

    /// <summary>
    /// Non operativo / obsoleto / non più nell&apos;azienda
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_old { get; set; } = null!;

    /// <summary>
    /// telefono Personale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? og_telefpers { get; set; }

    /// <summary>
    /// fax Personale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? og_faxpers { get; set; }

    /// <summary>
    /// ind. personale di posta el.
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? og_emailpers { get; set; }

    /// <summary>
    /// Cellulare Personale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? og_cellpers { get; set; }

    /// <summary>
    /// Progressivo contatto di riferimento
    /// </summary>
    public int og_contatto { get; set; }

    /// <summary>
    /// Identificativo status commerciale
    /// </summary>
    public short og_codstco { get; set; }

    /// <summary>
    /// Progressivo contatto che ha presentato il contatto corrente
    /// </summary>
    public int og_referente { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica certificata
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? og_emailpec { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int og_codleaddest { get; set; }

    /// <summary>
    /// Responsabile della risorsa-contatto nell&apos;ambito dell&apos;organizzazione
    /// </summary>
    public int og_responsabile { get; set; }

    /// <summary>
    /// Visibile dal modulo collegamento ad ecommerce S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_webvis { get; set; } = null!;

    /// <summary>
    /// Responsabile operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? og_coperatr { get; set; }

    /// <summary>
    /// Codice tipo status contatto
    /// </summary>
    public short og_codtpsc { get; set; }

    /// <summary>
    /// Note brevi
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? og_notebrevi { get; set; }

    /// <summary>
    /// ECommerce: codice contatto da app. esterna
    /// </summary>
    public int og_progrweb { get; set; }

    /// <summary>
    /// ECommerce: versione contatto da app. esterna
    /// </summary>
    public int og_versweb { get; set; }

    /// <summary>
    /// Gestisci solo lo stabilimento associato all&apos;utente o tutti gli stabilimenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_multistab { get; set; } = null!;

    /// <summary>
    /// Gestisci solo il sezionale contabile associato all&apos;utente o tutti i sezionali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string og_multisez { get; set; } = null!;

    [ForeignKey("og_codruaz")]
    [InverseProperty("organigs")]
    public virtual tabruaz og_codruazNavigation { get; set; } = null!;
}
