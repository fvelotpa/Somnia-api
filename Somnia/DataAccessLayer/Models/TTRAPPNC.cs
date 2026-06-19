using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "nc_anno", "nc_progr", "codditt")]
[Table("TTRAPPNC")]
[Index("nc_mmcodart", Name = "TTRAPPNC_mm_codart")]
public partial class TTRAPPNC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Anno rapporto NC
    /// </summary>
    [Key]
    public short nc_anno { get; set; }

    /// <summary>
    /// N. id. rapporto NC
    /// </summary>
    [Key]
    public int nc_progr { get; set; }

    /// <summary>
    /// Anno collaudo
    /// </summary>
    public short? nc_annocoll { get; set; }

    /// <summary>
    /// N. id. collaudo
    /// </summary>
    public int nc_progrcoll { get; set; }

    /// <summary>
    /// id. sotto-lotto (può essere 0)
    /// </summary>
    public int nc_sottolotto { get; set; }

    /// <summary>
    /// data emissione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nc_dtemiss { get; set; }

    /// <summary>
    /// Nome operatore emittente
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? nc_emitt { get; set; }

    /// <summary>
    /// Riferimento esterno (reso cliente)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? nc_rifest { get; set; }

    /// <summary>
    /// Rif. esterno (anno)
    /// </summary>
    public short nc_annest { get; set; }

    /// <summary>
    /// Rif. esterno (serie)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string nc_serest { get; set; } = null!;

    /// <summary>
    /// Riferimento esterno (N.  bolla reso)
    /// </summary>
    public int nc_numest { get; set; }

    /// <summary>
    /// Riferimento esterno (data doc reso)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nc_datest { get; set; }

    /// <summary>
    /// Desc. difetto per RNC
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nc_desrnc { get; set; }

    /// <summary>
    /// Causa difetto per rapporto non conf.
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nc_causarnc { get; set; }

    /// <summary>
    /// classe della NC (1 o 2 o 3 a seconda della gravità)
    /// </summary>
    public short nc_classernc { get; set; }

    /// <summary>
    /// Disposizioni
    /// </summary>
    [Unicode(false)]
    public string? nc_disposiz { get; set; }

    /// <summary>
    /// da scartare/eliminare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_scartare { get; set; } = null!;

    /// <summary>
    /// Accettare in Deroga
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_deroga { get; set; } = null!;

    /// <summary>
    /// Da rilavorare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_rilavor { get; set; } = null!;

    /// <summary>
    /// Da rendere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_rendere { get; set; } = null!;

    /// <summary>
    /// Effettuare una scelta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_cernita { get; set; } = null!;

    /// <summary>
    /// nome op. incaricato
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? nc_incaricato { get; set; }

    /// <summary>
    /// data max per l&apos;azione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nc_entroil { get; set; }

    /// <summary>
    /// data esecuzione avvenuta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nc_dtesec { get; set; }

    /// <summary>
    /// Nome dispositore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? nc_disposit { get; set; }

    /// <summary>
    /// Nome esecutore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? nc_esecutor { get; set; }

    /// <summary>
    /// descr. della verifica
    /// </summary>
    [StringLength(64)]
    [Unicode(false)]
    public string? nc_verifica { get; set; }

    /// <summary>
    /// Data effettuaz. verifica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nc_dtveri { get; set; }

    /// <summary>
    /// sigla verificatore (opertore)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? nc_siglaver { get; set; }

    /// <summary>
    /// Cod. articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string nc_codart { get; set; } = null!;

    /// <summary>
    /// n. lotto
    /// </summary>
    public int nc_lotto { get; set; }

    /// <summary>
    /// matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string nc_matric { get; set; } = null!;

    /// <summary>
    /// Cliente /fornitore
    /// </summary>
    public int nc_conto { get; set; }

    /// <summary>
    /// Origine : M=doc. mag. C=cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_origine { get; set; } = null!;

    /// <summary>
    /// Status 1=emesso 2=disposto 3=eseguito 4=verificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_status { get; set; } = null!;

    /// <summary>
    /// Cod. tipo difetto principale
    /// </summary>
    public short nc_codtdif { get; set; }

    /// <summary>
    /// data disposizioni
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nc_dtdisp { get; set; }

    /// <summary>
    /// note dell&apos;esecutore
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nc_noteesec { get; set; }

    /// <summary>
    /// quantità del lotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nc_quant { get; set; }

    /// <summary>
    /// n.commessa
    /// </summary>
    public int nc_commeca { get; set; }

    /// <summary>
    /// tipo rk (da qui campi aggiunti da altre tabelle)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_mmtipork { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    public short nc_mmanno { get; set; }

    /// <summary>
    /// serie docum.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string nc_mmserie { get; set; } = null!;

    /// <summary>
    /// n. doc. di lav.
    /// </summary>
    public int nc_mmnumdoc { get; set; }

    /// <summary>
    /// riga movmag (o zero se agg. solo a testmag)
    /// </summary>
    public int nc_mmiga { get; set; }

    /// <summary>
    /// riga progressivo
    /// </summary>
    public int nc_mmrigaa { get; set; }

    /// <summary>
    /// Fase (per tipi H)
    /// </summary>
    public short nc_mmfase { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string nc_mmcodart { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? nc_mmdescr { get; set; }

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? nc_mmdesint { get; set; }

    /// <summary>
    /// note riga doc
    /// </summary>
    [Unicode(false)]
    public string? nc_mmnote { get; set; }

    /// <summary>
    /// Unita&apos; di misura prin
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string nc_mmump { get; set; } = null!;

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nc_mmquant { get; set; }

    /// <summary>
    /// Tipo Documento ordine impegno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? nc_mmortipo { get; set; }

    /// <summary>
    /// Anno Ordine/impegno
    /// </summary>
    public short nc_mmoranno { get; set; }

    /// <summary>
    /// Serie Ordine/impegno
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? nc_mmorserie { get; set; }

    /// <summary>
    /// Numero Ordine/Impegno
    /// </summary>
    public int nc_mmornum { get; set; }

    /// <summary>
    /// Riga Ordine/impegno
    /// </summary>
    public int nc_mmorriga { get; set; }

    /// <summary>
    /// Saldo/In Conto (S/C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? nc_mmsalcon { get; set; }

    /// <summary>
    /// commessa da movmag
    /// </summary>
    public int nc_mmcommeca { get; set; }

    /// <summary>
    /// lotto da movmag
    /// </summary>
    public int nc_mmlotto { get; set; }

    /// <summary>
    /// cod. cli/forn da testmag
    /// </summary>
    public int nc_mmconto { get; set; }

    /// <summary>
    /// data doc da testmag
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nc_mmdatdoc { get; set; }

    /// <summary>
    /// fase rif. ordine di lav. (attivit) da lavcent
    /// </summary>
    public short nc_mmorfase { get; set; }

    /// <summary>
    /// cod. tipo lavorazione da lavcent
    /// </summary>
    public short nc_mmcodlavo { get; set; }

    /// <summary>
    /// cod. centro da lavcent
    /// </summary>
    public short nc_mmcodcent { get; set; }

    /// <summary>
    /// cod. operio da lavcent
    /// </summary>
    public short nc_mmcodcope { get; set; }

    /// <summary>
    /// Quantità scartata da lavcent
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nc_mmqtascart { get; set; }

    /// <summary>
    /// Cod. Causale Magaz. da movmag
    /// </summary>
    public short nc_mmcausale { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    public short nc_fase { get; set; }
}
