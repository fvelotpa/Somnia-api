using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe Ordini/Impegni/preventivi
/// </summary>
[PrimaryKey("mo_numord", "mo_anno", "mo_serie", "mo_tipork", "mo_riga", "codditt")]
[Table("movord")]
[Index("mo_numordor", "mo_annoor", "mo_serieor", "mo_tiporkor", "mo_rigaor", "codditt", Name = "movord_i254_4")]
[Index("mo_oanum", "mo_oaanno", "mo_oaserie", "mo_oatipo", "mo_oariga", Name = "movord_key10")]
[Index("mo_codart", "codditt", Name = "movord_key11")]
[Index("mo_commeca", Name = "movord_key9")]
[Index("mo_pmtaskid", Name = "movord_mo_pmtaskid")]
public partial class movord
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mo_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mo_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mo_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mo_numord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int mo_riga { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    /// <summary>
    /// Data Consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_datcons { get; set; }

    /// <summary>
    /// Magazzino
    /// </summary>
    public short mo_magaz { get; set; }

    /// <summary>
    /// 2.o magazzino
    /// </summary>
    public short mo_magaz2 { get; set; }

    /// <summary>
    /// unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_unmis { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mo_descr { get; set; }

    /// <summary>
    /// Colli ordinati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colli { get; set; }

    /// <summary>
    /// Colli evasi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_coleva { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva { get; set; }

    /// <summary>
    /// Evasione C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevas { get; set; } = null!;

    /// <summary>
    /// Colli prenotati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colpre { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre { get; set; }

    /// <summary>
    /// Prenotazione C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevapre { get; set; } = null!;

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezzo { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont3 { get; set; }

    /// <summary>
    /// Perc. Provvigioni 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv { get; set; }

    /// <summary>
    /// Cod. Iva
    /// </summary>
    public short mo_codiva { get; set; }

    /// <summary>
    /// Prezzo Iva compresa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_preziva { get; set; }

    /// <summary>
    /// prezzo in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezvalc { get; set; }

    public int mo_commen { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mo_note { get; set; }

    /// <summary>
    /// Contropartita
    /// </summary>
    public short mo_controp { get; set; }

    /// <summary>
    /// Stampa/omaggi/sc merce
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_stasino { get; set; } = null!;

    /// <summary>
    /// Perc. Provvigioni 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv2 { get; set; }

    /// <summary>
    /// Tipo ordine collegato (imp.collegati)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tiporkor { get; set; }

    /// <summary>
    /// Anno ordine collegato (imp.collegati)
    /// </summary>
    public short mo_annoor { get; set; }

    /// <summary>
    /// Serie numeraz. ordine collegato (imp.collegati)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_serieor { get; set; }

    /// <summary>
    /// Numero ordine collegato (imp.collegati)
    /// </summary>
    public int mo_numordor { get; set; }

    /// <summary>
    /// Riag ordine collegato (imp.collegati)
    /// </summary>
    public int? mo_rigaor { get; set; }

    /// <summary>
    /// Prezzo di listino
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prelist { get; set; }

    /// <summary>
    /// Cod. linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mo_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (CA) ord/imp
    /// </summary>
    public int mo_commeca { get; set; }

    /// <summary>
    ///  Sottocommessa ord/imp
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mo_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore residuo della riga ordine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valore { get; set; }

    /// <summary>
    /// Conto di contropartita CA
    /// </summary>
    public int mo_contocontr { get; set; }

    /// <summary>
    /// Cod. centro C.A.
    /// </summary>
    public int mo_codcena { get; set; }

    /// <summary>
    /// Descizione aggiuntiva
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desint { get; set; }

    public short mo_codvuo { get; set; }

    /// <summary>
    /// Valore Provvigioni 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv { get; set; }

    /// <summary>
    /// Valore Provvigioni 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv2 { get; set; }

    /// <summary>
    /// Unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_ump { get; set; } = null!;

    /// <summary>
    /// Confermato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_confermato { get; set; } = null!;

    /// <summary>
    /// Lotto
    /// </summary>
    public int mo_lotto { get; set; }

    /// <summary>
    /// Rilasciato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_rilasciato { get; set; } = null!;

    /// <summary>
    /// Aperto S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_aperto { get; set; } = null!;

    /// <summary>
    /// provv. a valore S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_ricimp { get; set; } = null!;

    /// <summary>
    /// Data consegna originaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_datconsor { get; set; }

    public int mo_codclie { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura3 { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_ultagg { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_perqta { get; set; }

    /// <summary>
    /// Flag kit (nessuno, anal. sintet, comp.anal, comp.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int mo_ktriga { get; set; }

    /// <summary>
    /// Prezzo con iva in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezivav { get; set; }

    /// <summary>
    /// Valore residuo riga in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valorev { get; set; }

    /// <summary>
    /// Valore complessivo originario (eq. come significato a mm_valore)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valoremm { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont6 { get; set; }

    /// <summary>
    /// Tipo Documento ordine aperto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oatipo { get; set; }

    /// <summary>
    /// Anno o.a.
    /// </summary>
    public short mo_oaanno { get; set; }

    /// <summary>
    /// Serie o.a.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_oaserie { get; set; }

    /// <summary>
    /// Numero o.a.
    /// </summary>
    public int mo_oanum { get; set; }

    /// <summary>
    /// Riga o.a.
    /// </summary>
    public int mo_oariga { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno o.a.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_oaqtadis { get; set; }

    /// <summary>
    /// Colli disimpegno o.a.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_oacoldis { get; set; }

    /// <summary>
    /// valore della merce disimpegnata o.a.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_oavaldis { get; set; }

    /// <summary>
    /// Saldata riga o.a.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_oasalcon { get; set; } = null!;

    /// <summary>
    /// Controllato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flelab { get; set; } = null!;

    /// <summary>
    /// Da controllare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flcom { get; set; } = null!;

    /// <summary>
    /// Flag prz netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprznet { get; set; } = null!;

    /// <summary>
    /// Flag riga a forfait (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flforf { get; set; } = null!;

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mo_matric { get; set; } = null!;

    /// <summary>
    /// Vers. d.b.
    /// </summary>
    public short mo_verdb { get; set; }

    /// <summary>
    /// Un. Mis. prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_umprz { get; set; } = null!;

    /// <summary>
    /// Quant.per umprz
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_qtap { get; set; }

    /// <summary>
    /// Quant. evasa per umprz
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_qtapeva { get; set; }

    /// <summary>
    /// Quant. prenotata per umprz
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_qtappre { get; set; }

    /// <summary>
    /// Prezzo un. per umprz
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_przp { get; set; }

    /// <summary>
    /// Prezzo un. per umprz in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_przpval { get; set; }

    /// <summary>
    /// Prezzo un. per umprz iva compr.
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_przpiva { get; set; }

    /// <summary>
    /// Quant. disimp. in umprz o.a.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_oaqtapdis { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short mo_fase { get; set; }

    /// <summary>
    /// cod. lav.
    /// </summary>
    public short mo_codlavo { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int mo_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_pmvaldis { get; set; }

    /// <summary>
    /// Tipo offerta crm (!)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oqtipo { get; set; }

    /// <summary>
    /// Anno  offerta crm
    /// </summary>
    public short mo_oqanno { get; set; }

    /// <summary>
    /// Serie  offerta crm
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_oqserie { get; set; }

    /// <summary>
    /// Numero  offerta crm
    /// </summary>
    public int mo_oqnum { get; set; }

    /// <summary>
    /// Riga offerta crm
    /// </summary>
    public int mo_oqriga { get; set; }

    /// <summary>
    /// Saldata riga preventivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_oqsalcon { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mo_ubicaz { get; set; } = null!;

    /// <summary>
    /// cod. p.finito padre (per espl. db)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_codpf { get; set; }

    /// <summary>
    /// Data validità DB (per espl. db)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_dtvaldb { get; set; }

    /// <summary>
    /// vers. offerta crm
    /// </summary>
    public int mo_oqvers { get; set; }

    /// <summary>
    /// cod. tipo promozione (campagne)
    /// </summary>
    public short mo_codtpro { get; set; }

    /// <summary>
    /// Riga i.c. da utorizzare (cond. comm. speciali) S/N (solo Si/no, per ora)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_autoriz { get; set; } = null!;

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_datfin { get; set; }

    /// <summary>
    /// Descr.  taglia del padre, come filtro (per i tipi Y)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mo_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia padre, come filtro (per i tipi Y)
    /// </summary>
    public short mo_tcindtagl { get; set; }

    /// <summary>
    /// cod. divisione CA2 (non utilizz)
    /// </summary>
    public short mo_coddivi { get; set; }

    /// <summary>
    /// Sconto di promozione in %
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario) in valuta 0 (non utilizzato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scontv { get; set; }

    /// <summary>
    /// Nome PC / Sessione terminal (per individuare l&apos;associazione fra PC e registratore di cassa da utilizzare)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mo_codrepc { get; set; } = null!;

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mo_opnome { get; set; } = null!;

    /// <summary>
    /// Codice promozione 1
    /// </summary>
    public int mo_codrepr1 { get; set; }

    /// <summary>
    /// Codice promozione 2
    /// </summary>
    public int mo_codrepr2 { get; set; }

    /// <summary>
    /// Codice promozione 3
    /// </summary>
    public int mo_codrepr3 { get; set; }

    /// <summary>
    /// Codice promozione 4
    /// </summary>
    public int mo_codrepr4 { get; set; }

    /// <summary>
    /// Codice promozione 5
    /// </summary>
    public int mo_codrepr5 { get; set; }

    /// <summary>
    /// Codice promozione 6
    /// </summary>
    public int mo_codrepr6 { get; set; }

    /// <summary>
    /// Chiave di collegamento con schedulatore NETPRO
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_netpid { get; set; }

    /// <summary>
    /// Status dell&apos;ordine sullo schedulatore NETPRO
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_netpstatus { get; set; }

    /// <summary>
    /// Net@Pro: data fianificaz. inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_dtpianini { get; set; }

    /// <summary>
    /// Net@Pro: data fianificaz. fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_dtpianfin { get; set; }

    /// <summary>
    /// Net@Pro: data richiesta inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_dtrichini { get; set; }

    /// <summary>
    /// Net@Pro: data richiesta fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_dtrichfin { get; set; }

    /// <summary>
    /// Codice 1° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr1out { get; set; }

    /// <summary>
    /// Codice 2° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr2out { get; set; }

    /// <summary>
    /// Codice 3° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr3out { get; set; }

    /// <summary>
    /// Codice 4° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr4out { get; set; }

    /// <summary>
    /// Codice 5° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr5out { get; set; }

    /// <summary>
    /// Codice 6° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr6out { get; set; }

    /// <summary>
    /// Tipo Riga Documento (&apos;N&apos; = Normale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_tiporiga { get; set; } = null!;

    /// <summary>
    /// Prezzo modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprzmod { get; set; } = null!;

    /// <summary>
    /// Sconto 1 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc1mod { get; set; } = null!;

    /// <summary>
    /// Sconto 2 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc2mod { get; set; } = null!;

    /// <summary>
    /// Sconto 3 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc3mod { get; set; } = null!;

    /// <summary>
    /// Sconto 4 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc4mod { get; set; } = null!;

    /// <summary>
    /// Sconto 5 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc5mod { get; set; } = null!;

    /// <summary>
    /// Sconto 6 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc6mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 1 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov1mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 2 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov2mod { get; set; } = null!;

    /// <summary>
    /// Valore totale sconti a percentuale differiti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_scpercdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov1percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov1valdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov2percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov2valdiff { get; set; }

    /// <summary>
    /// Commessa 2 (CA) ord/imp
    /// </summary>
    public int mo_commeca2 { get; set; }

    /// <summary>
    /// Sottocommessa 2 ord/imp
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mo_subcommeca2 { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica 2
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mo_ubicaz2 { get; set; } = null!;

    /// <summary>
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_provv5 { get; set; }

    /// <summary>
    /// Provvigione 3 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov3mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 4 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov4mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 5 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov5mod { get; set; } = null!;

    /// <summary>
    /// Codice della Distinta Base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_disbas { get; set; }

    /// <summary>
    /// Riga della distinta base padre (solo Y,U)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_disbasriga { get; set; }

    /// <summary>
    /// Versione della distinta base
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string mo_disbasvers { get; set; } = null!;

    /// <summary>
    /// Codice ciclo 
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_ciclo { get; set; }

    /// <summary>
    /// Versione del ciclo
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string mo_ciclovers { get; set; } = null!;

    /// <summary>
    /// Revisione disegno
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? mo_revdis { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov3percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov3valdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov4percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov4valdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov5percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a valore differite agente 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov5valdiff { get; set; }

    /// <summary>
    /// Codice Agente 1
    /// </summary>
    public short mo_codagen { get; set; }

    /// <summary>
    /// Codice Agente 2
    /// </summary>
    public short mo_codagen2 { get; set; }

    /// <summary>
    /// Codice Agente 3
    /// </summary>
    public short mo_codagen3 { get; set; }

    /// <summary>
    /// Codice Agente 4
    /// </summary>
    public short mo_codagen4 { get; set; }

    /// <summary>
    /// Codice Agente 5
    /// </summary>
    public short mo_codagen5 { get; set; }

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 1 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov1val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 2 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov2val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 3 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov3val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 4 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov4val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 5 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov5val { get; set; } = null!;

    /// <summary>
    /// Codice della distinta base padre (solo Y,U)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_disbasp { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    public int mo_ivmid { get; set; }

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_costorel { get; set; }

    /// <summary>
    /// Data calcolo costi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_costoreldt { get; set; }

    /// <summary>
    /// Escludi dagli anticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_noant { get; set; } = null!;

    /// <summary>
    /// Escludi dai posticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_nopos { get; set; } = null!;

    /// <summary>
    /// Escludi dagli annullamenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_noann { get; set; } = null!;

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_codarfo { get; set; }

    /// <summary>
    /// Descrizione calcolo prezzo
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mo_descalcprz { get; set; }

    /// <summary>
    /// Descrizione calcolo sconto
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mo_descalcscn { get; set; }

    /// <summary>
    /// Descrizione calcolo provvigione
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mo_descalcprv { get; set; }

    /// <summary>
    /// Tipork dell&apos;impegno associato alla riga (per drop shipping)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_dstipo { get; set; } = null!;

    /// <summary>
    /// Anno dell&apos;impegno associato alla riga (per drop shipping)
    /// </summary>
    public short mo_dsanno { get; set; }

    /// <summary>
    /// Serie dell&apos;impegno associato alla riga (per drop shipping)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_dsserie { get; set; } = null!;

    /// <summary>
    /// Numero dell&apos;impegno associato alla riga (per drop shipping)
    /// </summary>
    public int mo_dsnum { get; set; }

    /// <summary>
    /// Num. riga dell&apos;impegno associato alla riga (per drop shipping)
    /// </summary>
    public int mo_dsriga { get; set; }

    /// <summary>
    /// Codice fornitore Drop Shipping
    /// </summary>
    public int mo_codforn { get; set; }

    /// <summary>
    /// Data conferma
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_datconf { get; set; }

    /// <summary>
    /// Costo relativo a fornitore drop shipping
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_costo { get; set; }

    /// <summary>
    /// Codice Contratto/Appalto gestito nella tabella tabappa
    /// </summary>
    public int mo_codappa { get; set; }

    /// <summary>
    /// Tipo Documento ordine produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_optipo { get; set; } = null!;

    /// <summary>
    /// Anno o.p.
    /// </summary>
    public short mo_opanno { get; set; }

    /// <summary>
    /// Serie o.p.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_opserie { get; set; } = null!;

    /// <summary>
    /// Numero o.p.
    /// </summary>
    public int mo_opnum { get; set; }

    /// <summary>
    /// Riga o.p.
    /// </summary>
    public int mo_opriga { get; set; }

    /// <summary>
    /// Codice Causale Annullamento
    /// </summary>
    public short mo_codcaua { get; set; }

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_paeorigv { get; set; }

    [ForeignKey("mo_codart, codditt")]
    [InverseProperty("movords")]
    public virtual artico artico { get; set; } = null!;

    [InverseProperty("movord")]
    public virtual ICollection<keyord> keyords { get; set; } = new List<keyord>();

    [ForeignKey("mo_numord, mo_anno, mo_serie, mo_tipork, codditt")]
    [InverseProperty("movords")]
    public virtual testord testord { get; set; } = null!;
}
