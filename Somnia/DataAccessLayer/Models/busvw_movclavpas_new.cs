using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_movclavpas_new
{
    [StringLength(1)]
    [Unicode(false)]
    public string xx_tipo { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string xx_tipocl { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string km_codart { get; set; } = null!;

    public short km_fase { get; set; }

    public short km_magaz { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string km_tipork { get; set; } = null!;

    public short km_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string km_serie { get; set; } = null!;

    public int km_numdoc { get; set; }

    public int km_riga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    public short km_causale { get; set; }

    public int km_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string km_subcommeca { get; set; } = null!;

    public int mm_commeca2 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca2 { get; set; } = null!;

    public int mm_lotto { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mm_ubicaz { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_desint { get; set; }

    [Unicode(false)]
    public string? mm_note { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    public int km_conto { get; set; }

    public int tm_coddest { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public short tm_annpar { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tm_alfpar { get; set; } = null!;

    public int tm_numpar { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datpar { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant01 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant02 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant03 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant04 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant05 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant06 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant07 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant08 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant09 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant13 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant14 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant15 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant16 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant17 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant18 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant19 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant20 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant21 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant22 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant23 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant24 { get; set; }

    public int km_carscar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_cltipo { get; set; }

    public short mm_clanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mm_clserie { get; set; }

    public int mm_clnum { get; set; }

    public int mm_clriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_prtipo { get; set; }

    public int mm_pranno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mm_prserie { get; set; }

    public int mm_prnum { get; set; }

    public int mm_prriga { get; set; }
}
