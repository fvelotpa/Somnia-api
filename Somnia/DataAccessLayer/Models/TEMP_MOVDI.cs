using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("TEMP_MOVDIS")]
public partial class TEMP_MOVDI
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int? liv { get; set; }

    public int? id { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string md_coddb { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string db_fantasma { get; set; } = null!;

    public double md_riga { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string md_codfigli { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? ar_descr { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? ar_desint { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string md_unmis { get; set; } = null!;

    public double md_quant { get; set; }

    public double? sviluppo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string md_ump { get; set; } = null!;

    public double md_quantump { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? md_tipofigl { get; set; }

    public double md_sfrido { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_sottopr { get; set; } = null!;

    public double md_perpz { get; set; }

    [Column(TypeName = "text")]
    public string? md_note { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_formula { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime md_dtinval { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime md_dtfival { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_proven { get; set; } = null!;

    public short md_codmaga { get; set; }

    public short md_ultmaga { get; set; }

    public int md_commeca { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string md_filtart { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string md_filtart2 { get; set; } = null!;

    public double md_perpian { get; set; }

    public double md_perpian2 { get; set; }

    public short md_ritardo { get; set; }

    public short md_faseiniz { get; set; }

    public int? md_coclie { get; set; }

    public int md_lottoin { get; set; }

    public int md_lottofi { get; set; }

    public double md_misura1 { get; set; }

    public double md_misura2 { get; set; }

    public double md_misura3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_interr { get; set; } = null!;

    public short md_fasefigli { get; set; }

    public int md_formqta { get; set; }

    public int md_formmis1 { get; set; }

    public int md_formmis2 { get; set; }

    public int md_formmis3 { get; set; }

    public int md_fvallegame { get; set; }

    public int md_fistanza { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_fllapcp3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string md_flconvccp3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string md_flqtavcp3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string md_flqtaccp3 { get; set; } = null!;

    public double md_moltform { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? md_notemolt { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_tctipo { get; set; } = null!;

    [StringLength(8)]
    [Unicode(false)]
    public string md_tccodvar { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string md_tctaglia { get; set; } = null!;

    public short md_tcindtagl { get; set; }

    public short md_tccodtap { get; set; }

    public short md_tccodtaf { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime md_ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string md_opnome { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato01 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato02 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato03 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato04 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato05 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato06 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato07 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato08 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato09 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato10 { get; set; }

    [MaxLength(900)]
    public byte[]? ord { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_makebuy { get; set; }

    public double? L21 { get; set; }

    public double? L20 { get; set; }

    public double? L30 { get; set; }

    public double? VC_Medio { get; set; }

    public double? QC_Medio { get; set; }

    public double? C_Medio { get; set; }

    public double? C_Ultimo { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? DITTA { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? ap_codart { get; set; }

    public float? esistenza { get; set; }
}
