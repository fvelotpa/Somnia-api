using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizz. customer service
/// </summary>
[PrimaryKey("codditt", "tb_codpecs")]
public partial class tabpec
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. (1 sempre)
    /// </summary>
    [Key]
    public short tb_codpecs { get; set; }

    /// <summary>
    /// Cod. sla default
    /// </summary>
    public short tb_codtsladef { get; set; }

    /// <summary>
    /// Conto per scarico ricambi
    /// </summary>
    public int tb_conscaric { get; set; }

    /// <summary>
    /// tipo bf per fatture/ddt/corr da ricambi
    /// </summary>
    public short tb_codtpbfabc { get; set; }

    /// <summary>
    /// Tipo bf arrivo materiale in c/riparaz.
    /// </summary>
    public short tb_codtbpfarrm { get; set; }

    /// <summary>
    /// Tipo bf reso materiale in c/riparaz.
    /// </summary>
    public short tb_codtbpfresm { get; set; }

    /// <summary>
    /// Considera tipi addebito in creaz. offerte (stringa come opz. di registro)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_constaddoff { get; set; } = null!;

    /// <summary>
    /// Considera tipi addebito in fatt. chiam. (stringa come opz. di registro)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_constaddfic { get; set; } = null!;

    /// <summary>
    /// Cod art. fatt. interventi (default)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codartfric { get; set; }

    /// <summary>
    /// Cons. cod. destinazione ricerca contratto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_consdestcon { get; set; } = null!;

    /// <summary>
    /// Cons. cod. destinazione ricerca prepagato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_consdestpre { get; set; } = null!;

    /// <summary>
    /// Controlla fido/insoluti in ins. chiamata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_contrfidochi { get; set; } = null!;

    /// <summary>
    /// gestione prezzi unitari canoni di assistenza
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestprzucan { get; set; } = null!;

    /// <summary>
    /// Aggiorna anagr. matricole da Gest. docum. magazzino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_agganmatr { get; set; } = null!;

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    public short tb_int1 { get; set; }

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    public short tb_int2 { get; set; }

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    public int tb_long1 { get; set; }

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    public int tb_long2 { get; set; }

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flag1 { get; set; } = null!;

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flag2 { get; set; } = null!;

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_str1 { get; set; }

    /// <summary>
    /// a disposiz. (future imp.)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_str2 { get; set; }

    /// <summary>
    /// Codice tipo attività per scarico ricambi (default per generazione automatica riga attconsc)
    /// </summary>
    public short tb_codtacoscr { get; set; }

    /// <summary>
    /// descr. oggeggo per scarico ricambi default (per generazione automatica riga attconsc)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_oggettoscr { get; set; }

    /// <summary>
    /// ora inizio mattino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizm { get; set; }

    /// <summary>
    /// ora fine mattino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinem { get; set; }

    /// <summary>
    /// ora inizio pomeriggio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizp { get; set; }

    /// <summary>
    /// orafine pomeriggio &apos; fin qui net 2011
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinep { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 1 =manodopera (se 0, non va in cadc )
    /// </summary>
    public short tb_codcaca1 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 2=dir di chiamata (se zero,  idem cs, ecc sotto)
    /// </summary>
    public short tb_codcaca2 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 3 = km
    /// </summary>
    public short tb_codcaca3 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 4 = forfait spese
    /// </summary>
    public short tb_codcaca4 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 5 = vitto
    /// </summary>
    public short tb_codcaca5 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 6=alloggio
    /// </summary>
    public short tb_codcaca6 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 7=pedaggio
    /// </summary>
    public short tb_codcaca7 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 8=trasp
    /// </summary>
    public short tb_codcaca8 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 9=carbur
    /// </summary>
    public short tb_codcaca9 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 10 =altro 1
    /// </summary>
    public short tb_codcaca10 { get; set; }

    /// <summary>
    /// Causale mov. c.a. righe di attconscd di tipo 11 =altro 2
    /// </summary>
    public short tb_codcaca11 { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura di chiamata prima riga
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_testofich1 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di chiamata prima riga
    /// </summary>
    [Unicode(false)]
    public string? tb_testofich1n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura di chiamatariga attività
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_testofich2 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di chiamata riga attività
    /// </summary>
    [Unicode(false)]
    public string? tb_testofich2n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura di chiamatariga ricambio
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_testofich3 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di chiamata riga ricambio
    /// </summary>
    [Unicode(false)]
    public string? tb_testofich3n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura dic canone prima riga(non usato)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_testofaca1 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di canone prima riga(non usato)
    /// </summary>
    [Unicode(false)]
    public string? tb_testofaca1n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura di canone riga (non usato)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_testofaca2 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di canone riga(non usato)
    /// </summary>
    [Unicode(false)]
    public string? tb_testofaca2n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura  prima riga (prepagati) (non usato)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_testofapr1 { get; set; }

    /// <summary>
    /// testo riga mm_note della fatturaprima riga  (prepagati) (non usato)
    /// </summary>
    [Unicode(false)]
    public string? tb_testofapr1n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura riga  (prepagati) (non usato)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_testofapr2 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura  riga (prepagati) (non usato)
    /// </summary>
    [Unicode(false)]
    public string? tb_testofapr2n { get; set; }

    /// <summary>
    /// Aggiorna anagr. matricole da Gest. docum. magazzino: aggiorna solo i seguenti tipobf (se lasciato vuoto aggiorna sempre)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_agganmatrtpbf { get; set; }

    /// <summary>
    /// S/N: se S nuova gestione del dettaglio attività, non più in attprevcd/attconscd , ma in NNRICAMBI
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_noattprevcd { get; set; } = null!;

    /// <summary>
    /// Tipo bolla/fattura per testata contratti da usare in fatturazione canoni
    /// </summary>
    public short tb_codtpbfcontr { get; set; }

    /// <summary>
    /// Privilegia tipo bolla/fattura anagrafica cliente/fornitore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_privilegiatpbf { get; set; } = null!;

    /// <summary>
    /// Tipo bolla/fattura per fatturazione chiamate
    /// </summary>
    public short tb_codtpbfchiam { get; set; }

    /// <summary>
    /// Giorni avviso attività vicine
    /// </summary>
    public short tb_ggattvic { get; set; }

    /// <summary>
    /// Tipo BF doc. trasferimento ricambi
    /// </summary>
    public short tb_tipobftr { get; set; }

    /// <summary>
    /// Tipo BF doc. prelievo ricambi
    /// </summary>
    public short tb_tipobfprel { get; set; }

    /// <summary>
    /// Tipo BF doc. addebito ricambi
    /// </summary>
    public short tb_tipobfadd { get; set; }

    /// <summary>
    /// Tipo BF doc. collegato ad addebito ricambi
    /// </summary>
    public short tb_tipobfscarcoll { get; set; }

    /// <summary>
    /// Causale neutra per fatturazione
    /// </summary>
    public short tb_caumneut { get; set; }

    /// <summary>
    /// Modello per fatture/ddt/corr da ricambi
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modelloabc { get; set; }

    /// <summary>
    /// Modello arrivo materiale in c/riparaz.
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modelloarrm { get; set; }

    /// <summary>
    /// Modello reso materiale in c/riparaz.
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modellofresm { get; set; }

    /// <summary>
    /// Modello per testata contratti da usare in fatturazione canoni
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modellocontr { get; set; }

    /// <summary>
    /// Modello per fatturazione chiamate
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modellochiam { get; set; }

    /// <summary>
    /// Modello doc. trasferimento ricambi
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modellotr { get; set; }

    /// <summary>
    /// Modello doc. prelievo ricambi
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modelloprel { get; set; }

    /// <summary>
    /// Modello doc. addebito ricambi
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modelloadd { get; set; }

    /// <summary>
    /// Modello doc. collegato ad addebito ricambi
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modelloscarcoll { get; set; }
}
