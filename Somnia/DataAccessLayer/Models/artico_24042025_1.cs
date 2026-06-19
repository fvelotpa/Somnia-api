using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("artico_24042025_1")]
public partial class artico_24042025_1
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_codalt { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string ar_descr { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? ar_desint { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_tipo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ar_unmis { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_confez2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_qtacon2 { get; set; }

    public int ar_forn { get; set; }

    public int ar_forn2 { get; set; }

    public short ar_codiva { get; set; }

    public short ar_gruppo { get; set; }

    public short ar_sotgru { get; set; }

    public short ar_controp { get; set; }

    public short ar_catlifo { get; set; }

    public short ar_claprov { get; set; }

    public int ar_clascon { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_ubicaz { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scomin { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scomax { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_minord { get; set; }

    public short ar_ggrior { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_sostit { get; set; }

    public short ar_controa { get; set; }

    public short ar_reparto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_stalist { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ar_ultagg { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_contriva { get; set; }

    public int ar_oragg { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ar_datins { get; set; }

    public int ar_orins { get; set; }

    public short ar_tipprom { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string ar_famprod { get; set; } = null!;

    public short ar_numecr { get; set; }

    public int ar_areacm3 { get; set; }

    public short ar_codvuo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_flricmar { get; set; } = null!;

    public short ar_codpdon { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_ricar1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_ricar2 { get; set; }

    public short ar_garacq { get; set; }

    public short ar_garven { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_gesvar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_prevar { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? ar_prorig { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_percvst { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ar_codnomc { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_pesolor { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_pesonet { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_paeorig { get; set; }

    public short ar_livmindb { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_coddb { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_stainv { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_stasche { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_geslotti { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_inesaur { get; set; } = null!;

    [Unicode(false)]
    public string? ar_note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipoopz { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_polriord { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gescomm { get; set; } = null!;

    public short ar_fpfence { get; set; }

    public short ar_rrfence { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_sostituito { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_critico { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_codroot { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? ar_codvar1 { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? ar_codvar2 { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? ar_codvar3 { get; set; }

    [Unicode(false)]
    public string? ar_formula { get; set; }

    public short ar_nummisure { get; set; }

    public short ar_contros { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_pesoca { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gestmatr { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_umdapr { get; set; } = null!;

    public short ar_magstock { get; set; }

    public short ar_magprod { get; set; }

    public short ar_magvend { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_umintra2 { get; set; } = null!;

    public short ar_codappr { get; set; }

    public short ar_codmarc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipokit { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_perqta { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_fcorrlt { get; set; }

    public short ar_magnoconf { get; set; }

    public short ar_codtipa { get; set; }

    public short ar_verdb { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_blocco { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_um4 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_umdapra { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_umpdapr { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_umpdapra { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? ar_opnome { get; set; }

    [StringLength(50)]
    public string? ar_gif1 { get; set; }

    [StringLength(50)]
    public string? ar_gif2 { get; set; }

    public short ar_ggant { get; set; }

    public short ar_ggpost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gescon { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? ar_flmod { get; set; }

    public short ar_codimba { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_misura1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_misura2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_misura3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gesubic { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gesfasi { get; set; } = null!;

    public short ar_ultfase { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_volume { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_makebuy { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sublotto { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_maxlotto { get; set; }

    public short ar_ggragg { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_ripriord { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_perragg { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gestser { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipitemcp3 { get; set; } = null!;

    public short ar_codtagl { get; set; }

    public short ar_anno { get; set; }

    public short ar_codstag { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_cartric { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_cartcanas { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_cartcanol { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scosic { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicst { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicpr { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicri { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicus { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_staeti { get; set; } = null!;

    public int ar_codgrlo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_indrot { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scominpk { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_converp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_staetip { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string ar_coddica { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string ar_coddicv { get; set; } = null!;

    public short ar_codtcdc { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla1 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla2 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla3 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla4 { get; set; } = null!;

    public short ar_codtlox { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_tipscarlotx { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_flgift { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string ar_codcla5 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_consmrp { get; set; } = null!;

    public short ar_codseat { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_webvis { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_webusat { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_webvend { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ar_dtorgif1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ar_dtorgif2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xtipo1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xtipo2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xtipo3 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr1 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr2 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr3 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr4 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr5 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr6 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr7 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr8 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr9 { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string ar_xdescr10 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string ar_xdesext1 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string ar_xdesext2 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string ar_xdesext3 { get; set; } = null!;

    [Unicode(false)]
    public string? ar_xmemo1 { get; set; }

    [Unicode(false)]
    public string? ar_xmemo2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata4 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ar_xdata5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_xnum10 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck4 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck5 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck6 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck7 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck8 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck9 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcheck10 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcombo1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcombo2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_xcombo3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_deterior { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string ar_tstipospesa { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? ar_basecod { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ar_desridot { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ar_codcicl { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? ar_revdis { get; set; }

    public short ar_provenmp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_ivarid { get; set; } = null!;

    [Unicode(false)]
    public string? ar_formulainv { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis5 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis6 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis7 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis8 { get; set; }

    public short ar_umsegno5 { get; set; }

    public short ar_umsegno6 { get; set; }

    public short ar_umsegno7 { get; set; }

    public short ar_umsegno8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_conver8 { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? ar_tabvar1 { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? ar_tabvar2 { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? ar_tabvar3 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string ar_umwebvis { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_manod { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? ar_webdescr { get; set; }

    [Unicode(false)]
    public string? ar_webnote { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gpvvis { get; set; } = null!;

    public short ar_codivaa { get; set; }

    public short ar_codivarevc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_mgainvia { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ar_mgadadata { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_apprit { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_tempoposa { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_nofatt { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ar_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ar_datfin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_ordinabilebup { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_noant { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_nopos { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_noann { get; set; } = null!;

    public short ar_codabbi { get; set; }

    public short ar_codmatx { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_automatx { get; set; } = null!;

    public int ar_ordin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_nobolla { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string ar_aliqoss { get; set; } = null!;

    public short ar_codabco { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_nesting { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_barra { get; set; } = null!;

    public int ar_codtiba { get; set; }

    public int ar_lunglatosup { get; set; }

    public int ar_angtagsx { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_vertagsx { get; set; } = null!;

    public int ar_angtagdx { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_vertagdx { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_latoprof { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_paeorigv { get; set; }
}
