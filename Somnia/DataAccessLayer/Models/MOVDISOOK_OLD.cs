using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("MOVDISOOK_OLD")]
public partial class MOVDISOOK_OLD
{
    [StringLength(255)]
    public string? codditt { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? md_coddb { get; set; }

    public double? md_riga { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? md_codfigli { get; set; }

    [StringLength(255)]
    public string? md_unmis { get; set; }

    public double? md_quant { get; set; }

    [StringLength(255)]
    public string? md_ump { get; set; }

    public double? md_quantump { get; set; }

    [StringLength(255)]
    public string? md_tipofigl { get; set; }

    public double? md_sfrido { get; set; }

    [StringLength(255)]
    public string? md_sottopr { get; set; }

    public double? md_perpz { get; set; }

    [StringLength(255)]
    public string? md_note { get; set; }

    public double? md_formula { get; set; }

    [StringLength(255)]
    public string? md_dtinval { get; set; }

    [StringLength(255)]
    public string? md_dtfival { get; set; }

    [StringLength(255)]
    public string? md_proven { get; set; }

    public double? md_codmaga { get; set; }

    public double? md_ultmaga { get; set; }

    public double? md_commeca { get; set; }

    [StringLength(255)]
    public string? md_filtart { get; set; }

    [StringLength(255)]
    public string? md_filtart2 { get; set; }

    public double? md_perpian { get; set; }

    public double? md_perpian2 { get; set; }

    public double? md_ritardo { get; set; }

    public double? md_faseiniz { get; set; }

    public double? md_coclie { get; set; }

    public double? md_lottoin { get; set; }

    public double? md_lottofi { get; set; }

    public double? md_misura1 { get; set; }

    public double? md_misura2 { get; set; }

    public double? md_misura3 { get; set; }

    [StringLength(255)]
    public string? md_interr { get; set; }

    public double? md_fasefigli { get; set; }

    public double? md_formqta { get; set; }

    public double? md_formmis1 { get; set; }

    public double? md_formmis2 { get; set; }

    public double? md_formmis3 { get; set; }

    public double? md_fvallegame { get; set; }

    public double? md_fistanza { get; set; }

    [StringLength(255)]
    public string? md_fllapcp3 { get; set; }

    [StringLength(255)]
    public string? md_flconvccp3 { get; set; }

    [StringLength(255)]
    public string? md_flqtavcp3 { get; set; }

    [StringLength(255)]
    public string? md_flqtaccp3 { get; set; }

    public double? md_moltform { get; set; }

    [StringLength(255)]
    public string? md_notemolt { get; set; }

    [StringLength(255)]
    public string? md_tctipo { get; set; }

    [StringLength(255)]
    public string? md_tccodvar { get; set; }

    [StringLength(255)]
    public string? md_tctaglia { get; set; }

    public double? md_tcindtagl { get; set; }

    public double? md_tccodtap { get; set; }

    public double? md_tccodtaf { get; set; }

    [StringLength(255)]
    public string? md_ultagg { get; set; }

    [StringLength(255)]
    public string? md_opnome { get; set; }

    [StringLength(255)]
    public string? md_x_spdato01 { get; set; }

    public double? md_x_spdato02 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato03 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato04 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato05 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato06 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato07 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato08 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato09 { get; set; }

    [StringLength(255)]
    public string? md_x_spdato10 { get; set; }
}
