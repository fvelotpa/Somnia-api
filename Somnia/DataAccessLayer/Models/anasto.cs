using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica generale
/// </summary>
[PrimaryKey("as_codanag", "as_datini")]
[Table("anasto")]
[Index("as_estpariva", Name = "anasto_ag_estpariva")]
public partial class anasto
{
    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int as_codanag { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime as_datini { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime as_datfin { get; set; }

    /// <summary>
    /// Rag.sociale/descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string as_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale/descrione (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? as_descr2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? as_indir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? as_cap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? as_citta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? as_prov { get; set; }

    /// <summary>
    /// Stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? as_stato { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? as_codfis { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? as_pariva { get; set; }

    /// <summary>
    /// Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? as_telef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? as_faxtlx { get; set; }

    /// <summary>
    /// Cod. valuta
    /// </summary>
    public short as_valuta { get; set; }

    /// <summary>
    /// Cod. Lingua
    /// </summary>
    public short as_codling { get; set; }

    /// <summary>
    /// Cod. destinazione merce
    /// </summary>
    public int as_destin { get; set; }

    /// <summary>
    /// cod. dest. pagamenti
    /// </summary>
    public int as_destpag { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? as_note { get; set; }

    /// <summary>
    /// Note conto
    /// </summary>
    [Unicode(false)]
    public string? as_note2 { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? as_email { get; set; }

    /// <summary>
    /// Indirizzo Web Server
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? as_website { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_usaem { get; set; } = null!;

    /// <summary>
    /// userid per sito web
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? as_webuid { get; set; }

    /// <summary>
    /// password per sito web
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? as_webpwd { get; set; }

    /// <summary>
    /// sesso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_sesso { get; set; } = null!;

    /// <summary>
    /// data nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_datnasc { get; set; }

    /// <summary>
    /// Città di nascita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? as_citnasc { get; set; }

    /// <summary>
    /// Provincia di nascita
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? as_pronasc { get; set; }

    /// <summary>
    /// Stato di nascita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? as_stanasc { get; set; }

    /// <summary>
    /// cod. identificativo fiscale estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? as_codfisest { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? as_cell { get; set; }

    /// <summary>
    /// Titolo (es: Ing.)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? as_titolo { get; set; }

    /// <summary>
    /// Tipo soggetto : persona Fisica o Giuridica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_persfg { get; set; } = null!;

    /// <summary>
    /// Professionista (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_profes { get; set; } = null!;

    /// <summary>
    /// Condominio (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_condom { get; set; } = null!;

    /// <summary>
    /// Tipo sogg. iva (Normale, escL. da Iva11, Intracee, Extracee, Rsm, Dogana)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_tpsogiva { get; set; } = null!;

    /// <summary>
    /// Cod. comune
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? as_codcomu { get; set; }

    /// <summary>
    /// cod. indir. 4
    /// </summary>
    public int as_destcorr { get; set; }

    /// <summary>
    /// cod. indir. 2
    /// </summary>
    public int as_destsedel { get; set; }

    /// <summary>
    /// cod. indir. 1
    /// </summary>
    public int as_destdomf { get; set; }

    /// <summary>
    /// cod. indir. 3
    /// </summary>
    public int as_destresan { get; set; }

    /// <summary>
    /// Sigla ricerca
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? as_siglaric { get; set; }

    /// <summary>
    /// Cognome distinto (solo PF)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? as_cognome { get; set; }

    /// <summary>
    /// Nome distinto (solo PF)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? as_nome { get; set; }

    /// <summary>
    /// Cod. comune di nascita
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? as_codcomn { get; set; }

    /// <summary>
    /// nazionalità 1 (cod. di nazionalità)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? as_nazion1 { get; set; }

    /// <summary>
    /// nazionalità 2
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? as_nazion2 { get; set; }

    /// <summary>
    /// anagrafica di interesse generale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_intgen { get; set; } = null!;

    /// <summary>
    /// stato federato/contea
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? as_statofed { get; set; }

    /// <summary>
    /// Soggetto  residente S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_soggresi { get; set; } = null!;

    /// <summary>
    /// Omocodice S/N (se S non controlla cod. fiscale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_omocodice { get; set; } = null!;

    /// <summary>
    /// Soggetto NR : codice stato estero (x cod.ISO)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? as_estcodiso { get; set; }

    /// <summary>
    ///                      numero identificativo IVA stato estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? as_estpariva { get; set; }

    /// <summary>
    /// Tipo di assoggettamento a ritenuta d&apos;acconto   (tabrtac)
    /// </summary>
    public short as_codrtac { get; set; }

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? as_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? as_longitud { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica certificata
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? as_emailpec { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica SDI
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? as_emailsdi { get; set; }

    /// <summary>
    /// Numero dipendenti
    /// </summary>
    public int as_numdip { get; set; }

    /// <summary>
    /// Data costituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_datacost { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_dtiniatt { get; set; }

    /// <summary>
    /// Data cessazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_dtcessaz { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento da Cribis
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_cbultagg { get; set; }

    /// <summary>
    /// Cod. Attività ATECO
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? as_codatec { get; set; }

    /// <summary>
    /// Descr. attività ATECO
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? as_desatec { get; set; }

    [ForeignKey("as_codanag")]
    [InverseProperty("anastos")]
    public virtual anagen as_codanagNavigation { get; set; } = null!;
}
