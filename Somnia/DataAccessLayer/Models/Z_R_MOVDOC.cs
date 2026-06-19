using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("mm_numdoc", "mm_anno", "mm_serie", "mm_tipork", "mm_riga", "codditt")]
[Table("Z_R_MOVDOC")]
public partial class Z_R_MOVDOC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    [Key]
    public short mm_anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    [Key]
    public int mm_numdoc { get; set; }

    [Key]
    public int mm_riga { get; set; }

    public short mm_magaz { get; set; }

    public short mm_magaz2 { get; set; }

    public short mm_causale { get; set; }

    public short mm_causale2 { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    public double mm_colli { get; set; }

    public double mm_quant { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_prezzo { get; set; }

    public double mm_scont1 { get; set; }

    public double mm_scont2 { get; set; }

    public double mm_scont3 { get; set; }

    public double mm_scont4 { get; set; }

    public double mm_scont5 { get; set; }

    public double mm_scont6 { get; set; }

    public short mm_codiva { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_preziva { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_prezvalc { get; set; }

    public short mm_controp { get; set; }

    public double mm_provv { get; set; }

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

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_orserie { get; set; }

    public int mm_ornum { get; set; }

    public int mm_orriga { get; set; }

    public double mm_massakg { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_vprovv { get; set; }

    [Column(TypeName = "text")]
    public string? mm_note { get; set; }
}
