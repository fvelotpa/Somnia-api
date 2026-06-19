using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt")]
[Table("TTTABINST")]
public partial class TTTABINST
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
    /// Cod (sempre 1)
    /// </summary>
    public short tb_codinst { get; set; }

    /// <summary>
    /// nome azienda
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_denom { get; set; }

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_15 { get; set; } = null!;

    /// <summary>
    /// Valuta azienda L=Lire E=euro C=chf U=usd Y=yen S=lira sterlina A=altro, blank=indefinita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_4 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_5 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_6 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_7 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_8 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_9 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_10 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_11 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_12 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_13 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_14 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_15 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_16 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_17 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_18 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_19 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_20 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_21 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_22 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_23 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_24 { get; set; } = null!;

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfeffe { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfcorr { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfmenu { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfboll { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffata { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffatd { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfordi { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfrapp { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfpcas { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfofax { get; set; }

    /// <summary>
    /// Presenza modulo 16
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 17
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 18
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 19
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 20
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 21
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 22
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 23
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 24
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 25
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 26
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 27
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 28
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 29
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 30
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_15 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_4 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_5 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_6 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_7 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_8 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_9 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz2_10 { get; set; } = null!;

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffati { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfimpe { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfprev { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfprb { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfcorrv { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfbollv { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffatav { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffatdv { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfordiv { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffativ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfimpev { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfprevv { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfprbv { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfcorric { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfbollic { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffataic { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffatdic { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfordiic { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nffatiic { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfimpeic { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfprevic { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? tb_nfprbic { get; set; }

    /// <summary>
    /// Nome file logo per anteprima documenti
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_nflogo { get; set; }

    /// <summary>
    /// Nome file xls per riclass. Cee
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_xlscee { get; set; }

    /// <summary>
    /// Nome file xls per riclassificato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_xlsric { get; set; }

    /// <summary>
    /// Presenza modulo 31
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 17
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 18
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 19
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 20
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 21
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 22
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 23
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 24
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 25
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 26
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 27
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 28
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 29
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 45
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 46
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 17
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 18
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 19
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 20
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 21
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 22
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 23
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 24
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 25
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 26
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 27
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 28
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 29
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 60
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_15 { get; set; } = null!;
}
