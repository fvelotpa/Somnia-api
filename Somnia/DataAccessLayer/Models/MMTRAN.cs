using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_riga")]
[Table("MMTRANS")]
[Index("mm_codart", Name = "MMTRANS_keysei")]
[Index("mm_npnum", "mm_npanno", "mm_npserie", "mm_nptipo", "mm_npriga", Name = "MMTRANS_keyset")]
[Index("mm_ornum", "mm_oranno", "mm_orserie", "mm_ortipo", "mm_orriga", Name = "MMTRANS_keyter")]
public partial class MMTRAN
{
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

    [Key]
    public int mm_riga { get; set; }

    public short mm_magaz { get; set; }

    public short mm_magaz2 { get; set; }

    public short mm_causale { get; set; }

    public short mm_causale2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_colli { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezzo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont3 { get; set; }

    public short mm_codiva { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_preziva { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezvalc { get; set; }

    public short mm_controp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv { get; set; }

    /// <summary>
    /// commessa di gest. produz.
    /// </summary>
    public int mm_commen { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flelab { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flcom { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flstat { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_ortipo { get; set; }

    public short mm_oranno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mm_orserie { get; set; }

    public int mm_ornum { get; set; }

    public int mm_orriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_salcon { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? mm_matric { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_stasino { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_prelist { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? mm_codnomc { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_massakg { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_massaum2 { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valstat { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? mm_proorig { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_percvst { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string mm_codcfam { get; set; } = null!;

    /// <summary>
    /// commessa di ca
    /// </summary>
    public int mm_commeca { get; set; }

    /// <summary>
    /// subcommessa di ca
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca { get; set; } = null!;

    /// <summary>
    /// valore magazzino (prezzo * qta - sconti, tranne che per c/lav dove prezzo=prz lavoraz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    /// <summary>
    /// qta disimpegnata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadisimp { get; set; }

    /// <summary>
    /// colli disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_coldisimp { get; set; }

    /// <summary>
    /// valore della merce disimpegnata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valdisimp { get; set; }

    /// <summary>
    /// num di lotto
    /// </summary>
    public int mm_lotto { get; set; }

    /// <summary>
    /// quantita&apos; fatturazione (moltiplicato per il prezzo  e tolto gli sconti da il prezzo di fatt.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtafatt { get; set; }

    public int mm_contocontr { get; set; }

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
    /// valore ripartito spese acc.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_numpac { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_desciva { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descove { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descaum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mm_desmaga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mm_descfam { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descomm { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descena { get; set; }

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
    /// Data/ora ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_ultagg { get; set; }

    /// <summary>
    /// Data/ora ultimo agg. riga di nota
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_npultagg { get; set; }

    /// <summary>
    /// Data/ora ultimo agg. riga di ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_orultagg { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mm_desmaga2 { get; set; }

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
    /// Prezzo con ivain valuta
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
    /// esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_esist { get; set; }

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
    /// Qta disimpegnata su commessa da
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_pmqtadisda { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa da
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_pmvaldisda { get; set; }

    /// <summary>
    /// Qta residua  su commessa prima di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_pmqtares { get; set; }

    /// <summary>
    /// Valore residuo su commessa prima di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_pmvalres { get; set; }

    /// <summary>
    /// Qta residua  su commessadopo di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_pmqtarim { get; set; }

    /// <summary>
    /// Valore residuo su commessa dopo di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_pmvalrim { get; set; }

    /// <summary>
    /// descr. task (unbound)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? mm_destask { get; set; }

    /// <summary>
    /// dare/avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_darave { get; set; } = null!;

    /// <summary>
    /// flag se preventivi a livello di gruppo (S/N/F=figlio di prev di gr.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_prevgrup { get; set; } = null!;

    /// <summary>
    /// tipo gest costi : 1=solo pianif 2=solo costo 3=costo e qta 4=costo e lavoro 5=costo,qta e lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_gestcost { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mm_ubicaz { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? mm_desfase { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mm_codarfo { get; set; } = null!;

    /// <summary>
    /// flag buono consegna (S=si) (RET)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_flbc { get; set; } = null!;

    /// <summary>
    /// matricola (RET)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mm_matricx { get; set; }

    /// <summary>
    /// tipo riga :  (RET)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tiporiga { get; set; } = null!;

    /// <summary>
    /// esistenza prima (RET)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_espri { get; set; }

    /// <summary>
    /// esistenza dopo (RET)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_esdop { get; set; }

    /// <summary>
    /// data consegna (RET)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mm_datcons { get; set; }

    /// <summary>
    /// taglia (TCO+RET)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? mm_taglia { get; set; }

    /// <summary>
    /// cod. letto : articolo, barcode o codarfo (RET)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mm_codletto { get; set; } = null!;

    /// <summary>
    /// tipo cod. letto : A=articolo B=barcode C=codarfo (RET)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipletto { get; set; } = null!;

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
    /// cod. divisione CA2 (non utilizz)
    /// </summary>
    public short mm_coddivi { get; set; }

    /// <summary>
    /// Sconto di promozione in %
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario) in valuta 0 (non utilizzato)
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
    /// Codice promozione 1
    /// </summary>
    public int mm_codrepr1 { get; set; }

    /// <summary>
    /// Codice promozione 2
    /// </summary>
    public int mm_codrepr2 { get; set; }

    /// <summary>
    /// Codice promozione 3
    /// </summary>
    public int mm_codrepr3 { get; set; }

    /// <summary>
    /// Codice promozione 4
    /// </summary>
    public int mm_codrepr4 { get; set; }

    /// <summary>
    /// Codice promozione 5
    /// </summary>
    public int mm_codrepr5 { get; set; }

    /// <summary>
    /// Codice promozione 6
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
}
