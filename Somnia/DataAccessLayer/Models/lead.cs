using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Leads (aziende/sogg. potenziali)
/// </summary>
[PrimaryKey("codditt", "le_codlead", "le_codleaddest")]
[Index("le_conto", "codditt", Name = "leads_leads_conto")]
[Index("le_opinc", "codditt", Name = "leads_leads_opinc")]
public partial class lead
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice lead (id sul server; se provv. = id lead provv del client remoto)
    /// </summary>
    [Key]
    public int le_codlead { get; set; }

    /// <summary>
    /// Rag.sociale/descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string le_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale/descrione (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? le_descr2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? le_indir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? le_cap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? le_citta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? le_prov { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? le_codfis { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? le_pariva { get; set; }

    /// <summary>
    /// Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? le_telef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? le_faxtlx { get; set; }

    /// <summary>
    /// Contatto (persona)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? le_contatt { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_ultagg { get; set; }

    /// <summary>
    /// Cod. zona
    /// </summary>
    public short le_zona { get; set; }

    /// <summary>
    /// Cod. categoria
    /// </summary>
    public short le_categ { get; set; }

    /// <summary>
    /// Cod. Agente
    /// </summary>
    public short le_agente { get; set; }

    /// <summary>
    /// Banca appoggio (nome)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? le_banc1 { get; set; }

    /// <summary>
    /// Banca appoggio (filiale/sede)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? le_banc2 { get; set; }

    /// <summary>
    /// Cod. Abi banca d&apos;appoggio
    /// </summary>
    public int le_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca d&apos;appoggio
    /// </summary>
    public int le_cab { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? le_note { get; set; }

    /// <summary>
    /// Stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? le_stato { get; set; }

    /// <summary>
    /// Cod. 2.o agente
    /// </summary>
    public short le_agente2 { get; set; }

    /// <summary>
    /// Note conto
    /// </summary>
    [Unicode(false)]
    public string? le_note2 { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? le_email { get; set; }

    /// <summary>
    /// Indirizzo Web Server
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? le_website { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_usaem { get; set; } = null!;

    /// <summary>
    /// Cod. Lingua
    /// </summary>
    public short le_codling { get; set; }

    /// <summary>
    /// Status (A:attivo=cliente, I=inattivo, P=potenziale=lead)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_status { get; set; } = null!;

    /// <summary>
    /// Cod.canale di vendita
    /// </summary>
    public short le_codcana { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? le_opnome { get; set; }

    /// <summary>
    /// userid per sito web
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? le_webuid { get; set; }

    /// <summary>
    /// password per sito web
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? le_webpwd { get; set; }

    /// <summary>
    /// cod. conto (di anagra) per i trasformati in clienti
    /// </summary>
    public int le_conto { get; set; }

    /// <summary>
    /// Sigla ricerca
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? le_siglaric { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? le_cell { get; set; }

    /// <summary>
    /// Titolo (es: Ing.)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? le_titolo { get; set; }

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? le_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short le_libint1 { get; set; }

    /// <summary>
    /// cod. concorrente principale (-&gt;tabcptr)
    /// </summary>
    public short le_codcptr { get; set; }

    /// <summary>
    /// cod. conto del partner -&gt;anagra
    /// </summary>
    public int le_codpartn { get; set; }

    public int le_opinc { get; set; }

    /// <summary>
    /// Cod. modalità acqusiiz. lead/opportun.
    /// </summary>
    public short le_codperv { get; set; }

    /// <summary>
    /// cod. destinaz. (se legato al conto) .... : sotto nuovi
    /// </summary>
    public int le_coddest { get; set; }

    /// <summary>
    /// Classe sconto
    /// </summary>
    public short le_clascon { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short le_listino { get; set; }

    /// <summary>
    /// Server : Data/ora ultimo agg. (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_servdtua { get; set; }

    /// <summary>
    /// Server : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_servdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : cod. lead provvisorio (per gli inseriti non ancora aggiornati sul server.)
    /// </summary>
    public int le_clircodlprov { get; set; }

    /// <summary>
    /// client remoto : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_clirdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : aggiornato s/n (se ciè stato inserito, modificato, cancellato dall&apos;ultima sincronia)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_clirupdated { get; set; } = null!;

    /// <summary>
    /// client remoto : Data/ora ultimo agg. (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_clirdtua { get; set; }

    /// <summary>
    /// client/client remoto : id di outlook (non usato: potrebbero essere molti nel server...)
    /// </summary>
    public int le_idoutlo { get; set; }

    /// <summary>
    /// Conc. aut. privacy
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_privacy { get; set; } = null!;

    /// <summary>
    /// Già contattato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_contattato { get; set; } = null!;

    /// <summary>
    /// Non interessato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_nonint { get; set; } = null!;

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? le_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? le_longitud { get; set; }

    /// <summary>
    /// In lavorazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? le_inlavoraz { get; set; }

    /// <summary>
    /// Note Lead
    /// </summary>
    [Unicode(false)]
    public string? le_notelead { get; set; }

    /// <summary>
    /// Identificativo status commerciale
    /// </summary>
    public short le_codstco { get; set; }

    /// <summary>
    /// Codice Lead Capogruppo
    /// </summary>
    public int le_capogruppo { get; set; }

    /// <summary>
    /// Cod. campagna
    /// </summary>
    public short le_codcamp { get; set; }

    /// <summary>
    /// Visibile dal modulo collegamento ad ecommerce S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_webvis { get; set; } = null!;

    /// <summary>
    /// ECommerce: codice lead da app. esterna
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? le_codleadweb { get; set; }

    /// <summary>
    /// ECommerce: versione lead da app. esterna
    /// </summary>
    public int le_versweb { get; set; }

    /// <summary>
    /// Autorizzazione privacy 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_privacy2 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_privacy3 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_privacy4 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_privacy5 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_privacy6 { get; set; } = null!;

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_privacyscad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_privacy2scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_privacy3scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_privacy4scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_privacy5scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_privacy6scad { get; set; }

    /// <summary>
    /// Codice Classificazione clienti 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla1 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla2 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla3 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla4 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla5 { get; set; } = null!;

    /// <summary>
    /// Cod. 3.o agente
    /// </summary>
    public short le_agente3 { get; set; }

    /// <summary>
    /// Cod. 4.o agente
    /// </summary>
    public short le_agente4 { get; set; }

    /// <summary>
    /// Cod. 5.o agente
    /// </summary>
    public short le_agente5 { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica certificata
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? le_emailpec { get; set; }

    /// <summary>
    /// Data/ora inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_dtorins { get; set; }

    /// <summary>
    /// Stampa prezzi su Offerte
    /// </summary>
    public int le_przstpoff { get; set; }

    /// <summary>
    /// Stampa prezzi su Preventivi
    /// </summary>
    public int le_przstpprev { get; set; }

    /// <summary>
    /// Stampa prezzi su Impegni Cliente
    /// </summary>
    public int le_przstpimp { get; set; }

    /// <summary>
    /// Stampa prezzi su DDT Emessi
    /// </summary>
    public int le_przstpddte { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Offerte
    /// </summary>
    public int le_tipoprzstpoff { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Preventivi
    /// </summary>
    public int le_tipoprzstpprev { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Impegni Clienti
    /// </summary>
    public int le_tipoprzstpimp { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su DDT Emessi
    /// </summary>
    public int le_tipoprzstpddte { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    [Key]
    public int le_codleaddest { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_xtipo1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xtipo2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xtipo3 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr1 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr2 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr3 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr4 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr5 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr6 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr7 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr8 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr9 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string le_xdescr10 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string le_xdesext1 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string le_xdesext2 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string le_xdesext3 { get; set; } = null!;

    [Unicode(false)]
    public string? le_xmemo1 { get; set; }

    [Unicode(false)]
    public string? le_xmemo2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_xdata1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_xdata2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_xdata3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_xdata4 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_xdata5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_xnum10 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck4 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck5 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck6 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck7 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck8 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck9 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcheck10 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcombo1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcombo2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_xcombo3 { get; set; } = null!;

    /// <summary>
    /// Settore merceologico
    /// </summary>
    public int le_codsetm { get; set; }

    /// <summary>
    /// Rating di affidamento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? le_rating { get; set; }

    /// <summary>
    /// Data acquisizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_dtaper { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime le_datfin { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime le_datini { get; set; }

    /// <summary>
    /// Data costituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_datacost { get; set; }

    /// <summary>
    /// Stato attività
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string le_statoatt { get; set; } = null!;

    /// <summary>
    /// Numero dipendenti
    /// </summary>
    public int le_numdip { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_dtiniatt { get; set; }

    /// <summary>
    /// Data cessazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_dtcessaz { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento da Cribis
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? le_cbultagg { get; set; }

    /// <summary>
    /// Cod. Attività ATECO
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? le_codatec { get; set; }

    /// <summary>
    /// Descr. attività ATECO
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? le_desatec { get; set; }
}
