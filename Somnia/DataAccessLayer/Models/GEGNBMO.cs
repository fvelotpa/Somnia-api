using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mo_tipork", "mo_anno", "mo_serie", "mo_numord", "mo_riga", "codditt")]
[Table("GEGNBMO")]
[Index("mo_tiporkor", "mo_annoor", "mo_serieor", "mo_numordor", "mo_rigaor", Name = "GEGNBMO_i254_4")]
public partial class GEGNBMO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_magaz2 { get; set; }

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

    /// <summary>
    /// Commessa (prod.)
    /// </summary>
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
    /// Stampa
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
    /// Tipo ordine collegato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tiporkor { get; set; }

    /// <summary>
    /// Anno ordine collegato
    /// </summary>
    public short mo_annoor { get; set; }

    /// <summary>
    /// Serie numeraz. ordine collegato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_serieor { get; set; }

    /// <summary>
    /// Numero ordine collegato
    /// </summary>
    public int mo_numordor { get; set; }

    /// <summary>
    /// Riag ordine collegato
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
    /// Commessa (CA)
    /// </summary>
    public int mo_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mo_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore residuo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valore { get; set; }

    /// <summary>
    /// Conto di contropartita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_contocontr { get; set; }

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

    /// <summary>
    /// Cod. Vuoto
    /// </summary>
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
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_ultagg { get; set; }

    /// <summary>
    /// molt. prezzo/qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_perqta { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont4 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont5 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont6 { get; set; }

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
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mo_ubicaz { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    public short mo_fase { get; set; }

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
    /// Flag prz netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprznet { get; set; } = null!;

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
    /// Un. Mis. prezzo:  se S= prezzo rel. a colli (preso da mo_umprz)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_umprz { get; set; } = null!;

    /// <summary>
    /// Sconto di promozione in % (non gestito RETAIL2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario) in valuta 0 (non utilizzato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scontv { get; set; }

    /// <summary>
    /// Commessa 2 (CA)
    /// </summary>
    public int mo_commeca2 { get; set; }

    /// <summary>
    /// Sottocommessa 2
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

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_codarfo { get; set; }
}
