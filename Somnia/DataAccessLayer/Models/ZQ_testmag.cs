using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZQ_testmag")]
public partial class ZQ_testmag
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int tm_conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    public short tm_anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    public int tm_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    public int tm_conto2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public short tm_tipobf { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flfatt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_alffat { get; set; } = null!;

    public int tm_numfat { get; set; }

    public short tm_codpaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datapag { get; set; }

    public short tm_codagen { get; set; }

    public short tm_codrsta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_codport { get; set; }

    public short tm_codntra { get; set; }

    public short tm_listino { get; set; }

    public short tm_controp { get; set; }

    public double tm_scont1 { get; set; }

    public double tm_scont2 { get; set; }

    public double tm_scopag { get; set; }

    public short tm_magaz { get; set; }

    public short tm_magaz2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_bolli { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_speinc { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_speacc { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_speaccv { get; set; }

    public short tm_valuta { get; set; }

    public double tm_cambio { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_scorpo { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_acuradi { get; set; } = null!;

    public short tm_vettor { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_dtiniz { get; set; }

    public double tm_oriniz { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tm_aspetto { get; set; }

    public int tm_totcoll { get; set; }

    public short tm_caustra { get; set; }

    public double tm_peso { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flprov { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_impprov { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totprov { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flcont { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_totdoc { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_pagato { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_abbuono { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totomag { get; set; }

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

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_1 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_4 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_6 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_7 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_8 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datfat { get; set; }

    public int tm_numprot { get; set; }

    public short tm_nregiva { get; set; }

    public short tm_annpar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_alfpar { get; set; } = null!;

    public int tm_numpar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_porto { get; set; }

    public short tm_codese { get; set; }

    public int tm_coddest { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flspinc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flbolli { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_proforma { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flscdb { get; set; }

    public int tm_coddest2 { get; set; }

    public short tm_codagen2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impvuopr { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impvuore { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_fleleff { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flelvuo { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_totprov2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_imponibv_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impostav_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totdocv { get; set; }

    [Column(TypeName = "text")]
    public string? tm_note { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datregef { get; set; }

    public int tm_numregef { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datregin { get; set; }

    public int tm_numrgin { get; set; }

    public short tm_causale { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totlordo { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totmerce { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totlordov { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totmercev { get; set; }

    public int tm_codcena { get; set; }

    public short tm_codaspe { get; set; }

    public int tm_abi { get; set; }

    public int tm_cab { get; set; }

    public double tm_pesonetto { get; set; }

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

    [Column(TypeName = "datetime")]
    public DateTime? tm_datregom { get; set; }

    public int tm_numregom { get; set; }

    public short tm_magimp { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? tm_banc1 { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? tm_banc2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flevas { get; set; } = null!;

    public short tm_causcap { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_ultagg { get; set; }

    public short tm_vettor2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_bolliv { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_speincv { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_pagatov { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_abbuonov { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totomagv { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_5 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tm_andescr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tm_andescr2 { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? tm_anindir { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? tm_ancap { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? tm_ancitta { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? tm_anprov { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? tm_ancodfis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_fattsep { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_totriemrf { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totriemrfv { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_salriemrf { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_totacceva { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totaccevav { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_salacceva { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime tm_dtcomiva { get; set; }

    public int tm_ccambiati { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_speimb { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_speimbv { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_diffda { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_diffiva { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_cosdog { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_costrasp { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_cosvar1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_cosvar2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_cosvar3 { get; set; }

    public short tm_tippaga_1 { get; set; }

    public short tm_tippaga_2 { get; set; }

    public short tm_tippaga_3 { get; set; }

    public short tm_tippaga_4 { get; set; }

    public short tm_tippaga_5 { get; set; }

    public short tm_codbanc { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string tm_opnome { get; set; } = null!;

    public short tm_tippaga_6 { get; set; }

    public short tm_tippaga_7 { get; set; }

    public short tm_tippaga_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impscav_8 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_6 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_7 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impsca_8 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_autpag { get; set; } = null!;

    public short tm_annotco { get; set; }

    public short tm_codstag { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string tm_codcfam { get; set; } = null!;

    public int tm_idpick { get; set; }

    public int tm_codchia { get; set; }

    public int tm_numcontr { get; set; }

    public int tm_rinnid { get; set; }

    public int tm_codattc { get; set; }

    public int tm_contfatt { get; set; }
}
