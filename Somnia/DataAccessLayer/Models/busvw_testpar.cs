using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_testpar
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int tm_conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    public short tm_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    public int tm_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public short tm_tipobf { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flfatt { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string tm_alffat { get; set; } = null!;

    public int tm_numfat { get; set; }

    public short tm_codpaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datapag { get; set; }

    public short tm_listino { get; set; }

    public short tm_controp { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_bolli { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_speinc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flcont { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_totdoc { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_pagato { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_abbuono { get; set; }

    public short tm_codiva_1 { get; set; }

    public short tm_codiva_2 { get; set; }

    public short tm_codiva_3 { get; set; }

    public short tm_codiva_4 { get; set; }

    public short tm_codiva_5 { get; set; }

    public short tm_codiva_6 { get; set; }

    public short tm_codiva_7 { get; set; }

    public short tm_codiva_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponib_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imposta_8 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datfat { get; set; }

    public int tm_numprot { get; set; }

    public short tm_nregiva { get; set; }

    public short tm_annpar { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tm_alfpar { get; set; } = null!;

    public int tm_numpar { get; set; }

    public short tm_codese { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flspinc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flbolli { get; set; } = null!;

    public int tm_coddest { get; set; }

    [Unicode(false)]
    public string? tm_note { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datregef { get; set; }

    public int tm_numregef { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datregin { get; set; }

    public int tm_numrgin { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totlordo { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totmerce { get; set; }

    public int tm_codcena { get; set; }

    public int tm_abi { get; set; }

    public int tm_cab { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datpar { get; set; }

    public short tm_annfat { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_tiporkfat { get; set; } = null!;

    public int? tm_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string tm_subcommeca { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_4 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_vistato { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_banc1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_banc2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_ultagg { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tm_andescr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tm_andescr2 { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? tm_anindir { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_ancap { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_ancitta { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? tm_anprov { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? tm_ancodfis { get; set; }

    public short tm_tippaga_1 { get; set; }

    public short tm_tippaga_2 { get; set; }

    public short tm_tippaga_3 { get; set; }

    public short tm_tippaga_4 { get; set; }

    public short tm_tippaga_5 { get; set; }

    public short tm_codbanc { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tm_opnome { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_ritenut { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_altriprev { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_compens { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_nonsogg { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_nonsoggiva { get; set; }

    public short tm_codcaus { get; set; }

    public short tm_codrtac { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_perrite { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_percomp { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string tm_codcfam { get; set; } = null!;

    public short tm_annoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flcascom { get; set; } = null!;

    public int tm_ccambiati { get; set; }

    public int tm_rtprogr { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_cascom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_dtinc { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string tm_dittcli { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_ftacc { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_totacceva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_salacceva { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_totaccscal { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_versrt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flspegen { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_spegen { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_perspegen { get; set; }

    public int tm_mfprogr { get; set; }

    [Unicode(false)]
    public string? tm_notecf { get; set; }

    public short tm_codivaspeinc { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? tm_cup { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? tm_cig { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? tm_riferimpa { get; set; }

    public int tm_valuta { get; set; }

    public int tm_causale { get; set; }

    public int tm_vettor { get; set; }

    public int tm_caustra { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_totdocv { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_1 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_1 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_2 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_2 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_3 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_3 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_4 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_4 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_5 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_5 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_6 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_6 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_7 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_7 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_imponibv_8 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal tm_impostav_8 { get; set; }
}
