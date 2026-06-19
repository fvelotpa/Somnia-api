using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("qtm_progr", "codditt")]
[Table("nqtransmatr")]
public partial class nqtransmatr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo delle transazioni
    /// </summary>
    [Key]
    public int qtm_progr { get; set; }

    /// <summary>
    /// data esecuzione transazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qtm_dattrans { get; set; }

    /// <summary>
    /// Transazione stampata e vistata implicitamente da utente NTS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_trattato { get; set; } = null!;

    /// <summary>
    /// &quot;AU&quot;=Agg.Utenti / &quot;AM&quot;=Agg.Moduli / &quot;DW&quot;=Downgrade / &quot;ND&quot;=Nuova Demo / &quot;NK&quot;=NuovaChiaveDef / &quot;KD&quot;=Rigenerata chiave def / &quot;PR&quot;=PIVA Rive esistente / &quot;PN&quot;=PIVA NTS esiste / &quot;PO&quot;=PIVA OVN esiste / &quot;PV&quot;=PIVA RIVE NON ATTIVO esiste /&quot;PT&quot;=PIVA Potenziale esist
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string qtm_tipoop { get; set; } = null!;

    /// <summary>
    /// nome Utente che ha eseguito la trans. (operat)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string qtm_opnome { get; set; } = null!;

    /// <summary>
    /// cod. organig di chi ha effettuato la transazione
    /// </summary>
    public int qtm_codorga { get; set; }

    /// <summary>
    /// cod. cliente  di chi ha fatto la transazione (cod. del partner, oppure del uf, 0=se INTERNO)
    /// </summary>
    public int? qtm_contotrans { get; set; }

    /// <summary>
    /// Prodotto (BUS) da tabsspr
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string qtm_codsspr { get; set; } = null!;

    /// <summary>
    /// tipo chiave (es BX/BE/WX/WE)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string qtm_tipochiave { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string qtm_matric { get; set; } = null!;

    /// <summary>
    /// cod articolo (forse non serve ...)-&gt; artico
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? qtm_codart { get; set; }

    /// <summary>
    /// Tipo installazione rilascio R=rivenditore U=utente finale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_tipor { get; set; } = null!;

    /// <summary>
    /// progressivo anagrafica licenziatario
    /// </summary>
    public int qtm_anaprogr { get; set; }

    /// <summary>
    /// codice cliente (cod del rivenditore se tipor=R, cod del ciente diretto , se tipor=U) (se cambia riventitore, nuova chiave !!)
    /// </summary>
    public int qtm_conto { get; set; }

    /// <summary>
    /// num. contratto ass. attuale
    /// </summary>
    public int qtm_numcontr { get; set; }

    /// <summary>
    /// Stato attuale contratto C=in corso, S=sospeso, D=disdettato A=in corso di attivazione N=non a contratto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_status { get; set; } = null!;

    /// <summary>
    /// Cod canale (es. : ut.fin/rivenditore/altro)
    /// </summary>
    public short qtm_codcana { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? qtm_note { get; set; }

    /// <summary>
    /// controllo chiavi multiple : N=No, P=principale, S=secondaria
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_multkey { get; set; } = null!;

    /// <summary>
    /// tipo chiave del prodotto della chiave primaria (è diverso solo se la matricola è di tipo secondaria)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string qtm_primtipoch { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio  della chiave primaria ( è diversa solo se la matricola è di tipo secondaria)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string qtm_primmatric { get; set; } = null!;

    /// <summary>
    /// stato di rilascio della chiave : D=demo V=in attesa verifica da parte NTS C=verificata in atesa di contratto D=rialsciata def. A=scaricata def in attesa di verifica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_statuskey { get; set; } = null!;

    /// <summary>
    /// è chiave definitiva?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_keydef { get; set; } = null!;

    /// <summary>
    /// è chiave demo?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_keydemo { get; set; } = null!;

    /// <summary>
    /// è chiave rivenditore?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_keyrive { get; set; } = null!;

    /// <summary>
    /// release actkey  ( es &apos;2011&apos;...) come in tabssre
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qtm_codssre { get; set; } = null!;

    /// <summary>
    /// Nr. utenti su questa release (dopo aggiunta o riduzione utenti)
    /// </summary>
    public short qtm_utenti { get; set; }

    /// <summary>
    /// Stringa opzioni
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qtm_stropzioni { get; set; }

    /// <summary>
    /// chiave di attivazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qtm_stractkey { get; set; }

    /// <summary>
    /// data rilascio  /data installazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qtm_dtrilascio { get; set; }

    /// <summary>
    /// (Solo tipor=R) dataricezione disdetta (solo se qma_status=disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qtm_datdisdric { get; set; }

    /// <summary>
    /// (Solo tipor=R) data decorrenza disdetta (solo se qma_status=disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qtm_datdisd { get; set; }

    /// <summary>
    /// data scadenza chiave attivazione in quella release
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qtm_datascad { get; set; }

    /// <summary>
    /// data scadenza canone &apos;NON GESTITO, NON SERVE
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qtm_datscadcan { get; set; }

    /// <summary>
    /// data decorrenza canone &apos;NON GESTITO, NON SERVE
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qtm_datdecan { get; set; }

    /// <summary>
    /// Numero utenti aggiunto (+) o tolto (-)
    /// </summary>
    public short? qtm_numutenadd { get; set; }

    /// <summary>
    /// Numero moduli acquistati aggiunti &apos;comodo per backoffice, calcolati (o tolti , se -)
    /// </summary>
    public short? qtm_modacqnew { get; set; }

    /// <summary>
    /// Numero moduli attivi aggiunti &apos;comodo per backoffice, calcolati (o tolti , se -)
    /// </summary>
    public short? qtm_modattnew { get; set; }

    /// <summary>
    /// Contratto: 0 = NO / 1 = Contratto 2008 (default per ora) / 2 = Contratto 2009,futuro / 3 = Contratto sanato / 4 = Contratto pregresso (def per la conversione) / 5 = Contratto 2002 / 6 = Contratto 2000 / 7 = Contratto pre 2000
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? qtm_contrfirm { get; set; }

    /// <summary>
    /// protetta da chiave hardware?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_chiavehw { get; set; } = null!;

    /// <summary>
    /// numero max di collegamenti
    /// </summary>
    public short qtm_maxcolleg { get; set; }

    /// <summary>
    /// deriva da parco concorrente ? s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtm_parcconc { get; set; } = null!;

    /// <summary>
    /// revisione /id rinnovo del contratto, al momento della variazione  della matricola (es. della aggiumta utenti o moduli )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qtm_rev { get; set; }
}
