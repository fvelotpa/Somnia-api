using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("mn_codattc", "mn_codrica", "mn_riga", "instid", "codditt")]
[Table("TTATTFICH")]
public partial class TTATTFICH
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) attività consuntivata di commessa
    /// </summary>
    [Key]
    public int mn_codattc { get; set; }

    /// <summary>
    /// Codice id chiamata
    /// </summary>
    public int mn_codchia { get; set; }

    /// <summary>
    /// id di riga di priana (CA) timesheet o pura C. analitica (non di CG...) (no gestione per ora...)
    /// </summary>
    public int mn_paprogr { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? mn_dataesec { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_oraesec { get; set; }

    /// <summary>
    /// descr. attività (sintetica)  (MODIFICABILE SOLO SU RIGHE Ricambi )
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mn_oggetto { get; set; } = null!;

    /// <summary>
    /// cod. tipo lavoraz. (tablavo esteso)
    /// </summary>
    public short mn_codlavo { get; set; }

    /// <summary>
    /// Descrizione lavorazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mn_deslavo { get; set; }

    public short mn_codtaco { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? mn_destaco { get; set; }

    /// <summary>
    /// cod. articolo per fatturazione (ev. fatturazione)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mn_codart { get; set; }

    /// <summary>
    /// Descrizione articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mn_descr { get; set; }

    public int mn_opinc { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? mn_desopinc { get; set; }

    public short mn_codcena { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? mn_descena { get; set; }

    /// <summary>
    /// cod. conto di CA (-&gt;anagca) (MODIFICABILE solo su attività)
    /// </summary>
    public int mn_contoca { get; set; }

    /// <summary>
    /// Descrizione conto C.A.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mn_descr1 { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string mn_codcfam { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? mn_descfam { get; set; }

    /// <summary>
    /// Note  (MODIFICABILE SOLO SU RIGHE Ricambi )
    /// </summary>
    [Unicode(false)]
    public string? mn_note { get; set; }

    /// <summary>
    /// Tipo riga dettaglio O=ore manod. K=rimb. chilometri C=dir. chiamata V=vitto H=alloggio-hotel P=pedaggio T=trasporti F=forfaitspese B=carbur A=altro1 D=altro2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_tiporiga { get; set; } = null!;

    /// <summary>
    /// un. misura (solo ricambi)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mn_unmis { get; set; } = null!;

    /// <summary>
    /// quant prevista costo  (ore, chilometri)  (MODIFICABILE solo su attività)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quant { get; set; }

    /// <summary>
    /// Costo unitario (MODIFICABILE solo su attività)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? mn_prezzo { get; set; }

    /// <summary>
    /// Valore costo  previsto  (MODIFICATO, se mod. uno dei componetni)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mn_valore { get; set; }

    /// <summary>
    /// Tipo addebito riga (MODIFICABILE)  P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di ssist. R=7compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_tipoadde { get; set; } = null!;

    /// <summary>
    /// un. misura fatturazione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mn_unmisfa { get; set; } = null!;

    /// <summary>
    /// quant prevista da fatturare  (ore, chilometri) (MODIFICABILE)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quantfa { get; set; }

    /// <summary>
    /// prezzo unitario da fatturare (MODIFICABILE)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? mn_prezzofa { get; set; }

    /// <summary>
    /// Valore   previsto da fatturare (MODIFICATO se modificato uno dei elemnti ordignari qta e prezzo un)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mn_valorefa { get; set; }

    /// <summary>
    /// cod. iva
    /// </summary>
    public short mn_codiva { get; set; }

    /// <summary>
    /// Descrizione Iva
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mn_desciva { get; set; }

    /// <summary>
    /// cod (id) record ricambi di commessa (per righe che derivano da nnricambi)(per ora non usato)
    /// </summary>
    [Key]
    public int mn_codrica { get; set; }

    /// <summary>
    /// cod. controp contabile ricavi (tabcove)  (MODIFICABILE SOLO SU RIGHE Ricambi )
    /// </summary>
    public short mn_controp { get; set; }

    /// <summary>
    /// Descrizione contropartita (unbound)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mn_descont { get; set; }

    /// <summary>
    /// riga (1=manod. 2=chiam, ecc.) per puntare a attconscd, quando è relativo ad attconscd
    /// </summary>
    [Key]
    public short mn_riga { get; set; }

    /// <summary>
    /// 1.o sconto &apos; da qui rel 14 /bus 2009
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont3 { get; set; }

    /// <summary>
    /// 4.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont4 { get; set; }

    /// <summary>
    /// 5.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont5 { get; set; }

    /// <summary>
    /// 6.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont6 { get; set; }

    /// <summary>
    /// 1.o sconto fatt.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontfa1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontfa2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontfa3 { get; set; }

    /// <summary>
    /// 4.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontfa4 { get; set; }

    /// <summary>
    /// 5.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontfa5 { get; set; }

    /// <summary>
    /// 6.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontfa6 { get; set; }

    public short mn_codmaga { get; set; }

    /// <summary>
    /// num matricola (solo se qta = 1)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mn_matric { get; set; }
}
