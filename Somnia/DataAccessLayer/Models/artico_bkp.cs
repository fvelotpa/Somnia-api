using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ar_codart", "codditt")]
[Table("artico_bkp")]
public partial class artico_bkp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_codalt { get; set; }

    [StringLength(40)]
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

    public double ar_conver { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_confez2 { get; set; }

    public double ar_qtacon2 { get; set; }

    public int ar_forn { get; set; }

    public int ar_forn2 { get; set; }

    public short ar_codiva { get; set; }

    public short ar_gruppo { get; set; }

    public short ar_sotgru { get; set; }

    public short ar_controp { get; set; }

    public short ar_catlifo { get; set; }

    public short ar_claprov { get; set; }

    public short ar_clascon { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_ubicaz { get; set; }

    public double ar_scomin { get; set; }

    public double ar_scomax { get; set; }

    public double ar_minord { get; set; }

    public short ar_ggrior { get; set; }

    [StringLength(18)]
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

    public double ar_ricar1 { get; set; }

    public double ar_ricar2 { get; set; }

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

    public double ar_percvst { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ar_codnomc { get; set; }

    public double ar_pesolor { get; set; }

    public double ar_pesonet { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_paeorig { get; set; }

    public short ar_livmindb { get; set; }

    [StringLength(18)]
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

    [Column(TypeName = "text")]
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

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_sostituito { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_critico { get; set; } = null!;

    [StringLength(12)]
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

    [Column(TypeName = "text")]
    public string? ar_formula { get; set; }

    public short ar_nummisure { get; set; }

    public short ar_contros { get; set; }

    public double ar_pesoca { get; set; }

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

    public double ar_perqta { get; set; }

    public double ar_fcorrlt { get; set; }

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
    [Unicode(false)]
    public string? ar_gif1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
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

    public double ar_misura1 { get; set; }

    public double ar_misura2 { get; set; }

    public double ar_misura3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gesubic { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_gesfasi { get; set; } = null!;

    public short ar_ultfase { get; set; }

    public double ar_volume { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_makebuy { get; set; } = null!;

    public double ar_sublotto { get; set; }

    public double ar_maxlotto { get; set; }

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

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_cartric { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_cartcanas { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_cartcanol { get; set; }

    public double ar_scosic { get; set; }
}
