using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizz. contabilità generale
/// </summary>
[Table("tabpecg")]
public partial class tabpecg
{
    /// <summary>
    /// Cod. (1 sempre)
    /// </summary>
    [Key]
    public short tb_codpecg { get; set; }

    /// <summary>
    /// Causale emiss. effetti
    /// </summary>
    public short tb_cauemef { get; set; }

    /// <summary>
    /// Causale presentazione effetti
    /// </summary>
    public short tb_caupref { get; set; }

    /// <summary>
    /// Conto Effetti in portaf.
    /// </summary>
    public int tb_coneff { get; set; }

    /// <summary>
    /// Conto Abbuoni attivi
    /// </summary>
    public int tb_conabat { get; set; }

    /// <summary>
    /// Conto abbuoni passivi
    /// </summary>
    public int tb_conabpa { get; set; }

    /// <summary>
    /// Conto diff. attive di cambio
    /// </summary>
    public int tb_condcat { get; set; }

    /// <summary>
    /// Conto diff passive di cambio
    /// </summary>
    public int tb_condcpa { get; set; }

    /// <summary>
    /// Perc. fido di 1.o livello
    /// </summary>
    public short tb_perfido { get; set; }

    /// <summary>
    /// Giorni per l&apos;esito di RB all&apos;incasso/sbf
    /// </summary>
    public short tb_ggrb { get; set; }

    /// <summary>
    /// Conto ABPD in portaf. (non usato)
    /// </summary>
    public int tb_conabpd { get; set; }

    /// <summary>
    /// ..Conto Clienti C/RB (**) (anagra)
    /// </summary>
    public int tb_conclrb { get; set; }

    /// <summary>
    /// ..Controp. Clienti C/RB (**) (tabcovg)
    /// </summary>
    public int tb_conclabpd { get; set; }

    /// <summary>
    /// Conto cassa
    /// </summary>
    public int tb_concassa { get; set; }

    /// <summary>
    /// Perc. media insoluti (non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_permins { get; set; }

    /// <summary>
    /// Conto Diff attive di conv.
    /// </summary>
    public int tb_condaconv { get; set; }

    /// <summary>
    /// Conto Diff pass. di conv.
    /// </summary>
    public int tb_condfconv { get; set; }

    /// <summary>
    /// Contro Effetti in portaf.
    /// </summary>
    public short tb_contreff { get; set; }

    /// <summary>
    /// Contro Abbuoni attivi
    /// </summary>
    public short tb_contrabat { get; set; }

    /// <summary>
    /// Contro abbuoni passivi
    /// </summary>
    public short tb_contrabpa { get; set; }

    /// <summary>
    /// Contro diff. attive di cambio
    /// </summary>
    public short tb_contrdcat { get; set; }

    /// <summary>
    /// Contro diff passive di cambio
    /// </summary>
    public short tb_contrdcpa { get; set; }

    /// <summary>
    /// Contro cassa
    /// </summary>
    public int tb_contrcassa { get; set; }

    /// <summary>
    /// Contro Diff attive di conv.
    /// </summary>
    public short tb_contrdaconv { get; set; }

    /// <summary>
    /// Contro Diff pass. di conv.
    /// </summary>
    public short tb_contrdfconv { get; set; }

    /// <summary>
    /// Importo minimo versamento iva periodica
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minvivap { get; set; }

    /// <summary>
    /// Importo minimo versamento iva annuale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minvivaa { get; set; }

    /// <summary>
    /// Importo minimo versamento ritenute acc.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minvrit { get; set; }

    /// <summary>
    /// % interessi versamenti trimestrali Iva (corrente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percint { get; set; }

    /// <summary>
    /// % interessi versamenti trimestrali Iva (precedente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percintold { get; set; }

    /// <summary>
    /// Data ultima variazione % interessi trimestrali Iva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtvarperint { get; set; }

    /// <summary>
    /// Conto utile d&apos;esercizio
    /// </summary>
    public int tb_conutile { get; set; }

    /// <summary>
    /// Contro Utile d&apos;esercizio
    /// </summary>
    public short tb_contrutile { get; set; }

    /// <summary>
    /// Conto perdita d&apos;esercizio
    /// </summary>
    public int tb_conperd { get; set; }

    /// <summary>
    /// Contro Perdita d&apos;esercizio
    /// </summary>
    public short tb_contrperd { get; set; }

    /// <summary>
    /// Conto ris. d&apos;esercizio (utile)
    /// </summary>
    public int tb_conris { get; set; }

    /// <summary>
    /// Contro ris. d&apos;esercizio (utile)
    /// </summary>
    public short tb_contrris { get; set; }

    /// <summary>
    /// Causale rilev. utile/perdita
    /// </summary>
    public short tb_cauutile { get; set; }

    /// <summary>
    /// Conto ricavi sospesi
    /// </summary>
    public int tb_conricsosp { get; set; }

    /// <summary>
    /// Contro ricavi sospesi
    /// </summary>
    public short tb_contrricsosp { get; set; }

    /// <summary>
    /// Conto costi sospesi
    /// </summary>
    public int tb_concossosp { get; set; }

    /// <summary>
    /// Contro costi sospesi
    /// </summary>
    public short tb_contrcossosp { get; set; }

    /// <summary>
    /// Causale storno ventilazione corrispettivi
    /// </summary>
    public short tb_cauvent { get; set; }

    /// <summary>
    /// Conto iva corrispettivi (ventilazione)
    /// </summary>
    public int tb_conivacor { get; set; }

    /// <summary>
    /// Contro iva corrispettivi (ventilazione)
    /// </summary>
    public short tb_contrivacor { get; set; }

    /// <summary>
    /// Causale ratei/costi ricavi posticipati
    /// </summary>
    public short tb_cauratei { get; set; }

    /// <summary>
    /// Causale risconti e costi/ric. anticip.
    /// </summary>
    public short tb_caurisc { get; set; }

    /// <summary>
    /// Conto ratei costi/ric postic att
    /// </summary>
    public int tb_conratei { get; set; }

    /// <summary>
    /// Contro ratei costi/ric postic att
    /// </summary>
    public short tb_contrratei { get; set; }

    /// <summary>
    /// Conto risconti costi/ric antic. att
    /// </summary>
    public int tb_conrisc { get; set; }

    /// <summary>
    /// Contro risconti  costi/ric antic. att
    /// </summary>
    public short tb_contrrisc { get; set; }

    /// <summary>
    /// Causale insoluti
    /// </summary>
    public short tb_cauins { get; set; }

    /// <summary>
    /// Causale raggruppamento effetti
    /// </summary>
    public short tb_cauraggef { get; set; }

    /// <summary>
    /// Causale generaz. diff. di cambio
    /// </summary>
    public short tb_caugendc { get; set; }

    /// <summary>
    /// Causale chiusura conti economici
    /// </summary>
    public short tb_cauchiuec { get; set; }

    /// <summary>
    /// Causale chiusura conti patrimoniale
    /// </summary>
    public short tb_cauchiupa { get; set; }

    /// <summary>
    /// Conto bil apertura
    /// </summary>
    public int tb_conbila { get; set; }

    /// <summary>
    /// Contro bil. apertura
    /// </summary>
    public short tb_contrbila { get; set; }

    /// <summary>
    /// Conto bil. chiusura
    /// </summary>
    public int tb_conbilc { get; set; }

    /// <summary>
    /// Contro bil. chiusura
    /// </summary>
    public short tb_contrbilc { get; set; }

    /// <summary>
    /// Conto profitti e perdite
    /// </summary>
    public int tb_conpp { get; set; }

    /// <summary>
    /// Contro profitti e perdite
    /// </summary>
    public short tb_contrpp { get; set; }

    /// <summary>
    /// Causale riapertura  conti patrimoniale
    /// </summary>
    public short tb_cauriap { get; set; }

    /// <summary>
    /// Conto ratei costi/ric postic pass
    /// </summary>
    public int tb_conrateip { get; set; }

    /// <summary>
    /// Contro ratei costi/ric postic pass
    /// </summary>
    public short tb_contrrateip { get; set; }

    /// <summary>
    /// Conto risconti costi/ric antic. pass
    /// </summary>
    public int tb_conriscp { get; set; }

    /// <summary>
    /// Contro risconti  costi/ric antic. pass
    /// </summary>
    public short tb_contrriscp { get; set; }

    /// <summary>
    /// Conto ris. d&apos;esercizio (perdita)
    /// </summary>
    public int tb_conrisp { get; set; }

    /// <summary>
    /// Contro ris. d&apos;esercizio (perdita)
    /// </summary>
    public short tb_contrrisp { get; set; }

    /// <summary>
    /// Causale storno ratei/costi ricavi posticipati
    /// </summary>
    public short tb_caustratei { get; set; }

    /// <summary>
    /// Causale storno risconti e costi/ric. anticip.
    /// </summary>
    public short tb_caustrisc { get; set; }

    /// <summary>
    /// % ritenuta enasarco (modulo ritenute) (4 dec)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percenas { get; set; }

    /// <summary>
    /// %contributo previdenz. carico del percipiente (4 dec.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perccpper { get; set; }

    /// <summary>
    /// Causale vendite per az. semplificate
    /// </summary>
    public short tb_caurateise { get; set; }

    /// <summary>
    /// Causale acquisti. per az. semplificate
    /// </summary>
    public short tb_cauriscse { get; set; }

    /// <summary>
    /// Causale corrispettivi  per az. semplificate
    /// </summary>
    public short tb_caustrateise { get; set; }

    /// <summary>
    /// Causale compensazione partite tra clienti o fornitori
    /// </summary>
    public short tb_caustriscse { get; set; }

    /// <summary>
    /// Conto corr. da ventilare (ventilazione)
    /// </summary>
    public int tb_concordav { get; set; }

    /// <summary>
    /// Contro corr. da ventilare (ventilazione)
    /// </summary>
    public short tb_contrcordav { get; set; }

    /// <summary>
    /// Conto corrispettivi ventilati (ventilazione)
    /// </summary>
    public int tb_concorv { get; set; }

    /// <summary>
    /// Contro corrispettivi ventilati (ventilazione)
    /// </summary>
    public short tb_contrcorv { get; set; }

    /// <summary>
    /// Codice IVA fuori campo (1999)
    /// </summary>
    public short tb_codivafc { get; set; }

    /// <summary>
    /// Contropartita clienti notule (per parcelle/notule)
    /// </summary>
    public short tb_contrcln { get; set; }

    /// <summary>
    /// Contropartita conto transitorio notule (per parcelle/notule)
    /// </summary>
    public short tb_contrctnt { get; set; }

    /// <summary>
    /// Causale storno ventilazione corrispettivi per semplificate &apos; fin qui 11
    /// </summary>
    public short tb_cauventse { get; set; }

    /// <summary>
    /// Conto Fatture da ricevere (stanziam)
    /// </summary>
    public int tb_confatric { get; set; }

    /// <summary>
    /// Conto Fatture da emettere (stanziam)
    /// </summary>
    public int tb_confateme { get; set; }

    /// <summary>
    /// Conto note accr. da ricevere (stanziam)
    /// </summary>
    public int tb_connacric { get; set; }

    /// <summary>
    /// Conto note accr. da emettere (stanziam)
    /// </summary>
    public int tb_connaceme { get; set; }

    /// <summary>
    /// Contro Fatture da ricevere (stanziam)
    /// </summary>
    public short tb_contrfatric { get; set; }

    /// <summary>
    /// Contro Fatture da emettere (stanziam)
    /// </summary>
    public short tb_contrfateme { get; set; }

    /// <summary>
    /// Contro note accr. da ricevere (stanziam)
    /// </summary>
    public short tb_contrnacric { get; set; }

    /// <summary>
    /// Contro note accr. da emettere (stanziam)
    /// </summary>
    public short tb_contrnaceme { get; set; }

    /// <summary>
    /// Causale stanziamenti
    /// </summary>
    public short tb_caustanz { get; set; }

    /// <summary>
    /// Causale storno stanziamenti
    /// </summary>
    public short tb_cauststanz { get; set; }

    /// <summary>
    /// Storno auom. subito (stanziamenti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_stornstanz { get; set; } = null!;

    /// <summary>
    /// Liquidaz. iva stampa reg. riepilogativo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_liqstregriep { get; set; } = null!;

    /// <summary>
    /// Liquidaz. iva stampa incassi iva differita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_liqstivadiff { get; set; } = null!;

    /// <summary>
    /// Liquidaz. iva genera registraz. ventilaz. corrispettivi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_liqgenrgventil { get; set; } = null!;

    /// <summary>
    /// Liquidaz. iva aggiorna % inded op. esenti in liquid annuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_liqaggprorata { get; set; } = null!;

    /// <summary>
    /// Liquidaz. iva genera reg. ad Erario c/to IVA
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_liqgenrgerario { get; set; } = null!;

    /// <summary>
    /// Liquidaz. IVA causale per reg. erario c/to iva
    /// </summary>
    public short tb_liqcauerario { get; set; }

    /// <summary>
    /// Liquidaz. IVA causale per reg. erario c/to iva contab. semplif.
    /// </summary>
    public short tb_liqcauerariosem { get; set; }

    /// <summary>
    /// Controp Erario c/to IVA
    /// </summary>
    public short tb_liqcontrerario { get; set; }

    /// <summary>
    /// Conto Erario c/to IVA
    /// </summary>
    public int tb_liqconterario { get; set; }

    /// <summary>
    /// Controp Interessi liquid. iva (trimestrali)
    /// </summary>
    public short tb_liqcontrinter { get; set; }

    /// <summary>
    /// Conto Interessi liquid. iva (trimestrali)
    /// </summary>
    public int tb_liqcontinter { get; set; }

    /// <summary>
    /// Conto credito di costo art. 74ter - non usato
    /// </summary>
    public int tb_liqcontcredcost74 { get; set; }

    /// <summary>
    /// Controp credito di costo art. 74ter - non usato
    /// </summary>
    public short tb_liqcontrcredcost74 { get; set; }

    /// <summary>
    /// Conto credito di costo beni usati - non usato
    /// </summary>
    public int tb_liqcontcredcostus { get; set; }

    /// <summary>
    /// Controp credito di costo beni usati - non usato
    /// </summary>
    public short tb_liqcontrcredcostus { get; set; }

    /// <summary>
    /// Conto sopravv. attive agricoltura (ovvero iva acq)
    /// </summary>
    public int tb_liqcontsopratt { get; set; }

    /// <summary>
    /// Controp sopravv. attive agricoltura (ovvero iva acq)
    /// </summary>
    public short tb_liqcontrsopratt { get; set; }

    /// <summary>
    /// Conto costi inded. per pro-rata iva acquisti
    /// </summary>
    public int tb_liqcontcosprata { get; set; }

    /// <summary>
    /// Controp costi inded. per pro-rata iva acquisti
    /// </summary>
    public short tb_liqcontrcosprata { get; set; }

    /// <summary>
    /// Conto Iva split payment vendite
    /// </summary>
    public int tb_contivasplit { get; set; }

    /// <summary>
    /// Controp Iva split payment vendite
    /// </summary>
    public short tb_contrivasplit { get; set; }

    /// <summary>
    /// Conto Iva split payment acquisti  (per ora non usato)
    /// </summary>
    public int tb_contivasplitacq { get; set; }

    /// <summary>
    /// Controp Iva split payment acquisti  (per ora non usato)
    /// </summary>
    public short tb_contrivasplitacq { get; set; }

    /// <summary>
    /// Codice iva da proporre in prima nota
    /// </summary>
    public short tb_codivapn { get; set; }

    /// <summary>
    /// Causale fattura conto anticipi
    /// </summary>
    public short tb_caucant { get; set; }
}
