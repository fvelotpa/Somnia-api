using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica generale
/// </summary>
[Table("anagen")]
[Index("ag_estpariva", Name = "anagen_ag_estpariva")]
public partial class anagen
{
    /// <summary>
    /// Progressivo generale
    /// </summary>
    [Key]
    public int ag_codanag { get; set; }

    /// <summary>
    /// Rag.sociale/Cognome-Nome
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ag_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale  (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ag_descr2 { get; set; }

    /// <summary>
    /// Sede anagrafica:Indirizzo (sede anagrafica = indirizzo 0 ; cod.sede 1)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? ag_indir { get; set; }

    /// <summary>
    ///                         Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ag_cap { get; set; }

    /// <summary>
    ///                         Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ag_citta { get; set; }

    /// <summary>
    ///                         Provincia  (EE se estero)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ag_prov { get; set; }

    /// <summary>
    ///                         Codice stato estero
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ag_stato { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? ag_codfis { get; set; }

    /// <summary>
    /// Partita Iva attribuita in Italia
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? ag_pariva { get; set; }

    /// <summary>
    ///                         Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ag_telef { get; set; }

    /// <summary>
    ///                         Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ag_faxtlx { get; set; }

    /// <summary>
    /// Cod. valuta
    /// </summary>
    public short ag_valuta { get; set; }

    /// <summary>
    /// Cod. Lingua
    /// </summary>
    public short ag_codling { get; set; }

    /// <summary>
    /// Data ora ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ag_ultagg { get; set; }

    /// <summary>
    /// Cod. destinazione merce
    /// </summary>
    public int ag_destin { get; set; }

    /// <summary>
    /// cod. dest. pagamenti
    /// </summary>
    public int ag_destpag { get; set; }

    /// <summary>
    /// Note 1 (brevi)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ag_note { get; set; }

    /// <summary>
    /// Note 2 (estese)
    /// </summary>
    [Unicode(false)]
    public string? ag_note2 { get; set; }

    /// <summary>
    ///                         Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ag_email { get; set; }

    /// <summary>
    /// Sito Web : Indirizzo Web Server
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ag_website { get; set; }

    /// <summary>
    ///                         Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_usaem { get; set; } = null!;

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ag_opnome { get; set; }

    /// <summary>
    ///                 Userid per sito web
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ag_webuid { get; set; }

    /// <summary>
    ///                 Password per sito web
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ag_webpwd { get; set; }

    /// <summary>
    ///                              Sesso (Maschio/Femmina/S=pers.giuridica)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_sesso { get; set; } = null!;

    /// <summary>
    /// Dati di nascita o costituzione : Data di nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ag_datnasc { get; set; }

    /// <summary>
    ///                                            Descrizione comune o stato estero di nascita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ag_citnasc { get; set; }

    /// <summary>
    ///                                            Cod.provincia se Italia o EE se estero
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ag_pronasc { get; set; }

    /// <summary>
    ///                                            Codice Stato estero di nascita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ag_stanasc { get; set; }

    /// <summary>
    ///                      numero identificazione fiscale estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? ag_codfisest { get; set; }

    /// <summary>
    /// Telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ag_cell { get; set; }

    /// <summary>
    ///                              Titolo (es: Ing.)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ag_titolo { get; set; }

    /// <summary>
    /// Tipo soggetto : persona Fisica o Giuridica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_persfg { get; set; } = null!;

    /// <summary>
    /// Professionista (S/N) ( cioe&apos; : soggetto a ritenuta d&apos;acconto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_profes { get; set; } = null!;

    /// <summary>
    /// Condominio (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_condom { get; set; } = null!;

    /// <summary>
    /// Tipo sogg. iva (Normale, escL. da Iva11, Intracee, Extracee, Rsm, Dogana)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_tpsogiva { get; set; } = null!;

    /// <summary>
    ///                         Codice comune Italia   ( ovvero indicare lo stato)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? ag_codcomu { get; set; }

    /// <summary>
    /// sede 5-progr.sede luogo es. attività estero  (persona fisica)  (cod.indirizzo = 4)
    /// </summary>
    public int ag_destcorr { get; set; }

    /// <summary>
    /// sede 3-progr.sede legale o res. italiana o dom fisc in italia     (cod.indirizzo = 2)
    /// </summary>
    public int ag_destsedel { get; set; }

    /// <summary>
    /// sede 2-progr.sede domicilio fiscale per provv. amm.  (cod.indirizzo = 1)
    /// </summary>
    public int ag_destdomf { get; set; }

    /// <summary>
    /// sede 4-progr.sede residenza o sede legale estera   (cod.indirizzo = 3)
    /// </summary>
    public int ag_destresan { get; set; }

    /// <summary>
    /// Sigla ricerca
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ag_siglaric { get; set; }

    /// <summary>
    /// Se Persona Fisica : Cognome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ag_cognome { get; set; }

    /// <summary>
    ///                              Nome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ag_nome { get; set; }

    /// <summary>
    ///                                            Codice comune se Italia ,    ovvero        null
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? ag_codcomn { get; set; }

    /// <summary>
    ///                      codice 1&apos; nazionalità (Tab.stati esteri) (blank=Italia) #
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ag_nazion1 { get; set; }

    /// <summary>
    ///                      codice 2&apos; nazionalità
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ag_nazion2 { get; set; }

    /// <summary>
    /// anagrafica di interesse generale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_intgen { get; set; } = null!;

    /// <summary>
    ///                         Stato federato/contea
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ag_statofed { get; set; }

    /// <summary>
    /// Soggetto  residente S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_soggresi { get; set; } = null!;

    /// <summary>
    /// Omocodice S/N (se S non controlla cod. fiscale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_omocodice { get; set; } = null!;

    /// <summary>
    /// Soggetto NR : codice stato estero (x cod.ISO)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ag_estcodiso { get; set; }

    /// <summary>
    ///                      numero identificativo IVA stato estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? ag_estpariva { get; set; }

    /// <summary>
    /// Tipo di assoggettamento a ritenuta d&apos;acconto   (tabrtac)
    /// </summary>
    public short ag_codrtac { get; set; }

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ag_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ag_longitud { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica certificata
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ag_emailpec { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica SDI
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ag_emailsdi { get; set; }

    /// <summary>
    /// Numero dipendenti
    /// </summary>
    public int ag_numdip { get; set; }

    /// <summary>
    /// Data costituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ag_datacost { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ag_dtiniatt { get; set; }

    /// <summary>
    /// Data cessazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ag_dtcessaz { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento da Cribis
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ag_cbultagg { get; set; }

    /// <summary>
    /// Cod. Attività ATECO
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? ag_codatec { get; set; }

    /// <summary>
    /// Descr. attività ATECO
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ag_desatec { get; set; }

    [InverseProperty("as_codanagNavigation")]
    public virtual ICollection<anasto> anastos { get; set; } = new List<anasto>();

    [InverseProperty("dd_codanagNavigation")]
    public virtual ICollection<destgen> destgens { get; set; } = new List<destgen>();
}
