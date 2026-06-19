using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "kk_kmmagaz", "kk_kmaammgg", "kk_tipork", "kk_anno", "kk_serie", "kk_numdoc", "kk_riga", "codditt")]
[Table("TTSTRCL")]
public partial class TTSTRCL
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
    public string kk_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short kk_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string kk_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int kk_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int kk_riga { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    [Key]
    public short kk_kmmagaz { get; set; }

    /// <summary>
    /// Cod. Causale Magaz.
    /// </summary>
    public short kk_kmcausale { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string kk_codart { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string kk_unmis { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? kk_descr { get; set; }

    /// <summary>
    /// Colli (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal kk_colli { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal kk_quant { get; set; }

    /// <summary>
    /// Descrizione articolo da movmag
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? kk_desint { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string kk_ump { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? kk_note { get; set; }

    /// <summary>
    /// Tipo Documento carico produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? kk_prtipo { get; set; }

    /// <summary>
    /// Anno carico produzione
    /// </summary>
    public short kk_pranno { get; set; }

    /// <summary>
    /// Serie carico produzione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? kk_prserie { get; set; }

    /// <summary>
    /// Numero carico produzione
    /// </summary>
    public int kk_prnum { get; set; }

    /// <summary>
    /// Riga carico produzione
    /// </summary>
    public int kk_prriga { get; set; }

    /// <summary>
    /// Tipo Documento carico in c/lav
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? kk_cltipo { get; set; }

    /// <summary>
    /// Anno carico in c/lav
    /// </summary>
    public short kk_clanno { get; set; }

    /// <summary>
    /// Serie carico in c/lav
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? kk_clserie { get; set; }

    /// <summary>
    /// Numero carico in c/lav
    /// </summary>
    public int kk_clnum { get; set; }

    /// <summary>
    /// Riga carico in c/lav
    /// </summary>
    public int kk_clriga { get; set; }

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime kk_kmaammgg { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? kk_tmriferim { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? kk_descaum { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? kk_destpbf { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? kk_codartcar { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? kk_desartcar { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? kk_qtaartcar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string kk_contosaldo { get; set; } = null!;
}
