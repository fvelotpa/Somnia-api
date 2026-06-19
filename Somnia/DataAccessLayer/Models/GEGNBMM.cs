using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_riga", "codditt")]
[Table("GEGNBMM")]
[Index("mm_ortipo", "mm_oranno", "mm_orserie", "mm_ornum", "mm_orriga", Name = "GEGNBMM_i250_1")]
public partial class GEGNBMM
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    /// Prezzo in lire iva compresa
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
    /// Commessa di gest. produz.
    /// </summary>
    public int mm_commen { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_flelab { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_flcom { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_flstat { get; set; }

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
    /// Numero matricola
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mm_matric { get; set; }

    /// <summary>
    /// Tipo Stampa/omaggio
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
    /// Provincia di origine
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
    /// Commessa di C.A.
    /// </summary>
    public int mm_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A.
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

    /// <summary>
    /// Quantita&apos; fatturazione (moltiplicato per il prezzo  e tolto gli sconti da il prezzo di fatt.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtafatt { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_contocontr { get; set; }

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

    /// <summary>
    /// Cod. contenitore
    /// </summary>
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
    /// rip. spese acc
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_numpac { get; set; }

    /// <summary>
    /// Cod. cliente versione DB
    /// </summary>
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
    /// molt. prezzo/qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_perqta { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont4 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont5 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont6 { get; set; }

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
    /// Valore magazzino in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valorev { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int mm_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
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
    /// fase
    /// </summary>
    public short mm_fase { get; set; }

    /// <summary>
    /// cod. tipo promozione (campagne)
    /// </summary>
    public short mm_codtpro { get; set; }

    /// <summary>
    /// Flag prz netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprznet { get; set; } = null!;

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
    /// Un. Mis. prezzo:  se S= prezzo rel. a colli (preso da mo_umprz)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_umprz { get; set; } = null!;

    /// <summary>
    /// Sconto di promozione in % (non gestito RETAIL2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario) in valuta 0 (non utilizzato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scontv { get; set; }

    /// <summary>
    /// Commessa 2 (CA)
    /// </summary>
    public int mm_commeca2 { get; set; }

    /// <summary>
    /// Sottocommessa 2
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
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv5 { get; set; }

    public short mm_codagen { get; set; }

    public short mm_codagen2 { get; set; }

    public short mm_codagen3 { get; set; }

    public short mm_codagen4 { get; set; }

    public short mm_codagen5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov1val { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov2val { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov3val { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov4val { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprov5val { get; set; } = null!;

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mm_codarfo { get; set; }
}
