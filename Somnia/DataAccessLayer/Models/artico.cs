using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Articoli
/// </summary>
[PrimaryKey("ar_codart", "codditt")]
[Table("artico")]
[Index("ar_codart", "codditt", Name = "artico_autocompl")]
[Index("ar_descr", Name = "artico_i123_2")]
[Index("ar_coddb", Name = "artico_i123_5")]
[Index("ar_unmis", "ar_unmis2", "ar_confez2", "ar_um4", "ar_unmis5", "ar_unmis6", "ar_unmis7", "ar_unmis8", Name = "artico_unmis")]
public partial class artico
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    /// <summary>
    /// Codice Alternativo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_codalt { get; set; }

    /// <summary>
    /// Descrizione Articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ar_descr { get; set; } = null!;

    /// <summary>
    /// Descrizione Articolo (2.a parte)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ar_desint { get; set; }

    /// <summary>
    /// Tipo Articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ar_tipo { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ar_unmis { get; set; } = null!;

    /// <summary>
    /// 2.a Un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis2 { get; set; }

    /// <summary>
    /// Rapporto di conversione (tra un.mis.princ. e 2.a un.misura) divisore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver { get; set; }

    /// <summary>
    /// 2.a Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_confez2 { get; set; }

    /// <summary>
    /// Quantita&apos; contenuta in 2.a confezione moltiplicatore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_qtacon2 { get; set; }

    /// <summary>
    /// Codice Fornitore principale
    /// </summary>
    public int ar_forn { get; set; }

    /// <summary>
    /// Codice fornitore alternativo (o produttore)
    /// </summary>
    public int ar_forn2 { get; set; }

    /// <summary>
    /// Codice Iva vendite (e acq. se non specificato ar-codivaa)
    /// </summary>
    public short ar_codiva { get; set; }

    /// <summary>
    /// Codice Gruppo Merceologico
    /// </summary>
    public short ar_gruppo { get; set; }

    /// <summary>
    /// Codice Sottogruppo Merceologico
    /// </summary>
    public short ar_sotgru { get; set; }

    /// <summary>
    /// Codice Controp. vendita
    /// </summary>
    public short ar_controp { get; set; }

    /// <summary>
    /// Codice Categ. Lifo
    /// </summary>
    public short ar_catlifo { get; set; }

    /// <summary>
    /// Classe di provvigioni
    /// </summary>
    public short ar_claprov { get; set; }

    /// <summary>
    /// Classe di sconto
    /// </summary>
    public int ar_clascon { get; set; }

    /// <summary>
    /// Ubicazione fisica in magazzino (default di picking)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ar_ubicaz { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scomin { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scomax { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_minord { get; set; }

    /// <summary>
    /// Lead Time fence o tempo di approvigionamento (giorni) non usato
    /// </summary>
    public short ar_ggrior { get; set; }

    /// <summary>
    /// Codice Artic. sostitutivo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_sostit { get; set; }

    /// <summary>
    /// Cod. controp. acquisti
    /// </summary>
    public short ar_controa { get; set; }

    /// <summary>
    /// Reparto ECR
    /// </summary>
    public short ar_reparto { get; set; }

    /// <summary>
    /// Articolo a listino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_stalist { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_ultagg { get; set; }

    /// <summary>
    /// Codice Contrassegno Iva non usato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_contriva { get; set; }

    /// <summary>
    /// Ora ultimo agg.
    /// </summary>
    public int ar_oragg { get; set; }

    /// <summary>
    /// Data inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_datins { get; set; }

    /// <summary>
    /// Ora inserimento
    /// </summary>
    public int ar_orins { get; set; }

    public short ar_tipprom { get; set; }

    /// <summary>
    /// Codice Famiglia/linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ar_famprod { get; set; } = null!;

    /// <summary>
    /// Cod. centro C.A.
    /// </summary>
    public short ar_numecr { get; set; }

    public int ar_areacm3 { get; set; }

    /// <summary>
    /// Codice vuoto/contenitore non usato
    /// </summary>
    public short ar_codvuo { get; set; }

    /// <summary>
    /// Ricarico/margine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_flricmar { get; set; } = null!;

    /// <summary>
    /// Codice relazione listini
    /// </summary>
    public short ar_codpdon { get; set; }

    /// <summary>
    /// 1.a percent. ricarico/margine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_ricar1 { get; set; }

    /// <summary>
    /// 2.a percent. ricarico/margine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_ricar2 { get; set; }

    /// <summary>
    /// Mesi garanzia in acquisto
    /// </summary>
    public short ar_garacq { get; set; }

    /// <summary>
    /// Mesi garanzia in vendita
    /// </summary>
    public short ar_garven { get; set; }

    /// <summary>
    /// Gestione Varianti (N=normale, S=avarianti, K=composizione o definito intermedio derivante da configurazione **** J=config CP2 H=config. CP3)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ar_gesvar { get; set; }

    /// <summary>
    /// Prezzi diversi per ogni variante (N=no, S=per tutte, 1=solo prima)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ar_prevar { get; set; }

    /// <summary>
    /// Provincia di origine
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ar_prorig { get; set; }

    /// <summary>
    /// Percentuale per calcolo valore statistico
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_percvst { get; set; }

    /// <summary>
    /// Codice nomenclatura combinata
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ar_codnomc { get; set; }

    /// <summary>
    /// Peso lordo (rif.ad un.mis.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_pesolor { get; set; }

    /// <summary>
    /// Peso Netto (rif. ad un.mis.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_pesonet { get; set; }

    /// <summary>
    /// Paese di origine
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_paeorig { get; set; }

    /// <summary>
    /// LLC articolo
    /// </summary>
    public short ar_livmindb { get; set; }

    /// <summary>
    /// Codice distinta base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_coddb { get; set; }

    /// <summary>
    /// Stampa Inventario
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_stainv { get; set; } = null!;

    /// <summary>
    /// Stampa schede movimentaz.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_stasche { get; set; } = null!;

    /// <summary>
    /// Gestione lotti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_geslotti { get; set; } = null!;

    /// <summary>
    /// In esaurimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_inesaur { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ar_note { get; set; }

    /// <summary>
    /// Test opzione : C=Indefinito PF/SL per configu, O=PF reale G=gruppo PF  blank =MP/SL normale *** B=indef. MP CP2 , Q=indefinito SL/PF CP2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipoopz { get; set; } = null!;

    /// <summary>
    /// Politica di riordino (F=fabbisogno con lotto, G=fabb. senza lotto M=scorta min con lotto N=scorta min senza lotto, O=sc.min con multiplo di lotto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_polriord { get; set; } = null!;

    /// <summary>
    /// Gestione per commessa (S=sii mag e ordini /N=no/O=solo ordini)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_gescomm { get; set; } = null!;

    /// <summary>
    /// Firm planned fence (non usato)
    /// </summary>
    public short ar_fpfence { get; set; }

    /// <summary>
    /// Ready to Release fence (utilizzato=lead time...)
    /// </summary>
    public short ar_rrfence { get; set; }

    /// <summary>
    /// Cod. art. sostituito
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_sostituito { get; set; }

    /// <summary>
    /// Articolo-risorsa critica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_critico { get; set; } = null!;

    /// <summary>
    /// Cod. root (art. a variante)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_codroot { get; set; }

    /// <summary>
    /// Cod. var. di 1.o liv.
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ar_codvar1 { get; set; }

    /// <summary>
    /// Cod. var. di 2.o liv.
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ar_codvar2 { get; set; }

    /// <summary>
    /// Cod. var. di 3.o liv.
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ar_codvar3 { get; set; }

    /// <summary>
    /// Formula conv. per 4.a unità di misura
    /// </summary>
    [Unicode(false)]
    public string? ar_formula { get; set; }

    public short ar_nummisure { get; set; }

    /// <summary>
    /// Cod. controp. scarichi prod.
    /// </summary>
    public short ar_contros { get; set; }

    /// <summary>
    /// Eredita note in righe documenti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_pesoca { get; set; }

    /// <summary>
    /// Gest. matricole
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_gestmatr { get; set; } = null!;

    /// <summary>
    /// Un. mis. da proporre in vendita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_umdapr { get; set; } = null!;

    /// <summary>
    /// Mag. di stoccaggio
    /// </summary>
    public short ar_magstock { get; set; }

    /// <summary>
    /// Mag. di produzione
    /// </summary>
    public short ar_magprod { get; set; }

    public short ar_magvend { get; set; }

    /// <summary>
    /// Un. mis. per massa um2 intrastat
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_umintra2 { get; set; } = null!;

    /// <summary>
    /// Cod. approvvigionatore
    /// </summary>
    public short ar_codappr { get; set; }

    /// <summary>
    /// Cod. marca
    /// </summary>
    public short ar_codmarc { get; set; }

    /// <summary>
    /// Tipo Kit (normale, analitico/sintetico)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipokit { get; set; } = null!;

    /// <summary>
    /// Multiplo qta per prezzi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_perqta { get; set; }

    /// <summary>
    /// Fattore correzione LeadTime/RRfence
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_fcorrlt { get; set; }

    public short ar_magnoconf { get; set; }

    /// <summary>
    /// cod. tipologia art.
    /// </summary>
    public short ar_codtipa { get; set; }

    /// <summary>
    /// Ultima ver. d.b.
    /// </summary>
    public short ar_verdb { get; set; }

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_blocco { get; set; } = null!;

    /// <summary>
    /// Quarta un. misura (formula)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_um4 { get; set; }

    /// <summary>
    /// Un. mis. da proporre in acquisto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_umdapra { get; set; } = null!;

    /// <summary>
    /// Un. mis. prezzo da proporre in vendita (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_umpdapr { get; set; } = null!;

    /// <summary>
    /// Un. mis. prezzo da proporre in acquisto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_umpdapra { get; set; } = null!;

    /// <summary>
    /// Nome utente ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ar_opnome { get; set; }

    /// <summary>
    /// Nome file immagine catalogo
    /// </summary>
    [StringLength(50)]
    public string? ar_gif1 { get; set; }

    /// <summary>
    /// Nome file immagine scheda
    /// </summary>
    [StringLength(50)]
    public string? ar_gif2 { get; set; }

    /// <summary>
    /// gg. tolleranza anticipo mrp
    /// </summary>
    public short ar_ggant { get; set; }

    /// <summary>
    /// gg. tolleranza posticipo mrp
    /// </summary>
    public short ar_ggpost { get; set; }

    /// <summary>
    /// tipo gest. conai : N=nessuna P=prima cess. S=suc. cessione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_gescon { get; set; } = null!;

    /// <summary>
    /// Flags di modificabilità
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ar_flmod { get; set; }

    /// <summary>
    /// Cod. imballo
    /// </summary>
    public short ar_codimba { get; set; }

    /// <summary>
    /// Prima misura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_misura1 { get; set; }

    /// <summary>
    /// Seconda misura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_misura2 { get; set; }

    /// <summary>
    /// terza misura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_misura3 { get; set; }

    /// <summary>
    /// ges ubicazione dinamica (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_gesubic { get; set; } = null!;

    /// <summary>
    /// ges fasi (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_gesfasi { get; set; } = null!;

    /// <summary>
    /// ultima fase (per art gestiti a fasi)
    /// </summary>
    public short ar_ultfase { get; set; }

    /// <summary>
    /// volume (per calcolo vol.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_volume { get; set; }

    /// <summary>
    /// Make or Buy (M=make, B=buy, blank=come da distinta) non gestito ancora
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_makebuy { get; set; } = null!;

    /// <summary>
    /// Sottolotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sublotto { get; set; }

    /// <summary>
    /// Lotto massimo per far scattare una nuova riga di riordino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_maxlotto { get; set; }

    /// <summary>
    /// giorno di raggruppamento in mrp (da 1 a 7 per la settimana, ecc)
    /// </summary>
    public short ar_ggragg { get; set; }

    /// <summary>
    /// ripartisci ordini d&apos;acquisto a fornitori diversi in CODARFO
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_ripriord { get; set; } = null!;

    /// <summary>
    /// Periodo per ragg. : giorno, settimana, decade, quandic, mese, bimestre, trimestre, quadrim(R) , semestre (U), anno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_perragg { get; set; } = null!;

    /// <summary>
    /// Gest. serial N=no S=a parte A=nel cod. articolo R=nel codice quando richiesto da formula X=come R ma solo nelle conf. spec. Y=come A ma solo conf. sp. O=sempre non speciale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_gestser { get; set; } = null!;

    /// <summary>
    /// Tipo item (CP3) : R=reale Y=indeterminato T=configurato tecnico A=fantasma aperto C=fantasma chiuso E=extralogistico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipitemcp3 { get; set; } = null!;

    /// <summary>
    /// cod. tabella scala taglie (TCO)
    /// </summary>
    public short ar_codtagl { get; set; }

    /// <summary>
    /// anno collezione (anche zero) (TCO)
    /// </summary>
    public short ar_anno { get; set; }

    /// <summary>
    /// cod. stagione (TCO)
    /// </summary>
    public short ar_codstag { get; set; }

    /// <summary>
    /// Cod. art. vendita ricambio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_cartric { get; set; }

    /// <summary>
    /// Cod. art. canone assistenza
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_cartcanas { get; set; }

    /// <summary>
    /// Cod. art. canone noleggio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_cartcanol { get; set; }

    /// <summary>
    /// Scorta di sicurezza (per ricalcolo scotamin/ROP) (ANCORA NON USATO ) &apos;fin qui 14
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scosic { get; set; }

    /// <summary>
    /// Ubicazione di stock di default
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicst { get; set; } = null!;

    /// <summary>
    /// Ubicazione di default di produzione
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicpr { get; set; } = null!;

    /// <summary>
    /// Ubicazione di default di ricevimento
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicri { get; set; } = null!;

    /// <summary>
    /// Ubicazione di default di uscita
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicus { get; set; } = null!;

    /// <summary>
    /// stampa etichette in ric. merce S/N (inteso come etichette prodotto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_staeti { get; set; } = null!;

    /// <summary>
    /// cod. tabella gruppo logistico
    /// </summary>
    public int ar_codgrlo { get; set; }

    /// <summary>
    /// indice di rotazione (per ora non calcolato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_indrot { get; set; }

    /// <summary>
    /// scorta minima picking
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scominpk { get; set; }

    /// <summary>
    /// Rapporto di conversione (tra un.mis.princ. e pallet-unitàdicarico) moltiplicatore(perric.merce)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_converp { get; set; }

    /// <summary>
    /// stampa etichette in ric. merce S/N (inteso come etichette pallet)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_staetip { get; set; } = null!;

    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string ar_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string ar_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo/ecc (per l&apos;applic. degli schemi)
    /// </summary>
    public short ar_codtcdc { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla1 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla2 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla3 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla4 { get; set; } = null!;

    /// <summary>
    /// collegamento a tablotx, ovvero modalità di creazione lotto alfanumerico
    /// </summary>
    public short ar_codtlox { get; set; }

    /// <summary>
    /// modalità di assegnazione automatica lotto alfanumerico in scarichi (D = data scadenza, M = manuale, F = fifo, L = lifo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipscarlotx { get; set; } = null!;

    /// <summary>
    /// Flag per indicare se l&apos;articolo è una giftcard\buono
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_flgift { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla5 { get; set; } = null!;

    /// <summary>
    /// Considera in MRP
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_consmrp { get; set; } = null!;

    /// <summary>
    /// Codice set articoli
    /// </summary>
    public short ar_codseat { get; set; }

    /// <summary>
    /// Visibile dal modulo collegamento ad ecommerce S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_webvis { get; set; } = null!;

    /// <summary>
    /// Articolo usato sul modulo collegamento ad ecommerce S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_webusat { get; set; } = null!;

    /// <summary>
    /// Articolo vendibile sul modulo collegamento ad ecommerce S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_webvend { get; set; } = null!;

    /// <summary>
    /// Data\ora ultimo aggiorn. ar_gif1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_dtorgif1 { get; set; }

    /// <summary>
    /// Data\ora ultimo aggiorn. ar_gif2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_dtorgif2 { get; set; }

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xtipo1 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xtipo2 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xtipo3 { get; set; } = null!;

    /// <summary>
    /// Descr. 1 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr1 { get; set; } = null!;

    /// <summary>
    /// Descr. 2 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr2 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr3 { get; set; } = null!;

    /// <summary>
    /// Descr. 4 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr4 { get; set; } = null!;

    /// <summary>
    /// Descr. 5 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr5 { get; set; } = null!;

    /// <summary>
    /// Descr. 6 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr6 { get; set; } = null!;

    /// <summary>
    /// Descr. 7 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr7 { get; set; } = null!;

    /// <summary>
    /// Descr. 8 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr8 { get; set; } = null!;

    /// <summary>
    /// Descr. 9 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr9 { get; set; } = null!;

    /// <summary>
    /// Descr. 10 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr10 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 1 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ar_xdesext1 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 2 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ar_xdesext2 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 3 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ar_xdesext3 { get; set; } = null!;

    /// <summary>
    /// Memo 1
    /// </summary>
    [Unicode(false)]
    public string? ar_xmemo1 { get; set; }

    /// <summary>
    /// Memo 2
    /// </summary>
    [Unicode(false)]
    public string? ar_xmemo2 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata1 { get; set; }

    /// <summary>
    /// Data 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata2 { get; set; }

    /// <summary>
    /// Data 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata3 { get; set; }

    /// <summary>
    /// Data 4
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata4 { get; set; }

    /// <summary>
    /// Data 5
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata5 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum1 { get; set; }

    /// <summary>
    /// Numerico 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum2 { get; set; }

    /// <summary>
    /// Numerico 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum3 { get; set; }

    /// <summary>
    /// Numerico 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum4 { get; set; }

    /// <summary>
    /// Numerico 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum5 { get; set; }

    /// <summary>
    /// Numerico 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum6 { get; set; }

    /// <summary>
    /// Numerico 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum7 { get; set; }

    /// <summary>
    /// Numerico 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum8 { get; set; }

    /// <summary>
    /// Numerico 9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum9 { get; set; }

    /// <summary>
    /// Numerico 10
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum10 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck1 { get; set; } = null!;

    /// <summary>
    /// check S/N 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck2 { get; set; } = null!;

    /// <summary>
    /// check S/N 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck3 { get; set; } = null!;

    /// <summary>
    /// check S/N 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck4 { get; set; } = null!;

    /// <summary>
    /// check S/N 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck5 { get; set; } = null!;

    /// <summary>
    /// check S/N 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck6 { get; set; } = null!;

    /// <summary>
    /// check S/N 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck7 { get; set; } = null!;

    /// <summary>
    /// check S/N 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck8 { get; set; } = null!;

    /// <summary>
    /// check S/N 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck9 { get; set; } = null!;

    /// <summary>
    /// check S/N 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck10 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L (10 valori max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcombo1 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E (5 val max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcombo2 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L M N O P Q R S T U V (20 valori max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcombo3 { get; set; } = null!;

    /// <summary>
    /// Tipo prodotto deteriorabile: S=Alimentare deteriorabile - N=Alimentare non deteriorabile - &apos;&apos; &apos;&apos; (black)=Altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_deterior { get; set; } = null!;

    /// <summary>
    /// tessera sanitaria: tipo spesa (&apos; &apos; non impostato, TK = ticket, AA = altre spese, ecc)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ar_tstipospesa { get; set; } = null!;

    /// <summary>
    /// Base per codifica (GAV/CP2)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ar_basecod { get; set; }

    /// <summary>
    /// Descrizione ridotta (GAV/CP2)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ar_desridot { get; set; }

    /// <summary>
    /// Codice Ciclo Predefinito
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ar_codcicl { get; set; }

    /// <summary>
    /// Revisione disegno
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? ar_revdis { get; set; }

    /// <summary>
    /// produzione/mrp: provenienza materie prime: -2 = usa magazzino di ar_magstock, 0 = usa magazzino del fabbisogno primario, -1 = ordina sempre a fornitore
    /// </summary>
    public short ar_provenmp { get; set; }

    /// <summary>
    /// S/N Articolo soggetto a IVA ridotta (subappalto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_ivarid { get; set; } = null!;

    /// <summary>
    /// Formula conv. per 4.a unità di misura inversa (quando da Qta occorre ricalcolare i colli)
    /// </summary>
    [Unicode(false)]
    public string? ar_formulainv { get; set; }

    /// <summary>
    /// 5.a Un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis5 { get; set; }

    /// <summary>
    /// 6.a Un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis6 { get; set; }

    /// <summary>
    /// 7.a Un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis7 { get; set; }

    /// <summary>
    /// 8.a Un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis8 { get; set; }

    /// <summary>
    /// la formula 5, per calcolare la qta, deve moltiplicare(1) o dividere(-1)?
    /// </summary>
    public short ar_umsegno5 { get; set; }

    /// <summary>
    /// la formula 6, per calcolare la qta, deve moltiplicare(1) o dividere(-1)?
    /// </summary>
    public short ar_umsegno6 { get; set; }

    /// <summary>
    /// la formula 7, per calcolare la qta, deve moltiplicare(1) o dividere(-1)?
    /// </summary>
    public short ar_umsegno7 { get; set; }

    /// <summary>
    /// la formula 8, per calcolare la qta, deve moltiplicare(1) o dividere(-1)?
    /// </summary>
    public short ar_umsegno8 { get; set; }

    /// <summary>
    /// Rapporto di conversione (tra un.mis.princ. e 5.a un.misura)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver5 { get; set; }

    /// <summary>
    /// Rapporto di conversione (tra un.mis.princ. e 6.a un.misura)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver6 { get; set; }

    /// <summary>
    /// Rapporto di conversione (tra un.mis.princ. e 7.a un.misura)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver7 { get; set; }

    /// <summary>
    /// Rapporto di conversione (tra un.mis.princ. e 8.a un.misura)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver8 { get; set; }

    /// <summary>
    /// Tipo var. di 1.o liv. (TABVARI)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? ar_tabvar1 { get; set; }

    /// <summary>
    /// Tipo var. di 2.o liv. (TABVARI)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? ar_tabvar2 { get; set; }

    /// <summary>
    /// Tipo var. di 3.o liv. (TABVARI)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? ar_tabvar3 { get; set; }

    /// <summary>
    /// Unità di misure visibili da B2B
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ar_umwebvis { get; set; } = null!;

    /// <summary>
    /// S/N Articolo di tipo manodopera per impiantisti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_manod { get; set; } = null!;

    /// <summary>
    /// Titolo Web
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ar_webdescr { get; set; }

    /// <summary>
    /// Descrizione Web
    /// </summary>
    [Unicode(false)]
    public string? ar_webnote { get; set; }

    /// <summary>
    /// Visibile dal modulo GPV S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_gpvvis { get; set; } = null!;

    /// <summary>
    /// Codice Iva acquisti
    /// </summary>
    public short ar_codivaa { get; set; }

    /// <summary>
    /// Codice Iva vendite reverse charge
    /// </summary>
    public short ar_codivarevc { get; set; }

    /// <summary>
    /// Invia a magazzino automatico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_mgainvia { get; set; } = null!;

    /// <summary>
    /// Invia a magazzino automatico a partire dalla data
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ar_mgadadata { get; set; }

    /// <summary>
    /// Applica ritenuta S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_apprit { get; set; } = null!;

    /// <summary>
    /// Tempo di posa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_tempoposa { get; set; }

    /// <summary>
    /// Non mostrare nelle fatture
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_nofatt { get; set; } = null!;

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ar_datini { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ar_datfin { get; set; }

    /// <summary>
    /// Articolo ordinabile da BusinessUp
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_ordinabilebup { get; set; } = null!;

    /// <summary>
    /// Escludi dagli anticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_noant { get; set; } = null!;

    /// <summary>
    /// Escludi dai posticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_nopos { get; set; } = null!;

    /// <summary>
    /// Escludi dagli annullamenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_noann { get; set; } = null!;

    /// <summary>
    /// Cod. Abbinamento taglie
    /// </summary>
    public short ar_codabbi { get; set; }

    /// <summary>
    /// Modalità creazione automatica matricole
    /// </summary>
    public short ar_codmatx { get; set; }

    /// <summary>
    /// Creazione matricole in silent (S/N) altrimenti da funzione in &apos;dettaglio matricole&apos;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_automatx { get; set; } = null!;

    public int ar_ordin { get; set; }

    /// <summary>
    /// Non mostrare nelle bolle
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_nobolla { get; set; } = null!;

    /// <summary>
    /// Tipo aliquota OSS
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ar_aliqoss { get; set; } = null!;

    /// <summary>
    /// Cod. Abbinamento Colori
    /// </summary>
    public short ar_codabco { get; set; }

    /// <summary>
    /// articolo derivante da taglio nesting
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_nesting { get; set; } = null!;

    /// <summary>
    /// barra o piatto d&apos;acquisto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_barra { get; set; } = null!;

    /// <summary>
    /// Cod. Tipo Barra 
    /// </summary>
    public int ar_codtiba { get; set; }

    /// <summary>
    /// lunghezza lato maggiore pezzo finito
    /// </summary>
    public int ar_lunglatosup { get; set; }

    /// <summary>
    /// angolo taglio 1
    /// </summary>
    public int ar_angtagsx { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_vertagsx { get; set; } = null!;

    /// <summary>
    /// angolo taglio 2
    /// </summary>
    public int ar_angtagdx { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_vertagdx { get; set; } = null!;

    /// <summary>
    /// lato profilo (N=normale, I=inverso)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_latoprof { get; set; } = null!;

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_paeorigv { get; set; }

    [InverseProperty("artico")]
    public virtual ICollection<artdef> artdefs { get; set; } = new List<artdef>();

    [InverseProperty("artico")]
    public virtual ICollection<artdefx> artdefxes { get; set; } = new List<artdefx>();

    [InverseProperty("artico")]
    public virtual ICollection<artlif> artlifs { get; set; } = new List<artlif>();

    [InverseProperty("artico")]
    public virtual ICollection<artpro> artpros { get; set; } = new List<artpro>();

    [InverseProperty("artico")]
    public virtual ICollection<artprox> artproxes { get; set; } = new List<artprox>();

    [InverseProperty("artico")]
    public virtual ICollection<artval> artvals { get; set; } = new List<artval>();

    [InverseProperty("artico")]
    public virtual ICollection<barcode> barcodes { get; set; } = new List<barcode>();

    [InverseProperty("artico")]
    public virtual ICollection<movdi> movdis { get; set; } = new List<movdi>();

    [InverseProperty("artico")]
    public virtual ICollection<movmag> movmags { get; set; } = new List<movmag>();

    [InverseProperty("artico")]
    public virtual ICollection<movord> movords { get; set; } = new List<movord>();
}
