using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ar_codart", "codditt", "instid")]
[Table("TTARTICOX")]
[Index("ar_descr", Name = "TTARTICOX_i123_2")]
[Index("ar_coddb", Name = "TTARTICOX_i123_5")]
public partial class TTARTICOX
{
    [Key]
    public int instid { get; set; }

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
    /// Codice Iva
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
    public short ar_clascon { get; set; }

    /// <summary>
    /// Ubicazione fisica in magazzino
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
    /// Art. bloccato (in fase di revis.)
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
    /// Scorta di sicurezza (per ricalcolo scotamin/ROP) (ANCORA NON USATO )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scosic { get; set; }

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ar_paeorigv { get; set; }
}
