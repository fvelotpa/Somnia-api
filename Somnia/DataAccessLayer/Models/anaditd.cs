using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati soci / collaboratori familiari
/// </summary>
[PrimaryKey("codditt", "ds_numprogr")]
public partial class anaditd
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero progressivo
    /// </summary>
    [Key]
    public short ds_numprogr { get; set; }

    /// <summary>
    /// Numero progressivo anagrafica generale
    /// </summary>
    public int? ds_proanagr { get; set; }

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ds_dtinival { get; set; }

    /// <summary>
    /// Data fine   validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ds_dtfinval { get; set; }

    /// <summary>
    /// Professione abituale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_professio { get; set; } = null!;

    /// <summary>
    /// Società familiare:codice collaboratore (PAR)          [tabcpar]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ds_sfcodtcar { get; set; } = null!;

    /// <summary>
    ///                          % partecipazione agli utili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sfpercpa { get; set; }

    /// <summary>
    ///                          attività prevalente ?    (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ds_sfattprev { get; set; } = null!;

    /// <summary>
    ///                          numero mesi attività prevalente nell&apos;anno
    /// </summary>
    public short ds_sfmmatt { get; set; }

    /// <summary>
    ///                          % partecipazione rispetto al lavoro prestato in altre società
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sfpercal { get; set; }

    /// <summary>
    ///                          quota di reddito anno precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ds_sfreddap { get; set; }

    /// <summary>
    /// Società persone: codice qualifica       (CAS)          [tabsoca]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ds_spcodtcar { get; set; } = null!;

    /// <summary>
    ///                          % partecipazione agli utili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sppercpa { get; set; }

    /// <summary>
    ///                          socio accomandante ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ds_spaccfl { get; set; } = null!;

    /// <summary>
    ///                          se socio accomandante-quota capitale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ds_spaccquo { get; set; }

    /// <summary>
    ///                          attività prevalente ?    (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ds_spattprev { get; set; } = null!;

    /// <summary>
    ///                          numero mesi attività prevalente nell&apos;anno
    /// </summary>
    public short ds_spmmatt { get; set; }

    /// <summary>
    ///                          numero anni di esercizio della professione/attività
    /// </summary>
    public short ds_spnumann { get; set; }

    /// <summary>
    ///                          % partecipazione rispetto al lavoro prestato in altre società
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sppercal { get; set; }

    /// <summary>
    ///                          presenza di canoni di locazione non percepiti ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ds_spcanloc { get; set; } = null!;

    /// <summary>
    /// Società capitali : codice qualifica       (CAS)          [tabsoca]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ds_sccodtcar { get; set; } = null!;

    /// <summary>
    ///                          num.azioni/quote possedute
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? ds_scnumaz { get; set; }

    /// <summary>
    ///                          importo unitario azioni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ds_scimpaz { get; set; }

    /// <summary>
    ///                          num.iscrizione libro soci
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ds_scnumisc { get; set; } = null!;

    /// <summary>
    ///                          codice tipo azioni    (TAZ)          [tabctaz]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ds_sccttipaz { get; set; } = null!;

    /// <summary>
    ///                          se altro tipo:denominazione tipo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_scdaltroa { get; set; } = null!;

    /// <summary>
    ///                          socio da convocare ?  (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ds_scflconv { get; set; } = null!;

    /// <summary>
    ///                          dati contitolari-1&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_scconden1 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_scconcfi1 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_scconper1 { get; set; }

    /// <summary>
    ///                                                2&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_scconden2 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_scconcfi2 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_scconper2 { get; set; }

    /// <summary>
    ///                                                3&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_scconden3 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_scconcfi3 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_scconper3 { get; set; }

    /// <summary>
    ///                                                4&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_scconden4 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_scconcfi4 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_scconper4 { get; set; }

    /// <summary>
    ///                          titolo 1=in proprietà/2=in usufrutto/3=in nuda proprietà/4=in pego/5=intestazione fiduciaria/99=altro titolo
    /// </summary>
    public short? ds_sctitolo { get; set; }

    /// <summary>
    ///                          se altro titolo:descrizione titolo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_scdaltrot { get; set; } = null!;

    /// <summary>
    ///                          se in usufrutto-1&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_sctp2den1 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_sctp2cfi1 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sctp2per1 { get; set; }

    /// <summary>
    ///                                                2&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_sctp2den2 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_sctp2cfi2 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sctp2per2 { get; set; }

    /// <summary>
    ///                                                3&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_sctp2den3 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_sctp2cfi3 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sctp2per3 { get; set; }

    /// <summary>
    ///                          se nuda propr.-1&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_sctp3den1 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_sctp3cfi1 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sctp3per1 { get; set; }

    /// <summary>
    ///                                                2&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_sctp3den2 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_sctp3cfi2 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sctp3per2 { get; set; }

    /// <summary>
    ///                                                3&apos;sogg. denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ds_sctp3den3 { get; set; } = null!;

    /// <summary>
    ///                                                           codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ds_sctp3cfi3 { get; set; } = null!;

    /// <summary>
    ///                                                           % di possesso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ds_sctp3per3 { get; set; }
}
