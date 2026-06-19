using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mn_tipork", "mn_anno", "mn_serie", "mn_numord", "mn_riga", "mn_progrdb", "codditt")]
[Table("TTMOPERNPOP")]
public partial class TTMOPERNPOP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int mn_conto { get; set; }

    /// <summary>
    /// Tipo Bolla/Fattura
    /// </summary>
    public short mn_tipobf { get; set; }

    /// <summary>
    /// Data ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mn_datord { get; set; }

    /// <summary>
    /// Descrizione conto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mn_descr1 { get; set; }

    /// <summary>
    /// Data consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mn_tddatcons { get; set; }

    /// <summary>
    /// Descrizione Tipo Bolla/Fattura
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mn_destpbf { get; set; }

    /// <summary>
    /// Tipo Sempre &apos;Y&apos;
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mn_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mn_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mn_serie { get; set; } = null!;

    /// <summary>
    /// Numero d&apos;ordine
    /// </summary>
    [Key]
    public int mn_numord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int mn_riga { get; set; }

    /// <summary>
    /// 0 sulle righe Y originarie, &gt; 0 per i figli delle righe Y (da espl. d.b.)
    /// </summary>
    [Key]
    public int mn_progrdb { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mn_codart { get; set; } = null!;

    /// <summary>
    /// Data consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mn_datcons { get; set; }

    /// <summary>
    /// Codice magazzino
    /// </summary>
    public short mn_magaz { get; set; }

    /// <summary>
    /// (non serve)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_magaz2 { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mn_unmis { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mn_descr { get; set; }

    /// <summary>
    /// Colli prenotati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_colpre { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quapre { get; set; }

    /// <summary>
    /// Colli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_colli { get; set; }

    /// <summary>
    /// Colli evasi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_coleva { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quant { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quaeva { get; set; }

    /// <summary>
    /// Flag di evasione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flevas { get; set; } = null!;

    /// <summary>
    /// Codice IVA
    /// </summary>
    public short mn_codiva { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mn_note { get; set; }

    /// <summary>
    /// Contropartita
    /// </summary>
    public short mn_controp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_stasino { get; set; } = null!;

    /// <summary>
    /// Riferimento alla riga &apos;H&apos;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mn_tiporkor { get; set; }

    /// <summary>
    /// Riferimento alla riga &apos;H&apos;
    /// </summary>
    public short mn_annoor { get; set; }

    /// <summary>
    /// Riferimento alla riga &apos;H&apos;
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mn_serieor { get; set; }

    /// <summary>
    /// Riferimento alla riga &apos;H&apos;
    /// </summary>
    public int mn_numordor { get; set; }

    /// <summary>
    /// Riferimento alla riga &apos;H&apos;
    /// </summary>
    public int? mn_rigaor { get; set; }

    /// <summary>
    /// Codice famiglia
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? mn_codcfam { get; set; }

    /// <summary>
    /// Codice commessa
    /// </summary>
    public int mn_commeca { get; set; }

    /// <summary>
    /// Codice subcommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mn_subcommeca { get; set; } = null!;

    /// <summary>
    /// Cod. conto contropartita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_contocontr { get; set; }

    public int mn_codcena { get; set; }

    /// <summary>
    /// Descrizione interna
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mn_desint { get; set; }

    /// <summary>
    /// Unità di misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mn_ump { get; set; } = null!;

    /// <summary>
    /// Confermato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_confermato { get; set; } = null!;

    /// <summary>
    /// Lotto
    /// </summary>
    public int mn_lotto { get; set; }

    /// <summary>
    /// Valore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_valore { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flevapre { get; set; } = null!;

    /// <summary>
    /// Quantità assegnata per movmag (per gen. nota di prel.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmquant { get; set; }

    /// <summary>
    /// Colli assegnati per movmag
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmcolli { get; set; }

    /// <summary>
    /// Saldo/conto per movmag
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_mmflevas { get; set; } = null!;

    /// <summary>
    /// Quantità disimpegnata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmqtadisimp { get; set; }

    /// <summary>
    /// Colli disimpegnati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmcoldisimp { get; set; }

    /// <summary>
    /// Valore disimpegnato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_mmvaldisimp { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int mn_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_pmvaldis { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mn_ubicaz { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    public short mn_fase { get; set; }
}
