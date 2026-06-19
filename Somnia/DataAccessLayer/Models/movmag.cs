using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe documenti di carico/scarico magazzino
/// </summary>
[PrimaryKey("mm_numdoc", "mm_anno", "mm_serie", "mm_tipork", "mm_riga", "codditt")]
[Table("movmag")]
[Index("mm_ornum", "mm_oranno", "mm_orserie", "mm_ortipo", "mm_orriga", Name = "movmag_i250_1")]
[Index("mm_clnum", "mm_clanno", "mm_clserie", "mm_cltipo", "mm_clriga", Name = "movmag_i250_3")]
[Index("codditt", "mm_ipcltipo", "mm_ipclanno", "mm_ipclserie", "mm_ipclnum", "mm_ipclriga", Name = "movmag_i250_4")]
[Index("codditt", "mm_mgatipo", "mm_mgaanno", "mm_mgaserie", "mm_mganum", Name = "movmag_i250_5")]
[Index("mm_codart", "codditt", Name = "movmag_key10")]
[Index("codditt", "mm_actipo", "mm_acanno", "mm_acserie", "mm_acnum", Name = "movmag_key11")]
[Index("mm_prnum", "mm_pranno", "mm_prserie", "mm_prtipo", "mm_prriga", Name = "movmag_key6")]
[Index("mm_ccnum", "mm_ccanno", "mm_ccserie", "mm_cctipo", "mm_ccriga", Name = "movmag_key7")]
[Index("mm_commeca", Name = "movmag_key8")]
[Index("mm_npnum", "mm_npanno", "mm_npserie", "mm_nptipo", "mm_npriga", Name = "movmag_key9")]
[Index("mm_pmtaskid", Name = "movmag_ol_pmtaskid")]
public partial class movmag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mm_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mm_riga { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    public short mm_magaz { get; set; }

    /// <summary>
    /// Cod. 2.o magazzino
    /// </summary>
    public short mm_magaz2 { get; set; }

    /// <summary>
    /// Cod. Causale Magaz.
    /// </summary>
    public short mm_causale { get; set; }

    /// <summary>
    /// Cod. 2.a cuasale di magaz.
    /// </summary>
    public short mm_causale2 { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    /// <summary>
    /// Colli (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_colli { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    /// <summary>
    /// Prezzo (di fatturazione) in lire iva esclusa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezzo { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont3 { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short mm_codiva { get; set; }

    /// <summary>
    /// Prezzo in lire-euro iva compresa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_preziva { get; set; }

    /// <summary>
    /// Prezzo in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezvalc { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq.
    /// </summary>
    public short mm_controp { get; set; }

    /// <summary>
    /// Perc. provvigioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv { get; set; }

    /// <summary>
    /// se fattura proforma, n. impegno cliente a cui la riga della  fattura proforma è ricollegata
    /// </summary>
    public int mm_commen { get; set; }

    /// <summary>
    /// Controllato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flelab { get; set; } = null!;

    /// <summary>
    /// Da controllare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flcom { get; set; } = null!;

    /// <summary>
    /// provv. a valore &apos; &apos; = N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flstat { get; set; } = null!;

    /// <summary>
    /// Tipo Documento ordine impegno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_ortipo { get; set; }

    /// <summary>
    /// Anno Ordine/impegno
    /// </summary>
    public short mm_oranno { get; set; }

    /// <summary>
    /// Serie Ordine/impegno
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_orserie { get; set; }

    /// <summary>
    /// Numero Ordine/Impegno
    /// </summary>
    public int mm_ornum { get; set; }

    /// <summary>
    /// Riga Ordine/impegno
    /// </summary>
    public int mm_orriga { get; set; }

    /// <summary>
    /// Saldo/In Conto (S/C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_salcon { get; set; }

    /// <summary>
    /// barcode
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mm_matric { get; set; }

    /// <summary>
    /// Tipo Stampa/omaggi/sc.merce N=non stampare S/blank=stampa M=sconto merce, O=omaggio impon. P=omaggio imp+iva,   X=sconto merce NC
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_stasino { get; set; } = null!;

    /// <summary>
    /// Prezzo listino
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prelist { get; set; }

    /// <summary>
    /// Codice Nomenclatura combinata (Intrastat)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mm_codnomc { get; set; }

    /// <summary>
    /// Massa in Kg. (Intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_massakg { get; set; }

    /// <summary>
    /// Massa in un.mis. alternativa (intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_massaum2 { get; set; }

    /// <summary>
    /// Valore statistico (intrastat)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valstat { get; set; }

    /// <summary>
    /// Provincia di origine (intrastat)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? mm_proorig { get; set; }

    /// <summary>
    /// Perc. 2.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv2 { get; set; }

    /// <summary>
    /// Percentuale valore statistico (Intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_percvst { get; set; }

    /// <summary>
    /// Codice Linea (C.A.)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mm_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa di C.A. doc.mag
    /// </summary>
    public int mm_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A. doc.mag
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore magazzino (prezzo * qta - sconti, tranne che per c/lav dove prezzo=prz lavoraz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadisimp { get; set; }

    /// <summary>
    /// Colli disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_coldisimp { get; set; }

    /// <summary>
    /// valore della merce disimpegnata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valdisimp { get; set; }

    /// <summary>
    /// Numero di lotto
    /// </summary>
    public int mm_lotto { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtafatt { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.)
    /// </summary>
    public int mm_contocontr { get; set; }

    /// <summary>
    /// Codice Centro (C.A.)
    /// </summary>
    public int mm_codcena { get; set; }

    /// <summary>
    /// Descrizione articolo (estensione)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mm_desint { get; set; }

    public short mm_codvuo { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv2 { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_ump { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mm_note { get; set; }

    /// <summary>
    /// importo ripartito spese trasporto/inc/imballo/bolli
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_numpac { get; set; }

    public int mm_codclie { get; set; }

    /// <summary>
    /// Tipo Documento carico produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_prtipo { get; set; }

    /// <summary>
    /// Anno carico produzione
    /// </summary>
    public short mm_pranno { get; set; }

    /// <summary>
    /// Serie carico produzione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_prserie { get; set; }

    /// <summary>
    /// Numero carico produzione
    /// </summary>
    public int mm_prnum { get; set; }

    /// <summary>
    /// Riga carico produzione
    /// </summary>
    public int mm_prriga { get; set; }

    /// <summary>
    /// Tipo Documento carico in c/lav
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_cltipo { get; set; }

    /// <summary>
    /// Anno carico in c/lav
    /// </summary>
    public short mm_clanno { get; set; }

    /// <summary>
    /// Serie carico in c/lav
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_clserie { get; set; }

    /// <summary>
    /// Numero carico in c/lav
    /// </summary>
    public int mm_clnum { get; set; }

    /// <summary>
    /// Riga carico in c/lav
    /// </summary>
    public int mm_clriga { get; set; }

    /// <summary>
    /// Tipo Documento nota di prel
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_nptipo { get; set; }

    /// <summary>
    /// Anno nota di prel.
    /// </summary>
    public short mm_npanno { get; set; }

    /// <summary>
    /// Serie nota di prel.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_npserie { get; set; }

    /// <summary>
    /// Numero nota di prel
    /// </summary>
    public int mm_npnum { get; set; }

    /// <summary>
    /// Riga nota di prel
    /// </summary>
    public int mm_npriga { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis { get; set; }

    /// <summary>
    /// Colli disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npcoldis { get; set; }

    /// <summary>
    /// valore della merce disimpegnata np
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_npvaldis { get; set; }

    /// <summary>
    /// Saldata riga n.p.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_npsalcon { get; set; } = null!;

    /// <summary>
    /// colli evasi np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprcoleva { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquaeva { get; set; }

    /// <summary>
    /// Saldata riga n.p. (solo prb)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_nprflevas { get; set; } = null!;

    /// <summary>
    /// valore inevaso della n.p. (solo prb)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_nprvalore { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_misura3 { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_ultagg { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_perqta { get; set; }

    /// <summary>
    /// Flag kit (nessuno, anal. sintet, comp.anal, comp.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int mm_ktriga { get; set; }

    /// <summary>
    /// Prezzo con iva in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezivav { get; set; }

    /// <summary>
    /// Valore riga in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valorev { get; set; }

    /// <summary>
    /// Valore disimpegno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valdisimpv { get; set; }

    /// <summary>
    /// Valore ripartito spese acc. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_numpacv { get; set; }

    /// <summary>
    /// valore della merce disimpegnata np in val
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_npvaldisv { get; set; }

    /// <summary>
    /// valore inevaso della n.p. (solo prb) in val
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_nprvalorev { get; set; }

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_costorel { get; set; }

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datfin { get; set; }

    /// <summary>
    /// Tipo Documento fatt. acconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_actipo { get; set; }

    /// <summary>
    /// Anno fattura cconto
    /// </summary>
    public short mm_acanno { get; set; }

    /// <summary>
    /// Serie fattura acconto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_acserie { get; set; }

    /// <summary>
    /// Numero fattura acconto
    /// </summary>
    public int mm_acnum { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont6 { get; set; }

    /// <summary>
    /// Tipo Documento carico prod. c/lavoro att.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_cctipo { get; set; }

    /// <summary>
    /// Anno carico prod. c/lavoro att.
    /// </summary>
    public short mm_ccanno { get; set; }

    /// <summary>
    /// Serie carico prod. c/lavoro att.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_ccserie { get; set; }

    /// <summary>
    /// Numero carico prod. c/lavoro att.
    /// </summary>
    public int mm_ccnum { get; set; }

    /// <summary>
    /// Riga carico prod. c/lavoro attivo
    /// </summary>
    public int mm_ccriga { get; set; }

    /// <summary>
    /// Valore ripartito costi accessori extra doc.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_numpex { get; set; }

    /// <summary>
    /// Flag prz netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprznet { get; set; } = null!;

    /// <summary>
    /// Flag riga a forfait
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flforf { get; set; } = null!;

    /// <summary>
    /// Vers. d.b.
    /// </summary>
    public short mm_verdb { get; set; }

    /// <summary>
    /// Un. Mis. prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_umprz { get; set; } = null!;

    /// <summary>
    /// Quant.per umprz
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtap { get; set; }

    /// <summary>
    /// Prezzo un. per umprz
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_przp { get; set; }

    /// <summary>
    /// Prezzo un. per umprz in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_przpval { get; set; }

    /// <summary>
    /// Prezzo un. per umprz iva compr.
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_przpiva { get; set; }

    /// <summary>
    /// Quant. disimp. in umprz ord.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtapdis { get; set; }

    /// <summary>
    /// Quant. dis. in umprz su nota
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtapdis { get; set; }

    /// <summary>
    /// Quant. evasa in umprz (solo n.p.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprqtapeva { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short mm_fase { get; set; }

    /// <summary>
    /// cod. lav.
    /// </summary>
    public short mm_codlavo { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int mm_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S Q=solo qtafiglio  V=solo valore padre
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_pmvaldis { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mm_ubicaz { get; set; } = null!;

    /// <summary>
    /// cod. tipo promozione (campagne)
    /// </summary>
    public short mm_codtpro { get; set; }

    /// <summary>
    /// Descr.  taglia del padre, come filtro (per i tipi U)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mm_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia padre, come filtro (per i tipi U)
    /// </summary>
    public short mm_tcindtagl { get; set; }

    /// <summary>
    /// cod. divisione CA2
    /// </summary>
    public short mm_coddivi { get; set; }

    /// <summary>
    /// Sconto di promozione in %
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario) in valuta 0
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scontv { get; set; }

    /// <summary>
    /// Nome PC / Sessione terminal (per individuare l&apos;associazione fra PC e registratore di cassa da utilizzare)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mm_codrepc { get; set; } = null!;

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mm_opnome { get; set; } = null!;

    /// <summary>
    /// Codice 1° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mm_codrepr1 { get; set; }

    /// <summary>
    /// Codice 2° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mm_codrepr2 { get; set; }

    /// <summary>
    /// Codice 3° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mm_codrepr3 { get; set; }

    /// <summary>
    /// Codice 4° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mm_codrepr4 { get; set; }

    /// <summary>
    /// Codice 5° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mm_codrepr5 { get; set; }

    /// <summary>
    /// Codice 6° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mm_codrepr6 { get; set; }

    /// <summary>
    /// Tipo Documento carico in c/visione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_cvtipo { get; set; }

    /// <summary>
    /// Anno carico in c/visione
    /// </summary>
    public short mm_cvanno { get; set; }

    /// <summary>
    /// Serie carico in c/visione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_cvserie { get; set; }

    /// <summary>
    /// Numero carico in c/visione
    /// </summary>
    public int mm_cvnum { get; set; }

    /// <summary>
    /// Riga carico in c/visione
    /// </summary>
    public int mm_cvriga { get; set; }

    /// <summary>
    /// Codice 1° promozione applicata sulla riga
    /// </summary>
    public int mm_codrepr1out { get; set; }

    /// <summary>
    /// Codice 2° promozione applicata sulla riga
    /// </summary>
    public int mm_codrepr2out { get; set; }

    /// <summary>
    /// Codice 3° promozione applicata sulla riga
    /// </summary>
    public int mm_codrepr3out { get; set; }

    /// <summary>
    /// Codice 4° promozione applicata sulla riga
    /// </summary>
    public int mm_codrepr4out { get; set; }

    /// <summary>
    /// Codice 5° promozione applicata sulla riga
    /// </summary>
    public int mm_codrepr5out { get; set; }

    /// <summary>
    /// Codice 6° promozione applicata sulla riga
    /// </summary>
    public int mm_codrepr6out { get; set; }

    /// <summary>
    /// Tipo Riga Documento (&apos;N&apos; = Normale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tiporiga { get; set; } = null!;

    /// <summary>
    /// Prezzo modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprzmod { get; set; } = null!;

    /// <summary>
    /// Sconto 1 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flsc1mod { get; set; } = null!;

    /// <summary>
    /// Sconto 2 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flsc2mod { get; set; } = null!;

    /// <summary>
    /// Sconto 3 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flsc3mod { get; set; } = null!;

    /// <summary>
    /// Sconto 4 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flsc4mod { get; set; } = null!;

    /// <summary>
    /// Sconto 5 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flsc5mod { get; set; } = null!;

    /// <summary>
    /// Sconto 6 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flsc6mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 1 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov1mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 2 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov2mod { get; set; } = null!;

    /// <summary>
    /// Valore totale sconti a percentuale differiti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_scpercdiff { get; set; }

    /// <summary>
    /// Valore totale sconti a valore differiti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_scvaldiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov1percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov1valdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov2percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov2valdiff { get; set; }

    /// <summary>
    /// Commessa 2 (CA)  doc.mag
    /// </summary>
    public int mm_commeca2 { get; set; }

    /// <summary>
    /// Sottocommessa 2  doc.mag
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca2 { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica 2
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mm_ubicaz2 { get; set; } = null!;

    /// <summary>
    /// Importo provv. 3.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_provv5 { get; set; }

    /// <summary>
    /// Provvigione 3 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov3mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 4 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov4mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 5 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov5mod { get; set; } = null!;

    /// <summary>
    /// Codice della Distinta Base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mm_disbas { get; set; }

    /// <summary>
    /// Riga della distinta base padre (solo Y,U)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_disbasriga { get; set; }

    /// <summary>
    /// Versione della distinta base
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string mm_disbasvers { get; set; } = null!;

    /// <summary>
    /// Codice ciclo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mm_ciclo { get; set; }

    /// <summary>
    /// Versione del ciclo
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string mm_ciclovers { get; set; } = null!;

    /// <summary>
    /// Revisione disegno
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? mm_revdis { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov3percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov3valdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov4percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov4valdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov5percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_prov5valdiff { get; set; }

    /// <summary>
    /// Codice Agente 1
    /// </summary>
    public short mm_codagen { get; set; }

    /// <summary>
    /// Codice Agente 2
    /// </summary>
    public short mm_codagen2 { get; set; }

    /// <summary>
    /// Codice Agente 3
    /// </summary>
    public short mm_codagen3 { get; set; }

    /// <summary>
    /// Codice Agente 4
    /// </summary>
    public short mm_codagen4 { get; set; }

    /// <summary>
    /// Codice Agente 5
    /// </summary>
    public short mm_codagen5 { get; set; }

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 1 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov1val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 2 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov2val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 3 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov3val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 4 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov4val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 5 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov5val { get; set; } = null!;

    /// <summary>
    /// Codice della distinta base padre (solo Y,U)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mm_disbasp { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    public int mm_ivmid { get; set; }

    /// <summary>
    /// Tipo Documento collegato per magazzino automatico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_mgatipo { get; set; }

    /// <summary>
    /// Anno documento collegato per magazzino automatico
    /// </summary>
    public short mm_mgaanno { get; set; }

    /// <summary>
    /// Serie documento per collegamento magazzino automatico
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_mgaserie { get; set; }

    /// <summary>
    /// Numero documento per documento automatico
    /// </summary>
    public int mm_mganum { get; set; }

    /// <summary>
    /// Riga documento per collegamento automatico
    /// </summary>
    public int mm_mgariga { get; set; }

    /// <summary>
    /// Invia a magazzino automatico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_mgainvia { get; set; } = null!;

    /// <summary>
    /// Data esplosione distinta base
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mm_dtvaldb { get; set; }

    /// <summary>
    /// Codice Iva originario della riga di acconto evaso
    /// </summary>
    public short mm_accodiva { get; set; }

    /// <summary>
    /// Data calcolo costi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mm_costoreldt { get; set; }

    /// <summary>
    /// Riga nota di prel per fatture proforma (evasione fittizia della np)
    /// </summary>
    public int mm_nppfriga { get; set; }

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mm_codarfo { get; set; }

    /// <summary>
    /// Descrizione calcolo prezzo
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mm_descalcprz { get; set; }

    /// <summary>
    /// Descrizione calcolo sconto
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mm_descalcscn { get; set; }

    /// <summary>
    /// Descrizione calcolo provvigione
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mm_descalcprv { get; set; }

    /// <summary>
    /// Codice appalto/contratto gestito in tabappa
    /// </summary>
    public int mm_codappa { get; set; }

    /// <summary>
    /// Tipo impegno produzione conto lavoro passivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_ipcltipo { get; set; } = null!;

    /// <summary>
    /// Anno impegno produzione conto lavoro passivo
    /// </summary>
    public short mm_ipclanno { get; set; }

    /// <summary>
    /// Serie impegno produzione conto lavoro passivo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_ipclserie { get; set; } = null!;

    /// <summary>
    /// Numero impegno produzione conto lavoro passivo
    /// </summary>
    public int mm_ipclnum { get; set; }

    /// <summary>
    /// Riga impegno produzione conto lavoro passivo
    /// </summary>
    public int mm_ipclriga { get; set; }

    /// <summary>
    /// Aliquota estera (OSS/IOSS)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_aliqoss { get; set; }

    /// <summary>
    /// Valore imponibile estero (OSS/IOSS)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_imponiboss { get; set; }

    /// <summary>
    /// Paese di origine (OSS/IOSS)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? mm_iosspaeorig { get; set; }

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_paeorigv { get; set; }

    [ForeignKey("mm_codart, codditt")]
    [InverseProperty("movmags")]
    public virtual artico artico { get; set; } = null!;

    [InverseProperty("movmag")]
    public virtual ICollection<keymag> keymags { get; set; } = new List<keymag>();

    [ForeignKey("mm_numdoc, mm_anno, mm_serie, mm_tipork, codditt")]
    [InverseProperty("movmags")]
    public virtual testmag testmag { get; set; } = null!;
}
