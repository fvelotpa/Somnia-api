using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafiche Ditte
/// </summary>
[Table("tabanaz")]
public partial class tabanaz
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Anagr. Azienda (1)
    /// </summary>
    public short tb_codanaz { get; set; }

    /// <summary>
    /// Ragione sociale az. (1.parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_azrags1 { get; set; }

    /// <summary>
    /// Ragione sociale az. (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_azrags2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? tb_azindir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tb_azcap { get; set; }

    /// <summary>
    /// Citta&apos;/Localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_azcitta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_azprov { get; set; }

    /// <summary>
    /// Codice Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tb_azcodf { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? tb_azpiva { get; set; }

    /// <summary>
    /// Mastro clienti abituale
    /// </summary>
    public int tb_mascli_1 { get; set; }

    public int tb_mascli_2 { get; set; }

    public int tb_mascli_3 { get; set; }

    public int tb_mascli_4 { get; set; }

    public int tb_mascli_5 { get; set; }

    public int tb_mascli_6 { get; set; }

    public int tb_mascli_7 { get; set; }

    public int tb_mascli_8 { get; set; }

    public int tb_mascli_9 { get; set; }

    public int tb_mascli_10 { get; set; }

    /// <summary>
    /// Mastro fornitori abituale
    /// </summary>
    public int tb_masfor_1 { get; set; }

    public int tb_masfor_2 { get; set; }

    public int tb_masfor_3 { get; set; }

    public int tb_masfor_4 { get; set; }

    public int tb_masfor_5 { get; set; }

    public int tb_masfor_6 { get; set; }

    public int tb_masfor_7 { get; set; }

    public int tb_masfor_8 { get; set; }

    public int tb_masfor_9 { get; set; }

    public int tb_masfor_10 { get; set; }

    /// <summary>
    /// Mese chiusura esercizio (PER COMPAT.8.0 E PREC)
    /// </summary>
    public short tb_mesech { get; set; }

    /// <summary>
    /// Credito Iva ultima liquidazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crediva { get; set; }

    /// <summary>
    /// Ufficio Iva competente
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_uffiva { get; set; }

    /// <summary>
    /// Esercizio Corrente (tabella esercizi per ditta)
    /// </summary>
    public short tb_escomp { get; set; }

    public short tb_codatt { get; set; }

    /// <summary>
    /// Tipo liquidazione Mensile/Trimestrale (...)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mentri { get; set; } = null!;

    /// <summary>
    /// Data ultima liquidazione mensile
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulliq { get; set; }

    /// <summary>
    /// Importo resisuo 1.o Plafond Acq. Esenzione Iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_plafond { get; set; }

    /// <summary>
    /// Gest.partite (C/F/N/S C=solo clienti F=solo fornitori N=ne&apos; cli nè forn S=entrambi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ventil { get; set; } = null!;

    public short tb_aztmacq_1 { get; set; }

    public short tb_aztmacq_2 { get; set; }

    public short tb_aztmacq_3 { get; set; }

    public short tb_aztmacq_4 { get; set; }

    public short tb_aztmacq_5 { get; set; }

    public short tb_aztmacq_6 { get; set; }

    public short tb_aztmacq_7 { get; set; }

    public short tb_aztmacq_8 { get; set; }

    public short tb_aztmacq_9 { get; set; }

    /// <summary>
    /// Data reg. ultima stampa def. Libro Giornale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtullg { get; set; }

    /// <summary>
    /// Num. Reg. ultima stampa def. Libro Giornale
    /// </summary>
    public int tb_rgullg { get; set; }

    /// <summary>
    /// Progr. Riga ultima stampa def. Libro Giornale
    /// </summary>
    public int tb_riullg { get; set; }

    /// <summary>
    /// Progr. Dare ultima stampa def. Libro Giornale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_prdalg { get; set; }

    /// <summary>
    /// Progr. Avere ultima stampa def. Libro Giornale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_pravlg { get; set; }

    /// <summary>
    /// Data reg. ultimo stampa partitari def.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulel { get; set; }

    /// <summary>
    /// Num. Reg. ultimo stampa partitari def.
    /// </summary>
    public int tb_rgulel { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtulgm { get; set; }

    public int tb_riulgm { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prcagm { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prscgm { get; set; }

    /// <summary>
    /// Data ultimo aggiornam. Progressivi Magazzino
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulap { get; set; }

    /// <summary>
    /// Data ultima camcellazione Mov. Magazzino
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulst { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtatsw { get; set; }

    public int tb_oratsw { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtavsw { get; set; }

    public int tb_oravsw { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtulrv { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtulsv { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_recuiva { get; set; }

    /// <summary>
    /// Acconto iva versato a Dicembre
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ac12iva { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtulrci { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtulrcv { get; set; }

    public int tb_rgulrci { get; set; }

    public int tb_rgulrcv { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento C.A.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulaca { get; set; }

    /// <summary>
    /// Data di nascita (PF)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datnasc { get; set; }

    /// <summary>
    /// Localita&apos; di nascita (PF)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_locnasc { get; set; }

    /// <summary>
    /// Prov. di nascita (PF)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_pronasc { get; set; }

    /// <summary>
    /// Sesso (M/F/S=pers giuridica)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sesso { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_perfis { get; set; } = null!;

    /// <summary>
    /// Cod. Natura giuridica [tabngiu]
    /// </summary>
    public short tb_natura { get; set; }

    /// <summary>
    /// Descrizione attività ATECO
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_descatt { get; set; }

    public short tb_subcdat { get; set; }

    /// <summary>
    /// Data ultima elab. project
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtulppj { get; set; }

    /// <summary>
    /// Data ultima elab. MRP
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtulmrp { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_plafond2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_plafond3 { get; set; }

    /// <summary>
    /// Data ultima el. plafond 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulplaf { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtulplaf2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_dtulplaf3 { get; set; }

    /// <summary>
    /// Codice attività ATECO prevalente
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codattx { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_multatt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_regautotr { get; set; } = null!;

    /// <summary>
    /// Credito Iva compensabile ultima dich.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crivacomp { get; set; }

    /// <summary>
    /// Credito Iva compensabile utilizzato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crivacut { get; set; }

    /// <summary>
    /// Credito Iva compensabile in corso d&apos;anno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crivacompa { get; set; }

    /// <summary>
    /// Credito Iva compensabile in corso d&apos;anno utilizzato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crivacuta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_intraper { get; set; } = null!;

    /// <summary>
    ///  ...... (fin qui : rel 8)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_intraperacq { get; set; } = null!;

    /// <summary>
    /// cod. pdc
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_azcodpcon { get; set; } = null!;

    /// <summary>
    /// Cod. anagr. generale della ditta
    /// </summary>
    public int tb_azcodanag { get; set; }

    /// <summary>
    /// Gest. scadenziario (C/F/N/S C=solo clienti F=solo fornitori N=ne&apos; cli nè forn S=entrambi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azgestscad { get; set; } = null!;

    /// <summary>
    /// cod. studio (ufficio o sede locale dell&apos;associaz.)
    /// </summary>
    public short tb_azcodstud { get; set; }

    /// <summary>
    /// cod. gruppo azienda
    /// </summary>
    public short tb_azcodgrua { get; set; }

    /// <summary>
    /// Stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_azstato { get; set; }

    /// <summary>
    /// Tipo soggetto : persona Fisica o Giuridica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azpersfg { get; set; } = null!;

    /// <summary>
    /// Professionista (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azprofes { get; set; } = null!;

    /// <summary>
    /// Condominio (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azcondom { get; set; } = null!;

    /// <summary>
    /// Cod. comune
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_azcodcomu { get; set; }

    /// <summary>
    /// cod. indir. 4
    /// </summary>
    public int tb_uldestcorr { get; set; }

    /// <summary>
    /// cod. indir.  2
    /// </summary>
    public int tb_uldestsedel { get; set; }

    /// <summary>
    /// cod. indir.  1
    /// </summary>
    public int tb_uldestdomf { get; set; }

    /// <summary>
    /// cod. indir.  3
    /// </summary>
    public int tb_uldestresan { get; set; }

    /// <summary>
    /// Sigla ricerca ditta
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_azsiglaric { get; set; }

    /// <summary>
    /// Cognome distinto (solo PF)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_azcognome { get; set; }

    /// <summary>
    /// Nome distinto (solo PF)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_aznome { get; set; }

    /// <summary>
    /// Cod. comune di nascita
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_azcodcomn { get; set; }

    /// <summary>
    /// nazionalità 1 (tabstat)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_aznazion1 { get; set; }

    /// <summary>
    /// nazionalità 2 (tabstat)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_aznazion2 { get; set; }

    /// <summary>
    /// Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tb_aztelef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tb_azfaxtlx { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_azemail { get; set; }

    /// <summary>
    /// Indirizzo Web Server
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_azwebsite { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azusaem { get; set; } = null!;

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_azopnome { get; set; }

    /// <summary>
    /// userid per sito web
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_azwebuid { get; set; }

    /// <summary>
    /// password per sito web
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_azwebpwd { get; set; }

    /// <summary>
    /// Stato di nascita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_azstanasc { get; set; }

    /// <summary>
    /// cod. identificativo fiscale estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tb_azcodfisest { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tb_azcell { get; set; }

    /// <summary>
    /// Titolo (es: Ing.)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_aztitolo { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_azultagg { get; set; }

    /// <summary>
    /// Cod. ditta principale (per multicontabilità)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_azcoddpr { get; set; }

    /// <summary>
    /// Se persona fisica : ditta per solo dichiarazione 730/740 ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azsolo740 { get; set; } = null!;

    /// <summary>
    /// stato federato/contea
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_azstatofed { get; set; }

    /// <summary>
    /// Ultima pagina libro giornale eserc. corrente
    /// </summary>
    public int tb_pgullg { get; set; }

    /// <summary>
    /// Doppio esercizio (S=si, N=no cioè eserc. corrente C=effettuata chiusura )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azdoppes { get; set; } = null!;

    /// <summary>
    /// Esercizio precedente (tabella esercizi per ditta)
    /// </summary>
    public short tb_escompp { get; set; }

    /// <summary>
    /// Data reg. ultima stampa def. Libro Giornale  eserc. precedente (non usato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtullgp { get; set; }

    /// <summary>
    /// Num. Reg. ultima stampa def. Libro Giornale  eserc. precedente  (non usato)
    /// </summary>
    public int tb_rgullgp { get; set; }

    /// <summary>
    /// Progr. Riga ultima stampa def. Libro Giornale  eserc. precedente  (non usato)
    /// </summary>
    public int tb_riullgp { get; set; }

    /// <summary>
    /// Progr. Dare ultima stampa def. Libro Giornale  eserc. precedente  (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_prdalgp { get; set; }

    /// <summary>
    /// Progr. Avere ultima stampa def. Libro Giornale  eserc. precedente  (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_pravlgp { get; set; }

    /// <summary>
    /// Ultima pagina libro giornale eserc. precedente  (non usato)
    /// </summary>
    public int tb_pgullgp { get; set; }

    /// <summary>
    /// Soggetto  residente S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azsoggresi { get; set; } = null!;

    /// <summary>
    /// Omocodice S/N (se S non controlla cod. fiscale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azomocodice { get; set; } = null!;

    /// <summary>
    /// Soggetto NR : codice stato estero (x cod.ISO)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_azestcodiso { get; set; }

    /// <summary>
    ///                      numero identificativo IVA stato estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tb_azestpariva { get; set; }

    /// <summary>
    /// Tipo di assoggettamento a ritenuta d&apos;acconto   (tabrtac)
    /// </summary>
    public short tb_azcodrtac { get; set; }

    /// <summary>
    /// Se soggetto NR : tipo soggetto N_o/S_tabile organizzazione/I_dentificaz.diretta/R_appresentante fiscale  #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aznrtipo { get; set; } = null!;

    /// <summary>
    ///                          se S_tabile organizz.:codice anagrafico sogg.estero identificato direttamente                [anagen]
    /// </summary>
    public int tb_aznranid { get; set; }

    /// <summary>
    ///                          se S_tabile organizz.e no identif.diretta:codice anagrafico rappresent.fiscale in Italia    [anagen]
    /// </summary>
    public int tb_aznranrf { get; set; }

    /// <summary>
    /// Codice stato società      [tabstso]
    /// </summary>
    public short tb_codstatos { get; set; }

    /// <summary>
    /// Esercizio contabile coincidente con l&apos;anno solare (per mod.F24) ? (S/N)                                                 #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azesconc { get; set; } = null!;

    /// <summary>
    /// Se PG : data scadenza società
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datascad { get; set; }

    /// <summary>
    ///             sigla della società
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_siglasoc { get; set; }

    /// <summary>
    /// Banca ricorrente : codice Abi
    /// </summary>
    public int tb_azcodabi { get; set; }

    /// <summary>
    ///                            codice Cab
    /// </summary>
    public int tb_azcodcab { get; set; }

    /// <summary>
    ///                            codice Sia
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_azrifriba { get; set; }

    /// <summary>
    ///                            numero conto corrente bancario
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_azcodcc { get; set; }

    /// <summary>
    /// Cod. nostra banca (tabbanc)
    /// </summary>
    public short tb_azcodcaf { get; set; }

    /// <summary>
    /// Presentazione dichiarazione unificata ? (S/N)                                          #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azdichuni { get; set; } = null!;

    /// <summary>
    /// Tipo numerazione anagrafiche della ditta (&quot;S&quot; = rinumerazione &quot;N&quot; = stesso codice di anagen per la parte del cod. sottoconto) (per anagra)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flriccf { get; set; } = null!;

    /// <summary>
    /// Se PG-Capitale sociale:valore deliberato   complessivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_capdelco { get; set; }

    /// <summary>
    ///                                  valore sottoscritto complessivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_capsotco { get; set; }

    /// <summary>
    ///                                  valore versato      complessivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_capverco { get; set; }

    /// <summary>
    ///                                  valore unitario      quota/azione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_capvalaz { get; set; }

    /// <summary>
    ///                                  numero                quote/azioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_capnumaz { get; set; }

    /// <summary>
    /// Data ultima var capitale sociale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulvcs { get; set; }

    /// <summary>
    /// Data ultima var attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulvat { get; set; }

    /// <summary>
    /// Data ultima var natura giuridica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulvng { get; set; }

    /// <summary>
    /// Data ultima liquidazione trimestrale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulliqtri { get; set; }

    /// <summary>
    /// Data . ultima calcolo ammortamenti definitivo ( cespiti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulcalamm { get; set; }

    /// <summary>
    /// Data . ultima contabilizz. ammortamenti
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulcontce { get; set; }

    /// <summary>
    /// Data . ultima stampa definitiva registro cespiti
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulregce { get; set; }

    /// <summary>
    /// Ultima pagina registro cespiti
    /// </summary>
    public int tb_pgulregce { get; set; }

    /// <summary>
    /// cod. pdc di ca
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_azcodpcca { get; set; }

    /// <summary>
    /// Cod. tipologia centro dientita (per l&apos;applic. degli schemi)
    /// </summary>
    public short tb_codtcdc { get; set; }

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_longitud { get; set; }

    /// <summary>
    /// colore per evidenziazione nei child la ditta su cui si è posizionati
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_color { get; set; }

    /// <summary>
    /// Nome file immagine della ditta per documenti
    /// </summary>
    [StringLength(50)]
    public string? tb_imagename { get; set; }

    /// <summary>
    /// Codice EORI
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? tb_codeori { get; set; }

    /// <summary>
    /// Fattura elettronica: ID del trasmittente il file (IT, ES, DK, ...)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_idpaesetrfe { get; set; }

    /// <summary>
    /// Fattura elettronica: Identificativo fiscale trasmittente il file
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tb_codfisctrfe { get; set; }

    /// <summary>
    /// REA: ufficio (RM, MI, ...)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_reauff { get; set; }

    /// <summary>
    /// REA: numero iscrizione all&apos;ufficio delle imprese
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_reanum { get; set; }

    /// <summary>
    /// REA: capitale sociale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_reacapsoc { get; set; }

    /// <summary>
    /// REA: socio unico = S, N = più soci
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tb_reasocioun { get; set; } = null!;

    /// <summary>
    /// REA: stato liquidazione S = in liquidazione, N = non in liquidazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tb_reastatoliq { get; set; } = null!;

    /// <summary>
    /// Fattura elettronica: telefono trasmittente il file
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tb_teleftrfe { get; set; }

    /// <summary>
    /// RSM data ultima stampa definitiva registro cronologico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtrsmgiocron { get; set; }

    /// <summary>
    /// RSM numero progressivo ultima stampa definitiva registro cronologico
    /// </summary>
    public int tb_prgrsmgiocron { get; set; }

    /// <summary>
    /// Condizioni generali di vendita (nota descrittiva per le stampe)
    /// </summary>
    [Unicode(false)]
    public string? tb_condvend { get; set; }

    /// <summary>
    /// data ultimo aggiornamento progressivi c/to lavoro
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulcl { get; set; }

    /// <summary>
    /// data ultimo aggiornamento progressivi matricole
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulma { get; set; }

    /// <summary>
    /// identificativo univoco ditta rispetto alle altre ditte contenute nel DB (per accesso veloce a bus con cod cliente) 
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_aliasg { get; set; }

    /// <summary>
    /// directory comlpeta delle immagini della ditta (prioritaria a ImageDir generale di business)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_imagedir { get; set; }

    /// <summary>
    /// Ultimo aggiornamento da Cribis
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_cbultagg { get; set; }

    /// <summary>
    /// Data costituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datacost { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtiniatt { get; set; }

    /// <summary>
    /// Data cessazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtcessaz { get; set; }

    /// <summary>
    /// Numero dipendenti
    /// </summary>
    public int tb_numdip { get; set; }

    /// <summary>
    /// ditta slave (intercompany)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_slave { get; set; } = null!;

    [InverseProperty("coddittNavigation")]
    public virtual anaditac? anaditac { get; set; }

    [InverseProperty("coddittNavigation")]
    public virtual ICollection<anaziva> anazivas { get; set; } = new List<anaziva>();

    [InverseProperty("coddittNavigation")]
    public virtual ICollection<anazmod> anazmods { get; set; } = new List<anazmod>();

    [InverseProperty("coddittNavigation")]
    public virtual ICollection<anazul> anazuls { get; set; } = new List<anazul>();
}
