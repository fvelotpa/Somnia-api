using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati aggiuntivi contabili
/// </summary>
[Table("anaditac")]
[Index("codditt", Name = "anaditac_codditt", IsUnique = true)]
public partial class anaditac
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data inizio prestazioni
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_dtinipre { get; set; }

    /// <summary>
    /// Data fine   prestazioni
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_dtfinpre { get; set; }

    /// <summary>
    /// Intestazione su bollati                   ? (S=intesta e numera autom./N=libro già intestato e numerato/P=solo intestazione, già numerato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_flintbol { get; set; } = null!;

    /// <summary>
    /// Libro giornale continuo a fine anno ? (S/N) S=come bus-8 N=chius. al 31/12 D=doppi progressivi e chiusure dopo il 31/12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_flgiobol { get; set; } = null!;

    /// <summary>
    /// Gestione ratei e risconti   ? (S/N/X X = si nuova gestione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_flrifboi { get; set; } = null!;

    /// <summary>
    /// Tipo rinumerazioni registrazioni       (0=no / 1-9)
    /// </summary>
    public short ac_tprinreg { get; set; }

    /// <summary>
    /// Descrizioni causali su bollato            (0=no / 1-4)
    /// </summary>
    public short ac_tpdesbol { get; set; }

    /// <summary>
    /// Stampa descrizioni aggiuntive    (pn_descr)      (0=no / 1-8)
    /// </summary>
    public short ac_tpdesagg { get; set; }

    /// <summary>
    /// codice aliquota IVA prioritaria     [tabciva]
    /// </summary>
    public short ac_cdtivapri { get; set; }

    /// <summary>
    /// Nome file xls per riclass. Cee
    /// </summary>
    [StringLength(50)]
    public string? ac_xlscee { get; set; }

    /// <summary>
    /// Nome file xls per riclassificato
    /// </summary>
    [StringLength(50)]
    public string? ac_xlsric { get; set; }

    /// <summary>
    /// Gest. punto/attività anche senza studi AS : S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_cespint { get; set; } = null!;

    /// <summary>
    /// Gest. percip./ritenute integrata con CG S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_percint { get; set; } = null!;

    /// <summary>
    /// Vecchia gest. iva esigibilità differita (vecchia = rel 8) ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_gesived { get; set; } = null!;

    /// <summary>
    /// Gest. effetti con chiusura cliente ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_gestefcc { get; set; } = null!;

    /// <summary>
    /// Gest. stanziamenti ? S/N/X X = SI in automatico al salva del ddt, con cancellazione alla creazione della fattura (come per la CA DC)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_geststanz { get; set; } = null!;

    /// <summary>
    /// Gest. ripartzione immediata competenza costi/ricavi su mese (N = no, S = si su base mese, E = si su base esercizio)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_gprincomp { get; set; } = null!;

    /// <summary>
    /// Nuovo sistema di calcolo provvigiono su incassato (S/N)  da net 2012
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_provvig2 { get; set; } = null!;

    /// <summary>
    /// Gestione lotti alfanumerico nuovo (S/N)  da net 2012 (se N il lotto alfanumerico è un progressivo, come fino Business NET 2011)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_lotti2 { get; set; } = null!;

    /// <summary>
    /// S/N: S = presentazione effetti in banca senza passare per il conto effetti (banca c/sbf a cliente) (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_rbnoconeff { get; set; } = null!;

    /// <summary>
    /// emissione docum. esegui contabilizzazione immediata: N = no, S = si, E = contab. + emiss. effetti, P = contab + elab provvig, T = contab + emiss eff + elab provvig
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_contabft { get; set; } = null!;

    /// <summary>
    /// S/N: tratta sconto cliente/articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_trattasca { get; set; } = null!;

    /// <summary>
    /// S/N: tratta sconto articolo/cl.cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_trattascb { get; set; } = null!;

    /// <summary>
    /// S/N: tratta sconto cliente / classe art.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_trattascc { get; set; } = null!;

    /// <summary>
    /// S/N: tratta sconto classe art/classe cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_trattascd { get; set; } = null!;

    /// <summary>
    /// S/N: tratta sconto generico articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_trattasce { get; set; } = null!;

    /// <summary>
    /// S/N: tratta sconto generico cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_trattascf { get; set; } = null!;

    /// <summary>
    /// S/N: Sconti: se S la classe di sconto cliente è data dal numero di listino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_clandalist { get; set; } = null!;

    /// <summary>
    /// Collega le dichiar. di intento da magazzino 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_mgdi { get; set; } = null!;

    /// <summary>
    /// Estensione di TABBOTR per ditta: T = BOLLI solo su tratte, E = bolli solo su operazioni esenti (es 2 euro se esportatore abituale articolo 8/C):, X = bolli sia su tratte che su operazioni esenti, D = se tolto la spunta in veboll/gsor non calcolo mai i bolli, else li calcolo sia su tratte che su operazioni esenti  
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_tipocalbolli { get; set; } = null!;

    /// <summary>
    /// Estensione di TABBOTR per ditta: 1 = Calcola i bolli ignorando il codice esenzione indicato in testata documento, 0 = calcola i bolli se in testata doc indicato un cod. esenzione iva 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_calcbollies { get; set; } = null!;

    /// <summary>
    /// riservato NTS per usi futuri
    /// </summary>
    public short ac_opz1 { get; set; }

    /// <summary>
    /// riservato NTS per usi futuri
    /// </summary>
    public short ac_opz2 { get; set; }

    /// <summary>
    /// riservato NTS per usi futuri
    /// </summary>
    public short ac_opz3 { get; set; }

    /// <summary>
    /// riservato NTS per usi futuri
    /// </summary>
    public short ac_opz4 { get; set; }

    /// <summary>
    /// riservato NTS per usi futuri
    /// </summary>
    public short ac_opz5 { get; set; }

    /// <summary>
    /// Nuova gestione mandati agente (&quot;S&quot; = gestione a mandati &quot;N&quot; = Vecchia gestione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_mandatiagente { get; set; } = null!;

    /// <summary>
    /// Se le spese del piede dei documenti con scorporo devono essere considerate ivate oppure no.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_speseivate { get; set; } = null!;

    /// <summary>
    /// Se l&apos;iva sulle spese di piede deve essere ripartita ai codici iva utilizzati nelle righe del documento
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ac_speseripariva { get; set; } = null!;

    /// <summary>
    /// Il codice iva sulle spese di incasso viene calcolato in base all&apos;&apos;imponibile maggiore presente tra le righe
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ac_speincmaxiva { get; set; }

    /// <summary>
    /// Unita&apos; di misura da proporre in creazione nuovi articoli
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ac_arunmis { get; set; } = null!;

    /// <summary>
    /// Codice Iva da proporre in creazione nuovi articoli
    /// </summary>
    public short ac_arcodiva { get; set; }

    /// <summary>
    /// Codice Controp. vendita da proporre in creazione nuovi articoli
    /// </summary>
    public short ac_arcontrop { get; set; }

    /// <summary>
    /// Codice Controp. acquisti da proporre in creazione nuovi articoli
    /// </summary>
    public short ac_arcontroa { get; set; }

    /// <summary>
    /// Codice Controp. scarichi a prod da proporre in creazione nuovi articoli
    /// </summary>
    public short ac_arcontros { get; set; }

    /// <summary>
    /// (S/N) S = assegna numero di protocollo acquisti direttamente in fase di registrazione documento di magazzino; N = protocollo assegnato in fase di contabilizzazione documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_protdocric { get; set; } = null!;

    /// <summary>
    /// S/N: se S i leads avranno le destinazioni diverse, esattamente come i clienti (da gestire post rilascio di cube 2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_leaddestdiv { get; set; } = null!;

    /// <summary>
    /// Le offerte acquisiscono la gestione completa del taglie\colori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_offertetco { get; set; } = null!;

    /// <summary>
    /// Produzione - Gestione separata tempi uomo e macchina
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_tempum { get; set; } = null!;

    /// <summary>
    /// Gestione Avanzata Prezzi\Sconti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_gaps { get; set; } = null!;

    /// <summary>
    /// Gestione multi-sezionali contabili
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_multisez { get; set; } = null!;

    /// <summary>
    /// Valenza Listino In Gestione Avanzata Prezzi\Sconti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_gapstipolist { get; set; } = null!;

    /// <summary>
    /// Gestisci seconda dichiarazione di intenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_di2dich { get; set; } = null!;

    [ForeignKey("codditt")]
    [InverseProperty("anaditac")]
    public virtual tabanaz coddittNavigation { get; set; } = null!;

    [InverseProperty("coddittNavigation")]
    public virtual ICollection<tabesco> tabescos { get; set; } = new List<tabesco>();
}
