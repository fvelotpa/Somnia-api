using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mo_riga")]
[Table("MOTRANS")]
[Index("mo_numordor", "mo_annoor", "mo_serieor", "mo_tiporkor", "mo_rigaor", Name = "MOTRANS_i254_4")]
[Index("mo_codart", Name = "MOTRANS_key10")]
public partial class MOTRAN
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int mo_riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime mo_datcons { get; set; }

    public short mo_magaz { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_magaz2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mo_unmis { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? mo_descr { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colli { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_coleva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevas { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colpre { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevapre { get; set; } = null!;

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezzo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv { get; set; }

    public short mo_codiva { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_preziva { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezvalc { get; set; }

    public int mo_commen { get; set; }

    [Unicode(false)]
    public string? mo_note { get; set; }

    public short mo_controp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_stasino { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tiporkor { get; set; }

    public short mo_annoor { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mo_serieor { get; set; }

    public int mo_numordor { get; set; }

    public int mo_rigaor { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prelist { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string mo_codcfam { get; set; } = null!;

    public int mo_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mo_subcommeca { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mo_valore { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_contocontr { get; set; }

    public int mo_codcena { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desint { get; set; }

    public short mo_codvuo { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_vprovv { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_vprovv2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mo_ump { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_confermato { get; set; } = null!;

    public int mo_lotto { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desciva { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mo_descove { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mo_desmaga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mo_descfam { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mo_descomm { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mo_descena { get; set; }

    /// <summary>
    /// Rilasciato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_rilasciato { get; set; } = null!;

    /// <summary>
    /// Aperto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_aperto { get; set; } = null!;

    /// <summary>
    /// Ricalcola impegni S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_ricimp { get; set; } = null!;

    /// <summary>
    /// Data consegna originaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_datconsor { get; set; }

    /// <summary>
    /// Cod. cliente versione db
    /// </summary>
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
    /// Data/ora aggiornam. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_ultagg { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_qtadaass { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevasass { get; set; } = null!;

    /// <summary>
    /// colli da ssegnare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_coldaass { get; set; }

    /// <summary>
    /// desc. 2.o magazzino
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_desmaga2 { get; set; }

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
    /// Prezzo con ivain valuta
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
    /// dispon.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_disp { get; set; }

    /// <summary>
    /// dispon. netta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_dispnet { get; set; }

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
    /// Flag prz netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprznet { get; set; } = null!;

    /// <summary>
    /// Flag riga a forfait
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flforf { get; set; } = null!;

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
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
    /// Tipo preventivo (Q)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oqtipo { get; set; }

    /// <summary>
    /// Anno preventivo
    /// </summary>
    public short mo_oqanno { get; set; }

    /// <summary>
    /// Serie preventivo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_oqserie { get; set; }

    /// <summary>
    /// Numero preventivo
    /// </summary>
    public int mo_oqnum { get; set; }

    /// <summary>
    /// Riga preventivo
    /// </summary>
    public int mo_oqriga { get; set; }

    /// <summary>
    /// Saldata riga preventivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_oqsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa da
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_pmqtadisda { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa da
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_pmvaldisda { get; set; }

    /// <summary>
    /// Qta residua  su commessa prima di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_pmqtares { get; set; }

    /// <summary>
    /// Valore residuo su commessa prima di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_pmvalres { get; set; }

    /// <summary>
    /// Qta residua  su commessadopo di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_pmqtarim { get; set; }

    /// <summary>
    /// Valore residuo su commessa dopo di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_pmvalrim { get; set; }

    /// <summary>
    /// descr. task (unbound)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? mo_destask { get; set; }

    /// <summary>
    /// dare/avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_darave { get; set; } = null!;

    /// <summary>
    /// flag se preventivi a livello di gruppo (S/N/F=figlio di prev di gr.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_prevgrup { get; set; } = null!;

    /// <summary>
    /// tipo gest costi : 1=solo pianif 2=solo costo 3=costo e qta 4=costo e lavoro 5=costo,qta e lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_gestcost { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mo_ubicaz { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? mo_desfase { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string mo_codarfo { get; set; } = null!;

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
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv5 { get; set; }
}
