using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti contabili di prima nota
/// </summary>
[PrimaryKey("pn_datreg", "pn_numreg", "pn_riga", "codditt")]
[Table("prinot")]
[Index("codditt", "pn_di2anno", "pn_di2numero", Name = "prinot_2dichint")]
[Index("codditt", "pn_codseco", "pn_datreg", "pn_numreg", "pn_riga", Name = "prinot_codseco")]
[Index("codditt", "pn_dianno", "pn_dinumero", Name = "prinot_dichint")]
[Index("pn_opnome", Name = "prinot_opnome")]
[Index("pn_conto", "pn_annpar", "pn_alfpar", "pn_numpar", "pn_causale", Name = "prinot_pn_keysec")]
[Index("pn_datreg", "pn_numreg", "pn_riga", "pn_darave", "pn_conto", "pn_causale", "codditt", Name = "prinot_pn_keysei")]
public partial class prinot
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime pn_datreg { get; set; }

    /// <summary>
    /// Numero registrazione
    /// </summary>
    [Key]
    public int pn_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    [Key]
    public int pn_riga { get; set; }

    /// <summary>
    /// Cod. conto
    /// </summary>
    public int pn_conto { get; set; }

    /// <summary>
    /// Codice Causale
    /// </summary>
    public short pn_causale { get; set; }

    /// <summary>
    /// Gest. partite (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_partite { get; set; } = null!;

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_darave { get; set; } = null!;

    /// <summary>
    /// Importo (in negativo i mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_importo { get; set; }

    /// <summary>
    /// Importo Dare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_dare { get; set; }

    /// <summary>
    /// Importo Avere
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_avere { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pn_datdoc { get; set; }

    /// <summary>
    /// Sere documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfdoc { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int pn_numdoc { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short pn_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero Partita
    /// </summary>
    public int pn_numpar { get; set; }

    /// <summary>
    /// Descrizione supllementare
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? pn_descr { get; set; }

    /// <summary>
    /// Gest.Scadenziario (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_scadenz { get; set; } = null!;

    /// <summary>
    /// Esercizio competenza
    /// </summary>
    public short pn_escomp { get; set; }

    /// <summary>
    /// Codice conto di contropartita
    /// </summary>
    public int pn_controp { get; set; }

    /// <summary>
    /// Stampato su libro giornale (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_fllg { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_flri { get; set; } = null!;

    /// <summary>
    /// Se S = non modificabile da BSCGPRIN (generata autom. da CECONT o altri prg. batch)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_flst { get; set; } = null!;

    /// <summary>
    /// Codice Conto cliente/fornitore (righe iva)
    /// </summary>
    public int pn_contocf { get; set; }

    /// <summary>
    /// Tipo registro iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_tregiva { get; set; } = null!;

    /// <summary>
    /// Numero registro Iva
    /// </summary>
    public short pn_nregiva { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short pn_codiva { get; set; }

    /// <summary>
    /// Aliquota Iva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_aliqiva { get; set; }

    /// <summary>
    /// Perc. indetraibilita&apos;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_indetr { get; set; }

    /// <summary>
    /// Numero Protocollo
    /// </summary>
    public int pn_numpro { get; set; }

    /// <summary>
    /// Imponibile (negativo se mov. avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_imponib { get; set; }

    /// <summary>
    /// Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_imponibval { get; set; }

    /// <summary>
    /// Tipo acquisto / tipo cessione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? pn_tipacq { get; set; }

    /// <summary>
    /// Codice valuta
    /// </summary>
    public short pn_codvalu { get; set; }

    /// <summary>
    /// Importo imponibile in valuta (negativo se mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_impval { get; set; }

    /// <summary>
    /// Dare in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_dareval { get; set; }

    /// <summary>
    /// Avere in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_avereval { get; set; }

    /// <summary>
    /// Anno comp. nota di accredito/var , se diversa dall&apos;anno in corso  (NB : campo riciclato nella rel 13 e precedenti, per elenchi iva)
    /// </summary>
    public int pn_codccos { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_ultdesc { get; set; } = null!;

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_cambio { get; set; }

    /// <summary>
    /// Reg. di pn integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_integr { get; set; } = null!;

    /// <summary>
    /// Data competenza iva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_dtcomiva { get; set; }

    /// <summary>
    /// Data valuta finanziaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_dtvaluta { get; set; }

    /// <summary>
    /// Dalla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_datini { get; set; }

    /// <summary>
    /// Alla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_datfin { get; set; }

    /// <summary>
    /// Data inserimento/ult. aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_ultagg { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string pn_opnome { get; set; } = null!;

    /// <summary>
    /// Spunta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_spunta { get; set; } = null!;

    /// <summary>
    /// Chiusura estratto conto bancario (N/R/S/Y/Z)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_chiusecb { get; set; } = null!;

    /// <summary>
    /// Data competenza plafond (fin qui : 8.0)..........
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_dtcomplaf { get; set; }

    /// <summary>
    /// riga della impostazione causale (=cod. mov. base)
    /// </summary>
    public short pn_csriga { get; set; }

    /// <summary>
    /// Tipo mov. incassi/pagamenti (0=non int 1=Reg.inc.+ 2=reg.inc- 3=reg.pagam.+ 4=reg.pagam.-)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_movincp { get; set; } = null!;

    /// <summary>
    /// Tipo mov. in registro cron. (0=non int 1=Cassa 2=banca 3=terzi/cassa 4=terzi/banca 5=Reddito 6=Cassa a banca 7=fatt.non inc 8=nota accr. a storno fatt)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_movcron { get; set; } = null!;

    /// <summary>
    /// Descr. per L.G. e partitari
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pn_descauc { get; set; }

    /// <summary>
    /// Codice per studi di settore
    /// </summary>
    public short pn_codstsa { get; set; }

    /// <summary>
    /// Cod. iva agricola corrispondente (cast. iva)
    /// </summary>
    public short pn_codagr { get; set; }

    /// <summary>
    /// Flag per movimento Cee  (M=merci S=servizi) (per intrastat si o no)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_flcee { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (O=operatore P=privato S=servizi C=cessioni  autofattura servizi )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_flrsm1 { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (N=con addebito di imposta A= senza addebito di imposta S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_flrsm2 { get; set; } = null!;

    /// <summary>
    /// Acquisto destinato alla rivendita S/N (per la ventilazione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_rivend { get; set; } = null!;

    /// <summary>
    /// Attività mista  (N=non interessa A= altre attività S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_mista { get; set; } = null!;

    /// <summary>
    /// Cod. % forfait iva
    /// </summary>
    public short pn_codforf { get; set; }

    /// <summary>
    /// Tipo operazione agricola/coop.agr.
    /// </summary>
    public short pn_topagr { get; set; }

    /// <summary>
    /// conto del ricavo/costo relae, associato alle righe con conto costo/ricavo sospeso (prof)
    /// </summary>
    public int pn_contodef { get; set; }

    /// <summary>
    /// alfa (serie) protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfpro { get; set; } = null!;

    /// <summary>
    /// Tipo mov. ritenute/prof. (0=normale 1=documento 2= incasso/pag 3=doc+inc/pag 4=vers. ritenuta 5=nota accr. storno fatt) (da caucset)
    /// </summary>
    public short pn_tipmovr { get; set; }

    /// <summary>
    /// Tipo mov. cespiti (0=non interessa 1=agg cespiti) (da caucset)
    /// </summary>
    public short pn_tipmovc { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della fattura agganciata per incasso o, se reg di emissione ft, pn_datreg (solo sulla prima riga della reg)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pn_ieddatregr { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della fattura agganciata per incasso o, se reg di emissione ft, pn_numreg (solo sulla prima riga della reg)
    /// </summary>
    public int pn_iednumregr { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della fattura agganciata per incasso o, se reg di emissione ft, pn_riga = 1  (solo sulla prima riga della reg)
    /// </summary>
    public int pn_iedrigaregr { get; set; }

    /// <summary>
    /// numero di riga all&apos;interno del castelletto IVA
    /// </summary>
    public int pn_rigaiva { get; set; }

    /// <summary>
    /// Tipo documento (testmag)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pn_tmtipork { get; set; }

    /// <summary>
    /// Anno documento (testmag)
    /// </summary>
    public short pn_tmanno { get; set; }

    /// <summary>
    /// Serie documento (testmag)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pn_tmserie { get; set; }

    /// <summary>
    /// Num. documento (testmag)
    /// </summary>
    public int pn_tmnumdoc { get; set; }

    /// <summary>
    /// tipo registrazione di bnpfa F = fattura, I = incasso/pagamento, O = omaggi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pn_tmtipreg { get; set; }

    /// <summary>
    /// Richiesta vidimazione RSM (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_rsmvidim { get; set; } = null!;

    /// <summary>
    /// Data vidimazione RSM
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pn_rsmdtvidim { get; set; }

    /// <summary>
    /// Anno dich. di intento
    /// </summary>
    public short pn_dianno { get; set; }

    /// <summary>
    /// Numero dich. di intento
    /// </summary>
    public int pn_dinumero { get; set; }

    /// <summary>
    /// Spesometro: se = S il movimento non verrà estratto dallo spesometro, anche se ce ne sarebbero le caratteristiche
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_nospes { get; set; } = null!;

    /// <summary>
    /// Note part.
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? pn_notepart { get; set; }

    /// <summary>
    /// S/N: S solo se da BNVEPNFA si è scelto di contabilizzare senza contabilizzare la CA (al salva della registrazione non obbiga ad ins. riferimenti CA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_noca { get; set; } = null!;

    /// <summary>
    /// Partita 2
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pn_partita2 { get; set; }

    /// <summary>
    /// Codice sezionale contabile
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string pn_codseco { get; set; } = null!;

    /// <summary>
    /// Anno seconda dich. di intento
    /// </summary>
    public short pn_di2anno { get; set; }

    /// <summary>
    /// Numero seconda dich. di intento
    /// </summary>
    public int pn_di2numero { get; set; }

    /// <summary>
    /// Importo seconda dich. di intento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_di2importo { get; set; }

    /// <summary>
    /// Importo dich. di intento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_diimporto { get; set; }

    [ForeignKey("pn_conto, codditt")]
    [InverseProperty("prinots")]
    public virtual anagra anagra { get; set; } = null!;

    [ForeignKey("pn_causale")]
    [InverseProperty("prinots")]
    public virtual tabcauc pn_causaleNavigation { get; set; } = null!;
}
