using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "pn_datreg", "pn_numreg", "PN_RIGA")]
[Table("TTPRINOT")]
public partial class TTPRINOT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    public int pn_id { get; set; }

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime pn_datreg { get; set; }

    [Key]
    public int pn_numreg { get; set; }

    [Key]
    public short PN_RIGA { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime pn_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime pn_datfin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_darave { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal PN_DARE { get; set; }

    [Column(TypeName = "money")]
    public decimal PN_AVERE { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_importoda { get; set; }

    [Column(TypeName = "money")]
    public decimal PN_DAREVAL { get; set; }

    [Column(TypeName = "money")]
    public decimal PN_AVEREVA { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_impvalda { get; set; }

    public short pn_codvalu { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_cambio { get; set; }

    public int PN_CONTO { get; set; }

    public int PN_CONTROP { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? PN_DESCR { get; set; }

    public short pn_codstsa { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pn_datdoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfdoc { get; set; } = null!;

    public int pn_numdoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_accperi { get; set; } = null!;

    public int pn_ggtot { get; set; }

    public int pn_gg { get; set; }

    public short pn_causale { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? pn_descauc { get; set; }

    public int pn_numregst { get; set; }

    public short pn_caust { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? pn_descaust { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? pn_tregiva { get; set; }

    public short pn_nregiva { get; set; }

    public int pn_numprot { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_spunta { get; set; } = null!;

    public short pn_dianno { get; set; }

    public int pn_dinumero { get; set; }

    /// <summary>
    /// Sezionale
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string pn_codseco { get; set; } = null!;
}
